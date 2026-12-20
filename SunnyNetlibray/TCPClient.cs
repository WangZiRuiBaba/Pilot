using System;
using System.Runtime.InteropServices;
using SunnyNetlibray.Event;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// TCP 客户端类
/// 提供 TCP 连接、数据发送、数据接收等功能，支持 TLS 和代理
/// </summary>
public class TCPClient
{
	/// <summary>
	/// 传输客户端默认回调。
	/// </summary>
	public delegate void TcpClientDefaultCallback(IntPtr context, IntPtr messageType, IntPtr dataPointer, IntPtr pointerLength);

	/// <summary>
	/// context。
	/// </summary>
	private long context;

	/// <summary>
	/// funcCall。
	/// </summary>
	private TcpClientDefaultCallback funcCall;

	/// <summary>
	/// callback。
	/// </summary>
	private SunnyNetlibray.Internal.TCPClient _callback;

	/// <summary>
	/// 构造函数
	/// 创建 TCP 客户端实例
	/// </summary>
	public TCPClient()
	{
		context = Bridge.CreateSocketClient();
	}

	/// <summary>
	/// 析构函数
	/// 释放 TCP 客户端资源
	/// </summary>
	~TCPClient()
	{
		Bridge.RemoveSocketClient(context);
	}

	/// <summary>
	/// 重新创建 TCP 客户端
	/// 释放当前实例并创建新实例
	/// </summary>
	public void Recreate()
	{
		Bridge.RemoveSocketClient(context);
		context = Bridge.CreateSocketClient();
	}

	/// <summary>
	/// 获取客户端 ID
	/// </summary>
	/// <returns>客户端上下文句柄</returns>
	public long GetClientId()
	{
		return context;
	}

	/// <summary>
	/// 连接到服务器（完整参数版本）
	/// </summary>
	/// <param name="ip">服务器地址（格式：IP:Port）</param>
	/// <param name="callback">回调接口，如果为 null 则使用同步模式</param>
	/// <param name="certManager">证书管理器，如果为 null 则使用 TLS</param>
	/// <param name="ProxyUrl">代理 URL</param>
	/// <param name="timeOut">超时时间（毫秒），默认 30000</param>
	/// <param name="RouterIP">路由 IP 地址</param>
	/// <returns>是否连接成功</returns>
	public bool Connect(string ip, SunnyNetlibray.Internal.TCPClient callback, CertManager certManager = null, string ProxyUrl = "", int timeOut = 30000, string RouterIP = "")
	{
		_callback = callback;
		funcCall = DefaultTcpClientCallback;
		// 如果没有回调，使用同步模式
		bool synchronous = false;
		if (callback == null)
		{
			synchronous = true;
		}
		// 如果提供了证书管理器，使用 TLS
		bool isTls = true;
		if (certManager == null)
		{
			isTls = true;
		}
		return Bridge.SocketClientDial(context, ip, Marshal.GetFunctionPointerForDelegate(funcCall), isTls, synchronous, ProxyUrl, certManager, timeOut, RouterIP);
	}

	/// <summary>
	/// 连接到服务器（使用证书管理器）
	/// </summary>
	/// <param name="ip">服务器地址</param>
	/// <param name="certManager">证书管理器</param>
	/// <param name="ProxyUrl">代理 URL</param>
	/// <param name="timeOut">超时时间（毫秒）</param>
	/// <param name="RouterIP">路由 IP 地址</param>
	/// <returns>是否连接成功</returns>
	public bool Connect(string ip, CertManager certManager = null, string ProxyUrl = "", int timeOut = 30000, string RouterIP = "")
	{
		return Connect(ip, null, certManager, ProxyUrl, timeOut, RouterIP);
	}

	/// <summary>
	/// 连接到服务器（使用代理）
	/// </summary>
	/// <param name="ip">服务器地址</param>
	/// <param name="ProxyUrl">代理 URL</param>
	/// <param name="timeOut">超时时间（毫秒）</param>
	/// <param name="RouterIP">路由 IP 地址</param>
	/// <returns>是否连接成功</returns>
	public bool Connect(string ip, string ProxyUrl, int timeOut = 30000, string RouterIP = "")
	{
		return Connect(ip, null, ProxyUrl, timeOut, RouterIP);
	}

	/// <summary>
	/// 连接到服务器（简化版本）
	/// </summary>
	/// <param name="ip">服务器地址</param>
	/// <param name="ProxyUrl">代理 URL</param>
	/// <param name="RouterIP">路由 IP 地址</param>
	/// <returns>是否连接成功</returns>
	public bool Connect(string ip, string ProxyUrl, string RouterIP = "")
	{
		return Connect(ip, null, ProxyUrl, 30000, RouterIP);
	}

	/// <summary>
	/// 关闭连接
	/// </summary>
	public void Close()
	{
		Bridge.SocketClientClose(context);
	}

	/// <summary>
	/// 获取错误信息
	/// </summary>
	/// <returns>错误信息字符串</returns>
	public string GetErrorMessage()
	{
		return Bridge.SocketClientGetErr(context);
	}

	/// <summary>
	/// 发送二进制数据
	/// </summary>
	/// <param name="data">要发送的字节数组</param>
	/// <param name="timeout">超时时间（毫秒），默认 30000</param>
	/// <returns>发送的字节数</returns>
	public int Send(byte[] data, int timeout = 30000)
	{
		return Bridge.SocketClientWrite(context, timeout, data);
	}

	/// <summary>
	/// 发送字符串数据
	/// </summary>
	/// <param name="data">要发送的字符串</param>
	/// <param name="Encoding">编码格式，默认 UTF-8</param>
	/// <param name="timeout">超时时间（毫秒）</param>
	/// <returns>发送的字节数</returns>
	public int Send(string data, string Encoding = "UTF-8", int timeout = 30000)
	{
		return Send(Tool.StrToBytes(data, Encoding), timeout);
	}

	/// <summary>
	/// 接收数据
	/// </summary>
	/// <param name="timeout">超时时间（毫秒），默认 100</param>
	/// <returns>接收到的数据（EventValue 对象）</returns>
	public EventValue ReceiveData(int timeout = 100)
	{
		return new EventValue(Bridge.SocketClientReceive(context, timeout));
	}

	/// <summary>
	/// 设置缓冲区大小
	/// </summary>
	/// <param name="bufferSize">缓冲区大小（字节），默认 4096</param>
	/// <returns>是否设置成功</returns>
	public bool SetBufferSize(int bufferSize = 4096)
	{
		return Bridge.SocketClientSetBufferSize(context, bufferSize);
	}

	/// <summary>
	/// 默认 TCP 客户端回调处理
	/// 将原生回调参数转换为 TCPClientEvent 对象并调用用户回调
	/// </summary>
	private void DefaultTcpClientCallback(IntPtr context, IntPtr messageType, IntPtr dataPointer, IntPtr pointerLength)
	{
		if (_callback != null)
		{
			_callback.OnCallback(new TCPClientEvent(context, messageType, Tool.PtrToBytes(dataPointer, pointerLength.ToInt64())));
		}
	}
}
