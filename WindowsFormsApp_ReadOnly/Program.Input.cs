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
/// 键鼠管道测试。
/// </summary>
internal static partial class Program
{

	/// <summary>
	/// 尝试运行输入Test。
	/// </summary>
	private static bool TryRunInputTest()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool flag = false;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--inputtest", StringComparison.OrdinalIgnoreCase))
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
		if (result <= 0 && !int.TryParse(Environment.GetEnvironmentVariable("VM_PID"), out result))
		{
			result = 0;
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
			if (!instance.ConnectDMA(result, 0))
			{
				action("ConnectDMA 失败 pid=" + result);
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				action("SetProcess 失败");
			}
			else
			{
				long rolePointer = Data.GetRolePointer();
				long num = instance.ReadInt64(Address.玩家基址);
				action($"role=0X{rolePointer:X} player=0X{num:X} status={Data.GetGameStatus()}");
				long num2 = ((rolePointer > 0) ? instance.ReadInt64(rolePointer + Address.方向偏移) : 0);
				long num3 = ((num > 0) ? instance.ReadInt64(num + Address.方向偏移) : 0);
				action($"role+dir=0X{num2:X} player+dir=0X{num3:X}");
				if (num3 > 0)
				{
					action($"player+dir+0x20=({instance.ReadFloat(num3 + 32)},{instance.ReadFloat(num3 + 36)})");
				}
				if (num2 > 0)
				{
					action($"role+dir+0x20=({instance.ReadFloat(num2 + 32)},{instance.ReadFloat(num2 + 36)})");
				}
				byte[] array = ((rolePointer > 0) ? instance.ReadBytes(rolePointer, 32768) : null);
				byte[] array2 = ((num > 0) ? instance.ReadBytes(num, 32768) : null);
				action("before role[0..32]=" + Hex(array, 32));
				action("before player[0..32]=" + Hex(array2, 32));
				bool flag2 = Environment.GetEnvironmentVariable("NOKEY") == "1";
				if (!flag2)
				{
					SendFrame(result, 1, 39, 0, 0, 1);
				}
				Thread.Sleep(1200);
				if (!flag2)
				{
					SendFrame(result, 2, 39, 0, 0, 0);
				}
				Thread.Sleep(300);
				byte[] b = ((rolePointer > 0) ? instance.ReadBytes(rolePointer, 32768) : null);
				byte[] b2 = ((num > 0) ? instance.ReadBytes(num, 32768) : null);
				action("after role[0..32]=" + Hex(b, 32));
				action("after player[0..32]=" + Hex(b2, 32));
				action("changed role=" + Diff(array, b, action));
				action("changed player=" + Diff(array2, b2, action));
				action($"after status={Data.GetGameStatus()}");
				int gameStatus = Data.GetGameStatus();
				SendFrame(result, 1, 27, 0, 0, 1);
				Thread.Sleep(150);
				SendFrame(result, 2, 27, 0, 0, 0);
				Thread.Sleep(600);
				int gameStatus2 = Data.GetGameStatus();
				action($"esc status={gameStatus2} (was {gameStatus})");
				SendFrame(result, 1, 27, 0, 0, 1);
				Thread.Sleep(150);
				SendFrame(result, 2, 27, 0, 0, 0);
				Thread.Sleep(600);
				action($"esc2 status={Data.GetGameStatus()}");
				SendFrame(result, 1, 13, 0, 0, 1);
				Thread.Sleep(150);
				SendFrame(result, 2, 13, 0, 0, 0);
				Thread.Sleep(2500);
				action($"enter status={Data.GetGameStatus()} 大区域={Data.GetBigTownArea()} 小区域={Data.GetSmallTownArea()} role=0X{Data.GetRolePointer():X}");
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
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "inputtest.txt");
			File.WriteAllText(text, sb.ToString(), Encoding.UTF8);
			Log("inputtest -> " + text);
		}
		catch (Exception ex2)
		{
			Log("inputtest 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>
	/// Hex。
	/// </summary>
	private static string Hex(byte[] b, int n)
	{
		if (b == null)
		{
			return "<null>";
		}
		return BitConverter.ToString(b, 0, Math.Min(n, b.Length));
	}

	/// <summary>
	/// Diff。
	/// </summary>
	private static int Diff(byte[] a, byte[] b, Action<string> add)
	{
		if (a == null || b == null)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i + 4 <= Math.Min(a.Length, b.Length); i += 4)
		{
			int num2 = BitConverter.ToInt32(a, i);
			int num3 = BitConverter.ToInt32(b, i);
			if (num2 != num3)
			{
				num++;
				if (num <= 16)
				{
					add($"  diff +0x{i:X}: {num2} -> {num3}");
				}
			}
		}
		return num;
	}

	/// <summary>
	/// 地图虚拟按键。
	/// </summary>
	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);

	/// <summary>
	/// kpipe。
	/// </summary>
	private static NamedPipeClientStream _kpipe;
	/// <summary>
	/// kpid。
	/// </summary>
	private static int _kpid;
	/// <summary>
	/// 是否走项目标准内核键鼠通道（KernelKeyMouse → 自动注入 VMXHookDll → 命名管道）。
	/// </summary>
	private static bool _useKernelInput;

	/// <summary>
	/// 按键管道打开：先用项目标准内核键鼠通道（KernelKeyMouse.ConnectTmallOrder，管道缺失时自动注入 VMXHookDll），
	/// 只有内核通道不可用时才回退到裸命名管道连接。
	/// </summary>
	/// <param name="vmPid">vmware-vmx 进程号。</param>
	private static void KeyPipeOpen(int vmPid)
	{
		if (_useKernelInput && _kpid == vmPid) return;
		// 启动顺序修复：先前 coordscan/movescan 只连裸管道，从未注入 VMXHookDll，导致管道超时。
		try
		{
			KernelKeyMouse.VmPid = vmPid;
			string err;
			if (SimulatedKeyMouse.ConnectTmallKernelOnly(out err))
			{
				_useKernelInput = true;
				_kpid = vmPid;
				return;
			}
			Log("KeyPipeOpen 内核通道未就绪，回退裸管道: " + err);
		}
		catch (Exception ex)
		{
			Log("KeyPipeOpen 内核通道异常，回退裸管道: " + ex.Message);
		}
		if (_kpipe != null && _kpid == vmPid) return;
		KeyPipeClose();
		_kpipe = new NamedPipeClientStream(".", "LocalService_InputChannel_" + vmPid, PipeDirection.InOut);
		_kpipe.Connect(5000);
		_kpid = vmPid;
	}

	/// <summary>
	/// 按键管道关闭（内核通道保持连接，不在这里卸载）。
	/// </summary>
	private static void KeyPipeClose()
	{
		try { if (_kpipe != null) _kpipe.Dispose(); } catch { }
		_kpipe = null; _kpid = 0; _useKernelInput = false;
	}

	/// <summary>
	/// 发送帧P。flag：**0=按下，1=抬起**（与 VMXHookDll / KernelKeyMouse / vm_kernel_input.py 实测一致）。
	/// 依据：KernelKeyMouse.cs 注明「天猫 159CD5A6：0=按下 1=抬起（与 Program.SendFrameP 相反）」。
	/// </summary>
	/// <param name="vk">虚拟键码。</param>
	/// <param name="flag">0 按下，1 抬起。</param>
	private static void SendFrameP(int vk, int flag)
	{
		// 已连上内核键鼠通道时直接走 KernelKeyMouse（自动保活/重连，flag 语义一致：0 按下 1 抬起）。
		if (_useKernelInput && KernelKeyMouse.IsReady)
		{
			try
			{
				if (flag == 0) KernelKeyMouse.Instance.KeyDown(vk);
				else KernelKeyMouse.Instance.KeyUp(vk);
				return;
			}
			catch (Exception ex)
			{
				Log("SendFrameP kernel fail vk=" + vk + " : " + ex.Message);
			}
		}
		byte[] b = new byte[17];
		BitConverter.GetBytes(1).CopyTo(b, 0);
		BitConverter.GetBytes(vk).CopyTo(b, 4);
		// 天猫实测发 Scan=0x0（见 C:\WinService_Input.log），扫描码由 VMXHookDll 内部换算。
		BitConverter.GetBytes(0).CopyTo(b, 8);
		b[12] = (byte)flag;
		b[16] = (byte)flag;
		_kpipe.Write(b, 0, 17);
		_kpipe.Flush();
		byte[] r = new byte[12];
		try
		{
			// 带超时的读回：同步 Read 在管道无响应时会无限阻塞，
			// 进程被 Ctrl+C / 强杀时就会停在半帧处 → VMXHookDll 拿残留字节当"按下"，造成粘键。
			NamedPipeClientStream pipe = _kpipe;
			if (pipe != null && pipe.CanRead)
			{
				int n = 0;
				Task<int> task = Task.Run(() => pipe.Read(r, 0, 12));
				if (task.Wait(300))
				{
					n = task.Result;
				}

				if (n <= 0)
				{
					// 没回包也可能已被服务端消费，继续即可
				}
			}
		}
		catch { }
		Thread.Sleep(40);
	}

	/// <summary>
	/// 发送按键P（0=按下，1=抬起）。
	/// </summary>
	/// <param name="vk">虚拟键码。</param>
	private static void SendKeyP(int vk, int holdMs)
	{
		try
		{
			SendFrameP(vk, 0);
			Thread.Sleep(holdMs);
			SendFrameP(vk, 1);
			Thread.Sleep(60);
			SendFrameP(vk, 1);
		}
		catch (Exception ex) { Log("SendKeyP fail vk=" + vk + " : " + ex.Message); }
	}

	/// <summary>
	/// 抬起所有给定键（flag=1=抬起）。发两轮，避免单帧丢失导致粘键。
	/// </summary>
	private static void ReleaseAllKeys(int[] vks)
	{
		try
		{
			for (int round = 0; round < 2; round++)
			{
				foreach (int vk in vks) { SendFrameP(vk, 1); }
			}
		}
		catch { }
	}
	/// <summary>
	/// 发送按键。
	/// </summary>
	/// <param name="vmPid">vmware-vmx 进程号。</param>
	/// <param name="vk">虚拟键码。</param>
	private static void SendKey(int vmPid, int vk, int holdMs)
	{
		try
		{
			int scan = (int)MapVirtualKey((uint)vk, 0u);
			using (NamedPipeClientStream pipe = new NamedPipeClientStream(".", "LocalService_InputChannel_" + vmPid, PipeDirection.InOut))
			{
				pipe.Connect(2000);
				byte[] down = new byte[17];
				BitConverter.GetBytes(1).CopyTo(down, 0);
				BitConverter.GetBytes(vk).CopyTo(down, 4);
				BitConverter.GetBytes(scan).CopyTo(down, 8);
				down[12] = 1;
				down[16] = 1;
				pipe.Write(down, 0, 17);
				pipe.Flush();
				Thread.Sleep(holdMs);
				byte[] up = new byte[17];
				BitConverter.GetBytes(1).CopyTo(up, 0);
				BitConverter.GetBytes(vk).CopyTo(up, 4);
				BitConverter.GetBytes(scan).CopyTo(up, 8);
				up[12] = 0;
				up[16] = 0;
				pipe.Write(up, 0, 17);
				pipe.Flush();
				Thread.Sleep(80);
			}
		}
		catch (Exception ex)
		{
			Log("SendKey fail vk=" + vk + " : " + ex.Message);
		}
	}
	/// <summary>
	/// 发送帧。
	/// </summary>
	/// <param name="vmPid">vmware-vmx 进程号。</param>
	/// <param name="vk">虚拟键码。</param>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="flag">0 按下，1 抬起。</param>
	private static void SendFrame(int vmPid, int type, int vk, int x, int y, int flag)
	{
		NamedPipeClientStream pipe = new NamedPipeClientStream(".", "LocalService_InputChannel_" + vmPid, PipeDirection.InOut);
		try
		{
			pipe.Connect(2000);
			byte[] array = new byte[17];
			BitConverter.GetBytes(type).CopyTo(array, 0);
			BitConverter.GetBytes(vk).CopyTo(array, 4);
			BitConverter.GetBytes(x).CopyTo(array, 8);
			BitConverter.GetBytes(y).CopyTo(array, 12);
			array[12] = (byte)flag;
			array[16] = (byte)flag;
			pipe.Write(array, 0, 17);
			pipe.Flush();
			Thread.Sleep(60);
			byte[] r = new byte[12];
			try
			{
				Task<int> task = Task.Run(() => pipe.Read(r, 0, 12));
				if (task.Wait(500))
				{
					int result = task.Result;
					Log($"frame type={type} vk={vk} reply={BitConverter.ToString(r, 0, result)}");
				}
				else
				{
					Log($"frame type={type} vk={vk} reply-timeout");
				}
			}
			catch (Exception ex)
			{
				Log($"frame type={type} vk={vk} no-reply {ex.Message}");
			}
		}
		finally
		{
			if (pipe != null)
			{
				((IDisposable)pipe).Dispose();
			}
		}
	}

	/// <summary>
	/// --releaseall：把所有常用键强制抬起（flag=0），用于解除粘键（如卡住的 X 攻击键）。
	/// 只碰键盘，不连 DMA、不读内存，所以游戏卡键时可以直接跑。
	/// </summary>
	private static bool TryRunReleaseAll()
	{
		string[] argv = Environment.GetCommandLineArgs();
		bool hit = false;
		int vmPid = 0;
		for (int i = 1; i < argv.Length; i++)
		{
			if (string.Equals(argv[i], "--releaseall", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(argv[i], "--vm-pid", StringComparison.OrdinalIgnoreCase) && i + 1 < argv.Length)
			{
				int.TryParse(argv[i + 1], out vmPid);
			}
		}

		if (!hit)
		{
			return false;
		}

		if (vmPid <= 0)
		{
			System.Diagnostics.Process[] vms = System.Diagnostics.Process.GetProcessesByName("vmware-vmx");
			if (vms.Length > 0)
			{
				vmPid = vms[0].Id;
			}
		}

		Console.WriteLine($"releaseall vmPid={vmPid}（flag=0=抬起）");
		if (vmPid <= 0)
		{
			Console.WriteLine("找不到 vmware-vmx 进程，无法发帧。");
			return true;
		}

		try
		{
			KeyPipeOpen(vmPid);
		}
		catch (Exception ex)
		{
			Console.WriteLine("管道打开失败: " + ex.Message);
			return true;
		}

		List<int> keys = new List<int>();
		keys.Add(9);   // Tab
		keys.Add(13);  // Enter
		keys.Add(16);  // Shift
		keys.Add(17);  // Ctrl
		keys.Add(18);  // Alt
		keys.Add(27);  // Esc
		keys.Add(32);  // Space
		keys.Add(33);  // PageUp
		keys.Add(34);  // PageDown
		keys.Add(37);  // Left
		keys.Add(38);  // Up
		keys.Add(39);  // Right
		keys.Add(40);  // Down
		for (int vk = 65; vk <= 90; vk++)
		{
			keys.Add(vk);   // A-Z（含 X 攻击键）
		}

		for (int vk = 48; vk <= 57; vk++)
		{
			keys.Add(vk);   // 0-9
		}

		Console.WriteLine($"将抬起 {keys.Count} 个键码 × 2 轮 ...");
		try
		{
			for (int round = 0; round < 2; round++)
			{
				foreach (int vk in keys)
				{
					SendFrameP(vk, 1);
				}

				Console.WriteLine($"  第 {round + 1} 轮完成");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("发送异常: " + ex.Message);
		}
		finally
		{
			KeyPipeClose();
		}

		Console.WriteLine("完成。回游戏确认按键是否已松开。");
		return true;
	}
}
