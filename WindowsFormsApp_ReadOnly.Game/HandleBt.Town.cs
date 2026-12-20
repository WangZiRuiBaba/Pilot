using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 领奖、选角、城镇移动、取款和传送。
/// </summary>
internal partial class HandleBt
{

    /// <summary>W42：城镇连续未进图轮数上限；达到即熔断退出本轮（记日志 + 冷却），避免入口异常时城镇空转。</summary>
    internal const int TownNoEnterLimit = 5;

    /// <summary>W42：城镇未进图熔断后的冷却毫秒。</summary>
    internal const int TownNoEnterCooldownMs = 2000;

    /// <summary>W42：当前连续未进图轮数（仅由 <see cref="RegisterTownNoEnterRound"/> 在城镇尝试结束后累加）。</summary>
    private static int _townNoEnterRounds;

    /// <summary>W42：上一轮未进图的目标图；目标变化时从 1 重新计。</summary>
    private static int _townNoEnterMapId = int.MinValue;

    /// <summary>W42：城镇连续未进图熔断判定纯函数：连续轮数达到上限且仍在城镇(状态 1) → 熔断。</summary>
    internal static bool ShouldAbortTownOnNoEnter(int consecutiveNoEnterRounds, int gameStatus)
    {
        return consecutiveNoEnterRounds >= TownNoEnterLimit && gameStatus == 1;
    }

    /// <summary>
    /// W42：一轮城镇尝试结束登记：仍在城镇(状态 1)则同目标累加、换目标从 1 计；
    /// 已进选图/读条/副本(状态≠1)则清零。
    /// </summary>
    internal static void RegisterTownNoEnterRound(int mapId, int gameStatusAfterRound)
    {
        if (gameStatusAfterRound == 1)
        {
            _townNoEnterRounds = _townNoEnterMapId == mapId ? _townNoEnterRounds + 1 : 1;
            _townNoEnterMapId = mapId;
        }
        else
        {
            ResetTownNoEnterRounds();
        }
    }

    /// <summary>W42：清零城镇未进图计数。</summary>
    internal static void ResetTownNoEnterRounds()
    {
        _townNoEnterRounds = 0;
        _townNoEnterMapId = int.MinValue;
    }

    /// <summary>W42：当前连续未进图轮数（日志/自测读取）。</summary>
    internal static int TownNoEnterRounds
    {
        get { return _townNoEnterRounds; }
    }

    /// <summary>
    /// 领取奖励
    /// 打开畅玩窗口并领取每日任务奖励
    /// </summary>
    /// <param name="select">是否领取（true=领取, false=跳过）</param>
    private static void ClaimReward(bool select)
    {
        if (!select)
        {
            return;
        }
        // 如果角色位置大于20，启用1+1模式
        if (Data.GetCurrentRoleLocation() > 20)
        {
            Global.g_OnePlusone = true;
            return;
        }
        Log.ToMainSuccess("👤 领取每日畅玩任务!");
        // 关闭菜单窗口
        if (Data.IsOpenWindows(Address.菜单ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
        }
        // 打开畅玩窗口（F2键）。样本 DailyTaskThread.cs:64-75 是「没开就再按一次、最多 5 次」，
        // 这里统一走 WindowFlow，避免动画/读条期间一次没开就漏掉整段领奖。
        WindowFlow.OpenByKey(() => Data.IsOpenWindows(Address.畅玩窗口ID), Keys.F2, "畅玩窗口");
        // 点击全部领取按钮（重复3次确保领取成功）
        SimulatedKeyMouse.MouseClick(GameCoor.系统_全部领取, MouseButton.Left, 30, 500);
        SimulatedKeyMouse.KeyPress(Keys.Space, 500);
        SimulatedKeyMouse.MouseClick(GameCoor.系统_全部领取, MouseButton.Left, 30, 500);
        SimulatedKeyMouse.KeyPress(Keys.Space, 500);
        SimulatedKeyMouse.MouseClick(GameCoor.系统_全部领取, MouseButton.Left, 30, 500);
        SimulatedKeyMouse.KeyPress(Keys.Space, 200);
        // 关闭畅玩窗口：样本口径是「窗口仍然开着就再按一次，最多 5 次」
        WindowFlow.CloseByKey(() => Data.IsOpenWindows(Address.畅玩窗口ID), Keys.F2, "畅玩窗口");
    }

    /// <summary>
    /// 区域移动
    /// 移动到指定地图ID的区域
    /// </summary>
    /// <param name="mapid">地图ID</param>
    /// <param name="token">取消令牌</param>
    private static void RegionMove(int mapid, CancellationToken token)
    {
        RoleRunning.Release();
        Global.g_roleInfo = Data.GetRoleInfo();
        if (Data.IsOpenWindows(Address.菜单ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
        }
        if (!token.IsCancellationRequested)
        {
            // W37：走位/传送前关窗预处理（零点弹窗确认按钮失败则 ESC 兜底；只有检测到弹窗才会按键）
            // W44：检测零点/支线/频道/F2 畅玩窗口；关不掉时不再静默忽略，记日志跳过本轮（否则带着畅玩窗口走位会白按方向键）
            if (!General.CloseWindowsBeforeWalk(token))
            {
                ActionLog.Step("过图", "走位前关窗", "弹窗未关，跳过本轮");
                return;
            }
        }
        if (!BaiyunEnter || !DarisEnter)
        {
            // D4：无上限 while 换成 5 次重试；开不出传送阵就不硬闯，交给 WeekTown 处理。
            WindowFlow.OpenByKey(() => Data.IsOpenWindows(Address.传送阵ID), Keys.N, "传送阵", intervalMs: 200);
            if (Data.IsOpenWindows(Address.传送阵ID))
            {
                SimulatedKeyMouse.KeyPress(Keys.N, 200);
            }
            WeekTown(token);
            return;
        }
        // W42：对齐样本 DailyTaskThread.cs:534，只有目标图是每日畅玩 100005065 才走 F2 入口；
        // SetMap 已保证「还有畅玩次数」才返回 100005065，因此其它目标（如 100005064 千海天）不再空按 F2 8 秒。
        if (mapid == 100005065 && Config.g_OnedayDungeon && !Global.g_OnePlusone && Data.GetCurrentRoleLocation() < 21)
        {
            if (Data.IsWeeklyArea(Data.GetBigTownArea()))
            {
                TeleportToTheDesignatedArea(100005065, token);
            }
            if (Global.g_roleInfo.Fram > Config.g_OnedayFarmMax || Global.g_roleInfo.Fram < Config.g_OnedayFarmMin)
            {
                Global.g_OnePlusone = true;
            }
            DateTime now = DateTime.Now;
            while (!Global.g_OnePlusone && !token.IsCancellationRequested && Data.GetGameStatus() != 2)
            {
                if (!Data.IsOpenWindows(Address.畅玩窗口ID))
                {
                    SimulatedKeyMouse.KeyPress(Keys.F2, 500);
                }
                SimulatedKeyMouse.MouseClick(GameCoor.系统_畅玩直通, MouseButton.Left, 30, 500);
                SimulatedKeyMouse.KeyPress(Keys.Space, 200);
                SimulatedKeyMouse.MouseClick(GameCoor.点击_每日进入副本, MouseButton.Left, 30, 500);
                if (DateTime.Now.Subtract(now).TotalSeconds > 8.0)
                {
                    Log.ToMainError("进入每日副本8秒超时，跳过！");
                    ActionLog.Step("选图", "每日畅玩超时", "目标=" + mapid + " 8秒内未进入每日副本 跳过本轮");
                    break;
                }
            }
            if (Data.GetGameStatus() == 2)
            {
                return;
            }
            if (Data.GetGameStatus() == 1)
            {
                Global.g_OnePlusone = true;
            }
            // W44：F2 块退出（8 秒超时 / status==1 / 取消）时关掉自己打开的畅玩窗口，
            // 避免窗口吃键（Left/Right/Space 全失效）挡住后续走位（W43）。
            if (Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID))
            {
                WindowFlow.CloseByKey(() => Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID), Keys.Escape, "畅玩窗口");
            }
        }
        if (Data.GetBigTownArea() == 38 || !Data.IsSpecifiedRegion(mapid))
        {
            TeleportToTheDesignatedArea(mapid, token);
        }
        if (Data.GetBigTownArea() == 76)
        {
            CoordinateType roleCoordinate = Data.GetRoleCoordinate();
            DateTime openPortal = DateTime.Now;
            while (!Data.IsOpenWindows(Address.传送阵ID) && !token.IsCancellationRequested && DateTime.Now.Subtract(openPortal).TotalSeconds < 6.0)
            {
                SimulatedKeyMouse.KeyPress(Keys.N, 300);
            }
            DateTime clickPortal = DateTime.Now;
            while (Data.GetRoleCoordinate().X == roleCoordinate.X && !token.IsCancellationRequested && DateTime.Now.Subtract(clickPortal).TotalSeconds < 6.0)
            {
                SimulatedKeyMouse.MouseClick(GameCoor.传送_艾尔罗斯, MouseButton.Left, 30, 80, 2);
            }
            DateTime waitArea = DateTime.Now;
            while (Data.GetBigTownArea() != 78 && !token.IsCancellationRequested && DateTime.Now.Subtract(waitArea).TotalSeconds < 6.0)
            {
                Thread.Sleep(500);
            }
        }
        if (Data.GetBigTownArea() == 78)
        {
            DateTime closePortal = DateTime.Now;
            while (Data.IsOpenWindows(Address.传送阵ID) && !token.IsCancellationRequested && DateTime.Now.Subtract(closePortal).TotalSeconds < 6.0)
            {
                SimulatedKeyMouse.KeyPress(Keys.N, 150);
            }
            SimulatedKeyMouse.KeyDown(Keys.Right);
            DateTime walkOut = DateTime.Now;
            while (!token.IsCancellationRequested && DateTime.Now.Subtract(walkOut).TotalSeconds < 6.0)
            {
                Thread.Sleep(200);
                if (Data.GetGameStatus() != 1)
                {
                    break;
                }
            }
            SimulatedKeyMouse.KeyUp(Keys.Right);
        }
        if (Data.GetBigTownArea() == 210)
        {
            RoleRunning.move(GameCoor.移动_深渊门中转, Fault.Town, token);
            Thread.Sleep(300);
            RoleRunning.move(GameCoor.移动_深渊门, Fault.Town, token);
        }
        if (Data.GetBigTownArea() == 241)
        {
            // 只有深渊系（100005014 / 对影等 100005xxx，未央系 62–65 除外）才走左路进选图。
            // W42：把 100005064（千海天）纳入——原白名单把它排除，IsSpecifiedRegion(100005064)=true 又跳过传送，
            // 结果既不传送也不走 WalkToAbyssEntrance，选图界面永远不开（W41 根因 2）。
            bool abyssTarget = mapid == 100005014
                || mapid == 100005064
                || (mapid >= 100005000 && mapid <= 100005099
                    && mapid != 100005062 && mapid != 100005063 && mapid != 100005065);
            if (abyssTarget)
            {
                WalkToAbyssEntrance(token);
            }
            return;
        }
        if (Data.GetBigTownArea() != 211)
        {
            return;
        }
        if (Data.GetSmallTownArea() == 0)
        {
            SimulatedKeyMouse.KeyDown(Keys.Right);
            DateTime walkSmall = DateTime.Now;
            while (Data.GetSmallTownArea() == 0 && !token.IsCancellationRequested && DateTime.Now.Subtract(walkSmall).TotalSeconds < 6.0)
            {
                Thread.Sleep(200);
            }
            SimulatedKeyMouse.KeyUp(Keys.Right);
            return;
        }
        RoleRunning.move(GameCoor.移动_散星庇护所门, Fault.Town, token);
        DateTime now2 = DateTime.Now;
        SimulatedKeyMouse.KeyDown(Keys.Up);
        while (Data.GetGameStatus() == 1 && !token.IsCancellationRequested && DateTime.Now.Subtract(now2).TotalSeconds < 5.0)
        {
            Thread.Sleep(200);
            if (Data.GetSmallTownArea() != 1)
            {
                SimulatedKeyMouse.KeyUp(Keys.Up);
                break;
            }
        }
    }

    /// <summary>
    /// 深渊区（大城镇 241）传送落地后，入口在角色左侧：按住左走把「选图」界面顶出来。
    /// 只负责走过去 + 开界面，选哪个副本交给 <see cref="M:WindowsFormsApp_ReadOnly.Game.HandleBt.SelectMap(System.Threading.CancellationToken)"/>。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    private static void WalkToAbyssEntrance(CancellationToken token)
    {
        if (Data.IsOpenWindows(Address.选图窗口))
        {
            return;
        }
        // W37：走位前关窗预处理（仅当检测到零点/支线/频道弹窗时才点击确认或按 ESC，无弹窗直接走）
        if (!General.CloseWindowsBeforeWalk(token))
        {
            if (!token.IsCancellationRequested)
            {
                ActionLog.Step("过图", "深渊入口", "走位前关窗未完成（弹窗仍开启），跳过本轮走位");
            }
            return;
        }
        ActionLog.Step("过图", "深渊入口", "往左走 找入口");
        DateTime start = DateTime.Now;
        bool arrived = false;
        // 角色本来就站在入口上时，按住左是「原地不动」，进不去副本选择场景：
        // 左 2s 没开界面 → 右退 1s → 再走回左侧，靠「从右侧走进门口」触发。
        for (int i = 0; i < 3 && !arrived && !token.IsCancellationRequested; i++)
        {
            arrived = WalkAbyssPhase(token, Keys.Left, 2000);
            if (arrived || token.IsCancellationRequested)
            {
                break;
            }
            WalkAbyssPhase(token, Keys.Right, 1000);
            arrived = Data.IsOpenWindows(Address.选图窗口) || Data.GetGameStatus() != 1;
            if (arrived)
            {
                break;
            }
            ActionLog.Step("过图", "深渊入口", "第 " + (i + 1) + " 轮左走未开界面 已右退 1s");
        }
        if (!arrived && !token.IsCancellationRequested)
        {
            // 走回门口但不自动开界面时，补两次交互（个别版本要点一下）。
            for (int j = 0; j < 2; j++)
            {
                if (Data.IsOpenWindows(Address.选图窗口))
                {
                    arrived = true;
                    break;
                }
                SimulatedKeyMouse.KeyPress(Keys.Space, 300);
            }
        }
        RoleRunning.Release();
        CoordinateType end = Data.GetRoleCoordinate();
        ActionLog.Step("过图", "深渊入口", (arrived ? "已进选图/读条" : "未开界面") + " 用时=" + (int)DateTime.Now.Subtract(start).TotalMilliseconds + "ms 坐标=(" + end.X + "," + end.Y + ")");
    }

    /// <summary>
    /// 按住一个方向走 <paramref name="ms"/> 毫秒；期间选图界面打开或离开城镇（读条/进图）即返回 true。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    /// <param name="key">方向键。</param>
    /// <param name="ms">持续毫秒。</param>
    private static bool WalkAbyssPhase(CancellationToken token, Keys key, int ms)
    {
        DateTime phaseStart = DateTime.Now;
        SimulatedKeyMouse.KeyDown(key);
        try
        {
            while (!token.IsCancellationRequested && DateTime.Now.Subtract(phaseStart).TotalMilliseconds < ms)
            {
                Thread.Sleep(50);
                if (Data.IsOpenWindows(Address.选图窗口))
                {
                    return true;
                }
                if (Data.GetGameStatus() != 1)
                {
                    return true;
                }
            }
        }
        finally
        {
            SimulatedKeyMouse.KeyUp(key);
        }
        return false;
    }

    /// <summary>
    /// 在选角界面切换到下一个要刷的角色。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    public static void SwitchRole(CancellationToken token)
    {
        if (Data.GetGameStatus() != 0)
        {
            return;
        }
        Thread.Sleep(800);
        Global.g_DragonRobeFlag = false;
        Global.g_PenetrateFlag = false;
        DarisEnter = (BaiyunEnter = (Global.g_OnePlusone = Data.GetCurrentRoleLocation() > 19));
        Global.g_Ticketpurchase = 0;
        Global.g_SetMapID = 0;
        Global.g_ResetGold = false;
        Global.g_Decompositioncompleted = false;
        ResetTownNoEnterRounds();
        Global.g_Salecompleted = false;
        Global.g_switchCharacter = false;
        Global.g_isMaterialSufficient = true;
        if (Global.g_CompletedAccountQuest && !token.IsCancellationRequested)
        {
            Global.g_OnePlusone = false;
            BaiyunEnter = false;
            DarisEnter = false;
            for (int i = 0; i < 10; i++)
            {
                if (token.IsCancellationRequested)
                {
                    break;
                }
                SimulatedKeyMouse.KeyPress(Keys.Up, 500);
            }
        }
        General.ConfirmRoleSwitchOnSelectScreen(token);
    }

    /// <summary>
    /// 搬砖在城镇里的一轮处理：关弹窗、选图、疲劳不足则回赛利亚并换角色。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    public static void TownHandle(CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            return;
        }
        Global.g_OrdinaryOnepOne = false;
        if (!Data.IsTown())
        {
            ResetTownNoEnterRounds();
            return;
        }
        // W47：回到城镇时若上一局首房标记仍残留（疲劳不足回城 / 超时回城等未走 PassGame 的路径），
        // 先复位本局状态，确保新一局进副本必走「首房初始化」重新起表。
        if (Global.g_IsFirstRoom)
        {
            General.ResetRunStateForNewRun("回到城镇（上一局首房标记残留）");
        }
        // W50：超时/放弃回城后「进入虚弱状态」确认弹窗会挡住选图与键盘（按钮坐标待 W53 校准），先检测并关掉
        if (!General.CloseWeaknessConfirmWindow(token))
        {
            ActionLog.Step("过图", "虚弱确认弹窗", "弹窗未关，跳过本轮城镇处理");
            return;
        }
        if (Data.GetBigTownArea() == 0)
        {
            ResetTownNoEnterRounds();
            General.ReselectRole(token);
            return;
        }
        // W42：连续 N 轮城镇处理仍未进图 → 记日志熔断退出本轮并冷却后重置，避免入口异常时无限空转。
        if (Data.GetGameStatus() != 1)
        {
            ResetTownNoEnterRounds();
        }
        else if (ShouldAbortTownOnNoEnter(_townNoEnterRounds, 1))
        {
            ActionLog.Step("搬砖", "未进图熔断", "连续" + _townNoEnterRounds + "轮城镇处理仍未进图 目标=" + _townNoEnterMapId + "，退出本轮并冷却" + TownNoEnterCooldownMs + "ms");
            General.LogUnknownOpenWindows("未进图熔断");
            ResetTownNoEnterRounds();
            Thread.Sleep(TownNoEnterCooldownMs);
            return;
        }
        if (Data.IsOpenWindows(Address.冒险指南))
        {
            SimulatedKeyMouse.KeyPress(Keys.F7, 200);
        }
        // 对齐样本 DailyTaskThread.cs:303-306：剧情支线窗口 / 频道窗口还开着就先 Esc 掉，
        // 否则后面的「取角色信息 / 判疲劳」会读到弹窗态下的无效数值。键没配（=0）自动跳过。
        if (Address.剧情支线窗口 > 0L && Data.IsOpenWindows(Address.剧情支线窗口))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
        }
        if (Address.频道窗口 > 0L && Data.IsOpenWindows(Address.频道窗口))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
        }
        // W44：对齐样本 DailyTaskThread.cs:302-309，畅玩窗口(F2)开着也先 Esc 掉，避免挡住后续走位/按键。
        if (Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
        }
        Global.g_roleInfo = Data.GetRoleInfo();
        General.PublishRoleStatus();
        if (!token.IsCancellationRequested)
        {
            General.TurnOffZero(token);
        }
        if (!Global.g_ResetGold)
        {
            Global.g_Goldcoininitialization = Global.g_roleInfo.Money;
            Global.g_ResetGold = true;
        }
        Global.g_SetMapID = SetMap(token);
        if (Global.g_SetMapID == -2)
        {
            ResetTownNoEnterRounds();
            Global.g_ThreadID = 1;
            return;
        }
        Global.g_ThreadID = General.GetThreadID();
        if (Global.g_ThreadID != 0)
        {
            ResetTownNoEnterRounds();
            return;
        }
        General.threadcont = 0;
        int bigTownArea = Data.GetBigTownArea();
        // 对齐样本 DailyTaskThread.cs:517-532：赛利亚房间(38) + 在城镇 + 周本还能进 → 先去周本，
        // 本轮不再搬砖（样本 E905D13E 之后直接 return）。只有「真的能进」才切分支——
        // 名望/奖励次数不符时继续原搬砖流程，避免周本永远进不去把角色卡在原地。
        if (bigTownArea == 38 && Data.GetGameStatus() == 1 && HasWeeklyCandidate())
        {
            if (ShouldRunWeeklyDungeon(token))
            {
                Log.ToMainSuccess("🎯 周本可进入，先处理周本", send: true);
                RunWeeklyDungeon(token);
                ResetTownNoEnterRounds();
                if (!token.IsCancellationRequested)
                {
                    return;
                }
            }
            else
            {
                ActionLog.Step("搬砖", "周本跳过", "当前不满足进入条件（疲劳/名望/次数），继续搬砖");
            }
        }
        int currentRoleLocation = Data.GetCurrentRoleLocation();
        int currentPL = Data.GetCurrentPL();
        if (currentRoleLocation == 1 && currentPL > Config.g_Fatigue)
        {
            Global.g_CompletedAccountQuest = false;
        }
        bool lowLevelBlocked = Global.g_roleInfo.Level < 115 && !Global.g_isMaterialSufficient && Global.g_SetMapID != 100003297 && Global.g_SetMapID != 100005014 && Global.g_SetMapID != 100005067;
        if (currentPL <= Config.g_Fatigue || Global.g_switchCharacter || lowLevelBlocked)
        {
            ResetTownNoEnterRounds();
            if ((bigTownArea == 38 || Data.IsWeeklyArea(bigTownArea)) && currentRoleLocation == 1 && Config.g_RefreshTime > 0 && Global.g_CompletedAccountQuest)
            {
                Log.ToMainSuccess("🔄 赛利亚房间等待六点重置疲劳继续刷图！", send: true);
                while (Global.g_CompletedAccountQuest && !token.IsCancellationRequested)
                {
                    // 判据与样本对齐：用配置的重置点（原来硬编码 >5，等于固定 6 点，改配置也不生效），
                    // 且用 >=（6 点整就该放行）。判定放在睡眠之前，避免刷完时先白等一轮 5 分钟。
                    if (DateTime.Now.Hour >= Config.g_RefreshTime && Data.GetCurrentPL() > 0)
                    {
                        Log.ToMainSuccess("👤 疲劳已满，继续开刷！", send: true);
                        Global.g_CompletedAccountQuest = false;
                        return;
                    }
                    for (int i = 0; i < 600; i++)
                    {
                        if (token.IsCancellationRequested)
                        {
                            break;
                        }
                        Global.g_WorkThread = true;
                        Thread.Sleep(500);
                    }
                }
            }
            if (!token.IsCancellationRequested)
            {
                General.TurnOffZero(token);
            }
            if (!Data.IsWeeklyArea(bigTownArea))
            {
                while (Data.IsOpenWindows(Address.菜单ID) && !token.IsCancellationRequested)
                {
                    SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                if (!token.IsCancellationRequested)
                {
                    General.ReturnToSelia(token);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                if (!token.IsCancellationRequested)
                {
                    EquipmentHandle(Config.g_LootProcessingMode, token);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                if (!token.IsCancellationRequested)
                {
                    ClaimReward(Config.g_ClaimReward);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                if (!token.IsCancellationRequested)
                {
                    General.WarehouseStorage(Config.g_MaterialStorageEnabled, token);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                if (!token.IsCancellationRequested)
                {
                    Thread.Sleep(500);
                }
                if (!token.IsCancellationRequested)
                {
                    General.TurnOffZero(token);
                }
                int num = Data.GetBackpackGold() - Global.g_Goldcoininitialization;
                Global.g_Userearnings += num;
                Global.g_Tickettotal += Global.g_Ticketpurchase;
                Log.ToMainSuccess($"👤 金币统计(仅供参考)：单次收益[{num}]\t今日总收益[{Global.g_Userearnings}]");
                Log.ToMainSuccess($"👤 门票统计(仅供参考)：购买门票[{Global.g_Ticketpurchase}]张        今日总购买[{Global.g_Tickettotal}]张");
                (int, int) roseInfo = Data.GetRoseInfo(5);
                int roleProgress = Global.g_RoleRunIndex > 0 ? Global.g_RoleRunIndex : currentRoleLocation;
                if (roleProgress == Global.g_RoleTotal || roleProgress >= Config.g_CharacterCount || roseInfo.Item1 == 2680313)
                {
                    if (Config.g_RefreshTime > 0)
                    {
                        Global.g_CompletedAccountQuest = true;
                    }
                    else
                    {
                        Log.ToMainError("已完成全部刷图任务，结束线程！", send: true);
                        Log.StopAllThreads();
                    }
                }
            }
            if (!token.IsCancellationRequested)
            {
                General.SelectRole(token, bigTownArea);
            }
            return;
        }
        General.SwitchRolesForPrint();
        if (!Global.g_DragonRobeFlag && Global.g_DragonRobe)
        {
            drv.DragonRobe();
            Global.g_DragonRobeFlag = true;
        }
        if (!Global.g_PenetrateFlag && Global.g_Penetrate)
        {
            drv.Penetrate();
            Global.g_PenetrateFlag = true;
        }
        if (token.IsCancellationRequested)
        {
            return;
        }
        if (Global.g_SetMapID == -1)
        {
            ResetTownNoEnterRounds();
            if (Config.g_FirstTierAbyss && Global.g_roleInfo.Level > 111 && Global.g_roleInfo.Fram > 13631 && !IsSufficient(100005014))
            {
                Log.ToMainError("当前角色设置优先深渊 && 不满足备选地图名望 && 没有材料！切换角色！");
                Global.g_switchCharacter = true;
            }
            else
            {
                Log.ToMainError("当前角色不符合刷图设置！结束线程！", send: true);
                Log.StopAllThreads();
            }
        }
        else
        {
            int lack = Config.g_InventoryGold - Data.GetBackpackGold();
            if (bigTownArea == 38 && Config.g_InventoryGold > 0 && lack > 0)
            {
                WithdrawMoney(lack, token);
            }
            RegionMove(Global.g_SetMapID, token);
            // W42：一轮城镇尝试结束——仍在城镇(状态1)且目标未变则累加未进图轮数；已进选图/读条/副本(状态≠1)清零。
            RegisterTownNoEnterRound(Global.g_SetMapID, Data.GetGameStatus());
        }
    }

    /// <summary>
    /// 带drawMoney。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    private static void WithdrawMoney(int number, CancellationToken token)
    {
        if (number <= 0)
        {
            return;
        }
        for (int i = 0; i < 6; i++)
        {
            if (Data.IsOpenWindows(Address.拍卖窗口ID))
            {
                break;
            }
            if (token.IsCancellationRequested)
            {
                break;
            }
            SimulatedKeyMouse.KeyPress(Keys.B, 500);
            SimulatedKeyMouse.MouseClick(GameCoor.系统_拍卖上架, MouseButton.Left, 30, 500);
            Log.ToMainSuccess($"👤 执行打开拍卖行！执行按键 B -> 鼠标点击上架 {i + 1} 次！");
            if (i == 5)
            {
                Log.ToMainError("尝试五次打开拍卖行失败，进行下步操作！");
                SimulatedKeyMouse.KeyPress(Keys.Escape);
                return;
            }
        }
        SimulatedKeyMouse.KeyPress(Keys.Escape);
        SimulatedKeyMouse.MouseClick(GameCoor.系统_仓库位置, MouseButton.Left, 30, 500);
        if (Data.IsOpenWindows(Address.仓库ID))
        {
            int warehouseGrid = Data.GetWarehouseGrid();
            int totalGrid = Data.GetTotalGrid();
            bool flag = warehouseGrid >= totalGrid;
            Data.GetAccountCoordinate(flag ? warehouseGrid : totalGrid, flag);
            // 2026-12-15 W25：与 WarehouseStorage 同源修复——GetCofferTabPage 改读 金库总格+4 的现行页签；
            // 只有复核为 账号金库(2) 才允许点取出金币/输入金额，切不到页就取消，避免在角色仓库页发出取金币操作。
            int tabPage = Data.GetCofferTabPage();
            int tabGuard = 0;
            while (!token.IsCancellationRequested && tabPage >= 0 && tabPage != Data.CofferTabAccountVault && tabGuard++ < 6)
            {
                SimulatedKeyMouse.KeyPress(Keys.Tab, 300);
                tabPage = Data.GetCofferTabPage();
            }
            ActionLog.Step("仓库", "取金币", "账号金库页签=" + tabPage);
            if (tabPage != Data.CofferTabAccountVault)
            {
                ActionLog.Step("仓库", "取金币", "未切到账号金库页(页签=" + tabPage + ")，取消取金币");
                if (Data.IsOpenWindows(Address.仓库ID))
                {
                    SimulatedKeyMouse.KeyPress(Keys.Escape);
                }
                return;
            }
            SimulatedKeyMouse.MouseClick(GameCoor.系统_取出金币, MouseButton.Left, 30, 500);
        }

        SimulatedKeyMouse.Send(number);
        Thread.Sleep(500);
        SimulatedKeyMouse.KeyPress(Keys.Return, 500);
        SimulatedKeyMouse.KeyPress(Keys.Escape);
    }

    /// <summary>
    /// Purchase。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    private static void Purchase(CancellationToken token)
    {
        if (Config.g_OtherEnabled)
        {
            Thread.Sleep(500);
            long num = Data.GetwindowPrt(Address.商店ID);
            long num2 = drv.ReadInt64(num + Address.商店开始);
            // 2026-10-25：作者 770070AF 里 /24+*32 是笔误（真实步长 32），
            // 少算 25% 会让末尾条目永远扫不到。这里改成字节差 /32。
            long byteLen = drv.ReadInt64(num + Address.商店结束) - num2;
            long num3 = byteLen / 32;
            int num4 = Data.GetBackpackGold();
            if (num3 > 100)
            {
                return;
            }
            List<int> list = new List<int>();
            for (int i = 0; i < num3; i++)
            {
                if (token.IsCancellationRequested)
                {
                    break;
                }
                long num5 = drv.ReadInt64(num2 + i * 32 + 24);
                if (num5 == 0L)
                {
                    continue;
                }
                string text = drv.ReadString(num5 + Address.物品名称, 56);
                if (text == "勇士之吼秘药")
                {
                    // 作者 A83F5305 原样：这个名字出现就直接收工，别在它后面继续买
                    Log.ToMainWarning("商店出现「勇士之吼秘药」，本店跳过");
                    break;
                }
                // 物品价格（作者 0xF0）；表里没这个键时退回旧偏移 200
                int num6 = Address.物品价格 > 0 ? drv.ReadInt(num5 + Address.物品价格) : drv.ReadInt(num5 + 200);
                for (int j = 0; j < Config.g_ShoppingCartArray.Length; j++)
                {
                    if (token.IsCancellationRequested)
                    {
                        break;
                    }
                    if (!text.Contains(Config.g_ShoppingCartArray[j]))
                    {
                        continue;
                    }
                    // D7（样本 DailyTaskThread.cs:884-891 / :911-917）：「深渊入场」是商店特殊条目，
                    // 不在商品格子数组里、不扣金币；用 -1 标注，点击阶段走固定坐标 (315,215)。
                    if (text.Contains("深渊入场"))
                    {
                        list.Add(-1);
                        Log.ToMainSuccess($"✅ 发现商店存在 {text},加入购物车!（特殊条目）");
                        continue;
                    }
                    if (num4 >= num6)
                    {
                        Log.ToMainSuccess($"✅ 发现商店存在 {text},需要 {num6} 金币,加入购物车!");
                        num4 -= num6;
                        list.Add(i);
                        if (text.Contains("妖气"))
                        {
                            Global.g_Ticketpurchase++;
                        }
                    }
                    else
                    {
                        Log.ToMainWarning($"发现商店存在 {text},需要 {num6} 金币,穷逼的你只有 {num4} 金币!");
                    }
                }
            }
            if (list.Count > 0)
            {
                Thread.Sleep(1000);
                for (int k = 0; k < list.Count; k++)
                {
                    CoordinateType clickPoint = list[k] == -1
                        ? new CoordinateType(GameCoor.副本_妖气入场.X, GameCoor.副本_妖气入场.Y)
                        : new CoordinateType(GameCoor.副本_妖气门票.X + 30 * list[k], GameCoor.副本_妖气门票.Y);
                    SimulatedKeyMouse.MouseClick(clickPoint, MouseButton.Left, 30, 500, 3);
                    SimulatedKeyMouse.KeyPress(Keys.Space, 400);
                }
                Log.ToMainSuccess("🛒 商店购买结束! ");
            }
        }
        if (Data.IsOpenWindows(Address.商店ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
        }
    }

    /// <summary>
    /// 首次初始化。
    /// </summary>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    public static void FirstInit(CancellationToken token)
    {
        RunContext.Current.Run.Reset();
        RunContext.Current.Clock.MarkAll();
        Global.g_RolePointer = Data.GetRolePointer();
        ReportFirstInitDiagnostics();
        Global.g_PassGamelog = false;
        General.FirstSkills();
        Global.g_CurMapCode = Data.GetMapCode();
        Global.g_MapName = Data.GetMapName();
        Global.g_IsFirstRoom = true;
        Global.g_PassDirection = -1;
        Global.g_DealSleepMonster = false;
        Global.g_IsLastRoom = false;
        Global.g_ItemSkills = false;
        Global.g_RoleTime = DateTime.Now;
        Global.g_RoomTime = DateTime.Now;
        Global.g_DungeonStartTime = DateTime.Now;
        Global.g_LastRoom = new CoordinateType(-1, -1);
        if (Data.IsOpenWindows(Address.菜单ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape);
        }
    }

    /// <summary>
    /// 首房初始化时打印指针链诊断。坐标读坏时靠这一行判断是哪一段断的。
    /// </summary>
    private static void ReportFirstInitDiagnostics()
    {
        long rolePtr = Global.g_RolePointer;
        long mapPtr = 0L;
        long roomPtr = 0L;
        try
        {
            if (rolePtr > 0x10000L)
            {
                mapPtr = DRV.Instance.ReadInt64(rolePtr + Address.地图偏移);
            }
            roomPtr = Data.GetRoomDatPointer();
        }
        catch
        {
        }
        CoordinateType roleCoor = Data.GetRoleCoordinate();
        CoordinateType roomCoor = Data.GetCurrentRoomCoordinate();
        // 顺手探一下地形栅格能不能读：这行是判断 6.16 地形链是否可用的唯一低风险入口，
        // 不依赖 chkGridNav 开关，读不到只影响走位增强，不影响现有走位。
        string gridNote = RoomGrid.Probe(out string gridText) ? gridText : ("栅格不可用：" + gridText);
        ActionLog.Step("搬砖", "首房诊断",
            $"rolePtr=0X{rolePtr:X} 地图指针=0X{mapPtr:X} 房间指针=0X{roomPtr:X} 角色坐标=({roleCoor.X},{roleCoor.Y}) 房间坐标=({roomCoor.X},{roomCoor.Y}) 地图码={Global.g_CurMapCode} 坐标可信={Data.IsPlausibleRoleCoordinate(roleCoor)} {gridNote}");
    }

    /// <summary>
    /// 获取对象ect区域。
    /// </summary>
    /// <param name="mapid">副本编号。</param>
    private static int GetObjectArea(int mapid)
    {
        return mapid switch
        {
            100005062 => 241,
            100005063 => 241,
            100005065 => 241,
            100005064 => 241,
            100005014 => 241,
            100005067 => 241,
            100004137 => 215,
            100004131 => 213,
            100004138 => 210,
            100004139 => 210,
            100004140 => 211,
            100004141 => 211,
            100004144 => 210,
            100004145 => 210,
            100004193 => 216,
            100004194 => 217,
            100003297 => 76,
            _ => 0,
        };
    }

    /// <summary>
    /// Teleport到TheDesignated区域。
    /// </summary>
    /// <param name="mapid">副本编号。</param>
    /// <param name="token">取消令牌，线程停止时用来打断等待。</param>
    public static void TeleportToTheDesignatedArea(int mapid, CancellationToken token)
    {
        int objectArea = GetObjectArea(mapid);
        int bigTownArea = Data.GetBigTownArea();
        if ((bigTownArea == objectArea && mapid != 100004193 && mapid != 100004194) || (mapid == 100003297 && bigTownArea == 76) || bigTownArea == 78)
        {
            return;
        }
        //得换
        // D4：无上限 while（打不开世界地图就永久死等）换成 5 次重试，失败放 warning 继续，
        // 后面的收藏解析会走到「没收藏 → 自动收藏」分支，不会静默卡住。
        WindowFlow.OpenByKey(() => Data.IsOpenWindows(Address.传送阵ID), Keys.N, "世界地图", intervalMs: 300);
        SimulatedKeyMouse.KeyPress(Keys.F2, 200);
        SimulatedKeyMouse.KeyPress(Keys.F2, 400);
        int teleportation = Data.ResolveWorldMapFavoriteIndex(mapid, objectArea);
        string text = teleportation >= 0 ? NameTheWorldMap(teleportation) : string.Empty;
        // W31：收藏链修复后一般由 Data.ResolveWorldMapFavoriteIndex 直接命中 area=241 的收藏
        // （如「深渊 : 调律之边界」，槽内 mapId=100005067 / area=241）。回退只在第 1 格确实读到 241 时生效，
        // 避免收藏栏为空/第 1 格是别的图时误点。
        if (teleportation < 0 && mapid == 100005014 && Data.GetWorldMap(0) == 241)
        {
            teleportation = 0;
            text = "深渊：调律之边界（收藏第1格回退）";
        }
        if (!Data.IsWorldMapChainConfigured())
        {
            Log.ToMainWarning("世界地图收藏读链未配置：表内需有 商店基址 与 世界地图_* 或 世界选中_*/传送选择偏移");
        }
        // 样本 DailyTaskThread.cs:1351-1355：收藏栏没有目标时不是报错退出，而是当场把目标收藏进去再传。
        if (teleportation == -1)
        {
            Log.ToMainWarning("⚠️ 未收藏相关地图，执行收藏相关地图！");
            if (AddWorldMapFavorite(mapid, token))
            {
                teleportation = Data.ResolveWorldMapFavoriteIndex(mapid, objectArea);
                text = teleportation >= 0 ? NameTheWorldMap(teleportation) : string.Empty;
            }
        }
        if (teleportation >= 0)
        {
            ClickWorldMapFavorite(teleportation, bigTownArea, token);
        }
        else
        {
            Log.ToMainWarning("未找到收藏栏目标，请在世界地图(N)左侧收藏「深渊：调律之边界」等传送点");
        }
        if (!string.IsNullOrEmpty(text))
        {
            Log.ToVMSuccess("🚀 传送至 " + text);
        }
        DateTime now = DateTime.Now;
        while (!token.IsCancellationRequested && Data.GetBigTownArea() != objectArea && DateTime.Now.Subtract(now).TotalSeconds < 6.0)
        {
            Thread.Sleep(500);
        }
    }

    /// <summary>
    /// 点收藏栏第 <paramref name="index"/> 格并等传送落地。
    /// </summary>
    /// <param name="index">收藏栏下标（0 起）。</param>
    /// <param name="bigTownArea">点击前的大城镇区码，用来判定是否真的传送走。</param>
    /// <param name="token">取消令牌。</param>
    private static void ClickWorldMapFavorite(int index, int bigTownArea, CancellationToken token)
    {
        CoordinateType slot = Data.GetWorldMapFavoriteClickCoordinate(index);
        DateTime clickStart = DateTime.Now;
        int prevBig = Data.GetBigTownArea();
        int prevSmall = Data.GetSmallTownArea();
        while (!token.IsCancellationRequested && DateTime.Now.Subtract(clickStart).TotalSeconds < 4.0
            && Data.GetGameStatus() != 5 && Data.GetBigTownArea() == prevBig && Data.GetSmallTownArea() == prevSmall)
        {
            SimulatedKeyMouse.MouseClick(slot, MouseButton.Left, 30, 200, 2, single: true);
            if (Data.IsWeeklyArea(bigTownArea))
            {
                SimulatedKeyMouse.MouseClick(GameCoor.点击_周本退出队伍, MouseButton.Left, 30, 80, 2);
            }
        }
        Thread.Sleep(3000);
        ActionLog.Step("过图", "世界地图传送", "收藏第" + index + "格 目标区码=" + bigTownArea + " 落地区码=" + Data.GetBigTownArea());
    }

    /// <summary>
    /// 名称The世界地图。
    /// </summary>
    /// <param name="index">从 0 开始的序号。</param>
    public static string NameTheWorldMap(int index)
    {
        string text = Data.GetWorldMapName(index);
        if (!string.IsNullOrEmpty(text) && (text.Contains("\n") || text.Contains("\r")))
        {
            text = text.Replace("\n", "").Replace("\r", "");
        }
        return text;
    }
}
