using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// VMware 工具类
/// 提供获取 VMware 虚拟机信息的功能，包括虚拟机名称、VMX路径、VNC端口等
/// </summary>
public class VMware
{
	/// <summary>
	/// 获取所有虚拟机信息
	/// 扫描所有正在运行的 VMware 虚拟机进程并获取其详细信息
	/// </summary>
	/// <returns>虚拟机信息列表</returns>
	public static List<VirtualMachine> GetAllVMInfo()
	{
		List<VirtualMachine> list = new List<VirtualMachine>();
		// 获取所有 vmware-vmx 进程
		Process[] processesByName = Process.GetProcessesByName("vmware-vmx");
		if (processesByName.Length == 0)
		{
			return list;
		}
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			try
			{
				(string vmName, string vmxPath) virtualMachineInfo = GetVirtualMachineInfo(process);
				string item = virtualMachineInfo.vmName;
				string item2 = virtualMachineInfo.vmxPath;
				int vNCPort = GetVNCPort(item2);
				bool useNamedFile = GetUseNamedFile(item2);
				bool restrictBackdoor = GetRestrictBackdoor(item2);
				(bool tpm, bool sb) = ReadVmxSecurityFlags(item2);
				list.Add(new VirtualMachine
				{
					PID = process.Id,
					VMName = item,
					VNCPort = vNCPort,
					VMXPath = item2,
					IsRunning = true,
					UseNamedFile = useNamedFile,
					RestrictBackdoor = restrictBackdoor,
					Tpm = tpm,
					SecureBoot = sb
				});
			}
			catch (Exception ex)
			{
				Log.ToVMError($"处理进程ID {process.Id} 时出错: {ex.Message}");
			}
		}
		return list;
	}

	/// <summary>
	/// 获取虚拟机信息
	/// 从进程的命令行参数中提取 VMX 文件路径，然后从 VMX 文件中读取虚拟机名称
	/// </summary>
	/// <param name="process">VMware 进程</param>
	/// <returns>虚拟机名称和 VMX 文件路径</returns>
	private static (string vmName, string vmxPath) GetVirtualMachineInfo(Process process)
	{
		string text = null;
		string item = "未知";
		try
		{
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher($"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {process.Id}"))
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementObject item2 in managementObjectCollection)
				{
					string text2 = item2["CommandLine"]?.ToString();
					if (!string.IsNullOrEmpty(text2) && text2.Contains(".vmx"))
					{
						Match match = Regex.Match(text2, "(?<=\")([^\"]+\\.vmx)(?=\")|([^\\s\"]+\\.vmx)");
						if (match.Success)
						{
							text = match.Value.Trim();
							break;
						}
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					text = Path.GetFullPath(text);
					FileInfo fileInfo = new FileInfo(text);
					if (fileInfo.Exists)
					{
						foreach (string text3 in ReadVmxLines(fileInfo.FullName))
						{
							if (text3.TrimStart().StartsWith("displayName", StringComparison.OrdinalIgnoreCase))
							{
								int num = text3.IndexOf('=');
								if (num > 0)
								{
									item = text3.Substring(num + 1).Trim().Trim('"', '\'')
										.Replace("\\", "");
									break;
								}
							}
						}
					}
					else
					{
						Log.ToVMError("VMX文件不存在: " + text);
					}
				}
				catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is NotSupportedException)
				{
					Log.ToVMError("访问VMX文件失败: " + text + " - " + ex.Message);
				}
			}
		}
		catch (ManagementException innerException)
		{
			throw new ApplicationException("需要管理员权限获取进程信息", innerException);
		}
		catch (Exception ex2)
		{
			Log.ToVMError("获取虚拟机信息时发生意外错误: " + ex2.Message);
		}
		return (vmName: item, vmxPath: text);
	}

	/// <summary>
	/// 获取 VNC 端口
	/// 从 VMX 配置文件中读取 VNC 端口号
	/// </summary>
	/// <param name="vmxPath">VMX 配置文件路径</param>
	/// <returns>VNC 端口号，如果未找到或读取失败则返回 0</returns>
	private static int GetVNCPort(string vmxPath)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(vmxPath))
			{
				return 0;
			}
			vmxPath = Path.GetFullPath(vmxPath);
			if (!new FileInfo(vmxPath).Exists)
			{
				return 0;
			}
			// 读取 VMX 文件，查找 RemoteDisplay.vnc.port 配置项
			foreach (string text in ReadVmxLines(vmxPath))
			{
				if (!string.IsNullOrWhiteSpace(text) && !text.Trim().StartsWith("#"))
				{
					// 使用正则表达式匹配 VNC 端口配置
					Match match = Regex.Match(text, "^\\s*RemoteDisplay\\.vnc\\.port\\s*=\\s*\"?(\\d+)\"?", RegexOptions.IgnoreCase);
					if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
					{
						return result;
					}
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			Log.ToVMError("无权限访问文件: " + vmxPath);
		}
		catch (IOException ex2)
		{
			Log.ToVMError("读取配置文件失败: " + ex2.Message);
		}
		catch (Exception ex3)
		{
			Log.ToVMError("处理文件时发生意外错误: " + ex3.Message);
		}
		return 0;
	}

	/// <summary>从 vmx 读取 TPM / Secure Boot 标志（LeechCore DMA 用）。</summary>
	public static (bool tpm, bool secureBoot) ReadVmxSecurityFlags(string vmxPath)
	{
		bool tpm = false;
		bool sb = false;
		try
		{
			if (string.IsNullOrWhiteSpace(vmxPath) || !File.Exists(vmxPath))
			{
				return (tpm, sb);
			}
			foreach (string line in ReadVmxLines(vmxPath))
			{
				string t = line.Trim();
				if (t.StartsWith("#") || t.Length == 0)
				{
					continue;
				}
				if (Regex.IsMatch(t, @"managedVM\.autoAddVTPM\s*=\s*""?TRUE""?", RegexOptions.IgnoreCase)
				    || Regex.IsMatch(t, @"vcpu\.vpmc\.enabled\s*=\s*""?TRUE""?", RegexOptions.IgnoreCase))
				{
					tpm = true;
				}
				if (Regex.IsMatch(t, @"uefi\.secureBoot\.enabled\s*=\s*""?TRUE""?", RegexOptions.IgnoreCase))
				{
					sb = true;
				}
			}
		}
		catch
		{
		}
		return (tpm, sb);
	}

	/// <summary>
	/// 获取RestrictBackdoor。
	/// </summary>
	public static bool GetRestrictBackdoor(string vmxPath)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(vmxPath) || !File.Exists(vmxPath))
			{
				return false;
			}
			foreach (string line in ReadVmxLines(vmxPath))
			{
				if (string.IsNullOrWhiteSpace(line) || line.Trim().StartsWith("#"))
				{
					continue;
				}
				Match m = Regex.Match(line, "^\\s*monitor_control\\.restrict_backdoor\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
				if (m.Success)
				{
					return m.Groups[1].Value.Trim().Equals("TRUE", StringComparison.OrdinalIgnoreCase);
				}
			}
		}
		catch
		{
		}
		return false;
	}

	/// <summary>读取 mainMem.useNamedFile，未配置时默认 true。</summary>
	private static bool GetUseNamedFile(string vmxPath)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(vmxPath))
			{
				return true;
			}
			vmxPath = Path.GetFullPath(vmxPath);
			if (!new FileInfo(vmxPath).Exists)
			{
				return true;
			}
			// 读取 VMX 文件，查找 mainMem.useNamedFile 配置项
			foreach (string text in ReadVmxLines(vmxPath))
			{
				if (!string.IsNullOrWhiteSpace(text) && !text.Trim().StartsWith("#"))
				{
					// 使用正则表达式匹配命名文件配置
					Match match = Regex.Match(text, "^\\s*mainMem\\.useNamedFile\\s*=\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
					if (match.Success)
					{
						return match.Groups[1].Value.Trim().ToUpper() == "TRUE";
					}
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			Log.ToVMError("无权限访问文件: " + vmxPath);
		}
		catch (IOException ex2)
		{
			Log.ToVMError("读取配置文件失败: " + ex2.Message);
		}
		catch (Exception ex3)
		{
			Log.ToVMError("处理文件时发生意外错误: " + ex3.Message);
		}
		return true;
	}

	/// <summary>
	/// 读取 VMX 文件文本行，自动识别 UTF-8 / GBK / UTF-16 编码。
	/// VMware Workstation 15 之后的 VMX 用 UTF-8 保存 displayName，
	/// 旧文件或手工改过的文件可能是 GBK，所以按 BOM → 严格 UTF-8 → GBK 的顺序判定。
	/// </summary>
	public static string[] ReadVmxLines(string vmxPath)
	{
		byte[] raw = File.ReadAllBytes(vmxPath);
		string text = DecodeVmxBytes(raw);
		return text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
	}

	/// <summary>
	/// VMX 字节流解码：BOM 优先，其次严格 UTF-8，最后 GBK(936) 兜底
	/// </summary>
	public static string DecodeVmxBytes(byte[] raw)
	{
		if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
		{
			return new UTF8Encoding(false).GetString(raw, 3, raw.Length - 3);
		}
		if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE)
		{
			return Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
		}
		if (raw.Length >= 2 && raw[0] == 0xFE && raw[1] == 0xFF)
		{
			return Encoding.BigEndianUnicode.GetString(raw, 2, raw.Length - 2);
		}
		try
		{
			string utf8 = new UTF8Encoding(false, true).GetString(raw);
			if (utf8.IndexOf('\uFFFD') < 0)
			{
				return utf8;
			}
		}
		catch (DecoderFallbackException)
		{
		}
		try
		{
			return Encoding.GetEncoding(936).GetString(raw);
		}
		catch
		{
			return Encoding.Default.GetString(raw);
		}
	}

	/// <summary>
	/// 解析 VMX 字符串值：去引号，并还原 VMware 的 \xHH 与三位八进制转义
	/// </summary>
	public static string UnescapeVmxValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string text = value.Trim().Trim('"', '\'');
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c != '\\' || i + 1 >= text.Length)
			{
				stringBuilder.Append(c);
				continue;
			}
			char c2 = text[i + 1];
			if ((c2 == 'x' || c2 == 'X') && i + 3 < text.Length
				&& int.TryParse(text.Substring(i + 2, 2), System.Globalization.NumberStyles.HexNumber, null, out int hex))
			{
				stringBuilder.Append((char)hex);
				i += 3;
				continue;
			}
			if (c2 >= '0' && c2 <= '7' && i + 3 < text.Length && int.TryParse(text.Substring(i + 1, 3), out int oct))
			{
				stringBuilder.Append((char)oct);
				i += 3;
				continue;
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}
}
