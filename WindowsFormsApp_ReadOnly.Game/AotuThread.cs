using System;
using System.Threading;
using System.Threading.Tasks;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 游戏自动化线程管理类：启动/停止领航后台线程，并将执行分派到 BT / JQ / WY 工作循环。
/// </summary>
/// <remarks>
/// 启动时调用 <see cref="Address.LoadAddressFromFile"/>；循环内由 <see cref="General.GetThreadID"/> 决定模式。
/// 停止通过 <see cref="CancellationTokenSource"/> 与 <see cref="Global.g_IsRunning"/> 协同。
/// </remarks>
internal class AotuThread
{
    /// <summary>
    /// 主工作线程
    /// </summary>
    private Thread mainThread;

    /// <summary>
    /// 取消令牌源，用于控制线程的取消操作
    /// </summary>
    private CancellationTokenSource cancellationTokenSource;

    /// <summary>
    /// 上次「补绑 DNF 进程」探测的时间。访客里的游戏可能在连上键鼠之后才启动，
    /// 主循环每轮顺手试一次，节流到 <see cref="AttachProbeInterval"/>。
    /// </summary>
    private static DateTime _lastAttachProbe = DateTime.MinValue;

    /// <summary>补绑探测的最小间隔。</summary>
    private static readonly TimeSpan AttachProbeInterval = TimeSpan.FromSeconds(5);

    /// <summary>已经打过「自动补绑成功」日志，避免每轮刷屏。</summary>
    private static bool _attachOkLogged = false;

    /// <summary>上次打「等待游戏启动」日志的时间（W60：未绑定游戏进程时的节流）。</summary>
    private static DateTime _lastWaitingGameLog = DateTime.MinValue;

    /// <summary>未绑定游戏进程时「等待游戏启动」日志的最小间隔，避免每一轮刷屏。</summary>
    private static readonly TimeSpan WaitingGameLogInterval = TimeSpan.FromSeconds(30);

    /// <summary>未绑定游戏进程时每轮等待的总时长。</summary>
    private const int DetachedWaitMs = 1000;

    /// <summary>未绑定游戏进程时等待的分段步长（每段检查取消/停止，保证及时退出）。</summary>
    private const int DetachedWaitSliceMs = 250;

    /// <summary>
    /// 已连上虚拟机但游戏还没开的时候，主循环静默重试绑定 <c>DNF.exe</c>。
    /// 键鼠 hook 不依赖游戏进程，所以这里失败不影响按键；一旦游戏起来就自动接上读内存。
    /// </summary>
    private static void EnsureGameProcessWhenReady()
    {
        if (DRV.Instance.IsGameProcessAttached)
        {
            _attachOkLogged = false;
            return;
        }
        if (DateTime.Now - _lastAttachProbe < AttachProbeInterval)
        {
            return;
        }
        _lastAttachProbe = DateTime.Now;
        if (!DRV.Instance.TryAttachGameProcess("DNF.exe"))
        {
            return;
        }
        if (!_attachOkLogged)
        {
            _attachOkLogged = true;
            ActionLog.Step("内存", "自动补绑进程", "DNF.exe");
            Log.ToMainSuccess("✅ 已自动绑定 DNF.exe（游戏已启动）", send: true);
        }
    }

    /// <summary>
    /// 游戏进程未绑定时只记一条节流日志（W60）：此时不做角色总数/账号角色/角色总数为 0 警告等任何读取与判定。
    /// </summary>
    private static void LogWaitingForGameThrottled()
    {
        DateTime now = DateTime.Now;
        if (now - _lastWaitingGameLog < WaitingGameLogInterval)
        {
            return;
        }
        _lastWaitingGameLog = now;
        ActionLog.Step("线程", "等待游戏启动", "DNF.exe 未启动，暂不判定");
    }

    /// <summary>
    /// 游戏进程未绑定时等待一轮（W60）：分段 Sleep，token 取消或 g_IsRunning=false 时立即返回，避免卡住停止操作。
    /// </summary>
    private static void WaitWhileGameDetached(CancellationToken token)
    {
        for (int waited = 0; waited < DetachedWaitMs; waited += DetachedWaitSliceMs)
        {
            if (token.IsCancellationRequested || !Global.g_IsRunning)
            {
                return;
            }
            Thread.Sleep(DetachedWaitSliceMs);
        }
    }

    /// <summary>
    /// 状态更新事件，当线程状态发生变化时触发
    /// </summary>
    public event Action<string> OnStatusUpdate;

    /// <summary>
    /// 切换线程运行状态
    /// 如果未运行则启动，如果正在运行则停止
    /// </summary>
    public void ToggleThread()
    {
        if (!Global.g_IsRunning)
        {
            StartMainThread();
        }
        else
        {
            StopAllThreads();
        }
    }

    /// <summary>
    /// 启动主工作线程
    /// 加载基址数据，创建后台线程并开始执行自动化任务
    /// </summary>
    private void StartMainThread()
    {
        if (!Global.g_IsRunning)
        {
            // 从文件加载基址数据
            Address.LoadAddressFromFile();
            RunContext.Current.BeginSession();
            Global.g_IsRunning = true;
            cancellationTokenSource = new CancellationTokenSource();
            // 创建后台线程执行主工作循环
            mainThread = new Thread((ThreadStart)delegate
            {
                MainThreadWork(cancellationTokenSource.Token);
            })
            {
                IsBackground = true
            };
            mainThread.Start();
            this.OnStatusUpdate?.Invoke("🔍 领航中...");
        }
    }

    /// <summary>
    /// 停止所有线程
    /// 设置停止标志，取消令牌，并等待线程安全退出
    /// </summary>
    public void StopAllThreads()
    {
        if (Global.g_IsRunning)
        {
            Global.g_IsRunning = false;
            // 发送取消信号
            cancellationTokenSource?.Cancel();
            Log.ToMainImportant("⏹️ 正在回宿舍休息...");
            // 异步等待线程退出（最多等待5秒）
            Task.Run(delegate
            {
                mainThread?.Join(5000);
                Log.ToMainError("✅ 正在休息...");
                this.OnStatusUpdate?.Invoke("💤 休息中...");
            });
        }
    }

    /// <summary>
    /// 主线程工作循环
    /// 根据线程ID分发到不同的工作任务（搬砖、剧情、未央）
    /// </summary>
    /// <param name="token">取消令牌，用于响应取消请求</param>
    private void MainThreadWork(CancellationToken token)
    {
        // 变速入口：样本在线程启动时调一次 Apply，之后由状态机 Tick 续写。
        // 圆桌中继：配置里 txtRtHost 为空时整段 no-op，不影响单机流程。
        WindowsFormsApp_ReadOnly.Game.RoundTable.RoundTableService.AutoStart();
        SpeedHack.Apply();
        try
        {
            // 主循环：根据线程ID执行不同的工作任务
            bool unknownLogged = false;
            bool teamLogged = false;
            // W60：角色总数/账号角色只在首次绑定 DNF.exe 成功后读一次；未绑定时不做任何读取与判定。
            bool roleBootstrapped = false;
            while (!token.IsCancellationRequested && Global.g_IsRunning)
            {
                // 游戏可能在 Pilot 连上之后才启动：每 5 秒静默补绑一次，绑上后读内存才有效。
                EnsureGameProcessWhenReady();
                if (!DRV.Instance.IsGameProcessAttached)
                {
                    // W60：访客里 DNF.exe 未启动/未绑定时只记一条节流日志，跳过角色总数、线程ID、执行器与
                    // BT/JQ/WY 工作判定，等补绑成功后下一轮再进入正常流程。
                    roleBootstrapped = false;
                    LogWaitingForGameThrottled();
                    WaitWhileGameDetached(token);
                    continue;
                }
                if (!roleBootstrapped)
                {
                    roleBootstrapped = true;
                    _lastWaitingGameLog = DateTime.MinValue;
                    // 获取角色总数
                    ActionLog.Step("线程", "自动化线程启动", "角色总数=" + Data.GetRoleQuantity());
                    Global.g_RoleTotal = Data.GetRoleQuantity();
                    Global.g_RoleRunIndex = Data.GetCurrentRoleLocation();
                    Log.ToMainInfo($"账号角色：总数={Global.g_RoleTotal} | 偏爱={Data.GetLoveRoleQuantity()}(位置 {Data.GetLoveRoleLocation()}) | 普通={Data.GetOrdinaryRoleQuantity()}(位置 {Data.GetOrdinaryRoleLocation()})");
                    if (Global.g_RoleTotal <= 0)
                    {
                        Log.ToMainWarning("角色总数为 0：账号结构链可能又变了（角色基址/角色初始指针/角色总数偏移），脚本的「跑完 N 个角色就停」会失效。");
                    }
                }
                // 获取当前线程ID（0=搬砖, 1=剧情, 2=未央）
                Global.g_ThreadID = General.GetThreadID();
                Global.g_TeamMode = DungeonRunnerTable.IsTeamContext(Global.g_ThreadID, Config.g_RoundTableEnabled);
                RunnerKind kind = DungeonRunnerTable.Resolve(Global.g_ThreadID);
                ActionLog.Step("线程", "取到当前任务线程",
                    "线程ID=" + Global.g_ThreadID + " (" + DungeonRunnerTable.Describe(Global.g_ThreadID) + ") 执行器=" + kind +
                    (Global.g_TeamMode ? " 团队语境" : string.Empty));
                if (Global.g_TeamMode && !teamLogged)
                {
                    teamLogged = true;
                    // 组队窗口键（组队申请/队伍信息/未央创建队伍/组队申请切换频道）与组队状态偏移在随风表里还没有，
                    // 所以这里只标语义，不假装能做组队动作。
                    Log.ToMainInfo("团队模式：126 区域 + 圆桌已启用，本轮的选票/分票走圆桌；组队与换队长仍缺窗口键，暂不执行。当前队伍：" + TeamProbe.Describe());
                }
                switch (kind)
                {
                    case RunnerKind.Bt:
                        using (ActionLog.Scope("线程", "搬砖一轮"))
                        {
                            BTWork.Work(token);
                        }
                        break;
                    case RunnerKind.Jq:
                        using (ActionLog.Scope("线程", "剧情一轮"))
                        {
                            JQWork.Work(token);
                        }
                        break;
                    case RunnerKind.Wy:
                        using (ActionLog.Scope("线程", "未央一轮"))
                        {
                            WYWork.Work(token);
                        }
                        break;
                    default:
                        // 样本在这里是无 case 的 switch：-1 时会立刻重跑，整核空转。
                        // 这里退避一下并给一次可读日志，再让外层继续识别。
                        if (!unknownLogged)
                        {
                            unknownLogged = true;
                            Log.ToMainWarning("当前模式没有对应执行器（" + DungeonRunnerTable.Describe(Global.g_ThreadID) +
                                "），退避 " + DungeonRunnerTable.UnknownIdleMs + "ms 后重试；连续识别失败会由模式识别自行停线程。");
                        }
                        Thread.Sleep(DungeonRunnerTable.IdleDelayMs(Global.g_ThreadID));
                        break;
                }
                if (kind != RunnerKind.None)
                {
                    unknownLogged = false;
                }
            }
        }
        catch (OperationCanceledException)
        {
            ActionLog.Step("线程", "自动化线程取消");
            // 正常取消，记录警告日志
            Log.ToMainWarning("🛑 线程已被取消");
        }
        catch (Exception ex2)
        {
            ActionLog.Fail("线程", "自动化线程异常", ex2.Message);
            // 捕获其他异常并记录错误
            Log.ToMainError("❌ 线程异常: " + ex2.Message);
        }
        finally
        {
            // 线程退出必须把代码段移速常量写回 0.001，否则游戏会带着变速一直跑下去。
            // 语义对应样本 ThreadRunnerBase 退出点的强制还原。
            SpeedHack.Restore();
            ActionLog.Step("线程", "变速已还原");
        }
    }
}
