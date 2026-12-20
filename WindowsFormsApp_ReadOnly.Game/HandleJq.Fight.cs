using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 剧情战斗、过图和特殊移动。
/// </summary>
internal partial class HandleJq
{
	/// <summary>
	/// 查找ingWay房间。
	/// </summary>
	private static CoordinateType FindingWayRoom()
	{
		// 2026-10-25：与 HandleBt 对齐 —— 6.16 的 SmallMap 网格已失效，
		// 门优先取实体表里的「通行门」实体；取不到再退回旧的小地图/顺图矩形。
		CoordinateType passDoor = Data.GetNearestPassDoorCoordinate();
		if (passDoor.X != 0 || passDoor.Y != 0)
		{
			Global.g_PassDirection = -1;
			return passDoor;
		}
		Global.g_PassDirection = new SmallMap().GetDirection();
		if (Global.g_PassDirection > -1)
		{
			CoordinateType fromRect = Data.GetDoorCoordinate(Global.g_PassDirection);
			if (fromRect.X != 0 || fromRect.Y != 0)
			{
				return fromRect;
			}
		}
		return Global.g_RoleCoor;
	}

	/// <summary>
	/// 获取Arrow坐标s。
	/// </summary>
	private static CoordinateType GetArrowCoordinates()
	{
		return new CoordinateType
		{
			X = drv.ReadInt(drv.ReadInt64(drv.ReadInt64(Address.区域参数) + Address.任务区域) + Address.箭头指引X),
			Y = drv.ReadInt(drv.ReadInt64(drv.ReadInt64(Address.区域参数) + Address.任务区域) + Address.箭头指引Y)
		};
	}

	/// <summary>
	/// 获取任务区域。
	/// </summary>
	private static CoordinateType GetTaskArea()
	{
		return new CoordinateType
		{
			X = drv.ReadInt(drv.ReadInt64(Address.区域参数) + Address.区域偏移),
			Y = drv.ReadInt(drv.ReadInt64(Address.区域参数) + Address.区域偏移 + 4)
		};
	}

	/// <summary>
	/// 获取Arrow方向。
	/// </summary>
	public static Direction GetArrowDirection()
	{
		float arrowDirection = Data.GetArrowDirection();
		if (arrowDirection != 0f)
		{
			if (arrowDirection != -180f)
			{
				if (arrowDirection != 90f)
				{
					if (arrowDirection != -90f)
					{
						if (arrowDirection != 31.5f)
						{
							if (arrowDirection != -31.5f)
							{
								if (arrowDirection != 121.5f)
								{
									if (arrowDirection == -121.5f)
									{
										return Direction.RIGHT_DOWN;
									}
									return Direction.NONE;
								}
								return Direction.LEFT_DOWN;
							}
							return Direction.RIGHT_UP;
						}
						return Direction.LEFT_UP;
					}
					return Direction.RIGHT;
				}
				return Direction.LEFT;
			}
			return Direction.DOWN;
		}
		return Direction.UP;
	}

	/// <summary>
	/// 通过房间。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void PassRoom(CancellationToken token)
	{
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		long roomKeyBefore = Data.GetRoomKey();
		Global.g_NextRoom = Data.PickPassMoveTarget(FindingWayRoom());
		if (Global.g_NextRoom.X <= 0 && Global.g_NextRoom.Y <= 0)
		{
			return;
		}
		RoleRunning.MoveTo(Global.g_NextRoom, Fault.Door, token, 900);
		if (Data.GetRoomKey() != roomKeyBefore)
		{
			Global.g_LastRoom.X = currentRoomCoordinate.X;
			Global.g_LastRoom.Y = currentRoomCoordinate.Y;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			SimulatedKeyMouse.ReleaseAllKeys();
			Thread.Sleep(800);
			return;
		}
		if (RoleRunning.Run(Global.g_NextRoom, Fault.Door))
		{
			StuckDoorHandle(token);
		}
	}

	/// <summary>
	/// Stuck门处理。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void StuckDoorHandle(CancellationToken token)
	{
		CoordinateType objectcoor = new CoordinateType
		{
			X = Global.g_NextRoom.X,
			Y = Global.g_NextRoom.Y
		};
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		if (Global.g_PassDirection == 0)
		{
			objectcoor.X += 200;
		}
		else if (Global.g_PassDirection == 1)
		{
			objectcoor.X -= 200;
		}
		else if (Global.g_PassDirection == 2)
		{
			objectcoor.Y += 200;
		}
		else if (Global.g_PassDirection == 3)
		{
			objectcoor.Y -= 200;
		}
		if (Global.g_CurMapCode == 100004151 || Global.g_CurMapCode == 100004152 || Global.g_CurMapCode == 100004153)
		{
			objectcoor.Y -= 300;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.ElapsedMilliseconds < 1500 && !token.IsCancellationRequested)
		{
			if (!Data.IsOpenDoor() || (currentRoomCoordinate.X != Global.g_LastRoom.X && currentRoomCoordinate.Y != Global.g_LastRoom.Y))
			{
				Global.g_LastRoom.X = currentRoomCoordinate.X;
				Global.g_LastRoom.Y = currentRoomCoordinate.Y;
				SimulatedKeyMouse.ReleaseAllKeys();
				Thread.Sleep(500);
				break;
			}
			if (RoleRunning.Run(objectcoor, Fault.Door))
			{
				break;
			}
		}
	}

	/// <summary>
	/// 是否Special任务。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool IsSpecialTask(TaskType task, CancellationToken token)
	{
		SimulatedKeyMouse.ReleaseAllKeys();
		if (task.Code == 12932 && Data.GetBigTownArea() == 76)
		{
			if (!Data.IsOpenWindows(Address.传送阵ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.N, 200);
			}
			if (Data.IsOpenWindows(Address.传送阵ID))
			{
				SimulatedKeyMouse.MouseClick(GameCoor.任务_比拉谢尔, MouseButton.Left, 30, 80, 2);
				while (!token.IsCancellationRequested)
				{
					if (Data.GetBigTownArea() == task.Region.X)
					{
						return true;
					}
					Thread.Sleep(1000);
				}
			}
		}
		return false;
	}

	/// <summary>
	/// Special移动。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool SpecialMove(CancellationToken token, CoordinateType coor)
	{
		if (Global.g_CurMapCode == 100002763)
		{
			if (coor.X == 2 && coor.Y == 1)
			{
				RoleRunning.move(new CoordinateType(846, 282), Fault.Door, token);
				return true;
			}
		}
		else if (Global.g_CurMapCode == 100002764)
		{
			if (coor.X == 0 && coor.Y == 1)
			{
				RoleRunning.move(new CoordinateType(792, 252), Fault.Door, token);
				return true;
			}
		}
		else if (Global.g_CurMapCode == 100002771)
		{
			if (coor.X == 5 && coor.Y == 0)
			{
				CoordinateType roleCoordinate = Data.GetRoleCoordinate();
				if (RoleRunning.ABS(494, roleCoordinate.X, 100) && RoleRunning.ABS(250, roleCoordinate.Y, 100))
				{
					SimulatedKeyMouse.KeyPress(Keys.X);
					return true;
				}
			}
		}
		else if (Global.g_CurMapCode == 100002845)
		{
			if (coor.X == 4 && coor.Y == 0)
			{
				RoleRunning.move(new CoordinateType(870, 225), Fault.Door, token);
				return true;
			}
		}
		else if (Global.g_CurMapCode == 100002847)
		{
			if (coor.X == 2 && coor.Y == 2)
			{
				RoleRunning.move(new CoordinateType(574, 368), Fault.Door, token);
				return true;
			}
		}
		else if (Global.g_CurMapCode == 100004159)
		{
			if (coor.X == 2 && coor.Y == 2)
			{
				RoleRunning.move(new CoordinateType(981, 240), Fault.Door, token);
				return true;
			}
		}
		else if (Global.g_MapName.Contains("萧索的回廊") && coor.X == 1 && coor.Y == 1)
		{
			RoleRunning.move(new CoordinateType(857, 259), Fault.Door, token);
			return true;
		}
		return false;
	}

	/// <summary>
	/// 时间输出移动。
	/// </summary>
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

	/// <summary>
	/// 通过游戏。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void PassGame(CancellationToken token)
	{
		Global.g_IsFirstRoom = false;
		SimulatedKeyMouse.ReleaseAllKeys();
		SimulatedKeyMouse.ReleaseAllKeys();
		Thread.Sleep(500);
		DateTime now = DateTime.Now;
		TaskType task = GetTask();
		if (GetTaskStatus(task.Code) == 0)
		{
			Log.ToMainInfo($"✅ 完成任务：[{task.Name} {task.Code}] 任务等级[{task.Level}] 角色等级[{Data.GetRoleLevel()}]");
		}
		while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < 10.0 && Data.GetGameStatus() == 3)
		{
			if (Data.Ischat())
			{
				ChatHandle(task);
			}
			else if (Data.Ischat())
			{
				ChatHandle(task);
			}
			else
			{
				Thread.Sleep(500);
			}
		}
		if (Data.IsOpenWindows(Address.商店ID))
		{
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
					SimulatedKeyMouse.KeyPress(Keys.X, 500);
				}
			}
			Sell(token);
			for (int j = 0; j < 3; j++)
			{
				if (!Data.IsOpenWindows(Address.商店ID))
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
			}
		}
		now = DateTime.Now;
		task = GetTask();
		int roleLevel = Data.GetRoleLevel();
		int currentPL = Data.GetCurrentPL();
		while (Data.IsBOSSRoom() && DateTime.Now.Subtract(now).TotalSeconds < 30.0 && !token.IsCancellationRequested && Data.GetGameStatus() == 3)
		{
			long goodsPointer = General.GetGoodsPointer();
			if (goodsPointer > 0)
			{
				General.PickUpItems(goodsPointer);
				continue;
			}
			if (Data.GetGameStatus() != 3)
			{
				SimulatedKeyMouse.ReleaseAllKeys();
				return;
			}
			if (currentPL <= Config.g_Fatigue || (roleLevel == 110 && task.Code < 22776) || roleLevel == 115)
			{
				SimulatedKeyMouse.KeyPress(Keys.F12, 500);
			}
			else
			{
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			}
		}
		if (Data.IsBOSSRoom())
		{
			General.ReturnToTown(token);
		}
	}

	/// <summary>
	/// 首次门。
	/// </summary>
	/// <param name="mapCode">副本编号。</param>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void FirstDoor(int mapCode, CancellationToken token)
	{
		CoordinateType objectcoor = default(CoordinateType);
		if (mapCode == 100002757 || mapCode == 100002758)
		{
			objectcoor.X = 700;
			objectcoor.Y = 365;
			DateTime now = DateTime.Now;
			while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < 6.0 && !RoleRunning.Run(objectcoor, Fault.Door))
			{
			}
		}
	}

	/// <summary>
	/// 获取怪物指针。
	/// </summary>
	public static long GetMonsterPointer()
	{
		long ptr;
		JqMonsterSelector.Instance.TryGet(out ptr);
		return ptr;
	}

	/// <summary>选怪实现。由 <see cref="JqMonsterSelector"/> 调用。</summary>
	internal static long ReadMonsterPointer()
	{
		if (Data.IsOpenDoor())
		{
			return 0L;
		}
		long[] array = new long[0];
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		int num3 = (int)(drv.ReadInt64(num + Address.地图结束2) - num2) / 24;
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
			if (num4 <= 0)
			{
				continue;
			}
			int num5 = drv.ReadInt(num4 + Address.类型偏移);
			if (num5 != 529 && num5 != 545)
			{
				continue;
			}
			int num6 = drv.ReadInt(num4 + Address.阵营偏移);
			int num7 = drv.ReadInt(num4 + Address.怪物血量);
			string text = drv.ReadString(num4 + Address.名称偏移);
			if (num6 <= 0 || num7 <= 0)
			{
				continue;
			}
			for (int j = 0; j < StoryMonster.Length; j++)
			{
				if (text.Contains(StoryMonster[j]))
				{
					num4 = 0L;
					break;
				}
			}
			if (num4 != 0L)
			{
				array = DRV.AddBytes(array, new long[1] { num4 });
			}
		}
		// 优先名单先过一遍：命中直接返回，不再比距离。
		// 样本 ClassSkillData.cs:1214-1220 就是这么干的——投石车不清会一直砸，领主必须清。
		foreach (long num11 in array)
		{
			string text2 = drv.ReadString(num11 + Address.名称偏移);
			for (int k = 0; k < StoryPriorityMonster.Length; k++)
			{
				if (text2.Contains(StoryPriorityMonster[k]))
				{
					return num11;
				}
			}
		}
		CoordinateType roleCoordinate = Data.GetRoleCoordinate();
		long result = 0L;
		double num8 = double.MaxValue;
		long[] array2 = array;
		foreach (long num9 in array2)
		{
			CoordinateType objectCoordinate = Data.GetObjectCoordinate(num9);
			int num10 = RoleRunning.SPRT(roleCoordinate, objectCoordinate);
			if ((double)num10 < num8)
			{
				num8 = num10;
				result = num9;
			}
		}
		return result;
	}
}
