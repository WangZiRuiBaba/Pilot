using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>
/// 天猫 config Type=3：仅注入 VMXHookDll.dll，经命名管道 LocalService_InputChannel_{vmxPid} 发 17 字节帧。
/// 同一次 VM 开机：vmx 内 DLL 常驻，重复连接只连管道、不再次注入（解决「只能连一次」）。
/// </summary>
internal class KernelKeyMouse : IKeyMouse
{
	/// <summary>
	/// lazy。
	/// </summary>
	private static readonly Lazy<KernelKeyMouse> lazy = new Lazy<KernelKeyMouse>(() => new KernelKeyMouse());

	/// <summary>
	/// 单例。
	/// </summary>
	public static KernelKeyMouse Instance => lazy.Value;

	/// <summary>
	/// 虚拟机进程号。
	/// </summary>
	public static int VmPid { get; set; }

	/// <summary>
	/// 上次错误文本。
	/// </summary>
	public static string LastErrorText = "";

	/// <summary>
	/// 是否就绪。
	/// </summary>
	public static bool IsReady => Instance.ready;

	/// <summary>
	/// 管道Prefix。
	/// </summary>
	private const string PipePrefix = "LocalService_InputChannel_";

	/// <summary>
	/// pipe。
	/// </summary>
	private NamedPipeClientStream _pipe;
	/// <summary>
	/// io锁。
	/// </summary>
	private readonly object _ioLock = new object();
	/// <summary>
	/// ready。
	/// </summary>
	private bool ready;

	/// <summary>
	/// 进程号和钩子动态库都在时，内核键鼠才可用。
	/// </summary>
	public static bool CanUse() => VmPid > 0 && ResolveDll("VMXHookDll.dll") != null;

	/// <summary>
	/// 按程序目录、DATA 目录、天猫样本目录的顺序找动态库。
	/// </summary>
	/// <param name="name">名称。</param>
	private static string ResolveDll(string name)
	{
		string root = AppDomain.CurrentDomain.BaseDirectory;
		foreach (string p in new[]
		{
			Path.Combine(root, "DATA", name),
			Path.Combine(root, name),
			Path.Combine(@"E:\WorkflowGame\DXF\样本\天猫2.0.1\Lib", name)
		})
		{
			if (File.Exists(p))
			{
				return p;
			}
		}
		return null;
	}

	/// <summary>
	/// 地图虚拟按键。
	/// </summary>
	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);

	/// <summary>天猫 159CD5A6：先注入再管道（Type=3/5），Close 时才卸 DLL；日常重连用 <see cref="Connect"/> 先连管道。</summary>
	public bool ConnectTmallOrder(string[] args)
	{
		if (ready && _pipe != null && _pipe.IsConnected)
		{
			return true;
		}
		if (VmPid <= 0 && args != null && args.Length > 0 && int.TryParse(args[0], out int p))
		{
			VmPid = p;
		}
		if (!CanUse())
		{
			LastErrorText = "内核键鼠不可用：VmPid=" + VmPid;
			return false;
		}
		ClosePipeOnly();
		if (VmRemoteInject.IsModuleLoaded(VmPid, "VMXHookDll.dll") && TryConnectPipe(3000))
		{
			if (QueryStatus())
			{
				ready = true;
				Log.ToMainSuccess("天猫内核：vmx 已有 VMXHook，管道就绪");
				return true;
			}
			ClosePipeOnly();
		}
		string dll = ResolveDll("VMXHookDll.dll");
		if (!VmRemoteInject.Inject(VmPid, dll, out uint code, out string msg))
		{
			LastErrorText = "天猫内核注入失败: " + msg;
			return false;
		}
		ActionLog.Step("输入", "天猫内核", "注入 " + msg + (code != 0 ? " rc=0x" + code.ToString("X") : ""));
		Thread.Sleep(500);
		if (!TryConnectPipe(5000))
		{
			LastErrorText = "天猫内核管道失败 " + PipePrefix + VmPid;
			return false;
		}
		if (!QueryStatus())
		{
			LastErrorText = "天猫内核状态查询失败（函数未初始化）";
			Close();
			return false;
		}
		ready = true;
		Log.ToMainSuccess("天猫内核已连接 PID=" + VmPid);
		return true;
	}

	/// <summary>
	/// 连接。
	/// </summary>
	/// <param name="args">连接参数。</param>
	public bool Connect(string[] args)
	{
		if (ready && _pipe != null && _pipe.IsConnected)
		{
			return true;
		}
		if (VmPid <= 0 && args != null && args.Length > 0 && int.TryParse(args[0], out int p))
		{
			VmPid = p;
		}
		if (!CanUse())
		{
			LastErrorText = "内核键鼠不可用：VmPid=" + VmPid;
			return false;
		}
		ClosePipeOnly();
		if (TryConnectPipe(5000))
		{
			if (QueryStatus())
			{
				ready = true;
				Log.ToMainSuccess("内核键鼠：管道已就绪（vmx 内已有 VMXHook，未重复注入）");
				return true;
			}
			ClosePipeOnly();
		}
		string dll = ResolveDll("VMXHookDll.dll");
		if (!VmRemoteInject.Inject(VmPid, dll, out uint code, out string msg))
		{
			LastErrorText = "注入 VMXHookDll 失败: " + msg;
			Log.ToMainWarning(LastErrorText);
			return false;
		}
		Log.ToMainWarning("内核键鼠: " + msg + (code != 0 ? " rc=0x" + code.ToString("X") : ""));
		Thread.Sleep(500);
		if (!TryConnectPipe(8000))
		{
			LastErrorText = "管道连接失败 " + PipePrefix + VmPid + "（restrict_backdoor=TRUE 时也可能失败）";
			return false;
		}
		if (!QueryStatus())
		{
			LastErrorText = "内核状态查询失败（VMXHook 未就绪）";
			return false;
		}
		ready = true;
		Log.ToMainSuccess("内核键鼠已连接 PID=" + VmPid);
		return true;
	}

	/// <summary>
	/// 在限定时间内连接本机输入管道。
	/// </summary>
	/// <param name="timeoutMs">超时毫秒。</param>
	private bool TryConnectPipe(int timeoutMs)
	{
		try
		{
			_pipe = new NamedPipeClientStream(".", PipePrefix + VmPid, PipeDirection.InOut, PipeOptions.None);
			_pipe.Connect(timeoutMs);
			if (QueryStatus())
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			LastErrorText = ex.Message;
			ClosePipeOnly();
		}
		return false;
	}

	/// <summary>
	/// 向驱动发状态帧，回包非 0 才算就绪。
	/// </summary>
	private bool QueryStatus()
	{
		if (!SendQueryFrame(out byte[] resp) || resp == null || resp.Length < 4)
		{
			return false;
		}
		return BitConverter.ToInt32(resp, 0) != 0;
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		ClosePipeOnly();
		ready = false;
	}

	/// <summary>
	/// 只关掉管道，不卸载已经注入的钩子。
	/// </summary>
	private void ClosePipeOnly()
	{
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		_pipe = null;
	}

	// 天猫 159CD5A6：B70D68A8 0=按下 1=抬起（与 Program.SendFrameP 相反）
	public void KeyDown(int key) => SendKeyFrame(key, 0);

	/// <summary>
	/// 按键抬起。
	/// </summary>
	public void KeyUp(int key) => SendKeyFrame(key, 1);

	/// <summary>
	/// 抬起 Shift、Ctrl、Alt，避免方向键粘住。
	/// </summary>
	public void ReleaseAllKeys()
	{
		KeyUp(KeysToKeyCode(Keys.ShiftKey));
		KeyUp(KeysToKeyCode(Keys.ControlKey));
		KeyUp(KeysToKeyCode(Keys.Alt));
	}

	/// <summary>
	/// 发送一帧键盘按下或抬起。
	/// </summary>
	/// <param name="vk">虚拟键码。</param>
	/// <param name="flag">0 按下，1 抬起。</param>
	private void SendKeyFrame(int vk, int flag)
	{
		if (!EnsureReady())
		{
			return;
		}
		lock (_ioLock)
		{
			byte[] resp = new byte[12];
			// 对齐天猫 2.0.1 实测行为：C:\WinService_Input.log 里天猫自己发的帧全是 Scan=0x0
			// （例：Key: VK=0x27, Scan=0x0, Up=0, Result=0），扫描码由 VMXHookDll 内部自行换算。
			// 我们原先传 MapVirtualKey 的扩展扫描码（Right=0x4D），与天猫不一致。如需回退改回下行。
			//int scan = (int)MapVirtualKey((uint)vk, 0);
			int scan = 0;
			if (!SendKeyFrameRaw(vk, scan, flag, out resp))
			{
				return;
			}
			Thread.Sleep(40);
		}
	}

	/// <summary>管道断了之后下一帧重连一次，避免 ready 仍为真却不再发键。</summary>
	private bool EnsureReady()
	{
		if (ready && _pipe != null && _pipe.IsConnected)
		{
			return true;
		}
		ready = false;
		return Connect(Array.Empty<string>());
	}

	/// <summary>
	/// 鼠标移动。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void MouseMove(int x, int y)
	{
		if (!EnsureReady())
		{
			return;
		}
		lock (_ioLock)
		{
			byte[] resp = new byte[12];
			SendMouseFrame(x, y, 0, out resp);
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
		MouseMove(x, y);
		Thread.Sleep(10);
		MouseButton(x, y, button);
	}

	/// <summary>
	/// 鼠标抬起。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	public void MouseUp(int x, int y, int button)
	{
		MouseMove(x, y);
		Thread.Sleep(10);
		MouseButton(x, y, 0);
	}

	/// <summary>
	/// 在当前坐标发送鼠标按键帧。0 表示抬起。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	private void MouseButton(int x, int y, int button)
	{
		if (!EnsureReady())
		{
			return;
		}
		lock (_ioLock)
		{
			int btn = button switch { 2 => 2, 4 => 4, 0 => 0, _ => 1 };
			byte[] resp = new byte[12];
			SendMouseFrame(x, y, btn, out resp);
			Thread.Sleep(40);
		}
	}

	/// <summary>
	/// 鼠标滚轮。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="direction">滚轮方向。</param>
	public void MouseWheel(int x, int y, byte direction)
	{
		if (!EnsureReady())
		{
			return;
		}
		uint w = direction == 8 ? 8u : 16u;
		lock (_ioLock)
		{
			byte[] resp = new byte[12];
			SendMouseFrame(x, y, (int)w, out resp);
			Thread.Sleep(10);
			SendMouseFrame(x, y, 0, out resp);
		}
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
		MouseMove(startX, startY);
		Thread.Sleep(30);
		MouseDown(startX, startY, 1);
		for (int i = 1; i <= 20; i++)
		{
			int x = startX + (endX - startX) * i / 20;
			int y = startY + (endY - startY) * i / 20;
			MouseMove(x, y);
			Thread.Sleep(10);
		}
		MouseUp(endX, endY, 1);
	}

	/// <summary>
	/// 把 WinForms 键值收成驱动使用的虚拟键码。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public int KeysToKeyCode(Keys key)
	{
		if (key == Keys.Shift)
		{
			key = Keys.ShiftKey;
		}
		if (key == Keys.Control)
		{
			key = Keys.ControlKey;
		}
		if (key == Keys.Alt)
		{
			key = Keys.LMenu;
		}
		return (int)(key & Keys.KeyCode);
	}

	/// <summary>
	/// 把 17 字节帧写入管道并读回 12 字节。写失败会关掉管道。
	/// </summary>
	/// <param name="frame">17 字节输入帧。</param>
	/// <param name="response12">驱动回的 12 字节。</param>
	private bool WriteFrame17(byte[] frame, out byte[] response12)
	{
		response12 = new byte[12];
		if (_pipe == null || !_pipe.IsConnected)
		{
			return false;
		}
		try
		{
			_pipe.Write(frame, 0, frame.Length);
			_pipe.Flush();
			int n = _pipe.Read(response12, 0, response12.Length);
			return n > 0;
		}
		catch (Exception ex)
		{
			LastErrorText = "管道 IO: " + ex.Message;
			return false;
		}
	}

	/// <summary>FA9A3694 键盘：type=1, vk+scancode, byte@12 0=down 1=up。</summary>
	private bool SendKeyFrameRaw(int vk, int scan, int upFlag, out byte[] response12)
	{
		byte[] frame = new byte[17];
		BitConverter.GetBytes(1).CopyTo(frame, 0);
		BitConverter.GetBytes(vk).CopyTo(frame, 4);
		BitConverter.GetBytes(scan).CopyTo(frame, 8);
		frame[12] = (byte)upFlag;
		frame[16] = (byte)upFlag;
		return WriteFrame17(frame, out response12);
	}

	/// <summary>E18413BE 鼠标：type=2, x,y, button@12, active@16。</summary>
	private bool SendMouseFrame(int x, int y, int button, out byte[] response12)
	{
		byte[] frame = new byte[17];
		BitConverter.GetBytes(2).CopyTo(frame, 0);
		BitConverter.GetBytes(x).CopyTo(frame, 4);
		BitConverter.GetBytes(y).CopyTo(frame, 8);
		BitConverter.GetBytes((uint)button).CopyTo(frame, 12);
		frame[16] = 1;
		return WriteFrame17(frame, out response12);
	}

	/// <summary>
	/// 组装类型 3 的状态查询帧。
	/// </summary>
	/// <param name="response12">驱动回的 12 字节。</param>
	private bool SendQueryFrame(out byte[] response12)
	{
		byte[] frame = new byte[17];
		BitConverter.GetBytes(3).CopyTo(frame, 0);
		return WriteFrame17(frame, out response12);
	}
}