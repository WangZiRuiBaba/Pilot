using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 窗口、仓库和游戏状态的读取。
/// </summary>
internal partial class Data
{

    #region 窗口、仓库与游戏状态

    /// <summary>
    /// 获取当前窗口ID
    /// 通过读取商店基址和界面偏移来获取当前打开的窗口ID
    /// </summary>
    /// <returns>窗口ID，失败返回0</returns>
    public static int GetWindowsID()
    {
        try
        {
            long num = drv.ReadInt64(Address.商店基址);
            if (num == 0L)
            {
                return 0;
            }
            long num2 = drv.ReadInt64(num + Address.选中界面偏移);
            if (num2 == 0L)
            {
                return 0;
            }
            // 2026-10-25：作者 D30FAC10 是 R64(选中界面偏移) + 40（0x28），旧代码写 32。
            // 先用 40，读空再退回 32，两边都留活口。
            long num3 = drv.ReadInt64(num2 + 40);
            if (num3 == 0L)
            {
                num3 = drv.ReadInt64(num2 + 32);
            }
            if (num3 == 0L)
            {
                return 0;
            }
            return drv.ReadInt(num3);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 获取仓库格子数量
    /// </summary>
    /// <returns>仓库格子数量，失败返回0</returns>
    public static int GetWarehouseGrid()
    {
        long num = GetwindowPrt(Address.仓库ID);
        if (num > 0)
        {
            return drv.ReadInt(num + Address.仓库数量偏移);
        }
        return 0;
    }

    /// <summary>
    /// 获取总格子数（金库总格）
    /// </summary>
    /// <returns>总格子数</returns>
    public static int GetTotalGrid()
    {
        return drv.ReadInt(Address.金库总格);
    }

    /// <summary>
    /// 获取队伍人数
    /// </summary>
    /// <returns>队伍人数</returns>
    public static int GetTeamNumberOfPeople()
    {
        long off = Address.组队人数 > 0 ? Address.组队人数 : 0x78;
        return drv.ReadInt(drv.ReadInt64(Address.组队基址) + off);
    }

    /// <summary>
    /// 获取游戏状态
    /// </summary>
    /// <returns>游戏状态值</returns>
    // 25ms 线程内缓存：搬砖主循环每轮要读状态 3~5 次（Work 开头一次、每条日志附带一次），
    // 每次都是一趟 DMA 读（几毫秒到几十毫秒），叠加起来让一轮循环拖到 150ms+，表现就是走位一顿一顿。
    // 25ms 对游戏状态来说足够新鲜（状态只在读条/过图时跳变），按线程隔离避免 GUI 线程读到旧值。
    [ThreadStatic] private static int _gameStatusCache;
    [ThreadStatic] private static int _gameStatusTick;

    public static int GetGameStatus()
    {
        int now = Environment.TickCount;
        if (_gameStatusTick != 0 && (uint)(now - _gameStatusTick) < 25)
        {
            return _gameStatusCache;
        }
        _gameStatusCache = drv.ReadInt(Address.游戏状态);
        _gameStatusTick = now;
        return _gameStatusCache;
    }

    /// <summary>
    /// 获取房间状态
    /// 通过读取玩家基址和房间状态偏移来获取
    /// </summary>
    /// <returns>房间状态值</returns>
    [ThreadStatic] private static int _roomStatusCache;
    [ThreadStatic] private static int _roomStatusTick;

    /// <summary>
    /// 获取房间状态（门是否开）。三级指针链，主循环每轮都要问，做 120ms 线程内缓存。
    /// </summary>
    public static int GetRoomStatus()
    {
        int now = Environment.TickCount;
        if (_roomStatusTick != 0 && (uint)(now - _roomStatusTick) < 120)
        {
            return _roomStatusCache;
        }
        _roomStatusCache = drv.ReadInt(drv.ReadInt64(drv.ReadInt64(Address.玩家基址) + Address.房间状态_1) + Address.房间状态_2);
        _roomStatusTick = now;
        return _roomStatusCache;
    }

    /// <summary>
    /// 获取通关次数
    /// </summary>
    /// <returns>通关次数</returns>
    public static int GetPassGameNumber()
    {
        return drv.ReadInt(Address.通关次数);
    }

    /// <summary>
    /// 获取通关状态（篝火判断）
    /// </summary>
    /// <returns>通关状态值</returns>
    public static int GetPassGameStatus()
    {
        return drv.ReadInt(GetRoomDatPointer() + Address.篝火判断);
    }

    #endregion

}
