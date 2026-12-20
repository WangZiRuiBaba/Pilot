using System;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Event;

/// <summary>
/// WebSocket 客户端事件类
/// 封装 WebSocket 客户端连接的事件信息（发送、接收、关闭）
/// </summary>
public class WebsocketClientEvent
{
	/// <summary>
	/// 发送事件类型
	/// </summary>
	public const int EventType_Send = 1;

	/// <summary>
	/// 接收事件类型
	/// </summary>
	public const int EventType_Receive = 2;

	/// <summary>
	/// 关闭事件类型
	/// </summary>
	public const int EventType_Close = 34;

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

	/// <summary>
	/// Ws消息类型。
	/// </summary>
	private int __WsMsgType;

	public WebsocketClientEvent(IntPtr ClientContext, IntPtr EventType, byte[] data, IntPtr WsMsgType)
	{
		__ClientContext = ClientContext.ToInt64();
		__EventType = EventType.ToInt64();
		__data = new EventValue(data);
		__WsMsgType = (int)WsMsgType.ToInt64();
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
	/// 消息类型。
	/// </summary>
	public long MessageType()
	{
		return __WsMsgType;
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
	public bool Send(int MessageType, byte[] data)
	{
		return Bridge.WebsocketReadWrite(__ClientContext, data ?? new byte[0], MessageType);
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(byte[] data)
	{
		return Send(__WsMsgType, data ?? new byte[0]);
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(int MessageType, string data, string Encoding = "UTF-8")
	{
		return Send(MessageType, Tool.StrToBytes(data, Encoding));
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
		Bridge.WebsocketClose(__ClientContext);
	}
}
