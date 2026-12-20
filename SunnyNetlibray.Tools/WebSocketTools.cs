using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Tools;

/// <summary>
/// WebSocket工具s。
/// </summary>
public class WebSocketTools
{
	/// <summary>
	/// 发送到客户端。
	/// </summary>
	public const int SendToClient = 1;

	/// <summary>
	/// 发送到服务端。
	/// </summary>
	public const int SendToServer = 2;

	/// <summary>
	/// 发送消息。
	/// </summary>
	public static bool SendMessage(int SendTarget, long theology, long wsMessageType, byte[] message)
	{
		if (SendTarget == 1)
		{
			return Bridge.SendWebsocketClientBody(theology, wsMessageType, message);
		}
		return Bridge.SendWebsocketBody(theology, wsMessageType, message);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public static bool SendMessage(int SendTarget, long theology, long wsMessageType, string message, string Encoding = "UTF-8")
	{
		return SendMessage(SendTarget, theology, wsMessageType, Tool.StrToBytes(message, Encoding));
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public static bool Close(long theology)
	{
		return Bridge.CloseWebsocket(theology);
	}
}
