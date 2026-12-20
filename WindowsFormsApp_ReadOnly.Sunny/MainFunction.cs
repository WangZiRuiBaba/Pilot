#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using SunnyNetlibray;
using SunnyNetlibray.Tools;
using VmnatCaptureApp;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Window;

namespace WindowsFormsApp_ReadOnly.Sunny;

/// <summary>
/// 主函数。
/// </summary>
public static class MainFunction
{
	/// <summary>
	/// sunnyNet。
	/// </summary>
	private static SunnyNet? _sunnyNet;

	/// <summary>
	/// network回调。
	/// </summary>
	private static VmnatNetworkCallback? _networkCallback;

	/// <summary>
	/// isProxy开始时刻。
	/// </summary>
	private static bool _isProxyStarted = false;

	/// <summary>
	/// current状态。
	/// </summary>
	private static string _currentStatus = "系统就绪";

	/// <summary>
	/// current本地端口。
	/// </summary>
	private static string _currentLocalPort = "8888";

	/// <summary>
	/// currentTarget端口。
	/// </summary>
	private static string _currentTargetPort = "未连接";

	/// <summary>
	/// status更新回调。
	/// </summary>
	private static Action<string>? _statusUpdateCallback;

	/// <summary>
	/// port更新回调。
	/// </summary>
	private static Action<string, string>? _portUpdateCallback;

	/// <summary>
	/// packet抓取d回调。
	/// </summary>
	private static Action<PacketForm.CapturedPacketInfo>? _packetCapturedCallback;

	/// <summary>
	/// Encryption按键。
	/// </summary>
	public static readonly string EncryptionKey = "NiuPacketKey2024";

	/// <summary>
	/// 是否Proxy开始时刻。
	/// </summary>
	public static bool IsProxyStarted => _isProxyStarted;

	/// <summary>
	/// 当前状态。
	/// </summary>
	public static string CurrentStatus => _currentStatus;

	/// <summary>
	/// 当前本地端口。
	/// </summary>
	public static string CurrentLocalPort => _currentLocalPort;

	/// <summary>
	/// 当前Target端口。
	/// </summary>
	public static string CurrentTargetPort => _currentTargetPort;

	/// <summary>
	/// 注册状态更新回调。
	/// </summary>
	public static void RegisterStatusUpdateCallback(Action<string> callback)
	{
		_statusUpdateCallback = callback;
	}

	/// <summary>
	/// 注册端口更新回调。
	/// </summary>
	public static void RegisterPortUpdateCallback(Action<string, string> callback)
	{
		_portUpdateCallback = callback;
	}

	/// <summary>
	/// 注册封包抓取d回调。
	/// </summary>
	public static void RegisterPacketCapturedCallback(Action<PacketForm.CapturedPacketInfo> callback)
	{
		_packetCapturedCallback = callback;
	}

	/// <summary>
	/// 注销回调s。
	/// </summary>
	public static void UnregisterCallbacks()
	{
		_statusUpdateCallback = null;
		_portUpdateCallback = null;
		_packetCapturedCallback = null;
	}

	/// <summary>
	/// 检查Target进程。
	/// </summary>
	public static void CheckTargetProcess()
	{
		Task.Run(delegate
		{
			try
			{
				if (Process.GetProcessesByName("vmnat").Length > 0 && _isProxyStarted)
				{
					UpdateStatus("已连接");
				}
				else if (_isProxyStarted)
				{
					UpdateStatus("代理运行中");
				}
			}
			catch (Exception ex)
			{
				Log.ToPacketError("⚠️ 状态检查异常: " + ex.Message);
			}
		});
	}

	/// <summary>
	/// 开始Proxy。
	/// </summary>
	public static void StartProxy()
	{
		try
		{
			UpdateStatus("正在启动代理");
			Log.ToPacketImportant("🚀 正在启动代理服务器...");
			_sunnyNet = new SunnyNet();
			_networkCallback = new VmnatNetworkCallback();
			_networkCallback.ConnectionUpdated += OnConnectionUpdated;
			_networkCallback.PacketCaptured += OnPacketCaptured;
			_sunnyNet.BindPort(8888);
			_sunnyNet.EnableAuthenticationMode(open: false);
			_sunnyNet.MustTcp(open: true);
			_sunnyNet.BindCallback(_networkCallback);
			Task.Run(delegate
			{
				try
				{
					if (!_sunnyNet.Start())
					{
						string error = _sunnyNet.GetError();
						UpdateStatus("启动失败");
						Log.ToPacketError("❌ 代理启动失败: " + error);
					}
					else
					{
						_isProxyStarted = true;
						UpdateStatus("代理运行中");
						Log.ToPacketImportant("🔄 正在加载网络驱动...");
						try
						{
							if (!_sunnyNet.LoadDriver(isNFAPI: true))
							{
								Log.ToPacketError("❌ 网络驱动加载失败，请以管理员权限运行");
							}
							else
							{
								Log.ToPacketSuccess("✅ 网络驱动加载成功");
							}
						}
						catch (Exception ex2)
						{
							Log.ToPacketError("❌ 网络驱动加载异常: " + ex2.Message);
						}
						Log.ToPacketImportant("🔍 正在监听目标进程...");
						StartTargetProcessMonitoring();
					}
				}
				catch (Exception ex3)
				{
					UpdateStatus("启动失败");
					Log.ToPacketError("❌ 代理启动异常: " + ex3.Message);
				}
			});
		}
		catch (Exception ex)
		{
			UpdateStatus("启动失败");
			Log.ToPacketError("❌ 代理启动失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 停止Proxy。
	/// </summary>
	public static void StopProxy()
	{
		try
		{
			_isProxyStarted = false;
			_networkCallback = null;
			_sunnyNet?.Stop();
			_sunnyNet = null;
			UpdateStatus("已停止");
			Log.ToPacketImportant("🛑 代理服务器已停止");
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 停止代理失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 发送Cd清空封包。
	/// </summary>
	public static void SendCdClearPacket()
	{
		try
		{
			if (_sunnyNet == null || !_isProxyStarted)
			{
				Log.ToPacketError("❌ 代理未启动，无法发送CD清包");
				return;
			}
			ConnectionInfo[] array = _networkCallback?.GetActiveConnections();
			if (array == null || array.Length == 0)
			{
				Log.ToPacketError("❌ 没有活跃的网络连接，无法发送CD清包");
				return;
			}
			ConnectionInfo connectionInfo = array.FirstOrDefault();
			if (connectionInfo == null)
			{
				Log.ToPacketError("❌ 无法获取网络连接信息");
				return;
			}
			long id = connectionInfo.Id;
			if (TCPTools.SendMessage(1, id, EventTrigger._cdClearPacketData))
			{
				Log.ToPacketSuccess("✅ CD清包已自动发送到客户端");
				string text = BitConverter.ToString(EventTrigger._cdClearPacketData).Replace("-", " ");
				Log.ToPacketInfo("📦 CD清包数据: " + text);
			}
			else
			{
				Log.ToPacketError("❌ CD清包发送失败");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 发送CD清包异常: " + ex.Message);
		}
	}

	/// <summary>
	/// Execute表封包。
	/// </summary>
	public static bool ExecuteTablePacket(byte[] packetData, bool sendToClient, string packetNote = "")
	{
		try
		{
			if (packetData == null || packetData.Length == 0)
			{
				Log.ToPacketError("❌ 数据包为空，无法执行");
				return false;
			}
			if (_sunnyNet == null || !_isProxyStarted)
			{
				Log.ToPacketError("❌ 代理未启动，无法执行数据包");
				return false;
			}
			ConnectionInfo[] array = _networkCallback?.GetActiveConnections();
			if (array == null || array.Length == 0)
			{
				Log.ToPacketError("❌ 没有活动连接，无法执行数据包");
				return false;
			}
			ConnectionInfo connectionInfo = array.FirstOrDefault();
			if (connectionInfo == null)
			{
				Log.ToPacketError("❌ 无法获取网络连接信息");
				return false;
			}
			long id = connectionInfo.Id;
			string text = (string.IsNullOrEmpty(packetNote) ? "数据包" : packetNote);
			bool flag;
			if (sendToClient)
			{
				flag = TCPTools.SendMessage(1, id, packetData);
				if (flag)
				{
					Log.ToPacketSuccess($"✅ 已发送数据包到客户端: {text} ({packetData.Length} 字节)");
				}
				else
				{
					Log.ToPacketError("❌ 发送数据包到客户端失败: " + text);
				}
			}
			else
			{
				flag = TCPTools.SendMessage(2, id, packetData);
				if (flag)
				{
					Log.ToPacketSuccess($"✅ 已发送数据包到服务器: {text} ({packetData.Length} 字节)");
				}
				else
				{
					Log.ToPacketError("❌ 发送数据包到服务器失败: " + text);
				}
			}
			return flag;
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 执行数据包失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 发送封包数据。
	/// </summary>
	/// <param name="direction">滚轮方向。</param>
	public static bool SendPacketData(byte[] data, string direction)
	{
		try
		{
			if (data == null || data.Length == 0)
			{
				Log.ToPacketError("❌ 数据包为空，无法发送");
				return false;
			}
			if (_sunnyNet == null || !_isProxyStarted)
			{
				Log.ToPacketError("❌ 代理未启动，无法发送数据包");
				return false;
			}
			ConnectionInfo[] array = _networkCallback?.GetActiveConnections();
			if (_networkCallback == null)
			{
				Log.ToPacketError("❌ 网络回调对象未初始化");
				return false;
			}
			Log.ToPacketImportant($"? 检查活跃连接数量: {((array != null) ? array.Length : 0)}");
			if (array == null || array.Length == 0)
			{
				Log.ToPacketError("❌  没有活跃的网络连接");
				Log.ToPacketError("❌  可能原因:");
				Log.ToPacketError("             1. 游戏尚未连接到服务器");
				Log.ToPacketError("             2. 连接已断开，需要重新连接");
				Log.ToPacketError("             3. 代理服务可能需要重启");
				Log.ToPacketError("❌  建议: 请检查游戏是否在线并重新进入游戏");
				return false;
			}
			ConnectionInfo connectionInfo = array.FirstOrDefault();
			if (connectionInfo == null)
			{
				Log.ToPacketError("❌ 无法获取网络连接信息");
				return false;
			}
			long id = connectionInfo.Id;
			Log.ToPacketSuccess("✅ 通过连接 " + connectionInfo.LocalAddress + " -> " + connectionInfo.RemoteAddress + " 发送数据");
			bool flag = ((!(direction == "本地端") && !(direction == "接收")) ? TCPTools.SendMessage(2, id, data) : TCPTools.SendMessage(1, id, data));
			string text = ((direction == "接收" || direction == "本地端") ? "本地端（客户端）" : "远程端（服务器）");
			if (flag)
			{
				Log.ToPacketSuccess($"✅ 成功发送 {data.Length} 字节数据到{text} (连接ID: {id})");
			}
			else
			{
				Log.ToPacketError($"❌ 发送数据到{text}失败 (连接ID: {id})");
			}
			return flag;
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 发送数据时出错: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// Extract数据从Pattern。
	/// </summary>
	public static byte[]? ExtractDataFromPattern(byte[] data, byte[] pattern, int extractLength)
	{
		try
		{
			int num = FindPatternIndex(data, pattern);
			if (num == -1)
			{
				return null;
			}
			int num2 = Math.Min(num + extractLength, data.Length) - num;
			if (num2 <= 0)
			{
				return null;
			}
			byte[] array = new byte[num2];
			Array.Copy(data, num, array, 0, num2);
			return array;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// 查找Pattern序号。
	/// </summary>
	public static int FindPatternIndex(byte[] data, byte[] pattern)
	{
		for (int i = 0; i <= data.Length - pattern.Length; i++)
		{
			bool flag = true;
			for (int j = 0; j < pattern.Length; j++)
			{
				if (data[i + j] != pattern[j])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>
	/// 开始Target进程监控ing。
	/// </summary>
	private static void StartTargetProcessMonitoring()
	{
		Task.Run(delegate
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName("vmnat");
				if (processesByName.Length == 0)
				{
					processesByName = Process.GetProcessesByName("vmnat.exe");
				}
				if (processesByName.Length != 0)
				{
					Process[] array = processesByName;
					foreach (Process process in array)
					{
						_sunnyNet?.AddProcessPid(process.Id);
						_networkCallback?.AddMonitoredProcess(process.Id, process.ProcessName);
						UpdateStatus("已连接");
						_currentTargetPort = process.Id.ToString();
						UpdatePorts(_currentLocalPort, _currentTargetPort);
					}
				}
				else
				{
					UpdateStatus("通用监控");
					Log.ToPacketImportant("🌐 未检测到目标进程，使用通用监控模式");
					_sunnyNet?.SetCaptureAnyProcess(enable: false, stopNet: false);
				}
			}
			catch (Exception ex)
			{
				Log.ToPacketError("❌ 进程监控异常: " + ex.Message);
			}
		});
	}

	/// <summary>
	/// 在连接更新d。
	/// </summary>
	private static void OnConnectionUpdated(ConnectionInfo connectionInfo)
	{
		string[] array = connectionInfo.LocalAddress.Split(':');
		string[] array2 = connectionInfo.RemoteAddress.Split(':');
		_currentLocalPort = ((array.Length > 1) ? array[1] : "未知");
		_currentTargetPort = ((array2.Length > 1) ? (array2[0] + ":" + array2[1]) : connectionInfo.RemoteAddress);
		UpdatePorts(_currentLocalPort, _currentTargetPort);
	}

	/// <summary>
	/// 在封包抓取d。
	/// </summary>
	private static void OnPacketCaptured(PacketForm.CapturedPacketInfo packetInfo)
	{
		_packetCapturedCallback?.Invoke(packetInfo);
	}

	/// <summary>
	/// 更新状态。
	/// </summary>
	private static void UpdateStatus(string status)
	{
		_currentStatus = status;
		_statusUpdateCallback?.Invoke(status);
	}

	/// <summary>
	/// 更新端口s。
	/// </summary>
	private static void UpdatePorts(string localPort, string targetPort)
	{
		_portUpdateCallback?.Invoke(localPort, targetPort);
	}

	/// <summary>
	/// 保存封包s到文件。
	/// </summary>
	public static bool SavePacketsToFile(List<PacketForm.PacketInfo> packets, string filePath)
	{
		try
		{
			var obj = new
			{
				Version = "1.0",
				Timestamp = DateTime.Now,
				Count = packets.Count,
				Packets = packets.Select((PacketForm.PacketInfo p) => new
				{
					Id = p.Id,
					Note = p.Note,
					Length = p.Length,
					LocalPort = p.LocalPort,
					Direction = p.Direction,
					Trigger = p.Trigger,
					Data = Convert.ToBase64String(p.Data),
					SendToClient = p.SendToClient
				}).ToArray()
			};
			string contents = EncryptString(new JavaScriptSerializer().Serialize(obj), EncryptionKey);
			File.WriteAllText(filePath, contents, Encoding.UTF8);
			Log.ToPacketSuccess($"✅ 成功保存 {packets.Count} 个数据包到: {Path.GetFileName(filePath)}");
			return true;
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 保存文件失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 加载封包s从文件。
	/// </summary>
	public static List<PacketForm.PacketInfo>? LoadPacketsFromFile(string filePath)
	{
		try
		{
			if (!File.Exists(filePath))
			{
				Log.ToPacketError("❌ 文件不存在: " + filePath);
				return null;
			}
			string input = DecryptString(File.ReadAllText(filePath, Encoding.UTF8), EncryptionKey);
			Dictionary<string, object> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(input);
			if (dictionary == null || !dictionary.ContainsKey("Packets"))
			{
				Log.ToPacketError("❌ 文件格式错误：缺少Packets数据");
				return null;
			}
			if (!(dictionary["Packets"] is object[] array))
			{
				Log.ToPacketError("❌ 文件格式错误：Packets数据格式不正确");
				return null;
			}
			List<PacketForm.PacketInfo> list = new List<PacketForm.PacketInfo>();
			object[] array2 = array;
			foreach (object obj in array2)
			{
				try
				{
					if (obj is Dictionary<string, object> dictionary2)
					{
						PacketForm.PacketInfo item = new PacketForm.PacketInfo
						{
							Id = ((!dictionary2.ContainsKey("Id")) ? "" : (dictionary2["Id"]?.ToString() ?? "")),
							Note = ((!dictionary2.ContainsKey("Note")) ? "" : (dictionary2["Note"]?.ToString() ?? "")),
							Length = ((!dictionary2.ContainsKey("Length")) ? "" : (dictionary2["Length"]?.ToString() ?? "")),
							LocalPort = ((!dictionary2.ContainsKey("LocalPort")) ? "" : (dictionary2["LocalPort"]?.ToString() ?? "")),
							Direction = ((!dictionary2.ContainsKey("Direction")) ? "" : (dictionary2["Direction"]?.ToString() ?? "")),
							Trigger = ((!dictionary2.ContainsKey("Trigger")) ? "" : (dictionary2["Trigger"]?.ToString() ?? "")),
							Data = (dictionary2.ContainsKey("Data") ? Convert.FromBase64String(dictionary2["Data"]?.ToString() ?? "") : new byte[0]),
							SendToClient = (dictionary2.ContainsKey("SendToClient") && dictionary2["SendToClient"] is bool flag && flag)
						};
						list.Add(item);
					}
				}
				catch (Exception ex)
				{
					Log.ToPacketError("❌ 解析数据包失败: " + ex.Message);
				}
			}
			Log.ToPacketSuccess($"✅ 成功加载 {list.Count} 个数据包从: {Path.GetFileName(filePath)}");
			return list;
		}
		catch (Exception ex2)
		{
			Log.ToPacketError("❌ 加载文件失败: " + ex2.Message);
			return null;
		}
	}

	/// <summary>
	/// Encrypt字符串。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static string EncryptString(string plainText, string key)
	{
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(plainText);
			byte[] bytes2 = Encoding.UTF8.GetBytes(key);
			byte[] array = new byte[32];
			Array.Copy(bytes2, array, Math.Min(bytes2.Length, 32));
			using Aes aes = Aes.Create();
			aes.Key = array;
			aes.GenerateIV();
			using ICryptoTransform transform = aes.CreateEncryptor();
			using MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(aes.IV, 0, aes.IV.Length);
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(bytes, 0, bytes.Length);
			}
			return Convert.ToBase64String(memoryStream.ToArray());
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 加密失败: " + ex.Message);
			throw;
		}
	}

	/// <summary>
	/// Decrypt字符串。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static string DecryptString(string encryptedText, string key)
	{
		try
		{
			byte[] array = Convert.FromBase64String(encryptedText);
			byte[] bytes = Encoding.UTF8.GetBytes(key);
			byte[] array2 = new byte[32];
			Array.Copy(bytes, array2, Math.Min(bytes.Length, 32));
			using Aes aes = Aes.Create();
			aes.Key = array2;
			byte[] array3 = new byte[16];
			Array.Copy(array, 0, array3, 0, 16);
			aes.IV = array3;
			byte[] array4 = new byte[array.Length - 16];
			Array.Copy(array, 16, array4, 0, array4.Length);
			using ICryptoTransform transform = aes.CreateDecryptor();
			using MemoryStream stream = new MemoryStream(array4);
			using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
			using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 解密失败: " + ex.Message);
			throw;
		}
	}
}
