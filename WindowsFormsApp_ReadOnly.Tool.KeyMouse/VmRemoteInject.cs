using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>向 vmware-vmx 远程 LoadLibraryW（Hook / 内核 VMXHook 共用）。</summary>
internal static class VmRemoteInject
{
	/// <summary>
	/// 进程虚拟机读取写入Op。
	/// </summary>
	private const uint ProcessVmReadWriteOp = 0x43A;

	/// <summary>
	/// 打开进程。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

	/// <summary>
	/// 关闭处理。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr handle);

	/// <summary>
	/// 虚拟全部ocEx。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr VirtualAllocEx(IntPtr proc, IntPtr addr, UIntPtr size, uint type, uint protect);

	/// <summary>
	/// 虚拟空闲Ex。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualFreeEx(IntPtr proc, IntPtr addr, UIntPtr size, uint type);

	/// <summary>
	/// 写入进程内存。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(IntPtr proc, IntPtr addr, byte[] buffer, UIntPtr size, out UIntPtr written);

	/// <summary>
	/// 获取模块处理。
	/// </summary>
	/// <param name="name">名称。</param>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string name);

	/// <summary>
	/// 获取Proc基址。
	/// </summary>
	/// <param name="name">名称。</param>
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr module, string name);

	/// <summary>
	/// 创建远程线程。
	/// </summary>
	/// <param name="param">对象指针。</param>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr CreateRemoteThread(IntPtr proc, IntPtr attrs, UIntPtr stack, IntPtr start, IntPtr param, uint flags, out uint tid);

	/// <summary>
	/// 等待用于单对象ect。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(IntPtr handle, uint ms);

	/// <summary>
	/// 获取退出代码线程。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetExitCodeThread(IntPtr thread, out uint code);

	/// <summary>
	/// 是否模块加载ed。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public static bool IsModuleLoaded(int pid, string fileName)
	{
		try
		{
			foreach (ProcessModule mod in Process.GetProcessById(pid).Modules)
			{
				if (string.Equals(mod.ModuleName, fileName, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	/// <summary>
	/// 注入。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public static bool Inject(int pid, string dllFullPath, out uint exitCode, out string message)
	{
		exitCode = 0;
		message = "";
		if (!File.Exists(dllFullPath))
		{
			message = "DLL 不存在: " + dllFullPath;
			return false;
		}
		string name = Path.GetFileName(dllFullPath);
		if (IsModuleLoaded(pid, name))
		{
			message = name + " 已在 vmx 中加载，跳过注入";
			return true;
		}
		IntPtr proc = OpenProcess(ProcessVmReadWriteOp, false, pid);
		if (proc == IntPtr.Zero)
		{
			message = "OpenProcess 失败 err=" + Marshal.GetLastWin32Error();
			return false;
		}
		IntPtr remote = IntPtr.Zero;
		IntPtr thread = IntPtr.Zero;
		try
		{
			byte[] bytes = Encoding.Unicode.GetBytes(dllFullPath + "\0");
			remote = VirtualAllocEx(proc, IntPtr.Zero, (UIntPtr)(uint)bytes.Length, 0x3000u, 4u);
			if (remote == IntPtr.Zero)
			{
				message = "VirtualAllocEx 失败";
				return false;
			}
			if (!WriteProcessMemory(proc, remote, bytes, (UIntPtr)(uint)bytes.Length, out _))
			{
				message = "WriteProcessMemory 失败";
				return false;
			}
			IntPtr loadLibrary = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryW");
			thread = CreateRemoteThread(proc, IntPtr.Zero, UIntPtr.Zero, loadLibrary, remote, 0u, out _);
			if (thread == IntPtr.Zero)
			{
				message = "CreateRemoteThread 失败";
				return false;
			}
			WaitForSingleObject(thread, 10000u);
			GetExitCodeThread(thread, out exitCode);
			if (exitCode == 0)
			{
				message = "LoadLibrary 返回 0（DllMain 拒绝）";
				return false;
			}
			return true;
		}
		finally
		{
			if (thread != IntPtr.Zero)
			{
				CloseHandle(thread);
			}
			if (remote != IntPtr.Zero)
			{
				VirtualFreeEx(proc, remote, UIntPtr.Zero, 0x8000u);
			}
			CloseHandle(proc);
		}
	}
}