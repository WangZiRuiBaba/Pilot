using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 过图、房间寻路和路线表。
/// </summary>
internal partial class HandleWy
{

	/// <summary>
	/// 通过房间。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void PassRoom(CancellationToken token)
	{
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		if ((Global.g_MapName.Contains("试炼") && currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2) || (IsMonsterRoom(currentRoomCoordinate) && !GetMonsterStatus()))
		{
			return;
		}
		if ((Global.g_MapName == "6重未央之脊" || Global.g_MapName == "7重未央之脊" || Global.g_MapName == "8重未央之脊" || Global.g_MapName == "9重未央之脊" || Global.g_MapName == "10重未央之脊") && currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1 && Global.g_FlagDown && !Global.g_WyzjHandle)
		{
			RoleRunning.move(new CoordinateType(670, 440), Fault.Door, token);
			SimulatedKeyMouse.KeyPress(Keys.Right);
			SimulatedKeyMouse.KeyPress(Keys.Tab);
			Global.g_WyzjHandle = true;
		}
		long roomKeyBefore = Data.GetRoomKey();
		CoordinateType roleBefore = Data.GetRoleCoordinate();
		Global.g_NextRoom = Data.PickPassMoveTarget(FindingWayRoom());
		if (Config.g_SkillClearEnabled)
		{
			RoleRunning.SkillPassMap(Global.g_NextRoom);
		}
		LogWyPassDiag(currentRoomCoordinate, roleBefore, roomKeyBefore);
		if (Global.g_NextRoom.X <= 0 && Global.g_NextRoom.Y <= 0)
		{
			return;
		}
		RoleRunning.MoveTo(Global.g_NextRoom, Fault.Door, token, 900);
		CoordinateType roleAfter = Data.GetRoleCoordinate();
		bool roleMoved = Math.Abs(roleAfter.X - roleBefore.X) > 8 || Math.Abs(roleAfter.Y - roleBefore.Y) > 8;
		// 房网格坐标是「当前房间X/Y」，真换房必变；房间编号槽可能读不到（恒 0）或抖动，不能单独当判据。
		CoordinateType roomAfter = Data.GetCurrentRoomCoordinate();
		bool gridChanged = roomAfter.X != currentRoomCoordinate.X || roomAfter.Y != currentRoomCoordinate.Y;
		// 2026-12-06：过图判据不能只看房间编号槽。该槽抖动时原写法每轮都「假过图」，
		// 于是永远落进下面的 Sleep(700)，角色一个键都不按（整轮稳定 ~1.1s、零输入日志）。
		// 现在要求「房网格变化」或「编号变化 + 角色确实移动」。
		if (gridChanged || (Data.GetRoomKey() != roomKeyBefore && roleMoved))
		{
			Global.g_LastRoom.X = roomAfter.X;
			Global.g_LastRoom.Y = roomAfter.Y;
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			SimulatedKeyMouse.ReleaseAllKeys();
			Thread.Sleep(700);
			return;
		}
		if (Data.GetRoomKey() != roomKeyBefore)
		{
			ActionLog.Step("未央", "假过图", "房间编号变了但角色没动 目标=(" + Global.g_NextRoom.X + "," + Global.g_NextRoom.Y + ") 角色=(" + roleBefore.X + "," + roleBefore.Y + ")→(" + roleAfter.X + "," + roleAfter.Y + ")");
		}
		if (RoleRunning.Run(Global.g_NextRoom, Fault.Door))
		{
			General.StuckDoorHandle();
		}
	}

	/// <summary>过门诊断日志的节流时间戳。</summary>
	private static int _passDiagTickMs;

	/// <summary>
	/// 未央过门决策快照（3s 节流）。只在日志里留证据，不参与任何判断。
	/// </summary>
	private static void LogWyPassDiag(CoordinateType room, CoordinateType role, long roomKey)
	{
		int now = Environment.TickCount;
		if (now - _passDiagTickMs < 3000 && _passDiagTickMs != 0)
		{
			return;
		}
		_passDiagTickMs = now;
		CoordinateType near = Data.GetNearestPassDoorCoordinate();
		int doorCount = Data.GetAllPassDoorCoordinates().Count;
		ActionLog.Step("过门诊断", "决策",
			"地图=" + Global.g_MapName + " 房=(" + room.X + "," + room.Y + ") 角色=(" + role.X + "," + role.Y + ")"
			+ " 门数=" + doorCount + " 最近门=(" + near.X + "," + near.Y + ")"
			+ " dir=" + Global.g_PassDirection + " 目标=(" + Global.g_NextRoom.X + "," + Global.g_NextRoom.Y + ")"
			+ " 编号=0X" + roomKey.ToString("X") + " 上房=(" + Global.g_LastRoom.X + "," + Global.g_LastRoom.Y + ")"
			+ " roomStatus=" + Data.GetRoomStatus() + " 活怪=" + Data.CountLiveMonsters());
	}

	/// <summary>
	/// 查找ingWay房间。
	/// </summary>
	private static CoordinateType FindingWayRoom()
	{
		if (Config.g_RoundTableEnabled)
		{
			Global.g_isMapCleared = true;
		}
		if (Global.g_isMapCleared)
		{
			Global.g_PassDirection = GetRoute(Global.g_MapName);
		}
		else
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
		}
		if (Global.g_PassDirection > -1)
		{
			CoordinateType fromRect = Data.GetDoorCoordinate(Global.g_PassDirection);
			if (fromRect.X != 0 || fromRect.Y != 0)
			{
				return fromRect;
			}
		}
		// 2026-12-06：绝不能退回「角色自身坐标」。
		// 退回自身坐标 → PickPassMoveTarget 判不可信但非零就原样返回 → MoveTo 命中
		// 「已在容差内」立即 true、一个键都不按 → Run 立即 true → StuckDoorHandle 也走空，
		// 表现就是进图后永久原地不动（角色空闲恒 0s、零按键日志）。
		// 兜底顺序：最前实体门 → 顺图矩形（GetForwardPassDoorCoordinate 内部已含）→ 前进方向推一段。
		if (_fallbackTickMs != 0 && Environment.TickCount - _fallbackTickMs < 2000 && (_fallbackTarget.X != 0 || _fallbackTarget.Y != 0))
		{
			return _fallbackTarget;
		}
		CoordinateType forward = Data.GetForwardPassDoorCoordinate();
		if (forward.X == 0 && forward.Y == 0)
		{
			forward = Data.NormalizeForwardPassTarget(default);
		}
		_fallbackTickMs = Environment.TickCount;
		_fallbackTarget = forward;
		return forward;
	}

	/// <summary>FindingWayRoom 兜底目标缓存（门全取不到时每轮全表扫代价太高）。</summary>
	private static int _fallbackTickMs;

	/// <summary>FindingWayRoom 兜底目标缓存值。</summary>
	private static CoordinateType _fallbackTarget;

	/// <summary>
	/// 设置Route。
	/// </summary>
	private static bool SetRoute(int level, int type)
	{
		if (type == 0 || type == 1)
		{
			if (level < Config.g_SoloFullMapAfterStage)
			{
				return false;
			}
		}
		else if (level < Config.g_TeamFullMapAfterStage)
		{
			return false;
		}
		return true;
	}

	/// <summary>
	/// 获取Route。
	/// </summary>
	private static int GetRoute(string map)
	{
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		if (map.Contains("试炼") && currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 2)
		{
			return 2;
		}
		if (map == "1重沧池竹林" || map == "2重沧池竹林" || map == "3重沧池竹林" || map == "4重沧池竹林" || map == "5重沧池竹林")
		{
			if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
			{
				return 2;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
			{
				return 3;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagDown)
				{
					return 3;
				}
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
			{
				Global.g_FlagDown = true;
				return 2;
			}
		}
		else if (map == "1重残月宫阙" || map == "2重残月宫阙" || map == "3重残月宫阙" || map == "4重残月宫阙" || map == "5重残月宫阙")
		{
			if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagDown && !Global.g_FlagRight)
				{
					return 1;
				}
				if (!Global.g_FlagDown && Global.g_FlagRight)
				{
					return 3;
				}
				return 2;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
			{
				Global.g_FlagDown = true;
				return 2;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
			{
				Global.g_FlagRight = true;
				return 0;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
			{
				return 3;
			}
		}
		else if (map == "1重幻境前殿" || map == "2重幻境前殿" || map == "3重幻境前殿" || map == "4重幻境前殿" || map == "5重幻境前殿")
		{
			if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagDown)
				{
					return 3;
				}
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
			{
				Global.g_FlagDown = true;
				return 2;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagUp)
				{
					return 2;
				}
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
			{
				Global.g_FlagUp = true;
				return 3;
			}
		}
		else if (map == "1重未央之脊" || map == "2重未央之脊" || map == "3重未央之脊" || map == "4重未央之脊" || map == "5重未央之脊")
		{
			if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagUp)
				{
					return 2;
				}
				return 1;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
			{
				Global.g_FlagUp = true;
				return 3;
			}
		}
		else if (map == "6重沧池竹林" || map == "7重沧池竹林" || map == "8重沧池竹林" || map == "9重沧池竹林" || map == "10重沧池竹林")
		{
			if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
			{
				return 2;
			}
			if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
			{
				return 1;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
			{
				return 3;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
			{
				if (!Global.g_FlagLeft && !Global.g_FlagDown)
				{
					return 3;
				}
				if (!Global.g_FlagLeft && Global.g_FlagDown)
				{
					return 0;
				}
				return 1;
			}
			if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
			{
				Global.g_FlagLeft = true;
				return 1;
			}
			if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 2)
			{
				Global.g_FlagDown = true;
				return 2;
			}
		}
		else
		{
			if (map == "6重残月宫阙" || map == "7重残月宫阙" || map == "8重残月宫阙" || map == "9重残月宫阙" || map == "10重残月宫阙")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp && !Global.g_FlagRight)
					{
						return 1;
					}
					if (!Global.g_FlagUp && Global.g_FlagRight)
					{
						return 3;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagUp = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					Global.g_FlagRight = true;
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = false;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
				{
					if (!Global.g_FlagRight)
					{
						return 1;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = true;
				}
				return 0;
			}
			if (map == "6重幻境前殿" || map == "7重幻境前殿" || map == "8重幻境前殿" || map == "9重幻境前殿" || map == "10重幻境前殿")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					if (!Global.g_FlagRight)
					{
						return 1;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagRight = true;
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
			}
			else if (map == "6重未央之脊" || map == "7重未央之脊" || map == "8重未央之脊" || map == "9重未央之脊" || map == "10重未央之脊")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					return 3;
				}
			}
			else if (map == "11重沧池竹林" || map == "12重沧池竹林" || map == "13重沧池竹林" || map == "14重沧池竹林")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = false;
					return 3;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagLeft && !Global.g_FlagDown)
					{
						return 3;
					}
					if (!Global.g_FlagLeft && Global.g_FlagDown)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
			}
			else if (map == "11重残月宫阙" || map == "12重残月宫阙" || map == "13重残月宫阙" || map == "14重残月宫阙")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagRight && !Global.g_FlagDown)
					{
						return 1;
					}
					if (Global.g_FlagRight && !Global.g_FlagDown)
					{
						return 3;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagRight = true;
					if (!Global.g_FlagUp)
					{
						return 3;
					}
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagUp = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = false;
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
				{
					if (!Global.g_FlagRight)
					{
						return 1;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = true;
					return 0;
				}
			}
			else if (map == "11重幻境前殿" || map == "12重幻境前殿" || map == "13重幻境前殿" || map == "14重幻境前殿")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					if (!Global.g_FlagLeft && !Global.g_FlagRight)
					{
						return 0;
					}
					if (Global.g_FlagLeft && !Global.g_FlagRight)
					{
						return 1;
					}
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagRight = true;
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagLeft = false;
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
			}
			else if (map == "11重未央之脊" || map == "12重未央之脊" || map == "13重未央之脊" || map == "14重未央之脊")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					return 3;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagUp = false;
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					return 3;
				}
			}
			else if (map == "15重沧池竹林" || map == "16重沧池竹林" || map == "17重沧池竹林")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = false;
					Global.g_FlagDown = false;
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
				{
					return 2;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagLeft && !Global.g_FlagDown)
					{
						return 3;
					}
					if (!Global.g_FlagLeft && Global.g_FlagDown)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
			}
			else if (map == "15重残月宫阙" || map == "16重残月宫阙" || map == "17重残月宫阙")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagRight && !Global.g_FlagDown)
					{
						return 1;
					}
					if (Global.g_FlagRight && !Global.g_FlagDown)
					{
						return 3;
					}
					if (Global.g_FlagRight && Global.g_FlagDown)
					{
						Global.g_FlagLeft = false;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagRight = true;
					if (!Global.g_FlagUp)
					{
						return 3;
					}
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagUp = true;
					if (!Global.g_FlagLeft)
					{
						return 1;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagLeft = true;
					return 0;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = false;
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 0)
				{
					if (!Global.g_FlagRight)
					{
						return 1;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = true;
					return 0;
				}
			}
			else if (map == "15重幻境前殿" || map == "16重幻境前殿" || map == "17重幻境前殿")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagRight = false;
					Global.g_FlagLeft = false;
					if (!Global.g_FlagUp)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagUp = true;
					if (!Global.g_FlagLeft && !Global.g_FlagDown && !Global.g_FlagRight)
					{
						return 0;
					}
					if (Global.g_FlagLeft && !Global.g_FlagDown && !Global.g_FlagRight)
					{
						return 1;
					}
					if (Global.g_FlagLeft && !Global.g_FlagDown && Global.g_FlagRight)
					{
						return 3;
					}
					return 2;
				}
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 3)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagRight = true;
					return 0;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagRight)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagRight = true;
					if (!Global.g_FlagLeft)
					{
						return 0;
					}
					return 3;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagLeft = true;
					return 1;
				}
			}
			else if (map == "16重未央之脊" || map == "16重未央之脊" || map == "17重未央之脊")
			{
				if (currentRoomCoordinate.X == 0 && currentRoomCoordinate.Y == 1)
				{
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 1 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					return 3;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 2 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 3 && currentRoomCoordinate.Y == 1)
				{
					Global.g_FlagDown = false;
					Global.g_FlagUp = false;
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagDown)
					{
						return 3;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 4 && currentRoomCoordinate.Y == 2)
				{
					Global.g_FlagDown = true;
					return 2;
				}
				if (currentRoomCoordinate.X == 5 && currentRoomCoordinate.Y == 1)
				{
					if (!Global.g_FlagUp)
					{
						return 2;
					}
					return 1;
				}
				if (currentRoomCoordinate.X == 5 && currentRoomCoordinate.Y == 0)
				{
					Global.g_FlagUp = true;
					return 3;
				}
			}
		}
		return -1;
	}
}
