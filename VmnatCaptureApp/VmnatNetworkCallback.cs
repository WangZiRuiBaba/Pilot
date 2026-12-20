#nullable enable annotations
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunnyNetlibray.Event;
using SunnyNetlibray.Internal;
using SunnyNetlibray.Tools;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Window;

namespace VmnatCaptureApp;

/// <summary>
/// Vmnat 网络回调类
/// 继承自 SunnyNet，提供网络数据包捕获、游戏协议解析、数据包拦截等功能
/// </summary>
public class VmnatNetworkCallback : SunnyNet
{
	/// <summary>
	/// connections。
	/// </summary>
	private readonly ConcurrentDictionary<long, ConnectionInfo> _connections = new ConcurrentDictionary<long, ConnectionInfo>();

	/// <summary>
	/// connection到地址地图。
	/// </summary>
	private readonly ConcurrentDictionary<long, string> _connectionToIpMap = new ConcurrentDictionary<long, string>();

	/// <summary>
	/// monitored进程es。
	/// </summary>
	private readonly ConcurrentDictionary<int, string> _monitoredProcesses = new ConcurrentDictionary<int, string>();

	/// <summary>
	/// targetIPs。
	/// </summary>
	private readonly HashSet<string> _targetIPs = new HashSet<string>();

	/// <summary>
	/// ip绑定ingPattern。
	/// </summary>
	private readonly byte[] _ipBindingPattern = new byte[7] { 0, 217, 1, 40, 0, 0, 0 };

	/// <summary>
	/// enter副本Pattern。
	/// </summary>
	private readonly byte[] _enterDungeonPattern = new byte[7] { 0, 48, 6, 32, 0, 0, 0 };

	/// <summary>
	/// clear副本Pattern。
	/// </summary>
	private readonly byte[] _clearDungeonPattern = new byte[7] { 1, 69, 0, 24, 0, 0, 0 };

	/// <summary>
	/// exit副本Pattern。
	/// </summary>
	private readonly byte[] _exitDungeonPattern = new byte[7] { 0, 57, 5, 56, 0, 0, 0 };

	/// <summary>
	/// bossDeathPattern。
	/// </summary>
	private readonly byte[] _bossDeathPattern = new byte[7] { 0, 23, 1, 32, 0, 0, 0 };

	/// <summary>
	/// clear卡密Pattern。
	/// </summary>
	private readonly byte[] _clearCardPattern = new byte[7] { 1, 70, 0, 48, 0, 0, 0 };

	/// <summary>
	/// cardFlipPattern。
	/// </summary>
	private readonly byte[] _cardFlipPattern = new byte[7] { 1, 71, 0, 56, 0, 0, 0 };

	/// <summary>
	/// retryChallengePattern。
	/// </summary>
	private readonly byte[] _retryChallengePattern = new byte[7] { 1, 72, 0, 32, 0, 0, 0 };

	/// <summary>
	/// dungeonPattern。
	/// </summary>
	private readonly byte[] _dungeonPattern = new byte[5] { 0, 79, 4, 32, 0 };

	/// <summary>
	/// durabilityPattern。
	/// </summary>
	private readonly byte[] _durabilityPattern = new byte[7] { 1, 48, 0, 21, 0, 0, 0 };

	/// <summary>
	/// no颜色技能Pattern。
	/// </summary>
	private readonly byte[] _noColorSkillPattern = new byte[3] { 1, 39, 9 };

	/// <summary>
	/// skill封包Pattern。
	/// </summary>
	private readonly byte[] _skillPacketPattern = new byte[7] { 1, 18, 0, 48, 0, 0, 0 };

	/// <summary>
	/// capturePattern。
	/// </summary>
	private byte[]? _capturePattern;

	/// <summary>
	/// durability是否启用。
	/// </summary>
	private bool _durabilityEnabled;

	/// <summary>
	/// no颜色技能是否启用。
	/// </summary>
	private bool _noColorSkillEnabled;

	/// <summary>
	/// is在副本。
	/// </summary>
	private bool _isInDungeon;

	/// <summary>
	/// data抓取是否启用。
	/// </summary>
	private bool _dataCaptureEnabled;

	/// <summary>
	/// stored技能封包。
	/// </summary>
	private byte[]? _storedSkillPacket;

	/// <summary>
	/// has技能封包数据。
	/// </summary>
	private bool _hasSkillPacketData;

	/// <summary>
	/// data抓取文件路径。
	/// </summary>
	private readonly string _dataCaptureFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DataCapture.txt");

	/// <summary>
	/// 连接更新d。
	/// </summary>
	public event Action<ConnectionInfo>? ConnectionUpdated;

	/// <summary>
	/// 连接移除d。
	/// </summary>
	public event Action<long>? ConnectionRemoved;

	/// <summary>
	/// 封包抓取d。
	/// </summary>
	public event Action<PacketForm.CapturedPacketInfo>? PacketCaptured;

	/// <summary>
	/// 自动地址绑定ingDetected。
	/// </summary>
	public event Action<string>? AutoIpBindingDetected;

	/// <summary>
	/// 触发器ExecutionRequested。
	/// </summary>
	public event Action<string>? TriggerExecutionRequested;

	/// <summary>
	/// 添加监控ed进程。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public void AddMonitoredProcess(int pid, string processName)
	{
		_monitoredProcesses.TryAdd(pid, processName);
	}

	/// <summary>
	/// 移除监控ed进程。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public void RemoveMonitoredProcess(int pid)
	{
		_monitoredProcesses.TryRemove(pid, out var _);
	}

	/// <summary>
	/// 清空监控ed进程es。
	/// </summary>
	public void ClearMonitoredProcesses()
	{
		_monitoredProcesses.Clear();
	}

	/// <summary>
	/// 设置Durability是否启用。
	/// </summary>
	public void SetDurabilityEnabled(bool enabled)
	{
		_durabilityEnabled = enabled;
	}

	/// <summary>
	/// 设置No颜色技能是否启用。
	/// </summary>
	public void SetNoColorSkillEnabled(bool enabled)
	{
		_noColorSkillEnabled = enabled;
		if (enabled)
		{
			Log.ToPacketWarning("无色技能拦截功能已启用 - 将拦截包头为 01 27 09 的数据包");
		}
		else
		{
			Log.ToPacketError("无色技能拦截功能已禁用");
		}
	}

	/// <summary>
	/// 设置数据抓取是否启用。
	/// </summary>
	public void SetDataCaptureEnabled(bool enabled)
	{
		_dataCaptureEnabled = enabled;
		if (enabled)
		{
			File.WriteAllText(_dataCaptureFilePath, $"=== 数据抓取开始 {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===\r\n");
		}
		else if (File.Exists(_dataCaptureFilePath))
		{
			File.AppendAllText(_dataCaptureFilePath, $"=== 数据抓取结束 {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===\r\n\r\n");
		}
	}

	/// <summary>
	/// 设置抓取Pattern。
	/// </summary>
	public void SetCapturePattern(byte[]? pattern)
	{
		_capturePattern = pattern;
	}

	/// <summary>
	/// 添加TargetIP。
	/// </summary>
	public void AddTargetIP(string ip)
	{
		if (!string.IsNullOrEmpty(ip) && !_targetIPs.Contains(ip))
		{
			_targetIPs.Add(ip);
			AddTargetIP(ip);
		}
	}

	/// <summary>
	/// 移除TargetIP。
	/// </summary>
	public void RemoveTargetIP(string ip)
	{
		if (!string.IsNullOrEmpty(ip))
		{
			_targetIPs.Contains(ip);
		}
	}

	/// <summary>
	/// 获取TargetIPs。
	/// </summary>
	public string[] GetTargetIPs()
	{
		return _targetIPs.ToArray();
	}

	/// <summary>
	/// Should监控。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private bool ShouldMonitor(int pid)
	{
		if (_monitoredProcesses.IsEmpty)
		{
			return true;
		}
		return _monitoredProcesses.ContainsKey(pid);
	}

	/// <summary>
	/// ShouldProxy。
	/// </summary>
	private bool ShouldProxy(string remoteAddr)
	{
		string[] array = remoteAddr.Split(':');
		if (array.Length < 1)
		{
			return false;
		}
		string text = array[0];
		if (text == null)
		{
			return true;
		}
		_targetIPs.Contains(text);
		return _targetIPs.Contains(text);
	}

	/// <summary>
	/// Should进程。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private bool ShouldProcess(int pid, string remoteAddr)
	{
		return ShouldMonitor(pid);
	}

	/// <summary>
	/// 在网络回调。
	/// </summary>
	public void OnHttpCallback(HTTPEvent Conn)
	{
		long connId = Conn.TheologyID();
		int pid = Conn.PID();
		string host = new Uri(Conn.URL()).Host;
		if (!ShouldMonitor(pid) || !_targetIPs.Contains(host))
		{
			return;
		}
		string text = "";
		switch (Conn.Type())
		{
		case 1:
		{
			text = "HTTP请求: " + Conn.Method() + " " + Conn.URL();
			string text2 = Conn.Request().Body().String();
			if (!string.IsNullOrEmpty(text2))
			{
				text = text + "\n  POST数据: " + text2.Substring(0, Math.Min(200, text2.Length));
				if (text2.Length > 200)
				{
					text += "...";
				}
			}
			break;
		}
		case 2:
		{
			int num = Conn.Response().StatusCode();
			text = $"HTTP响应: {num} {Conn.URL()}";
			UpdateConnectionBytes(connId, 0, Conn.Response().Body().Length);
			break;
		}
		case 3:
			text = "HTTP错误: " + Conn.URL() + " -> " + Conn.Error();
			break;
		}
		Log.ToPacketWarning(text);
	}

	/// <summary>
	/// 在传输回调。
	/// </summary>
	public void OnTcpCallback(TCPEvent Conn)
	{
		long num = Conn.TheologyID();
		int num2 = Conn.PID();
		string text = Conn.LocalAddr();
		string text2 = Conn.RemoteAddr();
		if (!ShouldMonitor(num2))
		{
			return;
		}
		bool flag = ShouldProxy(text2);
		switch (Conn.Type())
		{
		case 4:
		{
			string[] array = text2.Split(':');
			if (array.Length != 0)
			{
				string value2 = array[0];
				_connectionToIpMap.TryAdd(num, value2);
			}
			if (flag)
			{
				text.Split(':').LastOrDefault();
				string text4 = text2.Split(':').LastOrDefault() ?? "";
				string remoteAddress = text4 ?? "";
				ConnectionInfo connectionInfo = new ConnectionInfo
				{
					Id = num,
					ProcessId = num2,
					LocalAddress = text,
					RemoteAddress = remoteAddress,
					Status = "连接中",
					ConnectTime = DateTime.Now
				};
				_connections.TryAdd(num, connectionInfo);
				this.ConnectionUpdated?.Invoke(connectionInfo);
				Log.ToPacketWarning("TCP即将连接到目标端口: " + text4);
			}
			break;
		}
		case 0:
		{
			if (flag && _connections.TryGetValue(num, out var value3))
			{
				value3.Status = "已连接";
				this.ConnectionUpdated?.Invoke(value3);
				string text5 = text2.Split(':').LastOrDefault() ?? "";
				Log.ToPacketWarning("TCP连接成功，端口: " + text5);
			}
			break;
		}
		case 1:
		{
			int length2 = Conn.Body().Length;
			byte[] bytes2 = Conn.Body().Bytes;
			if (flag)
			{
				UpdateConnectionBytes(num, length2, 0);
			}
			WriteDataToFile(bytes2, "本地端", num2);
			CheckAndCapturePacket(bytes2, text, text2, "本地端", num2, out var modifiedData2, out var modifiedLength2);
			if (modifiedData2 == bytes2 && modifiedLength2 == length2)
			{
				break;
			}
			if (modifiedLength2 == 0)
			{
				if (!Conn.Body(Array.Empty<byte>()))
				{
					Log.ToPacketWarning("数据包置空失败，尝试备用方案");
					try
					{
						Conn.Body(new byte[0]);
						Log.ToPacketWarning("使用备用方案置空成功");
						break;
					}
					catch
					{
						Log.ToPacketWarning("所有置空方案都失败");
						break;
					}
				}
				Log.ToPacketWarning($"数据包已置空: 原长度 {length2} -> 空包");
			}
			else if (Conn.Body(modifiedData2))
			{
				Log.ToPacketWarning($"数据包修改成功: 原长度 {length2} -> 新长度 {modifiedLength2}");
			}
			else
			{
				Log.ToPacketWarning("数据包修改失败");
			}
			break;
		}
		case 2:
		{
			int length = Conn.Body().Length;
			byte[] bytes = Conn.Body().Bytes;
			if (flag)
			{
				UpdateConnectionBytes(num, 0, length);
			}
			WriteDataToFile(bytes, "服务端", num2);
			CheckAndCapturePacket(bytes, text, text2, "服务端", num2, out var modifiedData, out var modifiedLength);
			if (modifiedData == bytes && modifiedLength == length)
			{
				break;
			}
			if (modifiedLength == 0)
			{
				if (Conn.Body(Array.Empty<byte>()))
				{
					Log.ToPacketWarning($"接收数据包已置空: 原长度 {length} -> 空包");
				}
				else
				{
					Log.ToPacketWarning("接收数据包置空失败");
				}
			}
			else if (Conn.Body(modifiedData))
			{
				Log.ToPacketWarning($"数据包修改成功: 原长度 {length} -> 新长度 {modifiedLength}");
			}
			else
			{
				Log.ToPacketWarning("数据包修改失败");
			}
			break;
		}
		case 3:
		{
			if (_connectionToIpMap.TryRemove(num, out var disconnectedIp) && !_connectionToIpMap.Values.Any((string ip) => ip == disconnectedIp) && !new string[2] { "42.81.169.22", "221.198.70.87" }.Contains(disconnectedIp))
			{
				RemoveTargetIP(disconnectedIp);
			}
			if (_connections.TryRemove(num, out var _))
			{
				this.ConnectionRemoved?.Invoke(num);
				string text3 = text2.Split(':').LastOrDefault() ?? "";
				Log.ToPacketWarning("TCP连接关闭，端口: " + text3);
			}
			break;
		}
		}
	}

	/// <summary>
	/// 在报文回调。
	/// </summary>
	public void OnUdpCallback(UDPEvent Conn)
	{
		int pid = Conn.PID();
		Conn.LocalAddr();
		string remoteAddr = Conn.RemoteAddr();
		if (ShouldProcess(pid, remoteAddr))
		{
			_ = Conn.Type();
		}
	}

	/// <summary>
	/// 在WebSocket回调。
	/// </summary>
	public void OnWebSocketCallback(WebSocketEvent Conn)
	{
		int pid = Conn.PID();
		string host = new Uri(Conn.URL()).Host;
		if (ShouldMonitor(pid) && _targetIPs.Contains(host))
		{
			_ = Conn.Type();
		}
	}

	/// <summary>
	/// 在Script代码保存回调。
	/// </summary>
	public void OnScriptCodeSaveCallback(long SunnyNetContext, EventValue scriptCode)
	{
		Log.ToPacketWarning($"脚本代码已保存，长度: {scriptCode.Length}");
	}

	/// <summary>
	/// 在Script日志回调。
	/// </summary>
	public void OnScriptLogCallback(long SunnyNetContext, EventValue logInfo)
	{
		Log.ToPacketWarning("脚本日志: " + logInfo.String());
	}

	/// <summary>
	/// 更新连接字节s。
	/// </summary>
	private void UpdateConnectionBytes(long connId, int sentBytes, int receivedBytes)
	{
		if (_connections.TryGetValue(connId, out var value))
		{
			value.BytesSent += sentBytes;
			value.BytesReceived += receivedBytes;
			this.ConnectionUpdated?.Invoke(value);
		}
	}

	/// <summary>
	/// 日志数据上一个iew。
	/// </summary>
	/// <param name="direction">滚轮方向。</param>
	/// <param name="length">最多读取的字符数。</param>
	private void LogDataPreview(byte[] data, string direction, int length)
	{
		if (data != null && data.Length != 0)
		{
			string text = GenerateDataPreview(data, Math.Min(32, length));
			Log.ToPacketWarning("  " + direction + "数据预览: " + text);
		}
	}

	/// <summary>
	/// Generate数据上一个iew。
	/// </summary>
	private string GenerateDataPreview(byte[] data, int maxLength)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < Math.Min(data.Length, maxLength); i++)
		{
			stringBuilder.Append($"{data[i]:X2} ");
			stringBuilder2.Append((char)((data[i] >= 32 && data[i] <= 126) ? data[i] : 46));
		}
		return $"[HEX] {stringBuilder} [TEXT] {stringBuilder2}";
	}

	/// <summary>
	/// 检查与抓取封包。
	/// </summary>
	/// <param name="direction">滚轮方向。</param>
	/// <param name="pid">目标进程号。</param>
	private void CheckAndCapturePacket(byte[] data, string localAddr, string remoteAddr, string direction, int pid, out byte[] modifiedData, out int modifiedLength)
	{
		modifiedData = data;
		modifiedLength = data.Length;
		if (data == null || data.Length == 0)
		{
			return;
		}
		if (ContainsPattern(data, _ipBindingPattern))
		{
			string[] array = remoteAddr.Split(':');
			if (array.Length != 0)
			{
				string text = array[0];
				this.AutoIpBindingDetected?.Invoke(text);
				AddTargetIP(text);
			}
		}
		if (ContainsPattern(data, _enterDungeonPattern))
		{
			BitConverter.ToString(_enterDungeonPattern).Replace("-", " ");
			Log.ToPacketWarning("检测到首次进图数据! 方向: " + direction);
			_isInDungeon = true;
			Log.ToPacketWarning("首次进图，进图状态已设置为 true");
			this.TriggerExecutionRequested?.Invoke("进图时");
		}
		if (ContainsPattern(data, _clearDungeonPattern))
		{
			BitConverter.ToString(_clearDungeonPattern).Replace("-", " ");
			Log.ToPacketWarning("检测到通关数据! 方向: " + direction);
			Log.ToPacketWarning("通关完成");
		}
		if (_isInDungeon && ContainsPattern(data, _exitDungeonPattern))
		{
			BitConverter.ToString(_exitDungeonPattern).Replace("-", " ");
			Log.ToPacketWarning("检测到出图数据! 方向: " + direction);
			_isInDungeon = false;
			Log.ToPacketWarning("出图完成，进图状态已设置为 false");
		}
		if (ContainsPattern(data, _bossDeathPattern))
		{
			Log.ToPacketWarning("检测到领主死亡! 方向: " + direction);
			_isInDungeon = false;
		}
		if (ContainsPattern(data, _clearCardPattern))
		{
			Log.ToPacketWarning("检测到通关翻牌! 方向: " + direction);
			_isInDungeon = false;
		}
		if (ContainsPattern(data, _cardFlipPattern))
		{
			Log.ToPacketWarning("检测到翻牌操作! 方向: " + direction);
			_isInDungeon = false;
		}
		if (ContainsPattern(data, _dungeonPattern))
		{
			string text2 = BitConverter.ToString(_dungeonPattern).Replace("-", " ");
			Log.ToPacketWarning("检测到过图数据! 方向: " + direction + ", 模式: " + text2);
		}
		if (ContainsPattern(data, _skillPacketPattern) && _storedSkillPacket == null)
		{
			_storedSkillPacket = new byte[data.Length];
			Array.Copy(data, _storedSkillPacket, data.Length);
			_hasSkillPacketData = data.Length >= _skillPacketPattern.Length;
			BitConverter.ToString(data).Replace("-", " ");
		}
		if (_hasSkillPacketData && _noColorSkillEnabled && direction == "本地端" && _isInDungeon && data.Length >= 3 && ContainsPattern(data.Take(3).ToArray(), _noColorSkillPattern) && data.Length >= 4)
		{
			byte num = data[3];
			int num2 = ParsePacketLength(data, 3);
			if ((num & 0xF) == 13 && _storedSkillPacket != null && data.Length >= num2)
			{
				if (data.Length == num2)
				{
					modifiedData = Array.Empty<byte>();
					modifiedLength = 0;
				}
				else
				{
					byte[] array2 = new byte[data.Length - num2];
					Array.Copy(data, num2, array2, 0, data.Length - num2);
					modifiedData = array2;
					modifiedLength = array2.Length;
				}
				if (_storedSkillPacket != null)
				{
					Task.Run(async delegate
					{
						await Task.Delay(100);
						ConnectionInfo[] activeConnections = GetActiveConnections();
						if (activeConnections.Length != 0)
						{
							ConnectionInfo connectionInfo = activeConnections.FirstOrDefault();
							if (connectionInfo != null)
							{
								if (SendStoredSkillPacketToClient(connectionInfo.Id))
								{
									Log.ToPacketWarning("技能包已成功发送到客户端");
								}
								else
								{
									Log.ToPacketWarning("技能包发送失败");
								}
							}
						}
					});
				}
			}
		}
		if (direction == "本地端" && _durabilityEnabled)
		{
			int num3 = FindPatternIndexReverse(data, _durabilityPattern);
			if (num3 != -1)
			{
				byte[] array3 = new byte[data.Length - 21];
				Array.Copy(data, 0, array3, 0, num3);
				if (num3 + 21 < data.Length)
				{
					Array.Copy(data, num3 + 21, array3, num3, data.Length - num3 - 21);
				}
				else
				{
					array3 = new byte[num3];
					Array.Copy(data, 0, array3, 0, num3);
				}
				modifiedData = array3;
				modifiedLength = array3.Length;
			}
		}
		PacketForm.CapturedPacketInfo obj = new PacketForm.CapturedPacketInfo
		{
			Data = data,
			LocalAddress = localAddr,
			RemoteAddress = remoteAddr,
			Direction = direction,
			ProcessId = pid,
			Timestamp = DateTime.Now
		};
		this.PacketCaptured?.Invoke(obj);
	}

	/// <summary>
	/// 解析封包Length。
	/// </summary>
	private int ParsePacketLength(byte[] data, int lengthOffset, int lengthSize = 1)
	{
		if (data.Length <= lengthOffset + lengthSize - 1)
		{
			return 0;
		}
		return lengthSize switch
		{
			1 => data[lengthOffset], 
			2 => BitConverter.ToUInt16(data, lengthOffset), 
			4 => (int)BitConverter.ToUInt32(data, lengthOffset), 
			_ => data[lengthOffset], 
		};
	}

	/// <summary>
	/// ContainsPattern。
	/// </summary>
	private bool ContainsPattern(byte[] data, byte[] pattern)
	{
		if (data.Length < pattern.Length)
		{
			return false;
		}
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
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 查找Pattern序号Reverse。
	/// </summary>
	private int FindPatternIndexReverse(byte[] data, byte[] pattern)
	{
		for (int num = data.Length - pattern.Length; num >= 0; num--)
		{
			bool flag = true;
			for (int i = 0; i < pattern.Length; i++)
			{
				if (data[num + i] != pattern[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return num;
			}
		}
		return -1;
	}

	/// <summary>
	/// 写入数据到文件。
	/// </summary>
	/// <param name="direction">滚轮方向。</param>
	/// <param name="pid">目标进程号。</param>
	private void WriteDataToFile(byte[] data, string direction, int pid)
	{
		if (!_dataCaptureEnabled || data == null || data.Length == 0)
		{
			return;
		}
		try
		{
			string arg = BitConverter.ToString(data).Replace("-", " ");
			string line = $"[{direction}]  {DateTime.Now:HH:mm:ss.fff} {arg}\r\n";
			Task.Run(delegate
			{
				try
				{
					File.AppendAllText(_dataCaptureFilePath, line);
				}
				catch
				{
				}
			});
		}
		catch
		{
		}
	}

	/// <summary>
	/// 获取活动连接s。
	/// </summary>
	public ConnectionInfo[] GetActiveConnections()
	{
		return _connections.Values.ToArray();
	}

	/// <summary>
	/// 发送存仓d技能封包到客户端。
	/// </summary>
	public bool SendStoredSkillPacketToClient(long connectionId)
	{
		if (_storedSkillPacket == null)
		{
			return false;
		}
		try
		{
			bool num = TCPTools.SendMessage(1, connectionId, _storedSkillPacket);
			if (num)
			{
				BitConverter.ToString(_storedSkillPacket).Replace("-", " ");
			}
			return num;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 获取存仓d技能封包。
	/// </summary>
	public byte[]? GetStoredSkillPacket()
	{
		return _storedSkillPacket;
	}

	/// <summary>
	/// 清空存仓d技能封包。
	/// </summary>
	public void ClearStoredSkillPacket()
	{
		_storedSkillPacket = null;
		_hasSkillPacketData = false;
	}

	/// <summary>
	/// 是否有技能封包数据。
	/// </summary>
	public bool HasSkillPacketData()
	{
		return _hasSkillPacketData;
	}

	/// <summary>
	/// 是否在副本。
	/// </summary>
	public bool IsInDungeon()
	{
		return _isInDungeon;
	}

	/// <summary>
	/// 设置在副本状态。
	/// </summary>
	public void SetInDungeonStatus(bool isInDungeon)
	{
		_isInDungeon = isInDungeon;
		Log.ToPacketWarning("手动设置进图状态为: " + (isInDungeon ? "true" : "false"));
	}
}
