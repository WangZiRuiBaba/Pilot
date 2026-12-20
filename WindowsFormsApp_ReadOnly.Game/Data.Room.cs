using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using map;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 角色指针、顺图、房间和坐标的读取。
/// </summary>
internal partial class Data
{

    #region 角色指针、窗口、顺图与房间

    /// <summary>
    /// 获取角色指针（内存地址）
    /// 通过读取人物基址和名望偏移来获取当前角色的内存指针
    /// </summary>
    /// <returns>角色指针，失败返回0</returns>
    public static long GetRolePointer()
    {
        long anchor;
        if (!GameMemory.TryReadPointer(Address.人物基址, out anchor, "人物基址", useCache: true))
        {
            return 0L;
        }

        long num = anchor - 0x30;
        if (num <= 0x10000L)
        {
            RunEvents.OnAbnormal("角色指针槽无效", "人物基址=0X" + anchor.ToString("X"));
            return 0L;
        }

        int fame;
        if (!GameMemory.TryReadInt32(num + Address.人物名望, out fame, "人物名望", useCache: true))
        {
            return 0L;
        }
        if (fame > 0)
        {
            return num;
        }

        RunEvents.OnAbnormal("角色名望校验失败", "键=人物名望 ptr=0X" + num.ToString("X") + " 名望=" + fame);
        return 0L;
    }

    /// <summary>
    /// 角色对象指针（对齐 WeChat 6.16 的 W = R64(R64(角色基址) + 角色指针)）。
    /// <para>
    /// 6.16 数据流：W + <see cref="Address.房间偏移"/>（0x98）= 房间对象 D，
    /// D == 时间基址链 T = R64(R64(房间编号) + <see cref="Address.时间基址"/>)（0x10A050）；
    /// D + <see cref="Address.顺图偏移"/>（0xB0）= 顺图对象 S，S + <see cref="Address.坐标顺图"/>（0x37B0）= 4 方向矩形表
    /// （每 dir 3 个 64 字节矩形，dir*192 步长，取矩形 x,y,w,h 算中心）。
    /// </para>
    /// <para>
    /// S 对象随进图重建，每次必须从 D + 0xB0 现取，不能缓存 S 地址。
    /// D + <see cref="Address.门型偏移"/>（0x118）= roomDat(RD)，RD + 索引偏移 = 房间索引、
    /// + 宽高偏移 = 每房间宽高、+ 数组偏移 = 每房间 24 字节元素的网格数组。
    /// </para>
    /// <para>
    /// 优先走 6.16 的 W 链：人物基址链（<see cref="GetRolePointer"/>）读到的 role+0x98 是动画/资源对象，
    /// 不是房间对象 D，拿它读顺图只会得到垃圾；因此人物基址链只在 W 链无效/坏值时回退。
    /// 兼容旧表：角色指针 &gt; 0x10000 视为静态槽地址（旧表那一代，直接 R64(槽)）；
    /// 否则视为偏移（6.16 起服务端下发 0x158，先读 R64(角色基址) 再 + 偏移取 R64）。
    /// </para>
    /// </summary>
    /// <returns>角色对象指针 W；W 链不可用时回退人物基址链；都不可用返回 0</returns>
    public static long GetRolePtr()
    {
        // 6.16 根对象 W 优先：W = R64(R64(角色基址) + 角色指针)。角色指针(0x158) 是偏移、不是槽地址。
        long v = Address.角色指针基址;
        if (v > 0L && v <= 0x10000L)
        {
            long holder = drv.ReadInt64(Address.角色基址);
            if (holder > 0x10000L)
            {
                long w = drv.ReadInt64(holder + v);
                if (w > 0x10000L)
                {
                    return w;
                }
            }
        }
        else if (v > 0x10000L)
        {
            // 旧表兼容：角色指针是静态槽地址（旧表 0x1450F5F08 那一代），直接读槽。
            long p = drv.ReadInt64(v);
            if (p > 0x10000L)
            {
                return p;
            }
        }

        // W 链无效/坏值才回退人物基址链（人物基址 -> anchor-0x30，名望校验）。
        long role = GetRolePointer();
        if (role > 0x10000L)
        {
            return role;
        }

        return 0L;
    }

    /// <summary>
    /// 通过代码获取对象指针
    /// 在地图对象列表中查找指定代码的对象并返回其指针
    /// </summary>
    /// <param name="code">对象代码</param>
    /// <returns>对象指针，未找到返回0</returns>
    public static long CodeToPtr(int code)
    {
        GetRolePointer();
        long num = drv.ReadInt64(drv.ReadInt64(GetRolePointer() + Address.地图偏移) + Address.地图开始2);
        long num2 = drv.ReadInt64(drv.ReadInt64(GetRolePointer() + Address.地图偏移) + Address.地图结束2);
        int span = SpanCountOrZero(num, num2, 24);
        for (int num3 = 0; num3 < span; num3++)
        {
            long num4 = drv.ReadInt64(num + num3 * 24 + 16) - 48;
            if (drv.ReadInt(num4 + Address.代码偏移) == code)
            {
                return num4;
            }
        }
        return 0L;
    }

    /// <summary>
    /// 获取窗口指针
    /// 通过窗口ID获取对应的窗口内存指针
    /// </summary>
    /// <param name="windowId">窗口ID</param>
    /// <returns>窗口指针，失败返回0</returns>
    public static long GetWindowPointer(long windowId)
    {
        long num = drv.ReadInt64(Address.商店基址);
        int num2 = 0;
        long num3 = windowId * 3;
        num3 *= 32;
        long num4 = drv.ReadInt64(num3 + num + 8);
        long num5 = drv.ReadInt64(num3 + num + 16);
        num5 -= num4;
        num5 /= 8;
        if (num2 >= num5)
        {
            return 0L;
        }
        if (num5 <= num2)
        {
            return 0L;
        }
        return drv.ReadInt64(num4 + num2 * 8);
    }

    /// <summary>
    /// 获取窗口指针（另一种实现方式）
    /// 通过窗口ID和窗口数量偏移来获取窗口指针
    /// </summary>
    /// <param name="windowId">窗口ID</param>
    /// <returns>窗口指针，失败返回0</returns>
    public static long GetwindowPrt(long windowId)
    {
        // 0x48D 是上架拍卖页签编号，不在窗口表里（该槽恒 0）；拍卖行窗口编号是 0xF10。
        if (windowId == Address.上架拍卖ID && Address.拍卖窗口ID > 0L)
        {
            windowId = Address.拍卖窗口ID;
        }
        long num = drv.ReadInt64(Address.商店基址);
        long num2 = drv.ReadInt64(num + windowId * 24 + Address.窗口数量);
        if ((int)((drv.ReadInt64(num + windowId * 24 + Address.窗口数量 + 8) - num2) / 8) <= 0)
        {
            return 0L;
        }
        return drv.ReadInt64(num2);
    }

    /// <summary>
    /// 当前 roomDat 指针 RD（房间编号 → 时间基址 → 门型偏移）。RD == R64(D + 0x118)，D 为 W+0x98 房间对象；
    /// RD+0x1994=房间索引、RD+0x740=宽高数组、RD+0x758=网格数组（每房间 24 字节元素）。
    /// </summary>
    public static long GetRoomDatPointer()
    {
        return drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(Address.房间编号) + Address.时间基址) + Address.门型偏移);
    }

    /// <summary>
    /// 顺图矩形表中第 <paramref name="id"/> 个方向的过门中心坐标；无效/垃圾值时返回 (0,0)。
    /// 6.16 链：W=GetRolePtr()（R64(R64(角色基址)+0x158)）→ W+0x98=D 房间对象 →
    /// D+0xB0=S 顺图对象（随进图重建，每次现读）→ S+0x37B0:id*192 取 x,y,w,h，中心=(x+w/2, y+h/2)。
    /// </summary>
    public static CoordinateType GetDoorCoordinate(int id)
    {
        if (drv.ReadInt64(GetRolePointer() + Address.地图偏移) == 0L)
        {
            return default(CoordinateType);
        }
        long num = drv.ReadInt64(drv.ReadInt64(GetRolePtr() + Address.房间偏移) + Address.顺图偏移) + id * 3 * 64 + Address.坐标顺图;
        if (num <= 0L)
        {
            return default(CoordinateType);
        }
        long x = (long)drv.ReadInt(num + 8) / 2 + drv.ReadInt(num);
        long y = (long)drv.ReadInt(num + 12) / 2 + drv.ReadInt(num + 4);
        if (x <= 0 || x >= PassDoorCoordinateLimit || y <= 0 || y >= PassDoorCoordinateLimit)
        {
            ReportInvalidShunTuRect(id, x, y);
            return default(CoordinateType);
        }
        CoordinateType rect = new CoordinateType((int)x, (int)y);
        if (!IsPlausiblePassDoor(rect.X, rect.Y))
        {
            ReportInvalidShunTuRect(id, x, y);
            return default(CoordinateType);
        }
        return rect;
    }

    /// <summary>顺图矩形无效日志（限流，避免每轮扫描刷屏）。</summary>
    private static void ReportInvalidShunTuRect(int id, long x, long y)
    {
        if (DateTime.Now.Subtract(_lastBadShunTuLog).TotalSeconds < 5.0)
        {
            return;
        }
        _lastBadShunTuLog = DateTime.Now;
        ActionLog.Step("过图", "顺图矩形无效", $"dir={id} 原始=({x},{y}) 已丢弃");
    }

    private static DateTime _lastBadShunTuLog = DateTime.MinValue;

    /// <summary>
    /// 从实体表里取「通行门」坐标（2026-10-25 新增），作为小地图网格寻路的兜底。
    /// 2026-12-15 W26 活体复核：6.16 的网格链仍然有效（D+0x118=RD，RD+0x1994 索引、+0x740 宽高、+0x758 数组，
    /// 副本态实测索引 4、网格 6×3、entry 18 int），此前「6.16 网格偏移已失效」的注释有误；SmallMap 公式保持不变。
    /// 实体表里门本身的 类型偏移 带 0x1000 位（实测 0x1021，名称「通行门（魔法阵形式…）」，
    /// 坐标与顺图矩形对得上），保留按距离取最近的一扇作为兜底。
    /// 返回 (0,0) 表示当前房间没有可见的通行门。
    /// </summary>
    public static CoordinateType GetNearestPassDoorCoordinate()
    {
        CoordinateType result = default(CoordinateType);
        try
        {
            CoordinateType role = GetRoleCoordinate();
            if (!IsPlausibleRoleCoordinate(role))
            {
                return result;
            }
            long map = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
            if (map == 0L)
            {
                return result;
            }
            long start = drv.ReadInt64(map + Address.地图开始2);
            long end = drv.ReadInt64(map + Address.地图结束2);
            if (start <= 0L || end <= start)
            {
                return result;
            }
            int count = (int)((end - start) / 24);
            if (count <= 0 || count > 512)
            {
                return result;
            }
            long bestDist = long.MaxValue;
            for (int i = 0; i < count; i++)
            {
                long obj = drv.ReadInt64(start + i * 24 + 16) - 48;
                if (obj <= 0x10000L)
                {
                    continue;
                }
                if (!IsPassDoorEntity(obj))
                {
                    continue;
                }
                CoordinateType coor = GetObjectCoordinate(obj);
                if (coor.X == 0 && coor.Y == 0 || !IsPlausiblePassDoor(coor, role))
                {
                    continue;
                }
                long dx = coor.X - role.X;
                long dy = coor.Y - role.Y;
                long dist = dx * dx + dy * dy;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    result.X = coor.X;
                    result.Y = coor.Y;
                }
            }
        }
        catch
        {
        }
        return result;
    }

    /// <summary>
    /// 取本房间所有「通行门」坐标，按离角色由近到远排序。
    /// 只认实体表里 type&0x1000 的对象（6.16 通行门实测 0x1021）；
    /// 一扇门被墙挡住时，换另一扇门走，比死磕一扇门可靠。
    /// </summary>
    public static List<CoordinateType> GetAllPassDoorCoordinates()
    {
        List<CoordinateType> list = new List<CoordinateType>();
        try
        {
            CoordinateType role = GetRoleCoordinate();
            if (!IsPlausibleRoleCoordinate(role))
            {
                return list;
            }
            long map = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
            if (map == 0L)
            {
                return list;
            }
            long start = drv.ReadInt64(map + Address.地图开始2);
            long end = drv.ReadInt64(map + Address.地图结束2);
            if (start <= 0L || end <= start)
            {
                return list;
            }
            int count = (int)((end - start) / 24);
            if (count <= 0 || count > 512)
            {
                return list;
            }
            List<KeyValuePair<long, CoordinateType>> found = new List<KeyValuePair<long, CoordinateType>>();
            for (int i = 0; i < count; i++)
            {
                long obj = drv.ReadInt64(start + i * 24 + 16) - 48;
                if (obj <= 0x10000L)
                {
                    continue;
                }
                if (!IsPassDoorEntity(obj))
                {
                    continue;
                }
                CoordinateType coor = GetObjectCoordinate(obj);
                if (coor.X == 0 && coor.Y == 0 || !IsPlausiblePassDoor(coor, role))
                {
                    continue;
                }
                long dx = coor.X - role.X;
                long dy = coor.Y - role.Y;
                found.Add(new KeyValuePair<long, CoordinateType>(dx * dx + dy * dy, coor));
            }
            found.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (KeyValuePair<long, CoordinateType> item in found)
            {
                list.Add(item.Value);
            }
        }
        catch
        {
        }
        return list;
    }

    /// <summary>门坐标量级上限（不含）：W19 boss 房顺图垃圾值 1525998656/5207034 会被拒绝。</summary>
    private const int PassDoorCoordinateLimit = 20000;

    /// <summary>门坐标量级校验：拒绝 0、负值与 2 万以上垃圾值。</summary>
    public static bool IsPlausiblePassDoor(int x, int y)
    {
        return x > 0 && x < PassDoorCoordinateLimit && y > 0 && y < PassDoorCoordinateLimit;
    }

    /// <summary>
    /// 实体表里的「门」坐标是否与当前角色在同一可走平面（过滤 6.16 误匹配的 0x1000 对象）。
    /// 实测垃圾门 Y≈-370，而角色 Y≈100，按最近门选点会往左反走。
    /// </summary>
    public static bool IsPlausiblePassDoor(CoordinateType door, CoordinateType me)
    {
        if (door.X == 0 && door.Y == 0)
        {
            return false;
        }
        // 角色坐标不可信（含 (0,0)）时不做任何几何放行：
        // 旧逻辑在这里 return true，垃圾门（实测 Y≈-370）会被当成最近门，过门直接反向走。
        if (!IsPlausibleRoleCoordinate(me))
        {
            return false;
        }
        if (door.X < -500 || door.X > 8000)
        {
            return false;
        }
        if (door.Y < -80 || door.Y > 1200)
        {
            return false;
        }
        if (Math.Abs(door.Y - me.Y) > 320)
        {
            return false;
        }
        int dx = door.X - me.X;
        int dy = door.Y - me.Y;
        if (IsPassDoorBehind(door, me))
        {
            return false;
        }
        // 旧过滤默认「水平图向右走」。能从房间网格推出推进方向时交给 IsPassDoorBehind/RemoveLikelyBackDoor；
        // 只有完全推不出方向时才保留这条保守兜底，避免把垂直/向左推进的房间误判。
        if (!TryGetRoomForwardDirection(out _, out _) && Math.Abs(dx) >= Math.Abs(dy) && me.X > 350 && dx < 100)
        {
            return false;
        }
        return true;
    }

    /// <summary>过图目标必须在「前进侧」，避免门坐标在身后导致一直按 Left。</summary>
    public static CoordinateType NormalizeForwardPassTarget(CoordinateType target)
    {
        CoordinateType me = GetRoleCoordinate();
        if (!IsPlausibleRoleCoordinate(me))
        {
            // 角色坐标不可信时，按相对坐标合成「向右/向上 1400」会把走位带偏；交给上层重读。
            return default(CoordinateType);
        }
        string mapName = GetMapName() ?? "";
        bool abyssLike = mapName.Contains("深渊") || mapName.Contains("调律") || mapName.Contains("对影");
        if (target.X <= 0 && target.Y <= 0)
        {
            CoordinateType near = GetNearestPassDoorCoordinate();
            if (near.X != 0 || near.Y != 0)
            {
                return near;
            }
            Global.g_PassDirection = new SmallMap().GetDirection();
            if (Global.g_PassDirection > -1)
            {
                CoordinateType rect = GetDoorCoordinate(Global.g_PassDirection);
                if (rect.X != 0 || rect.Y != 0)
                {
                    return rect;
                }
            }
            if (me.X > 1050)
            {
                Global.g_PassDirection = 3;
                return new CoordinateType(me.X, Math.Max(80, me.Y - 400));
            }
            Global.g_PassDirection = 0;
            return new CoordinateType(Math.Min(me.X + 1400, 7800), me.Y);
        }
        if (abyssLike && target.X < me.X + 400)
        {
            Global.g_PassDirection = 0;
            return new CoordinateType(Math.Min(me.X + 1500, 7800), me.Y);
        }
        if (IsPassDoorBehind(target, me))
        {
            int dx = target.X - me.X;
            int dy = target.Y - me.Y;
            if (Math.Abs(dx) >= Math.Abs(dy))
            {
                Global.g_PassDirection = 0;
                return new CoordinateType(Math.Min(me.X + 1400, 7800), me.Y);
            }
            Global.g_PassDirection = 2;
            return new CoordinateType(me.X, me.Y + 400);
        }
        int ddx = target.X - me.X;
        int ddy = target.Y - me.Y;
        if (Math.Abs(ddx) >= Math.Abs(ddy) && me.X > 300 && ddx < 100)
        {
            if (me.X > 1050)
            {
                CoordinateType near = GetNearestPassDoorCoordinate();
                if (near.X != 0 || near.Y != 0)
                {
                    return near;
                }
                Global.g_PassDirection = 3;
                return new CoordinateType(me.X, Math.Max(80, me.Y - 350));
            }
            Global.g_PassDirection = 0;
            return new CoordinateType(Math.Min(Math.Max(target.X, me.X + 1200), 7800), me.Y);
        }
        return target;
    }

    /// <summary>实体 type 带 0x1000 位且非玩家，视为通行门（6.16 实测 0x1021）。</summary>
    private static bool IsPassDoorEntity(long obj)
    {
        try
        {
            int type = drv.ReadInt(obj + Address.类型偏移);
            if ((type & 0x1000) == 0)
            {
                return false;
            }
            // 新地图门对象名未必含「通行」；0x1000 + IsPlausiblePassDoor 过滤误匹配即可。
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>门是否在推进方向的反侧（身后）；方向由房间网格推出，推不出时不猜测。</summary>
    public static bool IsPassDoorBehind(CoordinateType door, CoordinateType me)
    {
        if (!TryGetRoomForwardDirection(out int fx, out int fy))
        {
            return false;
        }
        return IsPassDoorBehindRelative(door, me, fx, fy);
    }

    /// <summary>纯几何判定：fx/fy 为世界坐标轴的推进方向（来自房间网格）。</summary>
    private static bool IsPassDoorBehindRelative(CoordinateType door, CoordinateType me, int fx, int fy)
    {
        if (fx == 0 && fy == 0)
        {
            return false;
        }
        int dx = door.X - me.X;
        int dy = door.Y - me.Y;
        if (fx != 0 && fy == 0)
        {
            return Math.Abs(dx) >= Math.Abs(dy) && dx * fx < -PassDoorBehindThreshold;
        }
        if (fy != 0 && fx == 0)
        {
            return Math.Abs(dy) > Math.Abs(dx) && dy * fy < -PassDoorBehindThreshold;
        }
        return ProjectAlongForward(door, me, fx, fy) < -PassDoorBehindThreshold;
    }

    private static double ProjectAlongForward(CoordinateType door, CoordinateType me, int fx, int fy)
    {
        int dx = door.X - me.X;
        int dy = door.Y - me.Y;
        double len = Math.Sqrt((double)(fx * fx + fy * fy));
        if (len <= 0.0)
        {
            return 0.0;
        }
        return (dx * fx + dy * fy) / len;
    }

    /// <summary>房间网格是否可作方向依据（副本网格很小，脏值/负数直接拒绝）。</summary>
    private static bool IsPlausibleRoomCoordinate(CoordinateType room)
    {
        return room.X >= 0 && room.X <= 99 && room.Y >= 0 && room.Y <= 99;
    }

    /// <summary>
    /// 由房间网格解析推进方向：优先「当前房 → BOSS 房」，无效时退回「上一房 → 当前房」的来路方向。
    /// 返回值 fx/fy 为世界坐标轴方向（网格 Y 向下，与世界 Y 向下一致）。
    /// </summary>
    private static bool ResolveForwardDirection(CoordinateType current, CoordinateType boss, CoordinateType last, out int fx, out int fy)
    {
        fx = 0;
        fy = 0;
        if (IsPlausibleRoomCoordinate(current) && IsPlausibleRoomCoordinate(boss))
        {
            int dx = boss.X - current.X;
            int dy = boss.Y - current.Y;
            if (dx != 0 || dy != 0)
            {
                fx = Math.Sign(dx);
                fy = Math.Sign(dy);
                return true;
            }
        }
        if (IsPlausibleRoomCoordinate(current) && IsPlausibleRoomCoordinate(last))
        {
            int dx = current.X - last.X;
            int dy = current.Y - last.Y;
            if (dx != 0 || dy != 0)
            {
                fx = Math.Sign(dx);
                fy = Math.Sign(dy);
                return true;
            }
        }
        return false;
    }

    /// <summary>从活体房间网格读取推进方向；任何读取异常都按“方向未知”处理。</summary>
    private static bool TryGetRoomForwardDirection(out int fx, out int fy)
    {
        fx = 0;
        fy = 0;
        try
        {
            return ResolveForwardDirection(GetCurrentRoomCoordinate(), GetBossCoordinate(), Global.g_LastRoom, out fx, out fy);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 去掉回程门：只删「沿推进反方向且在主轴占优」的门；多门时优先保留沿推进方向且最近的门，
    /// 不再无条件删最近门；推不出推进方向时保持原列表不动。
    /// </summary>
    public static void RemoveLikelyBackDoor(List<CoordinateType> doors)
    {
        if (doors == null || doors.Count == 0)
        {
            return;
        }
        CoordinateType me = GetRoleCoordinate();
        if (!IsPlausibleRoleCoordinate(me))
        {
            return;
        }
        if (!TryGetRoomForwardDirection(out int fx, out int fy))
        {
            return;
        }
        RemoveLikelyBackDoorRelative(doors, me, fx, fy);
    }

    /// <summary>RemoveLikelyBackDoor 的纯逻辑部分（方向已知，便于静态自测）。</summary>
    private static void RemoveLikelyBackDoorRelative(List<CoordinateType> doors, CoordinateType me, int fx, int fy)
    {
        if (doors == null || doors.Count == 0 || (fx == 0 && fy == 0))
        {
            return;
        }
        // 先只清明确在身后的门（与推进方向相反且主轴占优）
        doors.RemoveAll(d => IsPassDoorBehindRelative(d, me, fx, fy));
        if (doors.Count <= 1)
        {
            return;
        }
        // 多门：只在“沿推进方向”的门里选最近的一扇保留，旁门/回程门清掉；没有前向门则保持原样
        int bestIdx = -1;
        long bestD2 = long.MaxValue;
        for (int i = 0; i < doors.Count; i++)
        {
            double along = ProjectAlongForward(doors[i], me, fx, fy);
            if (along <= PassDoorBehindThreshold)
            {
                continue;
            }
            long dx = doors[i].X - me.X;
            long dy = doors[i].Y - me.Y;
            long d2 = dx * dx + dy * dy;
            if (d2 < bestD2)
            {
                bestD2 = d2;
                bestIdx = i;
            }
        }
        if (bestIdx < 0)
        {
            return;
        }
        CoordinateType keep = doors[bestIdx];
        doors.Clear();
        doors.Add(keep);
    }

    /// <summary>门在推进反方向上的判定阈值（像素）。</summary>
    private const int PassDoorBehindThreshold = 60;

    /// <summary>顺图四向里取离角色最远的一扇门（小地图失效时的兜底）。</summary>
    public static CoordinateType GetFarthestShunTuDoorCoordinate(out int directionId)
    {
        directionId = -1;
        CoordinateType me = GetRoleCoordinate();
        if (!IsPlausibleRoleCoordinate(me))
        {
            return default(CoordinateType);
        }
        CoordinateType best = default;
        long bestDist = -1L;
        for (int id = 0; id < 4; id++)
        {
            CoordinateType d = GetDoorCoordinate(id);
            if (!IsPlausiblePassDoor(d.X, d.Y) || IsPassDoorBehind(d, me))
            {
                continue;
            }
            long dx = d.X - me.X;
            long dy = d.Y - me.Y;
            long dist = dx * dx + dy * dy;
            if (dist > bestDist)
            {
                bestDist = dist;
                best = d;
                directionId = id;
            }
        }
        return best;
    }

    /// <summary>过图目标：去掉回程门后取最远的一扇（前进方向通常更远）。</summary>
    public static CoordinateType GetForwardPassDoorCoordinate()
    {
        List<CoordinateType> doors = GetAllPassDoorCoordinates();
        RemoveLikelyBackDoor(doors);
        CoordinateType me = GetRoleCoordinate();
        for (int i = doors.Count - 1; i >= 0; i--)
        {
            if (!IsPlausiblePassDoor(doors[i], me) || IsPassDoorBehind(doors[i], me))
            {
                doors.RemoveAt(i);
            }
        }
        if (doors.Count > 0)
        {
            return doors[doors.Count - 1];
        }
        int dir;
        CoordinateType shun = GetFarthestShunTuDoorCoordinate(out dir);
        if (dir >= 0)
        {
            Global.g_PassDirection = dir;
        }
        return shun;
    }

    /// <summary>过门用的世界坐标：实体门加延伸；无效时只兜底，不反复合成「向右 1400」。</summary>
    public static CoordinateType PickPassMoveTarget(CoordinateType door)
    {
        CoordinateType me = GetRoleCoordinate();
        if (door.X == 0 && door.Y == 0)
        {
            door = GetNearestPassDoorCoordinate();
        }
        if (!IsPlausiblePassDoor(door, me))
        {
            // 不可信的候选门（身后/越界/角色坐标不可信）不能原样回传，
            // 旧逻辑这里直接 return door，等于把过滤结果又丢掉了。
            return NormalizeForwardPassTarget(default(CoordinateType));
        }
        return GetPassMoveTarget(door);
    }

    /// <summary>过图移动点：穿过门再延伸一段，避免停在门线上弹回上一房间。</summary>
    public static CoordinateType GetPassMoveTarget(CoordinateType door, int overshoot = 220)
    {
        door = NormalizeForwardPassTarget(door);
        if (door.X <= 0 && door.Y <= 0)
        {
            return door;
        }
        CoordinateType me = GetRoleCoordinate();
        CoordinateType target = new CoordinateType(door.X, door.Y);
        int dx = door.X - me.X;
        int dy = door.Y - me.Y;
        if (Math.Abs(dx) >= Math.Abs(dy))
        {
            if (dx != 0)
            {
                target.X += Math.Sign(dx) * overshoot;
                target.X = Math.Min(Math.Max(target.X, 40), 7800);
            }
        }
        else if (dy != 0)
        {
            target.Y += Math.Sign(dy) * overshoot;
            target.Y = Math.Min(Math.Max(target.Y, 40), 1200);
        }
        return target;
    }

    /// <summary>读实体方向块中的世界坐标 (X,Y)。</summary>
    public static CoordinateType GetObjectCoordinate(long param)
    {
        CoordinateType result = default(CoordinateType);
        long num = drv.ReadInt64(param + Address.方向偏移);
        if (num == 0L)
        {
            return result;
        }
        result.X = (int)drv.ReadFloat(num + 32);
        result.Y = (int)drv.ReadFloat(num + 36);
        return result;
    }

    /// <summary>
    /// 角色坐标。城镇读随风 <c>城镇坐标X/Y</c>；副本内优先走 <c>方向偏移</c> 指向的坐标块，
    /// 块无效时回退全局坐标槽；任何来源都必须是 <see cref="IsPlausibleRoleCoordinate"/> 可信值，否则返回 (0,0) 交给上层重读。
    /// 变化时同步 <see cref="Global.g_RoleCoor"/> 与 <see cref="Global.g_RoleTime"/>。
    /// </summary>
    // 50ms 线程内缓存：ReadRoleCoordinate 一趟要 8~9 次 DMA 读（状态 + 名望校验 + 0x170 链 +
    // 城镇槽兜底），而 ActionLog 给每条日志都附加一次地图坐标 —— 一轮循环打 2~3 条日志就要
    // 反复穿这条链，单这一项就能吃掉 100ms+，是"搬砖不流畅"的主因。
    [ThreadStatic] private static CoordinateType _roleCoordCache;
    [ThreadStatic] private static int _roleCoordTick;
    [ThreadStatic] private static bool _roleCoordValid;

    public static CoordinateType GetRoleCoordinate()
    {
        int now = Environment.TickCount;
        if (_roleCoordValid && (uint)(now - _roleCoordTick) < 50)
        {
            return _roleCoordCache;
        }
        CoordinateType result = ReadRoleCoordinate();
        if (Global.g_RoleCoor.X != result.X || Global.g_RoleCoor.Y != result.Y)
        {
            Global.g_RoleCoor.X = result.X;
            Global.g_RoleCoor.Y = result.Y;
            Global.g_RoleTime = DateTime.Now;
        }
        _roleCoordCache = result;
        _roleCoordTick = now;
        _roleCoordValid = true;
        return result;
    }

    /// <summary>副本内坐标的可信下限。真实副本坐标不会低于这个值。</summary>
    private const int RoleCoordinateMin = -500;

    /// <summary>副本内坐标的可信上限。读到 6 万级说明指针链断了，那不是坐标。</summary>
    private const int RoleCoordinateMax = 6000;

    private static DateTime lastBadCoordinateLog = DateTime.MinValue;

    /// <summary>
    /// 副本内坐标是否可信。坐标读坏时方向判断会被带偏（角色顶墙不动），必须在入口拦住。
    /// </summary>
    public static bool IsPlausibleRoleCoordinate(CoordinateType coor)
    {
        // (0,0) 永远不是合法副本坐标：它同时也是"读取失败"的默认值，
        // 放进来会让失败静默变成"角色在房间原点"，方向判断直接跑偏。
        if (coor.X == 0 && coor.Y == 0)
        {
            return false;
        }
        return coor.X >= RoleCoordinateMin && coor.X <= RoleCoordinateMax
            && coor.Y >= RoleCoordinateMin && coor.Y <= RoleCoordinateMax;
    }

    /// <summary>副本内坐标读取失败时落一条限流日志，避免每帧刷屏。</summary>
    private static void ReportBadRoleCoordinate(long role, CoordinateType objectCoor)
    {
        if (DateTime.Now.Subtract(lastBadCoordinateLog).TotalSeconds < 5.0)
        {
            return;
        }
        lastBadCoordinateLog = DateTime.Now;
        int fame = role > 0x10000L ? drv.ReadInt(role + Address.人物名望) : -1;
        ActionLog.Step("搬砖", "坐标异常",
            $"对象坐标=({objectCoor.X},{objectCoor.Y}) rolePtr=0X{role:X} 名望={fame} 锚点=0X{drv.ReadInt64(Address.人物基址):X} 城镇槽=({drv.ReadInt(Address.城镇坐标X)},{drv.ReadInt(Address.城镇坐标Y)}) → 已按不可信丢弃");
    }

    /// <summary>按游戏状态选择随风坐标槽。</summary>
    private static CoordinateType ReadRoleCoordinate()
    {
        if (GetGameStatus() == 3)
        {
            long role = GetRolePointer();
            if (role <= 0x10000L)
            {
                // 名望校验没过时退回裸锚点。--entpos / --coordscan 一直按这个方式取 role 并读得到数据，
                // 说明"名望>0"这道门在部分版本里不可靠，不该让它把整条坐标链一起掐断。
                long bareAnchor = drv.ReadInt64(Address.人物基址);
                if (bareAnchor > 0x10000L)
                {
                    role = bareAnchor - 0x30;
                }
            }
            CoordinateType inMap = GetObjectCoordinate(role);
            if ((inMap.X != 0 || inMap.Y != 0) && IsPlausibleRoleCoordinate(inMap))
            {
                return inMap;
            }

            // 副本内回退到全局坐标槽（Address.城镇坐标X/Y = 0X15072CAD0/CAD4）。
            // 实测依据（action_20261205_02.log:1386-1424）：
            //   --walktest 依次按下 Up/Down/Left/Right 各 400ms 期间，
            //   该槽从 (1270,198) 变为 (1266,197)，方向与幅度都符合"按了四下、两两抵消后的残余位移"。
            //   role+0x170 链在副本内实测指向 0XFF5FBD80（非法指针），块 +0x20/+0x24 恒 0，此路已断。
            CoordinateType globalSlot = new CoordinateType
            {
                X = drv.ReadInt(Address.城镇坐标X),
                Y = drv.ReadInt(Address.城镇坐标Y)
            };
            if (IsPlausibleRoleCoordinate(globalSlot))
            {
                return globalSlot;
            }

            // role+0xEF4/+0xEF8 曾作为坐标回退，已删除：--coordscan 实测是毫秒计时器
            //   （值域 296 万级≈进程运行 49 分钟；按一次方向键后同步 +3759/+3763ms≈按键耗时 3.7 秒；
            //     两轴增量几乎相同且同族 +0x484C/+0x4858/+0x485C/+0x48E4 一致）。
            ReportBadRoleCoordinate(role, inMap);
            return default(CoordinateType);
        }
        CoordinateType townSlot = new CoordinateType
        {
            X = drv.ReadInt(Address.城镇坐标X),
            Y = drv.ReadInt(Address.城镇坐标Y)
        };
        if (IsPlausibleRoleCoordinate(townSlot))
        {
            return townSlot;
        }
        // 城镇/待机状态也会遇到城镇槽读到 (0,0) 或垃圾值（切图/加载/读坏）；
        // 旧逻辑直接原样返回，门判定会把 (0,0) 当前角色坐标继续往下传。先试一次对象坐标，再兜底丢弃。
        long anchor = drv.ReadInt64(Address.人物基址);
        long fallbackRole = anchor > 0x10000L ? anchor - 0x30 : 0L;
        CoordinateType objectFallback = fallbackRole > 0x10000L ? GetObjectCoordinate(fallbackRole) : default(CoordinateType);
        if (IsPlausibleRoleCoordinate(objectFallback))
        {
            return objectFallback;
        }
        return default(CoordinateType);
    }

    #endregion

}
