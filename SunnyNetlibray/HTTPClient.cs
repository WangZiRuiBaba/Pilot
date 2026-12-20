using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// HTTP 客户端类
/// 提供 HTTP 请求发送、响应接收、自动解压缩等功能
/// </summary>
public class HTTPClient
{
	/// <summary>
	/// context。
	/// </summary>
	private long _context;

	/// <summary>
	/// 构造函数
	/// 创建 HTTP 客户端实例并启用自动重定向
	/// </summary>
	public HTTPClient()
	{
		_context = Bridge.CreateHTTPClient();
		if (_context > 0)
		{
			SetRedirect(redirect: true);
		}
	}

	/// <summary>
	/// 析构函数
	/// 释放 HTTP 客户端资源
	/// </summary>
	~HTTPClient()
	{
		Bridge.RemoveHTTPClient(_context);
		_context = 0L;
	}

	/// <summary>
	/// 重置 HTTP 客户端
	/// 释放当前实例并创建新实例，重新启用自动重定向
	/// </summary>
	public void Reset()
	{
		Bridge.RemoveHTTPClient(_context);
		_context = Bridge.CreateHTTPClient();
		if (_context > 0)
		{
			SetRedirect(redirect: true);
		}
	}

	/// <summary>
	/// 打开 HTTP 请求
	/// </summary>
	/// <param name="method">HTTP 方法（GET、POST 等）</param>
	/// <param name="url">请求 URL</param>
	public void Open(string method, string url)
	{
		Bridge.HTTPOpen(_context, method, url);
	}

	/// <summary>
	/// 设置是否自动重定向
	/// </summary>
	/// <param name="redirect">是否自动重定向</param>
	/// <returns>是否设置成功</returns>
	public bool SetRedirect(bool redirect)
	{
		return Bridge.HTTPSetRedirect(_context, redirect);
	}

	/// <summary>
	/// 设置请求头
	/// </summary>
	/// <param name="headerName">请求头名称</param>
	/// <param name="headerValue">请求头值</param>
	public void SetHeader(string headerName, string headerValue)
	{
		Bridge.HTTPSetHeader(_context, headerName, headerValue);
	}

	/// <summary>
	/// 设置服务器 IP 地址
	/// </summary>
	/// <param name="ip">IP 地址</param>
	public void SetServerIP(string ip)
	{
		Bridge.HTTPSetServerIP(_context, ip);
	}

	/// <summary>
	/// 设置出口路由 IP 地址
	/// </summary>
	/// <param name="ip">IP 地址</param>
	public void SetOutRouterIP(string ip)
	{
		Bridge.HTTPSetOutRouterIP(_context, ip);
	}

	/// <summary>
	/// 设置证书管理器
	/// </summary>
	/// <param name="certManager">证书管理器实例</param>
	/// <returns>是否设置成功</returns>
	public bool SetCertificateManager(CertManager certManager)
	{
		return Bridge.HTTPSetCertManager(_context, certManager);
	}

	/// <summary>
	/// 设置代理服务器
	/// </summary>
	/// <param name="proxyUrl">代理 URL（格式：http://IP:Port）</param>
	public void SetProxy(string proxyUrl)
	{
		Bridge.HTTPSetProxyIP(_context, proxyUrl);
	}

	/// <summary>
	/// 设置超时时间
	/// </summary>
	/// <param name="timeout">超时时间（毫秒），默认 30000</param>
	public void SetTimeout(int timeout = 30000)
	{
		Bridge.HTTPSetTimeouts(_context, timeout);
	}

	/// <summary>
	/// 发送二进制数据
	/// </summary>
	/// <param name="data">要发送的字节数组</param>
	public void Send(byte[] data)
	{
		Bridge.HTTPSendBin(_context, data);
	}

	/// <summary>
	/// 发送字符串数据
	/// </summary>
	/// <param name="data">要发送的字符串</param>
	/// <param name="Encoding">编码格式，默认 UTF-8</param>
	public void Send(string data, string Encoding = "UTF-8")
	{
		Send(Tool.StrToBytes(data, Encoding));
	}

	/// <summary>
	/// 发送空请求体
	/// </summary>
	public void Send()
	{
		Send(new byte[0]);
	}

	/// <summary>
	/// 获取响应体长度
	/// </summary>
	/// <returns>响应体长度（字节）</returns>
	public int GetResponseLength()
	{
		return Bridge.HTTPGetBodyLen(_context);
	}

	/// <summary>
	/// 获取响应状态码
	/// </summary>
	/// <returns>HTTP 状态码（如 200、404 等）</returns>
	public int GetResponseCode()
	{
		return Bridge.HTTPGetCode(_context);
	}

	/// <summary>
	/// 获取响应头
	/// </summary>
	/// <returns>响应头字符串</returns>
	public string GetResponseHeaders()
	{
		return Bridge.HTTPGetHeads(_context);
	}

	/// <summary>
	/// 获取响应体
	/// 自动检测 Content-Encoding 头并解压缩响应数据
	/// </summary>
	/// <returns>解压缩后的响应体字节数组</returns>
	public byte[] GetResponseBody()
	{
		byte[] array = Bridge.HTTPGetBody(_context);
		// 解析响应头，查找 Content-Encoding
		string[] array2 = GetResponseHeaders().ToLower().Split('\n');
		string text = "";
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].StartsWith("content-encoding"))
			{
				// 检测压缩类型
				if (array2[i].Contains("gzip"))
				{
					text = "gzip";
					break;
				}
				if (array2[i].Contains("br"))
				{
					text = "br";
					break;
				}
				if (array2[i].Contains("zlib"))
				{
					text = "zlib";
					break;
				}
				if (array2[i].Contains("zstd"))
				{
					text = "zstd";
					break;
				}
				if (array2[i].Contains("deflate"))
				{
					text = "deflate";
					break;
				}
			}
		}
		// 根据压缩类型自动解压缩
		switch (text)
		{
		case "gzip":
		{
			byte[] array4 = Compress.GzipUnCompress(array);
			if (array4 != null && array4.Length != 0)
			{
				return array4;
			}
			break;
		}
		case "br":
		{
			byte[] array7 = Compress.BrUnCompress(array);
			if (array7 != null && array7.Length != 0)
			{
				return array7;
			}
			break;
		}
		case "deflate":
		{
			byte[] array5 = Compress.DeflateUnCompress(array);
			if (array5 != null && array5.Length != 0)
			{
				return array5;
			}
			break;
		}
		case "zstd":
		{
			byte[] array6 = Compress.ZSTDUnCompress(array);
			if (array6 != null && array6.Length != 0)
			{
				return array6;
			}
			break;
		}
		case "zlib":
		{
			byte[] array3 = Compress.ZlibUnCompress(array);
			if (array3 != null && array3.Length != 0)
			{
				return array3;
			}
			break;
		}
		}
		// 未压缩或解压缩失败，返回原始数据
		return array;
	}

	/// <summary>
	/// 设置随机 JA3 指纹
	/// </summary>
	/// <param name="random">是否随机</param>
	/// <returns>是否设置成功</returns>
	public bool RandomJa3(bool random)
	{
		return Bridge.HTTPSetRandomTLS(_context, random);
	}

	/// <summary>
	/// 获取请求头
	/// </summary>
	/// <returns>请求头字符串</returns>
	public string GetRequestHeaders()
	{
		return Bridge.HTTPGetRequestHeader(_context);
	}

	/// <summary>
	/// 设置 HTTP/2 配置
	/// </summary>
	/// <param name="config">配置字符串</param>
	/// <returns>是否设置成功</returns>
	public bool SetH2Config(string config)
	{
		return Bridge.HTTPSetH2Config(_context, config);
	}
}
