using System;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Event;

/// <summary>
/// HTTP 事件类
/// 封装 HTTP 请求、响应和错误事件的信息
/// </summary>
public class HTTPEvent
{
	/// <summary>
	/// HTTP 请求事件类型
	/// </summary>
	public const int EventType_HTTP_Request = 1;

	/// <summary>
	/// HTTP 响应事件类型
	/// </summary>
	public const int EventType_HTTP_Response = 2;

	/// <summary>
	/// HTTP 错误事件类型
	/// </summary>
	public const int EventType_HTTP_Error = 3;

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
	/// err。
	/// </summary>
	private string __err;

	/// <summary>
	/// 调试。
	/// </summary>
	private bool ___Debug;

	/// <summary>
	/// pid。
	/// </summary>
	private long __pid;

	/// <summary>
	/// Request。
	/// </summary>
	private Request __Request;

	/// <summary>
	/// Response。
	/// </summary>
	private Response __Response;

	public HTTPEvent(IntPtr SunnyNetContext, IntPtr TheologyID, IntPtr MessageId, IntPtr EventType, string Method, string Url, string err, IntPtr pid)
	{
		__SunnyNetContext = SunnyNetContext.ToInt64();
		__TheologyID = TheologyID.ToInt64();
		__MessageId = MessageId.ToInt64();
		__EventType = EventType.ToInt64();
		__Method = Method;
		__Url = Url;
		__err = err;
		__pid = pid.ToInt64();
		___Debug = __err == "Debug";
		if (___Debug)
		{
			__err = "";
		}
		__Request = new Request(__MessageId);
		__Response = new Response(__MessageId);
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
	/// 错误。
	/// </summary>
	public string Error()
	{
		return __err;
	}

	/// <summary>
	/// 类型。
	/// </summary>
	public int Type()
	{
		return (int)__EventType;
	}

	/// <summary>
	/// 获取类型。
	/// </summary>
	public new int GetType()
	{
		return Type();
	}

	/// <summary>
	/// 客户端IP。
	/// </summary>
	public string ClientIP()
	{
		return Bridge.GetRequestClientIp(__MessageId);
	}

	/// <summary>
	/// Request。
	/// </summary>
	public Request Request()
	{
		return __Request;
	}

	/// <summary>
	/// Response。
	/// </summary>
	public Response Response()
	{
		return __Response;
	}
}
