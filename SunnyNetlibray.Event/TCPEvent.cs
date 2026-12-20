using System;
using SunnyNetlibray.Internal;
using SunnyNetlibray.Tools;

namespace SunnyNetlibray.Event;

/// <summary>
/// TCP 事件类
/// 封装 TCP 连接、发送、接收、关闭等事件的信息
/// </summary>
public class TCPEvent
{
	/// <summary>
	/// 发送到客户端
	/// </summary>
	public const int SendToClient = 1;

	/// <summary>
	/// 发送到服务器
	/// </summary>
	public const int SendToServer = 2;

	/// <summary>
	/// TCP 连接建立事件类型
	/// </summary>
	public const int EventType_TCP_About = 4;

	/// <summary>
	/// TCP 正常事件类型
	/// </summary>
	public const int EventType_TCP_OK = 0;

	/// <summary>
	/// TCP 发送事件类型
	/// </summary>
	public const int EventType_TCP_Send = 1;

	/// <summary>
	/// TCP 接收事件类型
	/// </summary>
	public const int EventType_TCP_Receive = 2;

	/// <summary>
	/// TCP 关闭事件类型
	/// </summary>
	public const int EventType_TCP_Close = 3;

	/// <summary>
	/// SunnyNetContext。
	/// </summary>
	private long __SunnyNetContext;

	/// <summary>
	/// Theology编号。
	/// </summary>
	private long __TheologyID;

	/// <summary>
	/// 消息编号。
	/// </summary>
	private long __MessageId;

	/// <summary>
	/// 事件类型。
	/// </summary>
	private long __EventType;

	/// <summary>
	/// 本地地址。
	/// </summary>
	private string __LocalAddr;

	/// <summary>
	/// 远程地址。
	/// </summary>
	private string __RemoteAddr;

	/// <summary>
	/// 消息数据。
	/// </summary>
	private EventValue __MessageData;

	/// <summary>
	/// pid。
	/// </summary>
	private long __pid;

	public TCPEvent(IntPtr SunnyNetContext, string LocalAddr, string RemoteAddr, IntPtr EventType, IntPtr MessageId, byte[] data, IntPtr TheologyID, IntPtr pid)
	{
		__SunnyNetContext = SunnyNetContext.ToInt64();
		__LocalAddr = LocalAddr;
		__RemoteAddr = RemoteAddr;
		__EventType = EventType.ToInt64();
		__MessageId = MessageId.ToInt64();
		__TheologyID = TheologyID.ToInt64();
		__MessageData = new EventValue(data);
		__pid = pid.ToInt64();
	}

	/// <summary>
	/// Context。
	/// </summary>
	public long Context()
	{
		return __SunnyNetContext;
	}

	/// <summary>
	/// Theology编号。
	/// </summary>
	public long TheologyID()
	{
		return __TheologyID;
	}

	/// <summary>
	/// 获取用户。
	/// </summary>
	public string GetUser()
	{
		return Bridge.SunnyNetGetSocket5User(__TheologyID);
	}

	/// <summary>
	/// 设置输出RouterIP。
	/// </summary>
	public void SetOutRouterIP(string ip)
	{
		Bridge.RequestSetOutRouterIP(__MessageId, ip);
	}

	/// <summary>
	/// P编号。
	/// </summary>
	public int PID()
	{
		return (int)__pid;
	}

	/// <summary>
	/// 类型。
	/// </summary>
	public int Type()
	{
		return (int)__EventType;
	}

	/// <summary>
	/// 本地地址。
	/// </summary>
	public string LocalAddr()
	{
		return __LocalAddr;
	}

	/// <summary>
	/// 远程地址。
	/// </summary>
	public string RemoteAddr()
	{
		return __RemoteAddr;
	}

	/// <summary>
	/// Body。
	/// </summary>
	public EventValue Body()
	{
		return __MessageData;
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(byte[] data)
	{
		__MessageData = new EventValue(data);
		return Bridge.SetTcpBody(__MessageId, (int)__EventType, __MessageData.Bytes);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(string data, string Encoding = "UTF-8")
	{
		return Body(Tool.StrToBytes(data, Encoding));
	}

	/// <summary>
	/// 设置Proxy。
	/// </summary>
	public bool SetProxy(string ProxyUrl, int outTime = 30000)
	{
		if (__EventType != 4)
		{
			return false;
		}
		return Bridge.SetTcpAgent(__MessageId, ProxyUrl, outTime);
	}

	/// <summary>
	/// Redirect。
	/// </summary>
	public bool Redirect(string newAddress)
	{
		if (__EventType != 4)
		{
			return false;
		}
		return Bridge.SetTcpConnectionIP(__MessageId, newAddress);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public bool SendMessage(int SendTarget, byte[] message)
	{
		return TCPTools.SendMessage(SendTarget, __TheologyID, message);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public bool SendMessage(int SendTarget, string message, string Encoding = "UTF-8")
	{
		return TCPTools.SendMessage(SendTarget, __TheologyID, message, Encoding);
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public bool Close()
	{
		return TCPTools.Close(__TheologyID);
	}
}
