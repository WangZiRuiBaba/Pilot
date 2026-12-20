using System;
using System.Runtime.InteropServices;
using SunnyNetlibray.Event;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// WS客户端。
/// </summary>
public class WSClient
{
	/// <summary>
	/// Resut。
	/// </summary>
	public class Resut
	{
		/// <summary>
		/// 消息类型。
		/// </summary>
		public int MessageType;

		/// <summary>
		/// 字节s。
		/// </summary>
		public byte[] Bytes;

		public Resut(int MessageType, byte[] data)
		{
			this.MessageType = MessageType;
			Bytes = data;
		}
	}

	/// <summary>
	/// Ws默认回调。
	/// </summary>
	public delegate void WsDefaultCallback(IntPtr context, IntPtr messageType, IntPtr dataPointer, IntPtr pointerLength, IntPtr dataType);

	/// <summary>
	/// Ws默认Heartbeat回调。
	/// </summary>
	public delegate void WsDefaultHeartbeatCallback(IntPtr context);

	/// <summary>
	/// context。
	/// </summary>
	private long context;

	/// <summary>
	/// funcCall。
	/// </summary>
	private WsDefaultCallback funcCall;

	/// <summary>
	/// callback。
	/// </summary>
	private WebsocketClient _callback;

	/// <summary>
	/// funcCall2。
	/// </summary>
	private WsDefaultHeartbeatCallback funcCall2;

	/// <summary>
	/// Heartbeat回调。
	/// </summary>
	private WebsocketClient _HeartbeatCallback;

	public WSClient()
	{
		context = Bridge.CreateWebsocket();
	}

	~WSClient()
	{
		Bridge.RemoveWebsocket(context);
	}

	/// <summary>
	/// Recreate。
	/// </summary>
	public void Recreate()
	{
		Bridge.WebsocketClose(context);
		context = Bridge.CreateWebsocket();
	}

	/// <summary>
	/// 获取客户端编号。
	/// </summary>
	public long GetClientId()
	{
		return context;
	}

	/// <summary>
	/// Heartbeat。
	/// </summary>
	public void Heartbeat(WebsocketClient callback, int HeartbeatTime = 3000)
	{
		_HeartbeatCallback = callback;
		if (callback == null)
		{
			Bridge.WebsocketHeartbeat(context, 0L, IntPtr.Zero);
			return;
		}
		funcCall2 = DefaultWsHeartbeatCallback;
		Bridge.WebsocketHeartbeat(context, HeartbeatTime, Marshal.GetFunctionPointerForDelegate(funcCall2));
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string url, WebsocketClient callback, string headers = "", int connectionTimeout = 30000, string proxy = "", CertManager certManager = null, string RouterIP = "")
	{
		_callback = callback;
		funcCall = DefaultWsCallback;
		bool synchronous = false;
		if (callback == null)
		{
			synchronous = true;
		}
		return Bridge.WebsocketDial(context, url, headers, Marshal.GetFunctionPointerForDelegate(funcCall), synchronous, proxy, certManager, connectionTimeout, RouterIP);
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string url, string headers = "", int connectionTimeout = 30000, string proxy = "", CertManager certManager = null, string RouterIP = "")
	{
		return Connect(url, null, headers, connectionTimeout, proxy, certManager, RouterIP);
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string url, string headers = "", int connectionTimeout = 30000, string proxy = "", string RouterIP = "")
	{
		return Connect(url, headers, connectionTimeout, "", RouterIP);
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string url, string headers = "", string RouterIP = "")
	{
		return Connect(url, headers, 30000, "", RouterIP);
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string url, string RouterIP = "")
	{
		return Connect(url, "", RouterIP);
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		Bridge.WebsocketClose(context);
	}

	/// <summary>
	/// 获取错误消息。
	/// </summary>
	public string GetErrorMessage()
	{
		return Bridge.WebsocketGetErr(context);
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(byte[] data, int messageType = 1)
	{
		return Bridge.WebsocketReadWrite(context, data, messageType);
	}

	/// <summary>
	/// 发送。
	/// </summary>
	public bool Send(string data, int messageType = 1, string Encoding = "UTF-8")
	{
		return Send(Tool.StrToBytes(data, Encoding), messageType);
	}

	/// <summary>
	/// Receive数据。
	/// </summary>
	public Resut ReceiveData(int timeout = 3000)
	{
		int wsType = -1;
		byte[] data = Bridge.WebsocketClientReceive(out wsType, context, timeout);
		return new Resut(wsType, data);
	}

	/// <summary>
	/// 默认Ws回调。
	/// </summary>
	private void DefaultWsCallback(IntPtr context, IntPtr messageType, IntPtr dataPointer, IntPtr pointerLength, IntPtr dataType)
	{
		if (_callback != null)
		{
			_callback.OnCallback(new WebsocketClientEvent(context, messageType, Tool.PtrToBytes(dataPointer, pointerLength.ToInt64()), dataType));
		}
	}

	/// <summary>
	/// 默认WsHeartbeat回调。
	/// </summary>
	private void DefaultWsHeartbeatCallback(IntPtr context)
	{
		if (_callback != null)
		{
			_callback.OnHeartbeatCallback(context.ToInt64());
		}
	}
}
