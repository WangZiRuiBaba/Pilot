using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>
/// 模拟按键鼠标。
/// </summary>
internal class SimulatedKeyMouse
{
	/// <summary>
	/// conutNum。
	/// </summary>
	private static int conutNum = 0;

	/// <summary>
	/// 鼠标时间。
	/// </summary>
	private static DateTime MouseTime;

	/// <summary>
	/// 按键鼠标。
	/// </summary>
	private static IKeyMouse KeyMouse = null;

	/// <summary>
	/// pressed按键。
	/// </summary>
	public static HashSet<int> pressedKeys = new HashSet<int>();

	/// <summary>直连 VNC，不先走 Hook（已知端口时避免 Hook WaitReady 数秒阻塞）。</summary>
	public static bool ConnectVncOnly(string[] args)
	{
		if (args == null || args.Length < 2)
		{
			return false;
		}
		KeyMouse = VNCKeyMouse.Instance;
		if (!KeyMouse.Connect(args))
		{
			KeyMouse = null;
			return false;
		}
		ActionLog.Step("输入", "连接键鼠", "方式=VNC(直连)");
		return true;
	}

	/// <summary>对齐天猫 VirtualMachineForm：DMA 天猫单串 + 仅内核键鼠（Type=3，不 Hook）。</summary>
	/// <remarks>
	/// DNF 进程只影响「读内存」，键鼠 hook 本身不依赖它。所以这里不再把
	/// <c>EnsureGameProcess</c> 当硬门：访客里游戏还没启动也允许连上键鼠，
	/// 之后由 <see cref="WindowsFormsApp_ReadOnly.Game.AotuThread"/> 每 5 秒静默补绑一次。
	/// </remarks>
	public static bool ConnectVmHook(int vmPid, int compatibility, out string error)
	{
		error = "";
		if (vmPid <= 0)
		{
			error = "无效的虚拟机 PID";
			return false;
		}
		KernelKeyMouse.VmPid = vmPid;
		HookKeyMouse.VmPid = vmPid;
		if (!global::WindowsFormsApp_ReadOnly.Tool.DRV.Instance.ConnectDmaTmall(vmPid, compatibility))
		{
			string dma = global::WindowsFormsApp_ReadOnly.Tool.DRV.LastDmaError;
			error = string.IsNullOrWhiteSpace(dma) ? "DMA 连接失败（VMM INIT FAILED）" : "DMA 连接失败：" + dma;
			return false;
		}
		// 软门：访客还没开游戏时只提示一次，不阻断键鼠连接。
		if (!global::WindowsFormsApp_ReadOnly.Tool.DRV.Instance.EnsureGameProcess("DNF.exe"))
		{
			ActionLog.Step("内存", "目标进程", "访客内暂无 DNF.exe：键鼠先连上，游戏启动后自动补绑");
		}
		return ConnectTmallKernelOnly(out error);
	}

	/// <summary>天猫 SimulatedKeyMouse case 5 → 159CD5A6，无 Hook/VNC 回退。</summary>
	public static bool ConnectTmallKernelOnly(out string error)
	{
		error = "";
		if (!KernelKeyMouse.CanUse())
		{
			error = "内核键鼠不可用，请确认 DATA\\VMXHookDll.dll 与样本天猫 Lib 一致";
			return false;
		}
		KeyMouse = KernelKeyMouse.Instance;
		if (!KernelKeyMouse.Instance.ConnectTmallOrder(new[] { KernelKeyMouse.VmPid.ToString() }))
		{
			error = string.IsNullOrWhiteSpace(KernelKeyMouse.LastErrorText)
				? "天猫内核管道失败"
				: KernelKeyMouse.LastErrorText;
			KeyMouse = null;
			return false;
		}
		ActionLog.Step("输入", "连接键鼠", "方式=天猫内核");
		return true;
	}

	/// <summary>
	/// 连接内核在ly。
	/// </summary>
	public static bool ConnectKernelOnly(out string error)
	{
		error = "";
		if (!KernelKeyMouse.CanUse())
		{
			error = "内核键鼠不可用：VmPid=" + KernelKeyMouse.VmPid
				+ "，请确认 DATA\\VMXHookDll.dll 存在并以管理员运行。";
			return false;
		}
		KeyMouse = KernelKeyMouse.Instance;
		if (!KeyMouse.Connect(Array.Empty<string>()))
		{
			error = string.IsNullOrWhiteSpace(KernelKeyMouse.LastErrorText)
				? "内核管道连接或注入失败"
				: KernelKeyMouse.LastErrorText;
			KeyMouse = null;
			return false;
		}
		ActionLog.Step("输入", "连接键鼠", "方式=内核(管道)");
		return true;
	}

	/// <summary>
	/// 连接钩子在ly。
	/// </summary>
	public static bool ConnectHookOnly(out string error)
	{
		error = "";
		if (!HookKeyMouse.CanUse())
		{
			error = "Hook 不可用：VmPid=" + HookKeyMouse.VmPid
				+ "，请确认程序目录 DATA 下有 VMInputLib.dll / VMInputHook64.dll，并以管理员运行。";
			return false;
		}
		KeyMouse = HookKeyMouse.Instance;
		if (!KeyMouse.Connect(args: System.Array.Empty<string>()))
		{
			error = string.IsNullOrWhiteSpace(HookKeyMouse.LastErrorText)
				? "Hook 注入或初始化失败"
				: HookKeyMouse.LastErrorText;
			return false;
		}
		ActionLog.Step("输入", "连接键鼠", "方式=Hook");
		return true;
	}

	/// <summary>
	/// 是否按键鼠标就绪。
	/// </summary>
	public static bool IsKeyMouseReady => KeyMouse != null;

	/// <summary>
	/// 连接。
	/// </summary>
	/// <param name="index">从 0 开始的序号。</param>
	/// <param name="args">连接参数。</param>
	public static bool Connect(int index, string[] args)
	{
		if (KernelKeyMouse.CanUse())
		{
			KeyMouse = KernelKeyMouse.Instance;
			if (KeyMouse.Connect(args))
			{
				return true;
			}
			Log.ToMainWarning("内核键鼠不可用: " + KernelKeyMouse.LastErrorText);
		}
		if (HookKeyMouse.CanUse())
		{
			KeyMouse = HookKeyMouse.Instance;
			if (KeyMouse.Connect(args))
			{
				return true;
			}
			Log.ToMainWarning("Hook键鼠不可用: " + HookKeyMouse.LastErrorText);
		}
		if (args == null || args.Length < 2)
		{
			Log.ToMainWarning("键鼠: 无 VNC/硬件参数，拒绝回退连接（请使用 Hook 或填写 host/port）");
			return false;
		}
		if (index == 1)
		{
			KeyMouse = HardwareKeyMouse.Instance;
		}
		else
		{
			KeyMouse = VNCKeyMouse.Instance;
		}
		ActionLog.Step("输入", "连接键鼠", $"方式={(index == 1 ? "硬件" : "VNC")} 参数条数={(args == null ? 0 : args.Length)}");
		return KeyMouse.Connect(args);
	}

	/// <summary>
	/// 鼠标移动。
	/// </summary>
	public static void MouseMove(CoordinateType coor)
	{
		Global.g_WorkThread = true;
		ActionLog.At("输入", "移动到", coor.X, coor.Y);
		KeyMouse.MouseMove(coor.X, coor.Y);
	}

	/// <summary>
	/// 在 <paramref name="minMs"/> 与 <paramref name="maxMs"/> 之间随机停一下。下限不小于 0，上限必须大于下限。
	/// </summary>
	private static void SleepRange(int minMs, int maxMs)
	{
		if (minMs < 0)
		{
			minMs = 0;
		}
		if (maxMs <= minMs)
		{
			maxMs = minMs + 1;
		}
		Thread.Sleep(new Random().Next(minMs, maxMs));
	}

	/// <summary>
	/// 鼠标点击。
	/// </summary>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	/// <param name="delay">按下前的随机等待下限（毫秒）。大于区间上限时按该下限等待，避免 Random 抛 minValue &gt; maxValue。</param>
	/// <param name="sleep">抬起后的固定等待（毫秒）。</param>
	public static void MouseClick(CoordinateType coor, MouseButton button = MouseButton.Left, int delay = 30, int sleep = 80, int conut = 1, bool single = false)
	{
		Global.g_WorkThread = true;
		ActionLog.At("输入", "点击开始", coor.X, coor.Y, $"按钮={button} 次数={conut} 单次={single}");
		if (DateTime.Now.Subtract(MouseTime).TotalMinutes > 5.0)
		{
			KeyMouse.MouseMove(GameCoordinate.reset0.X, GameCoordinate.reset0.Y);
			SleepRange(delay, 80);
			KeyMouse.MouseDown(GameCoordinate.reset0.X, GameCoordinate.reset0.Y, (int)button);
			SleepRange(delay, 80);
			KeyMouse.MouseUp(GameCoordinate.reset0.X, GameCoordinate.reset0.Y, (int)button);
			SleepRange(delay, 80);
			KeyMouse.MouseMove(GameCoordinate.reset1.X, GameCoordinate.reset1.Y);
			SleepRange(delay, 80);
			KeyMouse.MouseDown(GameCoordinate.reset1.X, GameCoordinate.reset1.Y, (int)button);
			SleepRange(delay, 80);
			KeyMouse.MouseUp(GameCoordinate.reset1.X, GameCoordinate.reset1.Y, (int)button);
			MouseTime = DateTime.Now;
		}
		KeyMouse.MouseMove(coor.X, coor.Y);
		for (int i = 0; i < conut; i++)
		{
			SleepRange(delay, 50);
			KeyMouse.MouseDown(coor.X, coor.Y, (int)button);
			ActionLog.At("输入", "按下", coor.X, coor.Y, $"按钮={button} 第{i + 1}/{conut}次");
			SleepRange(delay, 50);
			KeyMouse.MouseUp(coor.X, coor.Y, (int)button);
			ActionLog.At("输入", "抬起", coor.X, coor.Y, $"按钮={button} 第{i + 1}/{conut}次");
			Thread.Sleep(sleep);
		}
		if (single)
		{
			KeyMouse.MouseMove(1030, 575);
			ActionLog.At("输入", "移开鼠标", 1030, 575);
		}
	}

	/// <summary>
	/// 按键按下。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static void KeyDown(Keys key)
	{
		if (KeyMouse == null)
		{
			return;
		}
		Global.g_WorkThread = true;
		int num = KeyMouse.KeysToKeyCode(key);
		if (num > 0)
		{
			KeyMouse.KeyDown(num);
			ActionLog.Step("输入", "按键按下", $"键={key} 码={num}");
			pressedKeys.Add(num);
		}
	}

	/// <summary>
	/// 按键抬起。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static void KeyUp(Keys key)
	{
		if (KeyMouse == null)
		{
			return;
		}
		Global.g_WorkThread = true;
		int num = KeyMouse.KeysToKeyCode(key);
		if (num > 0)
		{
			KeyMouse.KeyUp(num);
			ActionLog.Step("输入", "按键抬起", $"键={key} 码={num}");
			if (pressedKeys.Contains(num))
			{
				pressedKeys.Remove(num);
			}
		}
	}

	/// <summary>
	/// 按键按键。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static void KeyPress(Keys key, int delay = 20, int sleep = 80)
	{
		if (KeyMouse == null)
		{
			return;
		}
		Global.g_WorkThread = true;
		int num = KeyMouse.KeysToKeyCode(key);
		if (num > 0)
		{
			int num2 = KeyMouse.KeysToKeyCode(Keys.ShiftKey);
			if (num != num2 && conutNum > 10)
			{
				KeyMouse.KeyDown(num2);
				Thread.Sleep(20);
				KeyMouse.KeyUp(num2);
				conutNum = 0;
			}
			KeyMouse.KeyDown(num);
			ActionLog.Step("输入", "按键", $"键={key} 码={num} 按住={sleep}ms");
			Thread.Sleep(sleep);
			KeyMouse.KeyUp(num);
			Thread.Sleep(delay);
			conutNum++;
		}
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public static void Send(int num)
	{
		Global.g_WorkThread = true;
		Keys[] array = new Keys[10]
		{
			Keys.D0,
			Keys.D1,
			Keys.D2,
			Keys.D3,
			Keys.D4,
			Keys.D5,
			Keys.D6,
			Keys.D7,
			Keys.D8,
			Keys.D9
		};
		string text = num.ToString();
		ActionLog.Step("输入", "输入数字", $"内容={text}");
		foreach (char c in text)
		{
			if (char.IsDigit(c))
			{
				int num2 = c - 48;
				KeyPress(array[num2], 50);
			}
		}
	}

	/// <summary>
	/// 鼠标拖拽。
	/// </summary>
	public static void MouseDrag(CoordinateType statr, CoordinateType end)
	{
		Global.g_WorkThread = true;
		ActionLog.FromTo("输入", "拖拽", statr.X, statr.Y, end.X, end.Y);
		KeyMouse.MouseDrag(statr.X, statr.Y, end.X, end.Y);
	}

	/// <summary>
	/// 抬起 Shift、Ctrl、Alt，避免方向键粘住。
	/// </summary>
	public static void ReleaseAllKeys()
	{
		if (KeyMouse == null)
		{
			pressedKeys.Clear();
			return;
		}
		Global.g_WorkThread = true;
		bool anyDir = Global.g_KeyUp || Global.g_KeyDown || Global.g_KeyLeft || Global.g_KeyRight;
		if (pressedKeys.Count > 0 || anyDir)
		{
			ActionLog.Step("输入", "释放全部按键", $"已按下={pressedKeys.Count} 方向={anyDir}");
		}
		foreach (int pressedKey in pressedKeys)
		{
			KeyMouse.KeyUp(pressedKey);
		}
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Up));
		Global.g_KeyUp = false;
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Down));
		Global.g_KeyDown = false;
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Left));
		Global.g_KeyLeft = false;
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Right));
		Global.g_KeyRight = false;
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.ControlKey));
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Alt));
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.ShiftKey));
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Space));
		KeyMouse.KeyUp(KeyMouse.KeysToKeyCode(Keys.Return));
		if (pressedKeys.Count > 0)
		{
			pressedKeys.Clear();
		}
	}

	/// <summary>
	/// 鼠标滚轮。
	/// </summary>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	public static void MouseWheel(CoordinateType coor, MouseButton button = MouseButton.WheelUp, int count = 10)
	{
		Global.g_WorkThread = true;
		ActionLog.At("输入", "滚轮", coor.X, coor.Y, $"方向={button} 次数={count}");
		for (int i = 0; i < count; i++)
		{
			KeyMouse.MouseWheel(coor.X, coor.Y, (byte)button);
		}
	}

	/// <summary>
	/// 释放。
	/// </summary>
	public static void Dispose()
	{
		if (KeyMouse == null)
		{
			return;
		}
		ActionLog.Step("输入", "释放键鼠连接");
		KeyMouse.Close();
		KeyMouse = null;
	}
}
