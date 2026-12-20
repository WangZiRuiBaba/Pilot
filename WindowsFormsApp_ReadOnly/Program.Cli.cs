using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;
using WindowsFormsApp_ReadOnly.Window;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// 命令行检表、dump 和走路测试。
/// </summary>
internal static partial class Program
{

	/// <summary>
	/// 尝试运行检查表。
	/// </summary>
	private static bool TryRunCheckTable()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		int num = -1;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--checktable", StringComparison.OrdinalIgnoreCase))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		string text = ((num + 1 < commandLineArgs.Length && !commandLineArgs[num + 1].StartsWith("--")) ? commandLineArgs[num + 1] : null);
		bool flag = false;
		try
		{
			flag = Address.LoadAddressFromFile(text);
		}
		catch (Exception ex)
		{
			Log("checktable FAIL: " + ex.Message);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("UseQpCard=" + Login.UseQpCard + "（False = 本地模式，不联网/不要卡密）");
		stringBuilder.AppendLine("ok=" + flag);
		stringBuilder.AppendLine("table=" + (text ?? ("(默认 " + AppDomain.CurrentDomain.BaseDirectory + "AddressData.txt)")));
		try
		{
			Type typeFromHandle = typeof(Address);
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.Public);
			int num2 = 0;
			int num3 = 0;
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (!(fieldInfo.FieldType != typeof(long)))
				{
					num3++;
					if (Convert.ToInt64(fieldInfo.GetValue(null)) != 0)
					{
						num2++;
					}
				}
			}
			stringBuilder.AppendLine("long字段: 非零 " + num2 + " / 共 " + num3);
			string[] array2 = new string[16]
			{
				"人物基址", "角色基址", "背包基址", "商店基址", "城镇首", "城镇尾", "名称偏移", "代码偏移", "满血偏移", "地图偏移",
				"当前血量", "角色指针基址", "物品栏偏移", "房间偏移", "顺图偏移", "类型偏移"
			};
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				FieldInfo field = typeFromHandle.GetField(text2, BindingFlags.Static | BindingFlags.Public);
				stringBuilder.AppendLine(text2 + "=0X" + ((field == null) ? (-1) : Convert.ToInt64(field.GetValue(null))).ToString("X"));
			}
		}
		catch (Exception ex2)
		{
			stringBuilder.AppendLine("反射统计失败: " + ex2.Message);
		}
		try
		{
			string text3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "checktable.txt");
			File.WriteAllText(text3, stringBuilder.ToString(), Encoding.UTF8);
			Log("checktable -> " + text3 + " ok=" + flag);
		}
		catch (Exception ex3)
		{
			Log("checktable 写文件失败: " + ex3.Message);
		}
		return true;
	}

	/// <summary>
	/// 尝试运行转储全部。
	/// </summary>
	private static bool TryRunDumpAll()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		int num = -1;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--dumpall", StringComparison.OrdinalIgnoreCase))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		int result = 0;
		for (int j = 1; j < commandLineArgs.Length - 1; j++)
		{
			if (string.Equals(commandLineArgs[j], "--pid", StringComparison.OrdinalIgnoreCase))
			{
				int.TryParse(commandLineArgs[j + 1], out result);
			}
		}
		if (result <= 0)
		{
			Process[] processesByName = Process.GetProcessesByName("vmware-vmx");
			if (processesByName.Length != 0)
			{
				result = processesByName[0].Id;
			}
		}
		StringBuilder sb = new StringBuilder();
		Action<string> action = delegate(string t)
		{
			sb.AppendLine(t);
		};
		try
		{
			bool flag = Address.LoadAddressFromFile();
			action("table ok=" + flag + "  人物基址=0X" + Address.人物基址.ToString("X") + "  地图偏移=0X" + Address.地图偏移.ToString("X"));
			action("vmPid=" + result);
			DRV instance = DRV.Instance;
			if (!instance.ConnectDMA(result, 0))
			{
				action("ConnectDMA 失败");
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				action("SetProcess 失败");
			}
			else
			{
				action("GetRoleCoordinate = " + Data.GetRoleCoordinate().ToString());
				action("GetCurrentRoomCoordinate = " + Data.GetCurrentRoomCoordinate().ToString());
				action("GetBossCoordinate = " + Data.GetBossCoordinate().ToString());
				for (int num2 = 0; num2 < 4; num2++)
				{
					action("GetDoorCoordinate(" + num2 + ") = " + Data.GetDoorCoordinate(num2).ToString());
				}
				action("GetGameStatus=" + Data.GetGameStatus() + " GetRoomStatus=" + Data.GetRoomStatus() + " 大区=" + Data.GetBigTownArea() + " 小区=" + Data.GetSmallTownArea() + " 地图名=" + Data.GetMapName() + " 地图码=" + Data.GetMapCode());
				action("GetNearestPassDoorCoordinate = " + Data.GetNearestPassDoorCoordinate().ToString());
				action("CountLiveMonsters = " + Data.CountLiveMonsters());
				action("GetMonsterPointer = 0X" + HandleBt.GetMonsterPointer().ToString("X"));
				action("IsOpenDoor=" + Data.IsOpenDoor() + " IsBOSSRoom=" + Data.IsBOSSRoom() + " IsPassGame=" + Data.IsPassGame() + " IsTown=" + Data.IsTown() + " 传送阵窗口=" + Data.IsOpenWindows(Address.传送阵ID));
				action("血量=" + Data.GetRoleBlood() + "/" + Data.GetRoleMaxBlood() + " 等级=" + Data.GetRoleLevel() + " 疲劳=" + Data.GetCurrentPL() + "/" + Data.GetMaximumPL());
				long rolePointer = Data.GetRolePointer();
				long rolePtr = Data.GetRolePtr();
				long roomDatPointer = Data.GetRoomDatPointer();
				action("GetRolePointer=0X" + rolePointer.ToString("X") + " GetRolePtr=0X" + rolePtr.ToString("X") + " roomDat=0X" + roomDatPointer.ToString("X"));
				long num3 = instance.ReadInt64(rolePointer + Address.地图偏移);
				long num4 = instance.ReadInt64(num3 + Address.地图开始2);
				long num5 = instance.ReadInt64(num3 + Address.地图结束2);
				action("map=0X" + num3.ToString("X") + " start=0X" + num4.ToString("X") + " end=0X" + num5.ToString("X"));
				if (num4 > 65536 && num5 > num4)
				{
					int num6 = (int)((num5 - num4) / 24);
					action("实体数=" + num6);
					for (int num7 = 0; num7 < num6 && num7 < 60; num7++)
					{
						long num8 = num4 + num7 * 24;
						long num9 = instance.ReadInt64(num8 + 16) - 48;
						long num10 = instance.ReadInt64(instance.ReadInt64(num8) + 16) - 48;
						if (num9 <= 65536)
						{
							action("  [" + num7 + "] obj=空");
							continue;
						}
						int num11 = instance.ReadInt(num9 + Address.类型偏移);
						int num12 = instance.ReadInt(num9 + Address.阵营偏移);
						int num13 = instance.ReadInt(num9 + Address.怪物血量);
						string text = instance.ReadString(num9 + Address.名称偏移, 56);
						CoordinateType objectCoordinate = Data.GetObjectCoordinate(num9);
						action("  [" + num7 + "] 类型=0X" + num11.ToString("X") + " 阵营=" + num12 + " 血量=" + num13 + " 名称=" + text + " 坐标=" + objectCoordinate.ToString() + " | B:类型=0X" + instance.ReadInt(num10 + Address.类型偏移).ToString("X") + " 名称=" + instance.ReadString(num10 + Address.名称偏移, 32));
					}
				}
				instance.ReleaseDMA();
			}
		}
		catch (Exception ex)
		{
			action("EX: " + ex);
		}
		try
		{
			string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dumpall.txt");
			File.WriteAllText(text2, sb.ToString(), Encoding.UTF8);
			Log("dumpall -> " + text2);
		}
		catch (Exception ex2)
		{
			Log("dumpall 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>
	/// 扫描「疑似组队状态」槽位：角色结构里所有「指针 → +32 → int(0..64)」的位置。
	/// </summary>
	/// <remarks>
	/// 用法：<c>Pilot.exe --teamstate [--pid 25320]</c> 生成 teamstate_时间戳.txt；
	/// 组队前后各跑一次，再 <c>Pilot.exe --teamstate-diff</c> 对比出真正那个偏移。
	/// </remarks>
	private static bool TryRunTeamState()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool scan = false;
		bool diff = false;
		int vmPid = 0;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--teamstate", StringComparison.OrdinalIgnoreCase))
			{
				scan = true;
			}
			else if (string.Equals(commandLineArgs[i], "--teamstate-diff", StringComparison.OrdinalIgnoreCase))
			{
				diff = true;
			}
			else if (string.Equals(commandLineArgs[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < commandLineArgs.Length)
			{
				int.TryParse(commandLineArgs[++i], out vmPid);
			}
		}

		if (!scan && !diff)
		{
			return false;
		}

		if (diff)
		{
			try
			{
				string[] files = Directory.GetFiles(Environment.CurrentDirectory, "teamstate_*.txt");
				Array.Sort(files, StringComparer.Ordinal);
				if (files.Length < 2)
				{
					Console.WriteLine("需要至少两份 teamstate_*.txt；当前 " + files.Length + " 份。组队前跑一次 --teamstate，组队后再跑一次。");
					return true;
				}

				string a = files[files.Length - 2];
				string b = files[files.Length - 1];
				List<string> changes = TeamStateScan.Diff(
					TeamStateScan.ParseDump(File.ReadAllText(a)),
					TeamStateScan.ParseDump(File.ReadAllText(b)));
				Console.WriteLine($"差分 {Path.GetFileName(a)} → {Path.GetFileName(b)}：{changes.Count} 处");
				foreach (string line in changes)
				{
					Console.WriteLine("  " + line);
				}

				Console.WriteLine("→ 改动的槽位里，值等于队伍人数（或 11=申请中）且组队后非 0 的那个就是组队状态偏移。");
			}
			catch (Exception ex)
			{
				Console.WriteLine("差分失败：" + ex.Message);
			}

			return true;
		}

		if (vmPid <= 0)
		{
			Process[] vmware = Process.GetProcessesByName("vmware-vmx");
			if (vmware.Length != 0)
			{
				vmPid = vmware[0].Id;
			}
		}

		try
		{
			bool tableOk = Address.LoadAddressFromFile();
			Console.WriteLine("=== 组队状态偏移候选扫描 ===");
			Console.WriteLine($"地址表={tableOk}  vmPid={vmPid}");
			DRV instance = DRV.Instance;
			if (!instance.ConnectDMA(vmPid, 0))
			{
				Console.WriteLine("ConnectDMA 失败");
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				Console.WriteLine("SetProcess 失败（来宾里没开 DNF？）");
			}
			else
			{
				List<TeamStateSlot> slots = TeamStateScan.Scan(out string detail);
				Console.WriteLine("扫描：" + detail);
				foreach (TeamStateSlot slot in slots)
				{
					Console.WriteLine($"  0X{slot.Offset:X} = {slot.Value}");
				}

				string path = TeamStateScan.Save(slots, Environment.CurrentDirectory);
				Console.WriteLine("已写 " + Path.GetFileName(path) + "（组队后再跑一次 --teamstate，然后 --teamstate-diff）");
				instance.ReleaseDMA();
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("EX: " + ex);
		}

		return true;
	}

	/// <summary>
	/// 打印当前地图的全部身份信息：编码、名称、区域、房间、角色坐标与指针链健康度。
	/// </summary>
	/// <remarks>用法：<c>Pilot.exe --map [--pid 25320]</c>；结果同时写 map.txt。</remarks>
	private static bool TryRunMap()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool hit = false;
		int vmPid = 0;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--map", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(commandLineArgs[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < commandLineArgs.Length)
			{
				int.TryParse(commandLineArgs[++i], out vmPid);
			}
		}
		if (!hit)
		{
			return false;
		}
		if (vmPid <= 0)
		{
			Process[] vmware = Process.GetProcessesByName("vmware-vmx");
			if (vmware.Length != 0)
			{
				vmPid = vmware[0].Id;
			}
		}
		StringBuilder sb = new StringBuilder();
		Action<string> action = delegate(string t)
		{
			sb.AppendLine(t);
			Console.WriteLine(t);
		};
		try
		{
			bool tableOk = Address.LoadAddressFromFile();
			action("=== Pilot 地图信息 ===");
			action($"地址表={tableOk}  副本编号键=0X{Address.副本编号:X}  副本名称键=0X{Address.副本名称:X}");
			action($"vmPid={vmPid}");
			DRV instance = DRV.Instance;
			if (!instance.ConnectDMA(vmPid, 0))
			{
				action("ConnectDMA 失败");
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				action("SetProcess 失败（来宾里没开 DNF？）");
			}
			else
			{
				int status = Data.GetGameStatus();
				action($"游戏状态={status}({GameStatusText(status)})  房间状态={Data.GetRoomStatus()}");
				action($"地图码={Data.GetMapCode()}");
				action($"地图名={Data.GetMapName()}");
				action($"大区={Data.GetBigTownArea()}  小区={Data.GetSmallTownArea()}");
				action($"房间坐标={Data.GetCurrentRoomCoordinate()}  BOSS房={Data.GetBossCoordinate()}");
				CoordinateType role = Data.GetRoleCoordinate();
				action($"角色坐标={role}  坐标可信={Data.IsPlausibleRoleCoordinate(role)}");
				long rolePtr = Data.GetRolePointer();
				long roomPtr = Data.GetRoomDatPointer();
				long mapPtr = rolePtr > 0x10000L ? instance.ReadInt64(rolePtr + Address.地图偏移) : 0L;
				action($"rolePtr=0X{rolePtr:X}  房间指针=0X{roomPtr:X}  地图指针=0X{mapPtr:X}");
				action($"活怪={Data.CountLiveMonsters()}  怪物指针=0X{HandleBt.GetMonsterPointer():X}");
				instance.ReleaseDMA();
			}
		}
		catch (Exception ex)
		{
			action("EX: " + ex);
		}
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "map.txt");
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			Log("map -> " + path);
		}
		catch (Exception ex2)
		{
			Log("map 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>
	/// 扫一遍窗口表：列出当前「有实例」的全部窗口编号，并标出随风表里还没登记的那些。
	/// </summary>
	/// <remarks>
	/// 用法：<c>Pilot.exe --scan-windows [--pid 25320]</c>；结果同时写 windows.txt。
	/// 用途：现场开一次组队申请 / 队伍信息 / 未央创建队伍界面，跑一次，输出里新冒出来的「未知(0x…)」
	/// 就是样本团队功能缺的那几个窗口键 —— 存进随风表即可，不用改代码。
	/// </remarks>
	private static bool TryRunScanWindows()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool hit = false;
		int vmPid = 0;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--scan-windows", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(commandLineArgs[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < commandLineArgs.Length)
			{
				int.TryParse(commandLineArgs[++i], out vmPid);
			}
		}
		if (!hit)
		{
			return false;
		}
		if (vmPid <= 0)
		{
			Process[] vmware = Process.GetProcessesByName("vmware-vmx");
			if (vmware.Length != 0)
			{
				vmPid = vmware[0].Id;
			}
		}
		StringBuilder sb = new StringBuilder();
		Action<string> action = delegate(string t)
		{
			sb.AppendLine(t);
			Console.WriteLine(t);
		};
		try
		{
			bool tableOk = Address.LoadAddressFromFile();
			action("=== Pilot 窗口表扫描 ===");
			action($"地址表={tableOk}  商店基址键=0X{Address.商店基址:X}  列表头偏移=0X{Address.窗口数量:X}  vmPid={vmPid}");
			DRV instance = DRV.Instance;
			if (!instance.ConnectDMA(vmPid, 0))
			{
				action("ConnectDMA 失败");
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				action("SetProcess 失败（来宾里没开 DNF？）");
			}
			else
			{
				System.Collections.Generic.Dictionary<int, string> known = WindowProbe.KnownIds();
				string detail;
				System.Collections.Generic.List<int> open = WindowProbe.ScanOpenIds(out detail);
				action("扫描：" + (detail ?? "无诊断"));
				action("开着的窗口 " + open.Count + " 个：");
				foreach (int id in open)
				{
					action("  " + WindowProbe.Describe(id, known));
				}
				System.Collections.Generic.List<int> unknown = WindowProbe.UnknownIds(open, known);
				action("其中随风表未登记 " + unknown.Count + " 个：");
				foreach (int id in unknown)
				{
					action("  0X" + id.ToString("X"));
				}
				if (unknown.Count > 0)
				{
					action("→ 把这些编号和当时开着的界面记下来，填进随风表就能当窗口键用。");
				}
				action("──────────────");
				action("模式=" + DungeonRunnerTable.Describe(Global.g_ThreadID) + "  圆桌=" + (Config.g_RoundTableEnabled ? "开" : "关"));
				action("队伍=" + TeamProbe.Describe());
				action("团队四键=" + TeamWindowKeys.DescribeAll() + "（已配置 " + TeamWindowKeys.ConfiguredCount + "/4）");
				instance.ReleaseDMA();
			}
		}
		catch (Exception ex)
		{
			action("EX: " + ex);
		}
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "windows.txt");
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			Log("windows -> " + path);
		}
		catch (Exception ex2)
		{
			Log("windows 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>游戏状态码转中文。</summary>
	private static string GameStatusText(int status)
	{
		return status switch
		{
			0 => "角色选择",
			1 => "城镇",
			2 => "地图选择",
			3 => "副本中",
			5 => "频道切换/加载",
			19 => "上票场景",
			_ => "未知",
		};
	}

	/// <summary>
	/// 尝试运行WalkTest。
	/// </summary>
	private static bool TryRunWalkTest()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		int num = -1;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--walktest", StringComparison.OrdinalIgnoreCase))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		int result = 0;
		for (int j = 1; j < commandLineArgs.Length - 1; j++)
		{
			if (string.Equals(commandLineArgs[j], "--pid", StringComparison.OrdinalIgnoreCase))
			{
				int.TryParse(commandLineArgs[j + 1], out result);
			}
		}
		if (result <= 0)
		{
			Process[] processesByName = Process.GetProcessesByName("vmware-vmx");
			if (processesByName.Length != 0)
			{
				result = processesByName[0].Id;
			}
		}
		StringBuilder sb = new StringBuilder();
		Action<string> action = delegate(string t)
		{
			sb.AppendLine(t);
		};
		try
		{
			action("table ok=" + Address.LoadAddressFromFile());
			DRV instance = DRV.Instance;
			int num2 = 0;
			foreach (VirtualMachine item in VMware.GetAllVMInfo())
			{
				if (item.PID == result)
				{
					num2 = item.VNCPort;
					break;
				}
			}
			action("vmPid=" + result + " vncPort=" + num2);
			if (num2 <= 0)
			{
				action("未取到 VNC 端口，无法标定走位");
			}
			else
			{
				KernelKeyMouse.VmPid = result;
				HookKeyMouse.VmPid = result;
				// --vnc：强制走 VNC 直连，跳过"天猫内核/Hook 假成功"。
				// 起因：restrict_backdoor="TRUE" 时 KernelKeyMouse.Connect 仍能连上管道并通过 QueryStatus，
				// 但它 hook 不上 vmx 的输入函数，帧被吞 → 表现为"连接成功、按键发出、guest 内角色一动不动"。
				bool forceVnc = false;
				for (int vi = 1; vi < commandLineArgs.Length; vi++)
				{
					if (string.Equals(commandLineArgs[vi], "--vnc", StringComparison.OrdinalIgnoreCase))
					{
						forceVnc = true;
						break;
					}
				}
				string[] kmArgs = new string[2] { "localhost", num2.ToString() };
				bool flag = forceVnc ? SimulatedKeyMouse.ConnectVncOnly(kmArgs) : SimulatedKeyMouse.Connect(0, kmArgs);
				action("vnc=" + forceVnc + " hookCanUse=" + HookKeyMouse.CanUse() + " hookReady=" + HookKeyMouse.IsReady + " hookErr=" + HookKeyMouse.LastErrorText);
				action("键鼠连接=" + flag);
			}
			if (!instance.ConnectDMA(result, 0))
			{
				action("ConnectDMA 失败");
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				action("SetProcess 失败");
			}
			else
			{
				action("游戏状态=" + Data.GetGameStatus() + " 地图=" + Data.GetMapName() + " 方框提示=" + Data.IsOpenWindows(Address.方框提示偏移_2) + " 聊天=" + Data.Ischat());
				string text = null;
				int result2 = 1200;
				for (int num3 = 1; num3 < commandLineArgs.Length - 1; num3++)
				{
					if (string.Equals(commandLineArgs[num3], "--press", StringComparison.OrdinalIgnoreCase))
					{
						text = commandLineArgs[num3 + 1];
					}
					if (string.Equals(commandLineArgs[num3], "--ms", StringComparison.OrdinalIgnoreCase))
					{
						int.TryParse(commandLineArgs[num3 + 1], out result2);
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					Keys key = Keys.None;
					if (text.Equals("Up", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Up;
					}
					else if (text.Equals("Down", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Down;
					}
					else if (text.Equals("Left", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Left;
					}
					else if (text.Equals("Right", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Right;
					}
					else if (text.Equals("Escape", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Escape;
					}
					else if (text.Equals("M", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.M;
					}
					else if (text.Equals("I", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.I;
					}
					else if (text.Equals("KeyX", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.X;
					}
					else if (text.Equals("Space", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Space;
					}
					else if (text.Equals("KeyC", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.C;
					}
					else if (text.Equals("KeyZ", StringComparison.OrdinalIgnoreCase))
					{
						key = Keys.Z;
					}
					CoordinateType roleCoordinate = Data.GetRoleCoordinate();
					RoleRunning.Release();
					RoleRunning.Down(key);
					Thread.Sleep(Math.Max(100, result2));
					RoleRunning.Up(key);
					Thread.Sleep(400);
					CoordinateType roleCoordinate2 = Data.GetRoleCoordinate();
					action($"长按 {text} {result2}ms：前=({roleCoordinate.X},{roleCoordinate.Y}) 后=({roleCoordinate2.X},{roleCoordinate2.Y}) Δ=({roleCoordinate2.X - roleCoordinate.X},{roleCoordinate2.Y - roleCoordinate.Y})");
					RoleRunning.Release();
					instance.ReleaseDMA();
				}
				else
				{
					Keys[] array = new Keys[4]
					{
						Keys.Up,
						Keys.Down,
						Keys.Left,
						Keys.Right
					};
					string[] array2 = new string[4] { "Up", "Down", "Left", "Right" };
					for (int num4 = 0; num4 < 2; num4++)
					{
						for (int num5 = 0; num5 < 4; num5++)
						{
							RoleRunning.Release();
							Thread.Sleep(200);
							CoordinateType roleCoordinate3 = Data.GetRoleCoordinate();
							RoleRunning.Release();
							RoleRunning.Down(array[num5]);
							Thread.Sleep(400);
							RoleRunning.Up(array[num5]);
							Thread.Sleep(300);
							CoordinateType roleCoordinate4 = Data.GetRoleCoordinate();
							action($"[轮{num4 + 1}] {array2[num5],-5} 前=({roleCoordinate3.X},{roleCoordinate3.Y}) 后=({roleCoordinate4.X},{roleCoordinate4.Y}) Δ=({roleCoordinate4.X - roleCoordinate3.X},{roleCoordinate4.Y - roleCoordinate3.Y})");
						}
					}
					RoleRunning.Release();
					instance.ReleaseDMA();
				}
			}
		}
		catch (Exception ex)
		{
			action("异常: " + ex.Message);
		}
		try
		{
			string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "walktest.txt");
			File.WriteAllText(text2, sb.ToString(), Encoding.UTF8);
			Log("walktest -> " + text2);
		}
		catch (Exception ex2)
		{
			Log("walktest 写文件失败: " + ex2.Message);
		}
		return true;
	}
}
