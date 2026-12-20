using System.Text.RegularExpressions;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Event;

/// <summary>
/// HTTP 响应类
/// 提供 HTTP 响应的读取、修改、操作等功能
/// </summary>
public class Response
{
	/// <summary>
	/// 消息编号。
	/// </summary>
	private long MessageId;

	public Response(long _MessageId)
	{
		MessageId = _MessageId;
	}

	/// <summary>
	/// 状态代码。
	/// </summary>
	public void StatusCode(int Code = 200)
	{
		Bridge.SetResponseStatus(MessageId, Code);
	}

	/// <summary>
	/// 状态代码。
	/// </summary>
	public int StatusCode()
	{
		return Bridge.GetResponseStatusCode(MessageId);
	}

	/// <summary>
	/// 状态文本。
	/// </summary>
	public string StatusText()
	{
		return Bridge.GetResponseStatus(MessageId);
	}

	/// <summary>
	/// 服务端基址。
	/// </summary>
	public string ServerAddress()
	{
		return Bridge.GetResponseStatus(MessageId);
	}

	/// <summary>
	/// BodyLen。
	/// </summary>
	public int BodyLen()
	{
		return Bridge.GetResponseBodyLen(MessageId);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public EventValue Body()
	{
		return new EventValue(Bridge.GetResponseBody(MessageId));
	}

	/// <summary>
	/// 设置Body。
	/// </summary>
	public bool SetBody(byte[] data)
	{
		return Bridge.SetResponseData(MessageId, data);
	}

	/// <summary>
	/// 设置Body。
	/// </summary>
	public bool SetBody(string data, string Encoding = "UTF-8")
	{
		byte[] body = Tool.StrToBytes(data, Encoding);
		return SetBody(body);
	}

	/// <summary>
	/// Body自动。
	/// </summary>
	public EventValue BodyAuto()
	{
		byte[] responseBody = Bridge.GetResponseBody(MessageId);
		switch (GetHeader("Content-Encoding").ToLower())
		{
		case "gzip":
		{
			byte[] array2 = Compress.GzipUnCompress(responseBody);
			if (array2 != null && array2.Length != 0)
			{
				DelHeader("Content-Encoding");
				SetBody(array2);
				return new EventValue(array2);
			}
			break;
		}
		case "br":
		{
			byte[] array5 = Compress.BrUnCompress(responseBody);
			if (array5 != null && array5.Length != 0)
			{
				DelHeader("Content-Encoding");
				SetBody(array5);
				return new EventValue(array5);
			}
			break;
		}
		case "deflate":
		{
			byte[] array3 = Compress.DeflateUnCompress(responseBody);
			if (array3 != null && array3.Length != 0)
			{
				DelHeader("Content-Encoding");
				SetBody(array3);
				return new EventValue(array3);
			}
			break;
		}
		case "zstd":
		{
			byte[] array4 = Compress.ZSTDUnCompress(responseBody);
			if (array4 != null && array4.Length != 0)
			{
				DelHeader("Content-Encoding");
				SetBody(array4);
				return new EventValue(array4);
			}
			break;
		}
		case "zlib":
		{
			byte[] array = Compress.ZlibUnCompress(responseBody);
			if (array != null && array.Length != 0)
			{
				DelHeader("Content-Encoding");
				SetBody(array);
				return new EventValue(array);
			}
			break;
		}
		}
		return new EventValue(responseBody);
	}

	/// <summary>
	/// 获取Header。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string GetHeader(string key)
	{
		string[] headerArray = GetHeaderArray(key);
		if (headerArray.Length < 1)
		{
			return "";
		}
		return headerArray[0];
	}

	/// <summary>
	/// 获取HeaderArray。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string[] GetHeaderArray(string key)
	{
		return Bridge.GetResponseHeader(MessageId, key).Replace("\r", "").Split('\n');
	}

	/// <summary>
	/// DelHeader。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void DelHeader(string key)
	{
		Bridge.DelResponseHeader(MessageId, key);
	}

	/// <summary>
	/// 设置Header。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public void SetHeader(string key, string[] value)
	{
		SetHeader(key, string.Join("\n", value));
	}

	/// <summary>
	/// 设置Header。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public void SetHeader(string key, string value)
	{
		Bridge.SetResponseHeader(MessageId, key, value);
	}

	/// <summary>
	/// 设置全部Header。
	/// </summary>
	public void SetAllHeader(string Heads)
	{
		Bridge.SetResponseAllHeader(MessageId, Heads);
	}

	/// <summary>
	/// 获取全部Header。
	/// </summary>
	public string GetAllHeader()
	{
		return Bridge.GetResponseAllHeader(MessageId);
	}

	/// <summary>
	/// Del全部Header。
	/// </summary>
	public void DelAllHeader()
	{
		string[] array = GetAllHeader().Replace("\r", "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = Regex.Split(array[i], ":", RegexOptions.IgnoreCase);
			if (array2.Length >= 1)
			{
				DelHeader(array2[0]);
			}
		}
	}

	/// <summary>
	/// 获取Proto。
	/// </summary>
	public string GetProto()
	{
		return Bridge.GetResponseProto(MessageId);
	}
}
