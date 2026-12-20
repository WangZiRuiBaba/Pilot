#nullable enable annotations
using System;
using System.IO;
using System.Net;
using System.Text;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 日志系统类
/// 提供统一的日志记录功能，支持多个窗体的日志回调，并可发送到微信通知
/// </summary>
public static class Log
{
	/// <summary>
	/// 日志回调委托
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="level">日志级别</param>
	public delegate void LogCallback(string message, LogLevel level);

	/// <summary>
	/// 主窗体的日志回调
	/// </summary>
	private static LogCallback? _mainFormLogCallback;

	/// <summary>
	/// 虚拟机窗体的日志回调
	/// </summary>
	private static LogCallback? _virtualMachineFormLogCallback;

	/// <summary>
	/// 封包窗体的日志回调
	/// </summary>
	private static LogCallback? _packetFormLogCallback;

	/// <summary>
	/// 主窗体日志记录器是否已注册
	/// </summary>
	public static bool IsMainFormLoggerRegistered => _mainFormLogCallback != null;

	/// <summary>
	/// 虚拟机窗体日志记录器是否已注册
	/// </summary>
	public static bool IsVirtualMachineFormLoggerRegistered => _virtualMachineFormLogCallback != null;

	/// <summary>
	/// 封包窗体日志记录器是否已注册
	/// </summary>
	public static bool IsPacketFormLoggerRegistered => _packetFormLogCallback != null;

	/// <summary>
	/// 注册主窗体日志回调
	/// </summary>
	/// <param name="callback">日志回调函数</param>
	public static void RegisterMainFormLogger(LogCallback callback)
	{
		_mainFormLogCallback = callback;
	}

	/// <summary>
	/// 注册虚拟机窗体日志回调
	/// </summary>
	/// <param name="callback">日志回调函数</param>
	public static void RegisterVirtualMachineFormLogger(LogCallback callback)
	{
		_virtualMachineFormLogCallback = callback;
	}

	/// <summary>
	/// 注册封包窗体日志回调
	/// </summary>
	/// <param name="callback">日志回调函数</param>
	public static void RegisterPacketFormLogger(LogCallback callback)
	{
		_packetFormLogCallback = callback;
	}

	/// <summary>
	/// 注销主窗体日志回调
	/// </summary>
	public static void UnregisterMainFormLogger()
	{
		_mainFormLogCallback = null;
	}

	/// <summary>
	/// 注销虚拟机窗体日志回调
	/// </summary>
	public static void UnregisterVirtualMachineFormLogger()
	{
		_virtualMachineFormLogCallback = null;
	}

	/// <summary>
	/// 注销封包窗体日志回调
	/// </summary>
	public static void UnregisterPacketFormLogger()
	{
		_packetFormLogCallback = null;
	}

	/// <summary>
	/// 注销所有日志回调
	/// </summary>
	public static void UnregisterAllLoggers()
	{
		_mainFormLogCallback = null;
		_virtualMachineFormLogCallback = null;
		_packetFormLogCallback = null;
	}

	/// <summary>
	/// 停止所有线程
	/// 通过主窗体实例停止监控线程
	/// </summary>
	public static void StopAllThreads()
	{
		if (MainForm.Instance != null && !MainForm.Instance.IsDisposed)
		{
			MainForm.Instance.StopMonitoringThread();
		}
	}

	/// <summary>
	/// 发送消息到通知系统
	/// 支持喵提醒和推送两种方式
	/// </summary>
	/// <param name="message">要发送的消息</param>
	/// <param name="send">是否发送（由配置决定）</param>
	private static void ToNotification(string message, bool send)
	{
		if (string.IsNullOrEmpty(Config.g_CustomInputText) || !send)
		{
			return;
		}
		string encodedMessage = Uri.EscapeDataString(message);
		string url;
		if (Config.g_IsMeowReminderSelected)
		{
			url = $"http://miaotixing.com/trigger?id={Config.g_CustomInputText}&text={encodedMessage}&type=json";
		}
		else
		{
			url = $"https://wx.xtuis.cn/{Config.g_CustomInputText}.send?text={encodedMessage}&desp={encodedMessage}";
		}
		HttpPost(url, "0");
	}

	/// <summary>
	/// 记录信息级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMainInfo(string message, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, LogLevel.Info);
	}

	/// <summary>
	/// 记录成功级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMainSuccess(string message, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, LogLevel.Success);
	}

	/// <summary>
	/// 记录警告级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMainWarning(string message, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, LogLevel.Warning);
	}

	/// <summary>
	/// 记录错误级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMainError(string message, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, LogLevel.Error);
	}

	/// <summary>
	/// 记录重要级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMainImportant(string message, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, LogLevel.Important);
	}

	/// <summary>
	/// 记录指定级别日志到主窗体
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="level">日志级别</param>
	/// <param name="send">是否发送微信通知</param>
	public static void ToMain(string message, LogLevel level, bool send = false)
	{
		ToNotification(message, send);
		_mainFormLogCallback?.Invoke(message, level);
	}

	/// <summary>
	/// 到VM信息。
	/// </summary>
	public static void ToVMInfo(string message)
	{
		_virtualMachineFormLogCallback?.Invoke(message, LogLevel.Info);
	}

	/// <summary>
	/// 到VM成功。
	/// </summary>
	public static void ToVMSuccess(string message)
	{
		_virtualMachineFormLogCallback?.Invoke(message, LogLevel.Success);
	}

	/// <summary>
	/// 到VMWarning。
	/// </summary>
	public static void ToVMWarning(string message)
	{
		_virtualMachineFormLogCallback?.Invoke(message, LogLevel.Warning);
	}

	/// <summary>
	/// 到VM错误。
	/// </summary>
	public static void ToVMError(string message)
	{
		_virtualMachineFormLogCallback?.Invoke(message, LogLevel.Error);
	}

	/// <summary>
	/// 到VMImportant。
	/// </summary>
	public static void ToVMImportant(string message)
	{
		_virtualMachineFormLogCallback?.Invoke(message, LogLevel.Important);
	}

	/// <summary>
	/// 到VM。
	/// </summary>
	public static void ToVM(string message, LogLevel level)
	{
		_virtualMachineFormLogCallback?.Invoke(message, level);
	}

	/// <summary>
	/// 到封包信息。
	/// </summary>
	public static void ToPacketInfo(string message)
	{
		_packetFormLogCallback?.Invoke(message, LogLevel.Info);
	}

	/// <summary>
	/// 到封包成功。
	/// </summary>
	public static void ToPacketSuccess(string message)
	{
		_packetFormLogCallback?.Invoke(message, LogLevel.Success);
	}

	/// <summary>
	/// 到封包Warning。
	/// </summary>
	public static void ToPacketWarning(string message)
	{
		_packetFormLogCallback?.Invoke(message, LogLevel.Warning);
	}

	/// <summary>
	/// 到封包错误。
	/// </summary>
	public static void ToPacketError(string message)
	{
		_packetFormLogCallback?.Invoke(message, LogLevel.Error);
	}

	/// <summary>
	/// 到封包Important。
	/// </summary>
	public static void ToPacketImportant(string message)
	{
		_packetFormLogCallback?.Invoke(message, LogLevel.Important);
	}

	/// <summary>
	/// 到封包。
	/// </summary>
	public static void ToPacket(string message, LogLevel level)
	{
		_packetFormLogCallback?.Invoke(message, level);
	}

	/// <summary>
	/// 到Both。
	/// </summary>
	public static void ToBoth(string message, LogLevel level = LogLevel.Info)
	{
		_mainFormLogCallback?.Invoke(message, level);
		_virtualMachineFormLogCallback?.Invoke(message, level);
	}

	/// <summary>
	/// 到全部。
	/// </summary>
	public static void ToAll(string message, LogLevel level = LogLevel.Info)
	{
		_mainFormLogCallback?.Invoke(message, level);
		_virtualMachineFormLogCallback?.Invoke(message, level);
		_packetFormLogCallback?.Invoke(message, level);
	}

	/// <summary>
	/// 到活动。
	/// </summary>
	public static void ToActive(string message, LogLevel level = LogLevel.Info)
	{
		if (_mainFormLogCallback != null)
		{
			_mainFormLogCallback(message, level);
		}
		else if (_packetFormLogCallback != null)
		{
			_packetFormLogCallback(message, level);
		}
		else if (_virtualMachineFormLogCallback != null)
		{
			_virtualMachineFormLogCallback(message, level);
		}
	}

	/// <summary>
	/// 执行HTTP POST请求
	/// 用于发送微信通知等网络请求
	/// </summary>
	/// <param name="url">请求URL</param>
	/// <param name="content">请求内容</param>
	/// <returns>响应内容，失败时返回空字符串</returns>
	public static string HttpPost(string url, string content)
	{
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
			httpWebRequest.Timeout = 10000;
			byte[] bytes = Encoding.UTF8.GetBytes(content);
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			using (HttpWebResponse response = (HttpWebResponse)httpWebRequest.GetResponse())
			using (StreamReader streamReader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
			{
				return streamReader.ReadToEnd();
			}
		}
		catch (WebException ex)
		{
			ToMainWarning($"HTTP请求失败: {ex.Message}");
			return string.Empty;
		}
		catch (Exception ex)
		{
			ToMainError($"HTTP请求异常: {ex.Message}");
			return string.Empty;
		}
	}
}
