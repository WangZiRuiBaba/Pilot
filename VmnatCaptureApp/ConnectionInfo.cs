using System;

namespace VmnatCaptureApp;

/// <summary>
/// 连接信息类
/// 存储网络连接的详细信息，包括地址、状态、流量统计等
/// </summary>
public class ConnectionInfo
{
	/// <summary>
	/// 编号。
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 进程编号。
	/// </summary>
	public int ProcessId { get; set; }

	/// <summary>
	/// 本地基址。
	/// </summary>
	public string LocalAddress { get; set; } = "";

	/// <summary>
	/// 远程基址。
	/// </summary>
	public string RemoteAddress { get; set; } = "";

	/// <summary>
	/// 状态。
	/// </summary>
	public string Status { get; set; } = "";

	/// <summary>
	/// 字节sSent。
	/// </summary>
	public long BytesSent { get; set; }

	/// <summary>
	/// 字节sReceived。
	/// </summary>
	public long BytesReceived { get; set; }

	/// <summary>
	/// Socks5用户。
	/// </summary>
	public string Socks5User { get; set; } = "";

	/// <summary>
	/// 连接时间。
	/// </summary>
	public DateTime ConnectTime { get; set; }
}
