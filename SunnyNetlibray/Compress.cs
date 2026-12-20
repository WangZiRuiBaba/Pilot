using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// 压缩工具类
/// 提供多种压缩算法的压缩和解压缩功能（Brotli、Deflate、Gzip、Zlib、ZSTD）
/// </summary>
public class Compress
{
	/// <summary>
	/// Brotli 解压缩
	/// </summary>
	/// <param name="data">压缩的数据</param>
	/// <returns>解压缩后的数据</returns>
	public static byte[] BrUnCompress(byte[] data)
	{
		return Bridge.BrUnCompress(data);
	}

	/// <summary>
	/// Brotli 压缩
	/// </summary>
	/// <param name="data">原始数据</param>
	/// <returns>压缩后的数据</returns>
	public static byte[] BrCompress(byte[] data)
	{
		return Bridge.BrCompress(data);
	}

	/// <summary>
	/// Deflate 解压缩
	/// </summary>
	/// <param name="data">压缩的数据</param>
	/// <returns>解压缩后的数据</returns>
	public static byte[] DeflateUnCompress(byte[] data)
	{
		return Bridge.DeflateUnCompress(data);
	}

	/// <summary>
	/// Deflate 压缩
	/// </summary>
	/// <param name="data">原始数据</param>
	/// <returns>压缩后的数据</returns>
	public static byte[] DeflateCompress(byte[] data)
	{
		return Bridge.DeflateCompress(data);
	}

	/// <summary>
	/// Gzip 解压缩
	/// </summary>
	/// <param name="data">压缩的数据</param>
	/// <returns>解压缩后的数据</returns>
	public static byte[] GzipUnCompress(byte[] data)
	{
		return Bridge.GzipUnCompress(data);
	}

	/// <summary>
	/// Gzip 压缩
	/// </summary>
	/// <param name="data">原始数据</param>
	/// <returns>压缩后的数据</returns>
	public static byte[] GzipCompress(byte[] data)
	{
		return Bridge.GzipCompress(data);
	}

	/// <summary>
	/// Zlib 解压缩
	/// </summary>
	/// <param name="data">压缩的数据</param>
	/// <returns>解压缩后的数据</returns>
	public static byte[] ZlibUnCompress(byte[] data)
	{
		return Bridge.ZlibUnCompress(data);
	}

	/// <summary>
	/// Zlib 压缩
	/// </summary>
	/// <param name="data">原始数据</param>
	/// <returns>压缩后的数据</returns>
	public static byte[] ZlibCompress(byte[] data)
	{
		return Bridge.ZlibCompress(data);
	}

	/// <summary>
	/// ZSTD 解压缩
	/// </summary>
	/// <param name="data">压缩的数据</param>
	/// <returns>解压缩后的数据</returns>
	public static byte[] ZSTDUnCompress(byte[] data)
	{
		return Bridge.ZSTDUnCompress(data);
	}

	/// <summary>
	/// ZSTD 压缩
	/// </summary>
	/// <param name="data">原始数据</param>
	/// <returns>压缩后的数据</returns>
	public static byte[] ZSTDCompress(byte[] data)
	{
		return Bridge.ZSTDCompress(data);
	}
}
