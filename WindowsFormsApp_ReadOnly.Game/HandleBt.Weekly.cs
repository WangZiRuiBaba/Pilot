using System;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 周本进入（蔚蓝号 / 沉月湖）。
/// <para>
/// 语义 1:1 对齐样本 <c>DailyTaskThread.cs:1505-1938</c>：
/// <c>E905D13E</c>（周本总入口）、<c>_6F834EB0</c> / <c>_06127498</c>（本周期还该不该跑）、
/// <c>_6E25F59C</c>（四重闸门）、<c>ApplyFromNameWindow</c>（蔚蓝号 213）、
/// <c>ApplyFromNameWindow2</c>（沉月湖 215）。
/// </para>
/// <para>
/// 四重闸门（样本 <c>:1639-1667</c>）：
/// ① 角色名望落在区间内；② 角色本周还没进过；③ 角色周本奖励还有次数；
/// ④ 账号周本奖励还有剩余。其中 ④ 依赖 <c>账号奖励_1</c>/<c>账号奖励_2</c>/<c>周本账号绑定偏移</c>
/// 三个表键，当前随风表暂缺，读不到时按样本风格「不拦、只记 warning」放行。
/// </para>
/// <para>
/// 进入流程（样本 <c>:1714-1938</c>）按大区域 213/215 分两支，各自三段：
/// 传送落地 → 走到「创建队伍」区域（子区域 0→1）→ 建队并走进门（子区域 1→2）→ 按 Space 进本。
/// </para>
/// </summary>
internal static partial class HandleBt
{
    /// <summary>蔚蓝号副本编号（大区域 213）。</summary>
    private const int WeeklyBlueMapId = 100004131;

    /// <summary>沉月湖副本编号（大区域 215）。</summary>
    private const int WeeklyMoonMapId = 100004137;

    /// <summary>蔚蓝号名望门槛（样本 <c>:1619</c> 的 44929）。</summary>
    private const int WeeklyBlueRenownFloor = 44929;

    /// <summary>沉月湖名望门槛（样本 <c>:1624</c> 的 34749）。</summary>
    private const int WeeklyMoonRenownFloor = 34749;

    /// <summary>跑一次周本至少需要的疲劳（样本 <c>:1511</c> 的 30）。</summary>
    private const int WeeklyFatigueCost = 30;

    /// <summary>「创建队伍」区域入口点击点（样本 <c>v855.v945</c> = (565,245)）。</summary>
    private static readonly CoordinateType WeeklyTeamAreaPoint = new CoordinateType(565, 245);

    /// <summary>蔚蓝号传送点（样本 <c>v855.v950</c> = (213,345)）。</summary>
    private static readonly CoordinateType WeeklyBlueTeleportPoint = new CoordinateType(213, 345);

    /// <summary>蔚蓝号进本入口（样本 <c>v855.v951</c> = (180,350)）。</summary>
    private static readonly CoordinateType WeeklyBlueEnterPoint = new CoordinateType(180, 350);

    /// <summary>沉月湖传送点（样本 <c>v855.v952</c> = (1292,294)）。</summary>
    private static readonly CoordinateType WeeklyMoonTeleportPoint = new CoordinateType(1292, 294);

    /// <summary>沉月湖进本入口（样本 <c>v855.A48AFBB4</c> = (890,245)）。</summary>
    private static readonly CoordinateType WeeklyMoonEnterPoint = new CoordinateType(890, 245);

    /// <summary>队伍确认框兜底点击点（样本 <c>v855.BE83811D</c> = (505,465)）。</summary>
    private static readonly CoordinateType WeeklyTeamConfirmPoint = new CoordinateType(505, 465);

    /// <summary>进本名字窗口兜底点击点（样本 <c>v855.DB1B8239</c> = (505,390)）。</summary>
    private static readonly CoordinateType WeeklyNameConfirmPoint = new CoordinateType(505, 390);

    /// <summary>进本后过场点击点（样本 <c>v855.BB809FAC</c> = (505,350)）。</summary>
    private static readonly CoordinateType WeeklyEnterDismissPoint = new CoordinateType(505, 350);

    /// <summary>周本名望门槛。</summary>
    private static int WeeklyRenownFloor(int mapid)
    {
        return mapid switch
        {
            WeeklyBlueMapId => WeeklyBlueRenownFloor,
            WeeklyMoonMapId => WeeklyMoonRenownFloor,
            _ => 0,
        };
    }

    /// <summary>周本中文名（样本 <c>C0B03E37</c>）。</summary>
    public static string GetWeeklyDungeonName(int mapid)
    {
        return mapid switch
        {
            WeeklyBlueMapId => "蔚蓝号",
            WeeklyMoonMapId => "沉月湖",
            _ => "未知周本",
        };
    }

    /// <summary>
    /// 配置面板里该周本的勾选开关是否打开（W33）。
    /// <para>
    /// 面板 <c>chkWeilan</c>（蔚蓝号）/ <c>chkChenyue</c>（沉月湖）在 SettingForm 里分别落到
    /// <c>chkDls</c> / <c>chkBaiyun</c> 两个配置键，再经 AppConfig.ApplyToGlobal 写入
    /// <c>Config.g_DlsEnabled</c> / <c>Config.g_BaiyunEnabled</c>；键名沿用旧版白云/达利斯，
    /// 故与 UI 名相反，以控件绑定为准。
    /// </para>
    /// </summary>
    private static bool IsWeeklyEnabled(int mapid)
    {
        return mapid switch
        {
            WeeklyBlueMapId => Config.g_DlsEnabled,
            WeeklyMoonMapId => Config.g_BaiyunEnabled,
            _ => false,
        };
    }

    /// <summary>
    /// 本周这个账号/角色还要不要跑周本（样本 <c>_6F834EB0</c>）：两个周本都没进过才跑。
    /// </summary>
    public static bool ShouldRunWeeklyDungeon(CancellationToken token)
    {
        // W33：先看配置面板勾选（样本 _0BACEA24 的两个用户开关 A4270E9E=沉月湖、v1017=蔚蓝号）。
        // 未勾选的周本直接不参与，避免「配置没勾选周本」仍进入周本/收藏/传送流程。
        if (!IsWeeklyEnabled(WeeklyBlueMapId) && !IsWeeklyEnabled(WeeklyMoonMapId))
        {
            return false;
        }
        // 已跑完的由周缓存标记拦：缓存标记见 Global.g_WeeklyBlueDone / g_WeeklyMoonDone。
        bool bluePending = IsWeeklyEnabled(WeeklyBlueMapId)
            && !Global.g_WeeklyBlueDone && CanEnterWeeklyDungeon(WeeklyBlueMapId, token, out _);
        bool moonPending = IsWeeklyEnabled(WeeklyMoonMapId)
            && !Global.g_WeeklyMoonDone && CanEnterWeeklyDungeon(WeeklyMoonMapId, token, out _);
        return bluePending || moonPending;
    }

    /// <summary>
    /// 四重闸门（样本 <c>_6E25F59C</c> + <c>E905D13E</c> 的疲劳前置）。
    /// </summary>
    /// <param name="mapid">周本编号。</param>
    /// <param name="token">取消令牌。</param>
    /// <param name="reason">不满足的原因；满足时为空。</param>
    /// <returns>是否可以进本。</returns>
    public static bool CanEnterWeeklyDungeon(int mapid, CancellationToken token, out string reason)
    {
        reason = null;
        int floor = WeeklyRenownFloor(mapid);
        if (floor == 0)
        {
            reason = "不是周本编号";
            return false;
        }
        string name = GetWeeklyDungeonName(mapid);
        // ① 配置面板勾选（W33）：未勾选的周本直接判不可进，不读疲劳/名望/次数（也不触发任何传送）。
        if (!IsWeeklyEnabled(mapid))
        {
            reason = "配置未勾选「" + name + "」周本";
            return false;
        }
        // ② 疲劳（样本 :1510-1515，进本前先看 30 疲劳够不够）
        int fatigue = Data.GetCurrentPL();
        if (fatigue < WeeklyFatigueCost)
        {
            reason = "当前角色剩余" + fatigue + "疲劳，不足以处理周本";
            return false;
        }
        // ③ 名望区间（样本 :1606-1637：门槛与用户下限取大，再卡上限）
        if (Config.g_ReputationRangeEnabled)
        {
            int renown = Global.g_roleInfo.Fram;
            int low = Math.Max(floor, Config.g_ReputationMin);
            if (renown < low || renown > Config.g_ReputationMax)
            {
                reason = "名望 " + renown + " 不在 [" + low + "," + Config.g_ReputationMax + "] 内（" + name + "）";
                return false;
            }
        }
        // ④ 角色本周已进（样本 BE01848D）
        if (!Data.GetExecutionNum(mapid, token))
        {
            reason = "当前角色已进入过[" + name + "]";
            return false;
        }
        // ⑤ 角色周本奖励次数（样本 Ise2）
        if (!Data.GetRewardNum(mapid, token))
        {
            reason = "当前角色[" + name + "]周本奖励已满";
            return false;
        }
        // ⑥ 账号周本奖励剩余（样本 _0614AE3F）。表缺 账号奖励_1/_2/周本账号绑定偏移 时读不到，
        //    样本自身 catch 后返回 (0,0,0)，这里对齐为「不拦、只记一条 warning」。
        if (!HasAccountWeeklyRewardLink())
        {
            ActionLog.Step("搬砖", "周本账号奖励", "读链缺表键，本轮按样本口径不拦（" + name + "）");
        }
        return true;
    }

    /// <summary>
    /// 账号级周本奖励读链是否可用（样本 <c>_0614AE3F</c> 依赖的三个键）。
    /// </summary>
    private static bool HasAccountWeeklyRewardLink()
    {
        return Address.账号奖励RCX > 0L && Address.账号奖励_1 > 0L
            && Address.账号奖励_2 > 0L && Address.周本账号绑定偏移 > 0L;
    }

    /// <summary>
    /// 还有没有「没处理过」的周本（W33：先看配置面板勾选，再看本周期跳过标志；不看疲劳/名望/次数）。
    /// 对齐样本 <c>_6F834EB0</c> 的粗粒度闸门：有候选才走周本分支，具体能不能进由
    /// <see cref="CanEnterWeeklyDungeon"/> 判定。
    /// </summary>
    public static bool HasWeeklyCandidate()
    {
        bool blueCandidate = IsWeeklyEnabled(WeeklyBlueMapId) && !Global.g_WeeklyBlueDone;
        bool moonCandidate = IsWeeklyEnabled(WeeklyMoonMapId) && !Global.g_WeeklyMoonDone;
        return blueCandidate || moonCandidate;
    }

    /// <summary>该周本本周期是否已标记处理过。</summary>
    private static bool IsWeeklyDone(int mapid)
    {
        if (mapid == WeeklyBlueMapId)
        {
            return Global.g_WeeklyBlueDone;
        }
        if (mapid == WeeklyMoonMapId)
        {
            return Global.g_WeeklyMoonDone;
        }
        return false;
    }

    /// <summary>
    /// 名望不符 / 本周已进入过 / 奖励次数已满属于「本周期确定性不可用」，
    /// 对齐样本 <c>_6D1BE838</c> 里打 <c>B623723B</c> 标记的做法：标掉之后
    /// <see cref="ShouldRunWeeklyDungeon"/> 自然返回 false，不会每轮重复判定。
    /// 疲劳不足**不标记**——那是等疲劳恢复就能跑的临时状态。
    /// </summary>
    private static void MarkIfUnavailable(int mapid, CancellationToken token)
    {
        // W33：配置未勾选的周本不参与本轮判定，也不标成「本周已跳过」（否则中途勾选也回不来）。
        if (!IsWeeklyEnabled(mapid))
        {
            return;
        }
        if (IsWeeklyDone(mapid))
        {
            return;
        }
        if (CanEnterWeeklyDungeon(mapid, token, out string reason) || reason == null)
        {
            return;
        }
        if (reason.Contains("疲劳"))
        {
            return;
        }
        MarkWeeklySkipped(mapid);
        ActionLog.Step("搬砖", "周本跳过", GetWeeklyDungeonName(mapid) + "：" + reason);
    }

    /// <summary>
    /// 进周本（样本 <c>E905D13E</c> 主体）：先蔚蓝号，不满足再沉月湖。
    /// </summary>
    /// <param name="token">取消令牌。</param>
    public static void RunWeeklyDungeon(CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            return;
        }
        ProbeSubJob();
        // 先把「确定性不可用」的两个图各自标掉，再做总闸门判定。
        MarkIfUnavailable(WeeklyBlueMapId, token);
        MarkIfUnavailable(WeeklyMoonMapId, token);
        if (!ShouldRunWeeklyDungeon(token))
        {
            ActionLog.Step("搬砖", "周本", "当前没有需要处理的周本（未勾选/已完成/本周不可用），跳过");
            return;
        }
        // 样本 :1516-1519：蔚蓝号进不去就退沉月湖
        if (!EnterWeeklyDungeon(WeeklyBlueMapId, token) && !token.IsCancellationRequested)
        {
            EnterWeeklyDungeon(WeeklyMoonMapId, token);
        }
    }

    /// <summary>
    /// 单个周本的进入流程（样本 <c>ApplyFromNameWindow</c> / <c>ApplyFromNameWindow2</c>）。
    /// </summary>
    /// <param name="mapid">周本编号。</param>
    /// <param name="token">取消令牌。</param>
    /// <returns>走完进入流程返回 true（不等于已通关）。</returns>
    public static bool EnterWeeklyDungeon(int mapid, CancellationToken token)
    {
        // W33：未勾选的周本不进入、不告警、不标本周已跳过（配置关掉就当它不存在）。
        if (!IsWeeklyEnabled(mapid))
        {
            return false;
        }
        if (!CanEnterWeeklyDungeon(mapid, token, out string reason))
        {
            Log.ToMainWarning("❌ " + reason + "，跳过！");
            MarkWeeklySkipped(mapid);
            return false;
        }
        string name = GetWeeklyDungeonName(mapid);
        int targetArea = GetObjectArea(mapid);
        Log.ToMainSuccess("🎮 " + name + "，开始进本");
        DateTime start = DateTime.Now;
        try
        {
            while (!token.IsCancellationRequested && Data.GetGameStatus() == 1)
            {
                // 单次最长 3 分钟，避免门没开成时死循环
                if (DateTime.Now.Subtract(start).TotalSeconds > 180.0)
                {
                    Log.ToMainWarning("❌ 进入[" + name + "]超时 180 秒，跳过！");
                    MarkWeeklySkipped(mapid);
                    return false;
                }
                int bigArea = Data.GetBigTownArea();
                if (bigArea != targetArea)
                {
                    // 样本 :1731 / :1845：不在目标大区域就先传送过去
                    TeleportToTheDesignatedArea(mapid, token);
                    Thread.Sleep(500);
                    continue;
                }
                int subArea = Data.GetSmallTownArea();
                switch (subArea)
                {
                case 0:
                    WalkToWeeklyTeamArea(mapid, token);
                    break;
                case 1:
                    if (CreateTeamAndWalkIn(mapid, token))
                    {
                        return true;
                    }
                    break;
                case 2:
                    EnterDungeonFromReadyRoom(mapid, token);
                    return true;
                default:
                    Thread.Sleep(500);
                    break;
                }
            }
            return false;
        }
        finally
        {
            SimulatedKeyMouse.ReleaseAllKeys();
        }
    }

    /// <summary>
    /// 子区域 0 → 1：走到「创建队伍」区域（样本 <c>:1736-1755</c>）。
    /// 样本用点坐标导航过去，再按住 Down 往南走进 1 号子区域，最多等 4 秒。
    /// </summary>
    private static void WalkToWeeklyTeamArea(int mapid, CancellationToken token)
    {
        ActionLog.Step("搬砖", "周本走位", GetWeeklyDungeonName(mapid) + " 去创建队伍区域");
        RoleRunning.move(WeeklyTeamAreaPoint, Fault.Town, token);
        SimulatedKeyMouse.KeyDown(Keys.Down);
        DateTime now = DateTime.Now;
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (DateTime.Now.Subtract(now).TotalSeconds > 4.0)
                {
                    Log.ToMainWarning("❌ 移动到创建队伍区域超时！重新移动！");
                    break;
                }
                if (Data.GetSmallTownArea() == 1)
                {
                    Thread.Sleep(200);
                    break;
                }
                Thread.Sleep(100);
            }
        }
        finally
        {
            SimulatedKeyMouse.KeyUp(Keys.Down);
        }
    }

    /// <summary>
    /// 子区域 1 → 2：创建队伍并走进队伍区域（样本 <c>:1756-1816</c> / <c>:1870-1929</c>）。
    /// 蔚蓝号往左走、沉月湖往右走，差别只在方向键与传送点。
    /// </summary>
    /// <returns>已经进了 2 号子区域（或开了名字窗口）返回 true。</returns>
    private static bool CreateTeamAndWalkIn(int mapid, CancellationToken token)
    {
        bool isBlue = mapid == WeeklyBlueMapId;
        Keys walkKey = isBlue ? Keys.Left : Keys.Right;
        CoordinateType teleportPoint = isBlue ? WeeklyBlueTeleportPoint : WeeklyMoonTeleportPoint;
        string name = GetWeeklyDungeonName(mapid);
        ActionLog.Step("搬砖", "周本建队", name + (isBlue ? " 往左" : " 往右"));
        // 传送/畅玩窗口还开着会吃掉方向键，先清掉
        if (Data.IsOpenWindows(Address.传送阵ID) || Data.IsOpenWindows(Address.畅玩窗口ID))
        {
            SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
        }
        Thread.Sleep(200);
        RoleRunning.move(teleportPoint, Fault.Town, token);
        Thread.Sleep(200);
        SimulatedKeyMouse.KeyDown(walkKey);
        DateTime now = DateTime.Now;
        try
        {
            while (!token.IsCancellationRequested && Data.GetSmallTownArea() == 1)
            {
                if (DateTime.Now.Subtract(now).TotalSeconds > 8.0)
                {
                    Log.ToMainWarning("❌ 进入[" + name + "]8秒超时，跳过！");
                    MarkWeeklySkipped(mapid);
                    return false;
                }
                if (Data.GetSmallTownArea() == 2)
                {
                    Thread.Sleep(800);
                    return true;
                }
                // 队伍确认框：Space 不行就点确定（表键「创建队伍窗口」，缺省 0 时本支自然跳过）
                if (IsWeeklyWindowOpen(Address.创建队伍窗口))
                {
                    SimulatedKeyMouse.KeyUp(walkKey);
                    SimulatedKeyMouse.KeyPress(Keys.Space, 300);
                    if (IsWeeklyWindowOpen(Address.创建队伍窗口))
                    {
                        SimulatedKeyMouse.MouseClick(WeeklyTeamConfirmPoint, MouseButton.Left, 30, 800);
                    }
                    SimulatedKeyMouse.KeyDown(walkKey);
                }
                Thread.Sleep(500);
                // 名字窗口出现说明已经在队伍区域里了（表键「队伍名称窗口」）
                if (IsWeeklyWindowOpen(Address.队伍名称窗口))
                {
                    SimulatedKeyMouse.KeyUp(walkKey);
                    SimulatedKeyMouse.KeyPress(Keys.Space, 300);
                    if (IsWeeklyWindowOpen(Address.队伍名称窗口))
                    {
                        SimulatedKeyMouse.MouseClick(WeeklyNameConfirmPoint, MouseButton.Left, 30, 800);
                    }
                    return true;
                }
            }
        }
        finally
        {
            SimulatedKeyMouse.ReleaseAllKeys();
        }
        return false;
    }

    /// <summary>
    /// 子区域 2：进本（样本 <c>:1817-1823</c> / <c>:1931-1937</c>）。
    /// </summary>
    private static void EnterDungeonFromReadyRoom(int mapid, CancellationToken token)
    {
        bool isBlue = mapid == WeeklyBlueMapId;
        CoordinateType enterPoint = isBlue ? WeeklyBlueEnterPoint : WeeklyMoonEnterPoint;
        string name = GetWeeklyDungeonName(mapid);
        ActionLog.Step("搬砖", "周本进本", name + " 执行进入副本");
        RoleRunning.move(enterPoint, Fault.Town, token);
        Thread.Sleep(800);
        SimulatedKeyMouse.KeyPress(Keys.Space);
        SimulatedKeyMouse.MouseClick(WeeklyEnterDismissPoint, MouseButton.Left, 30, 6500);
        Thread.Sleep(1500);
        if (Data.GetGameStatus() == 3)
        {
            Log.ToMainSuccess("🎮 " + name + " 已进入副本");
            ActionLog.Step("搬砖", "周本进本", name + " 已进副本 地图码=" + Global.g_CurMapCode);
        }
        else
        {
            Log.ToMainWarning("⚠️ " + name + " 按 Space 后仍不在副本内（游戏状态=" + Data.GetGameStatus() + "）");
        }
    }

    /// <summary>窗口 ID 已配置（&gt; 0）且当前处于打开状态。表里没有这个键时一律视为未打开。</summary>
    private static bool IsWeeklyWindowOpen(long windowId)
    {
        return windowId > 0L && Data.IsOpenWindows(windowId);
    }

    /// <summary>标记某个周本本周期不用再跑（样本 <c>B623723B</c> 的 v851/B4BEFCBB）。</summary>
    private static void MarkWeeklySkipped(int mapid)
    {
        if (mapid == WeeklyBlueMapId)
        {
            Global.g_WeeklyBlueDone = true;
        }
        else if (mapid == WeeklyMoonMapId)
        {
            Global.g_WeeklyMoonDone = true;
        }
    }
}
