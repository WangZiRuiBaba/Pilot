using SunnyNetlibray.Event;

namespace SunnyNetlibray.Internal;

/// <summary>
/// TCP客户端。调用方依赖的方法集合。
/// </summary>
public interface TCPClient
{
	void OnCallback(TCPClientEvent Conn);
}
