using System;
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
/// DMA、实体和房间探测。
/// </summary>
internal static partial class Program
{

	/// <summary>
	/// 尝试运行直接内存探测。
	/// </summary>
	private static bool TryRunDmaProbe()
	{
		string[] args = Environment.GetCommandLineArgs();
		bool hit = false;
		int vmPid = 0;
		bool noConnect = false;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--dma-probe", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int.TryParse(args[++i], out vmPid);
			}
			else if (string.Equals(args[i], "--no-connect", StringComparison.OrdinalIgnoreCase))
			{
				noConnect = true;
			}
		}
		if (!hit)
		{
			return false;
		}
		string report = DmaDiagnostics.RunProbe(vmPid, !noConnect, out bool ok);
		Console.OutputEncoding = Encoding.UTF8;
		Console.WriteLine(report);
		Console.WriteLine("CONNECT_OK=" + ok);
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dma_probe.txt");
			File.WriteAllText(path, report, Encoding.UTF8);
			Console.WriteLine("Wrote " + path);
		}
		catch
		{
		}
		return true;
	}

	/// <summary>
	/// 尝试运行Ent转储。
	/// </summary>
	private static bool TryRunEntDump()
	{
		string[] args = Environment.GetCommandLineArgs();
		int vmPid = 0; bool hit = false;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--entdump", StringComparison.OrdinalIgnoreCase)) hit = true;
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vmPid);
		}
		if (!hit) return false;
		StringBuilder sb = new StringBuilder();
		DRV drv = DRV.Instance;
		sb.AppendLine("table ok=" + Address.LoadAddressFromFile());
		if (!drv.ConnectDMA(vmPid, 0) || !drv.SetProcess("DNF.exe")) { sb.AppendLine("connect failed"); Console.Write(sb.ToString()); return true; }
		long role = drv.ReadInt64(Address.人物基址) - 48;
		int cx = role > 0 ? drv.ReadInt(role + 0xEF4) : 0;
		int cy = role > 0 ? drv.ReadInt(role + 0xEF8) : 0;
		sb.AppendLine($"role=0X{role:X} cur=({cx},{cy})");
		long map = role > 0 ? drv.ReadInt64(role + Address.地图偏移) : 0;
		long ms = map > 0 ? drv.ReadInt64(map + Address.地图开始2) : 0;
		long me = map > 0 ? drv.ReadInt64(map + Address.地图结束2) : 0;
		int cnt = (ms > 0 && me > ms) ? (int)((me - ms) / 24) : 0;
		sb.AppendLine($"map=0X{map:X} start=0X{ms:X} end=0X{me:X} cnt={cnt}");
		for (int i = 0; i < cnt && i < 5; i++)
		{
			long p2 = drv.ReadInt64(ms + i * 24 + 16);
			long ent = p2 - 0x30;
			if (ent <= 0) continue;
			sb.AppendLine($"--- e[{i}] node=0X{p2:X} ent=0X{ent:X} type={drv.ReadInt(ent + Address.类型偏移)}");
			for (int off = 0; off < 0x410; off += 4)
			{
				int v = drv.ReadInt(ent + off);
				if (v == 0) continue;
				if (off <= 0x400)
					sb.AppendLine($"  +0x{off:X3} = {v}");
			}
		}
		drv.ReleaseDMA();
		Console.Write(sb.ToString());
		try { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "entdump.txt"), sb.ToString(), Encoding.UTF8); } catch { }
		return true;
	}
	/// <summary>
	/// 尝试运行探测。
	/// </summary>
	private static bool TryRunProbe()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool flag = false;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--probe", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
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
			action("vmPid=" + result);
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
				long num = instance.ReadInt64(Address.人物基址);
				long rolePointer = Data.GetRolePointer();
				action($"人物基址槽=0X{Address.人物基址:X} R64=0X{num:X} role=0X{rolePointer:X}");
				action($"游戏状态={Data.GetGameStatus()} 副本编号={Data.GetMapCode()} 副本名=[{Data.GetMapName()}]");
				action($"等级={Data.GetRoleLevel()} 血={Data.GetRoleBlood()}/{Data.GetRoleMaxBlood()}");
				action($"疲劳={instance.ReadInt(Address.当前疲劳)}/{instance.ReadInt(Address.最大疲劳)}");
				action($"大区域={Data.GetBigTownArea()} 小区域={Data.GetSmallTownArea()}");
				long num2 = ((rolePointer > 0) ? instance.ReadInt64(rolePointer + Address.地图偏移) : 0);
				action($"role+地图偏移(0X{Address.地图偏移:X})=0X{num2:X}");
				CoordinateType coordinateType = ((rolePointer > 0) ? Data.GetObjectCoordinate(rolePointer) : default(CoordinateType));
				action($"对象坐标=({coordinateType.X},{coordinateType.Y})");
				CoordinateType roleCoordinate = Data.GetRoleCoordinate();
				action($"城镇静态坐标=({roleCoordinate.X},{roleCoordinate.Y})");
				if (rolePointer > 0)
				{
					action($"posA role+0xEF4={instance.ReadInt(rolePointer + 3828)} +0xEF8={instance.ReadInt(rolePointer + 3832)}");
					action($"posB role+0x484C={instance.ReadInt(rolePointer + 18508)} +0x4858={instance.ReadInt(rolePointer + 18520)} +0x485C={instance.ReadInt(rolePointer + 18524)}");
					action($"posBf role+0x4850={instance.ReadFloat(rolePointer + 18512)} +0x4854={instance.ReadFloat(rolePointer + 18516)}");
				}
				if (num2 > 0)
				{
					long num3 = instance.ReadInt64(num2 + Address.地图开始2);
					long num4 = instance.ReadInt64(num2 + Address.地图结束2);
					int num5 = (int)((num3 > 0 && num4 > num3) ? ((num4 - num3) / 24) : 0);
					action($"entity list start=0X{num3:X} end=0X{num4:X} count={num5}");
					action("hunt:");
					for (int num6 = 0; num6 < num5 && num6 < 4; num6++)
					{
						byte[] array = instance.ReadBytes(num3 + num6 * 24, 24);
						if (array != null)
						{
							action($"  node[{num6}] {BitConverter.ToInt64(array, 0):X} {BitConverter.ToInt64(array, 8):X} {BitConverter.ToInt64(array, 16):X}");
						}
					}
					for (int eA = 0; eA < num5 && eA < 20; eA++)
					{
						long eB = instance.ReadInt64(num3 + eA * 24 + 16);
						long eC = eB - 48L;
						if (eC <= 65536) continue;
						int eD = instance.ReadInt( eC + Address.类型偏移);
						int eE = instance.ReadInt( eC + Address.物品代码);
						string eF = instance.ReadString(eC + Address.名称偏移, 40);
						int eX = instance.ReadInt(eC + 3828);
						int eY = instance.ReadInt(eC + 3832);
						action($"  e[{eA}] ent=0X{eC:X} type={eD} code={eE} pos=({eX},{eY}) name=[{eF}]");
					}
					for (int num7 = 0; num7 < 2048; num7 += 8)
					{
						long num8 = instance.ReadInt64(num2 + num7);
						if (num8 <= 65536 || num8 > 140737488355327L)
						{
							continue;
						}
						for (int num9 = 0; num9 < 3; num9++)
						{
							long num10 = instance.ReadInt64(num8 + num9 * 8);
							if (num10 <= 65536 || num10 > 140737488355327L)
							{
								continue;
							}
							int num11 = instance.ReadInt(num10 + Address.类型偏移);
							if (num11 <= 0 || num11 > 5000)
							{
								continue;
							}
							string text = instance.ReadString(num10 + Address.名称偏移, 40);
							int num12 = 0;
							int num13 = 0;
							string text2 = text;
							foreach (char c in text2)
							{
								if (c == '\ufffd' || char.IsControl(c))
								{
									num13++;
								}
								else
								{
									num12++;
								}
							}
							if (text.Length != 0 && !((double)num12 < (double)text.Length * 0.7))
							{
								action($"  HIT map+0x{num7:X3} v=0X{num8:X} k={num9} obj=0X{num10:X} type={num11} name=[{text}]");
							}
						}
					}
					for (int num15 = 0; num15 < num5 && num15 < 40; num15++)
					{
						long num16 = instance.ReadInt64(num3 + num15 * 24);
						long num17 = ((num16 > 0) ? (instance.ReadInt64(num16 + 16) - 48) : 0);
						if (num17 <= 0)
						{
							action($"  [{num15}] ent=0");
							continue;
						}
						int num18 = instance.ReadInt(num17 + Address.类型偏移);
						int num19 = instance.ReadInt(num17 + Address.物品代码);
						string text3 = instance.ReadString(num17 + Address.名称偏移, 56);
						long num20 = instance.ReadInt64(num17 + Address.方向偏移);
						float num21 = ((num20 > 0) ? instance.ReadFloat(num20 + 32) : 0f);
						float num22 = ((num20 > 0) ? instance.ReadFloat(num20 + 36) : 0f);
						action($"  [{num15}] ent=0X{num17:X} type={num18} code={num19} name=[{text3}] dir=0X{num20:X} pos=({num21:0.#},{num22:0.#})");
					}
				}
				instance.ReleaseDMA();
			}
		}
		catch (Exception ex)
		{
			action("异常: " + ex);
		}
		Console.Write(sb.ToString());
		try
		{
			string text4 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "probe.txt");
			File.WriteAllText(text4, sb.ToString(), Encoding.UTF8);
			Log("probe -> " + text4);
		}
		catch (Exception ex2)
		{
			Log("probe 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>
	/// 尝试运行Goto。
	/// </summary>
	private static bool TryRunGoto()
	{
		string[] args = Environment.GetCommandLineArgs();
		int gx = 0, gy = 0, vmPid = 0, step = 160;
		bool hit = false;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--goto", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
				if (i + 2 < args.Length)
				{
					int.TryParse(args[++i], out gx);
					int.TryParse(args[++i], out gy);
				}
			}
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int.TryParse(args[++i], out vmPid);
			}
			else if (string.Equals(args[i], "--step", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int.TryParse(args[++i], out step);
			}
		}
		if (!hit) return false;
		StringBuilder sb = new StringBuilder();
		Action<string> add = delegate(string s) { sb.AppendLine(s); };
		try
		{
			add("table ok=" + Address.LoadAddressFromFile());
			DRV drv = DRV.Instance;
			if (!drv.ConnectDMA(vmPid, 0) || !drv.SetProcess("DNF.exe"))
			{
				add("connect/SetProcess failed pid=" + vmPid);
			}
			else
			{
				long role = drv.ReadInt64(Address.人物基址) - 48;
				add($"role=0X{role:X} target=({gx},{gy}) step={step}");
				for (int it = 0; it < 150 && role > 0; it++)
				{
					int cx = drv.ReadInt(role + 0xEF4);
					int cy = drv.ReadInt(role + 0xEF8);
					int dx = gx - cx;
					int dy = gy - cy;
					add($"it={it} cur=({cx},{cy}) d=({dx},{dy})");
					if (Math.Abs(dx) <= 2000 && Math.Abs(dy) <= 2000)
					{
						add("arrived");
						break;
					}
					int vk;
					if (Math.Abs(dx) >= Math.Abs(dy)) vk = ((dx > 0) ? 39 : 37);
					else vk = ((dy > 0) ? 40 : 38);
					SendKey(vmPid, vk, step);
					Thread.Sleep(60);
				}
			}
			drv.ReleaseDMA();
		}
		catch (Exception ex)
		{
			add("异常: " + ex);
		}
		Console.Write(sb.ToString());
		try
		{
			string outp = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "goto.txt");
			System.IO.File.WriteAllText(outp, sb.ToString(), System.Text.Encoding.UTF8);
			Log("goto -> " + outp);
		}
		catch (Exception ex2) { Log("goto 写文件失败: " + ex2.Message); }
		return true;
	}
	/// <summary>
	/// 尝试运行房间循环。
	/// </summary>
	private static bool TryRunRoomLoop()
	{
		string[] args = Environment.GetCommandLineArgs();
		int vmPid = 0, maxIter = 60, hold = 260;
		bool hit = false;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--roomloop", StringComparison.OrdinalIgnoreCase)) hit = true;
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vmPid);
			else if (string.Equals(args[i], "--iter", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out maxIter);
		}
		if (!hit) return false;
		StringBuilder sb = new StringBuilder();
		Action<string> add = delegate(string s) { sb.AppendLine(s); };
		try
		{
			DRV drv = DRV.Instance;
			add("table ok=" + Address.LoadAddressFromFile());
			if (!drv.ConnectDMA(vmPid, 0) || !drv.SetProcess("DNF.exe"))
			{
				add("connect failed pid=" + vmPid);
			}
			else
			{
				long role = drv.ReadInt64(Address.人物基址) - 48;
				add($"role=0X{role:X}");
				KeyPipeOpen(vmPid);
				ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
				for (int it = 0; it < maxIter && role > 0; it++)
				{
					long map = drv.ReadInt64(role + Address.地图偏移);
					if (map <= 0)
					{
						add($"it={it} town/invalid map");
						Thread.Sleep(300);
						continue;
					}
					long ms = drv.ReadInt64(map + Address.地图开始2);
					long me = drv.ReadInt64(map + Address.地图结束2);
					int cnt = (ms > 0 && me > ms) ? (int)((me - ms) / 24) : 0;
					int cx = drv.ReadInt(role + 0xEF4);
					int cy = drv.ReadInt(role + 0xEF8);
					int bestType = 0;
					int bx = 0, by = 0;
					long bestD = long.MaxValue;
					int bestPri = 9;
					for (int i = 0; i < cnt && i < 40; i++)
					{
						long p2 = drv.ReadInt64(ms + i * 24 + 16);
						long ent = p2 - 0x30;
						if (ent <= 0) continue;
						int ty = drv.ReadInt(ent + Address.类型偏移);
						if (ty == 273 || ty == 129) continue;
						int pri = (ty == 4129) ? 0 : 1;
						int ex = drv.ReadInt(ent + 0xEF4);
						int ey = drv.ReadInt(ent + 0xEF8);
						if (ex <= 0) continue;
						long d = (long)(ex - cx) * (ex - cx) + (long)(ey - cy) * (ey - cy);
						if (pri < bestPri || (pri == bestPri && d < bestD))
						{
							bestD = d;
							bx = ex; by = ey; bestType = ty; bestPri = pri;
						}
					}
					add($"it={it} cur=({cx},{cy}) cnt={cnt} target=({bx},{by}) type={bestType}");
					if (bestType == 0)
					{
						add("no target -> break");
						break;
					}
					int dx = bx - cx;
					int dy = by - cy;
					int vk = (Math.Abs(dx) >= Math.Abs(dy)) ? ((dx > 0) ? 39 : 37) : ((dy > 0) ? 40 : 38);
					if (Math.Abs(dx) <= 300 && Math.Abs(dy) <= 300)
					{
						if (bestType == 4129)
						{
							add("at door -> step in");
							SendKeyP(vk, 400);
							Thread.Sleep(600);
							continue;
						}
						add("arrived -> attack");
						for (int k = 0; k < 4; k++)
						{
							SendKeyP(88, 90);
							Thread.Sleep(140);
						}
						continue;
					}
					SendKeyP(vk, hold);
					Thread.Sleep(420);
				}
			}
			ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
			KeyPipeClose();
			drv.ReleaseDMA();
		}
		catch (Exception ex) { add("异常: " + ex); }
		Console.Write(sb.ToString());
		try
		{
			string outp = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roomloop.txt");
			System.IO.File.WriteAllText(outp, sb.ToString(), System.Text.Encoding.UTF8);
		}
		catch { }
		return true;
	}
	/// <summary>
	/// Ent位置Rank。
	/// </summary>
	private static int EntPosRank(int type)
	{
		if (type == 4129) return 0;
		if (type == 129) return 1;
		if (type == 273) return 3;
		return 2;
	}

	/// <summary>
	/// 尝试运行Ent位置。
	/// </summary>
	private static bool TryRunEntPos()
	{
		string[] args = Environment.GetCommandLineArgs();
		int vmPid = 0, len = 0x2000, vkMain = 39, hold = 500, presses = 2;
		bool hit = false, noInput = false;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--entpos", StringComparison.OrdinalIgnoreCase)) hit = true;
			else if (string.Equals(args[i], "--noinput", StringComparison.OrdinalIgnoreCase)) noInput = true;
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vmPid);
			else if (string.Equals(args[i], "--hold", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out hold);
			else if (string.Equals(args[i], "--vk", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vkMain);
			else if (string.Equals(args[i], "--press", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out presses);
			else if (string.Equals(args[i], "--len", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int tmp;
				if (int.TryParse(args[++i], out tmp) && tmp >= 0x400 && tmp <= 0x8000) len = tmp & ~3;
			}
		}
		if (!hit) return false;
		if (hold < 100) hold = 100;
		if (presses < 1) presses = 1;
		if (presses > 6) presses = 6;
		StringBuilder sb = new StringBuilder();
		Action<string> add = delegate(string s) { sb.AppendLine(s); };
		DRV drv = DRV.Instance;
		try
		{
			add("table ok=" + Address.LoadAddressFromFile());
			if (!drv.ConnectDMA(vmPid, 0) || !drv.SetProcess("DNF.exe"))
			{
				add("connect failed pid=" + vmPid);
			}
			else
			{
				long role = drv.ReadInt64(Address.人物基址) - 48;
				add($"== entpos == role=0X{role:X} len=0X{len:X} noInput={noInput} vk={vkMain} hold={hold} presses={presses}");
				long map = role > 0 ? drv.ReadInt64(role + Address.地图偏移) : 0;
				long ms = map > 0 ? drv.ReadInt64(map + Address.地图开始2) : 0;
				long me = map > 0 ? drv.ReadInt64(map + Address.地图结束2) : 0;
				int cnt = (ms > 0 && me > ms) ? (int)((me - ms) / 24) : 0;
				add($"map=0X{map:X} start=0X{ms:X} end=0X{me:X} cnt={cnt}");
				int scanMax = Math.Min(cnt, 48);
				long[] entAll = new long[Math.Max(scanMax, 1)];
				int[] tyAll = new int[Math.Max(scanMax, 1)];
				int entN = 0;
				for (int i = 0; i < scanMax; i++)
				{
					long p2 = drv.ReadInt64(ms + i * 24 + 16);
					long ent = p2 - 0x30;
					if (ent <= 0) continue;
					int ty = drv.ReadInt(ent + Address.类型偏移);
					entAll[entN] = ent;
					tyAll[entN] = ty;
					entN++;
					add($"  e[{i}] ent=0X{ent:X} type={ty}");
				}
				for (int i = 0; i < entN; i++)
				{
					for (int j = i + 1; j < entN; j++)
					{
						if (EntPosRank(tyAll[j]) < EntPosRank(tyAll[i]))
						{
							long te = entAll[i]; entAll[i] = entAll[j]; entAll[j] = te;
							int tt = tyAll[i]; tyAll[i] = tyAll[j]; tyAll[j] = tt;
						}
					}
				}
				int n = Math.Min(entN, 4);
				if (n == 0)
				{
					add("no entity -> 请进图后再跑");
				}
				else
				{
					int words = len / 4;
					int[][] before = new int[n][];
					int[][] after = new int[n][];
					for (int k = 0; k < n; k++)
					{
						before[k] = new int[words];
						for (int w = 0; w < words; w++) before[k][w] = drv.ReadInt(entAll[k] + w * 4);
						add($"  watch[{k}] ent=0X{entAll[k]:X} type={tyAll[k]}");
					}
					int cx0 = drv.ReadInt(role + 0xEF4), cy0 = drv.ReadInt(role + 0xEF8);
					int cx1 = cx0, cy1 = cy0;
					add($"baseline self=({cx0},{cy0})");
					if (!noInput && role > 0)
					{
						KeyPipeOpen(vmPid);
						ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
						Thread.Sleep(250);
						for (int p = 0; p < presses; p++)
						{
							SendKeyP(vkMain, hold);
							Thread.Sleep(300);
						}
						Thread.Sleep(900);
						cx1 = drv.ReadInt(role + 0xEF4);
						cy1 = drv.ReadInt(role + 0xEF8);
						if (Math.Abs(cx1 - cx0) + Math.Abs(cy1 - cy0) < 150)
						{
							add($"moved too little d=({cx1 - cx0},{cy1 - cy0}) -> retry vk=38");
							SendKeyP(38, hold);
							Thread.Sleep(300);
							SendKeyP(38, hold);
							Thread.Sleep(900);
							cx1 = drv.ReadInt(role + 0xEF4);
							cy1 = drv.ReadInt(role + 0xEF8);
						}
						ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
						KeyPipeClose();
					}
					add($"after self=({cx1},{cy1}) delta=({cx1 - cx0},{cy1 - cy0})");
					for (int k = 0; k < n; k++)
					{
						after[k] = new int[words];
						for (int w = 0; w < words; w++) after[k][w] = drv.ReadInt(entAll[k] + w * 4);
					}
					add("-- 参考偏移（+0xEF4/+0xEF8 已知是玩家坐标拷贝；+0x140/+0x144 疑相对房间原点）--");
					for (int k = 0; k < n; k++)
					{
						add($"  e[{k}] type={tyAll[k]} +0x140={after[k][0x140 / 4]} +0x144={after[k][0x144 / 4]} +0xEF4={after[k][0xEF4 / 4]} +0xEF8={after[k][0xEF8 / 4]}");
					}
					add("-- 候选（STRONG=量级对+成对+实体间不同+移动后不变）--");
					int strong = 0, good = 0;
					for (int w = 0; w + 1 < words; w++)
					{
						int v0 = before[0][w];
						int a0 = after[0][w];
						bool inRange = Math.Abs(v0) >= 1000 && Math.Abs(v0) <= 2000000;
						int nx = before[0][w + 1];
						bool pairInRange = Math.Abs(nx) >= 1000 && Math.Abs(nx) <= 2000000;
						bool distinct = false;
						for (int k = 1; k < n; k++) if (before[k][w] != v0) { distinct = true; break; }
						bool unchanged = true;
						for (int k = 0; k < n; k++) if (before[k][w] != after[k][w]) { unchanged = false; break; }
						if (!inRange) continue;
						int score = 1 + (pairInRange ? 1 : 0) + (distinct ? 1 : 0) + (unchanged ? 1 : 0);
						if (score < 3) continue;
						StringBuilder vals = new StringBuilder();
						for (int k = 0; k < n; k++) vals.Append(before[k][w]).Append(k == n - 1 ? "" : ",");
						string tag = (score >= 4) ? "STRONG" : "GOOD";
						if (score >= 4) strong++; else good++;
						add($"{tag} +0x{w * 4:X} score={score} before=({vals}) pair={nx} after0={a0}");
					}
					add($"-- 汇总 STRONG={strong} GOOD={good}（STRONG 优先级从高到低人工复核，成对两个相邻偏移即 X/Y）--");
					add("-- 变化偏移（移动后改变，用于识别坐标/朝向/动画区）--");
					int changes = 0;
					for (int w = 0; w < words && changes < 64; w++)
					{
						if (before[0][w] == after[0][w]) continue;
						changes++;
						add($"  CHG +0x{w * 4:X} {before[0][w]} -> {after[0][w]}");
					}
					add($"-- 变化偏移共记录 {changes} 条（上限 64）--");
				}
			}
			drv.ReleaseDMA();
		}
		catch (Exception ex)
		{
			add("异常: " + ex);
		}
		Console.Write(sb.ToString());
		try
		{
			string outp = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "entpos.txt");
			System.IO.File.WriteAllText(outp, sb.ToString(), System.Text.Encoding.UTF8);
			Log("entpos -> " + outp);
		}
		catch (Exception ex2) { Log("entpos 写文件失败: " + ex2.Message); }
		return true;
	}

	/// <summary>
	/// 尝试运行Shot。
	/// </summary>
	private static bool TryRunShot()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool flag = false;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--shot", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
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
		int num = 0;
		foreach (VirtualMachine item in VMware.GetAllVMInfo())
		{
			if (item.PID == result)
			{
				num = item.VNCPort;
				break;
			}
		}
		Log("shot vmPid=" + result + " vncPort=" + num);
		if (num <= 0)
		{
			return true;
		}
		HookKeyMouse.VmPid = result;
		bool flag2 = SimulatedKeyMouse.Connect(0, new string[2]
		{
			"localhost",
			num.ToString()
		});
		if (!flag2)
		{
			flag2 = SimulatedKeyMouse.ConnectVncOnly(new string[2]
			{
				"localhost",
				num.ToString()
			});
		}
		Log("shot keymouse=" + flag2 + " hookErr=" + HookKeyMouse.LastErrorText);
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "probe_screen.png");
		try
		{
			Log("shot saved=" + VNCKeyMouse.Instance.SaveScreenshot(text) + " -> " + text);
		}
		catch (Exception ex)
		{
			Log("shot FAIL: " + ex.Message);
		}
		return true;
	}
}
