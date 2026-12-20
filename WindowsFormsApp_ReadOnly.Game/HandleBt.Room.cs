using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 过图、通关和周本门坐标。
/// </summary>
internal partial class HandleBt
{
	/// <summary>W61：结算界面连续 F10 无应答后改按 F12 的阈值（按 F10 次数计）。</summary>
	private const int PassGameF10MaxAttempts = 3;


	/// <summary>
	/// settle房间按键。
	/// </summary>
	private static long _settleRoomKey;

	/// <summary>刚进新房间：等实体表刷新、禁止过图/RoleTimeOut 抢方向。</summary>
	public static bool IsRoomSettling()
	{
		if (_settleUntil <= DateTime.Now)
		{
			return false;
		}
		return Data.GetRoomKey() == _settleRoomKey;
	}

	/// <summary>
	/// 记录刚进入的房间键，供过图和结算去重。
	/// </summary>
	/// <param name="roomKey">房间唯一键。</param>
	public static void MarkRoomEntered(long roomKey)
	{
		_settleRoomKey = roomKey;
		_settleUntil = DateTime.Now.AddSeconds(4.5);
		Global.g_RoomTime = DateTime.Now;
		Global.g_RoleTime = DateTime.Now;
		Global.g_TimeUp = false;
		Global.g_TimeDown = false;
		Global.g_PassDirection = -1;
		InvalidatePassDoor();
		SimulatedKeyMouse.ReleaseAllKeys();
	}

	/// <summary>
	/// 过门点缓存：同一房间 2s 内复用上次算出来的门。
	/// FindingWayRoom 里的 GetNearestPassDoorCoordinate 是全表扫地图对象（一次几十~几百次 DMA 读），
	/// 以前每轮主循环都跑一遍，光这一步就能让角色站着不动半秒以上。
	/// </summary>
	private static CoordinateType _passDoorCache;
	private static long _passDoorCacheRoomKey = long.MinValue;
	private static int _passDoorCacheRoomX = int.MinValue;
	private static int _passDoorCacheRoomY = int.MinValue;
	private static DateTime _passDoorCacheAt = DateTime.MinValue;

	/// <summary>作废过门点缓存（过图、到门、卡门处理后调用）。</summary>
	public static void InvalidatePassDoor()
	{
		_passDoorCache = default(CoordinateType);
		_passDoorCacheRoomKey = long.MinValue;
		_passDoorCacheRoomX = int.MinValue;
		_passDoorCacheRoomY = int.MinValue;
		_passDoorCacheAt = DateTime.MinValue;
	}

	/// <summary>取过门点：命中缓存直接返回（fresh=false），否则重算一次。</summary>
	/// <param name="roomKey">当前房间唯一键</param>
	/// <param name="roomCoord">当前房网格坐标</param>
	/// <param name="fresh">本次是否重算（重算才打日志、才蹭技能）</param>
	private static CoordinateType ResolvePassDoor(long roomKey, CoordinateType roomCoord, out bool fresh)
	{
		if ((_passDoorCache.X > 0 || _passDoorCache.Y > 0)
			&& _passDoorCacheRoomKey == roomKey
			&& _passDoorCacheRoomX == roomCoord.X
			&& _passDoorCacheRoomY == roomCoord.Y
			&& DateTime.Now.Subtract(_passDoorCacheAt).TotalMilliseconds < 2000.0)
		{
			fresh = false;
			return _passDoorCache;
		}
		CoordinateType door = Data.PickPassMoveTarget(FindingWayRoom());
		_passDoorCache = door;
		_passDoorCacheRoomKey = roomKey;
		_passDoorCacheRoomX = roomCoord.X;
		_passDoorCacheRoomY = roomCoord.Y;
		_passDoorCacheAt = DateTime.Now;
		fresh = true;
		return door;
	}

	/// <summary>
	/// 6.16 A32B7011：算过门坐标 → 可选蹭技能 → 连续走位 → 卡门处理。
	/// 走位用 <see cref="RoleRunning.WalkHold"/>（按住不松）；门点按房间缓存 2s，
	/// 一轮最多走 3 段，段间不重算门也不打日志 —— 以前每段都要 900ms 点按 + 全表重新找门，
	/// 表现就是「走一下停半天」。
	/// </summary>
	public static void PassRoom(CancellationToken token)
	{
		if (token.IsCancellationRequested)
		{
			return;
		}
		// W52：已进入副本（状态 3）后不再因疲劳不足回城/回赛丽亚，正常过门打图；疲劳只影响城镇选图/换角色。
		long roomKeyBefore = Data.GetRoomKey();
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		Global.g_CurMapCode = Data.GetMapCode();
		bool doorFresh;
		Global.g_NextRoom = ResolvePassDoor(roomKeyBefore, currentRoomCoordinate, out doorFresh);
		if (doorFresh)
		{
			// 只有重算门这一轮才付「读地图名 / 数活怪 / 蹭技能」的代价，其余轮次直接走
			CoordinateType me = Data.GetRoleCoordinate();
			ActionLog.Step("过图", "目标门", $"门=({Global.g_NextRoom.X},{Global.g_NextRoom.Y}) 房间坐标=({currentRoomCoordinate.X},{currentRoomCoordinate.Y}) 角色=({me.X},{me.Y}) 地图={Data.GetMapName()} 活怪={Data.CountLiveMonsters()} dir={Global.g_PassDirection}");
			if (Config.g_SkillClearEnabled)
			{
				RoleRunning.SkillPassMap(Global.g_NextRoom);
			}
		}
		if (!Data.IsPlausiblePassDoor(Global.g_NextRoom.X, Global.g_NextRoom.Y))
		{
			RoleRunning.StopWalkHold();
			if (doorFresh)
			{
				ActionLog.Step("过图", "门点不可信", $"门=({Global.g_NextRoom.X},{Global.g_NextRoom.Y}) 未通过量级校验，停手等待重算");
			}
			return;
		}
		DateTime walkStart = DateTime.Now;
		bool passed = false;
		// 只走一小片（320ms）就把主循环还回去：过门不再是「一口气连走 1.1~3.3s」，
		// 期间打怪/捡物/超时判定的延迟从 1~3.6s 压到 ~350ms（实测 处理 p50=1151ms、p95=3613ms）。
		// 门点有 2s 缓存，下一轮进来直接续走，不用重算。
		RoleRunning.WalkExit exit = RoleRunning.WalkExit.Timeout;
		exit = RoleRunning.WalkHold(Global.g_NextRoom, Fault.Door, token, 320);
		if (Data.GetRoomKey() != roomKeyBefore)
		{
			passed = true;
		}
		else
		{
			CoordinateType gridNow = Data.GetCurrentRoomCoordinate();
			if (gridNow.X != currentRoomCoordinate.X || gridNow.Y != currentRoomCoordinate.Y)
			{
				passed = true;
			}
		}
		if (passed)
		{
			ActionLog.Step("过图", "过图完成", $"用时={(int)DateTime.Now.Subtract(walkStart).TotalMilliseconds}ms 门=({Global.g_NextRoom.X},{Global.g_NextRoom.Y})");
			RoleRunning.StopWalkHold();
			MarkRoomEntered(Data.GetRoomKey());
			Global.g_LastRoom.X = currentRoomCoordinate.X;
			Global.g_LastRoom.Y = currentRoomCoordinate.Y;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			SimulatedKeyMouse.ReleaseAllKeys();
			Thread.Sleep(700);
			return;
		}
		if (exit == RoleRunning.WalkExit.Blocked)
		{
			// 有窗口挡着时方向键不生效：按一次 Esc 关掉，下一轮继续走（原 MoveTo 的老做法）
			RoleRunning.StopWalkHold();
			SimulatedKeyMouse.ReleaseAllKeys();
			SimulatedKeyMouse.KeyPress(Keys.Escape, 120);
			Thread.Sleep(250);
			ActionLog.Step("过图", "窗口挡路", "已按 Esc，下一轮继续走门");
			return;
		}
		if (exit == RoleRunning.WalkExit.Cancelled)
		{
			RoleRunning.StopWalkHold();
			return;
		}
		if (exit == RoleRunning.WalkExit.NoProgress)
		{
			// W50：900ms 无位移后先做短点按脱困（原实现只停走位，人在远处时下一轮仍按同方向死循环到 60 秒超时）
			RoleRunning.StopWalkHold();
			if (HandlePassRoomNoProgress(token, roomKeyBefore, currentRoomCoordinate))
			{
				return;
			}
		}
		if (RoleRunning.Run(Global.g_NextRoom, Fault.Door))
		{
			// 已经站在门上还不过：换门/卡门处理，别复用旧门点
			RoleRunning.StopWalkHold();
			InvalidatePassDoor();
			General.StuckDoorHandle();
		}
	}

	/// <summary>W50：卡图脱困单次试探点按时长（毫秒）。</summary>
	internal const int PassRoomUnstickTapMs = 300;

	/// <summary>W50：同一房间同一门连续脱困试探上限（到顶后冷却再试，避免每轮刷屏）。</summary>
	internal const int PassRoomUnstickLimit = 6;

	/// <summary>W50：脱困试探判定「有位移」的最小像素和。</summary>
	internal const int PassRoomUnstickMovedPx = 8;

	/// <summary>W50：脱困试探全部失败后，到下次重新开始试探的冷却（毫秒）。</summary>
	internal const int PassRoomUnstickCooldownMs = 3000;

	private static int _passUnstickRound = 1;
	private static int _passUnstickAttempts;
	private static int _passUnstickAtMs;
	private static long _passUnstickRoomKey = long.MinValue;
	private static int _passUnstickRoomX = int.MinValue;
	private static int _passUnstickRoomY = int.MinValue;
	private static int _passUnstickDoorX = int.MinValue;
	private static int _passUnstickDoorY = int.MinValue;

	/// <summary>
	/// W50：卡图脱困第 attempt 次（1 起）试探的方向键。
	/// 6 步一轮：只按主轴（斜向被墙角挡住时单轴可滑出）→ 后退一步 → 垂直主轴侧移 A → 侧移 B → 后退+侧移 A → 侧移 B+主轴；
	/// round（1..3）每轮把起始步后移 2 格，保证 6 步全失败后换顺序再试。
	/// </summary>
	internal static void PassRoomUnstickKeys(int attempt, int round, int dx, int dy, out Keys k1, out Keys k2)
	{
		k1 = Keys.None;
		k2 = Keys.None;
		if (attempt < 1)
		{
			return;
		}
		Keys kx = ((dx > 0) ? Keys.Right : ((dx < 0) ? Keys.Left : Keys.None));
		Keys ky = ((dy > 0) ? Keys.Down : ((dy < 0) ? Keys.Up : Keys.None));
		Keys rx = ((dx > 0) ? Keys.Left : ((dx < 0) ? Keys.Right : Keys.None));
		Keys ry = ((dy > 0) ? Keys.Up : ((dy < 0) ? Keys.Down : Keys.None));
		bool horizontalMajor = Math.Abs(dx) >= Math.Abs(dy);
		Keys major = (horizontalMajor ? kx : ky);
		Keys back = (horizontalMajor ? rx : ry);
		Keys perpA = (horizontalMajor ? Keys.Down : Keys.Right);
		Keys perpB = (horizontalMajor ? Keys.Up : Keys.Left);
		int r = ((round < 1) ? 1 : ((round - 1) % 3 + 1));
		int step = ((attempt - 1) + (r - 1) * 2) % 6;
		switch (step)
		{
		case 0:
			k1 = major;
			break;
		case 1:
			k1 = back;
			break;
		case 2:
			k1 = perpA;
			break;
		case 3:
			k1 = perpB;
			break;
		case 4:
			k1 = back;
			k2 = perpA;
			break;
		case 5:
			k1 = perpB;
			k2 = major;
			break;
		}
		if (k1 == Keys.None)
		{
			k1 = k2;
			k2 = Keys.None;
		}
		if (k2 == k1)
		{
			k2 = Keys.None;
		}
	}

	/// <summary>
	/// W50：WalkHold 判 NoProgress（900ms 无位移）后的卡图脱困（修复 100005064 房间(1,4) 原地按 Right/Up 55 秒死循环）。
	/// 每次试探点按一个方向 300ms 并量位移：有位移或换房 → 清零计数返回 true（本轮结束，下一轮按新位置继续走门）；
	/// 同一房间同一门连续 PassRoomUnstickLimit 次没位移 → 冷却 PassRoomUnstickCooldownMs 后换一轮方向再试；
	/// 冷却期内返回 false，交回原「到门/卡门」分支。
	/// </summary>
	private static bool HandlePassRoomNoProgress(CancellationToken token, long roomKeyBefore, CoordinateType roomCoord)
	{
		if (token.IsCancellationRequested)
		{
			return true;
		}
		CoordinateType door = Global.g_NextRoom;
		if (_passUnstickRoomKey != roomKeyBefore || _passUnstickRoomX != roomCoord.X || _passUnstickRoomY != roomCoord.Y
			|| _passUnstickDoorX != door.X || _passUnstickDoorY != door.Y)
		{
			_passUnstickRoomKey = roomKeyBefore;
			_passUnstickRoomX = roomCoord.X;
			_passUnstickRoomY = roomCoord.Y;
			_passUnstickDoorX = door.X;
			_passUnstickDoorY = door.Y;
			_passUnstickAttempts = 0;
			_passUnstickRound = 1;
		}
		if (_passUnstickAttempts >= PassRoomUnstickLimit)
		{
			if (Environment.TickCount - _passUnstickAtMs < PassRoomUnstickCooldownMs)
			{
				return false;
			}
			_passUnstickAttempts = 0;
			_passUnstickRound = ((_passUnstickRound % 3) + 1);
		}
		_passUnstickAttempts++;
		_passUnstickAtMs = Environment.TickCount;
		int attempt = _passUnstickAttempts;
		CoordinateType me = Data.GetRoleCoordinate();
		PassRoomUnstickKeys(attempt, _passUnstickRound, door.X - me.X, door.Y - me.Y, out Keys k1, out Keys k2);
		if (k1 == Keys.None)
		{
			return false;
		}
		RoleRunning.TapKeys(k1, k2, PassRoomUnstickTapMs, 40);
		Thread.Sleep(80);
		CoordinateType after = Data.GetRoleCoordinate();
		CoordinateType roomNow = Data.GetCurrentRoomCoordinate();
		bool roomChanged = Data.GetRoomKey() != roomKeyBefore || roomNow.X != roomCoord.X || roomNow.Y != roomCoord.Y;
		int moved = Math.Abs(after.X - me.X) + Math.Abs(after.Y - me.Y);
		string keysText = ((k2 == Keys.None) ? k1.ToString() : (k1 + "+" + k2));
		if (roomChanged)
		{
			_passUnstickAttempts = 0;
			_passUnstickRound = 1;
			ActionLog.Step("过图", "卡图脱困", $"第{attempt}次 {keysText} 试探中已换房 角色=({me.X},{me.Y})→({after.X},{after.Y})");
			return true;
		}
		if (moved >= PassRoomUnstickMovedPx)
		{
			_passUnstickAttempts = 0;
			_passUnstickRound = 1;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			ActionLog.Step("过图", "卡图脱困", $"第{attempt}次 {keysText} 成功 位移={moved} 角色=({me.X},{me.Y})→({after.X},{after.Y}) 门=({door.X},{door.Y})");
			return true;
		}
		if (attempt >= PassRoomUnstickLimit)
		{
			InvalidatePassDoor();
			ActionLog.Step("过图", "卡图脱困", $"第{attempt}次 {keysText} 仍无位移 连续{attempt}次失败 角色=({me.X},{me.Y}) 门=({door.X},{door.Y})，作废门点缓存 冷却{PassRoomUnstickCooldownMs}ms后换方向");
			return false;
		}
		ActionLog.Step("过图", "卡图脱困", $"第{attempt}次 {keysText} 仍无位移 角色=({me.X},{me.Y}) 门=({door.X},{door.Y}) 进度={attempt}/{PassRoomUnstickLimit}");
		return true;
	}

	/// <summary>
	/// 通过游戏。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void PassGame(CancellationToken token)
	{
		Global.g_CurMapCode = Data.GetMapCode();
		// W32：100005067 调律之边界与 100005014 同为深渊结算（看评分/翻牌），不以 BOSS 房坐标为准。
		if (Global.g_CurMapCode == 100005014 || Global.g_CurMapCode == 100005067)
		{
			if (!Data.IsAbyssFinalMapReadyForSettlement())
			{
				return;
			}
		}
		else if (!Data.IsBOSSRoom())
		{
			return;
		}
		Global.g_IsFirstRoom = false;
		DateTime flipStart = DateTime.Now;
		while (!Data.IsFlippFinish() && !token.IsCancellationRequested)
		{
			// 作者 AA330321 的双层超时：外环 30s，避免白牌/翻牌界面卡死时整轮线程粘在这里
			if (DateTime.Now.Subtract(flipStart).TotalSeconds > 30.0)
			{
				Log.ToMainWarning("结算超时 30s 仍未结束，强制退出本轮结算");
				break;
			}
			if (Global.g_CurMapCode == 100004193 || (Global.g_CurMapCode == 100004194 && !Data.IsFlipping()))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape, 400);
				SimulatedKeyMouse.KeyPress(Keys.Space, 400);
				if (Global.g_CurMapCode == 100004193)
				{
					BaiyunEnter = true;
				}
				if (Global.g_CurMapCode == 100004194)
				{
					DarisEnter = true;
				}
			}
			if (Data.IsFlipping())
			{
				SimulatedKeyMouse.MouseClick(GameCoor.点击_通关翻牌);
			}
			SimulatedKeyMouse.ReleaseAllKeys();
			Thread.Sleep(800);
		}
		if (!Global.g_ItemSkills)
		{
			SimulatedKeyMouse.KeyPress(Keys.V);
			Global.g_ItemSkills = true;
			for (int i = 0; i < 10; i++)
			{
				if (!Data.IsUnderGoods())
				{
					break;
				}
				if (token.IsCancellationRequested)
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.X, 300);
			}
		}
		General.PassGameForPrint();
		// W61：连续 F10 无应答熔断计数（一次 PassGame 调用内有效）。
		int f10Attempts = 0;
		bool f10Escalated = false;
		DateTime now = DateTime.Now;
		while (Data.IsInPassGameSettlementPhase() && DateTime.Now.Subtract(now).TotalSeconds < 30.0 && !token.IsCancellationRequested)
		{
			DateTime now2 = DateTime.Now;
			SimulatedKeyMouse.ReleaseAllKeys();
			Global.g_isMaterialSufficient = IsSufficient(Global.g_CurMapCode);
			while (Data.IsInPassGameSettlementPhase() && DateTime.Now.Subtract(now2).TotalSeconds < 20.0 && !token.IsCancellationRequested)
			{
				if (Data.IsOpenWindows(Address.商店ID))
				{
					Purchase(token);
				}
				if (!Data.IsInPassGameSettlementPhase() || Data.GetGameStatus() != 3)
				{
					return;
				}
				long goodsPointer = General.GetGoodsPointer();
				if (DateTime.Now.Subtract(now2).TotalSeconds > 30.0)
				{
					General.RoomTimeOut(goodsPointer);
				}
				if (goodsPointer > 0)
				{
					General.PickUpItems(goodsPointer);
					continue;
				}
				SimulatedKeyMouse.ReleaseAllKeys();
				while (Config.g_ReputationRangeEnabled && !Global.g_OnePlusone && !token.IsCancellationRequested && Global.g_CurMapCode != 100004193 && Global.g_CurMapCode != 100004194)
				{
					if (Data.GetGameStatus() == 2)
					{
						return;
					}
					SimulatedKeyMouse.KeyPress(Keys.Space, 200);
					if (DateTime.Now.Subtract(now2).TotalSeconds > 10.0 && !token.IsCancellationRequested)
					{
						Global.g_OnePlusone = true;
						General.ReturnToTown(token);
					}
				}
				bool abandon = ShouldAbandonDungeon(token);
				if (abandon || f10Escalated)
				{
					SimulatedKeyMouse.KeyPress(Keys.F12, 800);
				}
				else if (f10Attempts >= PassGameF10MaxAttempts)
				{
					// W61：连续 3 次 F10 后仍停在结算（status==3，本轮入口已校验）→ 熔断改按 F12，
					// 之后保持 F12 直到离开结算，不再切回 F10；日志只在切换时记一次。
					f10Escalated = true;
					ActionLog.Step("搬砖", "F10无效改F12", $"连续{PassGameF10MaxAttempts}次F10仍停在结算 地图={Global.g_CurMapCode} 状态={Data.GetGameStatus()} → 改按F12直到离开结算");
					SimulatedKeyMouse.KeyPress(Keys.F12, 800);
				}
				else
				{
					f10Attempts++;
					SimulatedKeyMouse.KeyPress(Keys.F10, 800);
				}
			}
		}
		if (Data.IsInPassGameSettlementPhase())
		{
			// W52：图内不再按疲劳分流回赛丽亚，结算兜底统一普通回城。
			General.ReturnToTown(token);
		}
	}

	/// <summary>
	/// 查找ingWay房间。
	/// </summary>
	public static CoordinateType FindingWayRoom()
	{
		Global.g_CurMapCode = Data.GetMapCode();
		string mapName = Data.GetMapName() ?? "";
		if (Global.g_CurMapCode == 100004193)
		{
			return GetBaiyunDoorCoordinate();
		}
		if (Global.g_CurMapCode == 100004194)
		{
			return GetDarisDoorCoordinate();
		}
		// 6.16 A88A5BA5：最终调律者 / 深渊 100005014 固定过门点
		// 固定点只有在角色坐标可信时才成立：坐标读坏时 (8000,200) 永远落在角色左侧，会把方向判断带偏、角色顶墙不动。
		if (Global.g_CurMapCode == 100005014)
		{
			CoordinateType abyssRole = Data.GetRoleCoordinate();
			if ((abyssRole.X != 0 || abyssRole.Y != 0) && Data.IsPlausibleRoleCoordinate(abyssRole))
			{
				Global.g_PassDirection = 0;
				return new CoordinateType(8000, 200);
			}
			ActionLog.Step("搬砖", "深渊固定门点跳过", $"角色坐标=({abyssRole.X},{abyssRole.Y}) 不可信 → 改走常规找门");
		}
		CoordinateType passDoor = Data.GetForwardPassDoorCoordinate();
		if (Data.IsPlausiblePassDoor(passDoor, Data.GetRoleCoordinate()))
		{
			return passDoor;
		}
		int shunDir;
		CoordinateType shunTu = Data.GetFarthestShunTuDoorCoordinate(out shunDir);
		if (Data.IsPlausiblePassDoor(shunTu.X, shunTu.Y))
		{
			if (shunDir >= 0)
			{
				Global.g_PassDirection = shunDir;
			}
			return shunTu;
		}
		if (shunTu.X != 0 || shunTu.Y != 0)
		{
			ActionLog.Step("过图", "顺图矩形无效", $"shunTu=({shunTu.X},{shunTu.Y}) 已丢弃");
		}
		CoordinateType nearest = Data.GetNearestPassDoorCoordinate();
		if (nearest.X != 0 || nearest.Y != 0)
		{
			Global.g_PassDirection = -1;
			return nearest;
		}
		Global.g_PassDirection = new SmallMap().GetDirection();
		if (Global.g_PassDirection > -1)
		{
			CoordinateType rect = Data.GetDoorCoordinate(Global.g_PassDirection);
			if (Data.IsPlausiblePassDoor(rect.X, rect.Y))
			{
				return rect;
			}
		}
		return Global.g_RoleCoor;
	}

	/// <summary>
	/// 获取白云门坐标。
	/// </summary>
	public static CoordinateType GetBaiyunDoorCoordinate()
	{
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		CoordinateType result = default(CoordinateType);
		int num = Data.BaiyunBoosNumber();
		long num2 = 0L;
		if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
		{
			num2 = Data.CodeToPtr(109111305);
			return Data.GetObjectCoordinate(num2);
		}
		if (currentRoomCoordinate.X != 1 && currentRoomCoordinate.Y != 1)
		{
			num2 = Data.CodeToPtr(109111291);
			return Data.GetObjectCoordinate(num2);
		}
		switch (num)
		{
		case 0:
			num2 = Data.CodeToPtr(109111285);
			if (num2 == 0L)
			{
				result = new CoordinateType(800, 200);
				break;
			}
			return Data.GetObjectCoordinate(num2);
		case 1:
			num2 = Data.CodeToPtr(109111284);
			if (num2 == 0L)
			{
				result = new CoordinateType(800, 200);
				break;
			}
			return Data.GetObjectCoordinate(num2);
		case 2:
			num2 = Data.CodeToPtr(109111284);
			if (num2 == 0L)
			{
				result = new CoordinateType(800, 200);
				break;
			}
			return Data.GetObjectCoordinate(num2);
		case 3:
			num2 = Data.CodeToPtr(109111291);
			if (num2 == 0L)
			{
				num2 = Data.CodeToPtr(109111286);
			}
			return Data.GetObjectCoordinate(num2);
		case 4:
			num2 = Data.CodeToPtr(109111291);
			if (num2 == 0L)
			{
				num2 = Data.CodeToPtr(109111287);
			}
			return Data.GetObjectCoordinate(num2);
		case 5:
			num2 = Data.CodeToPtr(109111288);
			if (num2 == 0L)
			{
				result = new CoordinateType(800, 200);
				break;
			}
			return Data.GetObjectCoordinate(num2);
		}
		return result;
	}

	/// <summary>
	/// 获取达利斯门坐标。
	/// </summary>
	public static CoordinateType GetDarisDoorCoordinate()
	{
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		CoordinateType result = default(CoordinateType);
		long num = 0L;
		if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0)
		{
			num = Data.CodeToPtr(109112779);
			result = Data.GetObjectCoordinate(num);
		}
		else if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
		}
		else if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
		{
			num = Data.CodeToPtr(109112780);
			result = Data.GetObjectCoordinate(num);
		}
		else if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
		}
		else if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
			if (Global.g_RoleCoor.X <= 1200 && Global.g_RoleCoor.X > 0)
			{
				result.Y = 150;
			}
		}
		else if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
		{
			num = Data.CodeToPtr(109112780);
			result = Data.GetObjectCoordinate(num);
			if (Global.g_RoleCoor.X <= 1200 && Global.g_RoleCoor.X > 0)
			{
				result.Y = 150;
			}
		}
		else if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
			if (Global.g_RoleCoor.X <= 1100 && Global.g_RoleCoor.X > 0)
			{
				result.Y = 150;
			}
		}
		else if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
		}
		else if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 2)
		{
			result.X = 3200;
			result.Y = 700;
		}
		else if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
		{
			num = Data.CodeToPtr(109112779);
			if (num == 0L)
			{
				num = Data.CodeToPtr(109112778);
			}
			result = Data.GetObjectCoordinate(num);
		}
		return result;
	}
}
