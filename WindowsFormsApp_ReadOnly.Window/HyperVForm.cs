// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _7696B3B6)
// 语义化窗体: HyperVForm —— Hyper-V 虚拟机连接（DMA + 键鼠）
// 控件数: 14   窗口: 400 x 400   标题栏: 50
//
// 混淆名 → 语义名（全部经 IL / 控件 Name 字符串交叉验证）：
//     _7696B3B6   -> HyperVForm              B99394AF   -> InitializeComponent
//     BB14BABA    -> dragging                _050A16B7  -> dragOffset
//     F121ED23    -> connected               _4B2E2935  -> vmName
//     _290ABF95   -> compatIndex             _8B939025  -> virtualMachines
//     _8335C009   -> selectedVmIndex         FD9C9005   -> components
//     _85A280A8   -> Connected  (属性)       DC1FBD2B   -> VmName     (属性)
//     _59296905   -> CompatIndex (属性)
//     A10AFE15    -> AppendLog               E7250CB4   -> GetLevelColor
//     _313937BA   -> RefreshVirtualMachineList
//     _53B8FA86   -> BuildVirtualMachineList
//     _5BB49D2C   -> TryQueryByPowerShell
//     _1E8C8908   -> SplitCsvLine            _9E89FCAB  -> FillListView
//     _3921BB1C   -> GetStateText            CD2CBD97   -> ConnectSelected
//     SkillForm_Load -> HyperVForm_Load       （反编译残留的错误事件名，已更正）
//     C928FE92    -> HyperVLogLevel（日志级别枚举）
//     _6A92B910/Info  _100F4235/Success  _1E1E5FAD/Warning  _0030520A/Error
//     A39E513B/Detail DA39D62D/Hint
//     _658FEC80   -> Game.HyperVVirtualMachine（已作为独立文件落地）
//     _532321BE   -> WmiVirtualMachineRow（WMI 原始行，本文件内私有嵌套类）
//     F59CAB85/_401019BB/F6AA4E03 -> columnVmName/columnState/columnIndex
//
// Pilot 侧接线：
//     _6B9749A3._770BF980(index, vmName) -> DRV.Instance.ConnectHyperV(index, compatibility)
//     SimulatedKeyMouse._10AB2FB3(2, arr) -> SimulatedKeyMouse.Connect(2, arr)
//     AppConfig.Instance._90AFB431(...)    -> AppConfig.Instance.ReadValue(...)
//     AppConfig.Instance._808E7EAE(...)    -> AppConfig.Instance.WriteValue(...)
//     E7A67486.DC3E4DA4(this, "...")      -> FormTitle.AttachTitle(this, "...")
//     Global._482FDDAA / Global.C03F9BB4  -> Global.g_VmName / Global.g_CompatIndex
//     QPNative._40235B2B()                -> QPNative.LeaveLogin()
// ============================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Management;
using System.Text;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// Hyper-V 虚拟机连接窗体
/// 枚举本机 Hyper-V 上正在运行的虚拟机（WMI / PowerShell 双通道），
/// 选中后通过 HVMM 设备建立 DMA 通道，并让键鼠走 Hyper-V 键鼠通道。
/// </summary>
public partial class HyperVForm : Form
{
	/// <summary>
	/// 日志级别（对应混淆枚举 C928FE92）
	/// </summary>
	internal enum HyperVLogLevel
	{
		/// <summary>普通信息（白色）</summary>
		Info,
		/// <summary>成功（亮绿）</summary>
		Success,
		/// <summary>警告（橙色）</summary>
		Warning,
		/// <summary>错误（红色）</summary>
		Error,
		/// <summary>细节（灰色）</summary>
		Detail,
		/// <summary>提示（青色）</summary>
		Hint
	}

	/// <summary>
	/// WMI 原始行（对应混淆类 _532321BE）
	/// </summary>
	internal sealed class WmiVirtualMachineRow
	{
		/// <summary>ElementName：显示名</summary>
		public string ElementName;
		/// <summary>Name：内部名</summary>
		public string Name;
		/// <summary>EnabledState：2=运行中</summary>
		public ushort EnabledState;
		/// <summary>OnTimeInMilliseconds：已运行时长，用于排序</summary>
		public ulong OnTimeInMilliseconds;
	}

	/// <summary>
	/// dragging。
	/// </summary>
	private bool dragging;
	/// <summary>
	/// drag偏移。
	/// </summary>
	private Point dragOffset = new Point(0, 0);
	/// <summary>
	/// connected。
	/// </summary>
	private bool connected;
	/// <summary>
	/// vm名称。
	/// </summary>
	private string vmName = string.Empty;
	/// <summary>
	/// compat序号。
	/// </summary>
	private int compatIndex;
	/// <summary>
	/// virtual机器s。
	/// </summary>
	private readonly List<HyperVVirtualMachine> virtualMachines = new List<HyperVVirtualMachine>();
	/// <summary>
	/// selected虚拟机序号。
	/// </summary>
	private int selectedVmIndex;
	/// <summary>
	/// 是否已成功连接Hyper-V虚拟机
	/// </summary>
	public bool Connected
	{
		get => connected;
		/// <summary>
		/// connected。
		/// </summary>
		internal set => connected = value;
	}

	/// <summary>
	/// 已连接的虚拟机名称
	/// </summary>
	public string VmName
	{
		get => vmName;
		/// <summary>
		/// vm名称。
		/// </summary>
		internal set => vmName = value;
	}

	/// <summary>
	/// 所选兼容性索引（0=兼容，1=极致）
	/// </summary>
	public int CompatIndex
	{
		get => compatIndex;
		/// <summary>
		/// compat序号。
		/// </summary>
		internal set => compatIndex = value;
	}

	public HyperVForm()
	{
		InitializeComponent();
		base.StartPosition = FormStartPosition.CenterScreen;
		FormTitle.AttachTitle(this, "Hyper-V连接");
		cmbCompatibility.SelectedIndex = AppConfig.Instance.ReadValue("HyperVCompatibility", 0);
	}

	/// <summary>
	/// 虚拟化V窗体_加载。
	/// </summary>
	private void HyperVForm_Load(object sender, EventArgs e)
	{
		AppendLog("🔗 Hyper-V连接界面已启动...");
		AppendLog("💡 点击连接按钮开始连接...");
		RefreshVirtualMachineList();
	}

	/// <summary>
	/// btn连接_点击。
	/// </summary>
	private void btnConnect_Click(object sender, EventArgs e)
	{
		AppendLog("🔗 正在连接到Hyper-V虚拟机...");
		btnConnect.Enabled = false;
		btnConnect.Text = "连接中...";
		try
		{
			int compatibility = cmbCompatibility.SelectedIndex;
			if (ConnectSelected(compatibility))
			{
				AppConfig.Instance.WriteValue("HyperVCompatibility", compatibility);
				Connected = true;
				CompatIndex = compatibility;
				Global.g_VmName = VmName;
				Global.g_CompatIndex = compatibility;
				AppendLog("✅ 成功连接到Hyper-V虚拟机: " + VmName, HyperVLogLevel.Success);
				base.DialogResult = DialogResult.OK;
				Close();
			}
			else
			{
				AppendLog("❌ 连接Hyper-V虚拟机失败", HyperVLogLevel.Error);
				btnConnect.Enabled = true;
				btnConnect.Text = "🔗 连接";
			}
		}
		catch (Exception ex)
		{
			AppendLog("❌ 连接异常: " + ex.Message, HyperVLogLevel.Error);
			btnConnect.Enabled = true;
			btnConnect.Text = "🔗 连接";
		}
	}

	/// <summary>
	/// btn刷新_点击。
	/// </summary>
	private void btnRefresh_Click(object sender, EventArgs e)
	{
		AppendLog("🔄 正在刷新Hyper-V虚拟机列表...");
		RefreshVirtualMachineList();
	}

	/// <summary>
	/// listViewVMs_选中序号变更。
	/// </summary>
	private void listViewVMs_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewVMs.SelectedItems.Count != 0 && listViewVMs.SelectedItems[0].Tag is HyperVVirtualMachine vm)
		{
			selectedVmIndex = vm.Index;
			VmName = vm.Name;
		}
	}

	/// <summary>
	/// listViewVMs_双点击。
	/// </summary>
	private void listViewVMs_DoubleClick(object sender, EventArgs e)
	{
		btnConnect_Click(sender, e);
	}

	/// <summary>
	/// 刷新虚拟机列表：优先走 WMI，失败或空结果时回退 PowerShell
	/// </summary>
	private void RefreshVirtualMachineList()
	{
		try
		{
			listViewVMs.Items.Clear();
			virtualMachines.Clear();
			ManagementObjectCollection collection = null;
			Exception wmiError = null;
			try
			{
				collection = new ManagementObjectSearcher(
					@"root\virtualization\v2",
					"SELECT Name, ElementName, EnabledState, OnTimeInMilliseconds FROM Msvm_ComputerSystem").Get();
			}
			catch (Exception ex)
			{
				wmiError = ex;
				collection = null;
			}
			if (collection == null)
			{
				if (TryQueryByPowerShell(out string psError, out List<HyperVVirtualMachine> powerShellVms))
				{
					FillListView(powerShellVms);
					AppendLog($"✅ 发现 {virtualMachines.Count} 个 Hyper-V 虚拟机 (PowerShell)", HyperVLogLevel.Success);
				}
				else if (wmiError is ManagementException managementException)
				{
					AppendLog($"❌ 无法获取Hyper-V虚拟机列表: {managementException.Message} (0x{(int)managementException.ErrorCode:X}); PS: {psError}", HyperVLogLevel.Error);
				}
				else
				{
					AppendLog("❌ 无法获取Hyper-V虚拟机列表: " + wmiError?.Message + "; PS: " + psError, HyperVLogLevel.Error);
				}
				return;
			}
			List<HyperVVirtualMachine> list = BuildVirtualMachineList(collection);
			if (list.Count == 0)
			{
				if (TryQueryByPowerShell(out string psError2, out List<HyperVVirtualMachine> powerShellVms2))
				{
					FillListView(powerShellVms2);
					AppendLog($"✅ 发现 {virtualMachines.Count} 个 Hyper-V 虚拟机 (PowerShell)", HyperVLogLevel.Success);
				}
				else
				{
					AppendLog("⚠️ 未发现运行中的 Hyper-V 虚拟机; PS: " + psError2, HyperVLogLevel.Warning);
				}
			}
			else
			{
				FillListView(list);
				AppendLog($"✅ 发现 {virtualMachines.Count} 个 Hyper-V 虚拟机", HyperVLogLevel.Success);
			}
		}
		catch (Exception ex2)
		{
			AppendLog("❌ 加载Hyper-V虚拟机列表失败: " + ex2.Message, HyperVLogLevel.Error);
		}
	}

	/// <summary>
	/// WMI 结果集 → 虚拟机列表
	/// 过滤规则：ElementName 与 Name 不同（排除宿主自身）且 EnabledState == 2（运行中），
	/// 按已运行时长倒序，序号从 1 递增。
	/// </summary>
	private List<HyperVVirtualMachine> BuildVirtualMachineList(ManagementObjectCollection collection)
	{
		List<WmiVirtualMachineRow> rows = new List<WmiVirtualMachineRow>();
		foreach (ManagementObject item in collection)
		{
			string elementName = item["ElementName"]?.ToString() ?? "";
			string innerName = item["Name"]?.ToString() ?? "";
			ushort state = (ushort)((item["EnabledState"] != null) ? ((ushort)item["EnabledState"]) : 0);
			if (!string.Equals(innerName, elementName, StringComparison.OrdinalIgnoreCase) && state == 2)
			{
				ulong onTime = 0uL;
				try
				{
					onTime = (item["OnTimeInMilliseconds"] != null) ? Convert.ToUInt64(item["OnTimeInMilliseconds"]) : 0;
				}
				catch
				{
					onTime = 0uL;
				}
				rows.Add(new WmiVirtualMachineRow
				{
					ElementName = elementName,
					Name = innerName,
					EnabledState = state,
					OnTimeInMilliseconds = onTime
				});
			}
		}
		rows.Sort((WmiVirtualMachineRow a, WmiVirtualMachineRow b) => b.OnTimeInMilliseconds.CompareTo(a.OnTimeInMilliseconds));
		List<HyperVVirtualMachine> result = new List<HyperVVirtualMachine>();
		int index = 1;
		foreach (WmiVirtualMachineRow row in rows)
		{
			string displayName = ((row.ElementName.Length > 0) ? row.ElementName : "未知");
			result.Add(new HyperVVirtualMachine
			{
				Index = index,
				Name = displayName,
				InternalName = row.Name,
				StatusText = GetStateText(row.EnabledState)
			});
			index++;
		}
		return result;
	}

	/// <summary>
	/// PowerShell 兜底查询（WMI 命名空间不可用时）
	/// </summary>
	private bool TryQueryByPowerShell(out string error, out List<HyperVVirtualMachine> vms)
	{
		error = "";
		vms = new List<HyperVVirtualMachine>();
		try
		{
			string script = "[Console]::OutputEncoding=[System.Text.UTF8Encoding]::new(); Get-WmiObject -Namespace root\\virtualization\\v2 -Query 'SELECT Name, ElementName, EnabledState, OnTimeInMilliseconds FROM Msvm_ComputerSystem' | Select ElementName, Name, EnabledState, OnTimeInMilliseconds | ConvertTo-Csv -NoTypeInformation";
			using (Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "powershell.exe",
				Arguments = "-NoProfile -ExecutionPolicy Bypass -Command \"" + script + "\"",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8
			}))
			{
				if (process == null)
				{
					error = "PowerShell 启动失败";
					return false;
				}
				string stdout = process.StandardOutput.ReadToEnd();
				string stderr = process.StandardError.ReadToEnd();
				process.WaitForExit(5000);
				if (process.ExitCode != 0)
				{
					error = (string.IsNullOrWhiteSpace(stderr) ? $"PowerShell 退出码 {process.ExitCode}" : stderr.Trim());
					return false;
				}
				if (!string.IsNullOrWhiteSpace(stderr))
				{
					error = stderr.Trim();
					return false;
				}
				string[] lines = stdout.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
				if (lines.Length <= 1)
				{
					error = "PowerShell 无返回数据";
					return false;
				}
				string[] header = SplitCsvLine(lines[0]);
				int elementNameIndex = Array.IndexOf(header, "ElementName");
				int nameIndex = Array.IndexOf(header, "Name");
				int stateIndex = Array.IndexOf(header, "EnabledState");
				int onTimeIndex = Array.IndexOf(header, "OnTimeInMilliseconds");
				List<WmiVirtualMachineRow> rows = new List<WmiVirtualMachineRow>();
				for (int i = 1; i < lines.Length; i++)
				{
					string[] cells = SplitCsvLine(lines[i]);
					if (cells.Length == 0)
					{
						continue;
					}
					string elementName = ((elementNameIndex >= 0 && elementNameIndex < cells.Length) ? cells[elementNameIndex] : "");
					string innerName = ((nameIndex >= 0 && nameIndex < cells.Length) ? cells[nameIndex] : "");
					string stateText = ((stateIndex >= 0 && stateIndex < cells.Length) ? cells[stateIndex] : "");
					if (!string.IsNullOrEmpty(innerName) && string.Equals(innerName, elementName, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					ushort.TryParse(stateText, out ushort state);
					if (state == 2)
					{
						ulong onTime = 0uL;
						if (onTimeIndex >= 0 && onTimeIndex < cells.Length)
						{
							ulong.TryParse(cells[onTimeIndex], out onTime);
						}
						rows.Add(new WmiVirtualMachineRow
						{
							ElementName = elementName,
							Name = innerName,
							EnabledState = state,
							OnTimeInMilliseconds = onTime
						});
					}
				}
				rows.Sort((WmiVirtualMachineRow a, WmiVirtualMachineRow b) => b.OnTimeInMilliseconds.CompareTo(a.OnTimeInMilliseconds));
				int index = 1;
				foreach (WmiVirtualMachineRow row in rows)
				{
					vms.Add(new HyperVVirtualMachine
					{
						Index = index++,
						Name = (string.IsNullOrEmpty(row.ElementName) ? "未知" : row.ElementName),
						InternalName = row.Name,
						StatusText = GetStateText(row.EnabledState)
					});
				}
			}
			return vms.Count > 0;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	/// <summary>
	/// 按 CSV 规则切分一行（支持 "" 转义与引号内逗号）
	/// </summary>
	private string[] SplitCsvLine(string line)
	{
		List<string> cells = new List<string>();
		StringBuilder buffer = new StringBuilder();
		bool inQuotes = false;
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			switch (c)
			{
				case '"':
					if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
					{
						buffer.Append('"');
						i++;
					}
					else
					{
						inQuotes = !inQuotes;
					}
					break;
				case ',':
					if (!inQuotes)
					{
						cells.Add(buffer.ToString());
						buffer.Clear();
						break;
					}
					buffer.Append(c);
					break;
				default:
					buffer.Append(c);
					break;
			}
		}
		cells.Add(buffer.ToString());
		return cells.ToArray();
	}

	/// <summary>
	/// 把虚拟机加入内部列表并填充 ListView
	/// </summary>
	private void FillListView(List<HyperVVirtualMachine> vms)
	{
		foreach (HyperVVirtualMachine vm in vms)
		{
			virtualMachines.Add(vm);
			ListViewItem item = new ListViewItem(vm.Name);
			item.SubItems.Add(vm.StatusText);
			item.SubItems.Add(vm.Index.ToString());
			item.Tag = vm;
			if (vm.StatusText == "运行中")
			{
				item.ForeColor = Color.LimeGreen;
			}
			else if (vm.StatusText == "已关闭")
			{
				item.ForeColor = Color.Red;
			}
			else
			{
				item.ForeColor = Color.Orange;
			}
			listViewVMs.Items.Add(item);
		}
	}

	/// <summary>
	/// EnabledState → 中文状态文本
	/// </summary>
	private string GetStateText(ushort enabledState)
	{
		return enabledState switch
		{
			2 => "运行中",
			3 => "已关闭",
			32768 => "暂停",
			32769 => "挂起",
			32770 => "启动中",
			32771 => "快照中",
			32772 => "保存中",
			32773 => "停止中",
			32774 => "暂停中",
			32775 => "恢复中",
			_ => "未知",
		};
	}

	/// <summary>
	/// 连接所选虚拟机：先建 DMA 通道，再连 Hyper-V 键鼠
	/// </summary>
	private bool ConnectSelected(int compatibility)
	{
		AppendLog("🔧 兼容性模式: " + ((compatibility == 0) ? "兼容" : "极致"));
		if (selectedVmIndex <= 0)
		{
			AppendLog("⚠️ 请先选择运行中的 Hyper-V 虚拟机", HyperVLogLevel.Warning);
			return false;
		}
		if (DRV.Instance.ConnectHyperV(selectedVmIndex, compatibility))
		{
			AppendLog("✅ DMA连接成功", HyperVLogLevel.Success);
			if (!DRV.Instance.EnsureGameProcess("DNF.exe"))
			{
				AppendLog("⚠️ 未找到 DNF.exe，请先进入游戏", HyperVLogLevel.Warning);
				return false;
			}
			if (string.IsNullOrEmpty(VmName))
			{
				AppendLog("⚠️ 未获取到虚拟机名称，请重新选择", HyperVLogLevel.Warning);
				return false;
			}
			string[] vmNames = new string[1] { VmName };
			bool ok = SimulatedKeyMouse.Connect(2, vmNames);
			if (ok)
			{
				AppendLog("✅ Hyper-V键鼠连接成功", HyperVLogLevel.Success);
				return ok;
			}
			AppendLog("❌ Hyper-V键鼠连接失败", HyperVLogLevel.Error);
			return ok;
		}
		AppendLog("❌ DMA连接失败", HyperVLogLevel.Error);
		// 失败时把自检明细贴到界面：文件/管理员/服务/驱动探针四项，省掉让用户开命令行查 sc。
		foreach (string line in HvmmHyperV.PreflightReport(selectedVmIndex - 1))
		{
			AppendLog(line, HyperVLogLevel.Warning);
		}
		if (!string.IsNullOrWhiteSpace(DRV.LastDmaError))
		{
			AppendLog("原因: " + DRV.LastDmaError, HyperVLogLevel.Error);
		}
		return false;
	}

	/// <summary>
	/// 追加一条带时间戳与颜色的日志
	/// </summary>
	internal void AppendLog(string message, HyperVLogLevel level = HyperVLogLevel.Info)
	{
		if (txtLogOutput.InvokeRequired)
		{
			Invoke((Action)delegate
			{
				AppendLog(message, level);
			});
			return;
		}
		string timestamp = DateTime.Now.ToString("HH:mm:ss");
		string text = "[" + timestamp + "]\n" + message + "\r\n\n";
		Color color = GetLevelColor(level);
		int start = txtLogOutput.Text.Length;
		txtLogOutput.AppendText(text);
		txtLogOutput.SelectionStart = start;
		txtLogOutput.SelectionLength = text.Length;
		txtLogOutput.SelectionColor = color;
		txtLogOutput.SelectionStart = txtLogOutput.Text.Length;
		txtLogOutput.SelectionLength = 0;
		txtLogOutput.ScrollToCaret();
	}

	/// <summary>
	/// 日志级别 → 颜色
	/// </summary>
	private Color GetLevelColor(HyperVLogLevel level)
	{
		return level switch
		{
			HyperVLogLevel.Info => Color.White,
			HyperVLogLevel.Success => Color.LimeGreen,
			HyperVLogLevel.Warning => Color.Orange,
			HyperVLogLevel.Error => Color.Red,
			HyperVLogLevel.Detail => Color.Gray,
			HyperVLogLevel.Hint => Color.Cyan,
			_ => Color.White,
		};
	}

	/// <summary>
	/// panelHeader_鼠标按下。
	/// </summary>
	private void panelHeader_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			dragging = true;
			dragOffset = new Point(e.X, e.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标移动。
	/// </summary>
	private void panelHeader_MouseMove(object sender, MouseEventArgs e)
	{
		if (dragging)
		{
			Point screenPoint = PointToScreen(e.Location);
			base.Location = new Point(screenPoint.X - dragOffset.X, screenPoint.Y - dragOffset.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标抬起。
	/// </summary>
	private void panelHeader_MouseUp(object sender, MouseEventArgs e)
	{
		dragging = false;
	}

	/// <summary>
	/// btn最小imize_点击。
	/// </summary>
	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	/// <summary>
	/// btn关闭_点击。
	/// </summary>
	private void btnClose_Click(object sender, EventArgs e)
	{
		QPNative.LeaveLogin();
		Application.Exit();
	}

	/// <summary>
	/// 设置可见Core。
	/// </summary>
	/// <param name="value">要写入的值。</param>
	protected override void SetVisibleCore(bool value)
	{
		base.SetVisibleCore(value);
		if (!value || base.WindowState == FormWindowState.Minimized)
		{
			return;
		}
		base.Opacity = 0.0;
		Timer fadeTimer = new Timer();
		fadeTimer.Interval = 20;
		fadeTimer.Tick += delegate
		{
			if (base.Opacity < 1.0)
			{
				base.Opacity += 0.05;
			}
			else
			{
				fadeTimer.Stop();
				fadeTimer.Dispose();
			}
		};
		fadeTimer.Start();
	}

}
