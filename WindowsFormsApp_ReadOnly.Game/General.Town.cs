using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 回城、选角、仓库和关窗。
/// </summary>
internal partial class General
{

	/// <summary>
	/// 返回赛利亚房间
	/// 通过按键0和空格键返回赛利亚房间（大城镇区域38）
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void ReturnToSelia(CancellationToken token)
	{
		int num = 1;
		while (Data.GetBigTownArea() != 38 && !token.IsCancellationRequested)
		{
			TurnOffZero(token);
			SimulatedKeyMouse.KeyPress(Keys.D0, 800);
			Log.ToVMWarning($"👤 返回赛利亚房间！执行按键 0 -> Space {num}次！");
			SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
			num++;
		}
	}

	/// <summary>副本外或无疲劳：回城镇后按 0 瞬移至赛丽亚房间（对齐游戏快捷键设置）。</summary>
	public static void ReturnTownAndSelia(CancellationToken token)
	{
		if (token.IsCancellationRequested)
		{
			return;
		}
		SimulatedKeyMouse.ReleaseAllKeys();
		ReturnToTown(token);
		DateTime waitStart = DateTime.Now;
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(waitStart).TotalSeconds < 30.0)
		{
			if (Data.GetGameStatus() == 1 || Data.IsTown())
			{
				break;
			}
			Thread.Sleep(400);
		}
		TurnOffZero(token);
		ReturnToSelia(token);
		Global.g_ItemSkills = false;
		Global.g_RoomTime = DateTime.Now;
		Global.g_RoleTime = DateTime.Now;
	}

	/// <summary>
	/// W47：切角色 / 重选角色成功回到城镇、或异常回城后，复位本局状态：
	/// 清掉首房标记 g_IsFirstRoom 并把角色/房间/整局计时（含 g_DungeonStartTime）一并清零。
	/// 否则上一局的 g_IsFirstRoom=true 会残留到新角色，进图时跳过「首房初始化」，
	/// 沿用上一局整局计时，一进副本就触发 60 秒「副本超时回城」。
	/// </summary>
	public static void ResetRunStateForNewRun(string reason)
	{
		Global.g_IsFirstRoom = false;
		RunContext.Current.Clock.MarkAll();
		ActionLog.Step("线程", "本局复位", reason + " → 首房=False 计时清零");
	}

	/// <summary>
	/// 零点弹窗连续关闭失败上限（W36：超过后退出循环，避免无限点击）。
	/// </summary>
	internal const int ZeroPopupMaxCloseFailures = 3;

	/// <summary>
	/// 关闭零点弹窗
	/// 检测并关闭游戏中的零点弹窗（12点弹窗）
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void TurnOffZero(CancellationToken token)
	{
		if (!Data.IsOpenWindows(Address.零点窗口))
		{
			return;
		}
		int failedAttempts = 0;
		while (Data.IsOpenWindows(Address.零点窗口) && !token.IsCancellationRequested)
		{
			Log.ToMainWarning("👤 检测到零点弹窗，正在关闭！");
			SimulatedKeyMouse.MouseClick(GameCoor.系统_12点弹窗, MouseButton.Left, 30, 500, 3);
			if (!Data.IsOpenWindows(Address.零点窗口))
			{
				failedAttempts = 0;
				break;
			}
			failedAttempts++;
			if (failedAttempts >= ZeroPopupMaxCloseFailures)
			{
				string point = GameCoor.系统_12点弹窗.ToString();
				Log.ToMainWarning($"⚠️ 零点弹窗连续 {failedAttempts} 次关闭失败（坐标={point}），退出关闭循环");
				ActionLog.Step("系统", "零点弹窗", $"连续 {failedAttempts} 次关闭失败，退出关闭循环 坐标={point}");
				break;
			}
			Thread.Sleep(200);
		}
	}

	/// <summary>
	/// 走位/传送前关窗预处理（W37，W44 补畅玩窗口）：只在检测到已知会挡路的弹窗（零点弹窗、剧情支线窗口、
	/// 频道窗口、F2 畅玩窗口）时才动作；无弹窗时不点击、不按 ESC（避免城镇里无条件 ESC 误开系统菜单）。
	/// 零点弹窗优先用 W36 的确认按钮坐标（GameCoor.系统_12点弹窗 = 530,488，经 TurnOffZero，最多
	/// ZeroPopupMaxCloseFailures 轮）；仍开着再补按一次 ESC 并复查。剧情支线/频道窗口同样按一次 ESC 并复查。
	/// 畅玩窗口（Address.畅玩窗口ID，W43 确认开着时 Left/Right/Space 全被吃掉）按样本 DailyTaskThread.cs:64-75
	/// 口径 ESC 重试最多 5 次（WindowFlow.CloseByKey）。
	/// 返回 true = 无阻挡弹窗，可以开始走位；false = 仍有弹窗未关（或已取消），本轮不应走位。
	/// </summary>
	public static bool CloseWindowsBeforeWalk(CancellationToken token)
	{
		// W50：先处理「进入虚弱状态」确认弹窗（模态框会吃掉方向键/Space，窗口编号未配置=0 时本调用直接放行）
		if (!CloseWeaknessConfirmWindow(token))
		{
			return false;
		}
		bool zeroOpen = Address.零点窗口 > 0L && Data.IsOpenWindows(Address.零点窗口);
		bool storyOpen = Address.剧情支线窗口 > 0L && Data.IsOpenWindows(Address.剧情支线窗口);
		bool channelOpen = Address.频道窗口 > 0L && Data.IsOpenWindows(Address.频道窗口);
		bool joyOpen = Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID);
		return CloseWindowsBeforeWalkCore(
			zeroOpen,
			storyOpen,
			channelOpen,
			joyOpen,
			() => Address.零点窗口 > 0L && Data.IsOpenWindows(Address.零点窗口),
			() => (Address.剧情支线窗口 > 0L && Data.IsOpenWindows(Address.剧情支线窗口))
				|| (Address.频道窗口 > 0L && Data.IsOpenWindows(Address.频道窗口)),
			IsJoyWindowOpen,
			() => TurnOffZero(token),
			() => SimulatedKeyMouse.KeyPress(Keys.Escape, 300),
			CloseJoyWindow,
			text => ActionLog.Step("过图", "走位前关窗", text),
			token);
	}

	/// <summary>
	/// W37 关窗决策/执行核心（拆出来便于静态单测，不直接读游戏内存）。
	/// 无弹窗直接放行且不触发任何点击/按键；ESC 只在弹窗确实还开着时按，且每个分支最多一次（TurnOffZero 自身已有 3 轮上限）。
	/// W44：畅玩窗口分支用 closeJoy 委托（生产为 WindowFlow.CloseByKey ESC 最多 5 次，样本 DailyTaskThread.cs:64-75）。
	/// </summary>
	internal static bool CloseWindowsBeforeWalkCore(
		bool zeroOpen,
		bool storyOpen,
		bool channelOpen,
		bool joyOpen,
		Func<bool> isZeroOpen,
		Func<bool> isOtherOpen,
		Func<bool> isJoyOpen,
		Action turnOffZero,
		Action pressEscape,
		Func<bool> closeJoy,
		Action<string> logStep,
		CancellationToken token)
	{
		if (token.IsCancellationRequested)
		{
			return false;
		}
		if (!zeroOpen && !storyOpen && !channelOpen && !joyOpen)
		{
			return true;
		}
		if (zeroOpen)
		{
			Log.ToMainWarning("👤 走位前检测到零点弹窗，先尝试关闭！");
			turnOffZero();
			if (!token.IsCancellationRequested && isZeroOpen())
			{
				Log.ToMainWarning("👤 零点弹窗确认按钮关闭失败，走位前按一次 ESC 兜底");
				pressEscape();
			}
			bool stillOpen = isZeroOpen();
			logStep(stillOpen ? "零点弹窗仍开启" : "零点弹窗已关闭");
		}
		if (!token.IsCancellationRequested && (storyOpen || channelOpen))
		{
			if (isOtherOpen())
			{
				Log.ToMainWarning("👤 走位前检测到支线/频道窗口，按一次 ESC 关闭");
				pressEscape();
			}
			bool stillOpen = isOtherOpen();
			logStep(stillOpen ? "支线/频道窗口仍开启" : "支线/频道窗口已关闭");
		}
		// W44：F2 畅玩窗口开着时方向键/Space 全被吃掉（W43），走位前按 ESC 重试关闭（最多 5 次）。
		if (!token.IsCancellationRequested && joyOpen)
		{
			Log.ToMainWarning("👤 走位前检测到畅玩窗口(F2)，按 ESC 重试关闭（最多5次）");
			bool closed = closeJoy();
			logStep(closed ? "畅玩窗口已关闭" : "畅玩窗口仍开启");
		}
		bool clear = !token.IsCancellationRequested && !isZeroOpen() && !isOtherOpen() && !isJoyOpen();
		return clear;
	}

	/// <summary>W44：畅玩窗口(F2)是否开着（ID 未配置=0 时视为没开）。</summary>
	private static bool IsJoyWindowOpen()
	{
		return Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID);
	}

	/// <summary>W44：按样本 DailyTaskThread.cs:64-75 口径 ESC 最多 5 次关畅玩窗口；返回是否已关闭。</summary>
	private static bool CloseJoyWindow()
	{
		return WindowFlow.CloseByKey(() => Address.畅玩窗口ID > 0L && Data.IsOpenWindows(Address.畅玩窗口ID), Keys.Escape, "畅玩窗口", retries: 5, intervalMs: 200);
	}

	/// <summary>W50：虚弱确认弹窗「确认」按钮最多点击次数。</summary>
	internal const int WeaknessConfirmClickRetries = 2;

	/// <summary>W50：虚弱确认弹窗 Enter/Space 兜底按键轮数（每轮 Enter 1 次 + Space 1 次）。</summary>
	internal const int WeaknessConfirmKeyRetries = 2;

	/// <summary>W54：标题兜底——最多读取多少个打开窗口的标题（按编号升序；W51 现场低编号窗口仅 5 个）。</summary>
	internal const int WeaknessTitleScanMaxWindows = 48;

	/// <summary>W54：标题兜底「未命中」结果的缓存毫秒数（命中不缓存，保证点击/按键后立即复查）。</summary>
	internal const int WeaknessTitleScanNegativeCacheMs = 1500;

	/// <summary>W54：最近一次检测的命中来源：命中窗口编号 / 命中标题文本（空=非标题命中）。</summary>
	internal static int WeaknessTitleMatchWindowId = 0;
	internal static string WeaknessTitleMatchText = "";
	internal static string WeaknessTitleLastScanDetail = "";

	private static readonly object WeaknessTitleSync = new object();
	private static long _weaknessTitleLastScanTick = 0;
	private static bool _weaknessTitleLastScanMatched = false;

	/// <summary>
	/// W50/W54：「进入虚弱状态」确认弹窗是否开着。
	/// 先按窗口编号（已配置时）；未命中再走标题兜底（W54）。标题扫描失败时落回窗口编号结果（未配置=0 时行为同 W50）。
	/// </summary>
	internal static bool IsWeaknessConfirmOpen()
	{
		if (Address.虚弱确认窗口ID > 0L && Data.IsOpenWindows(Address.虚弱确认窗口ID))
		{
			WeaknessTitleMatchWindowId = (int)Address.虚弱确认窗口ID;
			WeaknessTitleMatchText = "";
			return true;
		}
		return IsWeaknessConfirmOpenByTitle();
	}

	/// <summary>
	/// W54：标题兜底——任一打开窗口的标题像「进入虚弱状态 / 放弃地下城」确认弹窗即视为打开。
	/// 扫描失败或未命中返回 false；未命中结果缓存 WeaknessTitleScanNegativeCacheMs 毫秒，避免每次走位前关窗都整表扫描。
	/// </summary>
	internal static bool IsWeaknessConfirmOpenByTitle()
	{
		lock (WeaknessTitleSync)
		{
			long now = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;
			if (!_weaknessTitleLastScanMatched && _weaknessTitleLastScanTick != 0 && now - _weaknessTitleLastScanTick < WeaknessTitleScanNegativeCacheMs)
			{
				return false;
			}
			int windowId;
			string title;
			string detail;
			bool scanOk;
			bool matched = TryScanWeaknessConfirmTitle(out windowId, out title, out detail, out scanOk);
			_weaknessTitleLastScanMatched = matched;
			_weaknessTitleLastScanTick = now;
			WeaknessTitleLastScanDetail = detail ?? "";
			if (matched)
			{
				WeaknessTitleMatchWindowId = windowId;
				WeaknessTitleMatchText = title ?? "";
				string hit = "窗口编号=0X" + windowId.ToString("X") + " 标题=" + (title ?? "");
				Log.ToMainWarning("🔎 虚弱确认弹窗标题命中：" + hit);
				ActionLog.Step("窗口", "虚弱确认标题命中", hit + "（可补 AddressData.txt 虚弱确认窗口ID）");
				return true;
			}
			WeaknessTitleMatchWindowId = 0;
			WeaknessTitleMatchText = "";
			return false;
		}
	}

	/// <summary>
	/// W54：窗口标题是否像「进入虚弱状态 / 放弃地下城」确认弹窗（纯函数，便于单测）。
	/// 含「虚弱」或「放弃地下城」，或同时含「放弃」与「地下城」（W51 现场标题：「放弃了你纳千海之天地下城」）。
	/// </summary>
	internal static bool TitleLooksLikeWeaknessConfirm(string title)
	{
		if (string.IsNullOrEmpty(title))
		{
			return false;
		}
		if (title.IndexOf("虚弱", StringComparison.Ordinal) >= 0)
		{
			return true;
		}
		if (title.IndexOf("放弃地下城", StringComparison.Ordinal) >= 0)
		{
			return true;
		}
		return title.IndexOf("放弃", StringComparison.Ordinal) >= 0 && title.IndexOf("地下城", StringComparison.Ordinal) >= 0;
	}

	/// <summary>
	/// W54：扫描当前打开窗口的标题，命中则带出窗口编号与标题。
	/// <paramref name="scanOk"/> = false 表示标题扫描失败（未命中时调用方落回窗口 ID 检测）。
	/// </summary>
	internal static bool TryScanWeaknessConfirmTitle(out int windowId, out string title, out string detail, out bool scanOk)
	{
		windowId = 0;
		title = "";
		detail = null;
		List<KeyValuePair<int, string>> titles = WindowProbe.ScanOpenTitles(WeaknessTitleScanMaxWindows, out detail, out scanOk);
		if (!scanOk || titles == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, string> kv in titles)
		{
			if (TitleLooksLikeWeaknessConfirm(kv.Value))
			{
				windowId = kv.Key;
				title = kv.Value;
				return true;
			}
		}
		return false;
	}

	/// <summary>W54：当前命中弹窗的日志描述（标题兜底命中带标题与窗口编号；窗口 ID 命中只带编号）。</summary>
	internal static string DescribeWeaknessConfirmMatch()
	{
		if (!string.IsNullOrEmpty(WeaknessTitleMatchText))
		{
			return "（标题命中：窗口编号=0X" + WeaknessTitleMatchWindowId.ToString("X") + " 标题=" + WeaknessTitleMatchText + "）";
		}
		if (Address.虚弱确认窗口ID > 0L)
		{
			return "（窗口编号=0X" + Address.虚弱确认窗口ID.ToString("X") + "）";
		}
		return "";
	}

	/// <summary>W50：虚弱确认弹窗「确认」按钮坐标是否已配置（0,0 = 未配置，W53 现场校准后填 GameCoor.系统_虚弱确认）。</summary>
	internal static bool IsWeaknessConfirmCoordinateConfigured()
	{
		return GameCoor.系统_虚弱确认.X > 0 && GameCoor.系统_虚弱确认.Y > 0;
	}

	/// <summary>
	/// W50：关闭放弃/超时回城后的「进入虚弱状态」确认弹窗（模态框，会吃掉方向键与选图按键）。
	/// 弹窗没开（含窗口编号未配置=0）直接返回 true，不点不按。
	/// 开着则：点「确认」坐标（已配置时，最多 WeaknessConfirmClickRetries 次）→ 短按 Enter / Space 兜底；
	/// 返回 true = 弹窗已关；false = 仍开着（或已取消），上层应跳过本轮走位/城镇处理。
	/// </summary>
	public static bool CloseWeaknessConfirmWindow(CancellationToken token)
	{
		if (!IsWeaknessConfirmOpen())
		{
			return true;
		}
		Log.ToMainWarning("👤 检测到「进入虚弱状态」确认弹窗，先关闭" + DescribeWeaknessConfirmMatch());
		Action clickConfirm = null;
		if (IsWeaknessConfirmCoordinateConfigured())
		{
			clickConfirm = () => SimulatedKeyMouse.MouseClick(GameCoor.系统_虚弱确认, MouseButton.Left, 30, 400);
		}
		return CloseWeaknessConfirmWindowCore(
			IsWeaknessConfirmOpen,
			clickConfirm,
			() => SimulatedKeyMouse.KeyPress(Keys.Return, 30, 60),
			() => SimulatedKeyMouse.KeyPress(Keys.Space, 30, 60),
			text => ActionLog.Step("过图", "虚弱确认弹窗", text),
			token);
	}

	/// <summary>
	/// W50 虚弱确认弹窗关闭决策/执行核心（拆出来便于静态单测，不直接读游戏内存）。
	/// isOpen 为 true 时才动作：clickConfirm（可为 null）最多 WeaknessConfirmClickRetries 次 → 每轮 pressEnter/pressSpace 共 WeaknessConfirmKeyRetries 轮；
	/// 每次动作后复查 isOpen，关掉即返回 true；取消返回 false；兜底用尽仍开着返回 false。
	/// </summary>
	internal static bool CloseWeaknessConfirmWindowCore(
		Func<bool> isOpen,
		Action clickConfirm,
		Action pressEnter,
		Action pressSpace,
		Action<string> logStep,
		CancellationToken token)
	{
		if (!isOpen())
		{
			return true;
		}
		if (token.IsCancellationRequested)
		{
			return false;
		}
		if (clickConfirm != null)
		{
			for (int i = 0; i < WeaknessConfirmClickRetries; i++)
			{
				if (token.IsCancellationRequested || !isOpen())
				{
					break;
				}
				clickConfirm();
				if (!isOpen())
				{
					logStep?.Invoke("已点击确认关闭");
					return true;
				}
			}
		}
		for (int j = 0; j < WeaknessConfirmKeyRetries; j++)
		{
			if (token.IsCancellationRequested || !isOpen())
			{
				break;
			}
			pressEnter?.Invoke();
			if (!isOpen())
			{
				logStep?.Invoke("已按 Enter 关闭");
				return true;
			}
			if (token.IsCancellationRequested || !isOpen())
			{
				break;
			}
			pressSpace?.Invoke();
			if (!isOpen())
			{
				logStep?.Invoke("已按 Space 关闭");
				return true;
			}
		}
		bool closed = !isOpen();
		logStep?.Invoke(closed ? "虚弱确认弹窗已关闭" : (token.IsCancellationRequested ? "已取消，虚弱确认弹窗未处理" : "虚弱确认弹窗仍未关闭（待校准窗口编号/确认坐标）"));
		return closed;
	}

	/// <summary>
	/// W50：把窗口表里「开着但地址表未登记」的窗口编号写进动作日志（W42 未进图熔断时调用），
	/// 便于现场识别新弹窗编号（例：放弃副本后的「进入虚弱状态」确认弹窗 → 填 AddressData.txt 的 虚弱确认窗口ID）。
	/// </summary>
	public static void LogUnknownOpenWindows(string tag)
	{
		try
		{
			string detail;
			List<int> open = WindowProbe.ScanOpenIds(out detail);
			if (open == null || open.Count == 0)
			{
				ActionLog.Step("窗口", "未知窗口扫描", (tag ?? "") + " 无打开窗口 detail=" + (detail ?? ""));
				return;
			}
			Dictionary<int, string> known = WindowProbe.KnownIds();
			List<int> unknown = WindowProbe.UnknownIds(open, known);
			string openText = string.Join(",", open.ConvertAll(id => WindowProbe.Describe(id, known)));
			string unknownText = ((unknown.Count == 0) ? "无" : string.Join(",", unknown.ConvertAll(id => "0x" + id.ToString("X"))));
			string titleText = ScanUnknownWindowTitles(unknown);
			ActionLog.Step("窗口", "未知窗口扫描", (tag ?? "") + " 开着=" + openText + " 未登记=" + unknownText + titleText + " " + (detail ?? ""));
		}
		catch (Exception ex)
		{
			ActionLog.Step("窗口", "未知窗口扫描", (tag ?? "") + " 异常=" + ex.Message);
		}
	}

	/// <summary>W54：给未知打开窗口带上标题文本（供 --scan-windows 缺失时从动作日志直接认出弹窗编号）。</summary>
	internal static string ScanUnknownWindowTitles(List<int> unknown)
	{
		try
		{
			string titleDetail;
			bool titleOk;
			List<KeyValuePair<int, string>> titles = WindowProbe.ScanOpenTitles(WeaknessTitleScanMaxWindows, out titleDetail, out titleOk);
			if (!titleOk || titles == null)
			{
				return " 标题扫描=失败";
			}
			if (titles.Count == 0)
			{
				return " 标题=无";
			}
			List<string> parts = new List<string>();
			foreach (KeyValuePair<int, string> kv in titles)
			{
				if (unknown != null && unknown.Contains(kv.Key))
				{
					parts.Add("0x" + kv.Key.ToString("X") + "[" + kv.Value + "]");
				}
			}
			return " 标题=" + ((parts.Count == 0) ? "未登记窗口均无标题" : string.Join(",", parts.ToArray()));
		}
		catch (Exception ex)
		{
			return " 标题扫描异常=" + ex.Message;
		}
	}

	/// <summary>
	/// 选择角色
	/// 通过菜单选择下一个角色继续自动化
	/// </summary>
	/// <param name="token">取消令牌</param>
	/// <param name="special">特殊职业代码（216或217需要额外处理）</param>
	public static void SelectRole(CancellationToken token, int special)
	{
		SimulatedKeyMouse.MouseMove(GameCoor.点击_每日进入副本);
		Log.ToMainSuccess("👤 当前角色已完成，准备切换下一个角色！");
		SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		// 等待菜单窗口打开
		while (!token.IsCancellationRequested && !Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 1000);
		}
		SimulatedKeyMouse.MouseClick(GameCoor.菜单_选择角色);
		DateTime now = DateTime.Now;
		// 等待角色选择完成（最多18秒）
		while (!token.IsCancellationRequested && Data.GetGameStatus() != 0 && Data.IsOpenWindows(Address.菜单ID) && DateTime.Now - now < TimeSpan.FromSeconds(18.0) && Data.GetGameStatus() != 0)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.菜单_选择角色, MouseButton.Left, 30, 300);
			SimulatedKeyMouse.MouseMove(GameCoordinate.reset1);
			// 特殊职业（216、217）需要额外按空格
			if (special == 216 || special == 217)
			{
				Thread.Sleep(100);
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
		}
		SimulatedKeyMouse.MouseMove(GameCoordinate.reset1);
		Thread.Sleep(1500);
		int loc = Data.GetCurrentRoleLocation();
		Global.g_SwitchExpectedLocation = Math.Min(loc + 1, Global.g_RoleTotal);
		Global.g_SwitchRightCount = 1;
		Global.g_isSwitchSuccessful = false;
		Global.g_SwitchBeforeFram = Global.g_roleInfo.Fram > 0 ? Global.g_roleInfo.Fram : Data.GetRoleFarm();
	}

	/// <summary>
	/// 解析角色Display序号。
	/// </summary>
	private static int ResolveRoleDisplayIndex()
	{
		if (Global.g_RoleRunIndex > 0)
		{
			return Global.g_RoleRunIndex;
		}
		return Data.GetCurrentRoleLocation();
	}

	/// <summary>城镇内刷新角色摘要日志 + 状态栏</summary>
	public static void PublishRoleStatus()
	{
		Global.g_roleInfo = Data.GetRoleInfo();
		int loc = ResolveRoleDisplayIndex();
		int pl = Data.GetCurrentPL();
		Global.g_RoleStatusLine = $"第{loc}/{Global.g_RoleTotal} {Global.g_roleInfo.Type1}-{Global.g_roleInfo.Type2} Lv{Global.g_roleInfo.Level} 名望{Global.g_roleInfo.Fram} 疲劳{pl}";
		Log.ToMainInfo("👤 当前角色：" + Global.g_RoleStatusLine);
		RoleStatusChanged?.Invoke(Global.g_RoleStatusLine);
	}

	/// <summary>
	/// 角色状态变更。
	/// </summary>
	public static event Action<string> RoleStatusChanged;

	/// <summary>选角界面：优先方向键 Right 切下一格 → 点「游戏开始」/空格进本；鼠标点槽仅兜底</summary>
	public static void ConfirmRoleSwitchOnSelectScreen(CancellationToken token)
	{
		if (Data.GetGameStatus() != 0)
		{
			return;
		}
		Thread.Sleep(800);
		int target = Global.g_SwitchExpectedLocation > 0 ? Global.g_SwitchExpectedLocation : Math.Min(Data.GetCurrentRoleLocation() + 1, Global.g_RoleTotal);
		int rights = Global.g_SwitchRightCount > 0 ? Global.g_SwitchRightCount : 1;
		for (int i = 0; i < rights && !token.IsCancellationRequested; i++)
		{
			SimulatedKeyMouse.KeyPress(Keys.Right, 450);
			Thread.Sleep(450);
		}
		Thread.Sleep(650);
		DateTime enterStart = DateTime.Now;
		while (Data.GetGameStatus() == 0 && DateTime.Now.Subtract(enterStart).TotalSeconds < 12.0 && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.点击_换角游戏开始, MouseButton.Left, 40, 450);
			Thread.Sleep(350);
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			Thread.Sleep(450);
		}
		if (Data.GetGameStatus() == 0 && !token.IsCancellationRequested)
		{
			Log.ToMainWarning("方向键切角后进本未响应，尝试鼠标点选第 " + target + " 槽…");
			CoordinateType slot = GameCoor.GetRoleSelectSlot(target);
			SimulatedKeyMouse.MouseClick(slot, MouseButton.Left, 40, 400, 2);
			Thread.Sleep(500);
			enterStart = DateTime.Now;
			while (Data.GetGameStatus() == 0 && DateTime.Now.Subtract(enterStart).TotalSeconds < 8.0 && !token.IsCancellationRequested)
			{
				SimulatedKeyMouse.MouseClick(GameCoor.点击_换角游戏开始, MouseButton.Left, 40, 400);
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			}
		}
		DateTime loadStart = DateTime.Now;
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(loadStart).TotalSeconds < 45.0)
		{
			int st = Data.GetGameStatus();
			if (st == 1)
			{
				Thread.Sleep(2000);
				Global.g_isSwitchSuccessful = false;
				Global.g_roleInfo = Data.GetRoleInfo();
				bool fameChanged = Global.g_SwitchBeforeFram > 0 && Global.g_roleInfo.Fram != Global.g_SwitchBeforeFram;
				SwitchRolesForPrint();
				PublishRoleStatus();
				int loc = Data.GetCurrentRoleLocation();
				if (!fameChanged && Global.g_SwitchExpectedLocation > 1)
				{
					Log.ToMainWarning($"切换后名望仍为 {Global.g_roleInfo.Fram}（切前 {Global.g_SwitchBeforeFram}），可能未换到第{target}个；可在 SelectRole 增大 g_SwitchRightCount 或检查 Right 键");
				}
				else if (loc != Global.g_SwitchExpectedLocation && fameChanged)
				{
					Log.ToMainInfo($"DMA 角色序号={loc}，名望已变，按第 {Global.g_SwitchExpectedLocation} 个继续（普通角色位置偏移可后续修）");
				}
				if (fameChanged)
				{
					Global.g_RoleRunIndex = target;
				}
				Global.g_SwitchBeforeFram = 0;
				ResetRunStateForNewRun("切角成功回到城镇");
				Log.ToMainSuccess("👥 切换角色完成！正在进入游戏...");
				return;
			}
			if (st == 5 || st == 19)
			{
				Thread.Sleep(500);
			}
			else
			{
				Thread.Sleep(200);
			}
		}
		Log.ToMainWarning("选角后未进入城镇（超时），请手动确认是否切换成功");
	}

	/// <summary>
	/// 切换角色时打印日志
	/// 记录当前正在处理的角色序号
	/// </summary>
	public static void SwitchRolesForPrint()
	{
		if (!Global.g_isSwitchSuccessful)
		{
			int idx = ResolveRoleDisplayIndex();
			Log.ToMainSuccess($"🎮 进行第 {idx} / {Global.g_RoleTotal} 个角色自动化操作!", send: true);
			Global.g_isSwitchSuccessful = true;
		}
	}

	/// <summary>
	/// 返回城镇
	/// 从副本中返回城镇（游戏状态3时）
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void ReturnToTown(CancellationToken token)
	{
		if (Data.GetGameStatus() == 3)
		{
			// 等待菜单窗口打开
			while (!Data.IsOpenWindows(Address.菜单ID) && Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
				Thread.Sleep(200);
			}
			// 点击返回城镇按钮（2026-10-25：作者最多点 4 次，我们也加上限，避免回城失败时死循环）
			int townRetry = 0;
			while (Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
			{
				SimulatedKeyMouse.MouseClick(GameCoor.菜单_返回城镇);
				SimulatedKeyMouse.KeyPress(Keys.Space);
				Thread.Sleep(500);
				if (++townRetry > 3)
				{
					if (Data.IsOpenWindows(Address.菜单ID))
					{
						SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
					}
					break;
				}
			}
			SimulatedKeyMouse.MouseMove(GameCoor.系统_右下空白);
		}
	}

	/// <summary>
	/// 重新选择角色
	/// 当获取数据失败时，重新选择角色以刷新数据
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void ReselectRole(CancellationToken token)
	{
		Log.ToMainError("🔗 获取数据失败,即将重选角色刷新数据！");
		SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		// 等待菜单窗口打开
		while (!token.IsCancellationRequested && !Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
		SimulatedKeyMouse.MouseClick(GameCoor.菜单_选择角色);
		DateTime now = DateTime.Now;
		// 等待角色选择完成（最多18秒）
		while (!token.IsCancellationRequested && Data.GetGameStatus() == 1 && DateTime.Now - now < TimeSpan.FromSeconds(18.0))
		{
			Thread.Sleep(1000);
			if (Data.GetGameStatus() == 0)
			{
				break;
			}
			if (!Data.IsOpenWindows(Address.菜单ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
			else
			{
				SimulatedKeyMouse.MouseClick(GameCoor.菜单_选择角色);
			}
		}
		Thread.Sleep(500);
		// 等待游戏开始（最多5秒）
		now = DateTime.Now;
		while (Data.GetGameStatus() == 0 && DateTime.Now.Subtract(now).TotalSeconds < 5.0 && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.点击_换角游戏开始, MouseButton.Left, 30, 500);
			SimulatedKeyMouse.KeyPress(Keys.Space);
		}
		Thread.Sleep(3000);
		ResetRunStateForNewRun("重选角色成功回到城镇");
		Log.ToMainSuccess("👤 刷新数据成功！");
	}

	/// <summary>
	/// 仓库存储
	/// 打开仓库并存储材料（如果material为true）
	/// </summary>
	/// <param name="material">是否存储材料</param>
	/// <param name="token">取消令牌</param>
	public static void WarehouseStorage(bool material, CancellationToken token)
	{
		// 关闭传送阵和菜单窗口
		if (Data.IsOpenWindows(Address.传送阵ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.F2);
		}
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		if (!material)
		{
			return;
		}
		// 尝试打开仓库（最多5次）
		for (int i = 0; i < 5 && !token.IsCancellationRequested; i++)
		{
			TurnOffZero(token);
			SimulatedKeyMouse.MouseClick(GameCoor.系统_仓库位置, MouseButton.Left, 30, 1000);
			if (Data.IsOpenWindows(Address.仓库ID))
			{
				int warehouseGrid = Data.GetWarehouseGrid();
				int totalGrid = Data.GetTotalGrid();
				bool flag = warehouseGrid >= totalGrid;
				Data.GetAccountCoordinate(flag ? warehouseGrid : totalGrid, flag);
				// 2026-12-15 W25：旧表「选中金库分页」(0x1506D0530) 已失效恒 0，盲按 Tab 后不校验，
				// 实际停在哪个页签就把材料存进哪个页（存错金库类型）。GetCofferTabPage 现改读
				// 金库总格+4 的现行页签字段；这里循环切到 账号金库(2) 并复核，切不到就取消存仓。
				int tabPage = Data.GetCofferTabPage();
				int tabGuard = 0;
				while (!token.IsCancellationRequested && tabPage >= 0 && tabPage != Data.CofferTabAccountVault && tabGuard++ < 6)
				{
					SimulatedKeyMouse.KeyPress(Keys.Tab, 300);
					tabPage = Data.GetCofferTabPage();
				}
				ActionLog.Step("仓库", "存材料", "账号金库页签=" + tabPage);
				if (tabPage != Data.CofferTabAccountVault)
				{
					ActionLog.Step("仓库", "存材料", "未切到账号金库页(页签=" + tabPage + ")，取消存仓");
					Log.ToMainWarning("未切到账号金库页(页签=" + tabPage + ")，取消存仓");
					if (Data.IsOpenWindows(Address.仓库ID))
					{
						SimulatedKeyMouse.KeyPress(Keys.Escape);
					}
					return;
				}
				// 如果material为true，执行一键存材料
				if (material)
				{
					SimulatedKeyMouse.KeyPress(Keys.A, 500);
					SimulatedKeyMouse.KeyPress(Keys.A, 500);
					SimulatedKeyMouse.MouseClick(GameCoor.系统_转移确认, MouseButton.Left, 30, 500);
					SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
					Log.ToMainSuccess("👤 一键存材料完成！");
				}
				if (Data.IsOpenWindows(Address.仓库ID))
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape);
				}
				return;
			}
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
			SimulatedKeyMouse.KeyPress(Keys.Escape);
			if (Data.IsOpenWindows(Address.菜单ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
		}
		Log.ToMainWarning("尝试五次打开金库失败，执行下一步！");
	}

	/// <summary>
	/// 关闭所有窗口
	/// 通过按Escape键关闭所有打开的窗口
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void CloseAllWindows(CancellationToken token)
	{
		// 等待菜单窗口打开
		while (!Data.IsOpenWindows(Address.菜单ID) && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
		// 关闭菜单窗口
		while (Data.IsOpenWindows(Address.菜单ID) && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
	}
}
