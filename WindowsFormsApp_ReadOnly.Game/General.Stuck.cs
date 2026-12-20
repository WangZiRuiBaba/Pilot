using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 卡门、超时移动和捡物超时回城。
/// </summary>
internal partial class General
{

	/// <summary>
	/// 处理卡门：掉帧假进门（门开、坐标在门点但未换房）→ 反方向走出传送范围再重新过门；
	/// 到不了门时四向小步试走（6.16 D80DD112）。
	/// </summary>
	/// <summary>
	/// 站在门上没过图时补按门键（两次、间隔 120ms），每次按完复核房间。
	/// </summary>
	/// <param name="roomBefore">进入本次尝试前的房间坐标。</param>
	/// <returns>是否已经过图。</returns>
	private static bool ReTapDoorForPass(CoordinateType roomBefore)
	{
		long keyBefore = Data.GetRoomKey();
		for (int i = 0; i < 2; i++)
		{
			SimulatedKeyMouse.KeyPress(Keys.X, 120);
			Thread.Sleep(120);
			if (Data.GetRoomKey() != keyBefore)
			{
				Log.ToMainSuccess("过图: 补按门键后已过图");
				return true;
			}
			CoordinateType now = Data.GetCurrentRoomCoordinate();
			if (now.X != roomBefore.X || now.Y != roomBefore.Y)
			{
				Log.ToMainSuccess("过图: 补按门键后房间已变");
				return true;
			}
		}
		return false;
	}

	public static void StuckDoorHandle()
	{
		CoordinateType roomBefore = Data.GetCurrentRoomCoordinate();
		// 2026-12-06：g_LastRoom 只在「真过图」时才更新，首房仍停留在 FirstInit 设的 (-1,-1)。
		// 原来直接比较 → roomChanged 恒真 → 每轮都在这里 return 并清零计时，
		// 卡门/盲探一次都跑不到，表现为进图后原地不动、角色空闲恒 0s、房间超时永不触发。
		// 只有 g_LastRoom 已是有效房间坐标时才认为「换房了」。
		bool lastRoomValid = (Global.g_LastRoom.X != -1 || Global.g_LastRoom.Y != -1)
			&& (Global.g_LastRoom.X != 0 || Global.g_LastRoom.Y != 0);
		bool roomChanged = lastRoomValid
			&& (roomBefore.X != Global.g_LastRoom.X || roomBefore.Y != Global.g_LastRoom.Y);
		if (!Data.IsOpenDoor() || roomChanged)
		{
			Global.g_PassDirection = -1;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			SimulatedKeyMouse.ReleaseAllKeys();
			return;
		}
		CoordinateType door = Global.g_NextRoom;
		if (door.X <= 0 && door.Y <= 0)
		{
			door = Data.PickPassMoveTarget(default);
			Global.g_NextRoom = door;
			RoleRunning.Run(door, Fault.Door);
			return;
		}
		if (door.X > 0 || door.Y > 0)
		{
			CoordinateType me = Data.GetRoleCoordinate();
			// 2026-12-06：过门目标可能是「门全取不到」时的前进兜底点（不是真门）。
			// 对兜底点仍做 1500ms 四向盲探 = 原地乱走；这种情况只往目标方向走。
			if (!Data.IsPlausiblePassDoor(door, me))
			{
				RoleRunning.Run(door, Fault.Door);
				return;
			}
			bool atDoor = RoleRunning.ABS(door.X, me.X, Fault.Door.X) && RoleRunning.ABS(door.Y, me.Y, Fault.Door.Y);
			if (atDoor || (RoleRunning.ABS(door.X, me.X, 48) && RoleRunning.ABS(door.Y, me.Y, 48)))
			{
				// 对齐样本 MapPathNavigator.cs:2390-2400：人已经站在门上却没过图，先补按两次门键，
				// 每次按完都复核房间号 / 房间坐标；还不算过再走原来「退出范围再重进」的重手法。
				if (ReTapDoorForPass(roomBefore))
				{
					Global.g_RoleTime = DateTime.Now;
					Global.g_RoomTime = DateTime.Now;
					SimulatedKeyMouse.ReleaseAllKeys();
					return;
				}
				UnstickDoorLeaveRangeAndReenter(door, roomBefore);
				return;
			}
		}
		int dir = Global.g_PassDirection;
		Stopwatch sw = Stopwatch.StartNew();
		int round = 0;
		while (sw.ElapsedMilliseconds < 1500)
		{
			CoordinateType probe = new CoordinateType();
			switch (dir)
			{
			case 2:
				probe.X = Global.g_RoleCoor.X;
				probe.Y = Global.g_RoleCoor.Y + 100;
				break;
			case 3:
				probe.X = Global.g_RoleCoor.X;
				probe.Y = Global.g_RoleCoor.Y - 100;
				break;
			case 0:
				probe.X = Global.g_RoleCoor.X + ((round % 2 == 1) ? (-80) : 80);
				probe.Y = Global.g_RoleCoor.Y + ((round % 2 == 1) ? 80 : (-80));
				break;
			default:
				probe.X = Global.g_RoleCoor.X + ((round % 2 == 1) ? 80 : (-80));
				probe.Y = Global.g_RoleCoor.Y + ((round % 2 == 1) ? (-80) : 80);
				break;
			}
			RoleRunning.Run(probe, Fault.Door);
			round++;
			CoordinateType roomNow = Data.GetCurrentRoomCoordinate();
			if (!Data.IsOpenDoor() || roomNow.X != roomBefore.X || roomNow.Y != roomBefore.Y)
			{
				break;
			}
		}
		RoleRunning.Release();
		CoordinateType roomEnd = Data.GetCurrentRoomCoordinate();
		if (!Data.IsOpenDoor() || roomEnd.X != roomBefore.X || roomEnd.Y != roomBefore.Y)
		{
			Global.g_PassDirection = -1;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
		}
	}

	/// <summary>与 6.16 _6084DE13 相反：先退出门触发区，再冲向过门点。</summary>
	private static void UnstickDoorLeaveRangeAndReenter(CoordinateType door, CoordinateType roomBefore)
	{
		const int backDist = 220;
		CoordinateType retreat = GetDoorRetreatCoordinate(door, backDist);
		CoordinateType me = Data.GetRoleCoordinate();
		ActionLog.Step("过图", "假进门", $"门=({door.X},{door.Y}) 角色=({me.X},{me.Y}) 退回=({retreat.X},{retreat.Y}) dir={Global.g_PassDirection}");
		Stopwatch sw = Stopwatch.StartNew();
		while (sw.ElapsedMilliseconds < 2200)
		{
			RoleRunning.Run(retreat, Fault.Door);
			if (!Data.IsOpenDoor())
			{
				break;
			}
			CoordinateType roomNow = Data.GetCurrentRoomCoordinate();
			if (roomNow.X != roomBefore.X || roomNow.Y != roomBefore.Y)
			{
				break;
			}
			me = Data.GetRoleCoordinate();
			if (RoleRunning.ABS(retreat.X, me.X, Fault.Door.X) && RoleRunning.ABS(retreat.Y, me.Y, Fault.Door.Y))
			{
				break;
			}
		}
		RoleRunning.Release();
		Thread.Sleep(250);
		CoordinateType reenter = Data.GetPassMoveTarget(door);
		sw.Restart();
		while (sw.ElapsedMilliseconds < 2800)
		{
			RoleRunning.Run(reenter, Fault.Door);
			if (!Data.IsOpenDoor())
			{
				break;
			}
			CoordinateType roomNow = Data.GetCurrentRoomCoordinate();
			if (roomNow.X != roomBefore.X || roomNow.Y != roomBefore.Y)
			{
				break;
			}
			me = Data.GetRoleCoordinate();
			if (RoleRunning.ABS(reenter.X, me.X, Fault.Door.X) && RoleRunning.ABS(reenter.Y, me.Y, Fault.Door.Y))
			{
				break;
			}
		}
		RoleRunning.Release();
		CoordinateType roomEnd = Data.GetCurrentRoomCoordinate();
		if (!Data.IsOpenDoor() || roomEnd.X != roomBefore.X || roomEnd.Y != roomBefore.Y)
		{
			Global.g_PassDirection = -1;
		}
		Global.g_RoleTime = DateTime.Now;
		Global.g_RoomTime = DateTime.Now;
	}

	/// <summary>
	/// 获取门Retreat坐标。
	/// </summary>
	private static CoordinateType GetDoorRetreatCoordinate(CoordinateType door, int distance)
	{
		CoordinateType me = Data.GetRoleCoordinate();
		CoordinateType retreat = new CoordinateType(me.X, me.Y);
		int dx = me.X - door.X;
		int dy = me.Y - door.Y;
		if (Math.Abs(dx) + Math.Abs(dy) > 25)
		{
			if (Math.Abs(dx) >= Math.Abs(dy))
			{
				retreat.X += (dx == 0 ? -1 : Math.Sign(dx)) * distance;
			}
			else
			{
				retreat.Y += (dy == 0 ? -1 : Math.Sign(dy)) * distance;
			}
			return retreat;
		}
		retreat = new CoordinateType(door.X, door.Y);
		switch (Global.g_PassDirection)
		{
		case 0:
			retreat.X -= distance;
			break;
		case 1:
			retreat.X += distance;
			break;
		case 2:
			retreat.Y -= distance;
			break;
		case 3:
			retreat.Y += distance;
			break;
		default:
			retreat.X -= distance;
			break;
		}
		return retreat;
	}

	/// <summary>
	/// 角色超时处理
	/// 当角色长时间未移动时，执行相应的移动或操作来解除卡顿
	/// </summary>
	/// <param name="token">取消令牌</param>
	/// <param name="monsterPtr">怪物指针（用于未央模式）</param>
	public static void RoleTimeOut(CancellationToken token, long monsterPtr)
	{
		Global.g_RoleTime = DateTime.Now;
		if (Data.IsOpenDoor() && Data.CountLiveMonsters() <= 0)
		{
			ActionLog.Step("超时", "跳过角色超时", "门已开且无活怪，交给过门");
			return;
		}
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		drv.SetParam();
		RoleRunning.Release();
		if (Data.IsUnderGoods())
		{
			SimulatedKeyMouse.ReleaseAllKeys();
			for (int i = 0; i < 5; i++)
			{
				if (!Data.IsUnderGoods())
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.X);
			}
		}
		else
		{
			if (Data.IsBOSSRoom() || (Data.IsSkilling() && Global.g_CurMapCode != 100004194 && !Config.g_DlsEnabled))
			{
				return;
			}
			if (Global.g_ThreadID == 2)
			{
				if (!Data.GetObjectName(monsterPtr).Contains("红龙"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Tab);
				}
			}
			else if (Global.g_ThreadID == 1)
			{
				if (!TimeOutMove(currentRoomCoordinate, 0) && !TimeOutMove(currentRoomCoordinate, 1) && !TimeOutMove(currentRoomCoordinate, 2))
				{
					TimeOutMove(currentRoomCoordinate, 3);
				}
			}
			else if (Global.g_ThreadID == 0)
			{
				if (Global.g_CurMapCode == 100004138)
				{
					CoordinateType roleCoordinate = Data.GetRoleCoordinate();
					if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
					{
						if (RoleRunning.ABS(roleCoordinate.X, 420, Fault.Door.X) && RoleRunning.ABS(roleCoordinate.Y, 413, Fault.Door.Y))
						{
							RoleRunning.move(new CoordinateType(roleCoordinate.X + 180, roleCoordinate.Y - 150), Fault.Door, token);
							return;
						}
					}
					else if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1 && RoleRunning.ABS(roleCoordinate.X, 260, Fault.Door.X) && RoleRunning.ABS(roleCoordinate.Y, 353, Fault.Door.Y))
					{
						RoleRunning.move(new CoordinateType(roleCoordinate.X + 180, roleCoordinate.Y - 150), Fault.Door, token);
						return;
					}
				}
				else if (Global.g_CurMapCode == 100004194)
				{
					SimulatedKeyMouse.KeyDown(Keys.Down);
					Thread.Sleep(800);
					SimulatedKeyMouse.KeyUp(Keys.Down);
					return;
				}
				if (Global.g_TimeUp && Global.g_TimeDown)
				{
					Global.g_TimeUp = false;
					Global.g_TimeDown = false;
				}
				Global.g_RoleTime = DateTime.Now;
				if (!Global.g_TimeUp && !Global.g_TimeDown)
				{
					SimulatedKeyMouse.KeyDown(Keys.Up);
					Thread.Sleep(800);
					SimulatedKeyMouse.KeyUp(Keys.Up);
					Global.g_TimeUp = true;
					return;
				}
				if (currentRoomCoordinate.X != Global.g_LastRoom.X && currentRoomCoordinate.Y != Global.g_LastRoom.Y)
				{
					Global.g_LastRoom.X = currentRoomCoordinate.X;
					Global.g_LastRoom.Y = currentRoomCoordinate.Y;
					SimulatedKeyMouse.ReleaseAllKeys();
					return;
				}
				Global.g_RoleTime = DateTime.Now;
				if (Global.g_TimeUp && !Global.g_TimeDown)
				{
					SimulatedKeyMouse.KeyDown(Keys.Down);
					Thread.Sleep(800);
					SimulatedKeyMouse.KeyUp(Keys.Down);
					Global.g_TimeDown = true;
					return;
				}
			}
			Global.g_RoleTime = DateTime.Now;
			if (currentRoomCoordinate.X != Global.g_LastRoom.X && currentRoomCoordinate.Y != Global.g_LastRoom.Y)
			{
				Global.g_LastRoom.X = currentRoomCoordinate.X;
				Global.g_LastRoom.Y = currentRoomCoordinate.Y;
				SimulatedKeyMouse.ReleaseAllKeys();
			}
		}
	}

	/// <summary>
	/// 超时移动处理
	/// 当角色超时时，尝试不同方向的移动来解除卡顿
	/// </summary>
	/// <param name="coor">坐标</param>
	/// <param name="type">移动类型（0=右下, 1=左上, 2=右上, 3=左下）</param>
	/// <returns>如果房间坐标发生变化则返回true</returns>
	private static bool TimeOutMove(CoordinateType coor, int type)
	{
		Global.g_RoleTime = DateTime.Now;
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		switch (type)
		{
		case 0:
			SimulatedKeyMouse.KeyDown(Keys.Right);
			SimulatedKeyMouse.KeyDown(Keys.Down);
			Thread.Sleep(800);
			SimulatedKeyMouse.KeyUp(Keys.Right);
			SimulatedKeyMouse.KeyUp(Keys.Down);
			break;
		case 1:
			SimulatedKeyMouse.KeyDown(Keys.Left);
			SimulatedKeyMouse.KeyDown(Keys.Up);
			Thread.Sleep(800);
			SimulatedKeyMouse.KeyUp(Keys.Left);
			SimulatedKeyMouse.KeyUp(Keys.Up);
			break;
		case 2:
			SimulatedKeyMouse.KeyDown(Keys.Right);
			SimulatedKeyMouse.KeyDown(Keys.Up);
			Thread.Sleep(800);
			SimulatedKeyMouse.KeyUp(Keys.Right);
			SimulatedKeyMouse.KeyUp(Keys.Up);
			break;
		case 3:
			SimulatedKeyMouse.KeyDown(Keys.Left);
			SimulatedKeyMouse.KeyDown(Keys.Down);
			Thread.Sleep(800);
			SimulatedKeyMouse.KeyUp(Keys.Left);
			SimulatedKeyMouse.KeyUp(Keys.Down);
			break;
		}
		if (currentRoomCoordinate.X != Global.g_LastRoom.X && currentRoomCoordinate.Y != Global.g_LastRoom.Y)
		{
			Global.g_LastRoom.X = currentRoomCoordinate.X;
			Global.g_LastRoom.Y = currentRoomCoordinate.Y;
			SimulatedKeyMouse.ReleaseAllKeys();
			return true;
		}
		if (!RoleRunning.ABS(coor.X, Data.GetRoleCoordinate().X, 40) && !RoleRunning.ABS(coor.X, Data.GetRoleCoordinate().X, 40))
		{
			return true;
		}
		return false;
	}

	/// <summary>6.16 <c>General._000B1594</c>：房间超时处理。</summary>
	public static void RoomTimeOut(long goodsPointer = 0L)
	{
		RoleRunning.Release();
		if (Data.IsUnderGoods())
		{
			for (int i = 0; i < 5; i++)
			{
				if (!Data.IsUnderGoods())
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.X);
			}
			return;
		}
		goodsPointer = GetGoodsPointer();
		if (goodsPointer > 0L && !Global.g_ItemSkills)
		{
			SimulatedKeyMouse.KeyPress(Keys.V);
			Global.g_ItemSkills = true;
		}
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset0);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset0);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset1);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset1);
		Global.g_RoleTime = DateTime.Now;
		Global.g_RoomTime = DateTime.Now;
		if (Global.g_ThreadID == 2 && Data.IsOpenDoor())
		{
			StuckDoorHandle();
		}
		if (Global.g_CurMapCode == 100004193 || Global.g_CurMapCode == 100004194)
		{
			return;
		}
		if (Global.g_CurMapCode != 100004137 && Global.g_CurMapCode != 100004131)
		{
			Global.g_PassDirection = -1;
			Data.IsBOSSRoom();
		}
	}

	/// <summary>
	/// 通关日志打印
	/// 记录通关信息（地图名称、通关时间、通关次数、疲劳值等）
	/// </summary>
	/// <summary>6.16 DC15B7B1：整局副本超时回城。</summary>
	public static void DungeonRunTimeoutReturnTown(CancellationToken token, int timeoutSec, bool resetTimerOnLongMaps = false)
	{
		if (Data.GetGameStatus() != 3)
		{
			return;
		}
		if (resetTimerOnLongMaps
			&& (Global.g_CurMapCode == 100004137 || Global.g_CurMapCode == 100004131 || Global.g_CurMapCode == 100005014 || Global.g_CurMapCode == 100005067))
		{
			Global.g_DungeonStartTime = DateTime.Now;
			return;
		}
		Log.ToMainError($"副本 {Data.GetMapName()} {timeoutSec}秒超时，正在返回城镇！");
		while (!Data.IsOpenWindows(Address.菜单ID) && Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
			Thread.Sleep(200);
		}
		int retry = 0;
		while (Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
		{
			if (retry > 3)
			{
				if (Data.IsOpenWindows(Address.菜单ID))
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape);
				}
				break;
			}
			SimulatedKeyMouse.MouseClick(GameCoor.菜单_返回城镇);
			SimulatedKeyMouse.KeyPress(Keys.Space, 2000);
			retry++;
		}
	}
}
