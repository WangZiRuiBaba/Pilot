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
/// 司南筛选、分解、上架、装备和邮箱。
/// </summary>
internal partial class HandleWy
{
	/// <summary>
	/// 司南票。
	/// </summary>
	private static (int pos, int level, int type) Ticket()
	{
		List<SinanType> ticketInfo = GetTicketInfo();
		if (ticketInfo.Count == 0)
		{
			return (pos: -1, level: -1, type: -1);
		}
		SinanType sinanType = default(SinanType);
		int index = new Random().Next(ticketInfo.Count);

		// 圆桌队员：中继分了票面就按票面挑，优先级高于「全部/最小/最大/随机」
		int granted = TicketPoolBridge.GrantedTicketForPick();
		if (granted > 0)
		{
			TeamProbe.WarnIfSoloWithGrant(granted);
			int matched = MatchGrantedTicket(ticketInfo, granted);
			if (matched >= 0)
			{
				sinanType = ticketInfo[matched];
				return (pos: sinanType.Pos, level: sinanType.Level, type: sinanType.Type);
			}
		}

		if (Config.g_SpecialType == 0)
		{
			sinanType = ticketInfo.First();
		}
		else if (Config.g_SpecialType == 1)
		{
			sinanType = ticketInfo.OrderBy((SinanType p) => p.Level).First();
		}
		else if (Config.g_SpecialType == 2)
		{
			sinanType = ticketInfo.OrderByDescending((SinanType p) => p.Level).First();
		}
		else if (Config.g_SpecialType == 3)
		{
			sinanType = ticketInfo[index];
		}
		return (pos: sinanType.Pos, level: sinanType.Level, type: sinanType.Type);
	}

	/// <summary>
	/// 按圆桌分到的票面挑一张票：优先完全相等，其次票面最接近（差值相同取靠前的）。
	/// 纯函数，不读内存，便于自测。
	/// </summary>
	internal static int MatchGrantedTicket(List<SinanType> tickets, int granted)
	{
		if (tickets == null || tickets.Count == 0)
		{
			return -1;
		}
		int best = -1;
		int bestGap = int.MaxValue;
		for (int i = 0; i < tickets.Count; i++)
		{
			int gap = Math.Abs(tickets[i].Level - granted);
			if (gap < bestGap)
			{
				bestGap = gap;
				best = i;
				if (gap == 0)
				{
					break;
				}
			}
		}
		return best;
	}

	/// <summary>
	/// 获取司南票信息rmation。
	/// </summary>
	private static (int Pos, long Ptr, string Name) GetTicketInformation()
	{
		long num = drv.ReadInt64(Address.司南背包);
		if (num > 0)
		{
			long num2 = drv.ReadInt64(num + Address.背包指针);
			for (int i = 0; i < 100; i++)
			{
				long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
				if (num3 == 0L || SameType.Contains(num3) || drv.ReadInt(num3 + Address.物品交易类型) != 0)
				{
					continue;
				}
				int num4 = (int)drv.ReadInt64(drv.ReadInt64(num3 + Address.司南类型_1) + Address.司南类型_2);
				string text = drv.ReadString(num3 + Address.物品名称, 56);
				int num5 = int.Parse(text.Split('阶')[0]);
				if ((Config.g_NoListEntryTicket && IsEntry(num3)) || (Config.g_NoListFullMonsterTicket && 是否已满怪(num3, num5)))
				{
					continue;
				}
				if (num4 == 0 && Config.g_SoloListingEnabled2)
				{
					if (num5 >= Config.g_SoloListingMin && num5 <= Config.g_SoloListingMax)
					{
						SameType.Add(num3);
						return (Pos: i, Ptr: num3, Name: text);
					}
				}
				else if (num4 == 2 && Config.g_TeamListingEnabled2 && num5 >= Config.g_TeamListingMin && num5 <= Config.g_TeamListingMax)
				{
					SameType.Add(num3);
					return (Pos: i, Ptr: num3, Name: text);
				}
			}
		}
		return (Pos: -1, Ptr: 0L, Name: "未知");
	}


	/// <summary>
	/// MeetConditionsDecomposition。
	/// </summary>
	private static bool MeetConditionsDecomposition(int ratio)
	{
		if (ratio == 0)
		{
			return true;
		}
		int num = 0;
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移) + 800;
		for (int i = 0; i < 99; i++)
		{
			long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
			if (drv.ReadInt(num3 + Address.玉荣力偏移) > 0)
			{
				num++;
			}
		}
		if (num >= 90)
		{
			Log.ToMainSuccess($"⚠️ 背包玉荣数量已达到{num}%！强制分解！");
			return false;
		}
		if (num >= ratio)
		{
			Log.ToMainSuccess($"⚠️ 背包玉荣数量已达到{num}%！根据用户设置进行分解！");
			return false;
		}
		return true;
	}

	/// <summary>
	/// 司南票Sorting。
	/// </summary>
	private static int TicketSorting()
	{
		List<SinanType> ticketInfo = GetTicketInfo();
		if (ticketInfo.Count == 0)
		{
			return -1;
		}
		if (Config.g_SpecialType == 0)
		{
			return ticketInfo.First().Pos;
		}
		if (Config.g_SpecialType == 1)
		{
			return ticketInfo.OrderBy((SinanType p) => p.Level).First().Pos;
		}
		if (Config.g_SpecialType == 2)
		{
			return ticketInfo.OrderByDescending((SinanType p) => p.Level).First().Pos;
		}
		if (Config.g_SpecialType == 3)
		{
			return ticketInfo[new Random().Next(ticketInfo.Count)].Pos;
		}
		return -1;
	}

	/// <summary>
	/// 只读：当前背包里符合筛票条件的司南票面等级列表（按发现顺序），供圆桌票池上报使用。
	/// 不改变任何背包状态，也不读窗口。
	/// </summary>
	internal static List<int> TicketLevels()
	{
		List<int> list = new List<int>();
		foreach (SinanType item in GetTicketInfo())
		{
			list.Add(item.Level);
		}
		return list;
	}

	/// <summary>
	/// 获取司南票信息。
	/// </summary>
	private static List<SinanType> GetTicketInfo()
	{
		int roleTicketLevel = GetRoleTicketLevel();
		List<SinanType> list = new List<SinanType>();
		long num = drv.ReadInt64(drv.ReadInt64(Address.司南背包) + Address.物品栏偏移);
		if (num > 0)
		{
			for (int i = 0; i < 100; i++)
			{
				long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
				if (num2 == 0L)
				{
					continue;
				}
				string text = drv.ReadString(num2 + Address.物品名称, 56);
				string text2 = text.Split('阶')[0];
				if (text2.Length <= 0)
				{
					continue;
				}
				int num3 = int.Parse(text2);
				if (num3 > roleTicketLevel)
				{
					continue;
				}
				int num4 = (int)drv.ReadInt64(drv.ReadInt64(num2 + Address.司南类型_1) + Address.司南类型_2);
				int num5 = drv.ReadInt(num2 + Address.物品交易类型);
				bool flag = text.Contains("试炼");
				bool flag2 = IsEntry_Ticket(num2);
				if (num4 == 1 && Config.g_SoloBrokenTicketEnabled && !Config.g_RoundTableEnabled)
				{
					if (Config.g_SoloTicketMax == 0 || num3 < Config.g_SoloTicketMin || num3 > Config.g_SoloTicketMax)
					{
						continue;
					}
				}
				else if (num4 == 0 && !Config.g_RoundTableEnabled)
				{
					if (flag)
					{
						if (Config.g_SoloTrialMax == 0 || num3 < Config.g_SoloTrialMin || num3 > Config.g_SoloTrialMax)
						{
							continue;
						}
					}
					else if (num5 == 0)
					{
						if (Config.g_SoloTradeMax == 0 || num3 < Config.g_SoloTradeMin || num3 > Config.g_SoloTradeMax)
						{
							continue;
						}
					}
					else if (Config.g_SoloTicketMax == 0 || num3 < Config.g_SoloTicketMin || num3 > Config.g_SoloTicketMax || (!flag2 && num3 >= Config.g_SoloEntryTicketAfterStage))
					{
						continue;
					}
				}
				else if (num4 == 2)
				{
					if (flag)
					{
						if (Config.g_TeamTrialMax == 0 || num3 < Config.g_TeamTrialMin || num3 > Config.g_TeamTrialMax)
						{
							continue;
						}
					}
					else if (num5 == 0)
					{
						if (Config.g_TeamTradeMax == 0 || num3 < Config.g_TeamTradeMin || num3 > Config.g_TeamTradeMax)
						{
							continue;
						}
					}
					else if (Config.g_TeamTicketMax == 0 || num3 < Config.g_TeamTicketMin || num3 > Config.g_TeamTicketMax)
					{
						continue;
					}
				}
				list.Add(new SinanType(text, num4, num3, num5, flag, flag2, i));
			}
		}
		return list;
	}

	/// <summary>
	/// 是否Entry_司南票。
	/// </summary>
	private static bool IsEntry_Ticket(long ptr)
	{
		byte[] array = drv.ReadBytes(ptr + Address.思南属性偏移, 8);
		List<byte> list = new List<byte>();
		if (Config.g_SoloEntrySelection == 0)
		{
			list.Add(175);
			list.Add(176);
		}
		else if (Config.g_SoloEntrySelection == 1)
		{
			list.Add(173);
			list.Add(174);
		}
		else if (Config.g_SoloEntrySelection == 2)
		{
			list.Add(177);
			list.Add(178);
		}
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (array[i].Equals(list[j]))
				{
					if (list[j] == 175 && Config.g_SoloEntrySelection == 0)
					{
						num += 25;
					}
					if (list[j] == 176 && Config.g_SoloEntrySelection == 0)
					{
						num += 50;
					}
					if (list[j] == 173 && Config.g_SoloEntrySelection == 1)
					{
						num += 25;
					}
					if (list[j] == 174 && Config.g_SoloEntrySelection == 1)
					{
						num += 50;
					}
					if (list[j] == 177 && Config.g_SoloEntrySelection == 2)
					{
						num += 25;
					}
					if (list[j] == 178 && Config.g_SoloEntrySelection == 2)
					{
						num += 50;
					}
				}
			}
			if (num >= Probability[Config.g_SoloDropRateSelection])
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 是否Entry。
	/// </summary>
	private static bool IsEntry(long ptr)
	{
		byte[] array = new byte[6] { 173, 174, 175, 176, 177, 178 };
		byte[] array2 = drv.ReadBytes(ptr + Address.思南属性偏移, 8);
		for (int i = 0; i < array2.Length; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				if (array2[i] == array[j])
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 获取角色司南票等级。
	/// </summary>
	private static int GetRoleTicketLevel()
	{
		long[] array = new long[18]
		{
			0L, 1L, 10L, 30L, 80L, 120L, 150L, 200L, 250L, 300L,
			400L, 500L, 600L, 650L, 700L, 750L, 800L, 900L
		};
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.角色玉荣力);
		if (num == 0L)
		{
			return 1;
		}
		if (num >= 900)
		{
			return 18;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] <= num && array[i + 1] >= num)
			{
				return i + 1;
			}
		}
		return 1;
	}

	/// <summary>
	/// B横坐标纵坐标Attribute。
	/// </summary>
	private static bool BXYAttribute(long ptr)
	{
		int[] entries = new int[4];
		for (int i = 0; i < 4; i++)
		{
			entries[i] = drv.ReadInt(ptr + Address.词条编号 + i);
		}
		return BXYEntrySets.Any((HashSet<int> entrySet) => entries.Any(entrySet.Contains));
	}

	/// <summary>
	/// Decomposition_纵坐标R。
	/// </summary>
	private static bool Decomposition_YR()
	{
		long num = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移) + 800;
		for (int i = 0; i < 99; i++)
		{
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			if (num2 == 0L)
			{
				continue;
			}
			int num3 = drv.ReadInt(num2 + Address.物品交易类型);
			if ((Config.g_DecomposeEssenceTradeType != 0 || num3 == 1) && (Config.g_DecomposeEssenceTradeType != 1 || num3 == 3))
			{
				int num4 = drv.ReadInt(num2 + Address.玉荣力偏移);
				if (Config.g_DecomposeMax > num4 && num4 > Config.g_DecomposeMin && drv.ReadInt(num2 + Address.装备品级) == 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// Decomposition_B横坐标纵坐标。
	/// </summary>
	private static bool Decomposition_BXY()
	{
		long num = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移);
		for (int i = 0; i < 99; i++)
		{
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			if (num2 <= 0)
			{
				continue;
			}
			int num3 = drv.ReadInt(num2 + Address.物品交易类型);
			if ((Config.g_DecomposeJadeTradeType == 0 && num3 != 1) || (Config.g_DecomposeJadeTradeType == 1 && num3 != 3))
			{
				continue;
			}
			int num4 = drv.ReadInt(num2 + Address.装备品级);
			if (num4 <= 3 && (num4 == 2 || Config.g_DecomposeJadeGrade != 0) && (num4 == 3 || Config.g_DecomposeJadeGrade != 1))
			{
				_ = Config.g_JadeEntryFilterEnabled;
				if (!Config.g_JadeEntryFilterEnabled || !BXYAttribute(num2))
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 选择_B横坐标纵坐标。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Select_BXY(CancellationToken token)
	{
		SimulatedKeyMouse.MouseClick(GameCoor.分解_辟邪玉栏);
		SimulatedKeyMouse.MouseClick(GameCoor.分解_辟邪玉栏);
		int num = 0;
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移);
		for (int i = 0; i < 99; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (i == 50)
			{
				SimulatedKeyMouse.MouseWheel(new CoordinateType(784, 399));
				SimulatedKeyMouse.MouseWheel(new CoordinateType(784, 399), MouseButton.WheelDown);
			}
			long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
			if (num3 == 0L)
			{
				continue;
			}
			int num4 = drv.ReadInt(num3 + Address.物品交易类型);
			if ((Config.g_DecomposeJadeTradeType == 0 && num4 != 1) || (Config.g_DecomposeJadeTradeType == 1 && num4 != 3))
			{
				continue;
			}
			int num5 = drv.ReadInt(num3 + Address.装备品级);
			if (num5 <= 2 && (num5 == 2 || Config.g_DecomposeJadeGrade != 0) && (num5 == 3 || Config.g_DecomposeJadeGrade != 1) && (!Config.g_JadeEntryFilterEnabled || !BXYAttribute(num3)))
			{
				num++;
				int num6 = i;
				if (i >= 50)
				{
					num6 = i - 50;
				}
				SimulatedKeyMouse.MouseClick(new CoordinateType(650 + num6 % 10 * 30, 385 + num6 / 10 * 30));
				if (num == 24)
				{
					break;
				}
			}
		}
		if (num == 0)
		{
			Log.ToMainError("没有符合条件的辟邪玉!");
			return;
		}
		SimulatedKeyMouse.MouseClick(Global.g_roleInfo.FJButton, MouseButton.Left, 30, 400);
		SimulatedKeyMouse.KeyPress(Keys.Space, 400);
		SimulatedKeyMouse.KeyPress(Keys.Space, 4000);
		Log.ToMainSuccess($"👤 本次分解了 {num} 个辟邪玉!");
	}

	/// <summary>
	/// 选择_纵坐标R。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void Select_YR(CancellationToken token)
	{
		SimulatedKeyMouse.MouseClick(GameCoor.分解_玉荣栏);
		SimulatedKeyMouse.MouseClick(GameCoor.分解_玉荣栏);
		int num = 0;
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移) + 800;
		for (int i = 0; i < 99; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (i == 50)
			{
				SimulatedKeyMouse.MouseWheel(new CoordinateType(784, 399));
				SimulatedKeyMouse.MouseWheel(new CoordinateType(784, 399), MouseButton.WheelDown);
			}
			long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
			if (num3 <= 0 || drv.ReadInt(num3 + Address.装备品级) != 2)
			{
				continue;
			}
			int num4 = drv.ReadInt(num3 + Address.玉荣力偏移);
			if (num4 > Config.g_DecomposeMax || num4 < Config.g_DecomposeMin)
			{
				continue;
			}
			int num5 = drv.ReadInt(num3 + Address.物品交易类型);
			if ((Config.g_DecomposeEssenceTradeType != 0 || num5 == 1) && (Config.g_DecomposeEssenceTradeType != 1 || num5 == 3))
			{
				num++;
				int num6 = i;
				if (i >= 50)
				{
					num6 = i - 50;
				}
				SimulatedKeyMouse.MouseClick(new CoordinateType(650 + num6 % 10 * 30, 385 + num6 / 10 * 30));
				if (num == 24)
				{
					break;
				}
			}
		}
		if (num == 0)
		{
			Log.ToMainError("没有符合条件的玉荣!");
			return;
		}
		SimulatedKeyMouse.MouseClick(Global.g_roleInfo.FJButton, MouseButton.Left, 30, 400);
		SimulatedKeyMouse.KeyPress(Keys.Space, 400);
		SimulatedKeyMouse.KeyPress(Keys.Space, 4000);
		Log.ToMainSuccess($"👤 本次分解了 {num} 个玉荣!");
	}

	/// <summary>
	/// 打开窗口s。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool OpenWindows(CancellationToken token, long winid, bool Decomposition = true)
	{
		for (int i = 0; i < 5; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			SimulatedKeyMouse.MouseClick(GameCoor.分解_怀隐分解, MouseButton.Left, 30, 300);
			if (Decomposition)
			{
				SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.分解_怀隐分解.X + 55, GameCoor.分解_怀隐分解.Y + 53), MouseButton.Left, 30, 300);
			}
			else
			{
				SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.分解_怀隐分解.X + 55, GameCoor.分解_怀隐分解.Y + 118), MouseButton.Left, 30, 300);
			}
			if (Data.IsOpenWindows(winid))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 获取SiNan格子。
	/// </summary>
	private static int GetSiNanGrid()
	{
		int num = 0;
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.司南背包) + Address.物品栏偏移);
		for (int i = 0; i < 100; i++)
		{
			if (drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64) <= 0)
			{
				num++;
			}
		}
		return num;
	}

	/// <summary>
	/// 背包到框。
	/// </summary>
	/// <param name="name">名称。</param>
	private static bool BackpackToBox(string name)
	{
		int num = 0;
		while (true)
		{
			num++;
			int num2 = Data.TraversalBackpack(name, "消耗品", 2);
			_ = DateTime.Now;
			if (num2 <= -1)
			{
				break;
			}
			if (num > 5)
			{
				Log.ToMainError("尝试五次打开 " + name + " 失败!");
				return false;
			}
			if (!Data.IsOpenWindows(Address.商店出售窗口ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.I);
			}
			Log.ToMainSuccess("🔄 正在开 " + name + " ，请稍等...");
			SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.背包起始.X + 55, GameCoor.背包起始.Y - 30), MouseButton.Left, 30, 500, 2);
			CoordinateType backpackGoodsCoordinate = Data.GetBackpackGoodsCoordinate(name, "消耗品");
			if (num2 == 1)
			{
				SimulatedKeyMouse.MouseClick(backpackGoodsCoordinate, MouseButton.Right, 30, 800);
			}
			else
			{
				SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
				SimulatedKeyMouse.MouseClick(backpackGoodsCoordinate, MouseButton.Right, 30, 500);
				SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
				Thread.Sleep(500);
				SimulatedKeyMouse.KeyPress(Keys.Return);
			}
			Thread.Sleep(8000);
			if (Data.TraversalBackpack(name, "消耗品", 2) == -1)
			{
				SimulatedKeyMouse.KeyPress(Keys.Space, 200);
				Log.ToMainSuccess("✅ 开 " + name + " 完毕！");
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 是否怪物房间。
	/// </summary>
	private static bool IsMonsterRoom(CoordinateType room)
	{
		// 2026-12-06：g_MapName 只由 FirstInit 赋值，进图瞬间可能还是 null（PassRoom 第一行就 NRE）；
		// 名字里带「重」但前缀不是数字（如「重未央之脊」）时 Substring+int.Parse 会抛 FormatException。
		if (string.IsNullOrEmpty(Global.g_MapName))
		{
			return false;
		}
		int num = Global.g_MapName.IndexOf("重");
		if (num <= 0)
		{
			return false;
		}
		if (!int.TryParse(Global.g_MapName.Substring(0, num), out int num2))
		{
			return false;
		}
		if (Global.g_MapName.Contains("残月宫阙"))
		{
			if (num2 > 5 && num2 < 15)
			{
				if (room.X != 4 || room.Y != 0)
				{
					if (room.X == 0)
					{
						return room.Y == 0;
					}
					return false;
				}
				return true;
			}
		}
		else if (Global.g_MapName.Contains("幻境前殿"))
		{
			if (num2 > 5 && num2 < 15)
			{
				if (room.X != 4 || room.Y != 0)
				{
					if (room.X == 0)
					{
						return room.Y == 2;
					}
					return false;
				}
				return true;
			}
		}
		else if (Global.g_MapName.Contains("沧池竹林"))
		{
			if (num2 > 5 && num2 < 11)
			{
				if (room.X != 2 || room.Y != 1)
				{
					if (room.X == 0)
					{
						return room.Y == 0;
					}
					return false;
				}
				return true;
			}
		}
		else if (Global.g_MapName.Contains("未央之脊") && num2 > 5 && num2 < 15)
		{
			if (room.X != 1 || room.Y != 0)
			{
				if (room.X == 4)
				{
					return room.Y == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	/// <summary>
	/// 获取怪物状态。
	/// </summary>
	private static bool GetMonsterStatus()
	{
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		long num3 = drv.ReadInt64(num + Address.地图结束2);
		for (int i = 0; i < (int)((num3 - num2) / 24); i++)
		{
			long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
			if (num4 > 0)
			{
				int num5 = drv.ReadInt(num4 + Address.类型偏移);
				int num6 = drv.ReadInt(num4 + Address.代码偏移);
				if ((num6 == 407001241 || num6 == 407001242 || num6 == 407001240 || num6 == 490002230) && num5 == 1057)
				{
					return drv.ReadFByte(num4 + Address.炉子状态) == 8;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 处理装备。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void HandleEquipment(CancellationToken token)
	{
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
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
			SimulatedKeyMouse.MouseClick(GameCoor.出售_赛利亚商店, MouseButton.Left, 30, 500);
			SimulatedKeyMouse.MouseClick(new CoordinateType(GameCoor.出售_赛利亚商店.X + 60, GameCoor.出售_赛利亚商店.Y + 53), MouseButton.Left, 30, 500);
			if (i == 4 && !Data.IsOpenWindows(Address.商店出售窗口ID))
			{
				Log.ToMainError("尝试五次打开赛利亚失败,跳过装备处理,进行下步操作!");
				return;
			}
		}
		SimulatedKeyMouse.KeyPress(Keys.A);
		long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
		for (int j = 0; j < 56; j++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			long num2 = drv.ReadInt64(drv.ReadInt64(num + j * 8) - 64);
			if (num2 != 0L)
			{
				int num3 = drv.ReadInt(num2 + Address.物品名称);
				int num4 = drv.ReadInt(num2 + Address.装备品级);
				int num5 = drv.ReadInt(num2 + Address.装备名望);
				int num6 = drv.ReadInt(num2 + Address.强化偏移);
				if (num3 != 0 && num5 <= 1000 && num6 <= 9 && num4 != 8)
				{
					SimulatedKeyMouse.MouseClick(new CoordinateType(Global.g_roleInfo.Knapsack.X + j % 8 * 30, Global.g_roleInfo.Knapsack.Y + j / 8 * 30));
				}
			}
		}
		SimulatedKeyMouse.MouseClick(GameCoor.出售_出售按钮, MouseButton.Left, 30, 500);
		SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
		SimulatedKeyMouse.MouseClick(GameCoor.出售_出售按钮, MouseButton.Left, 30, 500);
		SimulatedKeyMouse.KeyPress(Keys.Space, 500);
		Log.ToMainSuccess("👤 装备处理:出售完成!");
		SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		if (Data.IsOpenWindows(Address.商店出售窗口ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
	}

	/// <summary>
	/// 返回到Selia。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void ReturnToSelia(CancellationToken token)
	{
		int num = 1;
		while (Data.GetSmallTownArea() != 0 && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.KeyPress(Keys.D0, 800);
			SimulatedKeyMouse.KeyPress(Keys.Space, 1000);
			Log.ToMainSuccess($"🏠 返回赛利亚房间！执行按键0 -> Space {num}次");
			num++;
		}
		Thread.Sleep(1000);
	}

	/// <summary>
	/// 获取邮件box。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static bool GetMailbox(CancellationToken token)
	{
		int smallTownArea = Data.GetSmallTownArea();
		if ((Config.g_PriorityMailEnabled && !Global.g_isMail && smallTownArea == 2) || (Config.g_MailGetTicket && smallTownArea == 0))
		{
			General.CloseAllWindows(token);
			Log.ToMainSuccess("📧 按键 8 快捷打开邮箱！");
			// 2026-10-25：作者 _870CD9A3 用「邮箱基址+8」判定，从不当窗口ID用。
			// 这里两条判据取或，并给 12 次上限 —— 否则窗口表里没有表项时会永久卡死。
			int mailTries = 0;
			while (!Data.IsMailWindowOpen() && !token.IsCancellationRequested && mailTries++ < 12)
			{
				SimulatedKeyMouse.KeyPress(Keys.D8, 800);
			}
			if (!Data.IsMailWindowOpen())
			{
				Log.ToMainError("❌ 12 次未能打开邮箱，跳过本次收邮件");
				return false;
			}
			SimulatedKeyMouse.MouseClick(GameCoor.系统_接收邮件, MouseButton.Left, 30, 800, 2);
			Log.ToMainSuccess("✅ 一键接收邮件成功！");
			int closeTries = 0;
			while (Data.IsMailWindowOpen() && !token.IsCancellationRequested && closeTries++ < 12)
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape, 800);
			}
			Global.g_isMail = true;
			Log.ToMainSuccess("📧 Esc关闭邮箱！");
			return true;
		}
		Global.g_isMail = true;
		return false;
	}

	/// <summary>
	/// Shuffle卡密s。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void ShuffleCards(bool on, CancellationToken token)
	{
		if (!on)
		{
			return;
		}
		Log.ToMainSuccess("🔄 开始执行自动洗票!");
		while (!token.IsCancellationRequested && !Global.g_isPolished && Data.GetSmallTownArea() == 1)
		{
			if (是否有玉碎片())
			{
				洗票(token);
				continue;
			}
			Log.ToMainError("背包里没有辟邪玉碎片!洗票结束!");
			break;
		}
	}

	/// <summary>
	/// SoStrange。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void SoStrange(bool on, CancellationToken token)
	{
		if (!on)
		{
			return;
		}
		Log.ToMainSuccess("🔄 开始执行自动满怪!");
		while (!token.IsCancellationRequested && !Global.g_isCleared && Data.GetSmallTownArea() == 1)
		{
			if (是否有符合满怪条件玉荣())
			{
				满怪(token);
				continue;
			}
			Log.ToMainError("背包里没有合适的玉荣!满怪结束!");
			break;
		}
	}

	/// <summary>
	/// 拍卖House。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void AuctionHouse(bool on, CancellationToken token)
	{
		if (!on)
		{
			return;
		}
		if (Data.IsOpenWindows(Address.菜单ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		bool flag = false;
		int num = 1;
		int num2 = 0;
		int num3 = Data.GetBackpackCoordinate().Y - 163;
		CoordinateType coor = new CoordinateType(410, Data.GetBackpackCoordinate().Y - 236);
		CoordinateType coor2 = new CoordinateType(804, Data.GetBackpackCoordinate().Y - 63);
		DateTime now = DateTime.Now;
		while (num < 30 && !token.IsCancellationRequested && DateTime.Now.Subtract(now).TotalSeconds < (double)Global.上架超时时间)
		{
			if (!flag && DateTime.Now.Subtract(now).TotalSeconds > (double)(Global.上架超时时间 - 20))
			{
				Log.ToMainError($"上架操作超过{Global.上架超时时间 - 20}秒,即将超时！");
				flag = true;
			}
			if (Data.IsOpenWindows(Address.拍卖窗口ID))
			{
				if (Data.GetwindowPrt(Address.拍卖窗口ID) <= 0)
				{
					continue;
				}
				if (!Data.IsOpenWindows(Address.司南背包ID))
				{
					SimulatedKeyMouse.MouseClick(coor2, MouseButton.Left, 30, 800);
					SimulatedKeyMouse.MouseClick(coor, MouseButton.Left, 30, 800);
					continue;
				}
				(int, long, string) ticketInformation = GetTicketInformation();
				if (ticketInformation.Item1 <= -1)
				{
					Log.ToMainError("❌ 背包没有符合的票,上架结束！");
					break;
				}
				CoordinateType statr = new CoordinateType(275 + ticketInformation.Item1 % 10 * 30, num3 + ticketInformation.Item1 / 10 * 30);
				if (drv.ReadInt(Data.GetwindowPrt(Address.拍卖窗口ID) + Address.上架选中偏移) < 1)
				{
					SimulatedKeyMouse.MouseClick(GameCoor.拍卖_司南窗口顶);
					SimulatedKeyMouse.MouseDrag(statr, GameCoor.拍卖_上架票位置);
					Thread.Sleep(500);
				}
				if (!Config.g_DefaultPrice)
				{
					for (int i = 0; i < 13; i++)
					{
						SimulatedKeyMouse.KeyPress(Keys.Back, 250);
					}
					num2 = Data.GetLowestPrice(Data.GetwindowPrt(Address.拍卖窗口ID));
					Log.ToMainSuccess($"🔍 当前[{ticketInformation.Item3}]的最低价格为[{num2}]");
					num2 = ((Config.g_PriceHighLow != 0) ? (num2 + Config.g_PriceThreshold) : (num2 - Config.g_PriceThreshold));
					// 作者 531DE033.cs:3457 的钳制：比价读不到或阈值为负时，0/负数送进输入框会让上架卡死
					if (num2 < 1)
					{
						Log.ToMainWarning($"⚠️ 计算出上架价为[{num2}]，改用 1 金币兜底");
						num2 = 1;
					}
					SimulatedKeyMouse.Send(num2);
					Log.ToMainSuccess($"🤔 本次设置了价格为[{num2}]");
				}
				Thread.Sleep(800);
				SimulatedKeyMouse.MouseClick(GameCoor.拍卖_开始拍卖按钮, MouseButton.Left, 30, 800);
				SimulatedKeyMouse.KeyPress(Keys.Return, 500);
				SimulatedKeyMouse.KeyPress(Keys.Return, 500);
				SimulatedKeyMouse.MouseClick(GameCoor.拍卖_上架完成提示, MouseButton.Left, 30, 800);
				Log.ToMainSuccess($"✅ 完成上架第 {num} 个司南：{ticketInformation.Item3}");
				num++;
				if (Data.GetwindowPrt(Address.拍卖窗口ID) <= 0)
				{
					Log.ToMainError("❌ 已超过上架数量上限,上架结束！");
					break;
				}
			}
			else
			{
				SimulatedKeyMouse.KeyPress(Keys.B, 800);
				SimulatedKeyMouse.MouseClick(GameCoor.拍卖_我的拍卖行, MouseButton.Left, 30, 800);
				SimulatedKeyMouse.MouseClick(GameCoor.拍卖_我的拍卖行, MouseButton.Left, 30, 800);
				SimulatedKeyMouse.MouseClick(GameCoor.系统_拍卖上架, MouseButton.Left, 30, 800);
				Log.ToMainSuccess("✅ 打开拍卖行！准备上架！");
			}
		}
		SimulatedKeyMouse.KeyPress(Keys.Escape);
		Log.ToMainError("❌ 上架交易票结束！");
		SimulatedKeyMouse.MouseClick(GameCoor.系统_12点弹窗, MouseButton.Left, 30, 800);
		SameType.Clear();
	}
}
