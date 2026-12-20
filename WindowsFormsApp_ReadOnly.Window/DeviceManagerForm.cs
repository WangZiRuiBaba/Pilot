using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// ⚙️ 设备管理（WeChat6.16 新增窗体）。
/// 来源：混淆类型 <c>_CF27E79B</c>，WinForms 窗体名 <c>DeviceManagerForm</c>，17 个控件。
/// 两种模式：构造时传 device = 编辑/删除该设备；传 null = 新增设备。
/// 持久化：配置键 <c>LocalNetworkDevices</c>，格式 <c>host:port:name:vncPort|...</c>。
/// 混淆名 → 语义名对照：
///   <c>_3B1CE08A</c>   -> <see cref="dragging"/>
///   <c>A691BB33</c>    -> <see cref="dragOffset"/>
///   <c>B70F5997</c>    -> <see cref="devicesChanged"/>
///   <c>_27BD128D</c>   -> <see cref="DevicesChanged"/>
///   <c>_0F2CB502</c>   -> <see cref="editingDevice"/>
///   <c>_51093EB1</c>   -> <see cref="editingDeviceIndex"/>
///   <c>_70A62E2E</c>   -> <see cref="isEditMode"/>
///   <c>_07B6D299</c>   -> <see cref="components"/>
///   <c>_0FBEDC1F</c>   -> <see cref="LoadDeviceIntoForm"/>
///   <c>C606BA0E</c>    -> <see cref="AddDevice"/>
///   <c>FD11F70C</c>    -> <see cref="ResetFormFields"/>
///   <c>_08862793</c>   -> <see cref="UpdateDevice"/>
///   <c>E73FCB8C</c>    -> <see cref="RemoveDevice"/>
///   <c>A1195C1D</c>    -> <see cref="InitializeComponent"/>
///   <c>SkillForm_Load</c> -> <see cref="DeviceManagerForm_Load"/>（反编译残留错误事件名，已更正）
///   <c>_8F189081</c>   -> <see cref="DeviceInfo"/>
///   <c>AppConfig._90AFB431</c> -> <see cref="AppConfig.ReadValue{T}"/>
///   <c>AppConfig._808E7EAE</c> -> <see cref="AppConfig.WriteValue{T}"/>
///   <c>E7A67486.DC3E4DA4</c>   -> <see cref="FormTitle.AttachTitle"/>
/// </summary>
public partial class DeviceManagerForm : Form
{
	/// <summary>局域网设备配置键。</summary>
	private const string DevicesKey = "LocalNetworkDevices";

	/// <summary>设备主端口默认值。</summary>
	private const int DefaultPort = 28474;

	/// <summary>VNC 端口默认值。</summary>
	private const int DefaultVncPort = 5900;

	/// <summary>面板是否正在拖动。</summary>
	private bool dragging;

	/// <summary>拖动起点。</summary>
	private Point dragOffset = new Point(0, 0);

	/// <summary>设备列表是否被改动（供调用方判断要不要刷新）。</summary>
	private bool devicesChanged;

	/// <summary>编辑模式下的原始设备（null 表示新增模式）。</summary>
	private readonly DeviceInfo editingDevice;

	/// <summary>编辑的设备在配置串里的下标。</summary>
	private readonly int editingDeviceIndex = -1;

	/// <summary>是否处于编辑模式。</summary>
	private readonly bool isEditMode;

	/// <summary>设备列表是否被本次操作改动过。</summary>
	public bool DevicesChanged
	{
		get { return devicesChanged; }
		/// <summary>
		/// devices变更。
		/// </summary>
		internal set { devicesChanged = value; }
	}

	/// <param name="device">要编辑/删除的设备；传 null 进入新增模式。</param>
	/// <param name="deviceIndex">该设备在 <c>LocalNetworkDevices</c> 里的下标。</param>
	public DeviceManagerForm(DeviceInfo device, int deviceIndex)
	{
		InitializeComponent();
		editingDevice = device;
		editingDeviceIndex = deviceIndex;
		isEditMode = device != null;
	}

	/// <summary>
	/// 设备Manager窗体_加载。
	/// </summary>
	private void DeviceManagerForm_Load(object sender, EventArgs e)
	{
		FormTitle.AttachTitle(this, "设备管理");
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		base.ActiveControl = null;
		LoadDeviceIntoForm();
	}

	/// <summary>
	/// 编辑模式：把设备信息填进输入框并切换成「修改/删除」按钮；
	/// 新增模式：清空输入框并只显示「添加」按钮。
	/// </summary>
	private void LoadDeviceIntoForm()
	{
		if (isEditMode && editingDevice != null)
		{
			txtIPAddress.Text = editingDevice.Host;
			txtPort.Text = editingDevice.Port.ToString();
			txtDeviceName.Text = editingDevice.Name;
			txtVncPort.Text = editingDevice.VncPort.ToString();

			btnAddDevice.Visible = false;
			btnSave.Text = "💾 修改";
			btnSave.Visible = true;
			btnDeleteDevice.Visible = true;
			btnDeleteDevice.Text = "🗑️ 删除";
			btnAddDevice.Location = new Point(149, 93);
		}
		else
		{
			ResetFormFields();
			btnAddDevice.Text = "➕ 添加";
			btnAddDevice.Visible = true;
			btnAddDevice.Location = btnSave.Location;
			btnSave.Visible = false;
			btnDeleteDevice.Visible = false;
		}
	}

	/// <summary>读取当前设备列表（配置串按 | 分隔，逐段保持原顺序）。</summary>
	private static List<string> ReadDeviceEntries()
	{
		string raw = AppConfig.Instance.ReadValue(DevicesKey, "");
		List<string> entries = new List<string>();
		if (!string.IsNullOrEmpty(raw))
		{
			entries.AddRange(from entry in raw.Split('|')
							 where !string.IsNullOrEmpty(entry)
							 select entry);
		}
		return entries;
	}

	/// <summary>
	/// 写入设备Entries。
	/// </summary>
	private static void WriteDeviceEntries(List<string> entries)
	{
		AppConfig.Instance.WriteValue(DevicesKey, string.Join("|", entries));
	}

	/// <summary>追加一个设备到配置。</summary>
	private void AddDevice(string host, int port, string name, int vncPort)
	{
		try
		{
			List<string> entries = ReadDeviceEntries();
			entries.Add($"{host}:{port}:{name}:{vncPort}");
			WriteDeviceEntries(entries);
			devicesChanged = true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("保存设备失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>把输入框恢复成新增模式的默认值。</summary>
	private void ResetFormFields()
	{
		txtIPAddress.Clear();
		txtPort.Text = DefaultPort.ToString();
		txtDeviceName.Clear();
		txtVncPort.Text = DefaultVncPort.ToString();
	}

	/// <summary>
	/// 尝试读取窗体。
	/// </summary>
	/// <param name="name">名称。</param>
	private bool TryReadForm(out string host, out int port, out string name, out int vncPort)
	{
		host = txtIPAddress.Text.Trim();
		string portText = txtPort.Text.Trim();
		name = txtDeviceName.Text.Trim();
		string vncPortText = txtVncPort.Text.Trim();

		port = 0;
		vncPort = 0;
		return !string.IsNullOrEmpty(host)
			&& !string.IsNullOrEmpty(portText)
			&& !string.IsNullOrEmpty(name)
			&& !string.IsNullOrEmpty(vncPortText)
			&& IPAddress.TryParse(host, out _)
			&& int.TryParse(portText, out port) && port > 0 && port <= 65535
			&& int.TryParse(vncPortText, out vncPort) && vncPort > 0 && vncPort <= 65535;
	}

	/// <summary>
	/// btn添加设备_点击。
	/// </summary>
	private void btnAddDevice_Click(object sender, EventArgs e)
	{
		if (!TryReadForm(out string host, out int port, out string name, out int vncPort))
		{
			return;
		}

		AddDevice(host, port, name, vncPort);
		if (!isEditMode)
		{
			base.DialogResult = DialogResult.OK;
			Close();
		}
		else
		{
			ResetFormFields();
		}
	}

	/// <summary>
	/// btn保存_点击。
	/// </summary>
	private void btnSave_Click(object sender, EventArgs e)
	{
		if (isEditMode && editingDevice != null && TryReadForm(out string host, out int port, out string name, out int vncPort))
		{
			UpdateDevice(host, port, name, vncPort);
		}
		base.DialogResult = DialogResult.OK;
		Close();
	}

	/// <summary>用新值覆盖配置串里 <see cref="editingDeviceIndex"/> 那一段。</summary>
	private void UpdateDevice(string host, int port, string name, int vncPort)
	{
		try
		{
			List<string> entries = ReadDeviceEntries();
			if (editingDeviceIndex >= 0 && editingDeviceIndex < entries.Count)
			{
				entries[editingDeviceIndex] = $"{host}:{port}:{name}:{vncPort}";
				WriteDeviceEntries(entries);
				devicesChanged = true;
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>从配置串里移除 <see cref="editingDeviceIndex"/> 那一段。</summary>
	private void RemoveDevice()
	{
		try
		{
			List<string> entries = ReadDeviceEntries();
			if (editingDeviceIndex >= 0 && editingDeviceIndex < entries.Count)
			{
				entries.RemoveAt(editingDeviceIndex);
				WriteDeviceEntries(entries);
				devicesChanged = true;
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// btnDelete设备_点击。
	/// </summary>
	private void btnDeleteDevice_Click(object sender, EventArgs e)
	{
		if (isEditMode && editingDevice != null
			&& MessageBox.Show($"确定要删除设备 {editingDevice.Name} ({editingDevice.Host}:{editingDevice.Port}) 吗？",
				"确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			RemoveDevice();
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	/// <summary>
	/// btn关闭_点击。
	/// </summary>
	private void btnClose_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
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

	/// <summary>显示时淡入（0 → 1，每 20ms +0.05）。</summary>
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
