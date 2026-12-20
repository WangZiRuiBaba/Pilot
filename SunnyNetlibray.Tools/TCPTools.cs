using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Tools;

/// <summary>
/// TCP工具s。
/// </summary>
public class TCPTools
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
	public static bool SendMessage(int SendTarget, long theology, byte[] message)
	{
		if (SendTarget == 1)
		{
			return Bridge.TcpSendMsgClient(theology, message);
		}
		return Bridge.TcpSendMsg(theology, message);
	}

	/// <summary>
	/// 发送消息。
	/// </summary>
	public static bool SendMessage(int SendTarget, long theology, string message, string Encoding = "UTF-8")
	{
		return SendMessage(SendTarget, theology, Tool.StrToBytes(message, Encoding));
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public static bool Close(long theology)
	{
		return Bridge.TcpCloseClient(theology);
	}
}
