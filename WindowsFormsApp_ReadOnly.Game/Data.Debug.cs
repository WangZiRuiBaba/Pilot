using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 调试用的遍历输出。
/// </summary>
internal partial class Data
{

    #region 调试遍历（日志/专家模式）

    /// <summary>调试：打印城镇内其他玩家名称与坐标。</summary>
    public static void RoleInformation()
    {
        long num = GetRolePtr();
        if (num == 0L)
        {
            return;
        }
        long num2 = drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(num + Address.城镇指针偏移) + Address.区域指针偏移) + Address.城镇首);
        long townEnd = drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(num + Address.城镇指针偏移) + Address.区域指针偏移) + Address.城镇尾);
        int num3 = SpanCountOrZero(num2, townEnd, 24);
        for (int i = 0; i < num3; i++)
        {
            long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
            if (drv.ReadInt(num4 + Address.城镇对象类型) == 18)
            {
                long num5 = drv.ReadInt64(num4 + Address.玩家信息);
                string arg = drv.ReadString(num5 + Address.玩家名称偏移);
                int num6 = drv.ReadInt(num4 + Address.城镇对象X);
                int num7 = drv.ReadInt(num4 + Address.城镇对象Y);
                Console.WriteLine($"玩家坐标X：{num6}   Y：{num7} 玩家名称：{arg} ");
            }
        }
    }

    /// <summary>调试：遍历当前房间实体表并输出类型/代码/名称/坐标。</summary>
    public static void TraversalCopyInfo()
    {
        long num = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
        long num2 = drv.ReadInt64(num + Address.地图开始2);
        long num3 = drv.ReadInt64(num + Address.地图结束2);
        int copyCount = SpanCountOrZero(num2, num3, 24);
        for (int i = 0; i < copyCount; i++)
        {
            long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
            if (num4 != 0L)
            {
                CoordinateType objectCoordinate = GetObjectCoordinate(num4);
                int num5 = drv.ReadInt(num4 + Address.类型偏移);
                int num6 = drv.ReadInt(num4 + Address.物品代码);
                string text = drv.ReadString(num4 + Address.名称偏移, 56);
                string text2 = drv.ReadString(drv.ReadInt64(num4 + Address.地面物品) + Address.物品名称, 100, goods: true);
                Console.WriteLine($"类型:{num5},代码:{num6},名称:{text},名称:{text2},坐标:{objectCoordinate.ToString()}");
            }
        }
    }

    /// <summary>调试：遍历地面掉落；<paramref name="isprint"/> 为 true 时仅输出类型 289。</summary>
    public static void TraversalGoods(bool isprint = true)
    {
        long num = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
        long num2 = drv.ReadInt64(num + Address.地图开始2);
        long num3 = drv.ReadInt64(num + Address.地图结束2);
        int goodsCount = SpanCountOrZero(num2, num3, 24);
        for (int i = 0; i < goodsCount; i++)
        {
            long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
            int num5 = drv.ReadInt(num4 + Address.类型偏移);
            int num6 = drv.ReadInt(num4 + Address.物品代码);
            if (!isprint || num5 == 289)
            {
                string arg = drv.ReadString(drv.ReadInt64(num4 + Address.地面物品) + Address.物品名称, 100, goods: true);
                Console.WriteLine($"类型:{num5},代码:{num6},名称:{arg}");
            }
        }
    }

    /// <summary>调试：遍历怪物实体；<paramref name="isTrue"/> 为 true 时仅输出阵营与血量有效的对象。</summary>
    public static void TraversalMonster(bool isTrue = true)
    {
        long num = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
        long num2 = drv.ReadInt64(num + Address.地图开始2);
        long num3 = drv.ReadInt64(num + Address.地图结束2);
        int monsterCount = SpanCountOrZero(num2, num3, 24);
        for (int i = 0; i < monsterCount; i++)
        {
            // 同 HandleBt.GetMonsterPointer：元素+16 就是 对象+48，不要再解一次引用
            long num4 = drv.ReadInt64(num2 + i * 24 + 16) - 48;
            if (num4 == 0L)
            {
                continue;
            }
            int num5 = drv.ReadInt(num4 + Address.类型偏移);
            int num6 = drv.ReadInt(num4 + Address.代码偏移);
            int num7 = drv.ReadInt(num4 + Address.阵营偏移);
            int num8 = drv.ReadInt(num4 + Address.怪物血量);
            string text = drv.ReadString(num4 + Address.名称偏移, 56);
            CoordinateType objectCoordinate = GetObjectCoordinate(num4);
            if (isTrue)
            {
                if (num7 > 0 && num8 > 0)
                {
                    Log.ToMainWarning($"代码:{num6},名称:{text},坐标:{objectCoordinate.ToString()},阵营:{num7},血量:{num8},类型:{num5}");
                }
            }
            else
            {
                Log.ToMainWarning($"代码:{num6},名称:{text},坐标:{objectCoordinate.ToString()},阵营:{num7},血量:{num8},类型:{num5}");
            }
        }
    }

    /// <summary>调试：输出技能栏内各技能的判断/禁用/等级/状态。</summary>
    public static void TraversalSkill_B()
    {
        long num = drv.ReadInt64(GetRolePointer() + Address.技能栏);
        long num2 = drv.ReadInt64(num + Address.技能栏偏移);
        long num3 = drv.ReadInt64(num + Address.技能栏偏移 + 8);
        int skillCount = SpanCountOrZero(num2, num3, 24);
        for (int i = 0; i < skillCount; i++)
        {
            long num4 = num2 + i * 24;
            if (num4 != 0L)
            {
                num = drv.ReadInt64(num4 + 16) - 16;
                if (num != 0L)
                {
                    string text = drv.ReadString(num + Address.技能名称, 56);
                    long num5 = drv.ReadInt64(num + Address.技能判断);
                    long num6 = drv.ReadInt64(num + Address.技能禁用);
                    long num7 = drv.ReadInt64(num + Address.技能等级);
                    long num8 = drv.ReadInt64(num + Address.技能状态);
                    Console.WriteLine($"状态{num8} 等级{num7} 禁用{num6} 判断{num5} 名称:{text}");
                }
            }
        }
    }

    /// <summary>调试：输出当前商店窗口商品名称与价格。</summary>
    public static void TraversalShop()
    {
        long num = GetwindowPrt(Address.商店ID);
        long num2 = drv.ReadInt64(num + Address.商店开始);
        long num3 = drv.ReadInt64(num + Address.商店结束) - num2;
        if (num3 > 100)
        {
            return;
        }
        for (int i = 0; i < num3 / 32; i++)
        {
            long num4 = drv.ReadInt64(num2 + i * 32 + 24);
            if (num4 != 0L)
            {
                string arg = drv.ReadString(num4 + Address.物品名称, 56);
                int num5 = drv.ReadInt(num4 + 200);
                Console.WriteLine($"名称:{arg},价格:{num5}");
            }
        }
    }

    /// <summary>调试：按分页索引 <paramref name="index"/> 输出背包物品详情，可按 <paramref name="goodname"/> 过滤。</summary>
    public static void TraversalBackpack_B(int index, string goodname)
    {
        int num = 0;
        switch (index)
        {
            case 0:
                num = 72;
                break;
            case 1:
                num = 520;
                break;
            case 2:
                num = 968;
                break;
            case 3:
                num = 1864;
                break;
            case 4:
                num = 1416;
                break;
            case 5:
                num = 2904;
                break;
            case 6:
                num = 2952;
                break;
        }
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + num;
        for (int i = 0; i < 56; i++)
        {
            long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
            if (num3 > 0)
            {
                string text = drv.ReadString(num3 + Address.物品名称, 56);
                if (string.IsNullOrEmpty(goodname) || text.Contains(goodname))
                {
                    int num4 = drv.ReadInt(num3 + Address.装备名望);
                    int num5 = drv.ReadInt(num3 + Address.数量偏移);
                    int num6 = drv.ReadInt(num3 + Address.装备红字);
                    int num7 = drv.ReadInt(num3 + Address.物品代码);
                    int num8 = drv.ReadInt(num3 + Address.物品交易类型);
                    int num9 = drv.ReadInt(num3 + Address.装备品级);
                    Console.WriteLine($"品级:{num9},红字:{num6},名望:{num4},交易:{num8},名称:{text},代码:{num7},数量:{num5},位置:{i}");
                }
            }
        }
    }

    /// <summary>当前副本地图宽高（读地图边距结构）。</summary>
    private static CoordinateType GetMapSize()
    {
        long num = drv.ReadInt64(Address.地图边距);
        int x = drv.ReadInt(num + Address.地图宽度);
        int y = drv.ReadInt(num + Address.地图高度);
        return new CoordinateType(x, y);
    }

    /// <summary>房间内可破坏建筑/障碍列表（类型 33 或代码 1057）。</summary>
    public static List<BuildingType> GetObstacleInfo()
    {
        List<BuildingType> list = new List<BuildingType>();
        CoordinateType coordinateType = default(CoordinateType);
        int num = 0;
        int num2 = 0;
        long num3 = drv.ReadInt64(GetRolePointer() + Address.地图偏移);
        long num4 = drv.ReadInt64(num3 + Address.地图开始2);
        long num5 = drv.ReadInt64(num3 + Address.地图结束2);
        int obstacleCount = SpanCountOrZero(num4, num5, 24);
        for (int i = 0; i < obstacleCount; i++)
        {
            long num6 = drv.ReadInt64(drv.ReadInt64(num4 + i * 24) + 16) - 48;
            if (num6 != 0L)
            {
                int num7 = drv.ReadInt(num6 + Address.类型偏移);
                int num8 = drv.ReadInt(num6 + Address.类型偏移 + 4);
                if ((drv.ReadInt(num6 + Address.代码偏移) == 1057 && num7 == 33) || num8 == 33)
                {
                    coordinateType = GetObjectCoordinate(num6);
                    num2 = drv.ReadInt(num6 + Address.代码偏移 + 24);
                    num = drv.ReadInt(num6 + Address.代码偏移 + 28);
                    list.Add(new BuildingType(coordinateType.X, coordinateType.Y, num, num2));
                }
            }
        }
        return list;
    }

    /// <summary>地形栅格中值为 0 的不可走单元，转换为世界坐标集合（寻路用）。</summary>
    public static HashSet<CoordinateType> GetBbstacleInfo()
    {
        HashSet<CoordinateType> hashSet = new HashSet<CoordinateType>();
        CoordinateType mapSize = GetMapSize();
        CoordinateType coordinateType = default(CoordinateType);
        long num = drv.ReadInt64(drv.ReadInt64(drv.ReadInt64(Address.房间编号) + Address.时间基址) + Address.地形偏移);
        long num2 = drv.ReadInt64(num + Address.地形开始);
        int num3 = SpanCountOrZero(num2, drv.ReadInt64(num + Address.地形结束), 32);
        if (num3 == 0)
        {
            return hashSet;
        }
        coordinateType.Y = mapSize.Y / num3;
        for (int i = 0; i < num3; i++)
        {
            long num4 = num2 + i * 32;
            long num5 = drv.ReadInt64(num4 + 8);
            int num6 = SpanCountOrZero(num5, drv.ReadInt64(num4 + 16), 4);
            if (num6 == 0)
            {
                continue;
            }
            coordinateType.X = mapSize.X / num6;
            for (int j = 0; j < num6; j++)
            {
                if (drv.ReadInt(num5 + j * 4) == 0)
                {
                    hashSet.Add(new CoordinateType
                    {
                        X = coordinateType.X * j,
                        Y = coordinateType.Y * i
                    });
                }
            }
        }
        return hashSet;
    }

    #endregion

}
