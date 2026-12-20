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
/// 洗票、满怪、穿戴玉荣和手动任务。
/// </summary>
internal partial class HandleWy
{

	/// <summary>
	/// 是否有玉碎片。
	/// </summary>
	public static bool 是否有玉碎片()
	{
		long num = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 1864;
		for (int i = 0; i < 56; i++)
		{
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			string text = drv.ReadString(num2 + Address.物品名称, 56);
			if (num2 > 0 && text.Contains("辟邪玉"))
			{
				int num3 = drv.ReadInt(num2 + Address.装备品级);
				int num4 = drv.ReadInt(num2 + Address.物品交易类型);
				if ((Config.g_WashJadeGrade != 0 || num3 == 2) && (Config.g_WashJadeGrade != 1 || num3 == 3) && (Config.g_WashJadeTradeType != 0 || num4 != 0) && (Config.g_WashJadeTradeType != 1 || num4 != 1))
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// 洗票。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void 洗票(CancellationToken token)
	{
		int count = 0;
		long num = drv.ReadInt64(drv.ReadInt64(Address.司南背包) + Address.物品栏偏移);
		for (int i = 0; i < 100; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Global.g_isPolished)
			{
				break;
			}
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			if (num2 <= 0)
			{
				continue;
			}
			int num3 = (int)drv.ReadInt64(drv.ReadInt64(num2 + Address.司南类型_1) + Address.司南类型_2);
			if (num3 != 1)
			{
				int num4 = drv.ReadInt(num2 + Address.物品交易类型);
				string text = drv.ReadString(num2 + Address.物品名称, 56);
				int num5 = int.Parse(text.Split('阶')[0]);
				bool flag = text.Contains("试炼");
				bool flag2 = 是否满足洗票词条(num2, num3);
				if ((num4 != 0 || !Config.g_NoWashTradeTicket) && !flag && !flag2 && (num3 != 0 || (num5 >= Config.g_WashSoloMin && num5 <= Config.g_WashSoloMax)) && (num3 != 2 || (num5 >= Config.g_WashTeamMin && num5 <= Config.g_WashTeamMax)))
				{
					模拟洗票(i, text, num2, num3, count, token);
				}
			}
		}
		if (!token.IsCancellationRequested)
		{
			Log.ToMainError("❌ 背包里没有要洗的票!洗票结束!");
		}
		Global.g_isPolished = true;
	}

	/// <summary>
	/// 模拟洗票。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void 模拟洗票(int pos, string name, long ptr, int type, int count, CancellationToken token)
	{
		if (pos >= 0)
		{
			SimulatedKeyMouse.MouseClick(new CoordinateType(663 + pos % 10 * 30, 123 + pos / 10 * 30), MouseButton.Right, 30, 300, 3);
			Log.ToMainSuccess($"✅ 已选择第 {pos} 个格子的 {name} !");
		}
		for (int i = 0; i < Config.g_SingleTicketWashMax; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Global.g_isPolished)
			{
				break;
			}
			if (是否满足洗票词条(ptr, type))
			{
				Log.ToMainSuccess("✅ 已有条件词条,将洗下一张票!");
				break;
			}
			Log.ToMainInfo($"🔘 第 {i + 1} 次洗票!最多洗 {Config.g_SingleTicketWashMax} 次 !");
			if (是否有玉碎片())
			{
				if (Config.g_WashJadeGrade == 0)
				{
					SimulatedKeyMouse.MouseClick(GameCoor.洗票_稀有玉碎片);
				}
				else if (Config.g_WashJadeGrade == 1)
				{
					SimulatedKeyMouse.MouseClick(GameCoor.洗票_神器玉碎片);
				}
				SimulatedKeyMouse.MouseClick(GameCoor.洗票_融合按钮);
				count++;
				Thread.Sleep(2500);
				continue;
			}
			Log.ToMainError("❌ 辟邪玉碎片不足,洗票结束!");
			Global.g_isPolished = true;
			break;
		}
	}

	/// <summary>
	/// 是否满足洗票词条。
	/// </summary>
	private static bool 是否满足洗票词条(long ptr, int type)
	{
		byte[] array = drv.ReadBytes(ptr + Address.思南属性偏移, 8);
		List<byte> list = new List<byte>();
		switch (type)
		{
		case 0:
		{
			if (Config.g_WashSoloEntrySelection == 1)
			{
				list.Add(173);
				list.Add(174);
			}
			else if (Config.g_WashSoloEntrySelection == 0)
			{
				list.Add(175);
				list.Add(176);
			}
			else if (Config.g_WashSoloEntrySelection == 2)
			{
				list.Add(177);
				list.Add(178);
			}
			int num2 = 0;
			for (int k = 0; k < array.Length; k++)
			{
				for (int l = 0; l < list.Count; l++)
				{
					if (array[k].Equals(list[l]))
					{
						if (list[l] == 175 && Config.g_WashSoloEntrySelection == 0)
						{
							num2 += 25;
						}
						if (list[l] == 176 && Config.g_WashSoloEntrySelection == 0)
						{
							num2 += 50;
						}
						if (list[l] == 173 && Config.g_WashSoloEntrySelection == 1)
						{
							num2 += 25;
						}
						if (list[l] == 174 && Config.g_WashSoloEntrySelection == 1)
						{
							num2 += 50;
						}
						if (list[l] == 177 && Config.g_WashSoloEntrySelection == 2)
						{
							num2 += 25;
						}
						if (list[l] == 178 && Config.g_WashSoloEntrySelection == 2)
						{
							num2 += 50;
						}
					}
				}
				if (num2 >= Probability[Config.g_WashSoloMultiEntry])
				{
					return true;
				}
			}
			break;
		}
		case 2:
		{
			if (Config.g_WashTeamEntrySelection == 1)
			{
				list.Add(173);
				list.Add(174);
			}
			else if (Config.g_WashTeamEntrySelection == 0)
			{
				list.Add(175);
				list.Add(176);
			}
			else if (Config.g_WashTeamEntrySelection == 2)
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
						if (list[j] == 175 && Config.g_WashTeamEntrySelection == 0)
						{
							num += 25;
						}
						if (list[j] == 176 && Config.g_WashTeamEntrySelection == 0)
						{
							num += 50;
						}
						if (list[j] == 173 && Config.g_WashTeamEntrySelection == 1)
						{
							num += 25;
						}
						if (list[j] == 174 && Config.g_WashTeamEntrySelection == 1)
						{
							num += 50;
						}
						if (list[j] == 177 && Config.g_WashTeamEntrySelection == 2)
						{
							num += 25;
						}
						if (list[j] == 178 && Config.g_WashTeamEntrySelection == 2)
						{
							num += 50;
						}
					}
				}
				if (num >= Probability[Config.g_WashTeamMultiEntry])
				{
					return true;
				}
			}
			break;
		}
		}
		return false;
	}

	/// <summary>
	/// 满怪。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void 满怪(CancellationToken token, bool isAotu = true)
	{
		long num = drv.ReadInt64(drv.ReadInt64(Address.司南背包) + Address.物品栏偏移);
		for (int i = 0; i < 100; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Global.g_isCleared)
			{
				break;
			}
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			if (num2 <= 0)
			{
				continue;
			}
			int num3 = (int)drv.ReadInt64(drv.ReadInt64(num2 + Address.司南类型_1) + Address.司南类型_2);
			if (num3 == 1)
			{
				continue;
			}
			int num4 = drv.ReadInt(num2 + Address.物品交易类型);
			string text = drv.ReadString(num2 + Address.物品名称, 56);
			int num5 = int.Parse(text.Split('阶')[0]);
			if (!text.Contains("试炼") && (num3 != 0 || (num5 >= Config.g_SoloFullMonsterMin && num5 <= Config.g_SoloFullMonsterMax && (num4 != 0 || Config.g_SoloTicketType != 0))) && (num3 != 2 || (num5 >= Config.g_TeamFullMonsterMin && num5 <= Config.g_TeamFullMonsterMax && (num4 != 0 || Config.g_TeamTicketType != 0))) && !是否已满怪(num2, num5))
			{
				模拟满怪(i, text, num2, num5, token, isAotu);
				if (token.IsCancellationRequested)
				{
					return;
				}
			}
		}
		if (!token.IsCancellationRequested)
		{
			Log.ToMainError("❌ 背包里没有要满怪的票,满怪结束!");
		}
		Global.g_isCleared = true;
	}

	/// <summary>
	/// 是否有符合满怪条件玉荣。
	/// </summary>
	public static bool 是否有符合满怪条件玉荣()
	{
		long num = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移) + 800;
		for (int i = 0; i < 99; i++)
		{
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
			int num3 = drv.ReadInt(num2 + Address.装备品级);
			int num4 = drv.ReadInt(num2 + Address.玉荣力偏移);
			int num5 = drv.ReadInt(num2 + Address.物品交易类型);
			if (num2 != 0L && num3 == 2 && num4 <= Config.g_FullMonsterEssenceMax && num4 >= Config.g_FullMonsterEssenceMin && (Config.g_FullMonsterEssenceTradeType != 0 || num5 == 1) && (Config.g_FullMonsterEssenceTradeType != 1 || num5 == 3))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 是否已满怪。
	/// </summary>
	private static bool 是否已满怪(long ptr, int level)
	{
		return drv.ReadInt(ptr + Address.司南魔化值) == Mhz[level];
	}

	/// <summary>
	/// 模拟满怪。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void 模拟满怪(int pos, string name, long ptr, int level, CancellationToken token, bool isAotu = true)
	{
		if (pos >= 0)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.满怪_司南背包, MouseButton.Left, 30, 500);
			SimulatedKeyMouse.MouseClick(new CoordinateType(663 + pos % 10 * 30, 123 + pos / 10 * 30), MouseButton.Right);
			Log.ToMainSuccess($"✅ 已选择第 {pos} 个格子的 {name} !");
		}
		SimulatedKeyMouse.MouseClick(GameCoor.满怪_玉荣背包);
		SimulatedKeyMouse.MouseWheel(new CoordinateType(785, 400));
		while (!是否已满怪(ptr, level) && !Global.g_isCleared && !token.IsCancellationRequested)
		{
			选择玉荣(token, isAotu);
		}
		if (是否已满怪(ptr, level))
		{
			Log.ToMainSuccess("✅ 本张已满怪,将满怪下一张票!");
		}
	}

	/// <summary>
	/// 选择玉荣。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void 选择玉荣(CancellationToken token, bool isAotu = true)
	{
		int num = 0;
		long num2 = drv.ReadInt64(drv.ReadInt64(Address.玉荣背包) + Address.物品栏偏移) + 800;
		for (int i = 0; i < 99; i++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (Data.GetSmallTownArea() != 1 && isAotu)
			{
				Log.ToMainError("❌ 满怪时发生错误，终止满怪！");
				Global.g_isCleared = true;
				return;
			}
			if (i == 50)
			{
				SimulatedKeyMouse.MouseWheel(new CoordinateType(784, 399), MouseButton.WheelDown);
			}
			long num3 = drv.ReadInt64(drv.ReadInt64(num2 + i * 8) - 64);
			int num4 = drv.ReadInt(num3 + Address.装备品级);
			int num5 = drv.ReadInt(num3 + Address.玉荣力偏移);
			int num6 = drv.ReadInt(num3 + Address.物品交易类型);
			if (num3 > 0 && num4 == 2 && num5 <= Config.g_FullMonsterEssenceMax && num5 >= Config.g_FullMonsterEssenceMin && (Config.g_FullMonsterEssenceTradeType != 0 || num6 == 1) && (Config.g_FullMonsterEssenceTradeType != 1 || num6 == 3))
			{
				num++;
				int num7 = i;
				if (i >= 50)
				{
					num7 = i - 50;
				}
				SimulatedKeyMouse.MouseClick(new CoordinateType(664 + num7 % 10 * 30, 321 + num7 / 10 * 30), MouseButton.Right);
				if (num == 10)
				{
					break;
				}
			}
		}
		if (num == 0)
		{
			Log.ToMainError("❌ 没有符合满怪条件的玉荣!满怪结束!");
			Global.g_isCleared = true;
		}
		else if (!token.IsCancellationRequested)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.洗票_融合按钮, MouseButton.Left, 30, 4000);
		}
	}

	/// <summary>
	/// Wear纵坐标urong。
	/// </summary>
	public static void WearYurong()
	{
		int backpackTop = Data.GetBackpackTop();
		CoordinateType coor = new CoordinateType(350, Data.GetBackpackCoordinate().Y - 236);
		CoordinateType coor2 = new CoordinateType(804, Data.GetBackpackCoordinate().Y - 63);
		Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>
		{
			{
				"红",
				new List<int> { 201, 202, 203 }
			},
			{
				"绿",
				new List<int> { 207, 208 }
			},
			{
				"蓝",
				new List<int> { 204, 205, 206 }
			}
		};
		Func<int, List<string>> getColors = delegate(int num19)
		{
			List<string> list4 = new List<string>();
			if (num19 == 8 || num19 == 20 || num19 == 24 || num19 == 37)
			{
				list4.Add("红");
			}
			if (num19 == 16 || num19 == 28 || num19 == 24 || num19 == 41)
			{
				list4.Add("绿");
			}
			if (num19 == 12 || num19 == 28 || num19 == 20 || num19 == 45)
			{
				list4.Add("蓝");
			}
			return list4;
		};
		foreach (KeyValuePair<int, Element> item2 in ElementMapping)
		{
			item2.Value.Size = 0;
			item2.Value.Pos = -1;
			item2.Value.Statue = false;
		}
		long num = drv.ReadInt64(Address.玉荣背包);
		long num2 = drv.ReadInt64(num + Address.背包指针);
		TraverseWearables(num2);
		List<(int, int, int)> list = new List<(int, int, int)>();
		for (int num3 = 0; num3 < 100; num3++)
		{
			long num4 = num3 * 8 + 800;
			long num5 = drv.ReadInt64(drv.ReadInt64(num2 + num4) - 64);
			int num6 = drv.ReadInt(num5 + Address.玉荣力偏移);
			int item = drv.ReadInt(num5 + Address.玉荣颜色);
			if (num5 > 0 && num6 > 0)
			{
				list.Add((num6, item, num3));
			}
		}
		list.Sort(((int Value, int Color, int Index) a, (int Value, int Color, int Index) b) => b.Value.CompareTo(a.Value));
		HashSet<int> usedYurongIndices = new HashSet<int>();
		foreach (KeyValuePair<string, List<int>> item3 in dictionary)
		{
			string color = item3.Key;
			List<(int, int)> list2 = (from slot in item3.Value
				select (slot: slot, Value: YrMapping[slot].Value) into x
				orderby x.Value
				select x).ToList();
			List<(int, int, int)> list3 = list.Where<(int, int, int)>(((int Value, int Color, int Index) y) => getColors(y.Color).Contains(color) && !usedYurongIndices.Contains(y.Index)).ToList();
			int num7 = 0;
			for (int num8 = 0; num8 < list2.Count; num8++)
			{
				if (num7 >= list3.Count)
				{
					break;
				}
				var (key, num9) = list2[num8];
				var (num10, _, num11) = list3[num7];
				if (num10 > num9)
				{
					ElementMapping[key].Size = num10;
					ElementMapping[key].Pos = num11;
					usedYurongIndices.Add(num11);
					num7++;
				}
			}
		}
		int num12 = 0;
		for (int num13 = 201; num13 < 209; num13++)
		{
			if (ElementMapping.ContainsKey(num13) && ElementMapping[num13].Pos != -1)
			{
				num12++;
			}
		}
		if (num12 == 0)
		{
			return;
		}
		Log.ToMainSuccess("🔄 开始替换玉荣");
		if (TraverseSpaceOfYurong(num2) == 0)
		{
			return;
		}
		if (Data.IsOpenWindows(Address.司南背包ID) || Data.IsOpenWindows(Address.菜单ID) || Data.IsOpenWindows(Address.打开未央偏移) || Data.IsOpenWindows(Address.商店分解窗口ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape);
		}
		int num14 = 30;
		SimulatedKeyMouse.KeyPress(Keys.I, 400);
		if (Data.IsOpenWindows(Address.商店出售窗口ID))
		{
			SimulatedKeyMouse.MouseClick(coor2);
			Thread.Sleep(400);
			if (Data.IsOpenWindows(Address.司南背包ID))
			{
				SimulatedKeyMouse.MouseClick(coor);
				for (int num15 = 201; num15 < 209; num15++)
				{
					YrMapping[num15].UpdateCoordinate(backpackTop);
				}
				CoordinateType coor3 = new CoordinateType(427, 413);
				SimulatedKeyMouse.MouseWheel(coor3);
				SimulatedKeyMouse.MouseWheel(coor3);
				for (int num16 = 201; num16 < 209; num16++)
				{
					if (ElementMapping.ContainsKey(num16) && ElementMapping[num16].Pos != -1 && ElementMapping[num16].Pos < 50)
					{
						SimulatedKeyMouse.MouseClick(new CoordinateType(YrMapping[num16].Coor.X, YrMapping[num16].Coor.Y), MouseButton.Right, 30, 300);
						SimulatedKeyMouse.MouseClick(new CoordinateType(273 + ElementMapping[num16].Pos % 10 * num14, 358 + backpackTop + ElementMapping[num16].Pos / 10 * num14), MouseButton.Right, 30, 500);
						SimulatedKeyMouse.MouseClick(new CoordinateType(282 + ElementMapping[num16].Pos % 10 * num14, 358 + backpackTop + ElementMapping[num16].Pos / 10 * num14), MouseButton.Left, 30, 300, 2);
						ElementMapping[num16].Pos = -1;
						ElementMapping[num16].Size = 0;
					}
				}
				SimulatedKeyMouse.MouseWheel(coor3, MouseButton.WheelDown);
				SimulatedKeyMouse.MouseWheel(coor3, MouseButton.WheelDown);
				for (int num17 = 201; num17 < 209; num17++)
				{
					if (ElementMapping.ContainsKey(num17) && ElementMapping[num17].Pos != -1 && ElementMapping[num17].Pos >= 50)
					{
						SimulatedKeyMouse.MouseClick(new CoordinateType(YrMapping[num17].Coor.X, YrMapping[num17].Coor.Y), MouseButton.Right, 30, 300);
						SimulatedKeyMouse.MouseClick(new CoordinateType(273 + (ElementMapping[num17].Pos - 50) % 10 * num14, 358 + backpackTop + (ElementMapping[num17].Pos - 50) / 10 * num14), MouseButton.Right, 30, 500);
						SimulatedKeyMouse.MouseClick(new CoordinateType(282 + ElementMapping[num17].Pos % 10 * num14, 358 + backpackTop + ElementMapping[num17].Pos / 10 * num14), MouseButton.Left, 30, 300, 2);
						ElementMapping[num17].Pos = -1;
						ElementMapping[num17].Size = 0;
					}
				}
				for (int num18 = 201; num18 < 209; num18++)
				{
					YrMapping[num18].UpdateCoordinate(-backpackTop);
				}
				SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
				if (Data.IsOpenWindows(Address.菜单ID))
				{
					SimulatedKeyMouse.KeyPress(Keys.Escape);
				}
				Log.ToMainSuccess("✅ 替换玉荣完成");
			}
			else
			{
				Log.ToMainError("打开未央背包失败");
			}
		}
		else
		{
			Log.ToMainError("打开背包失败");
		}
	}

	/// <summary>
	/// TraverseWearables。
	/// </summary>
	public static void TraverseWearables(long bk_ptr)
	{
		for (int i = 201; i < 209; i++)
		{
			long num = i * 8;
			long num2 = drv.ReadInt64(drv.ReadInt64(bk_ptr + num) - 64);
			int value = drv.ReadInt(num2 + Address.玉荣力偏移);
			YrMapping[i].Value = value;
		}
	}

	/// <summary>
	/// TraverseSpace的纵坐标urong。
	/// </summary>
	private static int TraverseSpaceOfYurong(long bk_ptr)
	{
		int num = 0;
		for (int i = 0; i < 100; i++)
		{
			long num2 = i * 8 + 800;
			long num3 = drv.ReadInt64(drv.ReadInt64(bk_ptr + num2) - 64);
			drv.ReadInt(num3 + Address.玉荣力偏移);
			if (num3 <= 0)
			{
				num++;
			}
		}
		return num;
	}

	#region SettingForm 手动任务别名（对齐 6.16 semantic）

	/// <summary>
	/// 运行手动Decomposition。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void RunManualDecomposition(CancellationToken token)
	{
		Decomposition(on: true, token);
	}

	/// <summary>
	/// 运行手动Full怪物。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void RunManualFullMonster(CancellationToken token, CoordinateType coor1, CoordinateType coor2, bool isAuto = true)
	{
		Global.g_isCleared = false;
		满怪(token, isAuto);
	}

	/// <summary>
	/// 运行手动司南票在ce。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static bool RunManualTicketOnce(CancellationToken token)
	{
		try
		{
			switch (Data.GetGameStatus())
			{
			case 1:
				if (Data.GetCurrentPL() <= Config.g_Fatigue)
				{
					Log.ToMainError("❌ 当前角色没疲劳了，停止上票！");
					return false;
				}
				if (Data.IsOpenWindows(Address.打开未央偏移))
				{
					SimulatedKeyMouse.ReleaseAllKeys();
					(int, int, int) tuple = Ticket();
					if (tuple.Item1 <= -1)
					{
						Log.ToMainError("❌ 背包没有符合的票，停止上票!");
						return false;
					}
					BallotIsIncluded(tuple.Item1, token);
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
				break;
			case 3:
				BallotIsIncluded(0, token, town: false);
				break;
			}
			return true;
		}
		catch (OperationCanceledException)
		{
			Log.ToMainError("❌ 上票操作被取消！");
			return false;
		}
		catch (Exception ex)
		{
			Log.ToMainError("❌ 上票过程中发生异常：" + ex.Message);
			return false;
		}
	}

	#endregion
}
