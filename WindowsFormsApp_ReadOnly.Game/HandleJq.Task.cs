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
/// 任务状态、对话和技能学习。
/// </summary>
internal partial class HandleJq
{

	/// <summary>
	/// 完成The主任务s。
	/// </summary>
	/// <param name="token">取消令牌，线程停止时用来打断等待。</param>
	private static void CompleteTheMainQuests(CancellationToken token)
	{
		Log.ToMainSuccess("⚠️ 当前任务等级小于角色等级，跳过任务，执行最新任务！");
		while (!Data.IsOpenWindows(Address.任务窗口ID) && !token.IsCancellationRequested)
		{
			SimulatedKeyMouse.MouseClick(GameCoor.任务_主线任务, MouseButton.Left, 30, 1000);
		}
		SimulatedKeyMouse.MouseClick(GameCoor.任务_完成任务, MouseButton.Left, 30, 500);
		SimulatedKeyMouse.KeyPress(Keys.Space);
	}

	/// <summary>
	/// Chat处理。
	/// </summary>
	public static void ChatHandle(TaskType task)
	{
		if (Data.IsOpenWindows(Address.单人司南窗口))
		{
			SimulatedKeyMouse.KeyPress(Keys.Left, 300);
			SimulatedKeyMouse.KeyPress(Keys.Return);
			return;
		}
		if (Data.GetGameStatus() == 1)
		{
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
			SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		}
		SimulatedKeyMouse.KeyPress(Keys.Escape, 500);
		SimulatedKeyMouse.KeyPress(Keys.Space, 500);
	}

	/// <summary>
	/// 获取任务状态。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	private static int GetTaskStatus(int code)
	{
		long num = drv.ReadInt64(Address.任务基址);
		long num2 = drv.ReadInt64(num + Address.已接任务首地址);
		long num3 = (drv.ReadInt64(num + Address.已接任务尾地址) - num2) / 16;
		int[] array = new int[3];
		for (int i = 0; i < num3; i++)
		{
			long memoryAddress = drv.ReadInt64(num2 + i * 16);
			if (drv.ReadInt(memoryAddress) == code)
			{
				int num4 = drv.ReadInt(num2 + i * 16 + 8);
				if (num4 < 512)
				{
					return num4;
				}
				if (num4 == 512)
				{
					return 1;
				}
				array[0] = num4 % 512;
				int num5 = num4 - array[0];
				if (num5 < 262144)
				{
					array[1] = num5 / 512;
					array[1] = num5 % 262144 / 512;
				}
				num5 -= array[0] * 512;
				if (num5 < 262144)
				{
					array[2] = 0;
					array[2] = num5 % 262144;
				}
				array.OrderByDescending((int x) => x).ToArray();
				if (array[0] == 0)
				{
					array[0] = 1;
				}
				return array[0];
			}
		}
		return -1;
	}

	/// <summary>
	/// 获取任务地图。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	private static int GetTaskMap(int code)
	{
		long num = drv.ReadInt64(Address.任务基址);
		long num2 = drv.ReadInt64(num + Address.已接任务首地址);
		long num3 = (drv.ReadInt64(num + Address.已接任务尾地址) - num2) / 16;
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(num2 + i * 16);
			if (drv.ReadInt(num4) == code)
			{
				long num5 = drv.ReadInt64(num4 + Address.任务副本);
				if (num5 == 0L)
				{
					return 0;
				}
				return drv.ReadInt(num5);
			}
		}
		return 0;
	}

	/// <summary>
	/// 获取任务Conditions。
	/// </summary>
	public static int GetTaskConditions(string conditions)
	{
		HashSet<string> obj = new HashSet<string> { "[meet npc]", "[seek n meet npc]", "[reach the range]", "[look cinematic]", "[question]", "[quest clear]" };
		HashSet<string> hashSet = new HashSet<string> { "[hunt monster]", "[hunt enemy]", "[condition under clear]", "[clear map]", "[question]", "[seeking]" };
		if (obj.Contains(conditions))
		{
			return 1;
		}
		if (hashSet.Contains(conditions))
		{
			return 2;
		}
		return 3;
	}

	/// <summary>
	/// 获取任务Hint。
	/// </summary>
	private static bool GetTaskHint()
	{
		byte[] array = drv.ReadBytes(drv.ReadInt64(Address.区域参数) + Address.任务区域 + 8, 1);
		if (array.Length != 0)
		{
			return array[0] == 0;
		}
		return false;
	}

	/// <summary>
	/// 获取任务。
	/// </summary>
	private static TaskType GetTask()
	{
		long num = drv.ReadInt64(Address.任务基址);
		long num2 = drv.ReadInt64(num + Address.全部任务首地址);
		long num3 = (drv.ReadInt64(num + Address.全部任务尾地址) - num2) / 8;
		TaskType result = default(TaskType);
		for (int i = 0; i < num3; i++)
		{
			long num4 = drv.ReadInt64(num2 + i * 8);
			if (drv.ReadInt(num4 + Address.任务类型) == 0)
			{
				if (drv.ReadInt(num4 + Address.任务大小) > 7)
				{
					result.Name = UnicodeToAnsi(drv.ReadBytes(drv.ReadInt64(num4 + 8), 52));
				}
				else
				{
					result.Name = UnicodeToAnsi(drv.ReadBytes(num4 + 8, 52));
				}
				result.Condition = UnicodeToAnsi(drv.ReadBytes(drv.ReadInt64(num4 + Address.任务条件), 52));
				result.Code = drv.ReadInt(num4);
				result.Level = drv.ReadInt(num4 + Address.任务等级);
				result.Map = GetTaskMap(result.Code);
				result.Region = GetTaskArea();
				Global.g_taskInfo.Code = result.Code;
				Global.g_taskInfo.Condition = result.Condition;
				Global.g_taskInfo.Level = result.Level;
				Global.g_taskInfo.Map = result.Map;
				Global.g_taskInfo.Name = result.Name;
				Global.g_taskInfo.Region = result.Region;
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// SP 阈值门（样本 SkillNameTable.cs:543-592 BE8F0296）：
	/// 等级+可用SP 不够时不开 K 窗口。SP = ReadInt32(ReadInt64(技能点数) + 技能SP点)。
	/// 表里没配这两个键或指针读不到时返回 true（保持旧行为，不误伤）。
	/// </summary>
	private static bool CanStudySkill()
	{
		if (Address.技能点数 <= 0 || Address.技能SP点 <= 0)
		{
			return true;
		}
		long skillPointsPtr = drv.ReadInt64(Address.技能点数);
		if (skillPointsPtr <= 0)
		{
			return true;
		}
		int sp = drv.ReadInt(skillPointsPtr + Address.技能SP点);
		int level = Global.g_roleInfo.Level;
		if (level <= 15 && sp >= 215) return true;
		if (level <= 17 && sp >= 385) return true;
		if (level <= 19 && sp >= 365) return true;
		if (level <= 21 && sp >= 415) return true;
		if (level <= 25 && sp >= 435) return true;
		if (level <= 27 && sp >= 600) return true;
		if (level <= 42 && sp >= 1000) return true;
		if (level <= 49 && sp >= 1000) return true;
		if (level <= 52 && sp >= 1000) return true;
		if (level <= 62 && sp >= 1500) return true;
		if (level > 62 && sp > 1000) return true;
		return false;
	}

	/// <summary>
	/// 技能Study。
	/// </summary>
	public static void SkillStudy()
	{
		if (!Data.IsOpenWindows(Address.技能学习提示ID))
		{
			return;
		}
		if (!CanStudySkill())
		{
			// SP 未达阈值：先不学，等 SP 攒够再开窗口（样本在菜单步骤里同样直接 return）
			return;
		}
		Log.ToMainSuccess("🔄 开始学习技能");
		SimulatedKeyMouse.KeyPress(Keys.K, 400);
		if (Data.IsOpenWindows(Address.技能学习窗口ID))
		{
			SimulatedKeyMouse.MouseClick(GameCoor.剧情_自动加点, MouseButton.Left, 30, 300, 2);
			SimulatedKeyMouse.MouseClick(GameCoor.剧情_技能流派, MouseButton.Left, 30, 300, 2);
			if (Global.g_roleInfo.Level >= 35)
			{
				SimulatedKeyMouse.MouseClick(GameCoor.剧情_技能流派, MouseButton.Left, 30, 300, 2);
			}
			SimulatedKeyMouse.MouseClick(new CoordinateType(505, 410), MouseButton.Left, 30, 300);
			SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
			SimulatedKeyMouse.KeyPress(Keys.Escape, 200);
			if (Data.IsOpenWindows(Address.菜单ID))
			{
				SimulatedKeyMouse.KeyPress(Keys.Escape);
			}
			SkillStart();
		}
	}

	/// <summary>
	/// 技能开始。
	/// </summary>
	private static void SkillStart()
	{
		long rolePointer = Data.GetRolePointer();
		if (rolePointer == 0L)
		{
			return;
		}
		for (int i = 0; i < 14; i++)
		{
			long num = drv.ReadInt64(drv.ReadInt64(rolePointer + Address.技能栏) + Address.技能栏偏移);
			long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 24) + 16) - 16;
			if (num2 == -16)
			{
				continue;
			}
			string text = drv.ReadString(drv.ReadInt64(num2 + 176));
			for (int j = 0; j < StorySkill.Length; j++)
			{
				if (text.Contains(StorySkill[j]))
				{
					CoordinateType statr = new CoordinateType(445 + i % 7 * 30, 576 - i / 7 * 30);
					CoordinateType end = new CoordinateType(495, 460);
					SimulatedKeyMouse.MouseDrag(statr, end);
				}
			}
		}
	}

	/// <summary>
	/// Unicode到Ansi。
	/// </summary>
	private static string UnicodeToAnsi(byte[] arr)
	{
		return Encoding.Unicode.GetString(arr).Split(default(char))[0];
	}
}
