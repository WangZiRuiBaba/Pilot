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
/// 通关结算、回城和怪物指针。
/// </summary>
internal partial class HandleWy
{

	/// <summary>
	/// 通过游戏。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	public static void PassGame(CancellationToken token)
	{
		Global.g_IsFirstRoom = false;
		DateTime now = DateTime.Now;
		if (!Global.g_ItemSkills)
		{
			Thread.Sleep(3000);
			SimulatedKeyMouse.KeyPress(Keys.V);
			Global.g_ItemSkills = true;
			for (int i = 0; i < 10; i++)
			{
				if (!Data.IsUnderGoods())
				{
					break;
				}
				SimulatedKeyMouse.KeyPress(Keys.X, 200);
			}
		}
		General.PassGameForPrint();
		while (DateTime.Now.Subtract(now).TotalSeconds < 20.0 && !token.IsCancellationRequested && Data.IsBOSSRoom())
		{
			if (DateTime.Now.Subtract(now).TotalSeconds > 10.0)
			{
				General.RoomTimeOut();
			}
			long goodsPointer = General.GetGoodsPointer();
			if (goodsPointer > 0)
			{
				General.PickUpItems(goodsPointer);
				continue;
			}
			Global.g_Decompositioncompleted = MeetConditionsDecomposition(Config.g_DecomposePercentage);
			if ((Config.g_Priority == 0 && !Config.g_RoundTableEnabled) || !Global.g_Decompositioncompleted || Data.GetCurrentPL() <= Config.g_Fatigue)
			{
				BackTown(token);
				continue;
			}
			if (Config.g_RoundTableEnabled && !Config.g_IsCaptain)
			{
				// 队员先向中继要一张票，领到后票面记在 TicketPoolBridge.LastGrantedTicket
				TicketPoolBridge.TryReserveForMember(1200);
				while (!token.IsCancellationRequested)
				{
					Thread.Sleep(100);
					if (!Data.IsBOSSRoom() || General.GetGoodsPointer() > 0)
					{
						return;
					}
					if (Data.GetTeamNumberOfPeople() != Config.g_TeamMemberCount)
					{
						goto end_IL_021a;
					}
				}
			}
			if (!Data.IsOpenWindows(Address.打开未央偏移) || Config.g_Priority != 1)
			{
				continue;
			}
			if (Config.g_RoundTableEnabled && Data.GetTeamNumberOfPeople() != Config.g_TeamMemberCount)
			{
				break;
			}
			(int, int, int) tuple = Ticket();
			if (tuple.Item1 > -1)
			{
				Global.g_isMapCleared = SetRoute(tuple.Item2, tuple.Item3);
				DateTime now2 = DateTime.Now;
				while (DateTime.Now.Subtract(now2).TotalSeconds < 10.0 && !token.IsCancellationRequested && Data.IsBOSSRoom())
				{
					BallotIsIncluded(tuple.Item1, token, town: false);
				}
				continue;
			}
			if (Config.g_ExchangeSoulForTicket || Config.g_ExchangeEssenceForTicket || Config.g_ExchangeCubeForTicket || Config.g_PriorityMailEnabled || Config.g_RoundTableEnabled)
			{
				BackTown(token);
				continue;
			}
			BackTown(token);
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
			continue;
			end_IL_021a:
			break;
		}
		if (Data.IsBOSSRoom())
		{
			Global.g_Decompositioncompleted = false;
			BackTown(token, on: true);
		}
	}

	/// <summary>
	/// Back城镇。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void BackTown(CancellationToken token, bool on = false)
	{
		if (Data.GetGameStatus() != 3)
		{
			return;
		}
		while (!Data.IsOpenWindows(Address.菜单ID) && Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
		{
			long goodsPointer = General.GetGoodsPointer();
			if (goodsPointer > 0)
			{
				General.PickUpItems(goodsPointer);
				continue;
			}
			if (on)
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			else
			{
				SimulatedKeyMouse.MouseClick(GameCoor.菜单_菜单图标);
			}
			Thread.Sleep(200);
		}
		while (Data.GetGameStatus() == 3 && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.菜单_返回城镇);
			SimulatedKeyMouse.KeyPress(Keys.Space);
			Thread.Sleep(500);
		}
		Thread.Sleep(500);
	}

	/// <summary>
	/// 获取怪物指针。
	/// </summary>
	public static long GetMonsterPointer()
	{
		long ptr;
		WyMonsterSelector.Instance.TryGet(out ptr);
		return ptr;
	}

	/// <summary>选怪实现。由 <see cref="WyMonsterSelector"/> 调用。</summary>
	internal static long ReadMonsterPointer()
	{
		long[] array = new long[0];
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		int num3 = (int)(drv.ReadInt64(num + Address.地图结束2) - num2) / 24;
		DumpEntityTypes(num, num2, num3);
		List<long> looseList = new List<long>();
		long rolePtr = Data.GetRolePtr();
		int roleMaxBlood = Global.g_roleInfo.Blood;
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
			if (num4 <= 0)
			{
				continue;
			}
			int num5 = drv.ReadInt(num4 + Address.类型偏移);
			int num6 = drv.ReadInt(num4 + Address.代码偏移);
			string text = drv.ReadString(num4 + Address.名称偏移);
			byte b = drv.ReadFByte(num4 + Address.炉子状态);
			if (text == "红龙")
			{
				continue;
			}
			if ((num6 == 407001241 || num6 == 407001242 || num6 == 407001240 || num6 == 490002230) && num5 == 1057 && b == 0)
			{
				return num4;
			}
			if (num5 == 529)
			{
				int num7 = drv.ReadInt(num4 + Address.阵营偏移);
				int num8 = drv.ReadInt(num4 + Address.怪物血量);
				if (num7 > 0 && ((num8 == 0 && Global.g_roleInfo.Type2 == "决战者") || num8 > 0))
				{
					array = DRV.AddBytes(array, new long[1] { num4 });
				}
			}
			else
			{
				int num7 = drv.ReadInt(num4 + Address.阵营偏移);
				int num8 = drv.ReadInt(num4 + Address.怪物血量);
				if (num5 != 1057 && num7 > 0 && num8 > 0 && num8 != roleMaxBlood && num4 != rolePtr && !string.IsNullOrEmpty(text))
				{
					// 2026-12-06：6.16 的怪物类型码不一定还是 529。严格判据一个都没命中时，
					// 用「有阵营 + 有血 + 不是自己」兜底，否则整局一次手都不出。
					looseList.Add(num4);
				}
			}
		}
		CoordinateType roleCoordinate = Data.GetRoleCoordinate();
		long strict = PickNearestMonster(roleCoordinate, array);
		if (strict != 0L)
		{
			return strict;
		}
		if (looseList.Count > 0)
		{
			long loose = PickNearestMonster(roleCoordinate, looseList.ToArray());
			if (loose != 0L && !_loosePickLogged)
			{
				_loosePickLogged = true;
				ActionLog.Step("未央", "选怪用宽松判据", "类型=529 一个都没命中，改用「阵营>0 且 血>0」兜底 类型="
					+ drv.ReadInt(loose + Address.类型偏移) + " 名=" + drv.ReadString(loose + Address.名称偏移)
					+ " 血=" + drv.ReadInt(loose + Address.怪物血量) + " 阵营=" + drv.ReadInt(loose + Address.阵营偏移));
			}
			return loose;
		}
		return 0L;
	}

	/// <summary>候选里取离角色最近的一个。</summary>
	private static long PickNearestMonster(CoordinateType roleCoordinate, long[] candidates)
	{
		long result = 0L;
		double best = double.MaxValue;
		foreach (long obj in candidates)
		{
			int dist = RoleRunning.SPRT(roleCoordinate, Data.GetObjectCoordinate(obj));
			if ((double)dist < best)
			{
				best = dist;
				result = obj;
			}
		}
		return result;
	}

	/// <summary>宽松判据是否已记过日志。</summary>
	private static bool _loosePickLogged;

	/// <summary>实体类型直方图是否已输出（每次 FirstInit 重置）。</summary>
	private static bool _entityTypesDumped;

	/// <summary>下次进副本允许再输出一次实体表快照。</summary>
	internal static void ResetEntityTypeDump()
	{
		_entityTypesDumped = false;
		_loosePickLogged = false;
	}

	/// <summary>
	/// 每局进副本后输出一次实体表快照到 entity_types.txt：
	/// 类型直方图 + 所有「血>0 但类型不是 529/1057」的条目。
	/// 用来核对 6.16 里 <see cref="ReadMonsterPointer"/> 的怪物判据（类型==529 / 1057）是否还成立。
	/// </summary>
	private static void DumpEntityTypes(long mapPtr, long start, int count)
	{
		if (_entityTypesDumped)
		{
			return;
		}
		_entityTypesDumped = true;
		try
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			CoordinateType room = Data.GetCurrentRoomCoordinate();
			CoordinateType role = Data.GetRoleCoordinate();
			sb.AppendLine("实体类型直方图 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			sb.AppendLine("地图=" + Global.g_MapName + " 地图码=" + Global.g_CurMapCode
				+ " 房=(" + room.X + "," + room.Y + ") 角色=(" + role.X + "," + role.Y + ")");
			sb.AppendLine("map=0X" + mapPtr.ToString("X") + " start=0X" + start.ToString("X") + " 实体数=" + count);
			sb.AppendLine();
			Dictionary<int, int> hist = new Dictionary<int, int>();
			Dictionary<int, string> sample = new Dictionary<int, string>();
			List<string> suspects = new List<string>();
			for (int i = 0; i < count; i++)
			{
				long obj = drv.ReadInt64(drv.ReadInt64(start + i * 24) + 16) - 48;
				if (obj <= 0)
				{
					continue;
				}
				int type = drv.ReadInt(obj + Address.类型偏移);
				int code = drv.ReadInt(obj + Address.代码偏移);
				int hp = drv.ReadInt(obj + Address.怪物血量);
				int camp = drv.ReadInt(obj + Address.阵营偏移);
				byte stove = drv.ReadFByte(obj + Address.炉子状态);
				string name = drv.ReadString(obj + Address.名称偏移);
				CoordinateType coor = Data.GetObjectCoordinate(obj);
				if (!hist.ContainsKey(type))
				{
					hist[type] = 0;
					sample[type] = name;
				}
				hist[type]++;
				if (hp > 0 && type != 529 && type != 1057)
				{
					suspects.Add("  obj=0X" + obj.ToString("X") + " 类型=" + type + " 代码=" + code
						+ " 名=" + name + " 血=" + hp + " 阵营=" + camp + " 炉=" + stove
						+ " 坐标=(" + coor.X + "," + coor.Y + ")");
				}
			}
			sb.AppendLine("类型直方图（类型\t个数\t样本名）：");
			foreach (KeyValuePair<int, int> pair in hist.OrderByDescending(delegate(KeyValuePair<int, int> x) { return x.Value; }))
			{
				sb.AppendLine("  " + pair.Key + "\t" + pair.Value + "\t" + sample[pair.Key]);
			}
			sb.AppendLine();
			sb.AppendLine("血>0 且类型不是 529/1057 的条目（" + suspects.Count + " 条）：");
			foreach (string line in suspects)
			{
				sb.AppendLine(line);
			}
			string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "entity_types.txt");
			System.IO.File.WriteAllText(path, sb.ToString(), System.Text.Encoding.UTF8);
			ActionLog.Step("未央", "实体表快照", "类型直方图已写 entity_types.txt 实体数=" + count + " 疑似怪=" + suspects.Count);
		}
		catch (Exception ex)
		{
			ActionLog.Step("未央", "实体表快照失败", ex.Message);
		}
	}

	/// <summary>
	/// 首次初始化。
	/// </summary>
	public static void FirstInit()
	{
		// 2026-12-06：地图名只在这里赋值一次，且原来写在 !IsBOSSRoom() 块里。
		// 首房初始化正好发生在过图瞬间（读到的可能还是城镇/上一张图的名字），
		// BOSS 房进图则整块跳过 → g_MapName 保留旧值，后续 IsMonsterRoom/路线判断全错。
		// 地图名无条件刷新；房间书签等有副作用的仍留在下面的块里。
		string mapName = Data.GetMapName();
		if (!string.IsNullOrEmpty(mapName))
		{
			Global.g_MapName = mapName;
		}
		ResetEntityTypeDump();
		if (!Data.IsBOSSRoom())
		{
			RunContext.Current.Run.Reset();
			RunContext.Current.Clock.MarkAll();
			General.FirstSkills();
			Global.g_RoleTime = DateTime.Now;
			Global.g_RoomTime = DateTime.Now;
			SimulatedKeyMouse.KeyPress(Keys.Escape);
			Global.g_PassGamelog = false;
			Global.g_PassDirection = -1;
			Global.g_isMail = false;
			Global.g_IsFirstRoom = true;
			Global.g_IsLastRoom = false;
			Global.g_ItemSkills = false;
			Global.g_PassGamelog = false;
			Global.g_FlagRight = false;
			Global.g_FlagLeft = false;
			Global.g_FlagUp = false;
			Global.g_FlagDown = false;
			Global.g_WyzjHandle = false;
			Global.g_LastRoom = new CoordinateType(-1, -1);
		}
		// BOSS 房也要标记首房完成，否则 DungeonRunLoop 每轮卡在 FirstInit、不过门。
		Global.g_IsFirstRoom = true;
	}
}
