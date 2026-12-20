using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 战斗目标、放弃副本和打怪。
/// </summary>
internal partial class HandleBt
{
	/// <summary>
	/// 获取MSSinfo。
	/// </summary>
	public static (bool live, CoordinateType coor) GetMSSinfo()
	{
		bool item = false;
		List<long> list = new List<long>();
		CoordinateType item2 = default(CoordinateType);
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		long num3 = (drv.ReadInt64(num + Address.地图结束2) - num2) / 24;
		if (num3 > 100)
		{
			return (live: item, coor: item2);
		}
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(drv.ReadInt64(num2 + i * 24) + 16) - 48;
			if (num4 != 0L && drv.ReadString(num4 + Address.名称偏移, 56).Contains("挖掘者闪闪明"))
			{
				list.Add(num4);
			}
		}
		if (list.Count > 0)
		{
			CoordinateType roleCoordinate = Data.GetRoleCoordinate();
			int num5 = int.MaxValue;
			foreach (long item3 in list)
			{
				CoordinateType objectCoordinate = Data.GetObjectCoordinate(item3);
				int num6 = RoleRunning.SPRT(roleCoordinate, objectCoordinate);
				if (num6 < num5)
				{
					num5 = num6;
					item2 = objectCoordinate;
				}
			}
			item = true;
		}
		return (live: item, coor: item2);
	}

		/// <summary>6.16 C983E907：特定地图房间不选怪。</summary>
	public static bool SuppressMonsterPointerSelect()
	{
		Global.g_CurMapCode = Data.GetMapCode();
		if (Global.g_CurMapCode != 100004137 && Global.g_CurMapCode != 100004136)
		{
			return false;
		}
		int mapCode = Data.GetMapCode();
		CoordinateType room = Data.GetCurrentRoomCoordinate();
		if (mapCode == 100004137)
		{
			if ((room.X == 2 && room.Y == 0)
				|| (room.X == 1 && room.Y == 0)
				|| (room.X == 1 && room.Y == 1)
				|| (room.X == 0 && room.Y == 0)
				|| (room.X == 0 && room.Y == 1))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 是否放弃当前副本（直接 F12 回城，不按 F10 再次挑战）。
	/// 对齐 6.16 E6322885 的 F10/F12 分支：疲劳≤阈值、材料不足、g_OrdinaryOnepOne、周本 100004193/100004194、
	/// 或等级 110 且名望 &lt; 22776 时 F12；等级 115 不再一律 F12（W49，满足副本逻辑可直接 F10 再次挑战）。
	/// W52：图内（PassRoom）不再因疲劳回城；W55 恢复结算时「疲劳≤阈值 → F12 回城」（图内仍不因疲劳 0 回城）。
	/// W61：每日畅玩 100005065 追加 oneday 判定（对齐样本 _8597368B：当天次数用完 → F12 回城）。
	/// </summary>
	private static bool ShouldAbandonDungeon(CancellationToken token)
	{
		// W61：每日畅玩副本 100005065 专用分支（样本 E6322885 的 flag）：
		// 当天次数用完（GetOnedayDungeonBinding 返回 mapCode=0）时 F12 回城，不再 F10 再次挑战。
		if (Global.g_CurMapCode == 100005065 && ShouldAbandonOnedayDungeon(token))
		{
			return true;
		}
		return ShouldAbandonDungeonCore(Data.GetCurrentPL(), Config.g_Fatigue, Global.g_isMaterialSufficient,
			Global.g_OrdinaryOnepOne, Global.g_CurMapCode, Data.GetRoleLevel(), Data.GetRoleFarm());
	}

	/// <summary>
	/// 每日畅玩副本（100005065）是否应放弃并回城（W61）。
	/// 逐条对齐 6.16 样本 <c>DailyTaskThread.Isd8</c>（_8597368B）：
	/// 开关关闭/取消 → false；商店窗口开着先 Esc；地图 100004131/100004137 → false；
	/// 游戏状态=2（选图界面）→ true；畅玩绑定 mapCode==0（当天次数用完/读取失败兜底）→ true；否则 false。
	/// </summary>
	internal static bool ShouldAbandonOnedayDungeon(CancellationToken token)
	{
		if (!Config.g_OnedayDungeon || token.IsCancellationRequested)
		{
			return false;
		}
		if (Data.IsOpenWindows(Address.商店ID))
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
		if (Global.g_CurMapCode == 100004131 || Global.g_CurMapCode == 100004137)
		{
			return false;
		}
		if (Data.GetGameStatus() == 2)
		{
			return true;
		}
		if (Data.GetOnedayDungeonBinding().mapCode == 0)
		{
			return true;
		}
		return false;
	}

	/// <summary>ShouldAbandonDungeon 的纯函数判定（W49 可静态自测）：true=F12 回城，false=F10 再次挑战。</summary>
	internal static bool ShouldAbandonDungeonCore(int currentPL, int fatigue, bool materialSufficient, bool ordinaryOnepOne,
		int mapCode, int level, int farm)
	{
		if (currentPL <= fatigue || !materialSufficient || ordinaryOnepOne)
		{
			return true;
		}
		if (mapCode == 100004193 || mapCode == 100004194)
		{
			return true;
		}
		if (level == 110 && farm < 22776)
		{
			return true;
		}
		return false;
	}

	/// <summary>WeChat 6.16 HandleBt.GetMonsterPointer（770070AF._36845790），字段与 IL 一致。</summary>
	[ThreadStatic] private static long _monsterPointerCache;
	[ThreadStatic] private static int _monsterPointerTick;
	[ThreadStatic] private static int _monsterPointerCode;

	/// <summary>
	/// 取当前锁定的怪物对象地址。
	/// 扫描口径是整张实体表：每项都要读 +16 的指针、+代码偏移、+名称字符串（<c>drv.ReadString</c> 最贵），
	/// 再叠加 <c>IsMapCombatMonsterEntity</c> 的若干次读，单次成本可达几十上百次 DMA 往返。
	/// 搬砖主循环每轮都要它，不缓存时一轮光是找怪就要上百毫秒，走位因此一顿一顿。
	/// 这里做 120ms 线程内缓存：一轮只扫一次，怪物增减最多晚 120ms 被感知。
	/// </summary>
	public static long GetMonsterPointer()
	{
		long ptr;
		BtMonsterSelector.Instance.TryGet(out ptr);
		return ptr;
	}

	/// <summary>选怪实现。由 <see cref="BtMonsterSelector"/> 调用，避免和 <see cref="GetMonsterPointer"/> 互相递归。</summary>
	internal static long ReadMonsterPointer()
	{
		if (SuppressMonsterPointerSelect())
		{
			return 0L;
		}
		// 增量校验：缓存目标还活着就逐轮复用（每次只需 2~4 次读），
		// 死了立刻重扫 —— 既不用每轮全表扫，也不会出现「怪已经死了还对着空气按 120ms」的卡顿。
		if (_monsterPointerCache > 0L && _monsterPointerCode != 0 && IsCachedMonsterAlive(_monsterPointerCache))
		{
			return _monsterPointerCache;
		}
		int now = Environment.TickCount;
		if (_monsterPointerTick != 0 && (uint)(now - _monsterPointerTick) < 120)
		{
			return _monsterPointerCache;
		}
		_monsterPointerCache = GetMonsterPointerCore();
		_monsterPointerCode = _monsterPointerCache > 0L ? drv.ReadInt(_monsterPointerCache + Address.代码偏移) : 0;
		_monsterPointerTick = now;
		return _monsterPointerCache;
	}

	/// <summary>缓存目标是否仍是活着的战斗怪（代码未变 + 阵营/血量判定通过）。</summary>
	private static bool IsCachedMonsterAlive(long ptr)
	{
		if (ptr <= 0x10000L)
		{
			return false;
		}
		if (drv.ReadInt(ptr + Address.代码偏移) != _monsterPointerCode)
		{
			return false;
		}
		return Data.IsMapCombatMonsterEntity(ptr);
	}

	private static long GetMonsterPointerCore()
	{
		long[] array = new long[0];
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		int num3 = (int)(drv.ReadInt64(num + Address.地图结束2) - num2) / 24;
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(num2 + i * 24 + 16) - 48;
			if (num4 <= 0)
			{
				continue;
			}
			int objectCode = drv.ReadInt(num4 + Address.代码偏移);
			// 原来这里对每个实体调两次 IsMapCombatMonsterEntity，且先读名字再判断是否怪物。
			// 改名判定挪到后面：非怪物实体只花 2 次读（代码 + 阵营/血量）就 continue，
			// 省掉 ReadString 和重复判定——实体表几十项时这是扫描成本的大头。
			bool isCombatMonster = Data.IsMapCombatMonsterEntity(num4);
			if (objectCode == 109124255 && isCombatMonster)
			{
				return num4;
			}
			if (!isCombatMonster)
			{
				continue;
			}
			string text = drv.ReadString(num4 + Address.名称偏移) ?? "";
			switch (objectCode)
			{
			case 109017718:
				return num4;
			case 109017972:
				return num4;
			}
			if (text.Contains("领主") && Data.IsBOSSRoom() && Global.g_CurMapCode != 100005014)
			{
				return num4;
			}
			array = DRV.AddBytes(array, new long[1] { num4 });
		}
		CoordinateType roleCoordinate = Data.GetRoleCoordinate();
		long result = 0L;
		int num9 = int.MaxValue;
		foreach (long num10 in array)
		{
			CoordinateType objectCoordinate = Data.GetObjectCoordinate(num10);
			int num11 = RoleRunning.SPRT(roleCoordinate, objectCoordinate);
			if (num11 < num9)
			{
				num9 = num11;
				result = num10;
			}
		}
		return result;
	}

}
