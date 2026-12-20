namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 局域网设备信息（WeChat6.16 新增）。
/// 来源：混淆类 <c>_8F189081</c>，语义化字段对照：
///   <c>E1AF81B6</c>  -> <see cref="Host"/>    设备 IP
///   <c>_000B4D01</c> -> <see cref="Port"/>    设备主端口
///   <c>C98F409D</c>  -> <see cref="Name"/>    设备名称
///   <c>_97104820</c> -> <see cref="Remark"/>  备注
///   <c>_97120129</c> -> <see cref="VncPort"/> VNC 端口（默认 5900）
/// 持久化格式（配置键 <c>LocalNetworkDevices</c>）：
///   <c>host:port:name:vncPort|host:port:name:vncPort|...</c>
/// </summary>
public class DeviceInfo
{
	/// <summary>设备 IP 地址。</summary>
	public string Host { get; set; }

	/// <summary>设备主端口（6.16 默认 28474）。</summary>
	public int Port { get; set; }

	/// <summary>设备名称。</summary>
	public string Name { get; set; }

	/// <summary>备注。</summary>
	public string Remark { get; set; }

	/// <summary>VNC 端口，默认 5900。</summary>
	public int VncPort { get; set; } = 5900;

	/// <summary>序列化为配置串里的一段：<c>host:port:name:vncPort</c>。</summary>
	public override string ToString()
	{
		return $"{Host}:{Port}:{Name}:{VncPort}";
	}
}
