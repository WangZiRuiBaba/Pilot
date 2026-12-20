using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool.KeyMouse;

/// <summary>
/// 硬件按键鼠标。
/// </summary>
internal class HardwareKeyMouse : IKeyMouse
{
	/// <summary>
	/// lazy。
	/// </summary>
	private static readonly Lazy<HardwareKeyMouse> lazy = new Lazy<HardwareKeyMouse>(() => new HardwareKeyMouse());

	/// <summary>
	/// M_处理。
	/// </summary>
	private IntPtr M_Handle = IntPtr.Zero;

	/// <summary>
	/// dllname。
	/// </summary>
	private const string dllname = "msdk.dll";

	/// <summary>
	/// 单例。
	/// </summary>
	public static HardwareKeyMouse Instance => lazy.Value;

	/// <summary>
	/// 连接。
	/// </summary>
	/// <param name="args">连接参数。</param>
	public bool Connect(string[] args)
	{
		try
		{
			int num = Convert.ToInt32(args[0], 16);
			int num2 = Convert.ToInt32(args[1], 16);
			int num3 = int.Parse(args[2]);
			int x = int.Parse(args[3]);
			int y = int.Parse(args[4]);
			Log.ToActive("正在连接MSDK双头键鼠,PID: " + args[0] + ",VID: " + args[1]);
			if (string.IsNullOrEmpty(args[0]) || string.IsNullOrEmpty(args[1]))
			{
				Log.ToActive($"PID/VID为空，直接尝试使用端口号连接，端口: {num3}");
				M_Handle = M_Open(num3);
				if (M_Handle == IntPtr.Zero || M_Handle == new IntPtr(-1))
				{
					Log.ToActive("MSDK双头键鼠连接失败，请检查USB设备是否已插入");
					M_Handle = IntPtr.Zero;
					return false;
				}
				Log.ToActive($"MSDK双头键鼠通过端口号连接成功! 端口: {num3}");
				return true;
			}
			try
			{
				num = Convert.ToInt32(args[0], 16);
				num2 = Convert.ToInt32(args[1], 16);
			}
			catch (Exception ex)
			{
				Log.ToActive("PID/VID格式错误: " + ex.Message + "，尝试使用端口号连接");
				M_Handle = M_Open(num3);
				if (M_Handle == IntPtr.Zero || M_Handle == new IntPtr(-1))
				{
					Log.ToActive("MSDK双头键鼠连接失败，请检查USB设备是否已插入");
					M_Handle = IntPtr.Zero;
					return false;
				}
				Log.ToActive($"MSDK双头键鼠通过端口号连接成功! 端口: {num3}");
				return true;
			}
			M_Handle = M_Open_VidPid(num2, num);
			if (M_Handle == IntPtr.Zero || M_Handle == new IntPtr(-1))
			{
				Log.ToActive($"通过PID/VID连接失败，尝试使用端口号连接，端口: {num3}");
				M_Handle = M_Open(num3);
				if (M_Handle == IntPtr.Zero || M_Handle == new IntPtr(-1))
				{
					Log.ToActive("MSDK双头键鼠连接失败，请检查USB设备是否已插入，或确认PID/VID配置是否正确");
					M_Handle = IntPtr.Zero;
					return false;
				}
				Log.ToActive($"MSDK双头键鼠通过端口号连接成功! 端口: {num3}");
				return true;
			}
			M_ResolutionUsed(M_Handle, x, y);
			M_SetAbsCfg(M_Handle, 1);
			Log.ToActive($"MSDK双头键鼠通过PID/VID连接成功! VID: 0x{num2:X4}, PID: 0x{num:X4}");
			return true;
		}
		catch (Exception ex2)
		{
			Log.ToActive("MSDK双头键鼠连接异常: " + ex2.Message);
			return false;
		}
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		if (M_Handle != IntPtr.Zero)
		{
			M_Close(M_Handle);
		}
	}

	/// <summary>
	/// 按键按下。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void KeyDown(int key)
	{
		if (M_Handle != IntPtr.Zero)
		{
			M_KeyDown(M_Handle, key);
		}
	}

	/// <summary>
	/// 按键抬起。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void KeyUp(int key)
	{
		if (M_Handle != IntPtr.Zero)
		{
			M_KeyUp(M_Handle, key);
		}
	}

	/// <summary>
	/// 鼠标移动。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void MouseMove(int x, int y)
	{
		if (M_Handle != IntPtr.Zero)
		{
			M_MoveTo3(M_Handle, x, y);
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
		if (M_Handle != IntPtr.Zero)
		{
			M_MoveTo3(M_Handle, x, y);
			Thread.Sleep(100);
			switch (button)
			{
			case 1:
				M_LeftDown(M_Handle);
				break;
			case 2:
				M_MiddleDown(M_Handle);
				break;
			case 4:
				M_RightDown(M_Handle);
				break;
			case 3:
				break;
			}
		}
	}

	/// <summary>
	/// 鼠标抬起。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	/// <param name="button">鼠标键。1 左键，2 右键，0 抬起。</param>
	public void MouseUp(int x, int y, int button)
	{
		if (M_Handle != IntPtr.Zero)
		{
			M_MoveTo3(M_Handle, x, y);
			Thread.Sleep(100);
			switch (button)
			{
			case 1:
				M_LeftUp(M_Handle);
				break;
			case 2:
				M_MiddleUp(M_Handle);
				break;
			case 4:
				M_RightUp(M_Handle);
				break;
			case 3:
				break;
			}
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
		if (M_Handle != IntPtr.Zero)
		{
			M_MoveTo3(M_Handle, x, y);
			Thread.Sleep(100);
			switch (direction)
			{
			case 8:
				M_MouseWheel(M_Handle, 1);
				break;
			case 16:
				M_MouseWheel(M_Handle, -1);
				break;
			}
		}
	}

	/// <summary>
	/// 抬起 Shift、Ctrl、Alt，避免方向键粘住。
	/// </summary>
	public void ReleaseAllKeys()
	{
		M_ReleaseAllKey(M_Handle);
		M_ReleaseAllMouse(M_Handle);
	}

	/// <summary>
	/// 鼠标拖拽。
	/// </summary>
	/// <param name="startX">拖拽起点横坐标。</param>
	/// <param name="startY">拖拽起点纵坐标。</param>
	/// <param name="endX">拖拽终点横坐标。</param>
	/// <param name="endY">拖拽终点纵坐标。</param>
	public void MouseDrag(int startX, int startY, int endX, int endY, int buttonMask = 1, int moveSteps = 20, int stepDelay = 10)
	{
		if (M_Handle == IntPtr.Zero)
		{
			return;
		}
		try
		{
			M_MoveTo3(M_Handle, startX, startY);
			Thread.Sleep(50);
			switch (buttonMask)
			{
			case 1:
				M_LeftDown(M_Handle);
				break;
			case 2:
				M_MiddleDown(M_Handle);
				break;
			case 4:
				M_RightDown(M_Handle);
				break;
			}
			Thread.Sleep(50);
			double num = (double)(endX - startX) / (double)moveSteps;
			double num2 = (double)(endY - startY) / (double)moveSteps;
			for (int i = 1; i <= moveSteps; i++)
			{
				int x = startX + (int)(num * (double)i);
				int y = startY + (int)(num2 * (double)i);
				M_MoveTo3(M_Handle, x, y);
				if (stepDelay > 0)
				{
					Thread.Sleep(stepDelay);
				}
			}
			M_MoveTo3(M_Handle, endX, endY);
			Thread.Sleep(50);
			switch (buttonMask)
			{
			case 1:
				M_LeftUp(M_Handle);
				break;
			case 2:
				M_MiddleUp(M_Handle);
				break;
			case 4:
				M_RightUp(M_Handle);
				break;
			case 3:
				break;
			}
		}
		catch (Exception ex)
		{
			Log.ToActive("MSDK硬件键鼠拖动失败: " + ex.Message);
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
		MouseDrag(startX, startY, endX, endY, 1, 20, 10);
	}

	/// <summary>
	/// 把 WinForms 键值收成驱动使用的虚拟键码。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public int KeysToKeyCode(Keys key)
	{
		return key switch
		{
			Keys.A => 4, 
			Keys.B => 5, 
			Keys.C => 6, 
			Keys.D => 7, 
			Keys.E => 8, 
			Keys.F => 9, 
			Keys.G => 10, 
			Keys.H => 11, 
			Keys.I => 12, 
			Keys.J => 13, 
			Keys.K => 14, 
			Keys.L => 15, 
			Keys.M => 16, 
			Keys.N => 17, 
			Keys.O => 18, 
			Keys.P => 19, 
			Keys.Q => 20, 
			Keys.R => 21, 
			Keys.S => 22, 
			Keys.T => 23, 
			Keys.U => 24, 
			Keys.V => 25, 
			Keys.W => 26, 
			Keys.X => 27, 
			Keys.Y => 28, 
			Keys.Z => 29, 
			Keys.NumPad1 => 89, 
			Keys.NumPad2 => 90, 
			Keys.NumPad3 => 91, 
			Keys.NumPad4 => 92, 
			Keys.NumPad5 => 93, 
			Keys.NumPad6 => 94, 
			Keys.NumPad7 => 95, 
			Keys.NumPad8 => 96, 
			Keys.NumPad9 => 97, 
			Keys.NumPad0 => 98, 
			Keys.D1 => 30, 
			Keys.D2 => 31, 
			Keys.D3 => 32, 
			Keys.D4 => 33, 
			Keys.D5 => 34, 
			Keys.D6 => 35, 
			Keys.D7 => 36, 
			Keys.D8 => 37, 
			Keys.D9 => 38, 
			Keys.D0 => 39, 
			Keys.F1 => 58, 
			Keys.F2 => 59, 
			Keys.F3 => 60, 
			Keys.F4 => 61, 
			Keys.F5 => 62, 
			Keys.F6 => 63, 
			Keys.F7 => 64, 
			Keys.F8 => 65, 
			Keys.F9 => 66, 
			Keys.F10 => 67, 
			Keys.F11 => 68, 
			Keys.F12 => 69, 
			Keys.Right => 79, 
			Keys.Left => 80, 
			Keys.Down => 81, 
			Keys.Up => 82, 
			Keys.Return => 40, 
			Keys.Escape => 41, 
			Keys.Back => 42, 
			Keys.Tab => 43, 
			Keys.Space => 44, 
			Keys.Capital => 45, 
			Keys.OemCloseBrackets => 46, 
			Keys.ControlKey => 224, 
			Keys.ShiftKey => 225, 
			Keys.Alt => 226, 
			_ => 0, 
		};
	}

	/// <summary>
	/// M_打开。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern IntPtr M_Open(int port);

	/// <summary>
	/// M_打开_Vid进程号。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern IntPtr M_Open_VidPid(int Vid, int Pid);

	/// <summary>
	/// M_扫描与打开。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern IntPtr M_ScanAndOpen();

	/// <summary>
	/// M_关闭。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_Close(IntPtr m_hdl);

	/// <summary>
	/// M_获取DevSn。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetDevSn(IntPtr m_hdl, ref int dwp_LenResponse, ref byte ucp_Response);

	/// <summary>
	/// M_设置用户数据。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetUserData(IntPtr m_hdl, int dw_LenUserData, ref byte ucp_UserData);

	/// <summary>
	/// M_Verify用户数据。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_VerifyUserData(IntPtr m_hdl, int dw_LenUserData, ref byte ucp_UserData);

	/// <summary>
	/// M_初始化参数。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_InitParam(IntPtr m_hdl);

	/// <summary>
	/// M_设置参数。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetParam(IntPtr m_hdl, int ParamType, int Param1, int Param2);

	/// <summary>
	/// M_ChkSupportMdy。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ChkSupportMdy(IntPtr m_hdl);

	/// <summary>
	/// M_获取AbsCfg。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetAbsCfg(IntPtr m_hdl);

	/// <summary>
	/// M_设置AbsCfg。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetAbsCfg(IntPtr m_hdl, int e1d0);

	/// <summary>
	/// M_设置新建Vid进程号。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetNewVidPid(IntPtr m_hdl, int mVid, int mPid, int sVid, int sPid);

	/// <summary>
	/// M_重置Vid进程号。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ResetVidPid(IntPtr m_hdl);

	/// <summary>
	/// M_获取Vid进程号。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetVidPid(IntPtr m_hdl, int IdIndex);

	/// <summary>
	/// M_ChkSupportProdStrMdy。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ChkSupportProdStrMdy(IntPtr m_hdl);

	/// <summary>
	/// M_获取ProdStr。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetProdStr(IntPtr m_hdl, int m0s1, ref int LenOfStr, ref byte ucp_Str);

	/// <summary>
	/// M_设置ProdStr。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetProdStr(IntPtr m_hdl, int m0s1, int LenOfStr, ref byte ucp_Str);

	/// <summary>
	/// M_ChkSupportEnc。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ChkSupportEnc(IntPtr m_hdl);

	/// <summary>
	/// M_ChkPwStat。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ChkPwStat(IntPtr m_hdl);

	/// <summary>
	/// M_设置Pw。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_SetPw(IntPtr m_hdl, int PwLen, int PwMaxCnt, ref byte ucp_pw);

	/// <summary>
	/// M_VerifyPw。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_VerifyPw(IntPtr m_hdl, int PwLen, ref byte ucp_pw);

	/// <summary>
	/// M_WrEnc数据。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_WrEncData(IntPtr m_hdl, int DataLen, ref byte ucp_data);

	/// <summary>
	/// M_RdEnc数据。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_RdEncData(IntPtr m_hdl, int DataLen, ref byte ucp_data);

	/// <summary>
	/// M_按键按键。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyPress(IntPtr m_hdl, int HidKeyCode, int Nbr);

	/// <summary>
	/// M_按键按下。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyDown(IntPtr m_hdl, int HidKeyCode);

	/// <summary>
	/// M_按键抬起。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyUp(IntPtr m_hdl, int HidKeyCode);

	/// <summary>
	/// M_按键状态。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyState(IntPtr m_hdl, int HidKeyCode);

	/// <summary>
	/// M_按键按键2。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyPress2(IntPtr m_hdl, int KeyCode, int Nbr);

	/// <summary>
	/// M_按键按下2。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyDown2(IntPtr m_hdl, int KeyCode);

	/// <summary>
	/// M_按键抬起2。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyUp2(IntPtr m_hdl, int KeyCode);

	/// <summary>
	/// M_按键状态2。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyState2(IntPtr m_hdl, int KeyCode);

	/// <summary>
	/// M_松开全部按键。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ReleaseAllKey(IntPtr m_hdl);

	/// <summary>
	/// M_Num锁Led状态。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_NumLockLedState(IntPtr m_hdl);

	/// <summary>
	/// M_Caps锁Led状态。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_CapsLockLedState(IntPtr m_hdl);

	/// <summary>
	/// M_滚动锁Led状态。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ScrollLockLedState(IntPtr m_hdl);

	/// <summary>
	/// M_按键输入字符串。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyInputString(IntPtr m_hdl, ref byte InputStr, int InputLen);

	/// <summary>
	/// M_按键输入字符串GBK。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyInputStringGBK(IntPtr m_hdl, ref byte InputStr, int InputLen);

	/// <summary>
	/// M_按键输入字符串Unicode。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_KeyInputStringUnicode(IntPtr m_hdl, ref byte InputStr, int InputLen);

	/// <summary>
	/// M_左点击。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_LeftClick(IntPtr m_hdl, int Nbr);

	/// <summary>
	/// M_左双点击。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_LeftDoubleClick(IntPtr m_hdl, int Nbr);

	/// <summary>
	/// M_左按下。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_LeftDown(IntPtr m_hdl);

	/// <summary>
	/// M_左抬起。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_LeftUp(IntPtr m_hdl);

	/// <summary>
	/// M_右点击。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_RightClick(IntPtr m_hdl, int Nbr);

	/// <summary>
	/// M_右按下。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_RightDown(IntPtr m_hdl);

	/// <summary>
	/// M_右抬起。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_RightUp(IntPtr m_hdl);

	/// <summary>
	/// M_Middle点击。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MiddleClick(IntPtr m_hdl, int Nbr);

	/// <summary>
	/// M_Middle按下。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MiddleDown(IntPtr m_hdl);

	/// <summary>
	/// M_Middle抬起。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MiddleUp(IntPtr m_hdl);

	/// <summary>
	/// M_松开全部鼠标。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ReleaseAllMouse(IntPtr m_hdl);

	/// <summary>
	/// M_鼠标按键状态。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MouseKeyState(IntPtr m_hdl, int MouseKeyCode);

	/// <summary>
	/// M_鼠标滚轮。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MouseWheel(IntPtr m_hdl, int Nbr);

	/// <summary>
	/// M_重置鼠标位置。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ResetMousePos(IntPtr m_hdl);

	/// <summary>
	/// M_移动R。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveR(IntPtr M_hdl, int x, int y);

	/// <summary>
	/// M_移动R_D。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveR_D(IntPtr M_hdl, int x, int y);

	/// <summary>
	/// M_移动到。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveTo(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_移动到_D。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveTo_D(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_获取Curr鼠标位置。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetCurrMousePos(IntPtr m_hdl, ref int x, ref int y);

	/// <summary>
	/// M_移动R2。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveR2(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_移动R2_D。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveR2_D(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_移动到2。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveTo2(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_移动到2_D。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveTo2_D(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_获取Curr鼠标位置2。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_GetCurrMousePos2(ref int x, ref int y);

	/// <summary>
	/// M_Resolution已用。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_ResolutionUsed(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_移动到3。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_MoveTo3(IntPtr m_hdl, int x, int y);

	/// <summary>
	/// M_Delay。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_Delay(int time);

	/// <summary>
	/// M_DelayRandom。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_DelayRandom(int Min_time, int Max_time);

	/// <summary>
	/// M_RandDomNbr。
	/// </summary>
	[DllImport("msdk.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern int M_RandDomNbr(int Min_V, int Max_V);
}
