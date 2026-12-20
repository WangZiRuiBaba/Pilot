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
/// VNC 键盘鼠标控制类（单例模式）
/// 实现通过 VNC 协议控制虚拟机的键盘和鼠标操作，支持贝塞尔曲线模拟自然移动
/// 曲线移动、键鼠、协议和帧缓冲分在 VNCKeyMouse.Move、Input、Protocol、Frame。
/// </summary>
internal partial class VNCKeyMouse : IKeyMouse
{
	/// <summary>
	/// 贝塞尔曲线点结构体
	/// 表示贝塞尔曲线上的一个点坐标
	/// </summary>
	private struct BezierPoint
	{
		/// <summary>
		/// X 坐标
		/// </summary>
		public double X { get; set; }

		/// <summary>
		/// Y 坐标
		/// </summary>
		public double Y { get; set; }

		/// <summary>
		/// 构造函数
		/// </summary>
		/// <param name="x">X 坐标</param>
		/// <param name="y">Y 坐标</param>
		public BezierPoint(double x, double y)
		{
			X = x;
			Y = y;
		}
	}

	/// <summary>
	/// 贝塞尔曲线控制点结构体
	/// 存储三次贝塞尔曲线的四个控制点（P0起点, P1控制点1, P2控制点2, P3终点）
	/// </summary>
	private struct BezierControlPoints
	{
		/// <summary>
		/// 起点 P0
		/// </summary>
		public BezierPoint P0 { get; set; }

		/// <summary>
		/// 控制点1 P1
		/// </summary>
		public BezierPoint P1 { get; set; }

		/// <summary>
		/// 控制点2 P2
		/// </summary>
		public BezierPoint P2 { get; set; }

		/// <summary>
		/// 终点 P3
		/// </summary>
		public BezierPoint P3 { get; set; }
	}

	/// <summary>
	/// 延迟初始化的单例实例
	/// </summary>
	private static readonly Lazy<VNCKeyMouse> lazy = new Lazy<VNCKeyMouse>(() => new VNCKeyMouse());

	#region VNC 协议常量

	/// <summary>
	/// VNC 协议版本字符串
	/// </summary>
	private const string VNC_VERSION = "RFB 003.008\n";

	/// <summary>
	/// 无安全认证类型
	/// </summary>
	private const byte SECURITY_NONE = 1;

	/// <summary>
	/// VNC 认证类型
	/// </summary>
	private const byte SECURITY_VNC_AUTH = 2;

	/// <summary>
	/// 设置像素格式消息类型
	/// </summary>
	private const byte SET_PIXEL_FORMAT = 0;

	/// <summary>
	/// 设置编码方式消息类型
	/// </summary>
	private const byte SET_ENCODINGS = 2;

	/// <summary>
	/// 请求帧缓冲更新消息类型
	/// </summary>
	private const byte FRAMEBUFFER_UPDATE_REQUEST = 3;

	/// <summary>
	/// 键盘事件消息类型
	/// </summary>
	private const byte KEY_EVENT = 4;

	/// <summary>
	/// 鼠标指针事件消息类型
	/// </summary>
	private const byte POINTER_EVENT = 5;

	/// <summary>
	/// 客户端剪切板文本消息类型
	/// </summary>
	private const byte CLIENT_CUT_TEXT = 6;

	/// <summary>
	/// 帧缓冲更新服务器消息类型
	/// </summary>
	private const byte FRAMEBUFFER_UPDATE = 0;

	/// <summary>
	/// 设置颜色映射表条目服务器消息类型
	/// </summary>
	private const byte SET_COLOUR_MAP_ENTRIES = 1;

	/// <summary>
	/// 响铃服务器消息类型
	/// </summary>
	private const byte BELL = 2;

	/// <summary>
	/// 服务器剪切板文本消息类型
	/// </summary>
	private const byte SERVER_CUT_TEXT = 3;

	/// <summary>
	/// 原始编码方式
	/// </summary>
	private const int ENCODING_RAW = 0;

	/// <summary>
	/// 复制矩形编码方式
	/// </summary>
	private const int ENCODING_COPYRECT = 1;

	/// <summary>
	/// RRE 编码方式
	/// </summary>
	private const int ENCODING_RRE = 2;

	/// <summary>
	/// 十六进制瓦片编码方式
	/// </summary>
	private const int ENCODING_HEXTILE = 5;

	#endregion

	#region 连接相关字段

	/// <summary>
	/// TCP 客户端
	/// </summary>
	private TcpClient? tcpClient;

	/// <summary>
	/// 网络流
	/// </summary>
	private NetworkStream? stream;

	/// <summary>
	/// 是否已连接
	/// </summary>
	private bool isConnected;

	/// <summary>
	/// 服务器主机地址
	/// </summary>
	private string? serverHost;

	/// <summary>
	/// 服务器端口
	/// </summary>
	private int serverPort;

	#endregion

	#region 屏幕相关字段

	/// <summary>
	/// 屏幕宽度
	/// </summary>
	private int screenWidth;

	/// <summary>
	/// 屏幕高度
	/// </summary>
	private int screenHeight;

	/// <summary>
	/// 每像素位数
	/// </summary>
	private byte bitsPerPixel;

	/// <summary>
	/// 颜色深度
	/// </summary>
	private byte depth;

	/// <summary>
	/// 大端序标志
	/// </summary>
	private byte bigEndianFlag;

	/// <summary>
	/// 真彩色标志
	/// </summary>
	private byte trueColorFlag;

	/// <summary>
	/// 红色最大值
	/// </summary>
	private ushort redMax;

	/// <summary>
	/// 绿色最大值
	/// </summary>
	private ushort greenMax;

	/// <summary>
	/// 蓝色最大值
	/// </summary>
	private ushort blueMax;

	/// <summary>
	/// 红色偏移量
	/// </summary>
	private byte redShift;

	/// <summary>
	/// 绿色偏移量
	/// </summary>
	private byte greenShift;

	/// <summary>
	/// 蓝色偏移量
	/// </summary>
	private byte blueShift;

	/// <summary>
	/// 帧缓冲数据
	/// </summary>
	private byte[]? frameBuffer;

	#endregion

	#region 线程安全相关字段

	/// <summary>
	/// 操作锁对象
	/// </summary>
	private readonly object lockObject = new object();

	/// <summary>
	/// 帧缓冲锁对象
	/// </summary>
	private readonly object frameBufferLock = new object();

	#endregion

	#region 鼠标相关字段

	/// <summary>
	/// 当前鼠标 X 坐标
	/// </summary>
	private int currentMouseX;

	/// <summary>
	/// 当前鼠标 Y 坐标
	/// </summary>
	private int currentMouseY;

	/// <summary>
	/// 鼠标位置是否已初始化
	/// </summary>
	private bool mousePositionInitialized;

	#endregion

	/// <summary>
	/// 获取 VNCKeyMouse 单例实例
	/// </summary>
	public static VNCKeyMouse Instance => lazy.Value;

	/// <summary>
	/// 是否已连接到 VNC 服务器
	/// </summary>
	public bool IsConnected
	{
		get
		{
			if (isConnected)
			{
				return tcpClient?.Connected ?? false;
			}
			return false;
		}
	}
}
