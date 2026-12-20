using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Vmmsharp;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// Hyper-V / HVMM 内存通道（对照样本 WeChat6.16 的 <c>VmmMemoryBackend</c> 逐条移植）。
/// <para>链路：<c>hvmm.sys</c>（LiveCloudKd 内核驱动）→ <c>hvlib.dll</c> → <c>leechcore_device_hvmm.dll</c> → <c>vmm.dll</c> → 本程序。</para>
/// <para>样本里能跑通的完整前置条件是四件事，缺一样 <c>VMMDLL_InitializeEx</c> 必失败：</para>
/// <list type="number">
/// <item>运行目录同时存在 vmm.dll / leechcore_device_hvmm.dll / hvlib.dll / hvmm.sys；</item>
/// <item>进程以管理员（High）完整性运行；</item>
/// <item><c>hvmm</c> 服务已创建且 STATE=RUNNING（<c>sc query/create/start hvmm</c>）；</item>
/// <item>连接串形如 <c>hvmm://id=(序号-1)</c>，序号口径＝运行中 VM 按 OnTimeInMilliseconds 倒序的 1 基序号。</item>
/// </list>
/// 本类只负责 1/2/3 与错误取证；序号口径由 <see cref="DRV.ConnectHyperV"/> 与 HyperVForm 保证。
/// </summary>
public static class HvmmHyperV
{
	/// <summary>驱动服务名（样本硬编码，注册表与设备名 \\.\hvmm 都由它派生）。</summary>
	public const string ServiceName = "hvmm";

	/// <summary>仓库内 native bundle 目录名：基址工具\DxfBaseFinder\native\hvmm。</summary>
	public const string BundleFolder = "hvmm";

	/// <summary>缺一不可的四个文件 + leechcore 本体。</summary>
	private static readonly string[] PluginFiles =
	{
		"vmm.dll",
		"leechcore.dll",
		"leechcore_device_hvmm.dll",
		"hvlib.dll",
		"hvmm.sys"
	};

	/// <summary>最近一次失败原因（给 UI 直接显示）。</summary>
	public static string LastError { get; private set; } = "";

	/// <summary>当前驱动服务状态文本（RUNNING / STOPPED / 未安装 / 未知）。</summary>
	public static string ServiceState { get; private set; } = "未知";

	#region 文件

	/// <summary>
	/// 保证运行目录里五个原生文件齐全：缺哪个就从仓库 native\hvmm 复制哪个。
	/// 复制会比对长度与时间，内容一致时不动文件（避免占用运行中的 DLL）。
	/// </summary>
	public static bool EnsurePluginFiles(out string detail)
	{
		detail = "";
		string baseDir = AppDomain.CurrentDomain.BaseDirectory;
		List<string> missing = new List<string>();
		foreach (string name in PluginFiles)
		{
			if (!File.Exists(Path.Combine(baseDir, name)))
			{
				missing.Add(name);
			}
		}
		if (missing.Count == 0)
		{
			return true;
		}
		string source = FindBundleSource();
		if (source == null)
		{
			detail = "运行目录缺少 " + string.Join(", ", missing) + "；且仓库内未找到 native\\hvmm";
			LastError = detail;
			ActionLog.Fail("内存", "HVMM插件", detail);
			return false;
		}
		int copied = 0;
		foreach (string name in missing)
		{
			string src = Path.Combine(source, name);
			if (!File.Exists(src))
			{
				detail += "源目录缺 " + name + "（" + source + "）；";
				continue;
			}
			try
			{
				File.Copy(src, Path.Combine(baseDir, name), true);
				copied++;
			}
			catch (Exception ex)
			{
				detail += name + " 复制失败:" + ex.Message + "；";
				ActionLog.Fail("内存", "HVMM插件", name + " " + ex.Message);
			}
		}
		if (copied > 0)
		{
			ActionLog.Step("内存", "HVMM插件", $"从 {source} 补齐 {copied} 个原生文件");
		}
		foreach (string name in PluginFiles)
		{
			if (!File.Exists(Path.Combine(baseDir, name)))
			{
				if (detail.Length == 0)
				{
					detail = "仍缺少 " + name + "，Hyper-V 通道无法建立";
				}
				LastError = detail;
				return false;
			}
		}
		return true;
	}

	/// <summary>从程序目录逐级上溯，找 基址工具\DxfBaseFinder\native\hvmm（含 vmm.dll 才算命中）。</summary>
	public static string FindBundleSource()
	{
		string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		for (int i = 0; i < 10 && !string.IsNullOrEmpty(dir); i++)
		{
			string candidate = Path.Combine(dir, "基址工具", "DxfBaseFinder", "native", BundleFolder);
			if (File.Exists(Path.Combine(candidate, "vmm.dll")))
			{
				return candidate;
			}
			candidate = Path.Combine(dir, "DxfBaseFinder", "native", BundleFolder);
			if (File.Exists(Path.Combine(candidate, "vmm.dll")))
			{
				return candidate;
			}
			dir = Path.GetDirectoryName(dir);
		}
		string fixedPath = Path.Combine(@"E:\WorkflowGame\DXF\基址工具\DxfBaseFinder\native", BundleFolder);
		if (File.Exists(Path.Combine(fixedPath, "vmm.dll")))
		{
			return fixedPath;
		}
		return null;
	}

	#endregion

	#region 提权与驱动服务

	/// <summary>管理员 + SeDebugPrivilege；不满足直接给出可执行提示。</summary>
	public static bool EnsureElevated(out string detail)
	{
		detail = "";
		if (!AdminUtil.IsElevated())
		{
			detail = "未以管理员运行：hvmm 服务创建/启动与 \\\\.\\hvmm 打开都需要 High 完整性";
			LastError = detail;
			ActionLog.Fail("内存", "HVMM提权", detail);
			return false;
		}
		AdminUtil.TryEnableDebugPrivilege();
		return true;
	}

	/// <summary>
	/// 确保 hvmm 驱动服务已安装并处于 RUNNING（照样本 <c>EnsureService</c> 的 sc 序列）。
	/// 与样本的差别只有一处：服务已存在但 binPath 指向旧路径时，先 <c>sc config</c> 纠正再启动。
	/// </summary>
	public static bool EnsureDriverRunning(out string detail)
	{
		detail = "";
		string sysPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hvmm.sys");
		if (!File.Exists(sysPath))
		{
			detail = "找不到 hvmm.sys：" + sysPath;
			LastError = detail;
			ActionLog.Fail("内存", "HVMM驱动", detail);
			return false;
		}

		ScResult query = RunSc("query " + ServiceName);
		bool exists = query.ExitCode == 0;
		bool running = exists && query.StdOut.IndexOf("RUNNING", StringComparison.OrdinalIgnoreCase) >= 0;
		ServiceState = !exists ? "未安装" : (running ? "RUNNING" : "STOPPED");
		ActionLog.Step("内存", "HVMM驱动", $"sc query {ServiceName} exit={query.ExitCode} exists={exists} running={running}");

		if (!exists)
		{
			ScResult create = RunSc("create " + ServiceName + " type= kernel start= demand binPath= \"" + sysPath + "\"");
			ActionLog.Step("内存", "HVMM驱动", $"sc create exit={create.ExitCode}" + Tail(create));
			if (create.ExitCode != 0)
			{
				detail = "sc create 失败 exit=" + create.ExitCode + ExplainSc(create.ExitCode) + Tail(create);
				LastError = detail;
				ActionLog.Fail("内存", "HVMM驱动", detail);
				ServiceState = "创建失败";
				return false;
			}
		}
		else
		{
			// 服务可能指向旧目录（换过输出目录/拷贝过 exe）：无条件纠正 binPath，避免加载到旧驱动。
			ScResult config = RunSc("config " + ServiceName + " binPath= \"" + sysPath + "\"");
			if (config.ExitCode != 0)
			{
				ActionLog.Step("内存", "HVMM驱动", $"sc config exit={config.ExitCode}（继续尝试启动）" + Tail(config));
			}
		}

		if (!running)
		{
			ScResult start = RunSc("start " + ServiceName);
			// 1056 = 服务已在运行，属正常竞态。
			if (start.ExitCode != 0 && start.ExitCode != 1056)
			{
				detail = "sc start 失败 exit=" + start.ExitCode + ExplainSc(start.ExitCode) + Tail(start);
				LastError = detail;
				ActionLog.Fail("内存", "HVMM驱动", detail);
				ServiceState = "启动失败";
				return false;
			}
			ScResult requery = RunSc("query " + ServiceName);
			running = requery.StdOut.IndexOf("RUNNING", StringComparison.OrdinalIgnoreCase) >= 0;
			ServiceState = running ? "RUNNING" : "STOPPED";
			ActionLog.Step("内存", "HVMM驱动", $"sc start exit={start.ExitCode} → STATE={ServiceState}");
			if (!running)
			{
				detail = "hvmm 服务未进入 RUNNING（当前 " + ServiceState + "）" + Tail(requery);
				LastError = detail;
				return false;
			}
		}

		// 服务 RUNNING 之后再做一次设备层探活：拿到具体 Win32 码，避免只剩 "VMM INIT FAILED"。
		CheckDeviceOpenable(out string devDetail);
		ActionLog.Step("内存", "HVMM驱动", devDetail);
		if (!devDetail.StartsWith(@"\\.\hvmm 可打开", StringComparison.Ordinal))
		{
			detail = devDetail;
			LastError = detail;
			return false;
		}
		return true;
	}

	/// <summary>sc 退出码 → 人话（样本 <c>E41F9FA9</c> 的四条 + 常见补充）。</summary>
	public static string ExplainSc(int code)
	{
		switch (code)
		{
			case 577:
				return "（驱动签名验证失败 STATUS_INVALID_IMAGE_HASH：hvmm.sys 未被本机信任，需正确签名的驱动或开启测试签名后重启）";
			case 1275:
				return "（ERROR_DRIVER_BLOCKED：DSE 阻止加载，需测试签名模式或换签名驱动）";
			case 2:
				return "（找不到指定文件：binPath 写错或 hvmm.sys 被删）";
			case 5:
				return "（拒绝访问：请以管理员身份运行）";
			case 1058:
				return "（服务被禁用：sc config hvmm start= demand）";
			case 1060:
				return "（服务不存在）";
			case 1056:
				return "（服务已在运行）";
			default:
				return "";
		}
	}

	private static string Tail(ScResult r)
	{
		StringBuilder sb = new StringBuilder();
		foreach (string line in SplitLines(r.StdOut))
		{
			sb.Append("\n  out: ").Append(line);
		}
		foreach (string line in SplitLines(r.StdErr))
		{
			sb.Append("\n  err: ").Append(line);
		}
		return sb.ToString();
	}

	private sealed class ScResult
	{
		public int ExitCode = -1;
		public string StdOut = "";
		public string StdErr = "";
	}

	private static ScResult RunSc(string arguments)
	{
		ScResult result = new ScResult();
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "sc.exe",
				Arguments = arguments,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			if (process == null)
			{
				result.StdErr = "Process.Start returned null";
				return result;
			}
			result.StdOut = process.StandardOutput.ReadToEnd();
			result.StdErr = process.StandardError.ReadToEnd();
			process.WaitForExit(5000);
			result.ExitCode = process.ExitCode;
			return result;
		}
		catch (Exception ex)
		{
			result.StdErr = ex.Message;
			return result;
		}
	}

	#endregion

	#region VMM 连接与取证

	/// <summary>
	/// 直接打开 <c>\\.\hvmm</c> 做一次设备层探活。
	/// SCM 报 RUNNING 不等于驱动可用（签名被撤销、驱动卸载卡住、ACL 不对都会在这里暴露），
	/// 且这里拿到的是 Win32 错误码，比 leechcore 的 "VMM INIT FAILED" 具体得多。
	/// </summary>
	public static bool CheckDeviceOpenable(out string detail)
	{
		detail = "";
		IntPtr handle = CreateFileW(@"\\.\" + ServiceName,
			0xC0000000, // GENERIC_READ | GENERIC_WRITE
			0,
			IntPtr.Zero,
			3, // OPEN_EXISTING
			0,
			IntPtr.Zero);
		if (handle != IntPtr.Zero && handle != new IntPtr(-1))
		{
			CloseHandle(handle);
			detail = @"\\.\hvmm 可打开";
			return true;
		}
		int code = Marshal.GetLastWin32Error();
		detail = @"\\.\hvmm 打不开 Win32=" + code + " " + new System.ComponentModel.Win32Exception(code).Message
			+ (code == 2 ? "（驱动未加载：先 sc start hvmm）" : "")
			+ (code == 5 ? "（ACL 拒绝：确认以管理员运行）" : "");
		return false;
	}

	[DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateFileW(string fileName, uint desiredAccess, uint shareMode,
		IntPtr securityAttributes, uint creationDisposition, uint flagsAndAttributes, IntPtr templateFile);

	[DllImport("kernel32", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr handle);

	/// <summary>
	/// 用 vmmsharp 建 VMM 会话，失败时把 leechcore 的 LCConfigErrorInfo 整个 dump 出来（样本 <c>_7BB09D9E</c> 的等价物）。
	/// 多个参数组合按顺序尝试，全部失败才返回 false。
	/// </summary>
	public static bool TryConnect(int hvmmId, out Vmm vmm, out string error)
	{
		vmm = null;
		error = "";
		if (hvmmId < 0)
		{
			error = "partition id 非法：" + hvmmId;
			return false;
		}
		string device = "hvmm://id=" + hvmmId;
		string[][] tries = new[]
		{
			new[] { "-waitinitialize", "-device", device },
			new[] { "-device", device }
		};
		List<string> failures = new List<string>();
		foreach (string[] args in tries)
		{
			LeechCore.LCConfigErrorInfo err = default;
			Vmm created = null;
			Exception thrown = null;
			try
			{
				created = new Vmm(out err, args);
			}
			catch (Exception ex)
			{
				thrown = ex;
			}
			string lc = DumpLcError(err);
			if (created != null && thrown == null)
			{
				vmm = created;
				error = "";
				ActionLog.Step("内存", "HVMM连接", "成功 参数=" + string.Join(" ", args) + " leechcore=" + lc);
				return true;
			}
			try
			{
				created?.Dispose();
			}
			catch
			{
			}
			string one = "参数[" + string.Join(" ", args) + "]"
				+ " 异常=" + (thrown == null ? "Vmm=null" : thrown.Message)
				+ (string.IsNullOrWhiteSpace(lc) ? "" : " leechcore=" + lc);
			failures.Add(one);
			ActionLog.Fail("内存", "HVMM连接", one);
		}
		error = string.Join("\n", failures);
		return false;
	}

	/// <summary>hvmm 自检：文件 / 提权 / 服务 / hvmm://listvm 探针，一次性返回可读报告。</summary>
	public static List<string> PreflightReport(int partitionId = -1)
	{
		List<string> lines = new List<string>();
		lines.Add("[HVMM 自检] partition id=" + partitionId);
		string baseDir = AppDomain.CurrentDomain.BaseDirectory;
		foreach (string name in PluginFiles)
		{
			string p = Path.Combine(baseDir, name);
			lines.Add("  文件 " + name + "：" + (File.Exists(p) ? "OK " + new FileInfo(p).Length + " B" : "缺失"));
		}
		lines.Add("  管理员：" + (AdminUtil.IsElevated() ? "是" : "否（必须管理员）"));
		ScResult q = RunSc("query " + ServiceName);
		lines.Add("  sc query " + ServiceName + " exit=" + q.ExitCode + " → " + (q.StdOut.Length == 0 ? q.StdErr.Trim() : FirstStateLine(q.StdOut)));
		CheckDeviceOpenable(out string devDetail);
		lines.Add("  设备探活：" + devDetail);
		try
		{
			lines.Add("  hvmm://listvm 探针：" + ProbeListVm());
		}
		catch (Exception ex)
		{
			lines.Add("  hvmm://listvm 探针异常：" + ex.Message);
		}
		return lines;
	}

	/// <summary>驱动侧枚举 Hyper-V 分区（样本 <c>_5A2FFBA6("hvmm://listvm")</c> 的等价物）。</summary>
	private static string ProbeListVm()
	{
		StringBuilder sb = new StringBuilder();
		foreach (string dev in new[] { "hvmm://listvm", "hvmm://listvm,m=1" })
		{
			LeechCore.LCConfigErrorInfo err = default;
			Vmm vmm = null;
			string outcome = "OK";
			try
			{
				vmm = new Vmm(out err, "-device", dev);
				if (vmm == null)
				{
					outcome = "Vmm=null";
				}
			}
			catch (Exception ex)
			{
				outcome = ex.Message;
			}
			finally
			{
				try
				{
					vmm?.Close();
					vmm?.Dispose();
				}
				catch
				{
				}
			}
			string lc = DumpLcError(err);
			sb.Append(dev).Append(" → ").Append(outcome);
			if (!string.IsNullOrWhiteSpace(lc))
			{
				sb.Append(" leechcore=").Append(lc);
			}
			sb.Append("；");
		}
		return sb.ToString();
	}

	private static string FirstStateLine(string stdout)
	{
		foreach (string line in SplitLines(stdout))
		{
			if (line.IndexOf("STATE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return line.Trim();
			}
		}
		return "(无 STATE 行)";
	}

	private static IEnumerable<string> SplitLines(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			yield break;
		}
		foreach (string raw in text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
		{
			string line = raw.TrimEnd('\r');
			if (!string.IsNullOrWhiteSpace(line))
			{
				yield return line.Trim();
			}
		}
	}

	/// <summary>LCConfigErrorInfo 反射 dump（vmmsharp 版本间字段会变，反射最稳）。</summary>
	public static string DumpLcError(LeechCore.LCConfigErrorInfo err)
	{
		try
		{
			List<string> parts = new List<string>();
			foreach (FieldInfo f in typeof(LeechCore.LCConfigErrorInfo).GetFields(BindingFlags.Public | BindingFlags.Instance))
			{
				try
				{
					object v = f.GetValue(err);
					string text = v?.ToString() ?? "null";
					if (text.Length > 0 && !(v is bool b && !b))
					{
						parts.Add(f.Name + "=" + text);
					}
				}
				catch
				{
					parts.Add(f.Name + "=<抛>");
				}
			}
			return string.Join(" | ", parts);
		}
		catch
		{
			return "";
		}
	}

	#endregion
}
