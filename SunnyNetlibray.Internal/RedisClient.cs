namespace SunnyNetlibray.Internal;

/// <summary>
/// Redis客户端。调用方依赖的方法集合。
/// </summary>
public interface RedisClient
{
	void OnCallback(long Context, string message);
}
