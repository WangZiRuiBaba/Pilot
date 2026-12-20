// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _DE3D4F98)
// 语义化窗体: ConnectionSelectorForm —— 连接方式选择（VMware / Hyper-V / 局域网）
// 控件数: 9   窗口: 296 x 277   标题栏: 50
//
// 混淆名 → 语义名：
//     _DE3D4F98  -> ConnectionSelectorForm     DC8EDA0E   -> InitializeComponent
//     _88BCACBA  -> dragging                   C03A5013   -> dragOffset
//     _3A8E95B4  -> mode                       _8F1E1298  -> connected
//     _09880228  -> hostName                   _1DBB890A  -> compatIndex
//     F0B7A0A5   -> components
//     _42AA38B0  -> Mode (属性)                A4B947A4   -> Connected (属性)
//     _61A7C325  -> HostName (属性)            F9B3D13D   -> CompatIndex (属性)
//     A8A7FF17   -> 淡入闭包（已内联，不再需要）
//     SkillForm_Load -> ConnectionSelectorForm_Load（反编译残留错误事件名已更正）
//
// Pilot 侧接线（对照 6.16 混淆名 → Pilot 语义名）：
//     _773FC41E.EC325637 / _03B80506 / _818EA4A4
//         -> ConnectionMode.VirtualMachine / HyperV / LocalNetwork
//     VirtualMachineForm._4E1AE120 / F4904D9D / _1C31E5B4
//         -> ConnectionSuccess / SelectedVMName / SelectedCompatibility
//     HyperVForm._85A280A8 / DC1FBD2B / _59296905
//         -> Connected / VmName / CompatIndex
//     LocalNetworkForm.CB28B735 / DE3D8211 / DC893D00
//         -> Connected / HostName / CompatIndex
//     E7A67486.DC3E4DA4(this, ...) -> FormTitle.AttachTitle(this, ...)
//     QPNative._40235B2B()         -> QPNative.LeaveLogin()
// ============================================================================
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 连接方式选择窗体
/// 三个入口（VMware / Hyper-V / 局域网）各自打开对应配置窗体，
/// 连接成功后把模式、连接状态、主机标识与兼容性索引回填到本窗体属性。
/// </summary>
public partial class ConnectionSelectorForm : Form
{
	/// <summary>
	/// dragging。
	/// </summary>
	private bool dragging;
	/// <summary>
	/// drag偏移。
	/// </summary>
	private Point dragOffset = new Point(0, 0);
	/// <summary>
	/// mode。
	/// </summary>
	private ConnectionMode mode;
	/// <summary>
	/// connected。
	/// </summary>
	private bool connected;
	/// <summary>
	/// host名称。
	/// </summary>
	private string hostName = string.Empty;
	/// <summary>
	/// compat序号。
	/// </summary>
	private int compatIndex;
	/// <summary>
	/// 选定的连接方式
	/// </summary>
	public ConnectionMode Mode
	{
		get => mode;
		/// <summary>
		/// mode。
		/// </summary>
		internal set => mode = value;
	}

	/// <summary>
	/// 是否已连接成功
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
	/// 已连接的虚拟机名称或设备名称
	/// </summary>
	public string HostName
	{
		get => hostName;
		/// <summary>
		/// host名称。
		/// </summary>
		internal set => hostName = value;
	}

	/// <summary>
	/// 兼容性索引（0=兼容 1=极致）
	/// </summary>
	public int CompatIndex
	{
		get => compatIndex;
		/// <summary>
		/// compat序号。
		/// </summary>
		internal set => compatIndex = value;
	}

	public ConnectionSelectorForm()
	{
		InitializeComponent();
	}

	/// <summary>
	/// 连接选择or窗体_加载。
	/// </summary>
	private void ConnectionSelectorForm_Load(object sender, EventArgs e)
	{
		VmPreference.PrepareConnectionSession();
		FormTitle.AttachTitle(this, "连接方式选择");
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		base.ActiveControl = null;
		base.StartPosition = FormStartPosition.CenterScreen;
	}

	/// <summary>
	/// VMware 虚拟机入口
	/// </summary>
	private void btnVirtualMachine_Click(object sender, EventArgs e)
	{
		Hide();
		using VirtualMachineForm virtualMachineForm = new VirtualMachineForm();
		if (virtualMachineForm.ShowDialog() == DialogResult.OK)
		{
			Mode = ConnectionMode.VirtualMachine;
			Connected = virtualMachineForm.ConnectionSuccess;
			HostName = virtualMachineForm.SelectedVMName;
			CompatIndex = virtualMachineForm.SelectedCompatibility;
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			base.DialogResult = DialogResult.Cancel;
		}
		Close();
	}

	/// <summary>
	/// Hyper-V 虚拟机入口
	/// </summary>
	private void btnHyperV_Click(object sender, EventArgs e)
	{
		Hide();
		using HyperVForm hyperVForm = new HyperVForm();
		if (hyperVForm.ShowDialog() == DialogResult.OK)
		{
			Mode = ConnectionMode.HyperV;
			Connected = hyperVForm.Connected;
			HostName = hyperVForm.VmName;
			CompatIndex = hyperVForm.CompatIndex;
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			base.DialogResult = DialogResult.Cancel;
		}
		Close();
	}

	/// <summary>
	/// VMware Hook 专用入口（DMA + 仅 Hook 键鼠）
	/// </summary>
	private void btnHook_Click(object sender, EventArgs e)
	{
		Hide();
		using HookConnectionForm hookForm = new HookConnectionForm();
		if (hookForm.ShowDialog() == DialogResult.OK)
		{
			Mode = ConnectionMode.Hook;
			Connected = hookForm.ConnectionSuccess;
			HostName = hookForm.SelectedVMName;
			CompatIndex = hookForm.SelectedCompatibility;
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			base.DialogResult = DialogResult.Cancel;
		}
		Close();
	}

	/// <summary>
	/// 局域网入口
	/// </summary>
	private void btnLocalNetwork_Click(object sender, EventArgs e)
	{
		Hide();
		using LocalNetworkForm localNetworkForm = new LocalNetworkForm();
		if (localNetworkForm.ShowDialog() == DialogResult.OK)
		{
			Mode = ConnectionMode.LocalNetwork;
			Connected = localNetworkForm.Connected;
			HostName = localNetworkForm.HostName;
			CompatIndex = localNetworkForm.CompatIndex;
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			base.DialogResult = DialogResult.Cancel;
		}
		Close();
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
