using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

// UserLogin 目前直通返回成功，下方卡密校验为保留代码；仅抑制本文件的不可达代码告警。
#pragma warning disable CS0162

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 登录工具类
/// 提供用户登录、验证、心跳检测等功能
/// </summary>
internal class Login
{
	/// <summary>
	/// 卡密过期时间
	/// </summary>
	private static DateTime cardExpirationTime = DateTime.MinValue;

	/// <summary>
	/// 心跳检测线程
	/// </summary>
	private static Thread heartbeatThread = null;

	/// <summary>
	/// 是否应该停止心跳检测
	/// </summary>
	private static bool shouldStopHeartbeat = false;

	/// <summary>
	/// 心跳检测线程锁
	/// </summary>
	private static readonly object heartbeatLock = new object();

	/// <summary>
	/// 函数哈希字典（用于某些验证功能）
	/// </summary>
	private static Dictionary<string, string> functionHashes = new Dictionary<string, string>();

	/// <summary>
	/// 上次心跳时间
	/// </summary>
	private static DateTime lastHeartbeatTime = DateTime.MinValue;

	/// <summary>
	/// 心跳失败计数
	/// </summary>
	private static int heartbeatFailCount = 0;

	/// <summary>
	/// 是否仍然使用 QP 卡密（2026-10-25 新增）。
	/// 默认 **关闭**：基址只从同目录的 AddressData.txt 读，脚本不再依赖 QP 模块/联网/卡密。
	/// 需要临时用卡密取表时，在 Config.ini 的 [Config] 段加一行 UseQP=1。
	/// </summary>
	public static bool UseQpCard
	{
		get
		{
			try
			{
				string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config.ini");
				if (!File.Exists(path))
				{
					return false;
				}
				foreach (string line in File.ReadAllLines(path))
				{
					string text = line.Trim();
					if (text.StartsWith("UseQP", StringComparison.OrdinalIgnoreCase))
					{
						int num = text.IndexOf('=');
						if (num > 0)
						{
							return text.Substring(num + 1).Trim() == "1";
						}
					}
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
	}

	/// <summary>
	/// 初始化代理验证系统
	/// 初始化心跳检测系统（当前QPNative相关代码已注释）
	/// </summary>
	public static void ProxyVerifyInit()
	{
        QPNative.Initialize();
        //QPNative.QPInit("47.120.74.147", 8080, "隔离_只读", "1", -767310163);
        //QPNative.QPInit("111.170.149.44", 8080, "隔离_只读", "1", -767310163);
        QPNative.QPInit("47.120.74.147", 8080, "隔离_只读", "1", -767310163);
        InitializeHeartbeatSystem();
	}

	/// <summary>
	/// 用户登录
	/// 验证卡密并返回登录结果
	/// </summary>
	/// <param name="Card">卡密（访问密钥）</param>
	/// <returns>登录结果（是否成功，消息）</returns>
	public static (bool Success, string Message) UserLogin(string Card)
    {
        return (Success: true, Message: "");

        if (!QPNative.QPKeyLogin(Card))
		{
			IntPtr intPtr = QPNative.QPGetLastErrorString();
			string item = Marshal.PtrToStringAnsi(intPtr);
			QPNative.QPFree(intPtr);
			return (Success: false, Message: item);
		}
		int statuscode = 0;
		IntPtr exptime = IntPtr.Zero;
		IntPtr surplusTime = IntPtr.Zero;
		int keyTime = 0;
		int timeType = 0;
		if (QPNative.QPQueryKeyInfo(Card, out statuscode, out exptime, out surplusTime, out keyTime, out timeType))
		{
			if (DateTime.TryParse(Marshal.PtrToStringAnsi(exptime), out var result))
			{
				cardExpirationTime = result;
				if (DateTime.Now >= cardExpirationTime)
				{
					QPNative.QPFree(exptime);
					QPNative.QPFree(surplusTime);
					return (Success: false, Message: "卡密已过期");
				}
				TimeSpan timeSpan = cardExpirationTime - DateTime.Now;
				string item2 = $"到期时间：{cardExpirationTime:yyyy-MM-dd HH:mm:ss}";
				_ = $"剩余时间：{timeSpan.Days}天{timeSpan.Hours}小时{timeSpan.Minutes}分钟";
				return (Success: true, Message: item2);
			}
			QPNative.QPFree(exptime);
			QPNative.QPFree(surplusTime);
		}
		return (Success: false, Message: "登录失败");
	}

	/// <summary>
	/// 用户解绑
	/// 解绑当前卡密（需要用户确认）
	/// </summary>
	/// <param name="Card">卡密（访问密钥）</param>
	/// <returns>解绑结果（是否成功，消息）</returns>
	public static (bool Success, string Message) UserUnbound(string Card)
	{
		if (MessageBox.Show("确定要解绑卡密吗？") == DialogResult.Yes)
		{
			try
			{
				if (QPNative.UnbindCurrentCardWithInfo(Card, out var unbindInfo))
				{
					return (Success: true, Message: unbindInfo);
				}
				IntPtr ptr = QPNative.QPGetLastErrorString();
				string text = "未知错误";
				text = Marshal.PtrToStringAnsi(ptr) ?? "未知错误";
				return (Success: false, Message: text);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "解绑异常");
				return (Success: false, Message: "");
			}
		}
		return (Success: false, Message: "");
	}

	/// <summary>
	/// 启动心跳检测
	/// 启动QPNative心跳检测系统（当前代码已注释，保留用于兼容）
	/// </summary>
	public static void Start()
	{
        // pbStart=true,  pbAutoExit=true,  pHearMs=11520000
        if (!QPNative.QPGetHearBeatConfig(out var pbStart, out var pbAutoExit, out var pHearMs))
        {
            //LogMessage("🎯 牛马已启动", LogLevel.Success);
            //MessageBox.Show("QPGetHearBeatConfig 为假准备清理退出");
            CleanupResources();
			QPNative.LeaveLogin();
			Environment.Exit(0);
		}
		if (pHearMs <= 0)
		{
			pHearMs = 240000;
		}
		Task.Factory.StartNew(delegate
		{
			while (true)
			{
				try
				{
					if (pbStart && !QPNative.QPSendHearBeat() && pbAutoExit)
					{
                        //LogMessage
                        //MessageBox.Show("卡密到时退出");
						Environment.Exit(0);
					}
					Thread.Sleep(pHearMs);
				}
				catch
				{
				}
			}
		});
	}
	/// <summary>
	/// 日志记录方法（当前实现有误，会导致无限递归）
	/// 注意：此方法需要修复，当前调用自身会导致堆栈溢出
	/// </summary>
	/// <param name="message">日志消息</param>
	public void LogMessage(string message)
	{
		// TODO: 修复此方法，当前实现会导致无限递归
		LogMessage(message);
	}
	/// <summary>
	/// 启动心跳监控
	/// 启动心跳检测线程，定期检测连接状态
	/// </summary>
    public static void StartHeartbeatMonitoring()
	{
		lock (heartbeatLock)
		{
			StopHeartbeatMonitoring();
			shouldStopHeartbeat = false;
			lastHeartbeatTime = DateTime.Now;
			heartbeatFailCount = 0;
			heartbeatThread = new Thread(HeartbeatWorker)
			{
				IsBackground = true,
				Name = "HeartbeatMonitor"
			};
			heartbeatThread.Start();
		}
	}

	/// <summary>
	/// 停止心跳监控
	/// 安全地停止心跳检测线程
	/// </summary>
	private static void StopHeartbeatMonitoring()
	{
		lock (heartbeatLock)
		{
			shouldStopHeartbeat = true;
			if (heartbeatThread == null || !heartbeatThread.IsAlive)
			{
				return;
			}
			try
			{
				// 等待线程结束，最多等待3秒
				if (!heartbeatThread.Join(3000))
				{
					heartbeatThread.Abort();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				heartbeatThread = null;
			}
		}
	}

	/// <summary>
	/// 心跳工作线程
	/// 定期执行心跳检测，每3秒检测一次
	/// </summary>
	private static void HeartbeatWorker()
	{
		try
		{
			while (!shouldStopHeartbeat)
			{
				// 每3秒执行一次心跳检测
				for (int i = 0; i < 3; i++)
				{
					if (shouldStopHeartbeat)
					{
						break;
					}
					Thread.Sleep(1000);
				}
				if (!shouldStopHeartbeat)
				{
					// 执行心跳检测，失败则触发安全退出
					if (!PerformHeartbeatCheck())
					{
						TriggerSecurityExit();
						break;
					}
					continue;
				}
				break;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (Exception)
		{
			TriggerSecurityExit();
		}
	}

	/// <summary>
	/// 执行心跳检测
	/// 验证函数完整性、检查心跳时间间隔、执行服务器心跳
	/// </summary>
	/// <returns>心跳检测是否成功</returns>
	private static bool PerformHeartbeatCheck()
	{
		try
		{
			if (!VerifyFunctionIntegrity())
			{
				return false;
			}
			DateTime now = DateTime.Now;
			if (lastHeartbeatTime != DateTime.MinValue)
			{
				if ((now - lastHeartbeatTime).TotalSeconds > 60.0)
				{
					heartbeatFailCount++;
					if (heartbeatFailCount >= 3)
					{
						return false;
					}
				}
				else
				{
					heartbeatFailCount = 0;
				}
			}
			if (!PerformServerHeartbeat())
			{
				return false;
			}
			lastHeartbeatTime = now;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 执行服务器心跳
	/// 向服务器发送心跳包，检测连接状态
	/// </summary>
	/// <returns>心跳是否成功</returns>
	private static bool PerformServerHeartbeat()
	{
		try
		{
			if (!QPNative.QPSendHearBeat())
			{
				try
				{
					IntPtr intPtr = QPNative.QPGetLastErrorString();
					if (intPtr != IntPtr.Zero)
					{
						Marshal.PtrToStringAnsi(intPtr);
						QPNative.QPFree(intPtr);
					}
				}
				catch
				{
				}
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 清理资源
	/// 停止心跳监控、清理函数哈希、关闭所有窗体、清理临时文件、停止后台线程
	/// </summary>
	private static void CleanupResources()
	{
		try
		{
			StopHeartbeatMonitoring();
			// 清理函数哈希字典
			if (functionHashes != null)
			{
				functionHashes.Clear();
				functionHashes = null;
			}
			// 重置所有状态变量
			cardExpirationTime = DateTime.MinValue;
			lastHeartbeatTime = DateTime.MinValue;
			heartbeatFailCount = 0;
			shouldStopHeartbeat = true;
			try
			{
				if (Application.OpenForms != null)
				{
					for (int num = Application.OpenForms.Count - 1; num >= 0; num--)
					{
						Form form = Application.OpenForms[num];
						if (form != null && !form.IsDisposed)
						{
							form.Invoke((Action)delegate
							{
								form.Hide();
								form.Close();
								form.Dispose();
							});
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				GC.Collect();
			}
			catch
			{
			}
			try
			{
				CleanupTempFiles();
			}
			catch
			{
			}
			try
			{
				StopAllBackgroundThreads();
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 清理临时文件
	/// 删除临时目录和应用程序目录下的临时文件（.tmp, .log, .cache）
	/// </summary>
	private static void CleanupTempFiles()
	{
		try
		{
			// 删除临时目录
			string path = Path.Combine(Path.GetTempPath(), "WindowsFormsApp_ReadOnly");
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			// 删除应用程序目录下的临时文件
			string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
			string[] array = new string[3] { "*.tmp", "*.log", "*.cache" };
			foreach (string searchPattern in array)
			{
				string[] files = Directory.GetFiles(baseDirectory, searchPattern);
				foreach (string path2 in files)
				{
					try
					{
						File.Delete(path2);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// 停止所有后台线程
	/// 获取当前进程的所有线程（当前实现仅遍历，未实际停止）
	/// </summary>
	private static void StopAllBackgroundThreads()
	{
		try
		{
			Process currentProcess = Process.GetCurrentProcess();
			Thread.Sleep(1000);
			foreach (ProcessThread thread in currentProcess.Threads)
			{
				_ = thread;
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// 触发安全退出
	/// 清理资源、退出登录、强制退出程序
	/// </summary>
	private static void TriggerSecurityExit()
	{
		try
		{
			CleanupResources();
			QPNative.LeaveLogin();
			Environment.Exit(1);
		}
		catch
		{
			// 如果正常退出失败，强制终止进程
			Process.GetCurrentProcess().Kill();
		}
	}

	/// <summary>
	/// 验证函数完整性
	/// 通过比较函数IL代码的哈希值来验证函数是否被篡改
	/// </summary>
	/// <returns>函数完整性验证是否通过</returns>
	private static bool VerifyFunctionIntegrity()
	{
		try
		{
			Type typeFromHandle = typeof(Login);
			// 遍历所有需要验证的函数
			foreach (KeyValuePair<string, string> functionHash in functionHashes)
			{
				string key = functionHash.Key;
				string value = functionHash.Value;
				// 获取方法信息
				MethodInfo method = typeFromHandle.GetMethod(key, BindingFlags.Instance | BindingFlags.NonPublic);
				if (method == null)
				{
					return false;
				}
				// 获取方法的IL字节码
				byte[] array = method.GetMethodBody()?.GetILAsByteArray();
				if (array == null)
				{
					return false;
				}
				// 比较哈希值
				if (ComputeHash(array) != value)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 初始化心跳系统
	/// 计算函数哈希值，用于后续的完整性验证
	/// </summary>
	public static void InitializeHeartbeatSystem()
	{
		try
		{
			CalculateFunctionHashes();
		}
		catch (Exception)
		{
			CleanupResources();
			Environment.Exit(1);
		}
	}

	/// <summary>
	/// 计算函数哈希值
	/// 计算指定函数的IL字节码哈希值，用于完整性验证
	/// </summary>
	public static void CalculateFunctionHashes()
	{
		try
		{
			Type typeFromHandle = typeof(Login);
			// 需要验证的函数列表
			string[] array = new string[5] { "Perform", "CheckCardExpiration", "ExpirationMonitorWorker", "CloseApplicationDueToExpiration", "DetectTimeManipulation" };
			foreach (string text in array)
			{
				MethodInfo method = typeFromHandle.GetMethod(text, BindingFlags.Instance | BindingFlags.NonPublic);
				if (method != null)
				{
					byte[] array2 = method.GetMethodBody()?.GetILAsByteArray();
					if (array2 != null)
					{
						// 计算哈希值并存储
						string value = ComputeHash(array2);
						functionHashes[text] = value;
					}
				}
			}
		}
		catch (Exception)
		{
			CleanupResources();
			Environment.Exit(1);
		}
	}

	/// <summary>
	/// 计算哈希值
	/// 使用SHA256算法计算字节数组的哈希值
	/// </summary>
	/// <param name="data">要计算哈希的字节数组</param>
	/// <returns>哈希值的十六进制字符串</returns>
	private static string ComputeHash(byte[] data)
	{
		using SHA256 sHA = SHA256.Create();
		return Convert.ToBase64String(sHA.ComputeHash(data));
	}
}
