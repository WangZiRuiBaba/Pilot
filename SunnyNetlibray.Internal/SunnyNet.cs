using SunnyNetlibray.Event;

namespace SunnyNetlibray.Internal;

/// <summary>
/// SunnyNet。调用方依赖的方法集合。
/// </summary>
public interface SunnyNet
{
	void OnHttpCallback(HTTPEvent Conn);

	void OnWebSocketCallback(WebSocketEvent Conn);

	void OnTcpCallback(TCPEvent Conn);

	void OnUdpCallback(UDPEvent Conn);

	void OnScriptLogCallback(long SunnyNetContext, EventValue logInfo);

	void OnScriptCodeSaveCallback(long SunnyNetContext, EventValue scriptCode);
}
