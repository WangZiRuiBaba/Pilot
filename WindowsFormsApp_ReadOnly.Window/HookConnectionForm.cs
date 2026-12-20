using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// VMware Hook 专用连接：DMA + DNF + VMInputLib 注入，不依赖 VNC/硬件盒子。
/// </summary>
public class HookConnectionForm : Form
{
	/// <summary>
	/// vms。
	/// </summary>
	private readonly List<VirtualMachine> _vms = new List<VirtualMachine>();
	/// <summary>
	/// listViewVMs。
	/// </summary>
	private ListView listViewVMs;
	/// <summary>
	/// btn刷新。
	/// </summary>
	private Button btnRefresh;
	/// <summary>
	/// btn探测。
	/// </summary>
	private Button btnProbe;
	/// <summary>
	/// btn连接。
	/// </summary>
	private Button btnConnect;
	/// <summary>
	/// cmbCompatibility。
	/// </summary>
	private ComboBox cmbCompatibility;
	/// <summary>
	/// lblCompat。
	/// </summary>
	private Label lblCompat;
	/// <summary>
	/// lblHint。
	/// </summary>
	private Label lblHint;

	/// <summary>
	/// 连接成功。
	/// </summary>
	public bool ConnectionSuccess { get; private set; }
	/// <summary>
	/// 选中VM名称。
	/// </summary>
	public string SelectedVMName { get; private set; } = "";
	/// <summary>
	/// 选中Compatibility。
	/// </summary>
	public int SelectedCompatibility { get; private set; }

	public HookConnectionForm()
	{
		Text = "Hook 连接";
		FormBorderStyle = FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = FormStartPosition.CenterParent;
		ClientSize = new Size(440, 360);
		BackColor = Color.FromArgb(28, 28, 32);

		lblHint = new Label
		{
			Text = "无需先开来宾内的游戏：连上 DMA + 键鼠即可，DNF.exe 会在游戏启动后自动补绑。",
			ForeColor = Color.Gainsboro,
			Location = new Point(12, 12),
			Size = new Size(416, 36),
			Font = new Font("Microsoft YaHei UI", 9f)
		};
		listViewVMs = new ListView
		{
			View = View.Details,
			FullRowSelect = true,
			Location = new Point(12, 52),
			Size = new Size(416, 220),
			BackColor = Color.FromArgb(40, 40, 45),
			ForeColor = Color.White
		};
		listViewVMs.Columns.Add("虚拟机", 200);
		listViewVMs.Columns.Add("PID", 60);
		listViewVMs.Columns.Add("状态", 80);
		listViewVMs.Columns.Add("NamedFile", 70);
		listViewVMs.Columns.Add("后门", 50);

		lblCompat = new Label
		{
			Text = "DMA 兼容性",
			ForeColor = Color.White,
			Location = new Point(12, 282),
			AutoSize = true
		};
		cmbCompatibility = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Location = new Point(100, 278),
			Width = 120
		};
		cmbCompatibility.Items.Add("兼容");
		cmbCompatibility.Items.Add("极致");
		cmbCompatibility.SelectedIndex = AppConfig.Instance.ReadValue("Compatibility", 0);

		btnRefresh = new Button
		{
			Text = "刷新",
			Location = new Point(240, 276),
			Size = new Size(80, 28),
			BackColor = Color.FromArgb(108, 117, 125),
			FlatStyle = FlatStyle.Flat,
			ForeColor = Color.White
		};
		btnRefresh.Click += (_, __) => LoadVirtualMachines();

		btnProbe = new Button
		{
			Text = "DMA自检",
			Location = new Point(12, 310),
			Size = new Size(88, 28),
			BackColor = Color.FromArgb(70, 130, 180),
			FlatStyle = FlatStyle.Flat,
			ForeColor = Color.White
		};
		btnProbe.Click += (_, __) => RunDmaProbeForSelection(attemptConnect: true);

		btnConnect = new Button
		{
			Text = "连接(内核/Hook)",
			Location = new Point(328, 276),
			Size = new Size(100, 28),
			BackColor = Color.FromArgb(255, 140, 0),
			FlatStyle = FlatStyle.Flat,
			ForeColor = Color.White,
			Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold)
		};
		btnConnect.Click += btnConnect_Click;

		Controls.Add(lblHint);
		Controls.Add(listViewVMs);
		Controls.Add(lblCompat);
		Controls.Add(cmbCompatibility);
		Controls.Add(btnRefresh);
		Controls.Add(btnProbe);
		Controls.Add(btnConnect);

		Load += (_, __) =>
		{
			DmaNativeBootstrap.Ensure();
			LoadVirtualMachines();
			VmPreference.FocusListView(listViewVMs, _vms);
		};
	}

	/// <summary>
	/// 获取选中虚拟机。
	/// </summary>
	private VirtualMachine GetSelectedVm()
	{
		if (listViewVMs.SelectedItems.Count == 0)
		{
			return null;
		}
		return listViewVMs.SelectedItems[0].Tag as VirtualMachine;
	}

	/// <summary>
	/// 运行直接内存探测用于选择ion。
	/// </summary>
	private void RunDmaProbeForSelection(bool attemptConnect)
	{
		VirtualMachine vm = GetSelectedVm();
		int pid = vm?.PID ?? 0;
		Cursor prev = Cursor;
		try
		{
			Cursor = Cursors.WaitCursor;
			string report = DmaDiagnostics.RunProbe(pid, attemptConnect, out bool ok);
			string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "dma_last_probe.txt");
			MessageBox.Show(
				(ok ? "DMA 自检通过。\n" : "DMA 自检未通过。\n")
				+ (string.IsNullOrEmpty(report) ? "" : report.Length > 1200 ? report.Substring(0, 1200) + "...\n(完整见 Logs)" : report)
				+ "\n\n报告: " + logPath,
				Text,
				MessageBoxButtons.OK,
				ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
		}
		finally
		{
			Cursor = prev;
		}
	}

	/// <summary>
	/// 加载虚拟机器s。
	/// </summary>
	private void LoadVirtualMachines()
	{
		listViewVMs.Items.Clear();
		_vms.Clear();
		try
		{
			_vms.AddRange(VMware.GetAllVMInfo());
			foreach (VirtualMachine vm in _vms)
			{
				var item = new ListViewItem(vm.VMName)
				{
					Tag = vm,
					ForeColor = vm.IsRunning ? Color.LimeGreen : Color.Orange
				};
				item.SubItems.Add(vm.PID.ToString());
				item.SubItems.Add(vm.IsRunning ? "运行中" : "已停止");
				item.SubItems.Add(vm.UseNamedFile ? "TRUE" : "FALSE");
				item.SubItems.Add(vm.RestrictBackdoor ? "TRUE" : "FALSE");
				if (vm.RestrictBackdoor)
				{
					item.ForeColor = Color.Orange;
				}
				listViewVMs.Items.Add(item);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("扫描虚拟机失败：" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
	}

	/// <summary>
	/// btn连接_点击。
	/// </summary>
	private void btnConnect_Click(object sender, EventArgs e)
	{
		if (listViewVMs.SelectedItems.Count == 0)
		{
			MessageBox.Show("请先选择一台虚拟机。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		if (listViewVMs.SelectedItems[0].Tag is not VirtualMachine vm)
		{
			return;
		}
		VmPreference.PrepareConnectionSession(vm.PID);
		if (!vm.UseNamedFile)
		{
			MessageBox.Show("该虚拟机 mainMem.useNamedFile 必须为 TRUE 才能 DMA。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		if (vm.Tpm || vm.SecureBoot)
		{
			MessageBox.Show(
				"该 VM 启用了 TPM 和/或 Secure Boot，LeechCore 的 VMware DMA 通常会 VMM INIT FAILED。\n请在 VMware 虚拟机设置里关闭后彻底关机再开。\n\n当前连接将很可能失败。",
				Text,
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning);
		}
		if (vm.RestrictBackdoor)
		{
			DialogResult dr = MessageBox.Show(
				"restrict_backdoor=TRUE（进游戏需要，请勿改 vmx）。\n操作：①本窗只点一次连接 ②键鼠走内核管道 ③来宾里随时开游戏，进程会自动补绑。\n若曾连点失败：重启虚拟机后再试（仍不改 vmx）。\n继续连接？",
				Text,
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Information);
			if (dr != DialogResult.Yes)
			{
				return;
			}
		}
		if (!DmaNativeBootstrap.Ensure())
		{
			MessageBox.Show("DMA 原生库未就绪：\n" + DmaNativeBootstrap.LastEnsureMessage + "\n\n请重新生成 Pilot 或运行 脚本\\sync_pilot_dma_native.ps1", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		int compat = cmbCompatibility.SelectedIndex;
		if (!SimulatedKeyMouse.ConnectVmHook(vm.PID, compat, out string error))
		{
			DmaDiagnostics.RunProbe(vm.PID, false, out _);
			string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "dma_last_probe.txt");
			string detail = string.IsNullOrWhiteSpace(error)
				? (KernelKeyMouse.LastErrorText + HookKeyMouse.LastErrorText)
				: error;
			MessageBox.Show(
				"连接失败（先 DMA，后内核/Hook）。\n" + detail
				+ "\n\n已写入诊断：" + logPath
				+ "\n（勿改 vmx）重启虚拟机 → 管理员 Pilot 只连一次。游戏可在连上之后再启动。",
				Text,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error);
			return;
		}
		AppConfig.Instance.WriteValue("Compatibility", compat);
		VmPreference.RememberVm(vm);
		SelectedVMName = vm.VMName;
		SelectedCompatibility = compat;
		ConnectionSuccess = true;
		DialogResult = DialogResult.OK;
		Close();
	}
}