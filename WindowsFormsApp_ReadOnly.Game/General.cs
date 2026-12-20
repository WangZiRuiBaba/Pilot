using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 通用工具类
/// 提供游戏自动化过程中的通用功能，包括线程识别、角色操作、物品拾取、窗口管理等
/// 回城选角和卡门超时分在 General.Town、General.Stuck。
/// </summary>
internal partial class General
{
	/// <summary>
	/// DMA 读取器实例
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 线程计数器（用于识别失败计数）
	/// </summary>
	public static int threadcont = 0;

	/// <summary>
	/// 技能按键映射数组（A, S, D, F, G, H, Q, W, E, R, T, Y）
	/// </summary>
	private static Keys[] skillCode = new Keys[12]
	{
		Keys.A,
		Keys.S,
		Keys.D,
		Keys.F,
		Keys.G,
		Keys.H,
		Keys.Q,
		Keys.W,
		Keys.E,
		Keys.R,
		Keys.T,
		Keys.Y
	};

	/// <summary>
	/// 技能使用计数（用于控制技能释放频率）
	/// </summary>
	private static int skillCount = 0;

	/// <summary>
	/// 获取线程ID（识别当前角色的刷图模式）
	/// </summary>
	/// <returns>
	/// 0 = 搬砖模式（BTWork）
	/// 1 = 剧情模式（JQWork）
	/// 2 = 未央模式（WYWork）
	/// -1 = 识别失败，停止自动化
	/// </returns>
	public static int GetThreadID()
	{
		threadcont++;
		// 如果连续10次识别失败，停止自动化
		if (threadcont == 10)
		{
			threadcont = 0;
			Log.ToMainError("识别不到当前角色的刷图模式，停止自动！", send: true);
			Log.StopAllThreads();
			return -1;
		}
		// 如果在大城镇区域126（未央），返回未央模式
		if (Data.GetBigTownArea() == 126)
		{
			return 2;
		}
		int roleLevel = Data.GetRoleLevel();
		(int, int) roseInfo = Data.GetRoseInfo(0);
		// 角色等级115，返回搬砖模式
		if (roleLevel == 115)
		{
			return 0;
		}
		// 角色等级大于111且开启一阶深渊且材料充足，返回搬砖模式
		if (roleLevel > 111 && Config.g_FirstTierAbyss && HandleBt.IsSufficient(100005014))
		{
			return 0;
		}
		// 角色等级大于109且满足特定条件，返回搬砖模式
		if (roleLevel > 109 && roseInfo.Item1 == 2680313 && roseInfo.Item2 - 1 <= Global.g_mapList.Length)
		{
			return 0;
		}
		// 默认返回剧情模式
		return 1;
	}

	/// <summary>
	/// 重置鼠标焦点
	/// 通过点击重置坐标来清除鼠标焦点状态
	/// </summary>
	public static void ResetFocus()
	{
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset0);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset0);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset1);
		SimulatedKeyMouse.MouseClick(GameCoordinate.reset1);
	}

	/// <summary>
	/// 释放第一个技能
	/// 按下Ctrl键后按右键释放技能
	/// </summary>
	public static void FirstSkills()
	{
		SimulatedKeyMouse.KeyPress(Keys.ControlKey);
		Thread.Sleep(800);
		SimulatedKeyMouse.KeyPress(Keys.Right);
	}

	/// <summary>
	/// 释放技能
	/// 从已冷却完成的技能中随机选择一个释放，如果连续3次都释放技能则返回X键（普通攻击）
	/// </summary>
	/// <returns>要按下的技能按键，如果没有可用技能则返回X键</returns>
	public static Keys ReleaseSkills()
	{
		// 如果连续释放技能3次，则返回X键（普通攻击）
		if (skillCount >= 3)
		{
			skillCount = 0;
			return Keys.X;
		}
		// 查找所有已冷却完成的技能
		List<int> list = new List<int>();
		for (int i = 0; i < 12; i++)
		{
			if (Data.IsSkillFinish(i))
			{
				list.Add(i);
			}
		}
		// 如果有可用技能，随机选择一个释放
		if (list.Count > 0)
		{
			skillCount++;
			int index = new Random().Next(0, list.Count);
			int num = list[index];
			return skillCode[num];
		}
		return Keys.X;
	}

	/// <summary>
	/// 获取地面物品指针
	/// 遍历地图对象列表，查找类型为289（地面物品）的对象，并返回距离角色最近的物品指针
	/// </summary>
	/// <returns>距离角色最近的物品指针，未找到返回0</returns>
	[ThreadStatic] private static long _goodsPointerCache;
	[ThreadStatic] private static int _goodsPointerTick;

	/// <summary>
	/// 取当前可拾取物品对象地址。
	/// 与 <see cref="HandleBt.GetMonsterPointer"/> 同一套实体表扫描口径，同样要逐项读指针/代码/名称，
	/// 单次成本几十到上百次 DMA 往返。主循环每轮都调，故做 120ms 线程内缓存。
	/// </summary>
	public static long GetGoodsPointer()
	{
		int now = Environment.TickCount;
		if (_goodsPointerTick != 0 && (uint)(now - _goodsPointerTick) < 120)
		{
			return _goodsPointerCache;
		}
		_goodsPointerCache = GetGoodsPointerCore();
		_goodsPointerTick = now;
		return _goodsPointerCache;
	}

	private static long GetGoodsPointerCore()
	{
		// 6.16 D82A73AD：深渊图未通关不捡物（100005014 / W32 搬砖目标 100005067）
		Global.g_CurMapCode = Data.GetMapCode();
		if ((Global.g_CurMapCode == 100005014 || Global.g_CurMapCode == 100005067) && !Data.IsAbyssFinalMapReadyForSettlement())
		{
			return 0L;
		}
		long[] array = new long[0];
		long num = drv.ReadInt64(Data.GetRolePointer() + Address.地图偏移);
		if (num == 0L)
		{
			return 0L;
		}
		long num2 = drv.ReadInt64(num + Address.地图开始2);
		int num3 = (int)(drv.ReadInt64(num + Address.地图结束2) - num2) / 24;
		// 遍历所有地图对象
		for (int i = 0; i < num3; i++)
		{
			long num4 = i * 24 + 16;
			long num5 = drv.ReadInt64(num2 + num4) - 48;
			if (num5 == 0L)
			{
				continue;
			}
			int num6 = drv.ReadInt(num5 + Address.类型偏移);
			CoordinateType objectCoordinate = Data.GetObjectCoordinate(num5);
			// 只处理类型289（地面物品）且坐标有效
			if (num6 != 289 || (objectCoordinate.X <= 0 && objectCoordinate.Y <= 0))
			{
				continue;
			}
			string text = drv.ReadString(drv.ReadInt64(num5 + Address.地面物品) + Address.物品名称, 66, goods: true);
			if (text == string.Empty)
			{
				continue;
			}
			// 检查是否在材料收集列表中（如果在列表中则跳过）
			for (int j = 0; j < Config.g_MaterialCollectionArray.Length; j++)
			{
				if (text.Equals(Config.g_MaterialCollectionArray[j]))
				{
					num5 = 0L;
					break;
				}
			}
			if (num5 != 0L)
			{
				array = DRV.AddBytes(array, new long[1] { num5 });
			}
		}
		// 计算距离角色最近的物品
		CoordinateType roleCoordinate = Data.GetRoleCoordinate();
		long result = 0L;
		int num7 = int.MaxValue;
		long[] array2 = array;
		foreach (long num8 in array2)
		{
			CoordinateType objectCoordinate2 = Data.GetObjectCoordinate(num8);
			int num9 = RoleRunning.SPRT(roleCoordinate, objectCoordinate2);
			if (num9 < num7)
			{
				num7 = num9;
				result = num8;
			}
		}
		return result;
	}

	/// <summary>
	/// 拾取物品
	/// 移动到物品位置并拾取，金币自动拾取，其他物品需要按X键
	/// </summary>
	/// <param name="goodPtr">物品指针</param>
	public static void PickUpItems(long goodPtr)
	{
		if (RoleRunning.Run(Data.GetObjectCoordinate(goodPtr), Fault.Goods) && Data.IsUnderGoods() && !Data.IsSpecifiedAction())
		{
			// 非金币物品需要按X键拾取
			if (!Data.GetObjectName(goodPtr, isGoods: true).Contains("金币"))
			{
				SimulatedKeyMouse.KeyPress(Keys.X);
			}
			Global.g_RoomTime = DateTime.Now;
		}
	}

	/// <summary>
	/// 通过游戏用于Print。
	/// </summary>
	public static void PassGameForPrint()
	{
		if (!Global.g_PassGamelog)
		{
			SimulatedKeyMouse.ReleaseAllKeys();
			// 更新总通关次数
			int num = AppConfig.Instance.ReadValue("Aggregate", 0);
			num++;
			AppConfig.Instance.WriteValue("Aggregate", num);
			string passGameTime = Data.GetPassGameTime();
			int passGameNumber = Data.GetPassGameNumber();
			int currentPL = Data.GetCurrentPL();
			int maximumPL = Data.GetMaximumPL();
			// 根据线程ID打印不同的日志格式
			if (Global.g_ThreadID == 0)
			{
				Log.ToMainInfo($"💯 通关[{Global.g_MapName} {passGameTime}] 今日[{passGameNumber}] 总计[{num}] 疲劳[{currentPL}/{maximumPL}]");
			}
			if (Global.g_ThreadID == 2)
			{
				Log.ToMainInfo($"💯 通关[{Global.g_MapName} {passGameTime}] 今日[{passGameNumber / 2}] 总计[{num}] 疲劳[{currentPL}/{maximumPL}]");
			}
			Global.g_PassGamelog = true;
		}
	}
}
