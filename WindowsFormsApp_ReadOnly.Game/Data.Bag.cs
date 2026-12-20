using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 背包、快捷栏和金库的读取。
/// </summary>
internal partial class Data
{

    #region 背包读链与快捷栏

    /// <summary>背包 inner：R64(R64(背包基址)+物品栏偏移)，与 InventoryProbe 一致。</summary>
    private static long GetBagInventoryInner()
    {
        if (Address.背包基址 <= 0L)
        {
            return 0L;
        }
        long holder = drv.ReadInt64(Address.背包基址);
        if (holder <= 0L)
        {
            return 0L;
        }
        long barOff = Address.物品栏偏移 > 0L ? Address.物品栏偏移 : Address.背包指针;
        if (barOff <= 0L)
        {
            barOff = 0xA8;
        }
        return drv.ReadInt64(holder + barOff);
    }

    /// <summary>格槽 → 物品对象（快捷栏/背包分页通用，对齐 DxfBaseFinder ItemObj）。</summary>
    private static long TryResolveInventoryItem(long arrBase, int index)
    {
        long slotPtr = drv.ReadInt64(arrBase + (long)index * 8L);
        if (slotPtr < 64L)
        {
            return 0L;
        }
        long obj = drv.ReadInt64(slotPtr - 64);
        if (obj <= 0x10000L)
        {
            obj = slotPtr - 64;
        }
        return obj > 0x10000L ? obj : 0L;
    }

    /// <summary>快捷栏第 index 格（0~5）：物品代码与数量（红玫瑰刷图策略等）。</summary>
    public static (int code, int count) GetRoseInfo(int index)
    {
        if ((uint)index > 5u)
        {
            return (0, 0);
        }
        long inner = GetBagInventoryInner();
        if (inner <= 0L)
        {
            return (0, 0);
        }
        long quickBase = Address.物品栏1 > 0L ? Address.物品栏1 : 24L;
        long itemObj = TryResolveInventoryItem(inner + quickBase, index);
        if (itemObj <= 0L)
        {
            return (0, 0);
        }
        int item = drv.ReadInt(itemObj + Address.物品代码);
        int item2 = drv.ReadInt(itemObj + Address.数量偏移);
        return (code: item, count: item2);
    }

    #endregion

    #region 背包遍历与金库

    /// <summary>
    /// 按分页 <paramref name="Pos"/> 与名称子串 <paramref name="Name"/> 查找物品。
    /// <paramref name="Type"/>：1=物品代码，2=数量，3=格索引；<paramref name="IsDeal"/> 为 true 时排除不可交易。
    /// </summary>
    public static int TraversalBackpack(string Name, string Pos, int Type, bool IsDeal = false)
    {
        int num = 0;
        if (Pos == "装备")
        {
            num = 72;
        }
        if (Pos == "消耗品")
        {
            num = 520;
        }
        if (Pos == "材料")
        {
            num = 968;
        }
        if (Pos == "副职业")
        {
            num = 1864;
        }
        if (Pos == "任务")
        {
            num = 1416;
        }
        if (Pos == "晶块")
        {
            num = 2904;
        }
        if (Pos == "灵魂")
        {
            num = 2952;
        }
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + num;
        for (int i = 0; i < 56; i++)
        {
            long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
            if (num3 != 0L && (!IsDeal || drv.ReadInt(num3 + Address.物品交易类型) != 0) && drv.ReadString(num3 + Address.物品名称, 56).Contains(Name))
            {
                switch (Type)
                {
                    case 1:
                        return drv.ReadInt(num3 + Address.物品代码);
                    case 2:
                        return drv.ReadInt(num3 + Address.数量偏移);
                    case 3:
                        return i;
                }
            }
        }
        return -1;
    }

    /// <summary>材料分页中含 <paramref name="Name"/>（且不含「灾厄」）的物品数量合计。</summary>
    public static int TraverseName_Backpack(string Name)
    {
        int num = 0;
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 968;
        for (int i = 0; i < 56; i++)
        {
            long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
            if (num3 != 0L)
            {
                string text = drv.ReadString(num3 + Address.物品名称, 56);
                if (!text.Contains("灾厄") && text.Contains(Name))
                {
                    num += drv.ReadInt(num3 + Address.数量偏移);
                }
            }
        }
        return num;
    }

    /// <summary>快捷栏 6 格中含 <paramref name="Name"/> 的物品数量合计。</summary>
    public static int TraverseName_Inventory(string Name)
    {
        int num = 0;
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移);
        long quickBase = Address.物品栏1 > 0L ? Address.物品栏1 : 24L;
        for (int i = 0; i < 6; i++)
        {
            long num3 = TryResolveInventoryItem(num2 + quickBase, i);
            if (num3 != 0L)
            {
                string text = drv.ReadString(num3 + Address.物品名称, 56);
                if (!text.Contains("灾厄") && text.Contains(Name))
                {
                    num += drv.ReadInt(num3 + Address.数量偏移);
                }
            }
        }
        return num;
    }

    /// <summary>全背包按名称精确匹配 <paramref name="Name"/> 的第一格数量。</summary>
    public static int NameToTraversalBackpack(string Name)
    {
        long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移);
        if (num == 0L)
        {
            return 0;
        }
        for (int i = 0; i < 484; i++)
        {
            long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
            if (num2 != 0L && drv.ReadString(num2 + Address.物品名称, 56) == Name)
            {
                return drv.ReadInt(num2 + Address.数量偏移);
            }
        }
        return 0;
    }

    /// <summary>快捷栏 + 材料分页对 <paramref name="Name"/> 的数量求和。</summary>
    public static int MaterialToTraversalBackpack(string Name)
    {
        int num = 0;
        int num2 = TraverseName_Inventory(Name);
        if (num2 > 0)
        {
            num += num2;
        }
        int num3 = TraverseName_Backpack(Name);
        if (num3 > 0)
        {
            num += num3;
        }
        return num;
    }

    /// <summary>在指定背包分页 <paramref name="indexname"/> 中找名称含 <paramref name="goodsname"/> 的格，返回 VNC 像素坐标。</summary>
    public static CoordinateType GetBackpackGoodsCoordinate(string goodsname, string indexname)
    {
        int num = 0;
        int backpackGrid = GetBackpackGrid();
        CoordinateType result = default(CoordinateType);
        if (indexname == "装备")
        {
            num = 72;
        }
        if (indexname == "消耗品")
        {
            num = 520;
        }
        if (indexname == "材料")
        {
            num = 968;
        }
        if (indexname == "副职业")
        {
            num = 1864;
        }
        if (indexname == "任务")
        {
            num = 1416;
        }
        long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + num;
        for (int i = 0; i < 56; i++)
        {
            long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
            if (num3 != 0L && drv.ReadString(num3 + Address.物品名称, 56).Contains(goodsname))
            {
                if (backpackGrid == 32)
                {
                    GameCoor.背包起始 = new CoordinateType(630, 326);
                }
                if (backpackGrid == 40)
                {
                    GameCoor.背包起始 = new CoordinateType(630, 320);
                }
                if (backpackGrid == 48)
                {
                    GameCoor.背包起始 = new CoordinateType(630, 314);
                }
                if (backpackGrid == 56)
                {
                    GameCoor.背包起始 = new CoordinateType(630, 308);
                }
                return new CoordinateType(GameCoor.背包起始.X + i % 8 * 30, GameCoor.背包起始.Y + i / 8 * 30);
            }
        }
        return result;
    }

    #endregion

}
