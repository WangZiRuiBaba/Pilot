using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 重启/隔日后 vmware-vmx PID 会变：按显示名优先解析，连接前释放陈旧 VMM。
/// </summary>
public static class VmPreference
{
	const string LastVmNameKey = "LastVmName";

	/// <summary>连接前释放陈旧 VMM；restrict_backdoor 且当前 PID 会话仍有效时勿释放（避免浪费唯一次配额）。</summary>
	public static void PrepareConnectionSession(int targetVmPid = 0)
	{
		try
		{
			if (targetVmPid > 0 && DRV.Instance.CanReuseVmm(targetVmPid))
			{
				ActionLog.Step("内存", "连接准备", $"复用当前 VMM vmPID={targetVmPid}，不 Release");
				return;
			}
			DRV.Instance.ReleaseDMA();
		}
		catch
		{
		}
	}

	/// <summary>
	/// Remember虚拟机。
	/// </summary>
	public static void RememberVm(VirtualMachine vm)
	{
		if (vm == null || string.IsNullOrWhiteSpace(vm.VMName))
		{
			return;
		}
		try
		{
			AppConfig.Instance.WriteValue(LastVmNameKey, vm.VMName.Trim());
		}
		catch
		{
		}
	}

	/// <summary>枚举当前 VM 后按 显示名 → AppConfig → dump_state → 陈旧 PID 顺序选定。</summary>
	public static bool TryResolvePreferredVm(int preferPid, string preferDisplayName, out VirtualMachine vm)
	{
		vm = null;
		List<VirtualMachine> list;
		try
		{
			list = VMware.GetAllVMInfo();
		}
		catch
		{
			return false;
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}

		if (string.IsNullOrWhiteSpace(preferDisplayName))
		{
			preferDisplayName = AppConfig.Instance.ReadValue(LastVmNameKey, "");
		}
		if (string.IsNullOrWhiteSpace(preferDisplayName))
		{
			preferDisplayName = TryReadDumpStateDisplayName();
		}

		if (!string.IsNullOrWhiteSpace(preferDisplayName))
		{
			vm = list.FirstOrDefault(v =>
				string.Equals(v.VMName, preferDisplayName, StringComparison.OrdinalIgnoreCase));
			if (vm == null)
			{
				vm = list.FirstOrDefault(v =>
					v.VMName != null && v.VMName.IndexOf(preferDisplayName, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			if (vm != null)
			{
				return true;
			}
		}

		if (preferPid > 0)
		{
			vm = list.FirstOrDefault(v => v.PID == preferPid);
			if (vm != null)
			{
				return true;
			}
		}

		vm = list.Where(v => v.IsRunning).OrderByDescending(v => v.PID).FirstOrDefault()
			?? list.OrderByDescending(v => v.PID).FirstOrDefault();
		return vm != null;
	}

	/// <summary>
	/// 焦点列表View。
	/// </summary>
	public static void FocusListView(ListView listView, IReadOnlyList<VirtualMachine> vms)
	{
		if (listView == null || vms == null || vms.Count == 0)
		{
			return;
		}
		if (!TryResolvePreferredVm(0, null, out VirtualMachine pick) || pick == null)
		{
			return;
		}
		for (int i = 0; i < listView.Items.Count; i++)
		{
			if (listView.Items[i].Tag is VirtualMachine vm &&
			    (vm.PID == pick.PID || string.Equals(vm.VMName, pick.VMName, StringComparison.OrdinalIgnoreCase)))
			{
				listView.Items[i].Selected = true;
				listView.Items[i].Focused = true;
				listView.EnsureVisible(i);
				break;
			}
		}
	}

	static string TryReadDumpStateDisplayName()
	{
		string path = TryFindDumpStatePath();
		if (path == null || !File.Exists(path))
		{
			return "";
		}
		try
		{
			string t = File.ReadAllText(path);
			Match m = Regex.Match(t, "\"vmDisplayName\"\\s*:\\s*\"([^\"]*)\"");
			return m.Success ? m.Groups[1].Value.Trim() : "";
		}
		catch
		{
			return "";
		}
	}

	static string TryFindDumpStatePath()
	{
		try
		{
			DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
			for (int i = 0; i < 8 && dir != null; i++)
			{
				string candidate = Path.Combine(dir.FullName, "产物", "dump_state.json");
				if (File.Exists(candidate))
				{
					return candidate;
				}
				dir = dir.Parent;
			}
		}
		catch
		{
		}
		return null;
	}
}