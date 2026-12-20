using System;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 战斗档案：把搬砖 / 剧情 / 未央 三种模式的打怪差异集中成数据，
/// 让 <see cref="HandleFight.Engage"/> 只写一份方法体。
/// 原实现：HandleBt.FightMonsters（搬砖/未央复用）、HandleJq.FightMonster（剧情）。
/// </summary>
internal sealed class FightProfile
{
	/// <summary>档案名，仅用于日志排查。</summary>
	public string Name;

	/// <summary>到位判定容差。</summary>
	public CoordinateType Distance;

	/// <summary>BOSS 觉醒判定：true = 只判 IsBOSSRoom()（剧情）；false = 名称含「领主」+ IsBOSSRoom() + 排除深渊图（搬砖）。</summary>
	public bool BossByRoomOnly;

	/// <summary>死亡复活后是否重置首房标记 g_IsFirstRoom。</summary>
	public bool ResetFirstRoomOnRevive;

	/// <summary>objectCode 109017719 时改用 (30,30) 贴近。</summary>
	public bool CloseDistanceForSpecialObject;

	/// <summary>搬砖档案。</summary>
	public static readonly FightProfile Bt = new FightProfile
	{
		Name = "搬砖",
		Distance = Fault.Monster,
		BossByRoomOnly = false,
		ResetFirstRoomOnRevive = true,
		CloseDistanceForSpecialObject = true,
	};

	/// <summary>剧情档案。</summary>
	public static readonly FightProfile Jq = new FightProfile
	{
		Name = "剧情",
		Distance = Fault.Monster,
		BossByRoomOnly = true,
		ResetFirstRoomOnRevive = false,
		CloseDistanceForSpecialObject = false,
	};

	/// <summary>未央档案：当前与搬砖一致，独立成例以便后续单独调整。</summary>
	public static readonly FightProfile Wy = new FightProfile
	{
		Name = "未央",
		Distance = Fault.Monster,
		BossByRoomOnly = false,
		ResetFirstRoomOnRevive = true,
		CloseDistanceForSpecialObject = true,
	};
}

/// <summary>
/// 统一战斗动作。三种模式共用，差异由 <see cref="FightProfile"/> 提供。
/// </summary>
internal static class HandleFight
{
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 对一个怪物目标执行一轮战斗：关窗 → 复活/吃药 → 靠近 → 转身 → BOSS 觉醒 → 到位放技能。
	/// </summary>
	/// <param name="monsterPtr">目标怪物对象指针。</param>
	/// <param name="p">模式档案。</param>
	public static void Engage(long monsterPtr, FightProfile p)
	{
		if (monsterPtr == 0L)
		{
			return;
		}
		Global.g_WorkThread = false;
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		// 死亡则用复活币，否则血量不足吃药（两模式一致，仅复活后是否重置首房不同）
		if (Data.GetRoleBlood() < 2 && Config.g_DeathReviveEnabled)
		{
			if (Data.GetResurrectionCoinQuantity() > 0)
			{
				Log.ToMainError("角色已死亡，使用复活币复活!");
				SimulatedKeyMouse.KeyPress(Keys.X, 1500);
				if (p.ResetFirstRoomOnRevive)
				{
					Global.g_IsFirstRoom = false;
				}
			}
		}
		else if (Data.GetRoleBlood() < Global.g_roleInfo.Blood)
		{
			long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移);
			if (drv.ReadInt64(drv.ReadInt64(num + 24 + 8) - 64) > 0)
			{
				Log.ToMainError($"角色血量不足{Config.g_HealthPercent}%，按下2物品栏吃血药!");
				SimulatedKeyMouse.KeyPress(Keys.D2, 500);
			}
		}
		CoordinateType objectCoordinate = Data.GetObjectCoordinate(monsterPtr);
		CoordinateType distance = p.Distance;
		if (p.CloseDistanceForSpecialObject && Data.GetObjectCode(monsterPtr) == 109017719)
		{
			distance = new CoordinateType(30, 30);
		}
		// 先判到位：到位就不再按方向键（以前每 tick 都 Run 一次，施法时角色还在挪，
		// 移动会打断技能硬直，看起来就是「放技能不连贯」）。
		CoordinateType me = Data.GetRoleCoordinate();
		if (me.X <= 0 && me.Y <= 0)
		{
			me = Global.g_RoleCoor;
		}
		bool inRange = RoleRunning.ABS(me.X, objectCoordinate.X, distance.X) && RoleRunning.ABS(me.Y, objectCoordinate.Y, distance.Y);
		if (inRange)
		{
			RoleRunning.StopWalkHold();
		}
		else
		{
			// 靠近目标。注意：Run 返回 false 只代表"这一刻还没到位"，不代表不该继续——
			// 原先这里 `if (!Run(...)) return;` 会在坐标不可信/卡位时直接掐断整轮战斗，
			// 表现为"有怪、日志每 100ms 打怪、角色一动不动、也不放技能"。
			// 是否放技能由下面的 ABS 到位判定兜住，所以这里忽略返回值继续走。
			RoleRunning.Run(objectCoordinate, distance);
		}
		// 样本 B8B9B680 把「转身」和「Alt 觉醒」都包在 A0855805 的到位分支里；
		// Pilot 历史实现是无条件执行。开关打开（g_FightAlignWithSample）时按样本顺序来。
		bool facingAllowed = inRange || !Config.g_FightAlignWithSample;
		// 转身：目标在右且朝左 → 按右；目标在左且朝右 → 按左
		if (facingAllowed)
		{
			if (objectCoordinate.X >= Global.g_RoleCoor.X && Data.RoleDirectionIsLeft())
			{
				SimulatedKeyMouse.KeyPress(Keys.Right);
			}
			else if (objectCoordinate.X < Global.g_RoleCoor.X && Data.RoleDirectionIsLeft(1))
			{
				SimulatedKeyMouse.KeyPress(Keys.Left);
			}
		}
		// BOSS 觉醒：每局只按一次
		if (facingAllowed && !Global.g_IsLastRoom && ShouldPressAlt(monsterPtr, p))
		{
			SimulatedKeyMouse.KeyPress(Keys.Alt);
			Global.g_IsLastRoom = true;
		}
		// 到位放技能并刷新空闲/房间计时。加最小施法间隔：tick 快的窗口能到几百轮/秒，
		// 不节流就是疯狂刷技能键，技能之间互相打断（「放技能不连贯」的另一半原因）。
		if (inRange && Environment.TickCount - _lastCastAt >= 180)
		{
			_lastCastAt = Environment.TickCount;
			SimulatedKeyMouse.KeyPress(General.ReleaseSkills(), 90);
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
		}
	}

	/// <summary>上次放技能的时刻（Environment.TickCount），用于施法节流。</summary>
	[ThreadStatic] private static int _lastCastAt;

	/// <summary>是否该按 Alt 觉醒。</summary>
	private static bool ShouldPressAlt(long monsterPtr, FightProfile p)
	{
		if (p.BossByRoomOnly)
		{
			return Data.IsBOSSRoom();
		}
		if (!Data.GetObjectName(monsterPtr).Contains("领主"))
		{
			return false;
		}
		if (Global.g_CurMapCode == 100005014)
		{
			return false;
		}
		return Data.IsBOSSRoom();
	}
}
