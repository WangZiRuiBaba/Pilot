using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 连接、键盘和鼠标输入。
/// </summary>
internal partial class VNCKeyMouse
{

	/// <summary>
	/// 鼠标拖拽。
	/// </summary>
	/// <param name="startX">拖拽起点横坐标。</param>
	/// <param name="startY">拖拽起点纵坐标。</param>
	/// <param name="endX">拖拽终点横坐标。</param>
	/// <param name="endY">拖拽终点纵坐标。</param>
	public void MouseDrag(int startX, int startY, int endX, int endY, int buttonMask = 1, int moveSteps = 50, int stepDelay = 10)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			Random random = new Random();
			int x = startX + random.Next(-3, 4);
			int y = startY + random.Next(-3, 4);
			MouseMove(x, y);
			Thread.Sleep(random.Next(50, 150));
			MouseMove(startX, startY);
			Thread.Sleep(random.Next(80, 200));
			MouseDown(startX, startY, buttonMask);
			Thread.Sleep(random.Next(100, 250));
			double num = Math.Sqrt(Math.Pow(endX - startX, 2.0) + Math.Pow(endY - startY, 2.0));
			int num2 = Math.Max(12, Math.Min(moveSteps, (int)(num / 4.0)));
			BezierControlPoints controlPoints = GenerateBezierControlPoints(startX, startY, endX, endY, num, random);
			for (int i = 1; i <= num2; i++)
			{
				double t = (double)i / (double)num2;
				BezierPoint bezierPoint = CalculateBezierPoint(t, controlPoints);
				int x2 = (int)bezierPoint.X + random.Next(-1, 2);
				int y2 = (int)bezierPoint.Y + random.Next(-1, 2);
				SendPointerEvent(x2, y2, (byte)buttonMask);
				int num3 = CalculateDragDelay(num, i, num2, stepDelay, random);
				if (num3 > 0)
				{
					Thread.Sleep(num3);
				}
			}
			SendPointerEvent(endX, endY, (byte)buttonMask);
			Thread.Sleep(random.Next(80, 180));
			MouseUp(endX, endY, buttonMask);
			Thread.Sleep(random.Next(50, 150));
		}
		catch (Exception ex)
		{
			Log.ToActive("执行鼠标拖动失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 连接到 VNC 服务器
	/// 建立 TCP 连接并执行 VNC 握手协议
	/// </summary>
	/// <param name="args">连接参数数组，args[0]=主机地址，args[1]=端口号</param>
	/// <returns>连接是否成功</returns>
	public bool Connect(string[] args)
	{
		try
		{
			serverHost = args[0];
			serverPort = int.Parse(args[1]);
			tcpClient = new TcpClient();
			tcpClient.Connect(serverHost, serverPort);
			stream = tcpClient.GetStream();
			// 执行 VNC 握手协议
			if (!PerformHandshake())
			{
				Log.ToActive("VNC握手失败");
				Disconnect();
				return false;
			}
			isConnected = true;
			// 初始化鼠标位置到屏幕中心
			currentMouseX = screenWidth / 2;
			currentMouseY = screenHeight / 2;
			mousePositionInitialized = true;
			// 请求完整的帧缓冲更新
			RequestFramebufferUpdate(0, 0, screenWidth, screenHeight, incremental: false);
			return true;
		}
		catch (Exception ex)
		{
			Log.ToActive("VNC连接失败: " + ex.Message);
			Disconnect();
			return false;
		}
	}

	/// <summary>
	/// 关闭连接
	/// 断开与 VNC 服务器的连接
	/// </summary>
	public void Close()
	{
		if (isConnected)
		{
			Disconnect();
		}
	}

	/// <summary>
	/// 按下按键
	/// 向 VNC 服务器发送按键按下事件
	/// </summary>
	/// <param name="key">按键代码</param>
	public void KeyDown(int key)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			SendKeyEvent(key, down: true);
		}
		catch (Exception ex)
		{
			Log.ToActive("发送按键按下事件失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 释放按键
	/// 向 VNC 服务器发送按键释放事件
	/// </summary>
	/// <param name="key">按键代码</param>
	public void KeyUp(int key)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			SendKeyEvent(key, down: false);
		}
		catch (Exception ex)
		{
			Log.ToActive("发送按键释放事件失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 释放所有按键
	/// 释放所有修饰键（Shift、Ctrl、Alt、Win等）
	/// </summary>
	public void ReleaseAllKeys()
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			// 释放所有修饰键（键码：65505=Shift, 65506=Ctrl, 65507=Alt, 65508=Win, 65513=AltGr, 65514=NumLock等）
			KeyUp(65505);
			KeyUp(65506);
			KeyUp(65507);
			KeyUp(65508);
			KeyUp(65513);
			KeyUp(65514);
		}
		catch (Exception ex)
		{
			Log.ToActive("释放所有按键失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 移动鼠标
	/// 将鼠标移动到指定坐标，使用贝塞尔曲线模拟自然移动
	/// </summary>
	/// <param name="x">目标 X 坐标</param>
	/// <param name="y">目标 Y 坐标</param>
	public void MouseMove(int x, int y)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			Random rand = new Random();
			int num;
			int num2;
			if (mousePositionInitialized)
			{
				num = currentMouseX;
				num2 = currentMouseY;
			}
			else
			{
				num = screenWidth / 2;
				num2 = screenHeight / 2;
				mousePositionInitialized = true;
			}
			double num3 = Math.Sqrt(Math.Pow(x - num, 2.0) + Math.Pow(y - num2, 2.0));
			if (num3 < 5.0)
			{
				SendPointerEvent(x, y, 0);
				currentMouseX = x;
				currentMouseY = y;
			}
			else
			{
				PerformCurvedMovement(num, num2, x, y, num3, rand);
				SendPointerEvent(x, y, 0);
				currentMouseX = x;
				currentMouseY = y;
			}
		}
		catch (Exception ex)
		{
			Log.ToActive("发送鼠标移动事件失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 鼠标按下。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void MouseDown(int x, int y, int buttonMask)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			Random random = new Random();
			MouseMove(x, y);
			Thread.Sleep(random.Next(30, 80));
			int x2 = x + random.Next(-1, 2);
			int y2 = y + random.Next(-1, 2);
			SendPointerEvent(x2, y2, (byte)buttonMask);
		}
		catch (Exception ex)
		{
			Log.ToActive("发送鼠标按下事件失败: " + ex.Message);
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
		if (!isConnected)
		{
			return;
		}
		try
		{
			Random random = new Random();
			int x2 = x + random.Next(-1, 2);
			int y2 = y + random.Next(-1, 2);
			Thread.Sleep(random.Next(10, 50));
			SendPointerEvent(x2, y2, 0);
			Thread.Sleep(random.Next(20, 60));
		}
		catch (Exception ex)
		{
			Log.ToActive("发送鼠标释放事件失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 鼠标滚轮。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void MouseWheel(int x, int y, byte buttonMask)
	{
		if (!isConnected)
		{
			return;
		}
		try
		{
			Random random = new Random();
			SendPointerEvent(x, y, buttonMask);
			Thread.Sleep(random.Next(20, 50));
			SendPointerEvent(x, y, 0);
		}
		catch (Exception ex)
		{
			Log.ToActive("发送鼠标滚轮事件失败: " + ex.Message);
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
		MouseDrag(startX, startY, endX, endY, 1, 20);
	}

	/// <summary>
	/// 把 WinForms 键值收成驱动使用的虚拟键码。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public int KeysToKeyCode(Keys key)
	{
		return key switch
		{
			Keys.A => 97, 
			Keys.B => 98, 
			Keys.C => 99, 
			Keys.D => 100, 
			Keys.E => 101, 
			Keys.F => 102, 
			Keys.G => 103, 
			Keys.H => 104, 
			Keys.I => 105, 
			Keys.J => 106, 
			Keys.K => 107, 
			Keys.L => 108, 
			Keys.M => 109, 
			Keys.N => 110, 
			Keys.O => 111, 
			Keys.P => 112, 
			Keys.Q => 113, 
			Keys.R => 114, 
			Keys.S => 115, 
			Keys.T => 116, 
			Keys.U => 117, 
			Keys.V => 118, 
			Keys.W => 119, 
			Keys.X => 120, 
			Keys.Y => 121, 
			Keys.Z => 122, 
			Keys.NumPad1 => 65457, 
			Keys.NumPad2 => 65458, 
			Keys.NumPad3 => 65459, 
			Keys.NumPad4 => 65460, 
			Keys.NumPad5 => 65461, 
			Keys.NumPad6 => 65462, 
			Keys.NumPad7 => 65463, 
			Keys.NumPad8 => 65464, 
			Keys.NumPad9 => 65465, 
			Keys.NumPad0 => 65456, 
			Keys.F1 => 65470, 
			Keys.F2 => 65471, 
			Keys.F3 => 65472, 
			Keys.F4 => 65473, 
			Keys.F5 => 65474, 
			Keys.F6 => 65475, 
			Keys.F7 => 65476, 
			Keys.F8 => 65477, 
			Keys.F9 => 65478, 
			Keys.F10 => 65479, 
			Keys.F11 => 65480, 
			Keys.F12 => 65481, 
			Keys.Right => 65363, 
			Keys.Left => 65361, 
			Keys.Down => 65364, 
			Keys.Up => 65362, 
			Keys.D1 => 49, 
			Keys.D2 => 50, 
			Keys.D3 => 51, 
			Keys.D4 => 52, 
			Keys.D5 => 53, 
			Keys.D6 => 54, 
			Keys.D7 => 55, 
			Keys.D8 => 56, 
			Keys.D9 => 57, 
			Keys.D0 => 48, 
			Keys.Return => 65293, 
			Keys.Escape => 65307, 
			Keys.Back => 65288, 
			Keys.Tab => 65289, 
			Keys.Space => 32, 
			Keys.Capital => 65509, 
			Keys.OemCloseBrackets => 61, 
			Keys.ControlKey => 65507, 
			Keys.ShiftKey => 65505, 
			Keys.Alt => 65513, 
			_ => 0, 
		};
	}
}
