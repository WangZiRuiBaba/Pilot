using System;
using System.IO;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 保证输出目录 vmm/leechcore 与选定 bundle 一致。
/// restrict_backdoor=TRUE 的防检测 VM 须用天猫同款 native（pilot-tm），开源 5.19.3 会 VMM INIT FAILED。
/// </summary>
public static class DmaNativeBootstrap
{
	/// <summary>
	/// 打开SourceBundle。
	/// </summary>
	public const string OpenSourceBundle = "5.19.3";
	/// <summary>
	/// RestrictBackdoorBundle。
	/// </summary>
	public const string RestrictBackdoorBundle = "pilot-tm";

	static readonly string[] NativeFiles = { "vmm.dll", "leechcore.dll", "leechcore_driver.dll" };

	/// <summary>
	/// 活动Bundle。
	/// </summary>
	public static string ActiveBundle { get; private set; } = OpenSourceBundle;

	/// <summary>
	/// 上次确保消息。
	/// </summary>
	public static string LastEnsureMessage { get; private set; } = "";

	/// <summary>兼容旧引用。</summary>
	public const string BundleVersion = OpenSourceBundle;

	/// <returns>是否三件套齐全且可用</returns>
	public static bool Ensure()
	{
		string prefer = AppConfig.Instance.ReadValue("DmaNativeBundle", "");
		if (!string.IsNullOrWhiteSpace(prefer))
		{
			return EnsureBundle(prefer.Trim());
		}
		return EnsureBundle(OpenSourceBundle);
	}

	/// <summary>按 vmx 是否为 restrict_backdoor 自动选 pilot-tm 或 5.19.3。</summary>
	public static bool EnsureForVmPid(int vmPid)
	{
		bool rb = vmPid > 0 && IsRestrictBackdoorPid(vmPid);
		if (rb)
		{
			ActionLog.Step("内存", "DMA原生库", "restrict_backdoor=TRUE → bundle=pilot-tm（天猫同款）");
			return EnsureBundle(RestrictBackdoorBundle);
		}
		string cfg = AppConfig.Instance.ReadValue("DmaNativeBundle", "");
		return EnsureBundle(string.IsNullOrWhiteSpace(cfg) ? OpenSourceBundle : cfg.Trim());
	}

	static bool IsRestrictBackdoorPid(int vmPid)
	{
		try
		{
			foreach (VirtualMachine vm in VMware.GetAllVMInfo())
			{
				if (vm.PID == vmPid)
				{
					return vm.RestrictBackdoor;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	/// <summary>
	/// 确保Bundle。
	/// </summary>
	public static bool EnsureBundle(string bundle)
	{
		LastEnsureMessage = "";
		if (string.IsNullOrWhiteSpace(bundle))
		{
			bundle = OpenSourceBundle;
		}
		ActiveBundle = bundle;
		string baseDir = AppDomain.CurrentDomain.BaseDirectory;
		string source = FindNativeSourceDir(bundle);
		if (source == null)
		{
			LastEnsureMessage = "未找到仓库内 native\\" + (bundle.StartsWith("memprocfs-", StringComparison.OrdinalIgnoreCase) ? bundle : bundle.StartsWith("pilot", StringComparison.OrdinalIgnoreCase) ? bundle : "memprocfs-" + bundle);
			ActionLog.Fail("内存", "DMA原生库", LastEnsureMessage);
			return VerifyPresent(baseDir);
		}
		int copied = 0;
		foreach (string name in NativeFiles)
		{
			string src = Path.Combine(source, name);
			string dst = Path.Combine(baseDir, name);
			if (!File.Exists(src))
			{
				LastEnsureMessage += "缺少源文件 " + src + "; ";
				continue;
			}
			if (ShouldCopy(src, dst))
			{
				try
				{
					File.Copy(src, dst, true);
					copied++;
				}
				catch (Exception ex)
				{
					LastEnsureMessage += name + "复制失败:" + ex.Message + "; ";
					ActionLog.Fail("内存", "DMA原生库", name + " " + ex.Message);
				}
			}
		}
		if (copied > 0)
		{
			ActionLog.Step("内存", "DMA原生库", $"bundle={bundle} 已从 {source} 同步 {copied} 个文件");
		}
		bool ok = VerifyPresent(baseDir);
		if (!ok)
		{
			LastEnsureMessage += "输出目录缺少 vmm/leechcore 三件套";
		}
		return ok;
	}

	static bool ShouldCopy(string src, string dst)
	{
		if (!File.Exists(dst))
		{
			return true;
		}
		var si = new FileInfo(src);
		var di = new FileInfo(dst);
		if (si.Length != di.Length)
		{
			return true;
		}
		return si.LastWriteTimeUtc > di.LastWriteTimeUtc.AddSeconds(2);
	}

	static bool VerifyPresent(string baseDir)
	{
		foreach (string name in NativeFiles)
		{
			if (!File.Exists(Path.Combine(baseDir, name)))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 查找原生Source目录。
	/// </summary>
	public static string FindNativeSourceDir()
	{
		return FindNativeSourceDir(ActiveBundle);
	}

	/// <summary>
	/// 查找原生Source目录。
	/// </summary>
	public static string FindNativeSourceDir(string bundle)
	{
		string folder = bundle;
		if (bundle == OpenSourceBundle || bundle == "memprocfs-" + OpenSourceBundle)
		{
			folder = "memprocfs-" + OpenSourceBundle;
		}
		string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		for (int i = 0; i < 10 && !string.IsNullOrEmpty(dir); i++)
		{
			string candidate = Path.Combine(dir, "基址工具", "DxfBaseFinder", "native", folder);
			if (File.Exists(Path.Combine(candidate, "vmm.dll")))
			{
				return candidate;
			}
			candidate = Path.Combine(dir, "DxfBaseFinder", "native", folder);
			if (File.Exists(Path.Combine(candidate, "vmm.dll")))
			{
				return candidate;
			}
			dir = Path.GetDirectoryName(dir);
		}
		string fixedPath = Path.Combine(@"E:\WorkflowGame\DXF\基址工具\DxfBaseFinder\native", folder);
		if (File.Exists(Path.Combine(fixedPath, "vmm.dll")))
		{
			return fixedPath;
		}
		return null;
	}

	/// <summary>
	/// Describe原生文件s。
	/// </summary>
	public static string DescribeNativeFiles()
	{
		string baseDir = AppDomain.CurrentDomain.BaseDirectory;
		var sb = new System.Text.StringBuilder();
		foreach (string name in NativeFiles)
		{
			string p = Path.Combine(baseDir, name);
			if (File.Exists(p))
			{
				var f = new FileInfo(p);
				sb.Append(name).Append(' ').Append(f.Length).Append('B').Append(' ').Append(f.LastWriteTime.ToString("yyyy-MM-dd HH:mm")).AppendLine();
			}
			else
			{
				sb.Append(name).Append(" (缺失)").AppendLine();
			}
		}
		sb.Append("bundle=").AppendLine(ActiveBundle);
		string src = FindNativeSourceDir(ActiveBundle) ?? "(未找到源)";
		sb.Append("source=").AppendLine(src);
		return sb.ToString();
	}
}