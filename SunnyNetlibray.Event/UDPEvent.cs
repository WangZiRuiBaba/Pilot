using System;
using SunnyNetlibray.Internal;
using SunnyNetlibray.Tools;

namespace SunnyNetlibray.Event;

/// <summary>
/// UDP 事件类
/// 封装 UDP 连接、发送、接收等事件的信息
/// </summary>
public class UDPEvent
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
	/// UDP 关闭事件类型
	/// </summary>
	public const int EventType_UDP_Closed = 1;

	/// <summary>
	/// UDP 发送事件类型
	/// </summary>
	public const int EventType_UDP_Send = 2;

	/// <summary>
	/// UDP 接收事件类型
	/// </summary>
	public const int EventType_UDP_Receive = 3;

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
	/// pid。
	/// </summary>
	private long __pid;

	public UDPEvent(IntPtr SunnyNetContext, string LocalAddr, string RemoteAddr, IntPtr EventType, IntPtr MessageId, IntPtr TheologyID, IntPtr pid)
	{
		__SunnyNetContext = SunnyNetContext.ToInt64();
		__LocalAddr = LocalAddr;
		__RemoteAddr = RemoteAddr;
		__EventType = EventType.ToInt64();
		__MessageId = MessageId.ToInt64();
		__TheologyID = TheologyID.ToInt64();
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
		return new EventValue(Bridge.GetUdpData(__MessageId));
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(byte[] data)
	{
		return Bridge.SetUdpData(__MessageId, data ?? new byte[0]);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(string data, string Encoding = "UTF-8")
	{
		return Body(Tool.StrToBytes(data, Encoding));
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
}
