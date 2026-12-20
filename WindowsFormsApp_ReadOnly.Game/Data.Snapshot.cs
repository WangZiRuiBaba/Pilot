using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 角色快照和界面点击坐标的计算。
/// </summary>
internal partial class Data
{

    #region 角色快照、快捷栏与 VNC UI 坐标

    /// <summary>
    /// 聚合当前角色一轮自动化所需的内存字段与 VNC 点击坐标，写入 <see cref="Global.g_roleInfo"/>。
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>数值：名望、等级、金币、背包格数、吃药阈值 <see cref="Config.g_HealthPercent"/></item>
    /// <item>策略：快捷栏 0 号格红玫瑰 <see cref="GetRoseInfo"/>；白云/达里斯 <see cref="GetSpecialMapInfo"/></item>
    /// <item>坐标：按 <see cref="Address.负重基址"/> 档位选择背包/装备库/未央按钮像素点（非内存物品数据）</item>
    /// </list>
    /// </remarks>
    public static InfoType GetRoleInfo()
    {
        InfoType result = new InfoType
        {
            Fram = GetRoleFarm(),
            Level = GetRoleLevel()
        };
        (int, int) roseInfo = GetRoseInfo(0);
        Tuple<string, string> occupation = GetOccupation();
        result.Money = GetBackpackGold();
        result.Grid = GetBackpackGrid();
        (bool, bool) specialMapInfo = GetSpecialMapInfo();
        result.RCode = roseInfo.Item1;
        result.RNum = roseInfo.Item2;
        result.Baiyun = specialMapInfo.Item1;
        result.Dls = specialMapInfo.Item2;
        result.Type1 = occupation.Item1;
        result.Type2 = occupation.Item2;
        result.Knapsack = GetBackpackCoordinate();
        result.Equipment = GetEquipmentCoordinate();
        result.FJButton = GetFJButtonCoordinate();
        result.YRButton = GetYuRongCoordinate();
        result.Blood = (int)((float)GetRoleMaxBlood() * ((float)Config.g_HealthPercent / 100f));
        return result;
    }

    /// <summary>装备库按钮在 800×600 兼容窗口下的像素坐标（随负重扩展档位 0~3 上移）。</summary>
    public static CoordinateType GetEquipmentCoordinate()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => new CoordinateType(558, 88),
            1 => new CoordinateType(558, 80),
            2 => new CoordinateType(558, 72),
            3 => new CoordinateType(558, 66),
            _ => default(CoordinateType),
        };
    }

    /// <summary>未央「分解」按钮坐标（<see cref="HandleWy"/> 使用）。</summary>
    public static CoordinateType GetFJButtonCoordinate()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => new CoordinateType(467, 424),
            1 => new CoordinateType(467, 416),
            2 => new CoordinateType(467, 408),
            3 => new CoordinateType(467, 400),
            _ => default(CoordinateType),
        };
    }

    /// <summary>背包第一格左上角；其它格 <c>+ (col*30, row*30)</c>。</summary>
    public static CoordinateType GetBackpackCoordinate()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => new CoordinateType(630, 326),
            1 => new CoordinateType(630, 320),
            2 => new CoordinateType(630, 314),
            3 => new CoordinateType(630, 308),
            _ => default(CoordinateType),
        };
    }

    /// <summary>玉荣穿戴/未央背包相关 UI 锚点。</summary>
    public static CoordinateType GetYuRongCoordinate()
    {
        return drv.ReadInt(Address.负重基址) switch
        {
            0 => new CoordinateType(630, 87),
            1 => new CoordinateType(630, 80),
            2 => new CoordinateType(630, 75),
            3 => new CoordinateType(630, 66),
            _ => default(CoordinateType),
        };
    }

    /// <summary>房间网格上的当前房坐标 (X,Y)。</summary>
    public static CoordinateType GetCurrentRoomCoordinate()
    {
        CoordinateType result = default(CoordinateType);
        long roomDatPointer = GetRoomDatPointer();
        result.X = drv.ReadInt(roomDatPointer + Address.当前房间X);
        result.Y = drv.ReadInt(roomDatPointer + Address.当前房间Y);
        return result;
    }

    /// <summary>房间网格上的 BOSS 房坐标 (X,Y)。</summary>
    public static CoordinateType GetBossCoordinate()
    {
        CoordinateType result = default(CoordinateType);
        long roomDatPointer = GetRoomDatPointer();
        result.X = drv.ReadInt(roomDatPointer + Address.BOSS房间X);
        result.Y = drv.ReadInt(roomDatPointer + Address.BOSS房间Y);
        return result;
    }

    /// <summary>金库/账号仓库 UI 上「账号栏」与「存入」按钮像素坐标（随格子数垂直居中）。</summary>
    public static (CoordinateType Account, CoordinateType Save) GetAccountCoordinate(int num, bool vault)
    {
        int num2 = 1;
        if (num >= 88)
        {
            num = 88;
            num2 = 0;
        }
        int num3 = (vault ? 145 : 130);
        int num4 = (num / 8 + num2) * 30;
        int num5 = num3 + num4;
        int num6 = (600 - num5) / 2;
        int num7 = num6 + num5;
        return (Account: new CoordinateType(370, num6 + 10), Save: new CoordinateType(415, num7 - 15 - 60));
    }

    #endregion

}
