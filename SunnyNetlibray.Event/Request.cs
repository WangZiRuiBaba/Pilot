using System.Text.RegularExpressions;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray.Event;

/// <summary>
/// HTTP 请求类
/// 提供 HTTP 请求的读取、修改、操作等功能
/// </summary>
public class Request
{
	/// <summary>
	/// 消息编号。
	/// </summary>
	private long MessageId;

	public Request(long _MessageId)
	{
		MessageId = _MessageId;
	}

	/// <summary>
	/// RawRequest数据到文件。
	/// </summary>
	public void RawRequestDataToFile(string SavePath)
	{
		Bridge.RawRequestDataToFile(MessageId, SavePath);
	}

	/// <summary>
	/// 是否RequestRawBody。
	/// </summary>
	public bool IsRequestRawBody()
	{
		return Bridge.IsRequestRawBody(MessageId);
	}

	/// <summary>
	/// 移除Compression标记。
	/// </summary>
	public void RemoveCompressionMark()
	{
		DelHeader("Accept-Encoding");
	}

	/// <summary>
	/// BodyLen。
	/// </summary>
	public int BodyLen()
	{
		return Bridge.GetRequestBodyLen(MessageId);
	}

	/// <summary>
	/// 设置输出RouterIP。
	/// </summary>
	public void SetOutRouterIP(string ip)
	{
		Bridge.RequestSetOutRouterIP(MessageId, ip);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public EventValue Body()
	{
		return new EventValue(Bridge.GetRequestBody(MessageId));
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(byte[] data)
	{
		return Bridge.SetRequestData(MessageId, data);
	}

	/// <summary>
	/// Body。
	/// </summary>
	public bool Body(string data, string Encoding = "UTF-8")
	{
		return Body(Tool.StrToBytes(data, Encoding));
	}

	/// <summary>
	/// 停止。
	/// </summary>
	public void Stop()
	{
		Bridge.SetResponseHeader(MessageId, "Connection", "Close");
	}

	/// <summary>
	/// 设置输出时间。
	/// </summary>
	public void SetOutTime(int OutTime)
	{
		Bridge.SetRequestOutTime(MessageId, OutTime);
	}

	/// <summary>
	/// 设置H2配置。
	/// </summary>
	public bool SetH2Config(string config)
	{
		return Bridge.SetRequestHTTP2Config(MessageId, config);
	}

	/// <summary>
	/// RandomJA3。
	/// </summary>
	public bool RandomJA3()
	{
		return Bridge.RandomRequestCipherSuites(MessageId);
	}

	/// <summary>
	/// 设置Proxy。
	/// </summary>
	public bool SetProxy(string ProxyUrl, int outTime)
	{
		return Bridge.SetRequestProxy(MessageId, ProxyUrl, outTime);
	}

	/// <summary>
	/// 设置ALLHeaders。
	/// </summary>
	public void SetALLHeaders(string Headers)
	{
		Bridge.SetRequestALLHeader(MessageId, Headers);
	}

	/// <summary>
	/// 设置全部Cookie。
	/// </summary>
	public void SetAllCookie(string cookie)
	{
		Bridge.SetRequestAllCookie(MessageId, cookie);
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
		Bridge.SetRequestHeader(MessageId, key, value);
	}

	/// <summary>
	/// 设置链接。
	/// </summary>
	public bool SetUrl(string newUrl)
	{
		return Bridge.SetRequestUrl(MessageId, newUrl);
	}

	/// <summary>
	/// 设置Cookie。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public void SetCookie(string key, string value)
	{
		Bridge.SetRequestCookie(MessageId, key, value);
	}

	/// <summary>
	/// DelHeader。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public void DelHeader(string key)
	{
		Bridge.DelRequestHeader(MessageId, key);
	}

	/// <summary>
	/// 获取全部Header。
	/// </summary>
	public string GetAllHeader()
	{
		return Bridge.GetRequestAllHeader(MessageId);
	}

	/// <summary>
	/// 获取HeaderArray。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string[] GetHeaderArray(string key)
	{
		return Bridge.GetRequestHeader(MessageId, key).Replace("\r", "").Split('\n');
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
	/// 获取Proto。
	/// </summary>
	public string GetProto()
	{
		return Bridge.GetRequestProto(MessageId);
	}

	/// <summary>
	/// 获取Cookies。
	/// </summary>
	public string GetCookies()
	{
		return Bridge.GetRequestALLCookie(MessageId);
	}

	/// <summary>
	/// 获取Cookie。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string GetCookie(string key)
	{
		return Bridge.GetRequestCookie(MessageId, key);
	}

	/// <summary>
	/// 获取Cookie_value。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string GetCookie_value(string key)
	{
		string[] array = Regex.Split(GetCookie(key), "=", RegexOptions.IgnoreCase);
		if (array.Length < 2)
		{
			return "";
		}
		return array[1].Replace(array[0] + "=", "");
	}

	/// <summary>
	/// Del全部Header。
	/// </summary>
	public void DelAllHeader()
	{
		string[] array = Regex.Split(GetAllHeader(), "\r\n", RegexOptions.IgnoreCase);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = Regex.Split(array[i], ":", RegexOptions.IgnoreCase);
			if (array2.Length >= 1)
			{
				DelHeader(array2[0]);
			}
		}
	}
}
