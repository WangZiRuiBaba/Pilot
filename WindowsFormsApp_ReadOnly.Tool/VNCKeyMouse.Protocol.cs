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
/// VNC 握手和指针事件。
/// </summary>
internal partial class VNCKeyMouse
{

	/// <summary>
	/// 执行 VNC 握手
	/// 完成 VNC 协议的三步握手：协议版本交换、安全协商、初始化
	/// </summary>
	/// <returns>握手是否成功</returns>
	private bool PerformHandshake()
	{
		try
		{
			// 步骤1：交换协议版本
			if (!ExchangeProtocolVersion())
			{
				return false;
			}
			// 步骤2：协商安全认证方式
			if (!NegotiateSecurity())
			{
				return false;
			}
			// 步骤3：执行初始化（设置像素格式、编码方式等）
			if (!PerformInitialization())
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.ToActive("VNC握手过程异常: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 交换协议版本
	/// 读取服务器版本并发送客户端版本
	/// </summary>
	/// <returns>版本交换是否成功</returns>
	private bool ExchangeProtocolVersion()
	{
		byte[] array = new byte[12];
		if (stream.Read(array, 0, 12) != 12)
		{
			Log.ToActive("读取服务器版本失败");
			return false;
		}
		Encoding.ASCII.GetString(array);
		// 发送客户端支持的 VNC 协议版本
		byte[] bytes = Encoding.ASCII.GetBytes("RFB 003.008\n");
		stream.Write(bytes, 0, bytes.Length);
		return true;
	}

	/// <summary>
	/// 协商安全认证
	/// 与服务器协商使用的安全认证方式
	/// </summary>
	/// <returns>安全协商是否成功</returns>
	private bool NegotiateSecurity()
	{
		byte[] array = new byte[1];
		if (stream.Read(array, 0, 1) != 1)
		{
			Log.ToActive("读取安全类型数量失败");
			return false;
		}
		byte b = array[0];
		if (b == 0)
		{
			byte[] array2 = new byte[4];
			stream.Read(array2, 0, 4);
			int num = BitConverter.ToInt32(array2.Reverse().ToArray(), 0);
			byte[] array3 = new byte[num];
			stream.Read(array3, 0, num);
			Log.ToActive("服务器拒绝连接: " + Encoding.UTF8.GetString(array3));
			return false;
		}
		byte[] array4 = new byte[b];
		if (stream.Read(array4, 0, b) != b)
		{
			Log.ToActive("读取安全类型列表失败");
			return false;
		}
		byte b2 = 1;
		if (!((IEnumerable<byte>)array4).Contains((byte)1))
		{
			if (!((IEnumerable<byte>)array4).Contains((byte)2))
			{
				Log.ToActive("不支持的安全类型");
				return false;
			}
			b2 = 2;
		}
		stream.WriteByte(b2);
		if (b2 == 2 && !HandleVNCAuthentication())
		{
			return false;
		}
		byte[] array5 = new byte[4];
		if (stream.Read(array5, 0, 4) != 4)
		{
			Log.ToActive("读取安全结果失败");
			return false;
		}
		if (BitConverter.ToUInt32(array5.Reverse().ToArray(), 0) != 0)
		{
			Log.ToActive("安全认证失败");
			return false;
		}
		return true;
	}

	/// <summary>
	/// 处理VNCAuthentication。
	/// </summary>
	private bool HandleVNCAuthentication()
	{
		byte[] buffer = new byte[16];
		if (stream.Read(buffer, 0, 16) != 16)
		{
			Log.ToActive("读取认证挑战失败");
			return false;
		}
		stream.Write(buffer, 0, 16);
		return true;
	}

	/// <summary>
	/// Perform初始化ialization。
	/// </summary>
	private bool PerformInitialization()
	{
		stream.WriteByte(1);
		byte[] array = new byte[24];
		if (stream.Read(array, 0, 24) != 24)
		{
			Log.ToActive("读取服务器初始化消息失败");
			return false;
		}
		screenWidth = BitConverter.ToUInt16(array.Skip(0).Take(2).Reverse()
			.ToArray(), 0);
		screenHeight = BitConverter.ToUInt16(array.Skip(2).Take(2).Reverse()
			.ToArray(), 0);
		bitsPerPixel = array[4];
		depth = array[5];
		bigEndianFlag = array[6];
		trueColorFlag = array[7];
		redMax = BitConverter.ToUInt16(array.Skip(8).Take(2).Reverse()
			.ToArray(), 0);
		greenMax = BitConverter.ToUInt16(array.Skip(10).Take(2).Reverse()
			.ToArray(), 0);
		blueMax = BitConverter.ToUInt16(array.Skip(12).Take(2).Reverse()
			.ToArray(), 0);
		redShift = array[14];
		greenShift = array[15];
		blueShift = array[16];
		uint num = BitConverter.ToUInt32(array.Skip(20).Take(4).Reverse()
			.ToArray(), 0);
		byte[] array2 = new byte[num];
		if (stream.Read(array2, 0, (int)num) != num)
		{
			Log.ToActive("读取桌面名称失败");
			return false;
		}
		Encoding.UTF8.GetString(array2);
		int num2 = screenWidth * screenHeight * (bitsPerPixel / 8);
		frameBuffer = new byte[num2];
		return true;
	}

	/// <summary>
	/// 发送键盘事件
	/// 向 VNC 服务器发送按键按下或释放事件
	/// </summary>
	/// <param name="keysym">按键符号（X11 keysym）</param>
	/// <param name="down">是否按下（true=按下, false=释放）</param>
	private void SendKeyEvent(int keysym, bool down)
	{
		if (!isConnected)
		{
			return;
		}
		lock (lockObject)
		{
			// VNC 键盘事件消息格式：消息类型(1字节) + 按下标志(1字节) + 填充(2字节) + 按键符号(4字节)
			byte[] array = new byte[8]
			{
				4, // KEY_EVENT 消息类型
				down ? ((byte)1) : ((byte)0), // 按下标志
				0,
				0,
				0,
				0,
				0,
				0
			};
			// 将按键符号转换为大端序字节数组
			byte[] bytes = BitConverter.GetBytes(keysym);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Array.Copy(bytes, 0, array, 4, 4);
			stream.Write(array, 0, 8);
		}
	}

	/// <summary>
	/// 发送鼠标指针事件
	/// 向 VNC 服务器发送鼠标移动或按键事件
	/// </summary>
	/// <param name="x">鼠标 X 坐标</param>
	/// <param name="y">鼠标 Y 坐标</param>
	/// <param name="buttonMask">按键掩码（0=无按键, 1=左键, 2=中键, 4=右键）</param>
	private void SendPointerEvent(int x, int y, byte buttonMask)
	{
		if (!isConnected)
		{
			return;
		}
		lock (lockObject)
		{
			byte[] array = new byte[6] { 5, buttonMask, 0, 0, 0, 0 };
			byte[] bytes = BitConverter.GetBytes((ushort)x);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Array.Copy(bytes, 0, array, 2, 2);
			byte[] bytes2 = BitConverter.GetBytes((ushort)y);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes2);
			}
			Array.Copy(bytes2, 0, array, 4, 2);
			stream.Write(array, 0, 6);
			if (buttonMask == 0)
			{
				currentMouseX = x;
				currentMouseY = y;
			}
		}
	}
}
