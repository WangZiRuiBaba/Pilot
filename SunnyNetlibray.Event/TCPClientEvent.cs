using System;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Event;

/// <summary>
/// TCP 客户端事件类
/// 封装 TCP 客户端连接的事件信息（接收、关闭）
/// </summary>
public class TCPClientEvent
{
	/// <summary>
	/// 接收事件类型
	/// </summary>
	public const int EventType_Receive = 1;

	/// <summary>
	/// 关闭事件类型
	/// </summary>
	public const int EventType_Close = 2;

	/// <summary>
	/// 客户端Context。
	/// </summary>
	private long __ClientContext;

	/// <summary>
	/// 事件类型。
	/// </summary>
	private long __EventType;

	/// <summary>
	/// data。
	/// </summary>
	private EventValue __data;

	public TCPClientEvent(IntPtr ClientContext, IntPtr EventType, byte[] data)
	{
		__ClientContext = ClientContext.ToInt64();
		__EventType = EventType.ToInt64();
		__data = new EventValue(data);
	}

	/// <summary>
	/// Context。
	/// </summary>
	public long Context()
	{
		return __ClientContext;
	}

	/// <summary>
	/// 类型。
	/// </summary>
	public int Type()
	{
		return (int)__EventType;
	}

	/// <summary>
	/// Body。
	/// </summary>
	public EventValue Body()
	{
		return __data;
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(byte[] data)
	{
		return Bridge.SocketClientWrite(__ClientContext, 60000, data ?? new byte[0]) > 0;
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(string data, string Encoding = "UTF-8")
	{
		return Send(Tool.StrToBytes(data, Encoding));
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		Bridge.SocketClientClose(__ClientContext);
	}
}
