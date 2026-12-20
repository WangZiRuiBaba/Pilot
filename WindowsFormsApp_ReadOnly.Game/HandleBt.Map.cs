using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 选图、进图条件和周本城镇。
/// </summary>
internal partial class HandleBt
{

	/// <summary>
	/// 选图界面的选中态日志节流（每次换条目都会变，不必每轮刷屏）。
	/// </summary>
	[ThreadStatic]
	private static int _lastSelectLogAt;

	/// <summary>连续按 Right 后难度仍未变化的上限；达到即认为该图难度不可调。</summary>
	private const int DifficultyRightUnchangedLimit = 3;

	/// <summary>W40：选图界面连续按 Space 后仍停留在选图界面的上限；达到即认为游戏拒绝进入（材料不足/条件不符），不再空转等 4 秒超时。</summary>
	private const int SpaceRejectLimit = 5;

	/// <summary>
	/// 选图目标分支只接受配置的目标编号本身；普通图的 MatchMap 别名仍由 else 分支处理。
	/// 不再把任意 100005xxx 当作目标，避免同族其他图难度对上后直接进错图。
	/// </summary>
	private static bool IsConfiguredTargetMap(int configuredMapId, int selectedMapCode)
	{
		return selectedMapCode == configuredMapId;
	}

	/// <summary>连续 Right 未改变难度时累加计数；难度一旦变化立即清零。</summary>
	private static int NextUnchangedRightCount(int beforeLevel, int afterLevel, int unchangedRightCount)
	{
		return beforeLevel == afterLevel ? unchangedRightCount + 1 : 0;
	}

	/// <summary>W40：选图 Space 熔断判定纯函数：连续 Space 次数达到上限且仍停留在选图界面(状态 2) → 认为游戏拒绝进入。</summary>
	internal static bool ShouldAbortSelectingOnRejectedSpace(int rejectedSpaceCount, int gameStatus)
	{
		return rejectedSpaceCount >= SpaceRejectLimit && gameStatus == 2;
	}

	/// <summary>
	/// 按当前地图编号打开选图界面并进入副本。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void SelectMap(CancellationToken token)
	{
		RoleRunning.Release();
		if (Data.GetGameStatus() != 2)
		{
			return;
		}
		Thread.Sleep(1000);
		if (Data.IsWeeklyArea(Data.GetBigTownArea()))
		{
			Thread.Sleep(1000);
			return;
		}
		DateTime now = DateTime.Now;
		if (Config.g_ReputationRangeEnabled && !Global.g_OnePlusone)
		{
			now = DateTime.Now;
			while (!token.IsCancellationRequested && Data.GetGameStatus() == 2 && DateTime.Now.Subtract(now).TotalSeconds < 4.0)
			{
				for (int i = 0; i < 10; i++)
				{
					for (int j = 0; j < Global.g_everyDayCode.Length; j++)
					{
						if (token.IsCancellationRequested)
						{
							break;
						}
						if (Data.GetSelectedMapCode() != Global.g_everyDayCode[j])
						{
							continue;
						}
						// 2026-10-25：作者 _10301631 有 4 秒超时；原来的 while 没有上限，
						// 内层 if(state==3) 还是死代码（外层已保证 ==2）。
						DateTime enterStart = DateTime.Now;
						while (!token.IsCancellationRequested && Data.GetGameStatus() == 2
							&& DateTime.Now.Subtract(enterStart).TotalSeconds < 4.0)
						{
							SimulatedKeyMouse.KeyPress(Keys.Space, 200);
						}
						if (Data.GetGameStatus() == 3)
						{
							return;
						}
					}
					SimulatedKeyMouse.KeyPress(Keys.Down);
				}
			}
			if (Data.GetGameStatus() == 3)
			{
				return;
			}
		}
		int num = MatchingLevel(Global.g_SetMapID);
		for (int k = 0; k < 18; k++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Data.GetGameStatus() == 3)
			{
				return;
			}
			int selectedMapCode = Data.GetSelectedMapCode();
			if (Environment.TickCount - _lastSelectLogAt >= 400)
			{
				_lastSelectLogAt = Environment.TickCount;
				ActionLog.Step("选图", "当前选中", "code=" + selectedMapCode + " level=" + Data.GetSelectedMapLevel() + " 目标=" + Global.g_SetMapID);
			}
			if (Global.g_SetMapID == 100003297 && (selectedMapCode == 100003295 || selectedMapCode == 100003296 || selectedMapCode == 100003297))
			{
				now = DateTime.Now;
				while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < 4.0)
				{
					if (Data.GetGameStatus() != 2)
					{
						return;
					}
					SimulatedKeyMouse.KeyPress(Keys.Space, 100);
				}
			}
			// 目标图匹配：允许 MatchMap 已知别名，但 100005014 等配置目标不再接受同族任意 100005xxx。
			if (IsConfiguredTargetMap(Global.g_SetMapID, selectedMapCode))
			{
				int unchangedRightCount = 0;
				for (int l = 0; l < 12; l++)
				{
					if (token.IsCancellationRequested)
					{
						break;
					}
					int selectedMapLevel = Data.GetSelectedMapLevel();
					if (selectedMapLevel == num)
					{
						unchangedRightCount = 0;
						now = DateTime.Now;
						int rejectedSpaceCount = 0;
						while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < 4.0)
						{
							if (Data.GetGameStatus() != 2)
							{
								return;
							}
							SimulatedKeyMouse.KeyPress(Keys.Space, 100);
							rejectedSpaceCount++;
							if (ShouldAbortSelectingOnRejectedSpace(rejectedSpaceCount, Data.GetGameStatus()))
							{
								// W40：连续 Space 后仍是选图界面 = 游戏拒绝进入（材料不足/条件不符），熔断不再空转 4 秒
								ActionLog.Step("选图", "游戏拒绝进入", "code=" + selectedMapCode + " level=" + selectedMapLevel + " 目标=" + Global.g_SetMapID + " 连续" + rejectedSpaceCount + "次Space仍停留选图，材料不足或条件不符");
								break;
							}
						}
						SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
					}
					if (selectedMapLevel > num)
					{
						unchangedRightCount = 0;
						SimulatedKeyMouse.KeyPress(Keys.Left, 400);
					}
					if (selectedMapLevel < num)
					{
						SimulatedKeyMouse.KeyPress(Keys.Right, 400);
						int levelAfterRight = Data.GetSelectedMapLevel();
						unchangedRightCount = NextUnchangedRightCount(selectedMapLevel, levelAfterRight, unchangedRightCount);
						if (unchangedRightCount >= DifficultyRightUnchangedLimit)
						{
							ActionLog.Step("选图", "难度不可调", "code=" + selectedMapCode + " level=" + selectedMapLevel + " 目标=" + num + " 连续" + unchangedRightCount + "次Right未变化，停止调难度");
							break;
						}
					}
				}
			}
			else
			{
				int num2 = MatchMap(Global.g_SetMapID);
				if (selectedMapCode == num2)
				{
					Global.g_OrdinaryOnepOne = true;
					now = DateTime.Now;
					while (!token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < 4.0)
					{
						if (Data.GetGameStatus() != 2)
						{
							return;
						}
						SimulatedKeyMouse.KeyPress(Keys.Space, 300);
					}
					SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
				}
			}
			SimulatedKeyMouse.KeyPress(Keys.Up, 500);
		}
		// 2026-10-25：作者只在「还停在选图界面」时才 Esc（_010A7D82），
		// 否则一旦进图成功也会被按掉一次。
		if (Data.GetGameStatus() == 2)
		{
			Global.g_isMaterialSufficient = false;
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
	}

	/// <summary>
	/// Matching等级。
	/// </summary>
	/// <param name="mapId">副本编号。</param>
	private static int MatchingLevel(int mapId)
	{
		if (TryGetFixedMatchingLevel(mapId, out int fixedLevel))
		{
			return fixedLevel;
		}
		if (mapId == 100004145 || mapId == 100004144 || mapId == 100004141 || mapId == 100004140)
		{
			if (Config.g_ChosenDungeonLevel < 5)
			{
				return Config.g_ChosenDungeonLevel;
			}
			if (Global.g_roleInfo.Fram >= 13195 && Global.g_roleInfo.Fram < 16690)
			{
				return 1;
			}
			if (Global.g_roleInfo.Fram >= 16690 && Global.g_roleInfo.Fram < 35170)
			{
				return 2;
			}
			if (Global.g_roleInfo.Fram >= 35170 && Global.g_roleInfo.Fram < 42143)
			{
				return 3;
			}
			if (Global.g_roleInfo.Fram >= 42143)
			{
				return 4;
			}
		}
		if (mapId == 100002965)
		{
			if (Config.g_ChosenDungeonLevel < 5)
			{
				return Config.g_ChosenDungeonLevel;
			}
			if (Global.g_roleInfo.Fram >= 11905 && Global.g_roleInfo.Fram < 14331)
			{
				return 1;
			}
			if (Global.g_roleInfo.Fram >= 14331 && Global.g_roleInfo.Fram < 14860)
			{
				return 2;
			}
			if (Global.g_roleInfo.Fram >= 14860 && Global.g_roleInfo.Fram < 15632)
			{
				return 3;
			}
			if (Global.g_roleInfo.Fram >= 15632)
			{
				return 4;
			}
		}
		// 表驱动主路径：直接从「普通地图目录」读这张图各难度档的名望门槛，按角色名望从高到低比。
		// 语义对齐样本 DailyTaskThread.cs:933-953 的 _3A0DB731（GetFromNormalMapDirectory 循环）。
		// 读不到（目录里没这张图 / 指针失效）才往下走原来的硬编码兜底，版更换图时不用再改代码。
		int fromTable = MatchingLevelFromTable(mapId);
		if (fromTable >= 0)
		{
			return fromTable;
		}
		switch (mapId)
		{
		case 100003297:
			return 2;
		case 100000522:
			if (Global.g_roleInfo.Fram >= 8306)
			{
				return 1;
			}
			break;
		}
		return 0;
	}

	/// <summary>
	/// 按「普通地图目录」里的名望门槛表算难度档。
	/// </summary>
	/// <param name="mapId">副本编号。</param>
	/// <returns>难度档 0-4；目录里读不到这张图返回 -1（交给硬编码兜底）。</returns>
	private static int MatchingLevelFromTable(int mapId)
	{
		// 通用兜底：L0/L1/L2 三档门槛完全相同且有效 → 该图无多难度可选，按 0 处理。
		int need0 = Data.GetMapEntryFarmRequirement(mapId, 0);
		int need1 = Data.GetMapEntryFarmRequirement(mapId, 1);
		int need2 = Data.GetMapEntryFarmRequirement(mapId, 2);
		if (IsSameThreeTierThreshold(need0, need1, need2))
		{
			return 0;
		}
		for (int level = 4; level >= 0; level--)
		{
			int need = Data.GetMapEntryFarmRequirement(mapId, level);
			if (need > 0 && need != int.MaxValue && Global.g_roleInfo.Fram >= need)
			{
				return level;
			}
		}
		return -1;
	}

	/// <summary>三档门槛相同且有效（排除缺失值 0 / int.MaxValue）。</summary>
	private static bool IsSameThreeTierThreshold(int need0, int need1, int need2)
	{
		return need0 > 0 && need0 != int.MaxValue && need1 == need0 && need2 == need0;
	}

	/// <summary>
	/// 固定难度特判：样本 WeChat6.16 DailyTaskThread.cs:933-953 _3A0DB731 对四张深渊图恒返回 0；
	/// 100005067 同为 100005xxx 族，但 W22 活体实测选图状态恒为 level=1（不能按三档同值兜底成 0）。
	/// W42：100005064（千海天）W41 现场日志选图界面 level=0，表驱动 MatchingLevel=4 会多按 Right 调难度 → 固定 0。
	/// </summary>
	private static bool TryGetFixedMatchingLevel(int mapId, out int level)
	{
		switch (mapId)
		{
		case 100005014:
		case 100005062:
		case 100005063:
		case 100005064:
		case 100005065:
			level = 0;
			return true;
		case 100005067:
			level = 1;
			return true;
		default:
			level = 0;
			return false;
		}
	}

	/// <summary>
	/// 装备处理。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void EquipmentHandle(int select, CancellationToken token)
	{
		if (select == 0)
		{
			return;
		}
		if (Data.GetBigTownArea() != 38)
		{
			General.ReturnToSelia(token);
		}
		if (select == 1)
		{
			Global.g_Decompositioncompleted = true;
		}
		if (select == 2)
		{
			Global.g_Salecompleted = true;
		}
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		General.TurnOffZero(token);
		if (!Global.g_Decompositioncompleted && Global.g_roleInfo.Level > 111)
		{
			if (Data.IsOpenWindows(Address.菜单ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape, 600);
			}
			// 原来是「窗口没开就一直按 ]」的无上限 while，窗口被动画卡住就会永久死等；
			// 改用 WindowFlow 的 5 次重试模板（D4）。开不出来就整段系统分解跳过——
			// 绝不能带着关闭态的窗口去点装备/按 Space，那会变成乱点。
			bool windowOpened = WindowFlow.OpenByKey(() => Data.IsOpenWindows(Address.商店出售窗口ID),
				Keys.OemCloseBrackets, "分解窗口", intervalMs: 500);
			if (windowOpened)
			{
				General.TurnOffZero(token);
				Thread.Sleep(500);
				SimulatedKeyMouse.MouseClick(Global.g_roleInfo.Equipment);
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
				SimulatedKeyMouse.KeyPress(Keys.Space, 3500);
				Log.ToMainSuccess("👤 装备处理:分解完成!");
				Global.g_Decompositioncompleted = true;
				SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
				SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
			}
			else
			{
				ActionLog.Step("装备处理", "系统分解窗口", "连续 5 次未打开，跳过系统分解");
			}
		}
		// 副职业（分解师）专业分解：与上面的系统分解串行。开关默认关闭，见 HandleBt.Disassemble.cs。
		SubJobDisassemble(token);
		if (!Global.g_Salecompleted)
		{
			int num = 0;
			while (true)
			{
				if (num < 5 && !Data.IsOpenWindows(Address.商店ID) && !token.IsCancellationRequested)
				{
					SimulatedKeyMouse.MouseClick(GameCoor.出售_赛利亚商店, MouseButton.Left, 30, 500);
					SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.出售_赛利亚商店.X + 60, GameCoor.出售_赛利亚商店.Y + 53), MouseButton.Left, 30, 500);
					if (num == 4 && !Data.IsOpenWindows(Address.商店ID))
					{
						Log.ToMainError("尝试五次打开赛利亚失败，进行下步操作！");
						break;
					}
					num++;
					continue;
				}
				SimulatedKeyMouse.KeyPress(Keys.A);
				int num2 = 0;
				long num3 = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
				for (int i = 0; i < 56; i++)
				{
					if (token.IsCancellationRequested)
					{
						break;
					}
					long num4 = drv.ReadInt64(drv.ReadInt64(num3 + i * 8) - 64);
					if (num4 != 0L)
					{
						int num5 = drv.ReadInt(num4 + Address.物品名称);
						int num6 = drv.ReadInt(num4 + Address.装备品级);
						int num7 = drv.ReadInt(num4 + Address.装备名望);
						int num8 = drv.ReadInt(num4 + Address.强化偏移);
						// 出售口径 1:1 对齐样本 DailyTaskThread.cs:1036-1040：
						//   num5 != 0 && 名望 <= 1000 && 品级 <= 2 && 强化等级 <= 9
						// 品级 <= 2 只卖普通/高级/稀有（神器 3 及以上保留）；强化维度原先缺失，
						// 会把 +10 以上的紫装按白装卖掉，这里按样本补回。
						if (num5 != 0 && num7 <= 1000 && num6 <= 2 && num8 <= 9)
						{
							SimulatedKeyMouse.MouseClick(new CoordinateType(Global.g_roleInfo.Knapsack.X + i % 8 * 30, Global.g_roleInfo.Knapsack.Y + i / 8 * 30));
							num2++;
						}
					}
				}
				if (num2 > 0)
				{
					SimulatedKeyMouse.MouseClick(GameCoor.出售_出售按钮, MouseButton.Left, 30, 1000);
					SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.出售_出售按钮.X - 30, GameCoor.出售_出售按钮.Y), MouseButton.Left, 30, 1000);
					Log.ToMainSuccess("👤 装备处理:出售完成!");
				}
				else
				{
					Log.ToMainSuccess("👤 装备处理:没有要出售的物品!");
				}
				Global.g_Salecompleted = true;
				SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
				SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
				break;
			}
		}
		if (Data.IsOpenWindows(Address.商店ID) || Data.IsOpenWindows(Address.商店出售窗口ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
	}

	/// <summary>
	/// 是否Sufficient。
	/// </summary>
	/// <param name="mapid">副本编号。</param>
	public static bool IsSufficient(int mapid)
	{
		switch (mapid)
		{
		case 100005014:
			if (Data.MaterialToTraversalBackpack("深渊入场") < 49)
			{
				return Data.MaterialToTraversalBackpack("最终调律者入场券") > 0;
			}
			return true;
		case 100005063:
			return Data.MaterialToTraversalBackpack("破旧的巡礼之证") > 0;
		case 100003297:
			return Data.MaterialToTraversalBackpack("金绿柱石") >= 30;
		case 100004139:
			return Data.MaterialToTraversalBackpack("妖气具现之形") > 0;
		default:
			return true;
		}
	}

	/// <summary>
	/// Match地图。
	/// </summary>
	/// <param name="mapid">副本编号。</param>
	private static int MatchMap(int mapid)
	{
		return mapid switch
		{
			100004145 => 100004468, 
			100004144 => 100004467, 
			100004143 => 100004466, 
			100004142 => 100004465, 
			100004141 => 100004464, 
			100004140 => 100004463, 
			_ => mapid, 
		};
	}

	/// <summary>6.16 <c>_01AE8E8D</c>：是否满足进 100005065 每日副本。</summary>
	private static bool CanSelectOnedayDungeon(CancellationToken token)
	{
		if (token.IsCancellationRequested)
		{
			return false;
		}
		int farm = Data.GetRoleFarm();
		if (farm > Config.g_OnedayFarmMax || farm < Config.g_OnedayFarmMin)
		{
			return false;
		}
		if (Data.GetChangwanBindItemCount() >= 20)
		{
			return false;
		}
		(int number, int mapCode) binding = Data.GetOnedayDungeonBinding();
		if (binding.mapCode != 100005065)
		{
			return false;
		}
		return binding.number < 2;
	}

	/// <summary>
	/// W32 遗留：深渊：调律之边界（100005067，选图实测难度 level=1）编号。
	/// W40 起搬砖目标固定回 100005014（终末之启示），SetMap 不再返回此值；
	/// 其它文件里针对 100005067 的特判（Town/Room/General 等）保留，仅在目标被显式设为 100005067 时才生效。
	/// 周本蔚蓝号 <see cref="WeeklyBlueMapId"/>（100004131）走 HandleBt.Weekly，与这里无关。
	/// </summary>
	public const int AbyssBorderMapId = 100005067;

	/// <summary>6.16 <c>_4407C71E</c>：115 级搬砖选图。</summary>
	private static int SetMap(CancellationToken token)
	{
		if (token.IsCancellationRequested)
		{
			return -1;
		}
		if (Global.g_roleInfo.Level >= 115)
		{
			if (Config.g_OnedayDungeon && CanSelectOnedayDungeon(token))
			{
				return 100005065;
			}
			if (Config.g_FirstTierAbyss && Global.g_roleInfo.Fram >= 13632 && IsSufficient(100005014))
			{
				// W40：按用户最新指示不做调律之边界（100005067）的入场材料/砝码/智能回落逻辑，搬砖目标固定回终末之启示 100005014
				// （IsSufficient(100005014)：深渊入场≥49 或 最终调律者入场券>0；当前角色终末之启示 56≥49 已满足）。
				ActionLog.Step("选图", "搬砖目标", "目标=100005014 终末之启示（一阶深渊固定目标）");
				return 100005014;
			}
			// 深渊材料不足：按用户设置改打千海天，不要把角色退回去切号/停线程。
			if (Config.g_QianHai)
			{
				ActionLog.Step("选图", "缺深渊材料", "改打千海天 100005064");
				return 100005064;
			}
			if (Config.g_Radiance && Global.g_roleInfo.Fram >= 33249 && IsSufficient(100005063))
			{
				return 100005063;
			}
			if (Config.g_Life && Global.g_roleInfo.Fram >= Data.GetMapEntryFarmRequirement(100005062))
			{
				return 100005062;
			}
			if (Config.g_SmartWhiteMapWeiyang)
			{
				return -2;
			}
		}
		Log.ToMainError("角色等级不满足设置地图等级！即将进行剧情任务！", send: true);
		Global.g_ThreadID = -1;
		return -1;
	}

	/// <summary>
	/// 白云。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Baiyun(CancellationToken token)
	{
		int bigTownArea = Data.GetBigTownArea();
		int smallTownArea = Data.GetSmallTownArea();
		if (bigTownArea != 216 || (bigTownArea == 216 && smallTownArea == 0))
		{
			TeleportToTheDesignatedArea(100004193, token);
			return;
		}
		switch (smallTownArea)
		{
		case 1:
		{
			if (Data.GetSmallTownArea() == 2)
			{
				isLog = false;
				SimulatedKeyMouse.KeyUp(Keys.Up);
				break;
			}
			if (!isLog)
			{
				Log.ToMainSuccess("👤 白云溪谷，创建队伍！");
				isLog = true;
			}
			if (Data.IsOpenWindows(Address.任务窗口ID) || Data.IsOpenWindows(Address.传送阵ID) || Data.IsOpenWindows(Address.畅玩窗口ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			Thread.Sleep(200);
			RoleRunning.move(GameCoor.移动_周本创建中转, Fault.Town, token);
			Thread.Sleep(200);
			SimulatedKeyMouse.KeyDown(Keys.Up);
			DateTime now = DateTime.Now;
			while (Data.GetSmallTownArea() == 1 && !token.IsCancellationRequested)
			{
				if (DateTime.Now.Subtract(now).TotalSeconds > 8.0)
				{
					Log.ToMainError("进入 白云溪谷 副本8秒超时，可能疲劳不足了，执行下一步！");
					DarisEnter = true;
					break;
				}
				if (Data.GetSmallTownArea() == 2)
				{
					isLog = false;
					SimulatedKeyMouse.KeyUp(Keys.Up);
					Thread.Sleep(500);
					break;
				}
				if (Data.IsOpenWindows(Address.创建队伍窗口))
				{
					SimulatedKeyMouse.KeyUp(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Space, 200);
					if (Data.IsOpenWindows(Address.创建队伍窗口))
					{
						SimulatedKeyMouse.MouseClick(GameCoor.点击_周本队伍创建, MouseButton.Left, 30, 800);
					}
				}
				Thread.Sleep(500);
				if (Data.IsOpenWindows(Address.队伍名称窗口))
				{
					SimulatedKeyMouse.KeyUp(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Space, 200);
					if (Data.IsOpenWindows(Address.队伍名称窗口))
					{
						SimulatedKeyMouse.MouseClick(GameCoor.点击_周本队伍名称, MouseButton.Left, 30, 800);
					}
					break;
				}
			}
			SimulatedKeyMouse.ReleaseAllKeys();
			break;
		}
		case 2:
			Log.ToMainSuccess("⚔️ 白云溪谷，进入副本！");
			RoleRunning.move(GameCoor.移动_周本进入副本_白云, Fault.Town, token);
			Thread.Sleep(1000);
			SimulatedKeyMouse.KeyPress(Keys.Space);
			SimulatedKeyMouse.MouseClick(GameCoor.点击_周本进入副本, MouseButton.Left, 30, 6500);
			break;
		}
	}

	/// <summary>
	/// 达利斯。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Daris(CancellationToken token)
	{
		int bigTownArea = Data.GetBigTownArea();
		int smallTownArea = Data.GetSmallTownArea();
		if (bigTownArea != 217 || (bigTownArea == 217 && smallTownArea == 0))
		{
			TeleportToTheDesignatedArea(100004194, token);
			return;
		}
		switch (smallTownArea)
		{
		case 1:
		{
			if (Data.GetSmallTownArea() == 2)
			{
				isLog = false;
				SimulatedKeyMouse.KeyUp(Keys.Up);
				break;
			}
			if (!isLog)
			{
				Log.ToMainSuccess("👤 索力达里斯，创建队伍！");
				isLog = true;
			}
			if (Data.IsOpenWindows(Address.任务窗口ID) || Data.IsOpenWindows(Address.传送阵ID) || Data.IsOpenWindows(Address.畅玩窗口ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			Thread.Sleep(200);
			RoleRunning.move(GameCoor.移动_周本创建中转, Fault.Town, token);
			Thread.Sleep(200);
			SimulatedKeyMouse.KeyDown(Keys.Up);
			DateTime now = DateTime.Now;
			while (Data.GetSmallTownArea() == 1 && !token.IsCancellationRequested)
			{
				if (DateTime.Now.Subtract(now).TotalSeconds > 8.0)
				{
					Log.ToMainError("进入 索力达里斯 副本8秒超时，可能疲劳不足了，执行下一步！");
					DarisEnter = true;
					break;
				}
				if (Data.GetSmallTownArea() == 2)
				{
					isLog = false;
					SimulatedKeyMouse.KeyUp(Keys.Up);
					Thread.Sleep(500);
					break;
				}
				if (Data.IsOpenWindows(Address.创建队伍窗口))
				{
					SimulatedKeyMouse.KeyUp(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Space, 300);
					if (Data.IsOpenWindows(Address.创建队伍窗口))
					{
						SimulatedKeyMouse.MouseClick(GameCoor.点击_周本队伍创建, MouseButton.Left, 30, 800);
					}
				}
				Thread.Sleep(500);
				if (Data.IsOpenWindows(Address.队伍名称窗口))
				{
					SimulatedKeyMouse.KeyUp(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Space, 300);
					if (Data.IsOpenWindows(Address.队伍名称窗口))
					{
						SimulatedKeyMouse.MouseClick(GameCoor.点击_周本队伍名称, MouseButton.Left, 30, 800);
					}
					break;
				}
			}
			SimulatedKeyMouse.ReleaseAllKeys();
			break;
		}
		case 2:
			Log.ToMainSuccess("⚔️ 索力达里斯，进入副本！");
			RoleRunning.move(GameCoor.移动_周本进入副本_达里斯, Fault.Town, token);
			Thread.Sleep(800);
			SimulatedKeyMouse.KeyPress(Keys.Space);
			SimulatedKeyMouse.MouseClick(GameCoor.点击_周本进入副本, MouseButton.Left, 30, 6500);
			break;
		}
	}

	/// <summary>
	/// Week城镇。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void WeekTown(CancellationToken token)
	{
		if (!Config.g_BaiyunEnabled)
		{
			BaiyunEnter = true;
		}
		if (!Config.g_DlsEnabled)
		{
			DarisEnter = true;
		}
		if (BaiyunEnter && DarisEnter)
		{
			return;
		}
		// 疲劳门槛：样本进周本前先看剩余疲劳，<30 直接跳过（周本单局消耗大，不够就是白跑一趟）。
		// 对齐 DailyTaskThread.cs:1508-1515。
		int weeklyFatigue = Data.GetCurrentPL();
		if (weeklyFatigue < 30)
		{
			Log.ToMainError($"当前角色剩余{weeklyFatigue}疲劳，不足以处理周本，跳过！");
			BaiyunEnter = true;
			DarisEnter = true;
			return;
		}
		if (!Global.g_roleInfo.Baiyun && !Global.g_roleInfo.Dls)
		{
			Log.ToMainError("当前角色名望不符合设置的周本名望要求，不执行周本！");
			BaiyunEnter = true;
			DarisEnter = true;
		}
		else if (Data.GetCurrentRoleLocation() > 20)
		{
			Log.ToMainError("当前角色位置大于20个角色，不执行周本！");
			BaiyunEnter = true;
			DarisEnter = true;
		}
		else if (Data.GetExecutionNum(100004193, token) && Global.g_roleInfo.Baiyun && !BaiyunEnter)
		{
			if (!Data.GetRewardNum(100004193, token))
			{
				BaiyunEnter = true;
				Log.ToMainError("当前角色已领取白云周本奖励，不执行白云！");
			}
			else
			{
				Baiyun(token);
			}
		}
		else if (Data.GetExecutionNum(100004194, token) && Global.g_roleInfo.Dls && !DarisEnter)
		{
			if (!Data.GetRewardNum(100004194, token))
			{
				DarisEnter = true;
				Log.ToMainError("当前角色已领取达里斯周本奖励，不执行达里斯！");
			}
			else
			{
				Daris(token);
			}
		}
		else
		{
			Log.ToMainError("无法执行周本，名望不足或者没次数！");
			BaiyunEnter = true;
			DarisEnter = true;
		}
	}
}
