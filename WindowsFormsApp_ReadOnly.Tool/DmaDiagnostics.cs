using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>DMA 连接失败时一次性产出可读的根因报告（避免反复踩旧 DLL/权限/vmx）。</summary>
public static class DmaDiagnostics
{
	/// <summary>
	/// 运行探测。
	/// </summary>
	/// <param name="vmPid">vmware-vmx 进程号。</param>
	public static string RunProbe(int vmPid, bool attemptConnect, out bool connectOk)
	{
		connectOk = false;
		var sb = new StringBuilder();
		sb.AppendLine("=== Pilot DMA 诊断 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
		sb.AppendLine("exe=" + Application.ExecutablePath);
		sb.AppendLine("cwd=" + AppDomain.CurrentDomain.BaseDirectory);
		sb.AppendLine("elevated=" + AdminUtil.IsElevated());
		AdminUtil.TryEnableDebugPrivilege();
		sb.AppendLine();
		sb.Append(DmaNativeBootstrap.DescribeNativeFiles());
		bool nativeOk = DmaNativeBootstrap.EnsureForVmPid(vmPid);
		sb.AppendLine("nativeOk=" + nativeOk);
		if (!string.IsNullOrWhiteSpace(DmaNativeBootstrap.LastEnsureMessage))
		{
			sb.AppendLine("nativeMsg=" + DmaNativeBootstrap.LastEnsureMessage);
		}
		sb.AppendLine();
		foreach (VirtualMachine vm in VMware.GetAllVMInfo())
		{
			sb.AppendLine($"VM name={vm.VMName} pid={vm.PID} namedFile={vm.UseNamedFile} restrict_backdoor={vm.RestrictBackdoor} tpm={vm.Tpm} secureBoot={vm.SecureBoot}");
			if (!string.IsNullOrEmpty(vm.VMXPath))
			{
				sb.AppendLine("  vmx=" + vm.VMXPath);
			}
		}
		if (vmPid <= 0)
		{
			foreach (Process p in Process.GetProcessesByName("vmware-vmx"))
			{
				vmPid = p.Id;
				break;
			}
		}
		sb.AppendLine();
		sb.AppendLine("targetPid=" + vmPid);
		if (vmPid <= 0)
		{
			sb.AppendLine("无运行中的 vmware-vmx");
			WriteReport(sb.ToString());
			return sb.ToString();
		}
		if (attemptConnect)
		{
			if (DRV.Instance.CanReuseVmm(vmPid))
			{
				sb.AppendLine("bundle=" + DmaNativeBootstrap.ActiveBundle);
				sb.AppendLine("ConnectDMA=reuse(会话已存在)");
				connectOk = true;
			}
			else
			{
				DRV.Instance.ReleaseDMA();
				sb.AppendLine("bundle=" + DmaNativeBootstrap.ActiveBundle);
				connectOk = DRV.Instance.ConnectDMA(vmPid, 0);
				sb.AppendLine("ConnectDMA=" + connectOk);
				sb.AppendLine("LastDmaError=" + DRV.LastDmaError);
				if (connectOk)
				{
					DRV.Instance.ReleaseDMA();
				}
			}
		}
		sb.AppendLine();
		sb.AppendLine("建议:");
		if (!AdminUtil.IsElevated())
		{
			sb.AppendLine("· 必须以管理员运行（右键 exe）");
		}
		if (!nativeOk)
		{
			sb.AppendLine("· restrict_backdoor VM 需 pilot-tm：脚本\\sync_pilot_dma_native.ps1 -Bundle pilot-tm");
		}
		sb.AppendLine("· restrict_backdoor + pilot-tm：关程序后可再次连接；失败时刷新 PID、确认来宾已开 DNF");
		sb.AppendLine("· mainMem.useNamedFile 须为 TRUE");
		sb.AppendLine("· 关掉多余实例避免 vmm.dll 被占用");
		string text = sb.ToString();
		WriteReport(text);
		return text;
	}

	static void WriteReport(string text)
	{
		try
		{
			string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, "dma_last_probe.txt");
			File.WriteAllText(path, text, Encoding.UTF8);
			ActionLog.Step("内存", "DMA诊断", "已写入 " + path);
		}
		catch
		{
		}
	}
}