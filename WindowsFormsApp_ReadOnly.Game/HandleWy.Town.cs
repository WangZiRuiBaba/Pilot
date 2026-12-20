using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Game.RoundTable;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 选角、城镇、换票、材料兑换和分解。
/// </summary>
internal partial class HandleWy
{

	/// <summary>
	/// 在选角界面切换到下一个要刷的角色。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void SwitchRole(CancellationToken token)
	{
		if (Data.GetGameStatus() != 0)
		{
			return;
		}
		Thread.Sleep(500);
		Global.g_Decompositioncompleted = false;
		Global.g_DragonRobeFlag = false;
		Global.g_PenetrateFlag = false;
		Global.g_isYurong = false;
		Global.g_isBixie = false;
		Global.g_isMail = false;
		Global.g_isSwitchSuccessful = false;
		Global.g_isCleared = false;
		Global.g_isPolished = false;
		Global.g_switchCharacter = false;
		Global.g_ThreadID = -1;
		if (Global.g_CompletedAccountQuest && !token.IsCancellationRequested)
		{
			for (int i = 0; i < 10; i++)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.Up, 500);
			}
		}
		General.ConfirmRoleSwitchOnSelectScreen(token);
		SimulatedKeyMouse.MouseMove(GameCoor.点击_每日进入副本);
	}

	/// <summary>
	/// 搬砖在城镇里的一轮处理：关弹窗、选图、疲劳不足则回赛利亚并换角色。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void TownHandle(CancellationToken token)
	{
		// 每轮回城镇都重新允许上报票池：背包可能在这一轮里变了（领票、分解、上架）
		TicketPoolBridge.ResetPublishCache();
		if (!Data.IsTown())
		{
			return;
		}
		General.TurnOffZero(token);
		// W47：统一走 General.ResetRunStateForNewRun（清首房标记 + 角色/房间/整局计时清零）；
		// 只在首房标记残留时调用，避免每轮城镇处理都重置计时。
		if (Global.g_IsFirstRoom)
		{
			General.ResetRunStateForNewRun("回到城镇（上一局首房标记残留）");
		}
		int bigTownArea = Data.GetBigTownArea();
		switch (bigTownArea)
		{
		case 0:
			General.ReselectRole(token);
			break;
		default:
			Log.ToMainError("当前角色不在未央频道, 执行其他线程！", send: true);
			Global.g_ThreadID = -1;
			break;
		case 126:
		{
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
			Global.g_ThreadID = General.GetThreadID();
			if (Global.g_ThreadID != 2)
			{
				break;
			}
			General.threadcont = 0;
			Global.g_roleInfo = Data.GetRoleInfo();
			int currentPL = Data.GetCurrentPL();
			int currentRoleLocation = Data.GetCurrentRoleLocation();
			int smallTownArea = Data.GetSmallTownArea();
			if (currentRoleLocation == 1 && currentPL > Config.g_Fatigue)
			{
				Global.g_CompletedAccountQuest = false;
			}
			if (currentPL <= Config.g_Fatigue || Global.g_switchCharacter)
			{
				if (currentRoleLocation == 1 && Config.g_RefreshTime > 0 && Global.g_CompletedAccountQuest && smallTownArea == 0)
				{
					Log.ToMainSuccess($"🔄 赛利亚房间等待{Config.g_RefreshTime}点重置疲劳继续刷图！", send: true);
					while (Global.g_CompletedAccountQuest && !token.IsCancellationRequested)
					{
						// 先判定再睡。样本（FatigueResetThread.cs:138-159）是「先睡满 5 分钟再判」，
						// 6:58 才刷完时会白等一轮；这里把判定提到睡眠之前，语义不变但不浪费一轮。
						// 判据同时对齐样本的 >=（原来是 >，6 点整不成立，实际要等到 7 点）。
						if (DateTime.Now.Hour >= Config.g_RefreshTime && Data.GetCurrentPL() > 0)
						{
							Log.ToMainSuccess("🎮 疲劳已满，继续开刷！", send: true);
							Global.g_CompletedAccountQuest = false;
							return;
						}
						for (int i = 0; i < 600; i++)
						{
							if (token.IsCancellationRequested)
							{
								break;
							}
							Global.g_WorkThread = true;
							Thread.Sleep(500);
						}
					}
				}
				int smallTownArea2 = Data.GetSmallTownArea();
				if (smallTownArea2 != 1 && !token.IsCancellationRequested)
				{
					MoveToHaiyin(smallTownArea2, token);
				}
				Thread.Sleep(1000);
				if (!token.IsCancellationRequested)
				{
					RoleRunning.move(GameCoor.移动_怀隐处理材料, Fault.Town, token);
				}
				General.CloseAllWindows(token);
				if (!token.IsCancellationRequested)
				{
					Decomposition(on: true, token);
				}
				if (Config.g_MaterialStorageEnabled || Config.g_WashTicketEnabled || Config.g_FullMonsterEnabled || Config.g_MailGetTicket || Config.g_ListEnabled || Config.g_ExchangeSoulForTicket)
				{
					if (Config.g_WashTicketEnabled || Config.g_FullMonsterEnabled)
					{
						smallTownArea2 = Data.GetSmallTownArea();
						if (smallTownArea2 != 1 && !token.IsCancellationRequested)
						{
							MoveToHaiyin(smallTownArea2, token);
						}
						Thread.Sleep(1000);
						if (!token.IsCancellationRequested)
						{
							RoleRunning.move(GameCoor.移动_怀隐处理材料, Fault.Town, token);
						}
						General.CloseAllWindows(token);
						if (!token.IsCancellationRequested)
						{
							if (OpenWindows(token, Address.融合司南界面ID, Decomposition: false))
							{
								Thread.Sleep(1000);
								if (!token.IsCancellationRequested)
								{
									ShuffleCards(Config.g_WashTicketEnabled, token);
								}
								Thread.Sleep(1000);
								if (!token.IsCancellationRequested)
								{
									SoStrange(Config.g_FullMonsterEnabled, token);
								}
							}
							else
							{
								Log.ToMainError("尝试五次打开窗口失败,跳过!");
							}
						}
					}
					if (!token.IsCancellationRequested)
					{
						General.CloseAllWindows(token);
					}
					if (Config.g_ExchangeSoulForTicket)
					{
						YunKeTicketExchange(token);
					}
					if (!token.IsCancellationRequested)
					{
						General.CloseAllWindows(token);
					}
					if (Config.g_MaterialStorageEnabled || Config.g_ListEnabled || Config.g_MailGetTicket)
					{
						if (!token.IsCancellationRequested)
						{
							ReturnToSelia(token);
						}
						Thread.Sleep(500);
						if (!token.IsCancellationRequested)
						{
							General.WarehouseStorage(Config.g_MaterialStorageEnabled, token);
						}
						Thread.Sleep(500);
						if (!token.IsCancellationRequested)
						{
							HandleEquipment(token);
						}
						if (!token.IsCancellationRequested)
						{
							AuctionHouse(Config.g_ListEnabled, token);
						}
						if (!token.IsCancellationRequested)
						{
							GetMailbox(token);
						}
					}
				}
				(int, int) roseInfo = Data.GetRoseInfo(5);
				if (currentRoleLocation == Global.g_RoleTotal || currentRoleLocation >= Config.g_CharacterCount || roseInfo.Item1 == 2680313)
				{
					if (Config.g_RefreshTime != -1)
					{
						Global.g_CompletedAccountQuest = true;
					}
					else
					{
						Log.ToMainError("已完成全部刷图任务，结束线程！", send: true);
						Log.StopAllThreads();
					}
				}
				Thread.Sleep(500);
				if (!token.IsCancellationRequested)
				{
					General.SelectRole(token, bigTownArea);
				}
				break;
			}
			General.SwitchRolesForPrint();
			Global.g_roleInfo = Data.GetRoleInfo();
			if (smallTownArea == 0)
			{
				Thread.Sleep(1000);
				if (Config.g_DecomposePercentage == 0)
				{
					Global.g_Decompositioncompleted = true;
				}
				if (!token.IsCancellationRequested)
				{
					MoveToHaiyin(smallTownArea, token);
				}
			}
			else if (smallTownArea == 1)
			{
				while ((Data.IsOpenWindows(Address.菜单ID) || Data.IsOpenWindows(Address.商店出售窗口ID)) && !token.IsCancellationRequested)
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape, 120);
				}
				RoleRunning.move(GameCoor.移动_怀隐处理材料, Fault.Town, token);
				SimulatedKeyMouse.ReleaseAllKeys();
				if (!Global.g_Decompositioncompleted && !token.IsCancellationRequested)
				{
					Decomposition(!Global.g_Decompositioncompleted, token);
					break;
				}
				while (Data.GetSmallTownArea() == 1 && !token.IsCancellationRequested)
				{
					RoleRunning.Down(Keys.Right);
				}
				SimulatedKeyMouse.ReleaseAllKeys();
			}
			else
			{
				if (smallTownArea != 2)
				{
					break;
				}
				while ((Data.IsOpenWindows(Address.菜单ID) || Data.IsOpenWindows(Address.商店出售窗口ID) || Data.IsOpenWindows(Address.商店分解窗口ID)) && !token.IsCancellationRequested)
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
				}
				if (Config.g_WearYurong)
				{
					WearYurong();
				}
				if (!Global.g_Decompositioncompleted)
				{
					if (!token.IsCancellationRequested)
					{
						MoveToHaiyin(smallTownArea, token);
					}
					break;
				}
				if (Config.g_RoundTableEnabled)
				{
					if (Data.GetTeamNumberOfPeople() != Config.g_TeamMemberCount)
					{
						Log.ToMainError("队伍人数与设置不符，等待组队中....");
					}
					while (!token.IsCancellationRequested)
					{
						Thread.Sleep(1000);
						if (Data.GetGameStatus() == 3)
						{
							return;
						}
						if (Config.g_IsCaptain && Data.GetTeamNumberOfPeople() == Config.g_TeamMemberCount)
						{
							// 队长开票前先把背包票上报给中继，队员才有票可领
							TicketPoolBridge.PublishPoolIfLeader();
							break;
						}
					}
				}
				if (Data.IsOpenWindows(Address.打开未央偏移))
				{
					SimulatedKeyMouse.ReleaseAllKeys();
					(int, int, int) tuple = Ticket();
					if (tuple.Item1 > -1)
					{
						Global.g_isMapCleared = SetRoute(tuple.Item2, tuple.Item3);
						BallotIsIncluded(tuple.Item1, token);
						break;
					}
					if ((Config.g_ExchangeSoulForTicket || Config.g_ExchangeEssenceForTicket || Config.g_ExchangeCubeForTicket || Config.g_PriorityMailEnabled) && !Config.g_RoundTableEnabled)
					{
						TicketExchange(token);
						break;
					}
					if (!token.IsCancellationRequested)
					{
						General.CloseAllWindows(token);
					}
					if (!token.IsCancellationRequested)
					{
						ReturnToSelia(token);
					}
					Log.ToMainError("背包没有符合的票,未开启自动补票,停止自动!", send: true);
					Log.StopAllThreads();
				}
				else
				{
					if (!token.IsCancellationRequested)
					{
						RoleRunning.move(GameCoor.移动_云珂中转, Fault.Town, token);
					}
					if (!token.IsCancellationRequested)
					{
						RoleRunning.move(GameCoor.移动_云珂上票, Fault.Town, token);
					}
				}
			}
			break;
		}
		}
	}

	/// <summary>
	/// 把指定格子的司南放进未央入场位，并确认或按空格。
	/// </summary>
	/// <param name="index">从 0 开始的序号。</param>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	/// <param name="town">为真时要求还在城镇。</param>
	private static void BallotIsIncluded(int index, CancellationToken token, bool town = true)
	{
		for (int i = 0; i < 10; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (town)
			{
				if (Data.GetGameStatus() != 1)
				{
					break;
				}
			}
			else if (Data.GetGameStatus() != 3 || !Data.IsBOSSRoom())
			{
				break;
			}
			if (AddTicket())
			{
				SimulatedKeyMouse.MouseClick(GameCoor.系统_上票按钮, MouseButton.Left, 30, 100);
				if (Data.IsOpenWindows(Address.组队司南窗口))
				{
					SimulatedKeyMouse.MouseClick(GameCoor.系统_组队确认, MouseButton.Left, 30, 100);
				}
				else
				{
					SimulatedKeyMouse.KeyPress(Keys.Space, 100);
				}
			}
			else
			{
				SimulatedKeyMouse.MouseClick(new CoordinateType(573 + index % 10 * 30, 126 + index / 10 * 30), MouseButton.Right, 30, 100);
                SimulatedKeyMouse.MouseClick(GameCoor.系统_上票按钮, MouseButton.Left, 30, 100);
                if (Data.IsOpenWindows(Address.组队司南窗口))
                {
                    SimulatedKeyMouse.MouseClick(GameCoor.系统_组队确认, MouseButton.Left, 30, 100);
                }
                else
                {
                    SimulatedKeyMouse.KeyPress(Keys.Space, 100);
                }
            }
        }
	}

	/// <summary>
	/// 判断未央窗口里司南票是否已经放上。先读随风入场确认链，读不到再看融合偏移。
	/// </summary>
	private static bool AddTicket()
	{
		if (Data.IsWeiyangEntryConfirmed())
		{
			return true;
		}
		long num = Data.GetwindowPrt(Address.打开未央偏移);
		if (num > 0)
		{
			long num2 = drv.ReadInt64(num + Address.融合司南添加偏移_1);
			if (num2 > 0)
			{
				return drv.ReadInt(num2 + 184) == 1;
			}
		}
		return false;
	}

	/// <summary>
	/// 走云珂兑换司南票。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void YunKeTicketExchange(CancellationToken token)
	{
		if (Data.TraversalBackpack("稀有辟邪玉碎片", "副职业", 2) <= Config.g_ReservedFragments)
		{
			return;
		}
		if (Data.GetSmallTownArea() == 1)
		{
			while (Data.GetSmallTownArea() == 1 && !token.IsCancellationRequested)
			{
				RoleRunning.Down(Keys.Right);
			}
			SimulatedKeyMouse.ReleaseAllKeys();
		}
		Thread.Sleep(1000);
		if (Data.GetSmallTownArea() != 2)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (Data.IsOpenWindows(Address.商店出售窗口ID))
			{
				break;
			}
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Data.IsOpenWindows(Address.打开未央偏移) || Data.IsOpenWindows(Address.菜单ID) || Data.IsOpenWindows(Address.商店分解窗口ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			RoleRunning.move(GameCoor.移动_云珂换票, Fault.Town, token);
			Thread.Sleep(500);
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			SimulatedKeyMouse.KeyPress(Keys.Down, 500);
			SimulatedKeyMouse.KeyPress(Keys.Space, 500);
			if (!Data.IsOpenWindows(Address.商店出售窗口ID))
			{
				RoleRunning.move(new CoordinateType(GameCoor.移动_云珂换票.X + 100, GameCoor.移动_云珂换票.Y + 100), Fault.Town, token);
			}
			if (i == 4 && !Data.IsOpenWindows(Address.商店出售窗口ID))
			{
				Log.ToMainError("补票时尝试五次打开云珂商店失败,回到赛利亚房间！");
				return;
			}
		}
		Material_BXY(token);
	}

	/// <summary>
	/// 在城镇用材料兑换司南票。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void TicketExchange(CancellationToken token)
	{
		if (Global.g_isMail && Global.g_isYurong && Global.g_isBixie && !Global.g_isMaterialSufficient)
		{
			Log.ToMainError("设置的方式都换过票了,尝试切换角色继续换票！", send: true);
			Global.g_switchCharacter = true;
		}
		else
		{
			if (BackpackToBox("司南礼盒") || GetMailbox(token))
			{
				return;
			}
			for (int i = 0; i < 5; i++)
			{
				if (Data.IsOpenWindows(Address.商店出售窗口ID))
				{
					break;
				}
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (Data.IsOpenWindows(Address.打开未央偏移) || Data.IsOpenWindows(Address.菜单ID))
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape);
				}
				RoleRunning.move(GameCoor.移动_云珂换票, Fault.Town, token);
				Thread.Sleep(500);
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
				SimulatedKeyMouse.KeyPress(Keys.Down, 500);
				SimulatedKeyMouse.KeyPress(Keys.Space, 500);
				if (!Data.IsOpenWindows(Address.商店出售窗口ID))
				{
					RoleRunning.move(new CoordinateType(GameCoor.移动_云珂换票.X + 100, GameCoor.移动_云珂换票.Y + 100), Fault.Town, token);
				}
				if (i == 4 && !Data.IsOpenWindows(Address.商店出售窗口ID))
				{
					Log.ToMainError("补票时尝试五次打开云珂商店失败,切换角色！");
					General.SelectRole(token, 126);
					return;
				}
				while (!token.IsCancellationRequested && Data.IsOpenWindows(Address.商店出售窗口ID))
				{
					SimulatedKeyMouse.MouseClick(GameCoor.购买_取仓库材料, MouseButton.Left, 30, 1000);
					if (Data.IsOpenWindows(Address.方框提示偏移_2))
					{
						SimulatedKeyMouse.KeyPress(Keys.Return, 500);
						break;
					}
				}
			}
			if (!Material_YR(token) && !Material_WS(token))
			{
				Material_BX(token);
			}
		}
	}

	/// <summary>
	/// 材料_纵坐标R。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool Material_YR(CancellationToken token)
	{
		if (Config.g_ExchangeEssenceForTicket && !Global.g_isYurong)
		{
			int num = Data.TraversalBackpack("玉荣精华", "材料", 2);
			int num2 = Data.TraversalCoffers("玉荣精华");
			num += num2;
			if (num < 32)
			{
				Global.g_isYurong = true;
				Log.ToMainError("仓库以及背包玉荣精华不足32个，一个都换不了！", send: true);
				return false;
			}
			int num3 = num / 32;
			int num4 = GetSiNanGrid();
			if (num3 < num4)
			{
				num4 = num3;
			}
			SimulatedKeyMouse.MouseClick(GameCoor.换票_司南栏, MouseButton.Left, 30, 500, 2);
			SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
			Thread.Sleep(1000);
			SimulatedKeyMouse.MouseClick(GameCoor.换票_玉荣司南, MouseButton.Left, 30, 500);
			SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
			Thread.Sleep(500);
			SimulatedKeyMouse.Send(num4);
			Thread.Sleep(800);
			for (int i = 0; i < 4; i++)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (!Data.IsOpenWindows(Address.换票仓库提示框))
				{
					SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.换票_玉荣司南.X - 30, GameCoor.换票_玉荣司南.Y + 15), MouseButton.Left, 30, 500);
					continue;
				}
				SimulatedKeyMouse.MouseClick(GameCoor.购买_同意仓库材料, MouseButton.Left, 30, 800);
				SimulatedKeyMouse.MouseClick(GameCoor.购买_同意仓库确定, MouseButton.Left, 30, 1000);
				if (!Data.IsOpenWindows(Address.换票仓库提示框))
				{
					break;
				}
			}
			Log.ToMainSuccess($"🛒 使用玉荣精华兑换了 {num4} 个司南礼盒！");
			Global.g_isYurong = true;
			return BackpackToBox("司南礼盒");
		}
		Global.g_isYurong = true;
		return false;
	}

	/// <summary>
	/// 材料_WS。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool Material_WS(CancellationToken token)
	{
		if (Config.g_ExchangeCubeForTicket && Global.g_isMaterialSufficient)
		{
			int materialQuantity = Data.GetMaterialQuantity();
			if (materialQuantity <= 1300)
			{
				Log.ToMainError("无色数量不足1300！不再进行无色换票！");
				Global.g_isMaterialSufficient = false;
				return false;
			}
			int num = materialQuantity / 1300;
			int num2 = GetSiNanGrid();
			if (num < num2)
			{
				num2 = num;
			}
			SimulatedKeyMouse.MouseClick(GameCoor.换票_司南栏, MouseButton.Left, 30, 800, 2);
			SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
			Thread.Sleep(1000);
			SimulatedKeyMouse.MouseClick(GameCoor.换票_无色司南, MouseButton.Left, 30, 800);
			SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
			Thread.Sleep(800);
			SimulatedKeyMouse.Send(num2);
			Thread.Sleep(800);
			SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.换票_无色司南.X - 30, GameCoor.换票_无色司南.Y + 15), MouseButton.Left, 30, 800, 2);
			Log.ToMainSuccess($"🛒 使用无色兑换了 {num2} 个司南礼盒！");
			Thread.Sleep(1000);
			return BackpackToBox("司南礼盒");
		}
		Global.g_isMaterialSufficient = false;
		return false;
	}

	/// <summary>
	/// 材料_B横坐标。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool Material_BX(CancellationToken token)
	{
		if (Config.g_ExchangeSoulForTicket && !Global.g_isBixie)
		{
			int num;
			do
			{
				num = Data.TraversalBackpack("辟邪玉魂", "材料", 2);
				int num2 = Data.TraversalCoffers("辟邪玉魂");
				num += num2;
			}
			while (Material_BXY(token));
			if (num > 8)
			{
				int num3 = num / 8;
				int num4 = GetSiNanGrid();
				if (num3 < num4)
				{
					num4 = num3;
				}
				SimulatedKeyMouse.MouseClick(GameCoor.换票_司南栏, MouseButton.Left, 30, 500, 2);
				SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
				Thread.Sleep(1000);
				SimulatedKeyMouse.MouseClick(GameCoor.换票_辟邪司南, MouseButton.Left, 30, 500);
				SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
				Thread.Sleep(500);
				SimulatedKeyMouse.Send(num4);
				Thread.Sleep(500);
				for (int i = 0; i < 4; i++)
				{
					if (token.IsCancellationRequested)
					{
						break;
					}
					if (!Data.IsOpenWindows(Address.换票仓库提示框))
					{
						SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.换票_辟邪司南.X - 30, GameCoor.换票_辟邪司南.Y + 15), MouseButton.Left, 30, 500);
						continue;
					}
					SimulatedKeyMouse.MouseClick(GameCoor.购买_同意仓库材料, MouseButton.Left, 30, 800);
					SimulatedKeyMouse.MouseClick(GameCoor.购买_同意仓库确定, MouseButton.Left, 30, 1000);
					if (!Data.IsOpenWindows(Address.换票仓库提示框))
					{
						break;
					}
				}
				Log.ToMainSuccess($"🛒 使用辟邪玉精华兑换了 {num4} 个司南礼盒！");
				Global.g_isBixie = true;
				return BackpackToBox("司南礼盒");
			}
			Log.ToMainError("仓库以及背包辟邪玉魂不足8个，一个都换不了！", send: true);
			Global.g_isBixie = true;
			return false;
		}
		Global.g_isBixie = true;
		return false;
	}

	/// <summary>
	/// 材料_B横坐标纵坐标。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool Material_BXY(CancellationToken token)
	{
		if (Data.TraversalBackpack("稀有辟邪玉碎片", "副职业", 2) <= Config.g_ReservedFragments)
		{
			Log.ToMainError("稀有辟邪玉碎片小于等于用户设置的预留碎片数量！");
			return false;
		}
		for (int i = 0; i < 8; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			int num = Data.TraversalBackpack("稀有辟邪玉碎片", "副职业", 2);
			if (num <= Config.g_ReservedFragments)
			{
				break;
			}
			num -= Config.g_ReservedFragments;
			SimulatedKeyMouse.MouseClick(GameCoor.换票_玉魂栏, MouseButton.Left, 30, 800, 2);
			SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
			SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
			Thread.Sleep(1000);
			SimulatedKeyMouse.MouseClick(GameCoor.换票_辟邪礼盒, MouseButton.Left, 30, 800);
			SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
			Thread.Sleep(500);
			SimulatedKeyMouse.Send(num);
			Thread.Sleep(500);
			for (int j = 0; j < 6; j++)
			{
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (Data.TraversalBackpack("辟邪玉魂礼盒", "消耗品", 2) >= num)
				{
					break;
				}
				SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.换票_辟邪礼盒.X - 30, GameCoor.换票_辟邪礼盒.Y + 15), MouseButton.Left, 30, 500);
			}
			Log.ToMainSuccess($"🛒 使用稀有辟邪玉碎片兑换了 {num} 个辟邪玉魂礼盒！");
		}
		return BackpackToBox("辟邪玉魂礼盒");
	}

	/// <summary>
	/// Decomposition。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Decomposition(bool on, CancellationToken token)
	{
		if (!on)
		{
			return;
		}
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		if (!Decomposition_BXY() && !Decomposition_YR())
		{
			Global.g_Decompositioncompleted = true;
		}
		else if (OpenWindows(token, Address.商店分解窗口ID))
		{
			for (int i = 0; i < 5; i++)
			{
				if (!Decomposition_BXY())
				{
					break;
				}
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (!Data.IsOpenWindows(Address.商店分解窗口ID))
				{
					break;
				}
				SimulatedKeyMouse.MouseWheel(new CoordinateType(785, 400));
				Select_BXY(token);
			}
			SimulatedKeyMouse.MouseWheel(new CoordinateType(785, 400));
			for (int j = 0; j < 5; j++)
			{
				if (!Decomposition_YR())
				{
					break;
				}
				if (token.IsCancellationRequested)
				{
					break;
				}
				if (Data.GetSmallTownArea() != 1)
				{
					break;
				}
				if (!Data.IsOpenWindows(Address.商店分解窗口ID))
				{
					break;
				}
				SimulatedKeyMouse.MouseWheel(new CoordinateType(785, 400));
				Select_YR(token);
			}
			if (Data.IsOpenWindows(Address.商店分解窗口ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			Log.ToMainSuccess("👤 完成分解辟邪玉和玉荣操作！");
			Global.g_Decompositioncompleted = true;
		}
		else
		{
			Log.ToMainError("尝试五次打开分解窗口失败！跳过！");
		}
	}

	/// <summary>
	/// 角色时间输出。
	/// </summary>
	public static void RoleTimeOut()
	{
		CoordinateType currentRoomCoordinate = Data.GetCurrentRoomCoordinate();
		Global.g_RoleTime = DateTime.Now;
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
		}
		else if (!Global.g_MapName.Contains("试炼") && !Data.IsBOSSRoom() && !Data.IsSkilling())
		{
			if (currentRoomCoordinate.X != Global.g_LastRoom.X && currentRoomCoordinate.Y != Global.g_LastRoom.Y)
			{
				Global.g_LastRoom.X = currentRoomCoordinate.X;
				Global.g_LastRoom.Y = currentRoomCoordinate.Y;
			}
			else
			{
				SimulatedKeyMouse.KeyPress(Keys.Tab);
			}
		}
	}

	/// <summary>
	/// 移动到Haiyin。
	/// </summary>
	/// <param name="town">为真时要求还在城镇。</param>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void MoveToHaiyin(int town, CancellationToken token)
	{
		if (Data.IsOpenWindows(Address.打开未央偏移))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		switch (town)
		{
		case 0:
			RoleRunning.move(GameCoor.移动_赛丽亚初始, Fault.Town, token);
			RoleRunning.Down(Keys.Down);
			break;
		case 2:
			RoleRunning.move(GameCoor.移动_云珂中转, Fault.Town, token);
			RoleRunning.Down(Keys.Left);
			break;
		}
		DateTime now = DateTime.Now;
		while (DateTime.Now.Subtract(now).TotalSeconds < 4.0 && !token.IsCancellationRequested)
		{
			if (Data.GetSmallTownArea() != town)
			{
				SimulatedKeyMouse.ReleaseAllKeys();
				break;
			}
		}
	}
}
