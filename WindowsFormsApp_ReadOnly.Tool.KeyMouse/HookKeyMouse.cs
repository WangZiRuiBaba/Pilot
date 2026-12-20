using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>
/// 作者 6.16 同款键鼠通道：VMInputLib.dll + 把 VMInputHook64.dll 注入到 vmware-vmx。
/// 它把输入事件直接塞进 VM 进程里转发给 Guest，不经过 VNC 会话，
/// 因此不会出现「VNC 连上了但键完全不生效 / 一次会话被上一次连接占死」的问题。
///
/// 流程（与反编译 D9843E25 一致）：
///   VMInput_PrepareShm(pid) → 注入 VMInputHook64.dll → VMInput_WaitReady() → KeyDown/KeyUp/MouseXxx
/// 卸载： VMInput_Close() → 卸载注入的 DLL（进程已退出就跳过）
/// </summary>
internal class HookKeyMouse : IKeyMouse
{
	/// <summary>
	/// lazy。
	/// </summary>
	private static readonly Lazy<HookKeyMouse> lazy = new Lazy<HookKeyMouse>(() => new HookKeyMouse());

	/// <summary>
	/// 单例。
	/// </summary>
	public static HookKeyMouse Instance => lazy.Value;

	/// <summary>虚拟机进程 PID（vmware-vmx），Connect 之前必须设置</summary>
	public static int VmPid { get; set; }

	/// <summary>
	/// 是否就绪。
	/// </summary>
	public static bool IsReady => ready;

	/// <summary>最近一次连接失败原因（诊断用）</summary>
	public static string LastErrorText = "";

	/// <summary>远程线程退出码（= LoadLibraryW 返回值，0 表示 DLL 没加载成功）</summary>
	public static uint LastInjectCode;

	/// <summary>
	/// inject代码s。
	/// </summary>
	private static readonly List<int> injectCodes = new List<int>();

	/// <summary>
	/// ready。
	/// </summary>
	private static bool ready;

	/// <summary>
	/// injected动态库。
	/// </summary>
	private static string injectedDll;

	/// <summary>
	/// down。
	/// </summary>
	private static readonly HashSet<int> down = new HashSet<int>();

	#region kernel32 / ntdll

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
	[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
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
	/// 加载Library。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr LoadLibrary(string path);

	/// <summary>
	/// 获取Proc基址。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr module, IntPtr ordinal);

	/// <summary>
	/// 设置动态库目录ectory。
	/// </summary>
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SetDllDirectory(string path);

	/// <summary>
	/// 打开进程令牌。
	/// </summary>
	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(IntPtr h, uint acc, out IntPtr tok);

	/// <summary>
	/// LookupPrivilege值。
	/// </summary>
	/// <param name="name">名称。</param>
	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string sys, string name, out LUID luid);

	/// <summary>
	/// Adjust令牌Privileges。
	/// </summary>
	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr tok, bool dis, ref TOKEN_PRIVILEGES tp, uint len, IntPtr prev, IntPtr ret);

	/// <summary>
	/// 获取当前进程。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetCurrentProcess();

	/// <summary>
	/// L界面D。一组放在一起传递的数据。
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct LUID
	{
		/// <summary>
		/// LowPart。
		/// </summary>
		public uint LowPart;
		/// <summary>
		/// HighPart。
		/// </summary>
		public int HighPart;
	}

	/// <summary>
	/// L界面D_AND_ATTRIBUTES。一组放在一起传递的数据。
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct LUID_AND_ATTRIBUTES
	{
		/// <summary>
		/// Luid。
		/// </summary>
		public LUID Luid;
		/// <summary>
		/// Attributes。
		/// </summary>
		public uint Attributes;
	}

	/// <summary>
	/// TOKEN_PRIVILEGES。一组放在一起传递的数据。
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct TOKEN_PRIVILEGES
	{
		/// <summary>
		/// Privilege数量。
		/// </summary>
		public uint PrivilegeCount;
		/// <summary>
		/// Privileges。
		/// </summary>
		public LUID_AND_ATTRIBUTES Privileges;
	}

	/// <summary>
	/// TOKEN_ADJUST_PRIVILEGES。
	/// </summary>
	private const uint TOKEN_ADJUST_PRIVILEGES = 0x20;
	/// <summary>
	/// TOKEN_QUER纵坐标。
	/// </summary>
	private const uint TOKEN_QUERY = 0x8;
	/// <summary>
	/// SE_PRIVILEGE_ENABLED。
	/// </summary>
	private const uint SE_PRIVILEGE_ENABLED = 2;
	/// <summary>
	/// ERROR_NOT_ALL_ASSIGNED。
	/// </summary>
	private const int ERROR_NOT_ALL_ASSIGNED = 1300;

	/// <summary>
	/// 确保虚拟机输入主机就绪。
	/// </summary>
	private static void EnsureVmInputHostReady(string libPath)
	{
		string dir = Path.GetDirectoryName(libPath);
		if (!string.IsNullOrEmpty(dir))
		{
			SetDllDirectory(dir);
		}
		TryEnablePrivilege("SeCreateGlobalPrivilege");
		TryEnablePrivilege("SeDebugPrivilege");
	}

	/// <summary>
	/// 尝试启用Privilege。
	/// </summary>
	/// <param name="name">名称。</param>
	private static void TryEnablePrivilege(string name)
	{
		try
		{
			if (!OpenProcessToken(GetCurrentProcess(), TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, out IntPtr tok))
			{
				return;
			}
			if (!LookupPrivilegeValue(null, name, out LUID luid))
			{
				return;
			}
			var tp = new TOKEN_PRIVILEGES
			{
				PrivilegeCount = 1,
				Privileges = new LUID_AND_ATTRIBUTES { Luid = luid, Attributes = SE_PRIVILEGE_ENABLED }
			};
			AdjustTokenPrivileges(tok, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
			_ = Marshal.GetLastWin32Error() != ERROR_NOT_ALL_ASSIGNED;
		}
		catch
		{
		}
	}

	#endregion

	#region VMInputLib 导出（手动 LoadLibrary + GetProcAddress，避免相对路径解析问题）

	/// <summary>
	/// D查找VMs。
	/// </summary>
	private delegate int DFindVMs();
	/// <summary>
	/// D初始化。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private delegate int DInit(uint pid);
	/// <summary>
	/// DPrepareShm。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private delegate int DPrepareShm(uint pid);
	/// <summary>天猫/Verify 样本：VMInput_WaitReady(vmxPid, waitMs)</summary>
	private delegate int DWaitReady(uint pid, uint waitMs);
	/// <summary>
	/// D关闭。
	/// </summary>
	private delegate void DClose();
	/// <summary>
	/// D获取上次错误。
	/// </summary>
	private delegate IntPtr DGetLastError();
	/// <summary>
	/// D按键。
	/// </summary>
	/// <param name="vk">虚拟键码。</param>
	/// <param name="flag">0 按下，1 抬起。</param>
	private delegate int DKey(int vk, int flag);
	/// <summary>
	/// D鼠标移动到。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	private delegate int DMouseMoveTo(int x, int y);
	/// <summary>
	/// D鼠标点击。
	/// </summary>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	private delegate int DMouseClick(int button);
	/// <summary>
	/// D鼠标按下。
	/// </summary>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	private delegate int DMouseDown(int button);
	/// <summary>
	/// D鼠标抬起。
	/// </summary>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	private delegate int DMouseUp(int button);
	/// <summary>
	/// D鼠标滚轮。
	/// </summary>
	private delegate int DMouseWheel(int delta);

	/// <summary>
	/// init。
	/// </summary>
	private static DInit _init;
	/// <summary>
	/// prepareShm。
	/// </summary>
	private static DPrepareShm _prepareShm;
	/// <summary>
	/// wait就绪。
	/// </summary>
	private static DWaitReady _waitReady;
	/// <summary>
	/// close。
	/// </summary>
	private static DClose _close;
	/// <summary>
	/// last错误。
	/// </summary>
	private static DGetLastError _lastError;
	/// <summary>
	/// key按下。
	/// </summary>
	private static DKey _keyDown;
	/// <summary>
	/// key抬起。
	/// </summary>
	private static DKey _keyUp;
	/// <summary>
	/// key按键。
	/// </summary>
	private static DKey _keyPress;
	/// <summary>
	/// mouse移动到。
	/// </summary>
	private static DMouseMoveTo _mouseMoveTo;
	/// <summary>
	/// mouse点击。
	/// </summary>
	private static DMouseClick _mouseClick;
	/// <summary>
	/// mouse按下。
	/// </summary>
	private static DMouseDown _mouseDown;
	/// <summary>
	/// mouse抬起。
	/// </summary>
	private static DMouseUp _mouseUp;
	/// <summary>
	/// mouse滚轮。
	/// </summary>
	private static DMouseWheel _mouseWheel;

	/// <summary>
	/// loaded。
	/// </summary>
	private static bool loaded;

	/// <summary>DLL 所在目录：优先 程序目录\DATA，其次 程序目录</summary>
	private static string ResolveDll(string name)
	{
		string root = AppDomain.CurrentDomain.BaseDirectory;
		string a = Path.Combine(root, "DATA", name);
		if (File.Exists(a))
		{
			return a;
		}
		string b = Path.Combine(root, name);
		if (File.Exists(b))
		{
			return b;
		}
		string c = Path.Combine(@"E:\WorkflowGame\DXF\WeChat6.16\DATA", name);
		if (File.Exists(c))
		{
			return c;
		}
		return null;
	}

	/// <summary>
	/// 进程号和钩子动态库都在时，内核键鼠才可用。
	/// </summary>
	public static bool CanUse()
	{
		return VmPid > 0 && ResolveDll("VMInputLib.dll") != null && ResolveDll("VMInputHook64.dll") != null;
	}

	/// <summary>
	/// 加载Api。
	/// </summary>
	private static bool LoadApi()
	{
		if (loaded)
		{
			return true;
		}
		string path = ResolveDll("VMInputLib.dll");
		if (path == null)
		{
			Log.ToMainWarning("Hook键鼠: 找不到 VMInputLib.dll");
			return false;
		}
		EnsureVmInputHostReady(path);
		IntPtr module = LoadLibrary(path);
		if (module == IntPtr.Zero)
		{
			Log.ToMainWarning("Hook键鼠: 加载 VMInputLib.dll 失败 err=" + Marshal.GetLastWin32Error());
			return false;
		}
		_init = Bind<DInit>(module, "VMInput_Init");
		_prepareShm = Bind<DPrepareShm>(module, "VMInput_PrepareShm");
		_waitReady = Bind<DWaitReady>(module, "VMInput_WaitReady");
		_close = Bind<DClose>(module, "VMInput_Close");
		_lastError = Bind<DGetLastError>(module, "VMInput_GetLastError");
		_keyDown = Bind<DKey>(module, "VMInput_KeyDown");
		_keyUp = Bind<DKey>(module, "VMInput_KeyUp");
		_keyPress = Bind<DKey>(module, "VMInput_KeyPress");
		_mouseMoveTo = Bind<DMouseMoveTo>(module, "VMInput_MouseMoveTo");
		_mouseClick = Bind<DMouseClick>(module, "VMInput_MouseClick");
		_mouseDown = Bind<DMouseDown>(module, "VMInput_MouseDown");
		_mouseUp = Bind<DMouseUp>(module, "VMInput_MouseUp");
		_mouseWheel = Bind<DMouseWheel>(module, "VMInput_MouseWheel");
		loaded = _prepareShm != null && _keyDown != null && _keyUp != null;
		if (!loaded)
		{
			Log.ToMainWarning("Hook键鼠: VMInputLib 导出解析失败");
		}
		return loaded;
	}

	private static T Bind<T>(IntPtr module, string name) where T : Delegate
	{
		IntPtr fn = GetProcAddress(module, name);
		if (fn == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.GetDelegateForFunctionPointer<T>(fn);
	}

	/// <summary>
	/// 上次错误。
	/// </summary>
	private static string LastError()
	{
		try
		{
			if (_lastError == null)
			{
				return "";
			}
			IntPtr p = _lastError();
			return p == IntPtr.Zero ? "" : (Marshal.PtrToStringAnsi(p) ?? "");
		}
		catch
		{
			return "";
		}
	}

	#endregion

	/// <summary>
	/// BackdoorHint。
	/// </summary>
	/// <param name="vmPid">vmware-vmx 进程号。</param>
	private static string BackdoorHint(int vmPid)
	{
		foreach (var vm in VMware.GetAllVMInfo())
		{
			if (vm.PID == vmPid && vm.RestrictBackdoor)
			{
				return "\n\n该 VM 的 vmx 含 monitor_control.restrict_backdoor=\"TRUE\"，Hook 常失败。\n请关机后改为 FALSE，或改用 VMware 入口 + VNC。";
			}
		}
		return "";
	}

	/// <summary>
	/// 连接。
	/// </summary>
	/// <param name="args">连接参数。</param>
	public bool Connect(string[] args)
	{
		if (ready)
		{
			return true;
		}
		if (!CanUse())
		{
			LastErrorText = $"条件不足 pid={VmPid} lib={ResolveDll("VMInputLib.dll")} hook={ResolveDll("VMInputHook64.dll")}";
			Log.ToMainWarning("Hook键鼠: " + LastErrorText);
			return false;
		}
		try
		{
			_close?.Invoke();
		}
		catch
		{
		}
		ready = false;
		if (!LoadApi())
		{
			return false;
		}
		if (_init != null)
		{
			int ir = _init((uint)VmPid);
			Log.ToMainWarning("Hook键鼠: Init=" + ir);
		}
		int rc = _prepareShm((uint)VmPid);
		if (rc != 0)
		{
			LastErrorText = $"PrepareShm={rc} {LastError()}{BackdoorHint(VmPid)}";
			Log.ToMainWarning("Hook键鼠: " + LastErrorText);
			return false;
		}
		string dll = ResolveDll("VMInputHook64.dll");
		injectedDll = Path.GetFileName(dll);
		if (!VmRemoteInject.IsModuleLoaded(VmPid, injectedDll))
		{
			if (!VmRemoteInject.Inject(VmPid, dll, out uint injCode, out string msg))
			{
				LastErrorText = "注入失败: " + msg + BackdoorHint(VmPid);
				Log.ToMainWarning("Hook键鼠: " + LastErrorText);
				_close?.Invoke();
				return false;
			}
			LastInjectCode = injCode;
			Log.ToMainWarning("Hook键鼠: 已注入 " + injectedDll + " rc=0x" + injCode.ToString("X"));
		}
		else
		{
			Log.ToMainWarning("Hook键鼠: " + injectedDll + " 已在 vmx 中，跳过二次注入");
		}
		rc = -999;
		for (int i = 0; i < 16; i++)
		{
			rc = _waitReady != null ? _waitReady((uint)VmPid, 500u) : -999;
			if (rc == 0)
			{
				break;
			}
			Thread.Sleep(250);
		}
		if (rc != 0)
		{
			LastErrorText = $"WaitReady={rc} {LastError()} injectRc=0x{LastInjectCode:X} pid={VmPid}{BackdoorHint(VmPid)}";
			Log.ToMainWarning("Hook键鼠: " + LastErrorText);
			_close?.Invoke();
			return false;
		}
		ready = true;
		Log.ToMainWarning($"Hook键鼠: 已连上虚拟机 PID={VmPid}（VMInputLib 通道）");
		return true;
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		try
		{
			_close?.Invoke();
		}
		catch
		{
		}
		ready = false;
		down.Clear();
	}

	/// <summary>
	/// 按键按下。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void KeyDown(int key)
	{
		if (!ready)
		{
			return;
		}
		_keyDown(key, 0);
		down.Add(key);
	}

	/// <summary>
	/// 按键抬起。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void KeyUp(int key)
	{
		if (!ready)
		{
			return;
		}
		_keyUp(key, 0);
		down.Remove(key);
	}

	/// <summary>
	/// 抬起 Shift、Ctrl、Alt，避免方向键粘住。
	/// </summary>
	public void ReleaseAllKeys()
	{
		if (!ready)
		{
			return;
		}
		foreach (int k in new List<int>(down))
		{
			try
			{
				_keyUp(k, 0);
			}
			catch
			{
			}
		}
		down.Clear();
	}

	/// <summary>
	/// 鼠标移动。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void MouseMove(int x, int y)
	{
		if (ready)
		{
			_mouseMoveTo?.Invoke(x, y);
		}
	}

	/// <summary>
	/// 鼠标按下。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	public void MouseDown(int x, int y, int button)
	{
		if (!ready)
		{
			return;
		}
		_mouseMoveTo?.Invoke(x, y);
		Thread.Sleep(10);
		_mouseDown?.Invoke(button);
	}

	/// <summary>
	/// 鼠标抬起。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	public void MouseUp(int x, int y, int button)
	{
		if (!ready)
		{
			return;
		}
		_mouseMoveTo?.Invoke(x, y);
		Thread.Sleep(10);
		_mouseUp?.Invoke(button);
	}

	/// <summary>
	/// 鼠标滚轮。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="direction">滚轮方向。</param>
	public void MouseWheel(int x, int y, byte direction)
	{
		if (!ready)
		{
			return;
		}
		_mouseMoveTo?.Invoke(x, y);
		Thread.Sleep(10);
		_mouseWheel?.Invoke(direction == 8 ? 120 : -120);
	}

	/// <summary>
	/// 鼠标拖拽。
	/// </summary>
	/// <param name="startX">拖拽起点横坐标。</param>
	/// <param name="startY">拖拽起点纵坐标。</param>
	/// <param name="endX">拖拽终点横坐标。</param>
	/// <param name="endY">拖拽终点纵坐标。</param>
	public void MouseDrag(int startX, int startY, int endX, int endY)
	{
		if (!ready)
		{
			return;
		}
		_mouseMoveTo?.Invoke(startX, startY);
		Thread.Sleep(30);
		_mouseDown?.Invoke(1);
		Thread.Sleep(30);
		for (int i = 1; i <= 20; i++)
		{
			_mouseMoveTo?.Invoke(startX + (endX - startX) * i / 20, startY + (endY - startY) * i / 20);
			Thread.Sleep(10);
		}
		_mouseUp?.Invoke(1);
	}

	/// <summary>
	/// 把 WinForms 键值收成驱动使用的虚拟键码。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public int KeysToKeyCode(Keys key)
	{
		Keys k = key;
		if (k == Keys.Shift)
		{
			k = Keys.ShiftKey;
		}
		if (k == Keys.Control)
		{
			k = Keys.ControlKey;
		}
		if (k == Keys.Alt)
		{
			k = Keys.LMenu;
		}
		return (int)(k & Keys.KeyCode);
	}
}
