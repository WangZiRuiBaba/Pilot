using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 畅玩、组队、战斗判定和进图名望的读取。
/// </summary>
internal partial class Data
{

    /// <summary>
    /// 判断大区域号是否为「周本城镇区」。
    /// </summary>
    /// <remarks>
    /// 216 = 白云溪谷、217 = 达利斯（旧版口径，Pilot 一直用这两个）；
    /// 213 / 215 = 6.16 客户端里同两个周本的新区域号（样本 DailyTaskThread 用 213 判蔚蓝号，
    /// HandleBt.Town.GetObjectArea 也把 100004131→213、100004137→215）。
    /// 只做「是否处于周本区」的识别，不改变 216/217 分支归属，避免选错图。
    /// </remarks>
    public static bool IsWeeklyArea(int bigTownArea)
    {
        return bigTownArea == 216 || bigTownArea == 217 || bigTownArea == 213 || bigTownArea == 215;
    }


    #region 畅玩、职业与其它角色元数据

    /// <summary>6.16 <c>Data._5B359515</c>：进图名望要求。</summary>
    public static int GetMapEntryFarmRequirement(int mapCode, int subIndex = 0)
    {
        try
        {
            if (Address.普通地图目录 == 0L && Address.动态地图目录 == 0L)
            {
                return mapCode == 100005062 ? 33249 : int.MaxValue;
            }
            if (mapCode == 100004138 || mapCode == 100004530 || mapCode == 100005062)
            {
                long root = drv.ReadInt64(drv.ReadInt64(Address.动态地图目录) + 8);
                long node = drv.FindTreeNode(root, mapCode, 25, 32);
                if (node == 0L)
                {
                    return int.MaxValue;
                }
                return drv.ReadInt(drv.ReadInt64(node + 40));
            }
            long treeRoot = drv.ReadInt64(Address.普通地图目录);
            long node2 = drv.FindTreeNode(treeRoot, mapCode, 25, 32);
            if (node2 == 0L)
            {
                return 0;
            }
            return drv.ReadInt(node2 + 40 + subIndex * 4 + 8);
        }
        catch
        {
            return int.MaxValue;
        }
    }

    /// <summary>6.16 <c>Data._9DB1B502</c>：畅玩每日绑定副本。</summary>
    public static (int number, int mapCode) GetOnedayDungeonBinding()
    {
        try
        {
            if (Address.畅玩地图RCX == 0L)
            {
                return (0, 0);
            }
            long num2 = drv.ReadInt64(drv.ReadInt64(Address.畅玩地图RCX) + 8);
            long treeRoot = drv.ReadInt64(drv.ReadInt64(num2 + 72) + 112);
            long num3 = num2 + 255;
            int key = drv.ReadInt(num3);
            long node = drv.FindTreeNode(treeRoot, key, 25, 32);
            if (node <= 0L)
            {
                return (0, 0);
            }
            int number = drv.ReadInt(num3 + 4);
            if (number >= 2)
            {
                return (number, 0);
            }
            long codePtr = drv.ReadInt64(node + 168);
            int mapCode = drv.ReadInt(codePtr);
            return (number, mapCode);
        }
        catch
        {
            return (0, 0);
        }
    }

    /// <summary>6.16 <c>Data.B5BC4C26</c>：畅玩窗口绑定项数量。</summary>
    public static int GetChangwanBindItemCount()
    {
        try
        {
            long win = GetwindowPrt(Address.畅玩窗口ID);
            if (win <= 0L || Address.畅玩绑定_1 == 0L)
            {
                return 0;
            }
            long listBase = drv.ReadInt64(win + Address.畅玩绑定_1) + Address.畅玩绑定_2;
            long start = drv.ReadInt64(listBase);
            long end = drv.ReadInt64(listBase + 8);
            if (start <= 0L || end <= start)
            {
                return 0;
            }
            return (int)((end - start) / 48);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>按名望区间与配置判定本轮是否可刷白云谷 / 达里斯（供 <see cref="GetRoleInfo"/>）。</summary>
    private static (bool Baiyun, bool Dls) GetSpecialMapInfo()
    {
        // 白云的窗口原本误用了达里斯的配置（g_DlsValuemin/max），改回自己的 g_BaiyunValuemin/max；
        // 下限取「固定门槛」与「配置下限」的较大值，语义对齐样本 _31915438（max(固定下限, 配置下限)）。
        bool item = false;
        bool item2 = false;
        int baiyunLow = Math.Max(BaiyunFarmFloor, Config.g_BaiyunValuemin);
        int dlsLow = Math.Max(DlsFarmFloor, Config.g_DlsValuemin);
        if (Global.g_roleInfo.Level == 115 && Global.g_roleInfo.Fram >= baiyunLow && Global.g_roleInfo.Fram <= Config.g_BaiyunValuemax && Config.g_BaiyunEnabled)
        {
            item = true;
        }
        if (Global.g_roleInfo.Level == 115 && Global.g_roleInfo.Fram >= dlsLow && Global.g_roleInfo.Fram <= Config.g_DlsValuemax && Config.g_DlsEnabled)
        {
            item2 = true;
        }
        return (Baiyun: item, Dls: item2);
    }

    /// <summary>白云谷名望固定下限（样本 DailyTaskThread.cs:1618-1622 的 44929 同源口径）。</summary>
    private const int BaiyunFarmFloor = 44929;

    /// <summary>达里斯名望固定下限（样本 DailyTaskThread.cs:1623-1627 的 34749 同源口径）。</summary>
    private const int DlsFarmFloor = 34749;

    /// <summary>职业中文名（一转名，或基础职业 + 二转名）。</summary>
    public static Tuple<string, string> GetOccupation()
    {
        int num = drv.ReadInt(Address.角色类型);
        int num2 = drv.ReadInt(Address.角色类型 + 4);
        return num switch
        {
            0 => num2 switch
            {
                1 => Tuple.Create("男鬼剑士", "剑魂"),
                2 => Tuple.Create("男鬼剑士", "鬼泣"),
                3 => Tuple.Create("男鬼剑士", "狂战士"),
                4 => Tuple.Create("男鬼剑士", "阿修罗"),
                5 => Tuple.Create("男鬼剑士", "剑影"),
                _ => Tuple.Create("男鬼剑士", ""),
            },
            1 => num2 switch
            {
                1 => Tuple.Create("女格斗家", "气功师"),
                2 => Tuple.Create("女格斗家", "散打"),
                3 => Tuple.Create("女格斗家", "街霸"),
                4 => Tuple.Create("女格斗家", "柔道家"),
                _ => Tuple.Create("女格斗家", ""),
            },
            2 => num2 switch
            {
                1 => Tuple.Create("男神枪手", "漫游枪手"),
                2 => Tuple.Create("男神枪手", "枪炮师"),
                3 => Tuple.Create("男神枪手", "机械师"),
                4 => Tuple.Create("男神枪手", "弹药专家"),
                _ => Tuple.Create("男神枪手", ""),
            },
            3 => num2 switch
            {
                1 => Tuple.Create("女魔法师", "元素师"),
                2 => Tuple.Create("女魔法师", "召唤师"),
                3 => Tuple.Create("女魔法师", "战斗法师"),
                4 => Tuple.Create("女魔法师", "魔道学者"),
                5 => Tuple.Create("女魔法师", "小魔女"),
                _ => Tuple.Create("女魔法师", ""),
            },
            4 => num2 switch
            {
                1 => Tuple.Create("男圣职者", "圣骑士"),
                2 => Tuple.Create("男圣职者", "蓝拳圣使"),
                3 => Tuple.Create("男圣职者", "驱魔师"),
                4 => Tuple.Create("男圣职者", "复仇者"),
                _ => Tuple.Create("男圣职者", ""),
            },
            5 => num2 switch
            {
                1 => Tuple.Create("女神枪手", "漫游枪手"),
                2 => Tuple.Create("女神枪手", "枪炮师"),
                3 => Tuple.Create("女神枪手", "机械师"),
                4 => Tuple.Create("女神枪手", "弹药专家"),
                5 => Tuple.Create("女神枪手", "协战师"),
                _ => Tuple.Create("女神枪手", ""),
            },
            6 => num2 switch
            {
                1 => Tuple.Create("暗夜使者", "刺客"),
                2 => Tuple.Create("暗夜使者", "死灵术士"),
                3 => Tuple.Create("暗夜使者", "忍者"),
                4 => Tuple.Create("暗夜使者", "影舞者"),
                _ => Tuple.Create("暗夜使者", ""),
            },
            7 => num2 switch
            {
                1 => Tuple.Create("男格斗家", "气功师"),
                2 => Tuple.Create("男格斗家", "散打"),
                3 => Tuple.Create("男格斗家", "街霸"),
                4 => Tuple.Create("男格斗家", "柔道家"),
                _ => Tuple.Create("男格斗家", ""),
            },
            8 => num2 switch
            {
                1 => Tuple.Create("男魔法师", "元素爆破师"),
                2 => Tuple.Create("男魔法师", "冰结师"),
                3 => Tuple.Create("男魔法师", "血法师"),
                4 => Tuple.Create("男魔法师", "逐风者"),
                5 => Tuple.Create("男魔法师", "次元行者"),
                _ => Tuple.Create("男魔法师", ""),
            },
            9 => Tuple.Create("黑暗武士", ""),
            10 => Tuple.Create("缔造者", ""),
            11 => num2 switch
            {
                1 => Tuple.Create("女鬼剑士", "驭剑士"),
                2 => Tuple.Create("女鬼剑士", "暗殿骑士"),
                3 => Tuple.Create("女鬼剑士", "契魔者"),
                4 => Tuple.Create("女鬼剑士", "流浪武士"),
                5 => Tuple.Create("女鬼剑士", "刃影"),
                _ => Tuple.Create("女鬼剑士", ""),
            },
            12 => num2 switch
            {
                1 => Tuple.Create("守护者", "精灵骑士"),
                2 => Tuple.Create("守护者", "混沌魔灵"),
                3 => Tuple.Create("守护者", "帕拉丁"),
                4 => Tuple.Create("守护者", "龙骑士"),
                _ => Tuple.Create("守护者", ""),
            },
            13 => num2 switch
            {
                1 => Tuple.Create("魔枪士", "征战者"),
                2 => Tuple.Create("魔枪士", "决战者"),
                3 => Tuple.Create("魔枪士", "狩猎者"),
                4 => Tuple.Create("魔枪士", "暗枪士"),
                _ => Tuple.Create("魔枪士", ""),
            },
            14 => num2 switch
            {
                1 => Tuple.Create("女圣职者", "圣骑士"),
                2 => Tuple.Create("女圣职者", "异端审判者"),
                3 => Tuple.Create("女圣职者", "巫女"),
                4 => Tuple.Create("女圣职者", "诱魔者"),
                _ => Tuple.Create("女圣职者", ""),
            },
            15 => num2 switch
            {
                1 => Tuple.Create("枪剑士", "暗刃"),
                2 => Tuple.Create("枪剑士", "特工"),
                3 => Tuple.Create("枪剑士", "战线佣兵"),
                4 => Tuple.Create("枪剑士", "源能专家"),
                _ => Tuple.Create("枪剑士", ""),
            },
            16 => num2 switch
            {
                1 => Tuple.Create("弓箭手", "缪斯"),
                2 => Tuple.Create("弓箭手", "旅人"),
                3 => Tuple.Create("弓箭手", "猎人"),
                4 => Tuple.Create("弓箭手", "妖护使"),
                5 => Tuple.Create("弓箭手", "奇美拉"),
                _ => Tuple.Create("弓箭手", ""),
            },
            _ => Tuple.Create("", ""),
        };
    }

    #endregion

    #region 组队、副本流程与战斗判定

    /// <summary>是否处于组队状态（<see cref="GetTeamNumberOfPeople"/> &gt; 1）。</summary>
    public static bool IsTeam()
    {
        return GetTeamNumberOfPeople() > 1;
    }

    /// <summary>周本奖励树中是否已领取指定 <paramref name="mapid"/> 的奖励（有序 map 树查找）。</summary>
    public static bool GetRewardNum(int mapid, CancellationToken token)
    {
        long tree = drv.ReadInt64(Address.周本基址);
        if (tree <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("奖励树", "根无效", 0, mapid, tree, 0L, 0L);
            return false;
        }
        long num = drv.ReadInt64(tree + 8);
        if (num <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("奖励树", "头节点无效", 0, mapid, tree, num, 0L);
            return false;
        }
        long num2 = num;
        long num3 = drv.ReadInt64(num + 8);
        if (num3 <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("奖励树", "根节点无效", 0, mapid, num, num2, num3);
            return false;
        }
        if (drv.ReadFByte(num3 + 25) == 0)
        {
            int visited = 0;
            bool reachedNil = false;
            for (int step = 0; step < 256 && !token.IsCancellationRequested; step++)
            {
                visited = step + 1;
                if (drv.ReadInt(num3 + 28) < mapid)
                {
                    num3 = drv.ReadInt64(num3 + 16);
                }
                else
                {
                    num2 = num3;
                    num3 = drv.ReadInt64(num3);
                }
                if (num3 <= 0x10000L)
                {
                    ReportWeeklyTreeAnomaly("奖励树", "坏指针", visited, mapid, num, num2, num3);
                    return false;
                }
                if (drv.ReadFByte(num3 + 25) != 0)
                {
                    reachedNil = true;
                    break;
                }
            }
            if (token.IsCancellationRequested)
            {
                return false;
            }
            if (!reachedNil)
            {
                ReportWeeklyTreeAnomaly("奖励树", "步数用尽", visited, mapid, num, num2, num3);
                return false;
            }
        }
        if (token.IsCancellationRequested)
        {
            return false;
        }
        if (num <= 0x10000L || num2 <= 0x10000L || num3 <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("奖励树", "循环后指针无效", 0, mapid, num, num2, num3);
            return false;
        }
        if (drv.ReadFByte(num2 + 25) != 0)
        {
            return false;
        }
        if (mapid < drv.ReadInt(num2 + 28))
        {
            return false;
        }
        if (num2 == num)
        {
            return false;
        }
        return drv.ReadInt(num2 + 32) != 0;
    }

    /// <summary>角色周本执行记录里 <paramref name="mapid"/> 是否仍有可执行次数。</summary>
    public static bool GetExecutionNum(int mapid, CancellationToken token)
    {
        long role = GetRolePointer();
        long chainOffset = Address.周本偏移;
        if (role <= 0x10000L || chainOffset <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("执行记录", "根链无效", 0, mapid, role, chainOffset, 0L);
            return false;
        }
        long num = drv.ReadInt64(role + chainOffset);
        if (num <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("执行记录", "头节点无效", 0, mapid, num, 0L, 0L);
            return false;
        }
        long num2 = drv.ReadInt64(num + 8);
        if (num2 <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("执行记录", "根节点无效", 0, mapid, num, num2, 0L);
            return false;
        }
        long num3 = num;
        if (drv.ReadFByte(num2 + 25) == 0)
        {
            int visited = 0;
            bool reachedNil = false;
            for (int step = 0; step < 256 && !token.IsCancellationRequested; step++)
            {
                visited = step + 1;
                if (drv.ReadInt(num2 + 28) < mapid)
                {
                    num2 = drv.ReadInt64(num2 + 16);
                }
                else
                {
                    num3 = num2;
                    num2 = drv.ReadInt64(num2);
                }
                if (num2 <= 0x10000L)
                {
                    ReportWeeklyTreeAnomaly("执行记录", "坏指针", visited, mapid, num, num2, num3);
                    return false;
                }
                if (drv.ReadFByte(num2 + 25) != 0)
                {
                    reachedNil = true;
                    break;
                }
            }
            if (token.IsCancellationRequested)
            {
                return false;
            }
            if (!reachedNil)
            {
                ReportWeeklyTreeAnomaly("执行记录", "步数用尽", visited, mapid, num, num2, num3);
                return false;
            }
        }
        if (token.IsCancellationRequested)
        {
            return false;
        }
        if (num <= 0x10000L || num2 <= 0x10000L || num3 <= 0x10000L)
        {
            ReportWeeklyTreeAnomaly("执行记录", "循环后指针无效", 0, mapid, num, num2, num3);
            return false;
        }
        return drv.ReadInt(num3 + 32) != 0;
    }

    private static DateTime _lastWeeklyTreeAnomalyLog = DateTime.MinValue;

    /// <summary>周本树查找异常限流日志（5 秒一条），用于定位坏指针/步数用尽。</summary>
    private static void ReportWeeklyTreeAnomaly(string source, string reason, int step, int mapid, long num, long num2, long num3)
    {
        if (DateTime.Now.Subtract(_lastWeeklyTreeAnomalyLog).TotalSeconds < 5.0)
        {
            return;
        }
        _lastWeeklyTreeAnomalyLog = DateTime.Now;
        ActionLog.Step("周本", "树异常",
            $"{source} {reason} mapid={mapid} step={step} num=0X{num:X} num2=0X{num2:X} num3=0X{num3:X}");
    }

    /// <summary>是否存在阻塞流程的 NPC 对话（基址标志或对话窗口已打开）。</summary>
    public static bool Ischat()
    {
        if (drv.ReadInt(Address.对话基址B) != 1 && drv.ReadInt(Address.ESC对话基址) != 1)
        {
            return IsOpenWindows(Address.对话ID);
        }
        return true;
    }

    /// <summary>
    /// 6.16 实体类型掩码下是否按「可战斗怪物」处理。
    /// </summary>
    /// <remarks>
    /// 实测：怪物 0x121、玩家 0x111、NPC 0x81、通行门 0x1021、机关 0x21。
    /// 规则：带 0x100、无 0x1000、且低字节非 0x11（玩家），比死抠 0x211/0x121 更耐版本漂移。
    /// </remarks>
    public static bool IsMonsterType(int type)
    {
        // 6.16 实测：普通怪 0x121、玩家 0x111、NPC 0x81、通行门 0x1021、机关 0x21。
        // 只要「有 0x100 位、没有 0x1000 位、且不是玩家 0x111」就按怪处理——比死抠位掩码更耐版本漂移。
        return (type & 0x1000) == 0 && (type & 0x100) != 0 && (type & 0xFF) != 0x11;
    }

    /// <summary>需普攻/技能处理的非怪物实体（可破坏机关、调律场景物件等，实测 type≈0x21）。</summary>
    public static bool IsFightObjectType(int type)
    {
        if ((type & 0x1000) != 0)
        {
            return false;
        }
        if ((type & 0xFF) == 0x11)
        {
            return false;
        }
        return (type & 0x21) == 0x21;
    }

    /// <summary>是否为可锁定的战斗目标（怪物或 <see cref="IsFightObjectType"/> 机关）。</summary>
    public static bool IsFightTargetType(int type)
    {
        return IsMonsterType(type) || IsFightObjectType(type);
    }

    /// <summary>
    /// 对象当前血量。怪物/NPC 与角色同结构，应读「当前血量」；死后「怪物血量」常仍为最大血残留。
    /// </summary>
    public static int GetFightTargetCurrentHp(long obj, int type = -1)
    {
        if (obj <= 0x10000L)
        {
            return 0;
        }
        if (type < 0)
        {
            type = drv.ReadInt(obj + Address.类型偏移);
        }
        int current = drv.ReadInt(obj + Address.当前血量);
        if (IsMonsterType(type))
        {
            return current > 0 ? current : 0;
        }
        if (current > 0)
        {
            return current;
        }
        int legacy = drv.ReadInt(obj + Address.怪物血量);
        return legacy > 0 ? legacy : 0;
    }

    /// <summary>对象是否仍视为存活（与 <see cref="IsMapCombatMonsterEntity"/> 同口径）。</summary>
    public static bool IsFightTargetAlive(long obj)
    {
        return IsMapCombatMonsterEntity(obj);
    }

    /// <summary>与 HandleBt.GetMonsterPointer 扫描口径一致（529 + 阵营 + 怪物血量），避免「活怪&gt;0 但锁不到目标」。</summary>
    public static bool IsMapCombatMonsterEntity(long obj)
    {
        if (obj <= 0x10000L)
        {
            return false;
        }
        int objectCode = drv.ReadInt(obj + Address.代码偏移);
        int type = drv.ReadInt(obj + Address.类型偏移);
        int camp = drv.ReadInt(obj + Address.阵营偏移);
        int mobHp = drv.ReadInt(obj + Address.怪物血量);
        if (objectCode == 109124255)
        {
            return mobHp > 0 && camp > 0;
        }
        if (type != 529)
        {
            return false;
        }
        if ((mobHp != 0 || Global.g_roleInfo.Type2 != "决战者") && mobHp <= 0)
        {
            return false;
        }
        return camp > 0;
    }

    /// <summary>当前房间实体表中满足 <see cref="IsMapCombatMonsterEntity"/> 的对象数量。</summary>
    public static int CountLiveMonsters()
    {
        try
        {
            long map = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
            if (map == 0L)
            {
                return 0;
            }
            long start = drv.ReadInt64(map + Address.地图开始2);
            long end = drv.ReadInt64(map + Address.地图结束2);
            if (start <= 0L || end <= start)
            {
                return 0;
            }
            int n = (int)((end - start) / 24);
            if (n <= 0 || n > 512)
            {
                return 0;
            }
            int live = 0;
            for (int i = 0; i < n; i++)
            {
                long obj = drv.ReadInt64(start + i * 24 + 16) - 48;
                if (IsMapCombatMonsterEntity(obj))
                {
                    live++;
                }
            }
            return live;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 未央分页标志（作者 FD9F2A84）：R64(R64(R64(商店基址)+选中界面偏移)+未央分页)。
    /// 返回 0 表示停在第 0 页（也就是"已是目标页"）。
    /// </summary>
    public static long GetWeiyangPage()
    {
        try
        {
            long table = drv.ReadInt64(Address.商店基址);
            if (table <= 0L)
            {
                return 0L;
            }
            long ui = drv.ReadInt64(table + Address.选中界面偏移);
            if (ui <= 0L)
            {
                return 0L;
            }
            return drv.ReadInt64(ui + Address.未央分页);
        }
        catch
        {
            return 0L;
        }
    }

    /// <summary>
    /// 未央入场票是否已经放上。12.03 随风：R64(未央窗口 + 未央入场确认_1) 再 R32(+未央入场确认_2) == 1。
    /// </summary>
    public static bool IsWeiyangEntryConfirmed()
    {
        try
        {
            if (Address.未央入场确认_1 == 0L)
            {
                return false;
            }
            long win = GetwindowPrt(Address.打开未央偏移);
            if (win <= 0x10000L)
            {
                return false;
            }
            long node = drv.ReadInt64(win + Address.未央入场确认_1);
            if (node <= 0x10000L)
            {
                return false;
            }
            return drv.ReadInt(node + Address.未央入场确认_2) == 1;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>金库「账号金库」页签索引（作者 D88576A7：材料页 = 2）。</summary>
    public const int CofferTabAccountVault = 2;

    /// <summary>
    /// 金库当前页签（0/1/2，2 = 账号金库）。
    /// 2026-12-15 W25 活体实测：地址表里的「选中金库分页」(0x1506D0530) 已失效恒 0，
    /// 现行页签字段在「金库总格」数据块 +0x4（0x1507E04BC → 0x1507E04C0），按 Tab 依次 2→0→1→2 轮转。
    /// 随风表与默认表都带「金库总格」，因此优先读 金库总格+4；不可用时才退回表内 选中金库分页。
    /// 仓库窗口未打开、读数越界或两条来源都不可用时返回 -1。
    /// </summary>
    public static int GetCofferTabPage()
    {
        try
        {
            if (!IsOpenWindows(Address.仓库ID))
            {
                return -1;
            }
            int page = ReadCofferTabPage(Address.金库总格 > 0L ? Address.金库总格 + 4L : 0L);
            if (page >= 0)
            {
                return page;
            }
            return ReadCofferTabPage(Address.选中金库分页);
        }
        catch
        {
            return -1;
        }
    }

    private static int ReadCofferTabPage(long address)
    {
        if (address <= 0L)
        {
            return -1;
        }
        try
        {
            int page = drv.ReadInt(address);
            return page >= 0 && page <= CofferTabAccountVault ? page : -1;
        }
        catch
        {
            return -1;
        }
    }

    /// <summary>
    /// 邮箱是否打开（作者 _870CD9A3：只走邮箱基址 +8，从不把邮箱当窗口ID）。
    /// </summary>
    public static bool IsMailOpen()
    {
        try
        {
            long num = drv.ReadInt64(Address.邮箱基址 + 8);
            if (num <= 0L)
            {
                return false;
            }
            int cnt = (int)((drv.ReadInt64(num + 24) - drv.ReadInt64(num + 16)) >> 3);
            return cnt + drv.ReadInt(num) + drv.ReadInt(num + 8) > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 邮箱判定：窗口表命中 或 邮箱基址判据命中（两条路径取或，防 while 卡死）。
    /// </summary>
    public static bool IsMailWindowOpen()
    {
        return IsOpenWindows(Address.邮箱ID) || IsMailOpen();
    }

    /// <summary>
    /// 窗口左上角坐标（作者 _1AADB0B1）：R64(R64(win+窗口矩形)+窗口位置X / +4)。
    /// 读不到返回 (0,0)，调用方回退硬编码坐标。
    /// </summary>
    public static CoordinateType GetWindowPosition(long windowId)
    {
        try
        {
            long win = GetwindowPrt(windowId);
            if (win <= 0L)
            {
                return new CoordinateType(0, 0);
            }
            long rect = drv.ReadInt64(win + Address.窗口矩形);
            if (rect <= 0L)
            {
                return new CoordinateType(0, 0);
            }
            int x = drv.ReadInt(rect + Address.窗口位置X);
            int y = drv.ReadInt(rect + Address.窗口位置X + 4);
            if (x <= 0 || y <= 0 || x > 4096 || y > 4096)
            {
                return new CoordinateType(0, 0);
            }
            return new CoordinateType(x, y);
        }
        catch
        {
            return new CoordinateType(0, 0);
        }
    }

    /// <summary>
    /// 6.16 <c>Data._59083097()</c>：图内是否进入「通关/结算」分支（7330EF04 case 3 首判）。
    /// 注意：不是「评分已出」——不能用评分基址+通关时间，否则 Boss 已判通关但残余怪仍在时会卡死在 PassGame。
    /// </summary>
    public static bool IsPassGame()
    {
        try
        {
            if (drv.ReadInt(GetRoomDatPointer() + Address.篝火判断) != 1)
            {
                return IsBOSSRoom();
            }
        }
        catch
        {
        }
        return false;
    }

    /// <summary>评分界面是否已有通关用时（仅 UI/日志，不驱动 BTWork 首判）。</summary>
    public static bool HasPassGameClearTime()
    {
        try
        {
            return drv.ReadInt(drv.ReadInt64(Address.评分基址) + Address.通关时间) > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>深渊系副本：100005014 以及选图里的「对影」等 100005xxx 子图（未央系 62–65 除外）。</summary>
    public static bool IsAbyssMap()
    {
        int code = GetMapCode();
        if (code == 100005014)
        {
            return true;
        }
        if (code >= 100005000 && code <= 100005099 && code != 100005062 && code != 100005063 && code != 100005064 && code != 100005065)
        {
            return true;
        }
        string name = GetMapName() ?? "";
        return name.Contains("深渊") || name.Contains("调律") || name.Contains("对影");
    }

    /// <summary>100005014 最终调律者：评分已出或翻牌结束，允许捡物/结算（房间链常为 [0,0] 非 IsBOSSRoom）。</summary>
    public static bool IsAbyssFinalMapReadyForSettlement()
    {
        if (!IsAbyssMap())
        {
            return false;
        }
        return IsPassGame() || HasPassGameClearTime() || IsFlippFinish();
    }

    /// <summary>PassGame 内环是否继续（Boss 房或深渊已通关态）。</summary>
    public static bool IsInPassGameSettlementPhase()
    {
        if (IsAbyssMap())
        {
            return IsAbyssFinalMapReadyForSettlement();
        }
        return IsBOSSRoom() && IsPassGame();
    }

    /// <summary>BTWork / PassGame：清场后再进结算；深渊用评分/翻牌态代替 BOSS 房坐标。</summary>
    public static bool ShouldEnterPassGameFlow()
    {
        if (CountLiveMonsters() > 0)
        {
            return false;
        }
        if (IsAbyssMap())
        {
            return IsAbyssFinalMapReadyForSettlement();
        }
        return IsPassGame();
    }

    /// <summary>房间门是否已开（<see cref="GetRoomStatus"/> 非 0）。</summary>
    public static bool IsOpenDoor()
    {
        return GetRoomStatus() != 0;
    }

    /// <summary>是否在城镇（能解析出有效 <see cref="GetRolePointer"/>）。</summary>
    public static bool IsTown()
    {
        return GetRolePointer() > 0;
    }

    /// <summary>角色朝向是否等于 <paramref name="ID"/>（默认 0 为朝左）。</summary>
    public static bool RoleDirectionIsLeft(int ID = 0)
    {
        return drv.ReadInt(GetRolePointer() + Address.人物方向) == ID;
    }

    /// <summary>窗口表中 <paramref name="winCode"/> 对应槽位是否已有实例（子窗口数量 &gt; 0）。</summary>
    public static bool IsOpenWindows(long winCode)
    {
        // winCode 是表里的窗口编号（0x84/0x1cf/0x504/0xc1e/0xf10 ...），不是地址。
        // 窗口表基址 = R64(商店基址)，每项 24 字节，start/end 指针在 +窗口数量 / +窗口数量+8。
        // 2026-12-04 实测：0x48D（上架拍卖页签 = 窗口组件1）在该表对应槽恒为 0，
        // 拍卖行窗口编号是 0xF10 → 传 0x48D 进来一律换成 拍卖窗口ID。
        if (winCode == Address.上架拍卖ID && Address.拍卖窗口ID > 0L)
        {
            winCode = Address.拍卖窗口ID;
        }
        if (winCode <= 0L || winCode > 0xFFFFL)
        {
            return false;
        }
        long num = 0L;
        try
        {
            long table = drv.ReadInt64(Address.商店基址);
            if (table <= 0L)
            {
                return false;
            }
            long start = drv.ReadInt64(table + winCode * 24 + Address.窗口数量);
            long end = drv.ReadInt64(table + winCode * 24 + Address.窗口数量 + 8);
            if (start <= 0L || end <= start)
            {
                return false;
            }
            num = (end - start) / 8;
        }
        catch
        {
            return false;
        }
        return num > 0L;
    }

    /// <summary>
    /// 换房判据：直接读「房间编号」槽里那个指针值。
    /// 房间对象内部结构（时间基址/门型/地形）在 6.16 已变、链是断的，
    /// 但槽本身每个房间都会换成新对象，用它做「真的进下一个房间了」的判断最可靠。
    /// </summary>
    public static long GetRoomKey()
    {
        try
        {
            return drv.ReadInt64(Address.房间编号);
        }
        catch
        {
            return 0L;
        }
    }

    /// <summary>当前房网格坐标是否与 BOSS 房坐标一致；任一为 (0,0) 时保守返回 false。</summary>
    public static bool IsBOSSRoom()
    {
        CoordinateType currentRoomCoordinate = GetCurrentRoomCoordinate();
        CoordinateType bossCoordinate = GetBossCoordinate();
        // 6.16 房间链断裂时两边都会是 (0,0)；此时「相等」不能当作「在 BOSS 房」，
        // 否则 PassGame 会接管整轮流程导致空转 —— 数据拿不到时保守返回 false。
        if ((currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0) || (bossCoordinate.X == 0 && bossCoordinate.Y == 0))
        {
            return false;
        }
        if (currentRoomCoordinate.X == bossCoordinate.X)
        {
            return currentRoomCoordinate.Y == bossCoordinate.Y;
        }
        return false;
    }

    /// <summary>角色当前动作 ID 是否等于 <paramref name="ID"/>（默认 14）。</summary>
    public static bool IsSpecifiedAction(int ID = 14)
    {
        return drv.ReadInt(GetRolePointer() + Address.动作ID) == ID;
    }

    /// <summary>是否在施放技能中（动作 ID 不在 <c>roleSteta</c> 白名单）。</summary>
    public static bool IsSkilling()
    {
        int value = drv.ReadInt(GetRolePointer() + Address.动作ID);
        return !roleSteta.Contains(value);
    }

    /// <summary>是否处于翻牌阶段。</summary>
    public static bool IsFlipping()
    {
        return drv.ReadFByte(drv.ReadInt64(Address.商店基址) + Address.翻牌判断偏移) == 1;
    }

    /// <summary>翻牌/篝火结算是否已结束（篝火判断为 0）。</summary>
    public static bool IsFlippFinish()
    {
        return drv.ReadInt(GetRoomDatPointer() + Address.篝火判断) == 0;
    }

    /// <summary>仓库 UI 是否选中「角色仓库」分页（非账号金库）。</summary>
    public static bool IsSelectedWarehouse()
    {
        int num = -1;
        long num2 = drv.ReadInt64(Address.选中仓库基址) + Address.选中仓库偏移1;
        int num3 = 1;
        num = (((drv.ReadInt64(num2 + Address.选中仓库偏移2 * 2) & num3) != 0L) ? 1 : 0);
        return num == 1;
    }

    /// <summary>背包已用格占格数比例是否高于 <paramref name="percent"/>%。</summary>
    public static bool GetBKNumber(int percent)
    {
        int num = 0;
        int backpackGrid = GetBackpackGrid();
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
        for (int i = 0; i < backpackGrid; i++)
        {
            if (drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64) > 0)
            {
                num++;
            }
        }
        return num / backpackGrid * 100 > percent;
    }

    /// <summary>脚下是否有可拾取物（脚下物品指针非 0）。</summary>
    public static bool IsUnderGoods()
    {
        return drv.ReadInt64(GetRolePointer() + Address.脚下物品_2) > 0;
    }

    /// <summary>副本 <paramref name="mapid"/> 与当前大城镇区域是否匹配（未央/深渊等硬编码白名单）。</summary>
    public static bool IsSpecifiedRegion(int mapid)
    {
        int bigTownArea = GetBigTownArea();
        if (mapid == 100003297 && (bigTownArea == 78 || bigTownArea == 76))
        {
            return true;
        }
        if ((mapid == 100005014 || mapid == 100005067 || mapid == 100005062 || mapid == 100005063 || mapid == 100005064 || mapid == 100005065) && bigTownArea == 241)
        {
            return true;
        }
        if ((mapid == 100004138 || mapid == 100004145 || mapid == 100004144 || mapid == 100004139) && bigTownArea == 210)
        {
            return true;
        }
        if ((mapid == 100004140 || mapid == 100004141) && bigTownArea == 211)
        {
            return true;
        }
        return false;
    }

    /// <summary>技能栏偏移 <paramref name="address"/> 处是否已学会对应技能（指针非 0）。</summary>
    public static bool IsSpecifiedToPointer(long address)
    {
        long num = drv.ReadInt64(drv.ReadInt64(GetRolePointer() + Address.技能栏) + Address.技能栏偏移);
        return drv.ReadInt64(num + address) > 0;
    }

    /// <summary>技能 <paramref name="skillPtr"/> 是否不在冷却（<see cref="GetSkillCD"/> 为 0）。</summary>
    public static bool IsSpecifiedToOK(long skillPtr)
    {
        if (GetSkillCD(skillPtr) == 0)
        {
            return true;
        }
        return false;
    }

    /// <summary>快捷栏第 <paramref name="randNum"/> 格对应技能是否冷却结束。</summary>
    public static bool IsSkillFinish(long randNum)
    {
        if (randNum > 5)
        {
            randNum++;
        }
        long num = drv.ReadInt64(drv.ReadInt64(GetRolePointer() + Address.技能栏) + Address.技能栏偏移);
        switch (num)
        {
            case 0L:
                return false;
            case -16L:
                return false;
            default:
                {
                    long num2 = drv.ReadInt64(num + randNum * 24 + 16) - 16;
                    if (num2 <= 0)
                    {
                        return false;
                    }
                    return GetSkillCD(num2) == 0;
                }
        }
    }

    /// <summary>背包是否存在带推荐标记的装备（字段 2176 == 1）。</summary>
    public static bool iSRecommendedEquipment()
    {
        long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
        for (int i = 0; i < 56; i++)
        {
            long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
            if (num2 != 0L)
            {
                int num3 = drv.ReadInt(num2 + 2176);
                drv.ReadInt(num2 + 2252);
                if (num3 == 1)
                {
                    return true;
                }
            }
        }
        return false;
    }

    #endregion

}
