using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Vmmsharp;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// DMA（直接内存访问）读取类
/// 提供通过虚拟机进行内存读取和写入的功能，使用 VMM（Virtual Machine Monitor）技术
/// 内存读写、字符串和模块基址在 DRV.Memory。
/// </summary>
public partial class DRV
{
	/// <summary>
	/// 单例实例
	/// </summary>
	private static DRV _instance;

	/// <summary>
	/// 线程安全锁对象
	/// </summary>
	private static readonly object _lock = new object();

	/// <summary>天猫 _6B9749A3：VMware DMA 连接串固定，全局 lock 防多线程重入。</summary>
	private static readonly object _dmaTmallLock = new object();

	/// <summary>
	/// VMM 进程对象，用于内存操作
	/// </summary>
	public VmmProcess _VmmProcess;

	/// <summary>
	/// VMM 对象，用于连接虚拟机和配置参数
	/// </summary>
	private Vmm _vmm;

	/// <summary>当前 VMM 绑定的 vmware-vmx PID；restrict_backdoor=TRUE 时勿随意 Release 后重连。</summary>
	private int _dmaBoundVmxPid = -1;

	/// <summary>当前 VMM 绑定的 Hyper-V partition id（hvmm://id=N）；-1 = 当前不是 Hyper-V 通道。</summary>
	private int _hypervBoundId = -1;

	/// <summary>已绑定的 Hyper-V partition id（-1 = 未绑定）。</summary>
	public int HyperVBoundId => _hypervBoundId;

	/// <summary>最近一次 ConnectDMA 失败原因（给 UI / 日志）</summary>
	public static string LastDmaError { get; private set; } = "";

	/// <summary>
	/// 优化的内存读取器（延迟初始化）
	/// </summary>
	private OptimizedMemoryReader _optimizedReader;

	/// <summary>
	/// 获取优化的内存读取器（延迟初始化）
	/// </summary>
	private OptimizedMemoryReader OptimizedReader
	{
		get
		{
			if (_optimizedReader == null)
			{
				_optimizedReader = MemoryReaderAdapter.CreateOptimizedReader(this);
			}
			return _optimizedReader;
		}
	}

	/// <summary>
	/// 获取 DRV 单例实例（线程安全的双重检查锁定模式）
	/// </summary>
	public static DRV Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (_lock)
				{
					if (_instance == null)
					{
						_instance = new DRV();
					}
				}
			}
			return _instance;
		}
	}

	/// <summary>
	/// 私有构造函数（单例模式）
	/// </summary>
	private DRV()
	{
	}

	/// <summary>
	/// 加载 DLL 库
	/// 加载 LeechCore 和 VMM 的本地库文件
	/// </summary>
	public void LoadDll()
	{
		string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
		LeechCore.LoadNativeLibrary(baseDirectory);
		Vmm.LoadNativeLibrary(baseDirectory);
	}

	/// <summary>
	/// 连接 DMA（直接内存访问）
	/// 通过虚拟机 PID 连接到指定的虚拟机并初始化 VMM
	/// </summary>
	/// <param name="vmPID">虚拟机进程ID</param>
	/// <param name="compatibility">兼容性模式（0=兼容, 1=极致）</param>
	/// <returns>连接是否成功</returns>
	/// <summary>天猫 VirtualMachineForm._5BB54216：仅 <c>-vm -waitinitialize -device vmware://ro1,id=</c> 一路。</summary>
	public bool ConnectDmaTmall(int vmPID, int compatibility = 0)
	{
		lock (_dmaTmallLock)
		{
			if (_vmm != null && _dmaBoundVmxPid == vmPID && IsVmmSessionAlive())
			{
				ActionLog.Step("内存", "连接DMA", $"天猫模式复用 vmPID={vmPID}");
				return true;
			}
			if (_vmm != null && _dmaBoundVmxPid == vmPID && !IsVmmSessionAlive())
			{
				ReleaseDMAResources();
			}
			LastDmaError = "";
			if (!DmaNativeBootstrap.EnsureForVmPid(vmPID))
			{
				LastDmaError = "DMA 原生库不完整";
				return false;
			}
			LoadDll();
			if (!AdminUtil.IsElevated())
			{
				LastDmaError = "未以管理员运行";
				return false;
			}
			AdminUtil.TryEnableDebugPrivilege();
			RunDmaPreflight(vmPID);
			string[] args = { "-vm", "-waitinitialize", "-device", "vmware://ro1,id=" + vmPID };
			ActionLog.Step("内存", "连接DMA", "天猫 vmPID=" + vmPID + " 参数=" + string.Join(" ", args));
			if (TryCreateVmm(args, out Vmm vmm, out Exception ex, out string lc))
			{
				_vmm = vmm;
				_dmaBoundVmxPid = vmPID;
				_hypervBoundId = -1;
				SetParam(compatibility);
				LastDmaError = "";
				Log.ToMainSuccess("✅ 虚拟机连接成功（天猫单串）！");
				return true;
			}
			LastDmaError = ex?.Message ?? "Vmm=null";
			if (!string.IsNullOrWhiteSpace(lc))
			{
				LastDmaError += "\nleechcore: " + lc;
			}
			TryGetVmwareVmxPid(vmPID, out string hint);
			LastDmaError += hint ?? "";
			ActionLog.Fail("内存", "连接DMA失败", LastDmaError);
			return false;
		}
	}

	/// <summary>本进程内已对同一 vmx 建立且仍可读内存。</summary>
	public bool CanReuseVmm(int vmPID)
	{
		return vmPID > 0 && _vmm != null && _dmaBoundVmxPid == vmPID && IsVmmSessionAlive();
	}

	/// <summary>
	/// 连接DMA。
	/// </summary>
	public bool ConnectDMA(int vmPID, int compatibility)
	{
		LastDmaError = "";
		try
		{
			if (!DmaNativeBootstrap.EnsureForVmPid(vmPID))
			{
				LastDmaError = "DMA 原生库不完整：" + DmaNativeBootstrap.LastEnsureMessage
					+ "\n请重新生成 Pilot 或运行 脚本\\sync_pilot_dma_native.ps1";
				ActionLog.Fail("内存", "连接DMA失败", LastDmaError);
				Log.ToVMError("❌ " + LastDmaError);
				return false;
			}
			LoadDll();
			bool elevated = AdminUtil.IsElevated();
			ActionLog.Step("内存", "DMA完整性", elevated ? "管理员(High)" : "非管理员 — 常会 VMM INIT FAILED");
			if (!elevated)
			{
				LastDmaError = "未以管理员运行（需 UAC 提权后才能读 vmware-vmx；从 VS 调试请右键 Pilot.exe「以管理员身份运行」）";
				ActionLog.Fail("内存", "连接DMA失败", LastDmaError);
				Log.ToVMError("❌ " + LastDmaError);
				return false;
			}
			AdminUtil.TryEnableDebugPrivilege();
			if (!TryGetVmwareVmxPid(vmPID, out string vmHint))
			{
				LastDmaError = $"PID {vmPID} 不是正在运行的 vmware-vmx（VM 可能已重启，请刷新列表）";
				ActionLog.Fail("内存", "连接DMA失败", LastDmaError);
				Log.ToVMError("❌ " + LastDmaError);
				return false;
			}
			if (_vmm != null && _dmaBoundVmxPid == vmPID)
			{
				if (IsVmmSessionAlive())
				{
					ActionLog.Step("内存", "连接DMA", $"复用已有VMM vmPID={vmPID}");
					return true;
				}
				ActionLog.Step("内存", "连接DMA", "已有 VMM 会话已失效（宿主机休眠/隔日），释放后重连");
				ReleaseDMAResources();
			}
			bool restrictBackdoor = IsRestrictBackdoorForPid(vmPID);
			if (_dmaBoundVmxPid >= 0 && _dmaBoundVmxPid != vmPID)
			{
				ReleaseDMAResources();
			}
			else if (_vmm == null)
			{
				ReleaseDMAResources();
			}
			RunDmaPreflight(vmPID);
			string devRo1 = "vmware://ro1,id=" + vmPID;
			string devRoEq = "vmware://ro=1,id=" + vmPID;
			string[][] fullTries = new[]
			{
				new[] { "-waitinitialize", "-vm", "-device", devRo1 },
				new[] { "-waitinitialize", "-device", devRo1 },
				new[] { "-vm", "-device", devRo1 },
				new[] { "-device", devRo1 },
				new[] { "-waitinitialize", "-vm", "-device", devRoEq },
				new[] { "-vm", "-device", devRoEq },
				new[] { "-device", devRoEq },
				new[] { "-vm", "-device", "vmware://id=" + vmPID },
				new[] { "-device", "vmware://id=" + vmPID },
				new[] { "-device", "vmware" }
			};
			// restrict_backdoor 只影响"哪一路先试"，不再截断尝试列表：
			// 实测 TRUE 状态下 vmware://ro1 同样能建立会话，之前的"仅两路"会把可连的情况误判成失败。
			string[][] tries = fullTries;
			if (restrictBackdoor)
			{
				ActionLog.Step("内存", "连接DMA", "restrict_backdoor=TRUE：按 ro1→ro=1→id→裸 vmware 顺序全量尝试（不依赖来宾是否开游戏）");
			}
			Exception lastEx = null;
			string lastLc = "";
			foreach (string[] args in tries)
			{
				ActionLog.Step("内存", "连接DMA", $"vmPID={vmPID} 兼容性={compatibility} 参数={string.Join(" ", args)}");
				if (!TryCreateVmm(args, out Vmm vmm, out Exception ex, out string lcDump))
				{
					lastEx = ex;
					lastLc = lcDump;
					LastDmaError = ex?.Message ?? "Vmm=null";
					try
					{
						vmm?.Dispose();
					}
					catch
					{
					}
					continue;
				}
				_vmm = vmm;
				_dmaBoundVmxPid = vmPID;
				_hypervBoundId = -1;
				SetParam(compatibility);
				LastDmaError = "";
				Log.ToMainSuccess("✅ 虚拟机连接成功！");
				return true;
			}
			string tail = vmHint ?? "";
			if (lastEx != null)
			{
				LastDmaError = lastEx.Message + tail;
				if (!string.IsNullOrWhiteSpace(lastLc))
				{
					LastDmaError += "\nleechcore: " + lastLc;
				}
				ActionLog.Fail("内存", "连接DMA失败", $"vmPID={vmPID} 异常={LastDmaError}");
				Log.ToVMError("❌ 虚拟机连接失败: " + LastDmaError);
			}
			return false;
		}
		catch (Exception ex)
		{
			LastDmaError = ex.Message;
			ActionLog.Fail("内存", "连接DMA失败", $"vmPID={vmPID} 异常={ex.Message}");
			Log.ToVMError("❌ 虚拟机连接失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 尝试创建虚拟机m。
	/// </summary>
	/// <param name="args">连接参数。</param>
	private static bool TryCreateVmm(string[] args, out Vmm vmm, out Exception error, out string lcConfigDump)
	{
		vmm = null;
		error = null;
		lcConfigDump = "";
		LeechCore.LCConfigErrorInfo err = default;
		try
		{
			vmm = new Vmm(out err, args);
		}
		catch (Exception ex)
		{
			error = ex;
			lcConfigDump = DumpLcError(err);
			return false;
		}
		if (vmm == null)
		{
			error = new InvalidOperationException("Vmm 构造返回 null");
			lcConfigDump = DumpLcError(err);
			return false;
		}
		lcConfigDump = DumpLcError(err);
		return true;
	}

	/// <summary>
	/// 转储Lc错误。
	/// </summary>
	private static string DumpLcError(LeechCore.LCConfigErrorInfo err)
	{
		try
		{
			FieldInfo[] fs = typeof(LeechCore.LCConfigErrorInfo).GetFields(BindingFlags.Public | BindingFlags.Instance);
			return string.Join(" | ", fs.Select(f =>
			{
				try
				{
					return f.Name + "=" + (f.GetValue(err)?.ToString() ?? "null");
				}
				catch
				{
					return f.Name + "=<抛>";
				}
			}));
		}
		catch
		{
			return "-";
		}
	}

	/// <summary>
	/// 是否RestrictBackdoor用于进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private static bool IsRestrictBackdoorForPid(int pid)
	{
		try
		{
			foreach (VirtualMachine vm in VMware.GetAllVMInfo())
			{
				if (vm.PID == pid)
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
	/// 尝试获取虚拟机ware虚拟机x进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	private static bool TryGetVmwareVmxPid(int pid, out string hint)
	{
		hint = "";
		try
		{
			foreach (Process p in Process.GetProcessesByName("vmware-vmx"))
			{
				if (p.Id != pid)
				{
					continue;
				}
				foreach (VirtualMachine vm in VMware.GetAllVMInfo())
				{
					if (vm.PID != pid)
					{
						continue;
					}
					if (!vm.UseNamedFile)
					{
						hint = "\n\nvmx mainMem.useNamedFile≠TRUE，DMA 会失败。";
					}
					else if (vm.RestrictBackdoor)
					{
						hint += "\n\nrestrict_backdoor=TRUE（为进游戏保留）：来宾先开DNF；Pilot每开VM只连一次；勿重复点连接；失败请重启虚拟机（不要改vmx）。";
					}
					if (vm.Tpm || vm.SecureBoot)
					{
						hint += "\n\n该 VM 启用了 TPM/Secure Boot，LeechCore VMware 设备通常无法连接，请在 VMware 设置中关闭后关机再开。";
					}
					return true;
				}
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	/// <summary>
	/// 内存Basic信息rmation。一组放在一起传递的数据。
	/// </summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct MemoryBasicInformation
	{
		/// <summary>
		/// 基址基址。
		/// </summary>
		public UIntPtr BaseAddress;
		/// <summary>
		/// 全部ocation基址。
		/// </summary>
		public UIntPtr AllocationBase;
		/// <summary>
		/// 全部ocationProtect。
		/// </summary>
		public uint AllocationProtect;
		/// <summary>
		/// 区域Size。
		/// </summary>
		public UIntPtr RegionSize;
		/// <summary>
		/// 状态。
		/// </summary>
		public uint State;
		/// <summary>
		/// Protect。
		/// </summary>
		public uint Protect;
		/// <summary>
		/// 类型。
		/// </summary>
		public uint Type;
	}

	/// <summary>
	/// 打开进程。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

	/// <summary>
	/// 关闭处理。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr h);

	/// <summary>
	/// 虚拟查询Ex。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern int VirtualQueryEx(IntPtr proc, UIntPtr addr, out MemoryBasicInformation bi, uint len);

	/// <summary>供自检：返回 VirtualQueryEx 可见的 MEM_COMMIT 段数。</summary>
	public static int RunDmaPreflight(int pid)
	{
		IntPtr h = OpenProcess(0x0410u, false, pid);
		if (h == IntPtr.Zero)
		{
			int err = Marshal.GetLastWin32Error();
			ActionLog.Fail("内存", "DMA预检", $"OpenProcess vmx err={err}" + (err == 5 ? "（管理员/权限）" : ""));
			return 0;
		}
		try
		{
			ulong va = 0;
			int regions = 0;
			for (int i = 0; i < 4096 && va < 0x00007FFFFFFFFFFFUL; i++)
			{
				if (VirtualQueryEx(h, new UIntPtr(va), out MemoryBasicInformation bi, (uint)Marshal.SizeOf<MemoryBasicInformation>()) == 0)
				{
					break;
				}
				ulong size = bi.RegionSize.ToUInt64();
				if (size == 0)
				{
					break;
				}
				ulong next = va + size;
				if (next <= va)
				{
					break;
				}
				if (bi.State == 0x1000)
				{
					regions++;
				}
				va = next;
			}
			ActionLog.Step("内存", "DMA预检", $"VirtualQueryEx MEM_COMMIT 段数={regions}");
			if (regions == 0)
			{
				LastDmaError = "vmx 内存不可查询（段数=0），常见：TPM/加密 VM、VMware 版本与 vmm.dll 不匹配";
				Log.ToVMError("⚠ " + LastDmaError);
			}
			return regions;
		}
		finally
		{
			CloseHandle(h);
		}
	}

	/// <summary>
	/// 通过 Hyper-V 虚拟机序号连接（HVMM 设备）
	/// 对应 WeChat6.16 的 hvmm 连接路径：-device hvmm://id=(序号-1)
	/// <para>完整前置条件照样本 VmmMemoryBackend 落实为四步：原生文件齐全 → 管理员 → hvmm 服务 RUNNING → VMM 初始化。</para>
	/// </summary>
	/// <param name="vmIndex">虚拟机序号（HyperVForm 列表里的 1 基序号，按 OnTimeInMilliseconds 倒序）</param>
	/// <param name="compatibility">兼容性模式（0=兼容, 1=极致）</param>
	/// <returns>连接是否成功</returns>
	public bool ConnectHyperV(int vmIndex, int compatibility = 0)
	{
		if (vmIndex <= 0)
		{
			LastDmaError = "虚拟机序号非法：" + vmIndex + "（列表从 1 开始）";
			Log.ToVMError("⚠ " + LastDmaError);
			return false;
		}
		int hvmmId = Math.Max(0, vmIndex - 1);
		lock (_dmaTmallLock)
		{
			// 已绑定同一台 Hyper-V 且会话仍活：直接复用，避免重启驱动/重复初始化。
			if (_vmm != null && _hypervBoundId == hvmmId && IsVmmSessionAlive())
			{
				ActionLog.Step("内存", "连接Hyper-V", $"复用现有会话 hvmmId={hvmmId}");
				SetParam(compatibility);
				Log.ToMainSuccess("✅ Hyper-V 连接复用（partition " + hvmmId + "）");
				return true;
			}
			if (_vmm != null)
			{
				ReleaseDMAResources();
			}

			ActionLog.Step("内存", "连接Hyper-V", $"vmIndex={vmIndex} hvmmId={hvmmId} 兼容性={compatibility}");

			// 1) 原生文件（缺就从未 Bundle 补齐）
			if (!HvmmHyperV.EnsurePluginFiles(out string fileDetail))
			{
				LastDmaError = fileDetail;
				Log.ToMainError("❌ Hyper-V 插件文件不完整: " + fileDetail);
				return false;
			}
			LoadDll();

			// 2) 管理员 + SeDebugPrivilege
			if (!HvmmHyperV.EnsureElevated(out string adminDetail))
			{
				LastDmaError = adminDetail;
				Log.ToMainError("❌ " + adminDetail);
				return false;
			}

			// 3) hvmm 驱动服务 RUNNING（sc query/create/start）
			if (!HvmmHyperV.EnsureDriverRunning(out string drvDetail))
			{
				LastDmaError = drvDetail;
				Log.ToMainError("❌ hvmm 驱动未就绪: " + drvDetail);
				foreach (string line in HvmmHyperV.PreflightReport(hvmmId))
				{
					Log.ToVMError(line);
				}
				return false;
			}

			// 4) VMM 初始化（含 leechcore 错误取证）
			if (!HvmmHyperV.TryConnect(hvmmId, out Vmm vmm, out string connError))
			{
				LastDmaError = "HVMM 初始化失败（partition " + hvmmId + "）：" + connError;
				Log.ToMainError("❌ Hyper-V 连接失败: " + LastDmaError);
				foreach (string line in HvmmHyperV.PreflightReport(hvmmId))
				{
					Log.ToVMError(line);
				}
				return false;
			}

			_vmm = vmm;
			_hypervBoundId = hvmmId;
			_dmaBoundVmxPid = -1;
			ActionLog.Step("内存", "连接Hyper-V", $"成功 partition={hvmmId} 服务={HvmmHyperV.ServiceState}");
			SetParam(compatibility);
			Log.ToMainSuccess("✅ Hyper-V 连接成功（partition " + hvmmId + "）");
			return true;
		}
	}

	/// <summary>
	/// 通过远程主机 IP 连接（PCILeech RPC 服务）
	/// 对应 WeChat6.16 的远程内存访问：-device pmem -remote rpc://insecure:IP
	/// 目标机需先运行 MemProcFS / LeechAgent 的 RPC 服务。
	/// </summary>
	/// <param name="host">目标主机 IP</param>
	/// <param name="compatibility">兼容性模式（0=兼容, 1=极致）</param>
	/// <returns>连接是否成功</returns>
	public bool ConnectRemote(string host, int compatibility = 0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(host))
			{
				LastDmaError = "远程主机地址为空";
				Log.ToMainError("❌ " + LastDmaError);
				return false;
			}
			LoadDll();
			string[] args = new string[5]
			{
				"-waitinitialize",
				"-device",
				"pmem",
				"-remote",
				"rpc://insecure:" + host
			};
			ActionLog.Step("内存", "连接远程主机", $"host={host} 兼容性={compatibility}");
			if (_vmm != null)
			{
				ReleaseDMAResources();
			}
			if (!TryCreateVmm(args, out Vmm vmm, out Exception ex, out string lc))
			{
				LastDmaError = (ex?.Message ?? "Vmm=null") + (string.IsNullOrWhiteSpace(lc) ? "" : "\nleechcore: " + lc);
				ActionLog.Fail("内存", "连接远程主机失败", LastDmaError);
				Log.ToMainError("❌ 远程主机连接失败: " + LastDmaError);
				return false;
			}
			_vmm = vmm;
			_dmaBoundVmxPid = -1;
			_hypervBoundId = -1;
			SetParam(compatibility);
			LastDmaError = "";
			Log.ToMainSuccess("✅ 远程主机连接成功！");
			return true;
		}
		catch (Exception ex)
		{
			ActionLog.Fail("内存", "连接远程主机失败", $"host={host} 异常={ex.Message}");
			Log.ToMainError("❌ 远程主机连接失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>
	/// 设置 VMM 参数
	/// 根据兼容性模式设置不同的 VMM 配置参数（极致模式需要特殊配置）
	/// </summary>
	/// <param name="compatibility">兼容性模式（0=兼容, 1=极致）</param>
	public void SetParam(int compatibility = 0)
	{
		if (compatibility == 1)
		{
			try
			{
				// 极致模式下的特殊配置参数
				// 这些是 VMM 的内部配置标志，用于优化内存读取性能和稳定性
				// 具体配置项含义需要参考 VMM 文档，这里使用经验值进行优化配置
				_vmm.SetConfig(2305843013508661248uL, 1uL); // VMM 配置标志 1
				_vmm.SetConfig(2305843017803628544uL, 1uL); // VMM 配置标志 2
				_vmm.SetConfig(2305843065048268800uL, 1uL); // VMM 配置标志 3
				_vmm.SetConfig(2306405954872147968uL, 1uL); // VMM 配置标志 4
				_vmm.SetConfig(2305843022098595840uL, 1uL); // VMM 配置标志 5
				_vmm.SetConfig(2306128882236915712uL, 1uL); // VMM 配置标志 6
				_vmm.SetConfig(4611686022722355200uL, 0uL); // VMM 配置标志 7（禁用）
				_vmm.SetConfig(4611686027017322496uL, 0uL); // VMM 配置标志 8（禁用）
				_vmm.SetConfig(4611686031312289792uL, 0uL); // VMM 配置标志 9（禁用）
				_vmm.SetConfig(4611686035607257088uL, 0uL); // VMM 配置标志 10（禁用）
				_vmm.SetConfig(2305843030688530432uL, 1uL); // VMM 配置标志 11
				_vmm.SetConfig(2305843034983497728uL, 1uL); // VMM 配置标志 12
			}
			catch
			{
			}
		}
	}

	/// <summary>
	/// 设置目标进程
	/// 通过进程名称获取目标游戏进程的 VmmProcess 对象
	/// </summary>
	/// <param name="ProcessName">进程名称（如 "DNF.exe"）</param>
	/// <returns>是否成功获取进程</returns>
	/// <summary>是否已成功绑定访客机内的游戏进程（QuickTableCheck / 读内存前应先为 true）</summary>
	public bool IsGameProcessAttached => _VmmProcess != null;

	/// <summary>在已 ConnectDMA 的前提下绑定游戏进程；已绑定同名进程时直接返回 true。</summary>
	public bool EnsureGameProcess(string processName = "DNF.exe")
	{
		if (_VmmProcess != null)
		{
			return true;
		}
		if (_vmm == null)
		{
			return false;
		}
		return SetProcess(processName);
	}

	/// <summary>
	/// 静默补绑目标进程：访客里的游戏可能在 Pilot 连上之后才启动，主循环用它定时重试。
	/// 与 <see cref="EnsureGameProcess"/> 的区别是不打任何失败日志，避免每 5 秒刷一条错误。
	/// </summary>
	/// <param name="processName">进程名称（如 "DNF.exe"）。</param>
	/// <returns>已绑定返回 true；VMM 未连或进程仍不存在返回 false。</returns>
	public bool TryAttachGameProcess(string processName = "DNF.exe")
	{
		if (_VmmProcess != null)
		{
			return true;
		}
		if (_vmm == null)
		{
			return false;
		}
		try
		{
			_VmmProcess = _vmm.Process(processName);
			return _VmmProcess != null;
		}
		catch
		{
			_VmmProcess = null;
			return false;
		}
	}

	/// <summary>
	/// 设置进程。
	/// </summary>
	public bool SetProcess(string ProcessName)
	{
		try
		{
			if (_vmm == null)
			{
				ActionLog.Fail("内存", "设置目标进程失败", "VMM 未连接");
				return false;
			}
			ActionLog.Step("内存", "设置目标进程", ProcessName);
			_VmmProcess = _vmm.Process(ProcessName);
			if (_VmmProcess == null)
			{
				ActionLog.Fail("内存", "设置目标进程失败", ProcessName + " 未找到");
				Log.ToMainWarning("⚠️ 未找到 " + ProcessName + "：游戏可能还没启动。键鼠已可用的前提下，游戏启动后会自动补绑。");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.ToMainError("❌ 获取进程失败: " + ex.Message);
			return false;
		}
	}

	/// <summary>宿主机休眠/隔日后 VMM 可能已失效，勿盲目复用。</summary>
	private bool IsVmmSessionAlive()
	{
		if (_vmm == null)
		{
			return false;
		}
		// Hyper-V 通道没有 vmware-vmx 进程可探活，只靠一次真实 MemRead 判定会话是否仍有效。
		if (_hypervBoundId < 0)
		{
			if (_dmaBoundVmxPid < 0)
			{
				return false;
			}
			try
			{
				using Process p = Process.GetProcessById(_dmaBoundVmxPid);
				if (p.HasExited)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}
		}
		if (_VmmProcess != null)
		{
			try
			{
				_VmmProcess.MemRead(0x1000UL, 1, 0);
				return true;
			}
			catch
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// 释放 DMA 资源
	/// 清理 VMM 进程和连接，释放所有相关资源
	/// </summary>
	public void ReleaseDMA()
	{
		try
		{
			ActionLog.Step("内存", "释放DMA");
			ReleaseDMAResources();
			Log.ToMainSuccess("✅ DMA资源释放完成");
		}
		catch (Exception ex)
		{
			Log.ToMainError("❌ 释放DMA时发生错误: " + ex.Message);
		}
	}

	/// <summary>
	/// 释放 DMA 资源的内部实现
	/// 关闭 VMM 进程、释放 VMM 对象并执行垃圾回收
	/// </summary>
	private void ReleaseDMAResources()
	{
		// 清理 VMM 进程对象引用
		if (_VmmProcess != null)
		{
			try
			{
				_VmmProcess = null;
				Log.ToMainError("进程对象引用已清理");
			}
			catch (Exception ex)
			{
				Log.ToMainSuccess("清理进程对象引用时出错: " + ex.Message);
				_VmmProcess = null; // 确保即使出错也清理引用
			}
		}
		// 清理 VMM 对象，先关闭连接再释放资源
		if (_vmm != null)
		{
			try
			{
				_vmm.Close(); // 关闭 VMM 连接
				_vmm.Dispose(); // 释放 VMM 资源
			}
			catch (Exception ex2)
			{
				Log.ToMainError("释放VMM对象时出错: " + ex2.Message);
				try
				{
					// 尝试备用释放方式
					_vmm?.Dispose();
				}
				catch (Exception ex3)
				{
					Log.ToMainError("备用Dispose也失败: " + ex3.Message);
				}
			}
			finally
			{
				_vmm = null; // 确保引用被清理
				_dmaBoundVmxPid = -1;
				_hypervBoundId = -1;
			}
		}
		// _vmm 本就为空时也要复位通道标记，否则下一次连接会误判为 Hyper-V 已绑定。
		_dmaBoundVmxPid = -1;
		_hypervBoundId = -1;
		// 强制垃圾回收，确保资源被及时释放
		try
		{
			GC.Collect(); // 第一次回收
			GC.WaitForPendingFinalizers(); // 等待终结器执行
			GC.Collect(); // 第二次回收（清理被终结器释放的对象）
		}
		catch (Exception ex4)
		{
			Log.ToMainError("垃圾回收时出错: " + ex4.Message);
		}
	}

	/// <summary>
	/// 释放资源（实现 IDisposable 接口）
	/// </summary>
	public void Dispose()
	{
		try
		{
			ReleaseDMA();
		}
		finally
		{
			GC.Collect();
		}
	}
}
