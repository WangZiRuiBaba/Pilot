using SunnyNetlibray.Event;

namespace SunnyNetlibray.Internal;

/// <summary>
/// Websocket客户端。调用方依赖的方法集合。
/// </summary>
public interface WebsocketClient
{
	void OnCallback(WebsocketClientEvent Conn);

	void OnHeartbeatCallback(long Context);
}
