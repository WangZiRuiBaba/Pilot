#nullable enable annotations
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
/// 帧缓冲、截图和断开。
/// </summary>
internal partial class VNCKeyMouse
{

	/// <summary>
	/// 请求帧缓冲更新
	/// 向 VNC 服务器请求指定区域的屏幕更新
	/// </summary>
	/// <param name="x">区域左上角 X 坐标</param>
	/// <param name="y">区域左上角 Y 坐标</param>
	/// <param name="width">区域宽度</param>
	/// <param name="height">区域高度</param>
	/// <param name="incremental">是否增量更新（true=只更新变化部分, false=完整更新）</param>
	public void RequestFramebufferUpdate(int x, int y, int width, int height, bool incremental)
	{
		if (!isConnected)
		{
			return;
		}
		lock (lockObject)
		{
			// VNC 帧缓冲更新请求消息格式：消息类型(1字节) + 增量标志(1字节) + X(2字节) + Y(2字节) + 宽度(2字节) + 高度(2字节)
			byte[] array = new byte[10]
			{
				3, // FRAMEBUFFER_UPDATE_REQUEST 消息类型
				incremental ? ((byte)1) : ((byte)0), // 增量更新标志
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			// 将坐标和尺寸转换为大端序字节数组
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
			byte[] bytes3 = BitConverter.GetBytes((ushort)width);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes3);
			}
			Array.Copy(bytes3, 0, array, 6, 2);
			byte[] bytes4 = BitConverter.GetBytes((ushort)height);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes4);
			}
			Array.Copy(bytes4, 0, array, 8, 2);
			stream.Write(array, 0, 10);
		}
	}

	/// <summary>
	/// 断开连接
	/// 关闭与 VNC 服务器的连接并清理资源
	/// </summary>
	public void Disconnect()
	{
		try
		{
			isConnected = false;
			mousePositionInitialized = false;
			stream?.Close();
			tcpClient?.Close();
			frameBuffer = null;
		}
		catch (Exception ex)
		{
			Log.ToActive("断开VNC连接失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 获取屏幕尺寸
	/// </summary>
	/// <returns>屏幕尺寸（宽度和高度）</returns>
	public Size GetScreenSize()
	{
		return new Size(screenWidth, screenHeight);
	}

	/// <summary>
	/// 获取当前鼠标位置
	/// </summary>
	/// <returns>当前鼠标坐标，如果未初始化则返回屏幕中心</returns>
	public Point GetCurrentMousePosition()
	{
		if (!mousePositionInitialized)
		{
			return new Point(screenWidth / 2, screenHeight / 2);
		}
		return new Point(currentMouseX, currentMouseY);
	}

	/// <summary>
	/// 释放。
	/// </summary>
	public void Dispose()
	{
		Disconnect();
	}

	/// <summary>
	/// 抓取画面。
	/// </summary>
	public Bitmap? CaptureScreen()
	{
		if (!isConnected || frameBuffer == null)
		{
			Log.ToActive("VNC未连接或帧缓冲区未初始化");
			return null;
		}
		try
		{
			RequestFramebufferUpdate(0, 0, screenWidth, screenHeight, incremental: false);
			if (!WaitForFramebufferUpdate())
			{
				return null;
			}
			return CreateBitmapFromFrameBuffer();
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// 抓取区域。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public Bitmap? CaptureRegion(int x, int y, int width, int height)
	{
		if (!isConnected || frameBuffer == null)
		{
			Log.ToActive("VNC未连接或帧缓冲区未初始化");
			return null;
		}
		try
		{
			if (x < 0 || y < 0 || x + width > screenWidth || y + height > screenHeight)
			{
				return null;
			}
			RequestFramebufferUpdate(x, y, width, height, incremental: false);
			if (!WaitForFramebufferUpdate())
			{
				return null;
			}
			return CreateBitmapFromFrameBuffer(x, y, width, height);
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// 等待用于帧buffer更新。
	/// </summary>
	/// <param name="timeoutMs">超时毫秒。</param>
	private bool WaitForFramebufferUpdate(int timeoutMs = 5000)
	{
		DateTime now = DateTime.Now;
		while ((DateTime.Now - now).TotalMilliseconds < (double)timeoutMs)
		{
			NetworkStream? networkStream = stream;
			if (networkStream != null && networkStream.DataAvailable)
			{
				try
				{
					byte[] array = new byte[1];
					if (stream.Read(array, 0, 1) == 1)
					{
						if (array[0] == 0)
						{
							return ProcessFramebufferUpdate();
						}
						SkipUnknownMessage(array[0]);
					}
				}
				catch (Exception ex)
				{
					Log.ToActive("处理帧缓冲区更新时出错: " + ex.Message);
					return false;
				}
			}
			Thread.Sleep(10);
		}
		return false;
	}

	/// <summary>
	/// 进程帧buffer更新。
	/// </summary>
	private bool ProcessFramebufferUpdate()
	{
		try
		{
			stream?.ReadByte();
			byte[] array = new byte[2];
			NetworkStream? networkStream = stream;
			if (networkStream == null || networkStream.Read(array, 0, 2) != 2)
			{
				return false;
			}
			ushort num = BitConverter.ToUInt16(array.Reverse().ToArray(), 0);
			for (int i = 0; i < num; i++)
			{
				if (!ProcessRectangle())
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 进程矩形angle。
	/// </summary>
	private bool ProcessRectangle()
	{
		try
		{
			byte[] array = new byte[12];
			NetworkStream? networkStream = stream;
			if (networkStream == null || networkStream.Read(array, 0, 12) != 12)
			{
				return false;
			}
			ushort x = BitConverter.ToUInt16(array.Skip(0).Take(2).Reverse()
				.ToArray(), 0);
			ushort y = BitConverter.ToUInt16(array.Skip(2).Take(2).Reverse()
				.ToArray(), 0);
			ushort width = BitConverter.ToUInt16(array.Skip(4).Take(2).Reverse()
				.ToArray(), 0);
			ushort height = BitConverter.ToUInt16(array.Skip(6).Take(2).Reverse()
				.ToArray(), 0);
			int encoding = BitConverter.ToInt32(array.Skip(8).Take(4).Reverse()
				.ToArray(), 0);
			return ProcessPixelData(x, y, width, height, encoding);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 进程Pixel数据。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	private bool ProcessPixelData(int x, int y, int width, int height, int encoding)
	{
		try
		{
			return encoding switch
			{
				0 => ProcessRawEncoding(x, y, width, height), 
				1 => ProcessCopyRectEncoding(x, y, width, height), 
				_ => SkipEncodingData(encoding), 
			};
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 进程RawEncoding。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	private bool ProcessRawEncoding(int x, int y, int width, int height)
	{
		try
		{
			int num = bitsPerPixel / 8;
			int num2 = width * height * num;
			byte[] array = new byte[num2];
			NetworkStream? networkStream = stream;
			if (networkStream == null || networkStream.Read(array, 0, num2) != num2)
			{
				return false;
			}
			lock (frameBufferLock)
			{
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						int sourceIndex = (i * width + j) * num;
						int num3 = ((y + i) * screenWidth + (x + j)) * num;
						if (num3 + num <= frameBuffer?.Length)
						{
							Array.Copy(array, sourceIndex, frameBuffer, num3, num);
						}
					}
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 进程复制矩形Encoding。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	private bool ProcessCopyRectEncoding(int x, int y, int width, int height)
	{
		try
		{
			byte[] array = new byte[4];
			NetworkStream? networkStream = stream;
			if (networkStream == null || networkStream.Read(array, 0, 4) != 4)
			{
				return false;
			}
			ushort num = BitConverter.ToUInt16(array.Take(2).Reverse().ToArray(), 0);
			ushort num2 = BitConverter.ToUInt16(array.Skip(2).Take(2).Reverse()
				.ToArray(), 0);
			lock (frameBufferLock)
			{
				int num3 = bitsPerPixel / 8;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						int num4 = ((num2 + i) * screenWidth + (num + j)) * num3;
						int num5 = ((y + i) * screenWidth + (x + j)) * num3;
						if (num4 + num3 <= frameBuffer?.Length && num5 + num3 <= frameBuffer?.Length)
						{
							Array.Copy(frameBuffer, num4, frameBuffer, num5, num3);
						}
					}
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 跳过Encoding数据。
	/// </summary>
	private bool SkipEncodingData(int encoding)
	{
		try
		{
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 跳过Unknown消息。
	/// </summary>
	private void SkipUnknownMessage(byte messageType)
	{
	}

	/// <summary>
	/// 创建Bitmap从帧缓冲。
	/// </summary>
	private Bitmap CreateBitmapFromFrameBuffer()
	{
		return CreateBitmapFromFrameBuffer(0, 0, screenWidth, screenHeight);
	}

	/// <summary>
	/// 创建Bitmap从帧缓冲。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	private Bitmap CreateBitmapFromFrameBuffer(int x, int y, int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
		lock (frameBufferLock)
		{
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
			try
			{
				int num = bitsPerPixel / 8;
				int stride = bitmapData.Stride;
				IntPtr scan = bitmapData.Scan0;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						int num2 = ((y + i) * screenWidth + (x + j)) * num;
						if (num2 + num <= frameBuffer?.Length)
						{
							Color color = ConvertPixelToColor(frameBuffer, num2);
							int num3 = i * stride + j * 4;
							Marshal.WriteByte(scan, num3, color.B);
							Marshal.WriteByte(scan, num3 + 1, color.G);
							Marshal.WriteByte(scan, num3 + 2, color.R);
							Marshal.WriteByte(scan, num3 + 3, byte.MaxValue);
						}
					}
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
		}
		return bitmap;
	}

	/// <summary>
	/// 转换Pixel到颜色。
	/// </summary>
	/// <param name="index">从 0 开始的序号。</param>
	private Color ConvertPixelToColor(byte[] buffer, int index)
	{
		try
		{
			switch (bitsPerPixel / 8)
			{
			case 4:
			{
				byte blue3 = buffer[index];
				byte green3 = buffer[index + 1];
				byte red3 = buffer[index + 2];
				return Color.FromArgb(255, red3, green3, blue3);
			}
			case 3:
			{
				byte blue2 = buffer[index];
				byte green2 = buffer[index + 1];
				byte red2 = buffer[index + 2];
				return Color.FromArgb(255, red2, green2, blue2);
			}
			case 2:
			{
				ushort num = BitConverter.ToUInt16(buffer, index);
				int red = ((num >> 11) & 0x1F) * 255 / 31;
				int green = ((num >> 5) & 0x3F) * 255 / 63;
				int blue = (num & 0x1F) * 255 / 31;
				return Color.FromArgb(255, red, green, blue);
			}
			default:
				return Color.Black;
			}
		}
		catch (Exception)
		{
			return Color.Black;
		}
	}

	/// <summary>
	/// 保存画面shot。
	/// </summary>
	public bool SaveScreenshot(string filePath, ImageFormat? format = null)
	{
		try
		{
			using Bitmap bitmap = CaptureScreen();
			if (bitmap == null)
			{
				Log.ToActive("截图失败，无法保存");
				return false;
			}
			ImageFormat format2 = format ?? ImageFormat.Png;
			bitmap.Save(filePath, format2);
			Log.ToActive("截图已保存到: " + filePath);
			return true;
		}
		catch (Exception ex)
		{
			Log.ToActive("保存截图失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 保存区域画面shot。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public bool SaveRegionScreenshot(string filePath, int x, int y, int width, int height, ImageFormat? format = null)
	{
		try
		{
			using Bitmap bitmap = CaptureRegion(x, y, width, height);
			if (bitmap == null)
			{
				Log.ToActive("区域截图失败，无法保存");
				return false;
			}
			ImageFormat format2 = format ?? ImageFormat.Png;
			bitmap.Save(filePath, format2);
			Log.ToActive("区域截图已保存到: " + filePath);
			return true;
		}
		catch (Exception ex)
		{
			Log.ToActive("保存区域截图失败: " + ex.Message);
			return false;
		}
	}
}
