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
/// 选角、城镇任务、卖物和穿装备。
/// </summary>
internal partial class HandleJq
{

	/// <summary>
	/// 切换角色
	/// 在角色选择界面切换到下一个角色
	/// </summary>
	/// <param name="token">取消令牌</param>
	public static void SwitchRole(CancellationToken token)
	{
		Global.g_DragonRobeFlag = false;
		Global.g_PenetrateFlag = false;
		if (Data.GetGameStatus() == 0)
		{
			Thread.Sleep(500);
			SimulatedKeyMouse.KeyPress(Keys.Right, 200);
			while (Data.GetGameStatus() == 0 && !token.IsCancellationRequested)
			{
				SimulatedKeyMouse.KeyPress(Keys.Space, 200);
			}
			Log.ToMainSuccess("👥 切换角色完成！正在进入游戏...");
			Thread.Sleep(3000);
			General.ResetRunStateForNewRun("剧情切角成功回到城镇");
		}
	}

	/// <summary>
	/// 搬砖在城镇里的一轮处理：关弹窗、选图、疲劳不足则回赛利亚并换角色。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void TownHandle(CancellationToken token)
	{
		if (!Data.IsTown())
		{
			return;
		}
		// W47：回到城镇时若上一局首房标记仍残留（异常回城等），先复位本局状态再继续。
		if (Global.g_IsFirstRoom)
		{
			General.ResetRunStateForNewRun("回到城镇（上一局首房标记残留）");
		}
		int roleLevel = Data.GetRoleLevel();
		int currentPL = Data.GetCurrentPL();
		General.SwitchRolesForPrint();
		Global.g_ThreadID = General.GetThreadID();
		if (Global.g_ThreadID != 1)
		{
			return;
		}
		General.threadcont = 0;
		if (!Global.g_DragonRobeFlag && Global.g_DragonRobe)
		{
			drv.DragonRobe();
			Global.g_DragonRobeFlag = true;
		}
		if (!Global.g_PenetrateFlag && Global.g_Penetrate)
		{
			drv.Penetrate();
			Global.g_PenetrateFlag = true;
		}
		General.TurnOffZero(token);
		if (currentPL > Config.g_Fatigue && roleLevel < 115)
		{
			TaskHandle(token);
			return;
		}
		if (Data.GetOrdinaryRoleLocation() == Global.g_RoleTotal)
		{
			Log.ToMainError($"已完成全部{Global.g_RoleTotal}个角色，结束线程！", send: true);
			Log.StopAllThreads();
			return;
		}
		if (currentPL == 0 || roleLevel == 115)
		{
			Log.ToMainError("当前角色没疲劳或者已经满级了，跳过！");
		}
		General.SelectRole(token, Data.GetBigTownArea());
	}

	/// <summary>
	/// 任务处理。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void TaskHandle(CancellationToken token)
	{
		if (Data.IsOpenWindows(Address.剧情分支窗口ID))
		{
			SimulatedKeyMouse.MouseClick(GameCoor.任务_剧情指南);
		}
		TaskType task = GetTask();
		if (GetTaskStatus(task.Code) != 1)
		{
			CompleteTask(task);
			return;
		}
		if (Data.Ischat())
		{
			ChatHandle(task);
			return;
		}
		SkillStudy();
		if (DateTime.Now.Subtract(Global.g_RoleTime).TotalSeconds > 4.0)
		{
			TownTimeOut(token, task);
			return;
		}
		int roleLevel = Data.GetRoleLevel();
		if ((roleLevel == 110 && task.Code < 22776) || (roleLevel == 100 && task.Code < 12876))
		{
			SkipThePrerequisiteTask();
		}
		else
		{
			CarryTask(task, token);
		}
	}

	/// <summary>
	/// 跳过ThePrerequisite任务。
	/// </summary>
	private static void SkipThePrerequisiteTask()
	{
		SimulatedKeyMouse.MouseClick(GameCoor.任务_主线任务);
		if (Data.IsOpenWindows(Address.任务窗口ID))
		{
			SimulatedKeyMouse.MouseClick(GameCoor.任务_跳过任务, MouseButton.Left, 30, 500);
			SimulatedKeyMouse.MouseClick(GameCoor.任务_跳过确认, MouseButton.Left, 30, 500);
			Log.ToMainError("当前任务不符合角色最新等级任务，跳过任务，执行最新任务！");
		}
	}

	/// <summary>
	/// 完成任务。
	/// </summary>
	private static void CompleteTask(TaskType task)
	{
		SimulatedKeyMouse.MouseClick(GameCoor.任务_主线任务, MouseButton.Left, 30, 300);
		if (Data.IsOpenWindows(Address.任务窗口ID) || Data.Ischat())
		{
			ChatHandle(task);
			Log.ToMainInfo($"🔄 执行任务：[{task.Name} {task.Code}] 任务等级[{task.Level}] 角色等级[{Data.GetRoleLevel()}]");
		}
	}

	/// <summary>
	/// Carry任务。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void CarryTask(TaskType task, CancellationToken token)
	{
		if (Data.IsOpenWindows(Address.单人司南窗口))
		{
			SimulatedKeyMouse.KeyPress(Keys.Left, 300);
			SimulatedKeyMouse.KeyPress(Keys.Return);
		}
		if (!GetTaskHint())
		{
			SimulatedKeyMouse.MouseClick(GameCoor.任务_主线任务);
			if (Data.IsOpenWindows(Address.任务窗口ID))
			{
				SimulatedKeyMouse.MouseClick(GameCoor.任务_任务提示);
			}
		}
		if (Data.IsOpenWindows(Address.传送阵ID))
		{
			SimulatedKeyMouse.ReleaseAllKeys();
			SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
		}
		else if (Data.IsOpenWindows(Address.任务窗口ID))
		{
			if (GetTaskHint())
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
			}
			else
			{
				SimulatedKeyMouse.MouseClick(GameCoor.任务_任务提示);
			}
		}
		if (Data.GetBigTownArea() != task.Region.X && Data.GetSmallTownArea() != 1)
		{
			if (!IsSpecialTask(task, token))
			{
				ReturnToSelia(task, token);
			}
		}
		else if (Data.GetSmallTownArea() == 1)
		{
			CoordinateType arrowCoordinates = GetArrowCoordinates();
			if (arrowCoordinates.X == 969 && arrowCoordinates.Y == 200)
			{
				RoleRunning.move(new CoordinateType(565, 250), Fault.Town, token);
				RoleRunning.move(new CoordinateType(1000, 250), Fault.Town, token);
			}
			else if (arrowCoordinates.X == 544 && arrowCoordinates.Y == 311)
			{
				RoleRunning.move(new CoordinateType(544, 400), Fault.Town, token);
			}
			else if (arrowCoordinates.X == 807 && GetArrowCoordinates().Y == 335)
			{
				RoleRunning.move(new CoordinateType(807, 200), Fault.Town, token);
				RoleRunning.move(new CoordinateType(807, 600), Fault.Town, token);
			}
			else
			{
				RoleRunning.move(arrowCoordinates, Fault.Town, token);
				if (Data.GetGameStatus() == 1)
				{
					SimulatedKeyMouse.KeyPress(Keys.Space);
				}
			}
		}
		else if (Data.GetBigTownArea() == task.Region.X && Data.GetSmallTownArea() != 1)
		{
			RoleRunning.move(GetArrowCoordinates(), Fault.Town, token);
			if (Data.GetGameStatus() == 1)
			{
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
		}
		if (Data.GetBigTownArea() == task.Region.X && Data.GetSmallTownArea() == task.Region.Y)
		{
			if (Data.IsOpenWindows(Address.传送阵ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
			}
			if (RoleRunning.ABS(Global.g_RoleCoor.X, GetArrowCoordinates().X, Fault.Town.X) && RoleRunning.ABS(Global.g_RoleCoor.X, GetArrowCoordinates().X, Fault.Town.X))
			{
				MoveCount++;
			}
			if (MoveCount == 2)
			{
				RoleRunning.move(new CoordinateType(GetArrowCoordinates().X + 100, GetArrowCoordinates().Y), Fault.Town, token);
			}
			else if (MoveCount == 3)
			{
				RoleRunning.move(new CoordinateType(GetArrowCoordinates().X - 100, GetArrowCoordinates().Y), Fault.Town, token);
			}
			if (MoveCount == 5 || Data.GetGameStatus() != 1)
			{
				MoveCount = 0;
			}
		}
	}

	/// <summary>
	/// 角色时间输出。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void RoleTimeOut(CancellationToken token)
	{
		Global.g_RoleTime = DateTime.Now;
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		if (Data.IsBOSSRoom() || Data.IsSkilling())
		{
			return;
		}
		RoleRunning.Release();
		if (!SpecialMove(token, currentRoomCoordinate))
		{
			SimulatedKeyMouse.KeyPress(Keys.X, 300);
			CoordinateType roleCoordinate = Data.GetRoleCoordinate();
			if (!TimeOutMove(roleCoordinate, 0) && !TimeOutMove(roleCoordinate, 1) && !TimeOutMove(roleCoordinate, 2))
			{
				TimeOutMove(roleCoordinate, 3);
			}
			Global.g_RoleTime = DateTime.Now;
		}
	}

	/// <summary>
	/// 城镇时间输出。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void TownTimeOut(CancellationToken token, TaskType task)
	{
		Global.g_RoleTime = DateTime.Now;
		if (!Data.Ischat())
		{
			int smallTownArea = Data.GetSmallTownArea();
			if (task.Code == 12879 || (task.Code == 12881 && smallTownArea == 3) || task.Code == 12882 || task.Code == 12912 || task.Code == 12914 || task.Code == 12931 || task.Code == 12952 || task.Code == 13116 || task.Code == 3156 || task.Code == 3173 || (task.Code == 3178 && smallTownArea == 2) || task.Code == 3193 || ((task.Code == 3194) | (task.Code == 3196)))
			{
				SimulatedKeyMouse.KeyPress(Keys.Down, 20, 500);
			}
			else if ((task.Code == 12881 && smallTownArea == 0) || task.Code == 13115 || task.Code == 3180 || task.Code == 3195)
			{
				SimulatedKeyMouse.KeyPress(Keys.Up, 20, 500);
			}
			else if (task.Code == 12954 || task.Code == 3168 || task.Code == 3169 || (task.Code == 3178 && smallTownArea == 3))
			{
				SimulatedKeyMouse.KeyPress(Keys.Right, 20, 500);
			}
			else if (task.Code == 21094)
			{
				SimulatedKeyMouse.KeyPress(Keys.Left, 20, 500);
			}
		}
	}

	/// <summary>
	/// 返回到Selia。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void ReturnToSelia(TaskType task, CancellationToken token)
	{
		int num = 1;
		int bigTownArea = Data.GetBigTownArea();
		Data.GetSmallTownArea();
		if (task.Code == 3160 && bigTownArea != task.Region.X)
		{
			TaskPromptTransmission();
			return;
		}
		while (!token.IsCancellationRequested && Data.GetBigTownArea() != 38)
		{
			SimulatedKeyMouse.KeyPress(Keys.D0, 800);
			Log.ToMainSuccess($"👤 返回赛利亚房间！执行按键 0 -> Space {num}次！");
			SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
			num++;
		}
	}

	/// <summary>
	/// 任务PromptTransmission。
	/// </summary>
	private static void TaskPromptTransmission()
	{
		if (GetTaskHint())
		{
			SimulatedKeyMouse.MouseClick(GameCoor.任务_主线任务);
			if (Data.IsOpenWindows(Address.任务窗口ID))
			{
				SimulatedKeyMouse.MouseClick(GameCoor.任务_任务提示);
			}
		}
		else if (Data.IsOpenWindows(Address.传送阵ID))
		{
			SimulatedKeyMouse.ReleaseAllKeys();
			SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
		}
		else if (Data.IsOpenWindows(Address.任务窗口ID) && GetTaskHint())
		{
			SimulatedKeyMouse.KeyPress(Keys.Space, 200);
		}
	}

	/// <summary>
	/// 按当前地图编号打开选图界面并进入副本。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void SelectMap(CancellationToken token)
	{
		SimulatedKeyMouse.ReleaseAllKeys();
		for (int i = 0; i < 5; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Data.GetGameStatus() != 2)
			{
				break;
			}
			SimulatedKeyMouse.KeyPress(Keys.Left, 200);
		}
		SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
	}

	/// <summary>
	/// 首次初始化。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void FirstInit(CancellationToken token)
	{
		RunContext.Current.Run.Reset();
		RunContext.Current.Clock.MarkAll();
		Global.g_roleInfo = Data.GetRoleInfo();
		Global.g_LastRoom = new CoordinateType(-1, -1);
		General.FirstSkills();
		Global.g_MapName = Data.GetMapName();
		Global.g_CurMapCode = Data.GetSelectedMapCode();
		Global.g_IsFirstRoom = true;
		Global.g_IsLastRoom = false;
		Global.g_ItemSkills = false;
		Global.g_RoleTime = DateTime.Now;
		Global.g_RoomTime = DateTime.Now;
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		FirstDoor(Global.g_CurMapCode, token);
	}

	/// <summary>
	/// 出售。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Sell(CancellationToken token)
	{
		if (!Data.GetBKNumber(80))
		{
			return;
		}
		Log.ToMainWarning("🔄 背包装备已达到80%，进行出售....");
		int num = 0;
		SimulatedKeyMouse.KeyPress(Keys.A);
		Wearable(token);
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
		for (int i = 0; i < 56; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
			if (num3 != 0L)
			{
				int num4 = drv.ReadInt(num3 + Address.物品名称);
				int num5 = drv.ReadInt(num3 + Address.装备品级);
				int num6 = drv.ReadInt(num3 + Address.装备名望);
				// 与 HandleBt.Map.cs 出售口径一致：只卖普通/高级/稀有，神器及以上保留。
				if (num4 != 0 && num6 <= 1000 && num5 <= 2)
				{
					SimulatedKeyMouse.MouseClick(new CoordinateType(Global.g_roleInfo.Knapsack.X + i % 8 * 30, Global.g_roleInfo.Knapsack.Y + i / 8 * 30));
					num++;
				}
			}
		}
		if (num > 0)
		{
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
		}
		Log.ToMainSuccess("👤 装备处理:出售完成!");
		SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
	}

	/// <summary>
	/// Wearable。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Wearable(CancellationToken token)
	{
		if (Data.iSRecommendedEquipment())
		{
			return;
		}
		Log.ToMainWarning("🔄 发现背包里有推荐装备，进行穿戴....");
		while (!Data.IsOpenWindows(Address.商店出售窗口ID) && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.KeyPress(Keys.I, 400);
		}
		if (!Data.IsOpenWindows(Address.商店出售窗口ID))
		{
			return;
		}
		SimulatedKeyMouse.MouseClick(new CoordinateType(Global.g_roleInfo.Knapsack.X, Global.g_roleInfo.Knapsack.Y - 36), MouseButton.Left, 30, 80, 2);
		long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
		for (int i = 0; i < 56; i++)
		{
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			if (num2 != 0L)
			{
				int num3 = drv.ReadInt(num2 + Address.装备推荐);
				drv.ReadInt(num2 + Address.物品类型);
				if (num3 == 1)
				{
					SimulatedKeyMouse.MouseClick(new CoordinateType(Global.g_roleInfo.Knapsack.X + i % 8 * 30, Global.g_roleInfo.Knapsack.Y + i / 8 * 30), MouseButton.Right);
					SimulatedKeyMouse.KeyPress(Keys.Space);
				}
			}
		}
	}
}
