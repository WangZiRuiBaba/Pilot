using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 角色、疲劳、城镇和账号的读取。
/// </summary>
internal partial class Data
{

    #region 角色、疲劳、城镇与账号

    /// <summary>
    /// 获取角色等级
    /// </summary>
    /// <returns>角色等级</returns>
    public static int GetRoleLevel()
    {
        return drv.ReadInt(Address.角色等级);
    }

    /// <summary>
    /// 获取角色名望
    /// </summary>
    /// <returns>角色名望值</returns>
    public static int GetRoleFarm()
    {
        return  drv.ReadInt(GetRolePointer() +Address.人物名望, useCache: true);        
    }

    /// <summary>当前公会名称；R64(公会名称) + 公会名称偏移 → ReadString（可用见证反推校准）。</summary>
    public static string GetGuildName()
    {
        if (Address.公会名称 <= 0L)
        {
            return "";
        }

        long holder = drv.ReadInt64(Address.公会名称);
        if (holder <= 0x10000L)
        {
            return "";
        }

        long off = Address.公会名称偏移 > 0 ? Address.公会名称偏移 : 0x40;
        return drv.ReadString(holder + off) ?? "";
    }

    /// <summary>
    /// 获取当前疲劳值
    /// </summary>
    /// <returns>当前疲劳值（最大疲劳 - 已用疲劳）</returns>
    public static int GetCurrentPL()
    {
        return GetMaximumPL() - drv.ReadInt(Address.当前疲劳);
    }

    /// <summary>剩余疲劳不足以再刷（≤ 配置阈值，默认 0 即无疲劳）。</summary>
    public static bool IsFatigueDepletedForRun()
    {
        try
        {
            return GetCurrentPL() <= Config.g_Fatigue;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取最大疲劳值
    /// </summary>
    /// <returns>最大疲劳值</returns>
    public static int GetMaximumPL()
    {
        return drv.ReadInt(Address.最大疲劳);
    }

    /// <summary>背包总格数：由 <see cref="Address.负重基址"/> 扩展档位 0~3 映射为 32/40/48/56。</summary>
    public static int GetBackpackGrid()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => 32,
            1 => 40,
            2 => 48,
            3 => 56,
            _ => 0,
        };
    }

    /// <summary>背包 UI 相对默认位置的垂直偏移（像素），随负重档位上移。</summary>
    public static int GetBackpackTop()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => 0,
            1 => 0,
            2 => -10,
            3 => -20,
            _ => 0,
        };
    }

    /// <summary>背包栏金币数量（经背包指针链解引用后读数量偏移）。</summary>
    public static int GetBackpackGold()
    {
        long num = drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.背包指针)) - 64);
        return drv.ReadInt(num + Address.数量偏移);
    }

    [ThreadStatic] private static int _mapCodeCache;
    [ThreadStatic] private static int _mapCodeTick;

    /// <summary>当前副本编号（<see cref="Address.副本编号"/>）。</summary>
    /// <remarks>主循环里 GetGoodsPointer / 各种地图分支每轮都要问一次，做 200ms 线程内缓存。</remarks>
    public static int GetMapCode()
    {
        int now = Environment.TickCount;
        if (_mapCodeTick != 0 && (uint)(now - _mapCodeTick) < 200)
        {
            return _mapCodeCache;
        }
        _mapCodeCache = drv.ReadInt(Address.副本编号);
        _mapCodeTick = now;
        return _mapCodeCache;
    }

    /// <summary>当前角色职业类型 ID。</summary>
    public static int GetRoleType()
    {
        return drv.ReadInt(Address.角色类型);
    }

    /// <summary>
    /// 账号角色根对象：R64(R64(R64(角色基址) + 角色初始指针))
    /// 6.16 的链比旧版多一层解引用（对齐 WeChat 6.16 D7267C24._15AEADB1 的写法），
    /// 少这一层会把「指针数组」当成账号结构体，读出来的角色数/位置全是垃圾。
    /// </summary>
    private static long GetAccountRoot()
    {
        long holder = drv.ReadInt64(Address.角色基址);
        if (holder <= 0L)
        {
            return 0L;
        }
        long list = drv.ReadInt64(holder + Address.角色初始指针);
        if (list <= 0L)
        {
            return 0L;
        }
        return drv.ReadInt64(list);
    }

    /// <summary>
    /// 读账号根上的小整数字段，越界一律当 0，避免把垃圾指针half当数量
    /// </summary>
    private static int ReadAccountInt(long offset, int max = 64)
    {
        long root = GetAccountRoot();
        if (root <= 0L)
        {
            return 0;
        }
        int v = drv.ReadInt(root + offset);
        if (v < 0 || v > max)
        {
            return 0;
        }
        return v;
    }

    /// <summary>
    /// 获取角色数量
    /// 通过读取角色基址和角色总数偏移来获取账号中的角色总数
    /// </summary>
    /// <returns>角色数量</returns>
    public static int GetRoleQuantity()
    {
        return ReadAccountInt(Address.角色总数偏移);
    }

    /// <summary>
    /// 获取角色动作ID
    /// </summary>
    /// <returns>角色当前动作ID</returns>
    public static int GetRoleAction()
    {
        return drv.ReadInt(GetRolePointer() + Address.动作ID);
    }

    /// <summary>
    /// 获取角色当前血量
    /// </summary>
    /// <returns>角色当前血量值</returns>
    public static int GetRoleBlood()
    {
        return drv.ReadInt(GetRolePointer() + Address.当前血量);
    }

    /// <summary>
    /// 获取角色最大血量
    /// </summary>
    /// <returns>角色最大血量值</returns>
    public static int GetRoleMaxBlood()
    {
        return drv.ReadInt(GetRolePointer() + Address.满血偏移);
    }

    /// <summary>材料分页某固定槽位物品数量（未央/材料统计等遗留链）。</summary>
    public static int GetMaterialQuantity()
    {
        long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.背包指针);
        return drv.ReadInt(drv.ReadInt64(drv.ReadInt64(num + 2936) - 64) + Address.数量偏移);
    }

    /// <summary>技能剩余冷却（毫秒）；已就绪返回 0。</summary>
    private static int GetSkillCD(long skillAddr)
    {
        long num = drv.ReadInt(skillAddr + Address.判断冷却_1);
        int num2 = drv.ReadInt(drv.ReadInt(Address.冷却参数_2) * 4 + Address.冷却参数_1) + drv.ReadInt(Address.冷却参数_2 + 8);
        if (num2 - (int)num > 0)
        {
            return 0;
        }
        return num2 - (int)num;
    }

    /// <summary>背包中「复活币」总数量（按名称遍历）。</summary>
    public static int GetResurrectionCoinQuantity()
    {
        return NameToTraversalBackpack("复活币");
    }

    /// <summary>城镇大区域 ID；指针无效时返回 0。</summary>
    public static int GetBigTownArea()
    {
        long 区域基址 = Address.区域基址;
        long num = drv.ReadInt64(区域基址);
        if (num <= 0x10000L)
        {
            return 0;
        }
        long 城镇大区域 = Address.城镇大区域;
        return drv.ReadInt(num + 城镇大区域);
    }

    /// <summary>城镇小区域 ID；指针无效时返回 0。</summary>
    public static int GetSmallTownArea()
    {
        long num = drv.ReadInt64(Address.区域基址);
        if (num <= 0x10000L)
        {
            return 0;
        }
        return drv.ReadInt(num + Address.城镇小区域);
    }

    /// <summary>世界地图收藏栏读链偏移是否已从表加载（依赖 <see cref="Address.商店基址"/>）。</summary>
    public static bool IsWorldMapChainConfigured()
    {
        return Address.商店基址 > 0L && Address.世界地图_1 > 0L && Address.世界地图_2 > 0L
            && Address.世界地图_3 > 0L && Address.世界地图_4 > 0L && Address.世界地图_5 > 0L;
    }

    /// <summary>
    /// 6.16 世界地图收藏栏根对象 WS2（W31 活体实测）：
    /// 商店基址(+0x33BF8 = 世界选中_1 / 世界地图_1) → WS1 → (+0x3B8 = 世界选中_2 / 世界地图_2) → WS2。
    /// 任一环指针无效（&lt;=0x10000）返回 0；WS2 只在世界地图窗口存在期间有效，不能缓存。
    /// </summary>
    public static long GetWorldMapRoot()
    {
        if (!IsWorldMapChainConfigured())
        {
            return 0L;
        }
        long shop = drv.ReadInt64(Address.商店基址);
        if (shop <= 0x10000L)
        {
            return 0L;
        }
        long first = drv.ReadInt64(shop + Address.世界地图_1);
        if (first <= 0x10000L)
        {
            return 0L;
        }
        long root = drv.ReadInt64(first + Address.世界地图_2);
        return root > 0x10000L ? root : 0L;
    }

    /// <summary>收藏链当前是否可读（世界地图已打开且 WS2 有效）。</summary>
    public static bool IsWorldMapChainReadable()
    {
        return GetWorldMapRoot() != 0L;
    }

    private const int WorldMapFavoriteSlotCount = 10;

    /// <summary>
    /// 收藏栏第 <paramref name="index"/> 格（0..9）起始地址：WS2 + 世界地图_3(0xA88) + 世界地图_4(0x1C8) * index。
    /// 活体槽位布局：+0x14 类型(30=收藏条目)，+0x18 副本 ID，+0x20 大区域码（空槽为 -1），
    /// +0x28 名称指针（W31 更正：旧代码读 +0x30 得到 0xE8 垃圾，故名称恒为空）。
    /// </summary>
    private static bool TryGetWorldMapFavoriteSlot(int index, out long slot)
    {
        slot = 0L;
        if (index < 0 || index >= WorldMapFavoriteSlotCount)
        {
            return false;
        }
        long root = GetWorldMapRoot();
        if (root == 0L)
        {
            return false;
        }
        slot = root + Address.世界地图_3 + Address.世界地图_4 * index;
        return true;
    }

    /// <summary>收藏栏第 <paramref name="index"/> 格记录的副本 ID（+0x18）；空槽或链无效为 -1。</summary>
    public static int GetWorldMapFavoriteMapId(int index)
    {
        long slot;
        if (!TryGetWorldMapFavoriteSlot(index, out slot))
        {
            return -1;
        }
        return drv.ReadInt(slot + Address.世界地图_5 - 8L);
    }

    /// <summary>收藏栏第 <paramref name="index"/> 格的名称（活体 UTF-16，如「深渊 : 调律之边界」）；空槽/无效返回空串。</summary>
    public static string GetWorldMapFavoriteName(int index)
    {
        long slot;
        if (!TryGetWorldMapFavoriteSlot(index, out slot))
        {
            return string.Empty;
        }
        if (drv.ReadInt(slot + Address.世界地图_5) == -1)
        {
            return string.Empty;
        }
        // 新布局：名称指针位于槽 +0x28（= 世界地图_5 + 8）；旧布局（+0x30）作兼容兜底。
        string name = drv.ReadString(slot + Address.世界地图_5 + 8L, 56);
        if (string.IsNullOrEmpty(name))
        {
            name = drv.ReadString(slot + Address.世界地图_5 + 16L, 56);
        }
        return name ?? string.Empty;
    }

    /// <summary>收藏栏第 <paramref name="index"/> 格左键点击坐标（N 打开世界地图后的左侧收藏列表）。</summary>
    public static CoordinateType GetWorldMapFavoriteClickCoordinate(int index)
    {
        if (index < 0)
        {
            return default(CoordinateType);
        }
        return GameCoor.GetWorldMapFavoriteSlot(index);
    }

    /// <summary>按收藏名称子串匹配栏位下标（如「调律之边界」）。</summary>
    public static int GetWorldMapFavoriteIndexByName(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || !IsWorldMapChainConfigured())
        {
            return -1;
        }
        for (int i = 0; i < WorldMapFavoriteSlotCount; i++)
        {
            string name = GetWorldMapFavoriteName(i);
            if (string.IsNullOrEmpty(name))
            {
                continue;
            }
            if (name.IndexOf(keyword, StringComparison.Ordinal) >= 0)
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>世界地图列表中匹配城镇 <paramref name="town"/> 的条目下标；未找到为 -1。</summary>
    public static int GetTeleportation(int town)
    {
        if (town <= 0)
        {
            return -1;
        }
        for (int i = 0; i < WorldMapFavoriteSlotCount; i++)
        {
            if (GetWorldMap(i) == town)
            {
                return i;
            }
        }
        return -1;
    }

    /// <summary>
    /// 为副本 <paramref name="mapid"/> 解析收藏栏下标（W31）：
    /// ① 收藏槽自身记录的副本 ID（slot+0x18）与目标一致 —— 最精确（如 slot0.mapId=100005067）；
    /// ② 收藏槽大区域码（slot+0x20）与目标城镇区码一致 —— 旧逻辑（100005014 的收藏 area=241）；
    /// ③ 收藏名称关键词兜底。未命中返回 -1，由调用方走自动收藏。
    /// </summary>
    public static int ResolveWorldMapFavoriteIndex(int mapid, int townArea)
    {
        for (int i = 0; i < WorldMapFavoriteSlotCount; i++)
        {
            if (GetWorldMapFavoriteMapId(i) == mapid)
            {
                return i;
            }
        }
        int idx = GetTeleportation(townArea);
        if (idx >= 0)
        {
            return idx;
        }
        string keyword = mapid switch
        {
            100005014 or 100005067 => "调律",
            100004131 => "蔚蓝",
            100004137 => "沉月",
            100005062 or 100005063 or 100005064 or 100005065 => "白云",
            100004138 or 100004139 or 100004140 or 100004141 or 100004144 or 100004145 => "海伯伦",
            100003297 => "艾尔",
            100004193 or 100004194 => "攻坚",
            _ => null,
        };
        if (!string.IsNullOrEmpty(keyword))
        {
            idx = GetWorldMapFavoriteIndexByName(keyword);
        }
        return idx;
    }

    /// <summary>收藏栏第 <paramref name="index"/> 项对应的大区域代码（slot+0x20）；链无效或下标越界为 -1，空槽也为 -1。</summary>
    public static int GetWorldMap(int index)
    {
        long slot;
        if (!TryGetWorldMapFavoriteSlot(index, out slot))
        {
            return -1;
        }
        return drv.ReadInt(slot + Address.世界地图_5);
    }

    /// <summary>选图界面当前选中的副本 ID。</summary>
    public static int GetSelectedMapCode()
    {
        return drv.ReadInt(drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(Address.商店基址) + Address.选图窗口 * 3 * 8 + Address.窗口开始)) + Address.选中地图ID);
    }

    /// <summary>选图界面当前选中的难度档位。</summary>
    public static int GetSelectedMapLevel()
    {
        return drv.ReadInt(drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(Address.商店基址) + Address.选图窗口 * 3 * 8 + Address.窗口开始)) + Address.选中地图难度);
    }

    /// <summary>选角列表中当前角色的 1-based 序号（偏爱角色优先，否则普通位置 + 偏爱数量）。</summary>
    public static int GetCurrentRoleLocation()
    {
        if (GetLoveRoleLocation() > 0)
        {
            return GetLoveRoleLocation();
        }
        return GetOrdinaryRoleLocation() + GetLoveRoleQuantity();
    }

    /// <summary>账号普通角色数量。</summary>
    public static int GetOrdinaryRoleQuantity()
    {
        return ReadAccountInt(Address.普通角色数量);
    }

    /// <summary>普通角色在选角列表中的 1-based 位置。</summary>
    public static int GetOrdinaryRoleLocation()
    {
        return ReadAccountInt(Address.普通角色位置) + 1;
    }

    /// <summary>账号「偏爱角色」数量。</summary>
    public static int GetLoveRoleQuantity()
    {
        return ReadAccountInt(Address.偏爱角色数量);
    }

    /// <summary>偏爱角色在选角列表中的 1-based 位置；无偏爱角色时返回 0。</summary>
    public static int GetLoveRoleLocation()
    {
        // 偏爱角色数量为 0 时，偏爱角色数组根本不存在，读出来是垃圾：直接返回 0
        if (GetLoveRoleQuantity() <= 0)
        {
            return 0;
        }
        return ReadAccountInt(Address.偏爱角色位置) + 1;
    }

    #endregion

}
