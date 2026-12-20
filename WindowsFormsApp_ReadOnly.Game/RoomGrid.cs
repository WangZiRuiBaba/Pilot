using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 房间级地形栅格 + 栅格 A*（像素级走位决策层）。
/// </summary>
/// <remarks>
/// <para>数据来源与 <see cref="Data.GetBbstacleInfo"/> 完全一致：房间编号 → 时间基址 → 地形偏移 →
/// 地形开始/结束，行步长 32、格步长 4，行数 = 地形段数、每行格数 = 该行字节跨度 / 4；
/// 格宽 = 地图宽 / 列数，格高 = 地图高 / 行数。值为 0 的格判不可走。</para>
/// <para>对齐样本 <c>MapPathNavigator</c>（样本帧把地形重读成栅格再跑加权 A*）的<b>决策层</b>，
/// 但不改 Pilot 现有的按键层（<see cref="RoleRunning.WalkHold"/> 跨片持续按键）。</para>
/// <para>默认 <see cref="Enabled"/> = false，不影响现有走位；打开后只作为「卡住兜底」的第二方案。</para>
/// </remarks>
internal sealed class RoomGrid
{
    /// <summary>是否启用栅格寻路（卡住兜底；由 <see cref="Config.g_GridNavEnabled"/> 控制）。</summary>
    internal static bool Enabled => Config.g_GridNavEnabled;

    /// <summary>DMA 读端（与 Data 同源的单例）。</summary>
    private static readonly DRV drv = DRV.Instance;

    /// <summary>行步长（字节）。6.16 实测 32；样本 MapPathNavigator 里写的是 24，Pilot 这套读法以 32 为准。</summary>
    private const int RowStride = 32;

    /// <summary>格步长（字节）。</summary>
    private const int CellStride = 4;

    /// <summary>栅格行列数上限保护，防止指针异常时读出天量行。</summary>
    private const int MaxRows = 512;

    /// <summary>单行格数上限保护。</summary>
    private const int MaxCols = 512;

    /// <summary>行数。</summary>
    public int Rows { get; private set; }

    /// <summary>列数（取各行最大值）。</summary>
    public int Cols { get; private set; }

    /// <summary>单格宽度（世界像素）。</summary>
    public int CellW { get; private set; }

    /// <summary>单格高度（世界像素）。</summary>
    public int CellH { get; private set; }

    /// <summary>可走格总数，用于判断格子读得对不对。</summary>
    public int WalkableCount { get; private set; }

    /// <summary>每行可走标记，下标 <c>row * Cols + col</c>。</summary>
    private bool[] _walk = Array.Empty<bool>();

    /// <summary>可破坏建筑占用的格（第一次需要时才读），strict 寻路失败后允许穿过它们。</summary>
    private bool[] _breakable;

    /// <summary>可破坏建筑格是否已读过。</summary>
    private bool _breakableLoaded;

    /// <summary>
    /// 读一次当前房间地形。
    /// </summary>
    /// <param name="grid">读到的栅格。</param>
    /// <param name="reason">失败原因，成功时为 null。</param>
    /// <returns>是否读成功。</returns>
    internal static bool TryRead(out RoomGrid grid, out string reason)
    {
        grid = null;
        reason = null;
        try
        {
            if (Address.房间编号 == 0L || Address.时间基址 == 0L || Address.地形偏移 == 0L
                || Address.地形开始 == 0L || Address.地形结束 == 0L)
            {
                reason = "地形相关地址未配置";
                return false;
            }
            long room = drv.ReadInt64(Address.房间编号);
            if (room == 0L)
            {
                reason = "房间编号读到 0";
                return false;
            }
            long timeBase = drv.ReadInt64(room + Address.时间基址);
            if (timeBase == 0L)
            {
                reason = "时间基址读到 0";
                return false;
            }
            long terrain = drv.ReadInt64(timeBase + Address.地形偏移);
            if (terrain == 0L)
            {
                reason = "地形偏移读到 0（6.16 若整条链失效，这里会一直是 0）";
                return false;
            }
            long start = drv.ReadInt64(terrain + Address.地形开始);
            long end = drv.ReadInt64(terrain + Address.地形结束);
            if (start == 0L || end <= start)
            {
                reason = $"地形段区间非法 start=0x{start:X} end=0x{end:X}";
                return false;
            }
            int rows = (int)((end - start) / RowStride);
            if (rows <= 0 || rows > MaxRows)
            {
                reason = $"行数异常 {rows}（行步长 {RowStride}）";
                return false;
            }
            int mapW = ReadMapSize(Address.地图宽度);
            int mapH = ReadMapSize(Address.地图高度);
            if (mapW <= 0 || mapH <= 0)
            {
                reason = $"地图宽高异常 {mapW}x{mapH}";
                return false;
            }
            int[] rowCells = new int[rows];
            long[] rowPtr = new long[rows];
            int cols = 0;
            for (int i = 0; i < rows; i++)
            {
                long rowBase = start + i * RowStride;
                long cellsStart = drv.ReadInt64(rowBase + 8);
                long cellsEnd = drv.ReadInt64(rowBase + 16);
                if (cellsStart == 0L || cellsEnd <= cellsStart)
                {
                    rowCells[i] = 0;
                    continue;
                }
                int n = (int)((cellsEnd - cellsStart) / CellStride);
                if (n > MaxCols)
                {
                    n = MaxCols;
                }
                rowCells[i] = n;
                rowPtr[i] = cellsStart;
                if (n > cols)
                {
                    cols = n;
                }
            }
            if (cols <= 0)
            {
                reason = "所有行都没有格数据";
                return false;
            }
            bool[] walk = new bool[rows * cols];
            int walkable = 0;
            for (int i = 0; i < rows; i++)
            {
                int n = rowCells[i];
                for (int j = 0; j < n; j++)
                {
                    if (drv.ReadInt(rowPtr[i] + j * CellStride) != 0)
                    {
                        walk[i * cols + j] = true;
                        walkable++;
                    }
                }
            }
            grid = new RoomGrid
            {
                Rows = rows,
                Cols = cols,
                CellW = Math.Max(1, mapW / cols),
                CellH = Math.Max(1, mapH / rows),
                WalkableCount = walkable,
                _walk = walk
            };
            if (walkable == 0)
            {
                reason = "栅格全不可走";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            reason = ex.Message;
            return false;
        }
    }

    /// <summary>net48 没有 Math.Clamp，自己来。</summary>
    private static int Clamp(int value, int min, int max)
    {
        if (value < min)
        {
            return min;
        }
        return value > max ? max : value;
    }

    /// <summary>栅格缓存：同一个房间 800ms 内只重读一次（对齐样本 <c>MapPathNavigator.cs:2187</c> 的缓存口径）。</summary>
    private static RoomGrid _cache;

    private static long _cacheRoom;

    private static int _cacheAt;

    /// <summary>缓存有效期（毫秒）。</summary>
    private const int CacheMs = 800;

    /// <summary>上次打过诊断日志的房间，换房间才再打一次。</summary>
    private static long _loggedRoom;

    /// <summary>
    /// 带缓存地读栅格：换房间或超时才真读。
    /// </summary>
    internal static bool TryReadCached(out RoomGrid grid, out string reason)
    {
        grid = null;
        reason = null;
        long room = 0L;
        try
        {
            room = Address.房间编号 == 0L ? 0L : drv.ReadInt64(Address.房间编号);
        }
        catch
        {
            room = 0L;
        }
        int now = Environment.TickCount;
        if (_cache != null && room != 0L && room == _cacheRoom && unchecked(now - _cacheAt) < CacheMs)
        {
            grid = _cache;
            return true;
        }
        if (!TryRead(out RoomGrid fresh, out reason))
        {
            return false;
        }
        _cache = fresh;
        _cacheRoom = room;
        _cacheAt = now;
        grid = fresh;
        if (room != 0L && room != _loggedRoom && Enabled)
        {
            _loggedRoom = room;
            Log.ToMainInfo("[走位] 房间 0x" + room.ToString("X") + " " + fresh.Describe());
        }
        return true;
    }

    /// <summary>
    /// 带缓存地找路（走整段路点时用）。
    /// </summary>
    /// <param name="from">起点（一般取角色当前坐标）。</param>
    /// <param name="to">终点。</param>
    /// <returns>世界坐标路点；读不到栅格或无路返回空表。</returns>
    internal static List<CoordinateType> FindPathCached(CoordinateType from, CoordinateType to)
    {
        if (!TryReadCached(out RoomGrid grid, out _))
        {
            return new List<CoordinateType>();
        }
        List<CoordinateType> path = grid.FindPath(from, to);
        if (path.Count > 0)
        {
            return path;
        }
        // strict 走不通再允许穿过可破坏建筑（打掉路障/供奉盒就能过），对齐样本的清障兜底
        grid.EnsureBreakables();
        return grid.FindPath(from, to, allowBreakable: true);
    }

    /// <summary>
    /// 卡住时用栅格算下一步该按哪个方向（只给方向，不接管按键节奏）。
    /// </summary>
    /// <param name="current">角色当前坐标。</param>
    /// <param name="target">想去的地方。</param>
    /// <param name="kx">横向按键。</param>
    /// <param name="ky">纵向按键。</param>
    /// <returns>是否给出了方向；false 表示照旧走原来的侧滑逻辑。</returns>
    internal static bool TryStepToward(CoordinateType current, CoordinateType target, out Keys kx, out Keys ky)
    {
        kx = Keys.None;
        ky = Keys.None;
        List<CoordinateType> path = FindPathCached(current, target);
        if (path.Count == 0)
        {
            return false;
        }
        CoordinateType waypoint = path[0];
        for (int i = 0; i < path.Count; i++)
        {
            int ddx = Math.Abs(path[i].X - current.X);
            int ddy = Math.Abs(path[i].Y - current.Y);
            if (ddx > 12 || ddy > 12)
            {
                waypoint = path[i];
                break;
            }
            waypoint = path[i];
        }
        int dx = waypoint.X - current.X;
        int dy = waypoint.Y - current.Y;
        if (Math.Abs(dx) > 12)
        {
            kx = dx > 0 ? Keys.Right : Keys.Left;
        }
        if (Math.Abs(dy) > 12)
        {
            ky = dy > 0 ? Keys.Down : Keys.Up;
        }
        return kx != Keys.None || ky != Keys.None;
    }

    private static int ReadMapSize(long key)
    {
        long basePtr = drv.ReadInt64(Address.地图边距);
        if (basePtr == 0L)
        {
            return 0;
        }
        return drv.ReadInt(basePtr + key);
    }

    /// <summary>
    /// 探一次当前房间地形（不看开关，纯诊断用）。
    /// </summary>
    /// <param name="text">成功是栅格描述，失败是失败原因。</param>
    /// <returns>是否读成功。</returns>
    internal static bool Probe(out string text)
    {
        if (TryRead(out RoomGrid grid, out string reason))
        {
            text = grid.Describe();
            return true;
        }
        text = reason;
        return false;
    }

    /// <summary>诊断文本，用于日志确认格子读得对不对。</summary>
    internal string Describe()
    {
        return $"栅格 {Rows}行x{Cols}列 格={CellW}x{CellH} 可走={WalkableCount}/{Rows * Cols}";
    }

    /// <summary>
    /// 用一张手写的可走表造一份栅格，只给自测用（不读游戏内存）。
    /// </summary>
    internal static RoomGrid CreateForTest(bool[] walk, int rows, int cols, int cellW, int cellH, bool[] breakable = null)
    {
        RoomGrid grid = new RoomGrid();
        grid._walk = walk;
        grid._breakable = breakable ?? new bool[rows * cols];
        grid._breakableLoaded = true;
        grid.Rows = rows;
        grid.Cols = cols;
        grid.CellW = cellW;
        grid.CellH = cellH;
        int count = 0;
        for (int i = 0; i < walk.Length; i++)
        {
            if (walk[i])
            {
                count++;
            }
        }
        grid.WalkableCount = count;
        return grid;
    }

    private bool IsWalk(int row, int col, bool allowBreakable = false)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
        {
            return false;
        }
        int index = row * Cols + col;
        if (_walk[index])
        {
            return true;
        }
        return allowBreakable && _breakable != null && _breakable[index];
    }

    /// <summary>
    /// 把「可破坏建筑」（代码 1057 / 类型 33）覆盖的格标成可穿过。
    /// 对齐样本「命名障碍改可走」那一招：路障、供奉盒这类打掉就能过的物件不该当成死墙。
    /// </summary>
    private void EnsureBreakables()
    {
        if (_breakableLoaded)
        {
            return;
        }
        _breakableLoaded = true;
        _breakable = new bool[Rows * Cols];
        try
        {
            List<BuildingType> buildings = Data.GetObstacleInfo();
            foreach (BuildingType building in buildings)
            {
                int halfW = Math.Max(1, building.Width / 2);
                int halfH = Math.Max(1, building.Height / 2);
                int left = (building.X - halfW) / CellW;
                int right = (building.X + halfW) / CellW;
                int top = (building.Y - halfH) / CellH;
                int bottom = (building.Y + halfH) / CellH;
                for (int row = top; row <= bottom; row++)
                {
                    for (int col = left; col <= right; col++)
                    {
                        if (row >= 0 && row < Rows && col >= 0 && col < Cols)
                        {
                            _breakable[row * Cols + col] = true;
                        }
                    }
                }
            }
        }
        catch
        {
            // 建筑表读不到就当没有可破坏物，走 strict 老路
        }
    }

    private (int row, int col) ToCell(CoordinateType world)
    {
        int col = (int)(world.X / CellW);
        int row = (int)(world.Y / CellH);
        return (Clamp(row, 0, Rows - 1), Clamp(col, 0, Cols - 1));
    }

    private CoordinateType ToWorld(int row, int col)
    {
        return new CoordinateType(col * CellW + CellW / 2, row * CellH + CellH / 2);
    }

    /// <summary>
    /// 在栅格上找一条从 <paramref name="from"/> 到 <paramref name="to"/> 的路径（8 邻、直 10 斜 14、禁切角）。
    /// </summary>
    /// <returns>世界坐标路点（含终点、不含起点），无路可走返回空表。</returns>
    internal List<CoordinateType> FindPath(CoordinateType from, CoordinateType to, bool allowBreakable = false)
    {
        List<CoordinateType> result = new List<CoordinateType>();
        (int startRow, int startCol) = ToCell(from);
        (int goalRow, int goalCol) = ToCell(to);
        if (!IsWalk(startRow, startCol, allowBreakable) || !IsWalk(goalRow, goalCol, allowBreakable))
        {
            return result;
        }
        int total = Rows * Cols;
        int[] gScore = new int[total];
        bool[] closed = new bool[total];
        int[] cameFrom = new int[total];
        for (int i = 0; i < total; i++)
        {
            gScore[i] = int.MaxValue;
            cameFrom[i] = -1;
        }
        int startIndex = startRow * Cols + startCol;
        int goalIndex = goalRow * Cols + goalCol;
        List<(int index, int f)> open = new List<(int, int)> { (startIndex, Heuristic(startCol, startRow, goalCol, goalRow)) };
        gScore[startIndex] = 0;
        while (open.Count > 0)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
            {
                if (open[i].f < open[best].f)
                {
                    best = i;
                }
            }
            (int current, _) = open[best];
            open.RemoveAt(best);
            if (current == goalIndex)
            {
                break;
            }
            if (closed[current])
            {
                continue;
            }
            closed[current] = true;
            int cCol = current % Cols;
            int cRow = current / Cols;
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0)
                    {
                        continue;
                    }
                    int nRow = cRow + dy;
                    int nCol = cCol + dx;
                    if (!IsWalk(nRow, nCol, allowBreakable))
                    {
                        continue;
                    }
                    bool diagonal = dx != 0 && dy != 0;
                    if (diagonal && (!IsWalk(cRow, nCol, allowBreakable) || !IsWalk(nRow, cCol, allowBreakable)))
                    {
                        continue; // 禁切角
                    }
                    int nIndex = nRow * Cols + nCol;
                    if (closed[nIndex])
                    {
                        continue;
                    }
                    int step = diagonal ? 14 : 10;
                    int tentative = gScore[current] + step;
                    if (tentative >= gScore[nIndex])
                    {
                        continue;
                    }
                    gScore[nIndex] = tentative;
                    cameFrom[nIndex] = current;
                    open.Add((nIndex, tentative + Heuristic(nCol, nRow, goalCol, goalRow)));
                }
            }
        }
        if (goalIndex != startIndex && cameFrom[goalIndex] == -1)
        {
            return result;
        }
        List<CoordinateType> raw = new List<CoordinateType>();
        int cursor = goalIndex;
        while (cursor != -1 && cursor != startIndex)
        {
            raw.Add(ToWorld(cursor / Cols, cursor % Cols));
            cursor = cameFrom[cursor];
        }
        raw.Reverse();
        return Simplify(raw, allowBreakable);
    }

    /// <summary>八向启发式（octile）。</summary>
    private static int Heuristic(int col, int row, int goalCol, int goalRow)
    {
        int dx = Math.Abs(col - goalCol);
        int dy = Math.Abs(row - goalRow);
        int min = Math.Min(dx, dy);
        return 14 * min + 10 * (dx - dy < 0 ? dy - dx : dx - dy);
    }

    /// <summary>
    /// 路点简化：只保留「视线可达」的拐点，对齐样本的三级简化里的直线拉直那一级。
    /// </summary>
    private List<CoordinateType> Simplify(List<CoordinateType> points, bool allowBreakable)
    {
        if (points.Count <= 2)
        {
            return points;
        }
        List<CoordinateType> result = new List<CoordinateType> { points[0] };
        int anchor = 0;
        for (int i = 2; i < points.Count; i++)
        {
            if (!LineOfSight(points[anchor], points[i], allowBreakable))
            {
                result.Add(points[i - 1]);
                anchor = i - 1;
            }
        }
        result.Add(points[points.Count - 1]);
        return result;
    }

    /// <summary>两路点之间栅格是否可直通（Bresenham 近似）。</summary>
    private bool LineOfSight(CoordinateType a, CoordinateType b, bool allowBreakable)
    {
        (int r0, int c0) = ToCell(a);
        (int r1, int c1) = ToCell(b);
        int dx = Math.Abs(c1 - c0);
        int dy = Math.Abs(r1 - r0);
        int sx = c0 < c1 ? 1 : -1;
        int sy = r0 < r1 ? 1 : -1;
        int err = dx - dy;
        int row = r0;
        int col = c0;
        while (true)
        {
            if (!IsWalk(row, col, allowBreakable))
            {
                return false;
            }
            if (row == r1 && col == c1)
            {
                return true;
            }
            int e2 = err * 2;
            if (e2 > -dy)
            {
                err -= dy;
                col += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                row += sy;
            }
        }
    }
}
