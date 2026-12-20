using System;
using SunnyNetlibray.Internal;
using SunnyNetlibray.Tools;

namespace SunnyNetlibray.Event;

/// <summary>
/// WebSocket 事件类
/// 封装 WebSocket 连接、发送、接收、关闭等事件的信息
/// </summary>
public class WebSocketEvent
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
	/// WebSocket 正常事件类型
	/// </summary>
	public const int EventType_Websocket_OK = 1;

	/// <summary>
	/// WebSocket 发送事件类型
	/// </summary>
	public const int EventType_Websocket_Send = 2;

	/// <summary>
	/// WebSocket 接收事件类型
	/// </summary>
	public const int EventType_Websocket_Receive = 3;

	/// <summary>
	/// WebSocket 关闭事件类型
	/// </summary>
	public const int EventType_Websocket_Close = 4;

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
	/// 方法。
	/// </summary>
	private string __Method;

	/// <summary>
	/// 链接。
	/// </summary>
	private string __Url;

	/// <summary>
	/// pid。
	/// </summary>
	private long __pid;

	/// <summary>
	/// Ws消息类型。
	/// </summary>
	private int __WsMsgType;

	/// <summary>
	/// Request。
	/// </summary>
	private Request __Request;

	public WebSocketEvent(IntPtr SunnyNetContext, IntPtr TheologyID, IntPtr MessageId, IntPtr EventType, string Method, string Url, IntPtr pid, IntPtr WsMsgType)
	{
		__SunnyNetContext = SunnyNetContext.ToInt64();
		__TheologyID = TheologyID.ToInt64();
		__MessageId = MessageId.ToInt64();
		__EventType = EventType.ToInt64();
		__Method = Method;
		__Url = Url;
		__pid = pid.ToInt64();
		__WsMsgType = (int)WsMsgType.ToInt64();
		__Request = new Request(__MessageId);
	}

	/// <summary>
	/// URL。
	/// </summary>
	public string URL()
	{
		return __Url;
	}

	/// <summary>
	/// 方法。
	/// </summary>
	public string Method()
	{
		return __Method;
	}

	/// <summary>
	/// Theology编号。
	/// </summary>
	public long TheologyID()
	{
		return __TheologyID;
	}

	/// <summary>
	/// Context。
	/// </summary>
	public long Context()
	{
		return __SunnyNetContext;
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
	/// 消息类型。
	/// </summary>
	public long MessageType()
	{
		return __WsMsgType;
	}

	/// <summary>
	/// Headers。
	/// </summary>
	public string Headers()
	{
		return __Request.GetAllHeader();
	}

	/// <summary>
	/// Header。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string Header(string key)
	{
		return __Request.GetHeader(key);
	}

	/// <summary>
	/// Cookies。
	/// </summary>
	public string Cookies()
	{
		return __Request.GetCookies();
	}

	/// <summary>
	/// Cookie。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string Cookie(string key)
	{
		return __Request.GetCookie(key);
	}

	/// <summary>
	/// Cookie_value。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string Cookie_value(string key)
	{
		return __Request.GetCookie_value(key);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public EventValue Body()
	{
		return new EventValue(Bridge.GetWebsocketBody(__MessageId));
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(byte[] data)
	{
		return Bridge.SetWebsocketBody(__MessageId, data ?? new byte[0]);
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
	public bool SendMessage(int SendTarget, long wsMessageType, byte[] message)
	{
		return WebSocketTools.SendMessage(SendTarget, __TheologyID, wsMessageType, message);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public bool SendMessage(int SendTarget, byte[] message)
	{
		return SendMessage(SendTarget, __WsMsgType, message);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public bool SendMessage(int SendTarget, long wsMessageType, string message, string Encoding = "UTF-8")
	{
		return SendMessage(SendTarget, wsMessageType, Tool.StrToBytes(message, Encoding));
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public bool SendMessage(int SendTarget, string message, string Encoding = "UTF-8")
	{
		return SendMessage(SendTarget, Tool.StrToBytes(message, Encoding));
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public bool Close()
	{
		return WebSocketTools.Close(__TheologyID);
	}
}
