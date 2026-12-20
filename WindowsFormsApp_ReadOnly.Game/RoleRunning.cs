using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 角色运行类
/// 负责控制角色移动、方向判断、距离计算等移动相关功能
/// 搓技能和按键分在 RoleRunning.Skill、RoleRunning.Key。
/// </summary>
internal partial class RoleRunning
{
	/// <summary>
	/// 是否有会挡住移动的界面（商店/仓库/邮件/拍卖/菜单/对话）。
	/// 6.16 实测：游戏里开着任意一个这样的窗口时，方向键完全不生效、坐标不动，
	/// 会被误判成「卡地形」而死磕。
	/// </summary>
	private static bool AnyBlockingWindow()
	{
		try
		{
			return Data.IsOpenWindows(Address.商店ID) || Data.IsOpenWindows(Address.仓库ID) || Data.IsOpenWindows(Address.邮箱ID) || Data.IsOpenWindows(Address.拍卖窗口ID) || Data.IsOpenWindows(Address.菜单ID) || Data.IsOpenWindows(Address.对话ID);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 位移内核：单轴点按 + 自适应按压时长；遇阻挡窗口 <see cref="AnyBlockingWindow"/> 时放弃避免假卡点。
	/// </summary>
	public static bool MoveTo(CoordinateType target, CoordinateType tol, CancellationToken token, int legMs = 1800)
	{
		if (target.X <= 0 && target.Y <= 0)
		{
			return true;
		}
		int tolX = Math.Max(tol.X, 4);
		int tolY = Math.Max(tol.Y, 4);
		int attempts = 0;
		int stuck = 0;
		DateTime legStart = DateTime.Now;
		CoordinateType prev = Data.GetRoleCoordinate();
		// 整段路点跟随：开关打开时先让栅格给一条路，之后每次朝「当前路点」走，贴近了就切下一个。
		// 路点是世界坐标，终点仍是 target，到达判定不变。
		List<CoordinateType> gridPath = null;
		int gridIndex = 0;
		if (RoomGrid.Enabled)
		{
			gridPath = RoomGrid.FindPathCached(prev, target);
			if (gridPath.Count == 0)
			{
				gridPath = null;
			}
		}
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(legStart).TotalMilliseconds < (double)legMs)
		{
			CoordinateType cur = Data.GetRoleCoordinate();
			if (Data.IsOpenWindows(Address.方框提示偏移_2) || Data.Ischat())
			{
				Release();
				return false;
			}
			int status = Data.GetGameStatus();
			if (status == 0 || status == 2)
			{
				Release();
				return false;
			}
			// 有路点时朝当前路点走，靠近 40px 内就推进到下一个
			CoordinateType aim = target;
			if (gridPath != null)
			{
				while (gridIndex < gridPath.Count - 1
					&& Math.Abs(gridPath[gridIndex].X - cur.X) <= 40
					&& Math.Abs(gridPath[gridIndex].Y - cur.Y) <= 40)
				{
					gridIndex++;
				}
				// 最后一段路点直接奔终点，避免角色围着格心打转、永远差 tol 那几十像素
				aim = (gridIndex >= gridPath.Count - 1) ? target : gridPath[gridIndex];
			}
			int dx = aim.X - cur.X;
			int dy = aim.Y - cur.Y;
			int finalDx = target.X - cur.X;
			int finalDy = target.Y - cur.Y;
			if (Math.Abs(finalDx) <= tolX && Math.Abs(finalDy) <= tolY)
			{
				Release();
				return true;
			}
			if (Math.Abs(cur.X - prev.X) > 300 || Math.Abs(cur.Y - prev.Y) > 200)
			{
				Release();
				return true;
			}
			int moved = Math.Abs(cur.X - prev.X) + Math.Abs(cur.Y - prev.Y);
			if (attempts > 0 && moved <= 1)
			{
				stuck++;
			}
			else
			{
				stuck = 0;
			}
			int dist = Math.Max(Math.Abs(dx), Math.Abs(dy));
			// 距离越远按压越长：门常在 1000+ 像素外，120ms 上限走一分钟也到不了
			int dynBase = dist > 900 ? 260 : (dist > 600 ? 220 : (dist > 300 ? 170 : (dist > 150 ? 120 : (dist > 60 ? 70 : 30))));
			int ms = AdaptStep(dynBase, attempts, DateTime.Now.Subtract(legStart));
			Keys kx = (Math.Abs(dx) > tolX) ? (dx > 0 ? Keys.Right : Keys.Left) : Keys.None;
			Keys ky = (Math.Abs(dy) > tolY) ? (dy > 0 ? Keys.Down : Keys.Up) : Keys.None;
			if (stuck >= 9)
			{
				Log.ToMainWarning($"走位: 朝({target.X},{target.Y})连续受阻，当前({cur.X},{cur.Y})，交回上层重选门");
				Release();
				return false;
			}
			if (stuck == 2 && AnyBlockingWindow())
			{
				// 有窗口挡着时按键不会让角色移动：先关窗，再继续走，不要误判成卡地形
				Log.ToMainWarning("走位: 检测到窗口占用，按 Esc 关闭后继续");
				Release();
				SimulatedKeyMouse.KeyPress(Keys.Escape, 120);
				Thread.Sleep(250);
				stuck = 0;
				prev = cur;
				attempts++;
				continue;
			}
			if (stuck >= 3)
			{
				// 有地形栅格时先让栅格指一步（样本 MapPathNavigator 的决策层思路：绕开墙去找路），
				// 读不到栅格或无路可走再退回原来的贴墙侧滑。
				if (RoomGrid.Enabled && RoomGrid.TryStepToward(cur, target, out Keys gridKx, out Keys gridKy))
				{
					TapDirection2(gridKx, gridKy, Math.Max(90, ms / 2), 55);
				}
				else
				{
					// 顶墙：主轴保持、副轴贴墙滑一步（斜向按键能顺墙根挪），别死顶一个方向
					Keys slide = (stuck % 2 == 0) ? Keys.Up : Keys.Down;
					if (Math.Abs(dx) < Math.Abs(dy))
					{
						slide = (stuck % 2 == 0) ? Keys.Left : Keys.Right;
					}
					TapDirection2(slide, Keys.None, Math.Max(90, ms / 2), 55);
				}
			}
			else
			{
				// XY 同时按：对角线走，避免只按主轴一路顶墙
				TapDirection2(kx, ky, ms, 55);
			}
			attempts++;
			prev = cur;
		}
		Release();
		return false;
	}

	/// <summary>连续走位的退出原因。</summary>
	public enum WalkExit
	{
		/// <summary>到点，或坐标瞬移（已过图）。</summary>
		Arrived,
		/// <summary>本段预算用完，可原地续走。</summary>
		Timeout,
		/// <summary>有窗口占用，按键不生效，交上层处理。</summary>
		Blocked,
		/// <summary>连续移动但位移为 0（顶墙/卡地形），交上层卡门或换门。</summary>
		NoProgress,
		/// <summary>线程取消。</summary>
		Cancelled
	}

	/// <summary>上次「确实移动了」的时刻（Environment.TickCount），跨走位小片累计，用来判顶墙。</summary>
	[ThreadStatic] private static int _walkNoProgressSince;

	/// <summary>跨片保持按下的横轴/纵轴方向键。走位改成 300ms 小片后，靠这两个字段续按，不再每片松手。</summary>
	[ThreadStatic] private static Keys _walkHeldX;
	[ThreadStatic] private static Keys _walkHeldY;

	/// <summary>外部（战斗/换图/抬键）动过方向键后，把跨片的按键状态同步回来，避免以为还按着其实已经松了。</summary>
	private static void SyncHeldWithFlags()
	{
		if (_walkHeldX != Keys.None && !IsAxisKeyHeld(_walkHeldX))
		{
			_walkHeldX = Keys.None;
		}
		if (_walkHeldY != Keys.None && !IsAxisKeyHeld(_walkHeldY))
		{
			_walkHeldY = Keys.None;
		}
	}

	private static bool IsAxisKeyHeld(Keys key)
	{
		if (key == Keys.Right)
		{
			return Global.g_KeyRight;
		}
		if (key == Keys.Left)
		{
			return Global.g_KeyLeft;
		}
		if (key == Keys.Up)
		{
			return Global.g_KeyUp;
		}
		if (key == Keys.Down)
		{
			return Global.g_KeyDown;
		}
		return false;
	}

	/// <summary>停住走位：抬起跨片保持的方向键并清掉顶墙计数（进战斗、过图完成、换图时调用）。</summary>
	public static void StopWalkHold()
	{
		if (_walkHeldX != Keys.None)
		{
			Up(_walkHeldX);
			_walkHeldX = Keys.None;
		}
		if (_walkHeldY != Keys.None)
		{
			Up(_walkHeldY);
			_walkHeldY = Keys.None;
		}
		_walkNoProgressSince = 0;
	}

	/// <summary>W50：点按一组方向键（key2 传 Keys.None 即单键），供 PassRoom 卡图脱困的短试探使用。</summary>
	public static void TapKeys(Keys key1, Keys key2, int ms, int gap)
	{
		TapDirection2(key1, key2, ms, gap);
	}

	/// <summary>
	/// 连续走位：方向键只在「需要换向」时抬起/按下，其余时间一直按住。
	/// 点按走法 <see cref="MoveTo"/> 每步之间要抬键，而单轮读数（坐标链 + 窗口表 + 状态）实测 200~450ms，
	/// 于是变成「走 200ms 停 460ms」——搬砖副本里肉眼可见地一顿一顿。
	/// 本方法把这 200~450ms 的读数开销藏在移动过程里，方向变化才换键，手感是连续的。
	/// </summary>
	/// <param name="target">目标坐标（通常是延伸后的过门点）</param>
	/// <param name="tol">到点容差</param>
	/// <param name="token">取消令牌</param>
	/// <param name="budgetMs">本段最长时长，预算用完可以原方向续走</param>
	/// <returns>退出原因</returns>
	public static WalkExit WalkHold(CoordinateType target, CoordinateType tol, CancellationToken token, int budgetMs)
	{
		if (target.X <= 0 && target.Y <= 0)
		{
			return WalkExit.NoProgress;
		}
		int tolX = Math.Max(tol.X, 4);
		int tolY = Math.Max(tol.Y, 4);
		DateTime start = DateTime.Now;
		CoordinateType prev = Data.GetRoleCoordinate();
		// 走位按 300ms 小片切给主循环，单片预算小于卡墙判定阈值，所以「多久没动」必须跨片累计
		if (_walkNoProgressSince == 0)
		{
			_walkNoProgressSince = Environment.TickCount;
		}
		DateTime lastCheck = DateTime.MinValue;
		SyncHeldWithFlags();
		Keys heldX = _walkHeldX;
		Keys heldY = _walkHeldY;
		WalkExit exit = WalkExit.Timeout;
		try
		{
			while (!token.IsCancellationRequested && DateTime.Now.Subtract(start).TotalMilliseconds < (double)budgetMs)
			{
				CoordinateType cur = Data.GetRoleCoordinate();
				if (cur.X <= 0 && cur.Y <= 0)
				{
					// 坐标读不到（读条/切图）：先松手再等，别按着空方向乱撞
					if (heldX != Keys.None)
					{
						Up(heldX);
						heldX = Keys.None;
					}
					if (heldY != Keys.None)
					{
						Up(heldY);
						heldY = Keys.None;
					}
					Thread.Sleep(60);
					continue;
				}
				int dx = target.X - cur.X;
				int dy = target.Y - cur.Y;
				if (Math.Abs(dx) <= tolX && Math.Abs(dy) <= tolY)
				{
					exit = WalkExit.Arrived;
					return exit;
				}
				if (Math.Abs(cur.X - prev.X) > 300 || Math.Abs(cur.Y - prev.Y) > 200)
				{
					// 位置瞬移 = 已经过图了，按到点交给上层判房间
					exit = WalkExit.Arrived;
					return exit;
				}
				// 窗口/状态这类重活 500ms 抽样一次，不放进走路热路径
				if (DateTime.Now.Subtract(lastCheck).TotalMilliseconds >= 500.0)
				{
					lastCheck = DateTime.Now;
					if (AnyBlockingWindow() || Data.Ischat())
					{
						exit = WalkExit.Blocked;
						return exit;
					}
					int status = Data.GetGameStatus();
					if (status == 0 || status == 2)
					{
						exit = WalkExit.Blocked;
						return exit;
					}
				}
				int moved = Math.Abs(cur.X - prev.X) + Math.Abs(cur.Y - prev.Y);
				if (moved <= 1)
				{
					if (Environment.TickCount - _walkNoProgressSince > 900)
					{
						exit = WalkExit.NoProgress;
						return exit;
					}
				}
				else
				{
					prev = cur;
					_walkNoProgressSince = Environment.TickCount;
				}
				Keys kx = (Math.Abs(dx) > tolX) ? (dx > 0 ? Keys.Right : Keys.Left) : Keys.None;
				Keys ky = (Math.Abs(dy) > tolY) ? (dy > 0 ? Keys.Down : Keys.Up) : Keys.None;
				if (kx == Keys.None && ky == Keys.None)
				{
					exit = WalkExit.Arrived;
					return exit;
				}
				// 近身收尾：按住走一步就能冲过 ±15 的容差来回抖，所以进到这个带子里改成小步点按
				int band = Math.Max(Math.Max(tolX, tolY), 70);
				if (Math.Abs(dx) <= band && Math.Abs(dy) <= band)
				{
					if (heldX != Keys.None)
					{
						Up(heldX);
						heldX = Keys.None;
					}
					if (heldY != Keys.None)
					{
						Up(heldY);
						heldY = Keys.None;
					}
					TapDirection2(kx, ky, 60, 20);
					continue;
				}
				// 关键：只换需要换的那个轴，同向不抬键 —— 这样读数期间角色一直在走
				if (kx != heldX)
				{
					if (heldX != Keys.None)
					{
						Up(heldX);
					}
					if (kx != Keys.None)
					{
						Down(kx);
					}
					heldX = kx;
				}
				if (ky != heldY)
				{
					if (heldY != Keys.None)
					{
						Up(heldY);
					}
					if (ky != Keys.None)
					{
						Down(ky);
					}
					heldY = ky;
				}
				Thread.Sleep(25);
			}
			exit = token.IsCancellationRequested ? WalkExit.Cancelled : WalkExit.Timeout;
			return exit;
		}
		finally
		{
			if (exit == WalkExit.Timeout && !token.IsCancellationRequested)
			{
				// 本片预算用完：方向键继续按着，下一片接着走 —— 以前这里松手，
				// 每 300ms 停一次，就是「跑动有间断」的根源。
				_walkHeldX = heldX;
				_walkHeldY = heldY;
			}
			else
			{
				if (heldX != Keys.None)
				{
					Up(heldX);
				}
				if (heldY != Keys.None)
				{
					Up(heldY);
				}
				_walkHeldX = Keys.None;
				_walkHeldY = Keys.None;
				// 到点/被挡/顶墙/取消都要清掉计数，否则下一次过门一进来就误判顶墙
				_walkNoProgressSince = 0;
			}
		}
	}

	/// <summary>双键点按（对角线行走）。key2 传 Keys.None 即单键。</summary>
	private static void TapDirection2(Keys key1, Keys key2, int ms, int gap)
	{
		Release();
		if (key1 != Keys.None)
		{
			Down(key1);
		}
		if (key2 != Keys.None && key2 != key1)
		{
			Down(key2);
		}
		Thread.Sleep(Math.Max(50, ms));
		if (key1 != Keys.None)
		{
			Up(key1);
		}
		if (key2 != Keys.None && key2 != key1)
		{
			Up(key2);
		}
		Thread.Sleep(Math.Max(20, gap));
	}

	/// <summary>作者 _82AB5C0A：尝试超过 3 次减半，超过 1 秒减到三分之一</summary>
	private static int AdaptStep(int baseMs, int attempts, TimeSpan elapsed)
	{
		if (attempts > 3)
		{
			return Math.Max(5, baseMs / 2);
		}
		if (elapsed.TotalMilliseconds > 1000.0)
		{
			return Math.Max(5, baseMs / 3);
		}
		return Math.Max(10, baseMs);
	}

	/// <summary>
	/// 过图位移：走门 + 房间编号变化双退出（作者 _5F86C619 的做法）。
	/// 门只是「方向」，真正判成功的是房间编号变了；坐标抖动不会再被当成走完。
	/// </summary>
	public static bool MoveToRoom(CoordinateType door, CancellationToken token, out bool roomChanged, int budgetMs = 25000)
	{
		roomChanged = false;
		if (door.X <= 0 && door.Y <= 0)
		{
			roomChanged = false;
			return false;
		}
		long roomKey0 = Data.GetRoomKey();
		DateTime start = DateTime.Now;
		int sign = 1;
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(start).TotalMilliseconds < (double)budgetMs)
		{
			if (Data.GetRoomKey() != roomKey0)
			{
				roomChanged = true;
				Release();
				return true;
			}
			CoordinateType cur = Data.GetRoleCoordinate();
			if (cur.X <= 0 && cur.Y <= 0)
			{
				Thread.Sleep(120);
				continue;
			}
			if (Math.Abs(door.X - cur.X) <= 12 && Math.Abs(door.Y - cur.Y) <= 12)
			{
				Release();
				return true;
			}
			// 先直冲一小段
			if (MoveTo(door, Fault.Door, token, 2200))
			{
				if (Data.GetRoomKey() != roomKey0)
				{
					roomChanged = true;
				}
				Release();
				return true;
			}
			// 直冲没进展 = 顶墙/拐角：沿「离目标较近那根轴的垂直方向」绕一段，下一次换另一侧
			Keys slide;
			if (Math.Abs(door.X - cur.X) >= Math.Abs(door.Y - cur.Y))
			{
				slide = ((sign > 0) ? Keys.Down : Keys.Up);
			}
			else
			{
				slide = ((sign > 0) ? Keys.Right : Keys.Left);
			}
			Log.ToMainWarning($"绕行: 直冲受阻于({cur.X},{cur.Y})，先朝 {(sign > 0 ? "正" : "负")}向沿墙移动");
			for (int i = 0; i < 5 && !token.IsCancellationRequested; i++)
			{
				TapDirection(slide, 140, 60);
				if (Data.GetRoomKey() != roomKey0)
				{
					roomChanged = true;
					Release();
					return true;
				}
			}
			sign = -sign;
		}
		Release();
		return false;
	}


	/// <summary>
	/// 角色运行类	/// <summary>
	/// 计数数字（用于某些移动逻辑）
	/// </summary>
	private static int conutNum;

	/// <summary>
	/// 获取角色移动方向
	/// 根据目标坐标判断角色应该向左还是向右移动
	/// </summary>
	/// <param name="objectcoor">目标对象坐标</param>
	/// <returns>移动方向按键（Left 或 Right）</returns>
	private static Keys GetRoleDirection(CoordinateType objectcoor)
	{
		if (Global.g_RoleCoor.X > objectcoor.X)
		{
			return Keys.Left;
		}
		return Keys.Right;
	}

	/// <summary>
	/// 绝对值判断
	/// 判断两个值的差的绝对值是否在允许的误差范围内
	/// </summary>
	/// <param name="var1">值1</param>
	/// <param name="var2">值2</param>
	/// <param name="gap">允许的误差范围</param>
	/// <returns>如果差的绝对值小于等于gap则返回true</returns>
	public static bool ABS(int var1, int var2, int gap)
	{
		return Math.Abs(var1 - var2) <= gap;
	}

	/// <summary>
	/// 计算两点之间的平方距离（用于距离比较，避免开方运算）
	/// </summary>
	/// <param name="a">坐标点A</param>
	/// <param name="b">坐标点B</param>
	/// <returns>两点之间距离的平方值</returns>
	public static int SPRT(CoordinateType a, CoordinateType b)
	{
		int num = a.X - b.X;
		int num2 = a.Y - b.Y;
		return num * num + num2 * num2;
	}

	/// <summary>
	/// 运行到目标坐标
	/// 根据角色当前位置和目标坐标，控制角色移动到目标位置
	/// </summary>
	/// <param name="objectcoor">目标对象坐标</param>
	/// <param name="distance">允许的距离误差</param>
	/// <returns>是否已到达目标位置</returns>
	public static bool Run(CoordinateType objectcoor, CoordinateType distance)
	{
		bool flag = Data.IsSpecifiedAction();
		if (Data.IsSkilling())
		{
			Thread.Sleep(80);
			return false;
		}
		if (objectcoor.X <= 0 && objectcoor.Y <= 0)
		{
			return false;
		}
		Data.GetCurrentRoomCoordinate();
		CoordinateType roleCoordinate = Data.GetRoleCoordinate();
		if (ABS(objectcoor.X, roleCoordinate.X, distance.X) && ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Release();
			return true;
		}
		if (roleCoordinate.X > objectcoor.X && (!ABS(objectcoor.X, roleCoordinate.X, distance.X) & ABS(objectcoor.Y, roleCoordinate.Y, distance.Y)))
		{
			Up(Keys.Down);
			Up(Keys.Up);
			Up(Keys.Right);
			if (!flag)
			{
				Press(Keys.Left);
			}
			Down(Keys.Left);
		}
		else if (roleCoordinate.X < objectcoor.X && (!ABS(objectcoor.X, roleCoordinate.X, distance.X) & ABS(objectcoor.Y, roleCoordinate.Y, distance.Y)))
		{
			Up(Keys.Down);
			Up(Keys.Up);
			Up(Keys.Left);
			if (!flag)
			{
				Press(Keys.Right);
			}
			Down(Keys.Right);
		}
		else if (roleCoordinate.Y > objectcoor.Y && ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Down);
			Up(Keys.Left);
			if (!flag)
			{
				Press(Keys.Right);
				Down(Keys.Right);
			}
			Down(Keys.Up);
			Up(Keys.Right);
		}
		else if (roleCoordinate.Y < objectcoor.Y && ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Up);
			Up(Keys.Left);
			if (!flag)
			{
				Press(Keys.Right);
				Down(Keys.Right);
			}
			Down(Keys.Down);
			Up(Keys.Right);
		}
		else if (roleCoordinate.X < objectcoor.X && roleCoordinate.Y < objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Up);
			Up(Keys.Left);
			if (!flag)
			{
				Press(Keys.Right);
			}
			Down(Keys.Right);
			Down(Keys.Down);
		}
		else if (roleCoordinate.X < objectcoor.X && roleCoordinate.Y > objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Down);
			Up(Keys.Left);
			if (!flag)
			{
				Press(Keys.Right);
			}
			Down(Keys.Right);
			Down(Keys.Up);
		}
		else if (roleCoordinate.X > objectcoor.X && roleCoordinate.Y < objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Up);
			Up(Keys.Right);
			if (!flag)
			{
				Press(Keys.Left);
			}
			Down(Keys.Left);
			Down(Keys.Down);
		}
		else if (roleCoordinate.X > objectcoor.X && roleCoordinate.Y > objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
		{
			Up(Keys.Down);
			Up(Keys.Right);
			if (!flag)
			{
				Press(Keys.Left);
			}
			Down(Keys.Left);
			Down(Keys.Up);
		}
		return false;
	}

	/// <summary>
	/// 移动到目标坐标（带超时控制）
	/// 在指定超时时间内尝试移动到目标位置
	/// </summary>
	/// <param name="objectcoor">目标对象坐标</param>
	/// <param name="distance">允许的距离误差</param>
	/// <param name="token">取消令牌</param>
	/// <param name="timeout">超时时间（秒），默认10秒</param>
	/// <summary>
	/// 移动到目标坐标（6.16 业务逻辑：单轴点按 + 自适应时长 + 抖动/卡住保护）
	/// 作者 6.16 的移动不是「一直按住方向键」，而是「点按一个方向、用按压时长控制步幅」，
	/// 并在同一轴反复越过目标时判定为抖动，主动放弃，交给上层重新选路。
	/// </summary>
	public static void move(CoordinateType objectcoor, CoordinateType distance, CancellationToken token, int timeout = 10)
	{
		if (objectcoor.X <= 0 && objectcoor.Y <= 0)
		{
			return;
		}
		int bigTownArea = Data.GetBigTownArea();
		int smallTownArea = Data.GetSmallTownArea();
		DateTime start = DateTime.Now;
		int step = 140;
		int gap = 55;
		int lastDirX = 0;
		int lastDirY = 0;
		int flipX = 0;
		int flipY = 0;
		int lastRemain = int.MaxValue;
		DateTime lastProgress = start;
		int stalls = 0;
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(start).TotalSeconds < (double)timeout)
		{
			CoordinateType roleCoordinate = Data.GetRoleCoordinate();
			if (Data.IsOpenWindows(Address.方框提示偏移_2))
			{
				Release();
				SimulatedKeyMouse.KeyPress(Keys.Escape);
				break;
			}
			if (bigTownArea != Data.GetBigTownArea() || smallTownArea != Data.GetSmallTownArea() || Data.IsOpenWindows(Address.传送阵ID) || Data.GetGameStatus() == 0 || Data.GetGameStatus() == 2 || Data.Ischat() || DateTime.Now.Subtract(Global.g_RoleTime).TotalSeconds > 4.0)
			{
				Release();
				break;
			}
			int tolX = Math.Max(distance.X, 4);
			int tolY = Math.Max(distance.Y, 4);
			int dx = objectcoor.X - roleCoordinate.X;
			int dy = objectcoor.Y - roleCoordinate.Y;
			if (Math.Abs(dx) <= tolX && Math.Abs(dy) <= tolY)
			{
				Release();
				break;
			}
			int remain = Math.Abs(dx) + Math.Abs(dy);
			if (remain < lastRemain - 2)
			{
				lastRemain = remain;
				lastProgress = DateTime.Now;
				stalls = 0;
			}
			else if (DateTime.Now.Subtract(lastProgress).TotalMilliseconds > 1200.0)
			{
				stalls++;
				lastProgress = DateTime.Now;
				lastRemain = int.MaxValue;
				Release();
				Thread.Sleep(120);
				if (stalls >= 4)
				{
					break;
				}
				if (stalls == 1)
				{
					step = Math.Max(60, step - 40);
				}
				else
				{
					step = Math.Min(300, step + 70);
				}
				continue;
			}
			bool needX = Math.Abs(dx) > tolX;
			bool needY = Math.Abs(dy) > tolY;
			int dirX = (needX ? Math.Sign(dx) : 0);
			int dirY = (needY ? Math.Sign(dy) : 0);
			if (dirX != 0 && lastDirX != 0 && dirX != lastDirX)
			{
				flipX++;
			}
			if (dirY != 0 && lastDirY != 0 && dirY != lastDirY)
			{
				flipY++;
			}
			if (dirX != 0)
			{
				lastDirX = dirX;
			}
			if (dirY != 0)
			{
				lastDirY = dirY;
			}
			if (flipX >= 3 || flipY >= 3)
			{
				Release();
				Thread.Sleep(150);
				break;
			}
			if (needX && (!needY || Math.Abs(dx) >= Math.Abs(dy)))
			{
				TapDirection((dirX > 0) ? Keys.Right : Keys.Left, step, gap);
			}
			else if (needY)
			{
				TapDirection((dirY > 0) ? Keys.Down : Keys.Up, step, gap);
			}
			else if (needX)
			{
				TapDirection((dirX > 0) ? Keys.Right : Keys.Left, step, gap);
			}
		}
		Release();
		Thread.Sleep(300);
	}

	/// <summary>
	/// 单方向点按：按下 → 保持 ms → 抬起 → 间隔 gap（对应作者 6.16 的 B73C37A6）
	/// </summary>
	private static void TapDirection(Keys key, int ms, int gap)
	{
		Release();
		Down(key);
		Thread.Sleep(Math.Max(50, ms));
		Up(key);
		Thread.Sleep(Math.Max(20, gap));
	}
	/// <summary>
	/// 移动。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void Move(CoordinateType objectcoor, CoordinateType distance, CancellationToken token, int timeout = 10)
	{
		if (objectcoor.X <= 0 && objectcoor.Y <= 0)
		{
			return;
		}
		int bigTownArea = Data.GetBigTownArea();
		int smallTownArea = Data.GetSmallTownArea();
		DateTime now = DateTime.Now;
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < (double)timeout)
		{
			HandleJq.GetArrowDirection();
			CoordinateType roleCoordinate = Data.GetRoleCoordinate();
			if (bigTownArea != Data.GetBigTownArea() || smallTownArea != Data.GetSmallTownArea() || Data.IsOpenWindows(Address.传送阵ID) || Data.GetGameStatus() == 0 || Data.GetGameStatus() == 2 || DateTime.Now.Subtract(Global.g_RoleTime).TotalSeconds > 4.0)
			{
				Release();
				break;
			}
			if (ABS(objectcoor.Y, roleCoordinate.Y, distance.Y) && ABS(objectcoor.X, roleCoordinate.X, distance.X))
			{
				Release();
				break;
			}
			if (roleCoordinate.X > objectcoor.X && (!ABS(objectcoor.X, roleCoordinate.X, distance.X) & ABS(objectcoor.Y, roleCoordinate.Y, distance.Y)))
			{
				Up(Keys.Down);
				Up(Keys.Up);
				Up(Keys.Right);
				Down(Keys.Left);
			}
			else if (roleCoordinate.X < objectcoor.X && (!ABS(objectcoor.X, roleCoordinate.X, distance.X) & ABS(objectcoor.Y, roleCoordinate.Y, distance.Y)))
			{
				Up(Keys.Down);
				Up(Keys.Up);
				Up(Keys.Left);
				Down(Keys.Right);
			}
			else if (roleCoordinate.Y > objectcoor.Y && ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Down);
				Up(Keys.Left);
				Up(Keys.Right);
				Down(Keys.Up);
			}
			else if (roleCoordinate.Y < objectcoor.Y && ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Up);
				Up(Keys.Left);
				Up(Keys.Right);
				Down(Keys.Down);
			}
			else if (roleCoordinate.X < objectcoor.X && roleCoordinate.Y < objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Up);
				Up(Keys.Left);
				Down(Keys.Right);
				Down(Keys.Down);
			}
			else if (roleCoordinate.X < objectcoor.X && roleCoordinate.Y > objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Down);
				Up(Keys.Left);
				Down(Keys.Right);
				Down(Keys.Up);
			}
			else if (roleCoordinate.X > objectcoor.X && roleCoordinate.Y < objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Up);
				Up(Keys.Right);
				Down(Keys.Left);
				Down(Keys.Down);
			}
			else if (roleCoordinate.X > objectcoor.X && roleCoordinate.Y > objectcoor.Y && !ABS(objectcoor.X, roleCoordinate.X, distance.X) && !ABS(objectcoor.Y, roleCoordinate.Y, distance.Y))
			{
				Up(Keys.Down);
				Up(Keys.Right);
				Down(Keys.Left);
				Down(Keys.Up);
			}
		}
		Release();
		Thread.Sleep(300);
	}
}
