using System;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 自动化运行时全局状态（单线程写、多处分读）。
/// 由 <see cref="AotuThread"/> 主循环、<see cref="BTWork"/>/<see cref="JQWork"/>/<see cref="WYWork"/> 与各 Handle* 维护。
/// </summary>
/// <remarks>
/// 命名约定：<c>g_</c> 前缀 = 本轮/本场运行期可变；无 <c>readonly</c> 的数组为配置表种子，勿在运行时改长度。
/// 与配置项区分：<see cref="Config"/> 来自界面/存档；本类来自游戏内探测或执行进度。
/// </remarks>
internal class Global
{
	#region 线程与模式

	/// <summary>当前工作模式：<c>0</c> 搬砖、<c>1</c> 剧情、<c>2</c> 未央；-1 未识别。</summary>
	public static int g_ThreadID = -1;

	/// <summary>是否处于团队语境：126 区域 + 圆桌已启用；只作语义标记，圆桌动作仍挂在未央流程里。</summary>
	public static bool g_TeamMode = false;

	/// <summary>Autopilot 主循环是否在跑（用户点「领航」后为 true）。</summary>
	public static bool g_IsRunning = false;

	/// <summary>子工作循环 <c>Work()</c> 内正在处理一轮状态机。</summary>
	public static bool g_WorkThread = false;

	#endregion

	#region 顺图 / 移动门控

	/// <summary>方向键逻辑：已按下「下」。</summary>
	public static bool g_FlagDown = false;

	/// <summary>方向键逻辑：已按下「上」。</summary>
	public static bool g_FlagUp = false;

	/// <summary>方向键逻辑：已按下「左」。</summary>
	public static bool g_FlagLeft = false;

	/// <summary>方向键逻辑：已按下「右」。</summary>
	public static bool g_FlagRight = false;

	/// <summary>限时状态：「下」尚在计时窗口。</summary>
	public static bool g_TimeDown = false;

	/// <summary>限时状态：「上」尚在计时窗口。</summary>
	public static bool g_TimeUp = false;

	/// <summary>限时状态：「左」尚在计时窗口。</summary>
	public static bool g_TimeLeft = false;

	/// <summary>限时状态：「右」尚在计时窗口。</summary>
	public static bool g_TimeRight = false;

	/// <summary>物理方向键当前「下」是否按下。</summary>
	public static bool g_KeyDown = false;

	/// <summary>物理方向键当前「上」是否按下。</summary>
	public static bool g_KeyUp = false;

	/// <summary>物理方向键当前「左」是否按下。</summary>
	public static bool g_KeyLeft = false;

	/// <summary>物理方向键当前「右」是否按下。</summary>
	public static bool g_KeyRight = false;

	/// <summary>是否处于「遇怪睡眠」处理中。</summary>
	public static bool g_DealSleepMonster = false;

	/// <summary>下一顺图建议方向 ID（与 <see cref="Data.GetFarthestShunTuDoorCoordinate"/> 等配合）。</summary>
	public static int g_PassDirection
	{
		get => RunContext.Current.Run.PassDirection;
		set => RunContext.Current.Run.PassDirection = value;
	}

	#endregion

	#region 地图与进本

	/// <summary>当前所在/选中的地图代码（内存 <see cref="Address.副本编号"/> 等）。</summary>
	public static int g_CurMapCode
	{
		get => RunContext.Current.Run.MapCode;
		set => RunContext.Current.Run.MapCode = value;
	}

	/// <summary>配置期望进入的地图 ID。</summary>
	public static int g_SetMapID = 0;

	/// <summary>当前地图显示名缓存。</summary>
	public static string g_MapName
	{
		get => RunContext.Current.Run.MapName ?? string.Empty;
		set => RunContext.Current.Run.MapName = value ?? string.Empty;
	}

	/// <summary>是否处于切角色流程中。</summary>
	public static bool g_switchCharacter = false;

	/// <summary>上一轮切角色是否成功。</summary>
	public static bool g_isSwitchSuccessful = false;

	/// <summary>材料/门票是否满足进本（未央、深渊等）。</summary>
	public static bool g_isMaterialSufficient = true;

	/// <summary>是否首房间（顺图初始化）。转发到 <see cref="RunContext"/>。</summary>
	public static bool g_IsFirstRoom
	{
		get => RunContext.Current.Run.IsFirstRoom;
		set => RunContext.Current.Run.IsFirstRoom = value;
	}

	/// <summary>是否末房间 / BOSS 已处理。转发到 <see cref="RunContext"/>。</summary>
	public static bool g_IsLastRoom
	{
		get => RunContext.Current.Run.IsLastRoom;
		set
		{
			RunContext.Current.Run.IsLastRoom = value;
			RunContext.Current.Run.BossSkillUsed = value;
		}
	}

	/// <summary>本局是否走「畅玩每日」逻辑。</summary>
	public static bool g_EveryDay = false;

	/// <summary>本局是否走 1+1 相关逻辑。</summary>
	public static bool g_OnePlusone = false;

	/// <summary>是否启用建睡/过门特殊处理。</summary>
	public static bool g_SleepMonster = false;

	/// <summary>捡物技能联动开关。</summary>
	public static bool g_ItemSkills
	{
		get => RunContext.Current.Run.ItemSkills;
		set => RunContext.Current.Run.ItemSkills = value;
	}

	/// <summary>是否已输出过本局过图日志（去重）。</summary>
	public static bool g_PassGamelog = false;

	/// <summary>普通 1+1 票是否有余。</summary>
	public static bool g_OrdinaryOnepOne = false;

	/// <summary>账号维度日常是否已全部打完（配合定时刷新）。</summary>
	public static bool g_CompletedAccountQuest = false;

	/// <summary>蔚蓝号（100004131）本周期已跳过/已完成（样本 <c>v851</c>）。</summary>
	public static bool g_WeeklyBlueDone = false;

	/// <summary>沉月湖（100004137）本周期已跳过/已完成（样本 <c>B4BEFCBB</c>）。</summary>
	public static bool g_WeeklyMoonDone = false;

	/// <summary>当前地图逻辑是否已清完。</summary>
	public static bool g_isMapCleared = false;

	#endregion

	#region 角色账号与切号

	/// <summary>选角屏上预计右移次数（从当前角色切到下一个）。</summary>
	public static int g_SwitchRightCount = 1;

	/// <summary>切换后期望的 1-based 角色序号（用于日志校验）。</summary>
	public static int g_SwitchExpectedLocation;

	/// <summary>切号前名望（用于判定是否真换号，优于「普通角色位置」偏移）。</summary>
	public static int g_SwitchBeforeFram;

	/// <summary>本周期认定的当前刷图角色序号（名望校验通过后更新）。</summary>
	public static int g_RoleRunIndex;

	/// <summary>角色对象指针缓存（部分 Handle 复用）。</summary>
	public static long g_RolePointer = 0L;

	/// <summary>账号内角色总数（<see cref="Data.GetRoleQuantity"/>）。</summary>
	public static int g_RoleTotal = 0;

	/// <summary>角色快照：等级、名望、UI 点击坐标等（<see cref="Data.GetRoleInfo"/>）。</summary>
	public static InfoType g_roleInfo;

	/// <summary>任务/畅玩相关快照（部分模式使用）。</summary>
	public static TaskType g_taskInfo;

	/// <summary>状态栏用角色摘要（由 <see cref="General.PublishRoleStatus"/> 更新）。</summary>
	public static string g_RoleStatusLine = string.Empty;

	#endregion

	#region 强化 / 增益 / 保护

	/// <summary>是否启用龙袍相关城镇 buff。</summary>
	public static bool g_DragonRobe = false;

	/// <summary>本角色是否已施放龙袍（防重复）。</summary>
	public static bool g_DragonRobeFlag = false;

	/// <summary>是否开启建筑/地图穿透（城镇跑图）。</summary>
	public static bool g_Penetrate = false;

	/// <summary>穿透是否已写入（防重复）。</summary>
	public static bool g_PenetrateFlag = false;

	/// <summary>无伤相关开关状态。</summary>
	public static bool g_NoInjury = false;

	/// <summary>聚物/拾取聚集技能是否开启。</summary>
	public static bool g_Gather = false;

	#endregion

	#region 未央 / 经济进度

	/// <summary>是否已完成辟邪玉/玉荣打磨流程片段。</summary>
	public static bool g_isPolished = false;

	/// <summary>是否已完成某次清零/整理。</summary>
	public static bool g_isCleared = false;

	/// <summary>玉荣穿戴流程是否完成。</summary>
	public static bool g_isYurong = false;

	/// <summary>辟邪玉相关流程是否完成。</summary>
	public static bool g_isBixie = false;

	/// <summary>邮件领取是否已处理。</summary>
	public static bool g_isMail = false;

	/// <summary>未央「圆锥/周任务」类 UI 是否已处理。</summary>
	public static bool g_WyzjHandle = false;

	/// <summary>本轮是否已重置金币统计起点。</summary>
	public static bool g_ResetGold = false;

	/// <summary>分解流程是否结束。</summary>
	public static bool g_Decompositioncompleted = false;

	/// <summary>出售流程是否结束。</summary>
	public static bool g_Salecompleted = false;

	/// <summary>进本轮前背包金币（收益统计起点）。</summary>
	public static int g_Goldcoininitialization = 0;

	/// <summary>累计收益（仅供参考统计）。</summary>
	public static int g_Userearnings = 0;

	/// <summary>本轮购买门票数。</summary>
	public static int g_Ticketpurchase = 0;

	/// <summary>今日累计购票数。</summary>
	public static int g_Tickettotal = 0;

	#endregion

	#region 坐标与时序

	/// <summary>角色城镇坐标上次变化时间（防抖/卡点）。计时在 <see cref="RunClock"/>。</summary>
	public static DateTime g_RoleTime
	{
		get => RunContext.Current.Clock.RoleTime;
		set => RunContext.Current.Clock.MarkRole();
	}

	/// <summary>房间切换时间戳。</summary>
	public static DateTime g_RoomTime
	{
		get => RunContext.Current.Clock.RoomTime;
		set => RunContext.Current.Clock.MarkRoom();
	}

	/// <summary>进本时间（超时回城 <see cref="Config.g_DungeonTimeoutSec"/>）。</summary>
	public static DateTime g_DungeonStartTime
	{
		get => RunContext.Current.Clock.RunTime;
		set => RunContext.Current.Clock.MarkRun();
	}

	/// <summary>上一房间网格坐标。</summary>
	public static CoordinateType g_LastRoom;

	/// <summary>目标下一房间网格坐标。</summary>
	public static CoordinateType g_NextRoom;

	/// <summary>当前城镇/图内角色坐标缓存。</summary>
	public static CoordinateType g_RoleCoor;

	#endregion

	#region 静态表与连接

	/// <summary>需特殊键鼠处理的职业名（技能/过图）。</summary>
	public static readonly string[] g_SpecialOccupation = new string[3] { "弹药专家", "驭剑士", "元素师" };

	/// <summary>畅玩每日地图代码表。</summary>
	public static readonly int[] g_everyDayCode = new int[6] { 100004463, 100004464, 100004465, 100004466, 100004467, 100004468 };

	/// <summary>红玫瑰策略可绑定的白图 ID 列表（与快捷栏数量配合）。</summary>
	public static readonly int[] g_mapList = new int[8] { 100003297, 100005014, 100005062, 100005063, 100005064, 100005065, 100004138, 100004139 };

	/// <summary>VMware 可执行/注册表侧信息缓存。</summary>
	public static string VMware = string.Empty;

	/// <summary>拍卖上架单超时秒数。</summary>
	public static int 上架超时时间 = 60;

	/// <summary>当前绑定的虚拟机显示名。</summary>
	public static string g_VmName = string.Empty;

	/// <summary>兼容层/分辨率档位索引。</summary>
	public static int g_CompatIndex = 0;

	/// <summary>局域网盒子目标 IP（<see cref="ConnectionMode.LocalNetwork"/>）。</summary>
	public static string g_TargetHost = string.Empty;

	#endregion
}