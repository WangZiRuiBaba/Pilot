using System;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 世界地图收藏栏维护：目标传送点没被收藏时，自动把它加进收藏栏。
/// <para>
/// 语义 1:1 对齐样本 <c>DailyTaskThread.cs:1358-1408</c>：
/// <c>Applyd8</c>（收藏动作）、<c>_07252134</c>（找收藏栏空位）、<c>_11905239</c>（目标条目坐标）、
/// <c>_9C00A583</c>（副本 → 大区域码）。样本里的流程是：
/// 世界地图(N) 打开 → 点收藏栏第一个空位 → 点「添加」面板里目标副本那一行 → 点收藏按钮；
/// 140/141（未央系）还要把新收藏拖回顶部。
/// </para>
/// <para>
/// 触发时机：<see cref="HandleBt.TeleportToTheDesignatedArea"/> 解析收藏栏下标为 -1 时（样本同一处），
/// 收藏完成后再由调用方重试一次传送。
/// </para>
/// </summary>
internal partial class HandleBt
{
    /// <summary>收藏栏格子数（样本 <c>EE1A2CBA</c> / <c>_07252134</c> 的 0..9）。</summary>
    private const int FavoriteSlotCount = 10;

    /// <summary>「添加收藏」面板里点完目标行后要点的收藏按钮（样本 <c>v855.v973</c>）。</summary>
    private static readonly CoordinateType WorldMapFavoriteConfirm = new CoordinateType(500, 500);

    /// <summary>140/141 收藏后拖拽排序的起点（样本 <c>v855.v972</c>）。</summary>
    private static readonly CoordinateType WorldMapFavoriteDragStart = new CoordinateType(304, 305);

    /// <summary>副本 → 大区域码。样本分在 <c>_9C00A583</c>(:1298) 与 <c>GetObjectArea</c> 两处，这里合并且以
    /// Pilot 的 <c>GetObjectArea</c>（更全，含 138/139/144/145/193/194/3297）为主，缺的按样本补。</summary>
    private static int FavoriteAreaCode(int mapid)
    {
        int area = GetObjectArea(mapid);
        if (area != 0)
        {
            return area;
        }
        // 样本 _9C00A583 的兜底项（Pilot GetObjectArea 已覆盖大部分，这里只留边界）
        return mapid switch
        {
            100005062 => 241,
            100005063 => 241,
            100005064 => 241,
            100005065 => 241,
            100005014 => 241,
            100005067 => 241,
            _ => 0,
        };
    }

    /// <summary>收藏栏里区域码 <paramref name="areaCode"/> 所在格；未收藏返回 -1（样本 <c>EE1A2CBA</c>）。</summary>
    private static int FindFavoriteIndex(int areaCode)
    {
        if (areaCode == 0)
        {
            return -1;
        }
        for (int i = 0; i < FavoriteSlotCount; i++)
        {
            if (Data.GetWorldMap(i) == areaCode)
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>收藏栏第一个空位的点击坐标与下标（样本 <c>_07252134</c>，空位读数 -1）。</summary>
    private static bool TryFindEmptyFavoriteSlot(out CoordinateType slot, out int index)
    {
        slot = default;
        index = -1;
        if (!Data.IsWorldMapChainConfigured() || !Data.IsWorldMapChainReadable())
        {
            return false;
        }
        for (int i = 0; i < FavoriteSlotCount; i++)
        {
            if (Data.GetWorldMap(i) == -1)
            {
                slot = Data.GetWorldMapFavoriteClickCoordinate(i);
                index = i;
                return true;
            }
        }
        return false;
    }

    /// <summary>「添加收藏」面板里目标副本那一行的坐标（样本 <c>_11905239</c>）。</summary>
    private static CoordinateType FavoriteTargetCoordinate(int mapid)
    {
        return mapid switch
        {
            // 样本 v855.D82FCCB3 = (525,130)
            100004138 or 100004139 or 100004140 or 100004141
                or 100004144 or 100004145 or 100004307 => new CoordinateType(525, 130),
            // 样本 v855.C79F7215 = (410,130)
            100004193 => new CoordinateType(410, 130),
            // 样本 v855.v971 = (410,150)
            100004194 => new CoordinateType(410, 150),
            // 样本 v855.v970 = (295,310)
            100003297 => new CoordinateType(295, 310),
            _ => default,
        };
    }

    /// <summary>
    /// 把 <paramref name="mapid"/> 收藏进世界地图收藏栏。世界地图需要已打开（调用方负责按 N）。
    /// </summary>
    /// <param name="mapid">副本编号。</param>
    /// <param name="token">取消令牌。</param>
    /// <returns>收藏完成后收藏栏里能读到该区域码时为 true。</returns>
    public static bool AddWorldMapFavorite(int mapid, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            return false;
        }
        if (!Data.IsWorldMapChainConfigured())
        {
            Log.ToMainWarning("世界地图收藏读链未配置，跳过自动收藏：表内需有 商店基址 与 世界地图_* 或 世界选中_*/传送选择偏移");
            return false;
        }
        if (!Data.IsWorldMapChainReadable())
        {
            Log.ToMainWarning("世界地图收藏链读取失败（世界地图未打开或指针无效），跳过自动收藏");
            return false;
        }
        int areaCode = FavoriteAreaCode(mapid);
        if (areaCode == 0)
        {
            Log.ToMainWarning("⚠️ 副本 " + mapid + " 没有大区域码映射，跳过自动收藏");
            return false;
        }
        // W31：已收藏判定与传送一致走 Data.ResolveWorldMapFavoriteIndex（槽内 mapId → 大区域码 → 名称关键词），
        // 避免「收藏槽 mapId=100005067/area=241、目标=100005014」时按区码能读到却在这里重复走自动收藏。
        if (Data.ResolveWorldMapFavoriteIndex(mapid, areaCode) >= 0)
        {
            return true;
        }
        CoordinateType target = FavoriteTargetCoordinate(mapid);
        if (target.X <= 0 && target.Y <= 0)
        {
            Log.ToMainWarning("⚠️ 副本 " + mapid + " 在「添加收藏」面板里没有条目坐标，跳过自动收藏");
            return false;
        }
        if (!TryFindEmptyFavoriteSlot(out CoordinateType slot, out int slotIndex))
        {
            Log.ToMainWarning("⚠️ 世界地图收藏栏已满（" + FavoriteSlotCount + " 格），请手动清理后再跑");
            return false;
        }
        // 世界地图必须是打开状态（样本 BB8DB884:1329-1334 按 N 开、F2 两次切到收藏页）
        WindowFlow.OpenByKey(() => Data.IsOpenWindows(Address.传送阵ID), Keys.N, "世界地图");
        ActionLog.Step("搬砖", "世界地图收藏", "第" + slotIndex + "格空位 → 添加 " + NameTheWorldMap(slotIndex) + " 目标mapid=" + mapid);
        // 1) 点空位，选中这一格
        SimulatedKeyMouse.MouseClick(slot, MouseButton.Left, 30, 500);
        // 2) 点「添加」面板里目标副本那一行
        SimulatedKeyMouse.MouseClick(target, MouseButton.Left, 30, 500);
        // 3) 点收藏按钮
        SimulatedKeyMouse.MouseClick(WorldMapFavoriteConfirm, MouseButton.Left, 30, 500);
        // 4) 未央系（140/141）要把新收藏拖回顶部，样本 :1364-1368
        if (mapid == 100004140 || mapid == 100004141)
        {
            SimulatedKeyMouse.MouseDrag(WorldMapFavoriteDragStart, slot);
        }
        int found = Data.ResolveWorldMapFavoriteIndex(mapid, areaCode);
        bool ok = found >= 0;
        if (ok)
        {
            string name = NameTheWorldMap(found);
            Log.ToMainSuccess("✅ 已完成收藏目标地图 → " + (string.IsNullOrEmpty(name) ? areaCode.ToString() : name));
        }
        else
        {
            Log.ToMainWarning("⚠️ 收藏后仍读不到区域码 " + areaCode + " 的收藏项，下一轮会重试");
        }
        ActionLog.Step("搬砖", "世界地图收藏", (ok ? "收藏成功" : "收藏未生效") + " 区域码=" + areaCode);
        // 传送窗口还开着就关掉（样本 :1374-1377）
        WindowFlow.CloseByKey(() => Data.IsOpenWindows(Address.传送阵ID), Keys.Escape, "世界地图");
        return ok;
    }
}
