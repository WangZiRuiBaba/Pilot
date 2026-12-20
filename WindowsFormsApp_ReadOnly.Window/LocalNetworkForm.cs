// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _B52304B0)
// 语义化窗体: LocalNetworkForm —— 局域网连接（设备列表 + VNC/硬件键鼠双模）
// 控件数: 23   窗口: 750 x 380   标题栏: 50
//
// 混淆名 → 语义名：
//     _B52304B0   -> LocalNetworkForm          _65BEB983  -> InitializeComponent
//     _74BA009D   -> dragging                 _6EBC439B  -> dragOffset
//     _8FA5DF1E   -> connected                _0C9CF0B7  -> hostName
//     AF9D3210    -> compatIndex              C59A672E   -> devices
//     _1722D002   -> components
//     CB28B735    -> Connected (属性)         DE3D8211   -> HostName  (属性)
//     DC893D00    -> CompatIndex (属性)
//     _651E9DAC   -> InitializeLog            F1908D34   -> LoadConnectionSettings
//     _7809270C   -> SaveConnectionSettings   C5166821   -> LoadDeviceList
//     F498D5A2    -> UpdateHardwareInputsEnabled
//     btnManageDevices_Click / _74A1C608 -> ClearDeviceList
//     FDA17091    -> btnDeleteDevice_Click     _16860C90 -> btnEditDevice_Click
//     BF394E19    -> SaveDeviceList            FFADDE93  -> LoadSavedDevices
//     _7F1195A2   -> AddDeviceRow              _0A953127 -> ConnectSelectedDevice
//     A4AB5C12    -> ConnectDevice             _203A8E1A -> GetResolution
//     _5F83B7A3   -> IsPortAvailable           _192F112C -> FindAvailablePort
//     _3494641E   -> TestDeviceAsync           B73627B5  -> AppendLog
//     _788A06B8   -> GetLevelColor             SkillForm_Load -> LocalNetworkForm_Load
//     _69B31689/D99BC297/A610E5A9/D1902E34 -> columnDeviceName/columnHost/columnPort/columnVncPort
//     _8F189081   -> Game.DeviceInfo（已作为独立文件落地）
//     _1ABE3A8E   -> 连接流程闭包（已内联为局部变量，不再需要）
//
// Pilot 侧接线：
//     _6B9749A3.B695452A(ip)              -> DRV.Instance.ConnectRemote(ip)
//     SimulatedKeyMouse._10AB2FB3(m, a)   -> SimulatedKeyMouse.Connect(m, a)
//     AppConfig.Instance._90AFB431(...)   -> AppConfig.Instance.ReadValue(...)
//     AppConfig.Instance._808E7EAE(...)   -> AppConfig.Instance.WriteValue(...)
//     E7A67486.DC3E4DA4(this, "...")      -> FormTitle.AttachTitle(this, "...")
//     Global.B50D6BB4 / Global.C03F9BB4   -> Global.g_TargetHost / Global.g_CompatIndex
//     QPNative._40235B2B()                -> QPNative.LeaveLogin()
// ============================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 局域网连接窗体
/// 维护手动添加的设备列表（持久化到配置键 LocalNetworkDevices），
/// 选中设备后先做 TCP 连通性测试，再建立 DMA（RPC）与键鼠连接。
/// </summary>
public partial class LocalNetworkForm : Form
{
	/// <summary>
	/// 日志级别（对应混淆枚举 C928FE92）
	/// </summary>
	internal enum NetworkLogLevel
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
	/// host名称。
	/// </summary>
	private string hostName = string.Empty;
	/// <summary>
	/// compat序号。
	/// </summary>
	private int compatIndex;
	/// <summary>
	/// devices。
	/// </summary>
	private readonly List<DeviceInfo> devices = new List<DeviceInfo>();
	/// <summary>
	/// 是否已成功连接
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
	/// 已连接的设备名称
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
	/// 连接使用的兼容性索引
	/// </summary>
	public int CompatIndex
	{
		get => compatIndex;
		/// <summary>
		/// compat序号。
		/// </summary>
		internal set => compatIndex = value;
	}

	public LocalNetworkForm()
	{
		InitializeComponent();
	}

	/// <summary>
	/// 本地Network窗体_加载。
	/// </summary>
	private void LocalNetworkForm_Load(object sender, EventArgs e)
	{
		FormTitle.AttachTitle(this, "局域网连接");
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		base.StartPosition = FormStartPosition.CenterScreen;
		LoadConnectionSettings();
		InitializeLog();
		listViewDevices.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
		ImageList imageList = new ImageList();
		imageList.ImageSize = new Size(1, 24);
		listViewDevices.SmallImageList = imageList;
		LoadDeviceList();
		UpdateHardwareInputsEnabled();
	}

	/// <summary>
	/// 日志框初始化与开场提示
	/// </summary>
	private void InitializeLog()
	{
		txtLogOutput.ReadOnly = true;
		txtLogOutput.BackColor = Color.FromArgb(25, 25, 25);
		txtLogOutput.ForeColor = Color.White;
		txtLogOutput.Font = new Font("Consolas", 8.25f, FontStyle.Regular);
		AppendLog("📡 局域网连接准备就绪");
		AppendLog("💡 使用'手动添加'添加您的设备，支持编辑和删除");
	}

	/// <summary>
	/// 读取上次使用的键鼠模式
	/// </summary>
	private void LoadConnectionSettings()
	{
		try
		{
			bool useVnc = AppConfig.Instance.ReadValue("LastVnc", true);
			rdoVnc.Checked = useVnc;
			rdoHardware.Checked = !useVnc;
		}
		catch (Exception ex)
		{
			AppendLog("读取连接信息失败: " + ex.Message, NetworkLogLevel.Warning);
		}
	}

	/// <summary>
	/// 保存连接参数
	/// </summary>
	private void SaveConnectionSettings(string ip, string port, bool useVnc)
	{
		try
		{
			AppConfig.Instance.WriteValue("LastIP", ip);
			AppConfig.Instance.WriteValue("LastPort", port);
			AppConfig.Instance.WriteValue("LastVnc", useVnc);
			AppConfig.Instance.WriteValue("Pid", txtPid.Text);
			AppConfig.Instance.WriteValue("Vid", txtVid.Text);
			AppConfig.Instance.WriteValue("BoxPort", txtBoxPort.Text);
			AppConfig.Instance.WriteValue("BoxResolution", cmbResolution.SelectedIndex);
		}
		catch (Exception ex)
		{
			AppendLog("保存连接信息失败: " + ex.Message, NetworkLogLevel.Warning);
		}
	}

	/// <summary>
	/// 加载设备列表与硬件键鼠参数
	/// </summary>
	private void LoadDeviceList()
	{
		try
		{
			LoadSavedDevices();
			if (devices.Count == 0)
			{
				AppendLog("💡 使用'手动添加'添加您的设备");
			}
			txtPid.Text = AppConfig.Instance.ReadValue("Pid", "");
			txtVid.Text = AppConfig.Instance.ReadValue("Vid", "");
			txtBoxPort.Text = AppConfig.Instance.ReadValue("BoxPort", "5555");
			cmbResolution.SelectedIndex = AppConfig.Instance.ReadValue("BoxResolution", 0);
		}
		catch (Exception ex)
		{
			AppendLog("加载设备列表失败: " + ex.Message, NetworkLogLevel.Warning);
		}
	}

	/// <summary>
	/// rdo硬件_勾选变更。
	/// </summary>
	private void rdoHardware_CheckedChanged(object sender, EventArgs e)
	{
		UpdateHardwareInputsEnabled();
	}

	/// <summary>
	/// 仅硬件键鼠模式下允许编辑 PID/VID/端口/分辨率
	/// </summary>
	private void UpdateHardwareInputsEnabled()
	{
		bool isHardware = rdoHardware.Checked;
		txtPid.Enabled = isHardware;
		txtVid.Enabled = isHardware;
		txtBoxPort.Enabled = isHardware;
		cmbResolution.Enabled = isHardware;
	}

	/// <summary>
	/// btnManage设备s_点击。
	/// </summary>
	private void btnManageDevices_Click(object sender, EventArgs e)
	{
		DeviceInfo selected = null;
		int selectedIndex = -1;
		if (listViewDevices.SelectedItems.Count > 0)
		{
			selected = listViewDevices.SelectedItems[0].Tag as DeviceInfo;
			selectedIndex = listViewDevices.SelectedItems[0].Index;
		}
		using DeviceManagerForm deviceManagerForm = new DeviceManagerForm(selected, selectedIndex);
		if (deviceManagerForm.ShowDialog() == DialogResult.OK)
		{
			ClearDeviceList();
			AppendLog("✅ 设备列表已更新", NetworkLogLevel.Success);
		}
	}

	/// <summary>
	/// 清空设备列表。
	/// </summary>
	private void ClearDeviceList()
	{
		listViewDevices.Items.Clear();
		devices.Clear();
		LoadSavedDevices();
	}

	/// <summary>
	/// 删除选中设备并落盘
	/// </summary>
	private void btnDeleteDevice_Click(object sender, EventArgs e)
	{
		if (listViewDevices.SelectedItems.Count == 0)
		{
			AppendLog("⚠️ 请先选择要删除的设备", NetworkLogLevel.Warning);
			return;
		}
		ListViewItem item = listViewDevices.SelectedItems[0];
		if (item.Tag is DeviceInfo device && MessageBox.Show($"确定要删除设备 {device.Name} ({device.Host}:{device.Port}) 吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			listViewDevices.Items.Remove(item);
			devices.Remove(device);
			SaveDeviceList();
			AppendLog("✅ 已删除设备: " + device.Name, NetworkLogLevel.Success);
		}
	}

	/// <summary>
	/// 编辑选中设备（跳转到管理设备）
	/// </summary>
	private void btnEditDevice_Click(object sender, EventArgs e)
	{
		if (listViewDevices.SelectedItems.Count == 0)
		{
			AppendLog("⚠️ 请先选择要修改的设备", NetworkLogLevel.Warning);
		}
		else if (listViewDevices.SelectedItems[0].Tag is DeviceInfo device)
		{
			AppendLog("📝 要编辑设备 " + device.Name + "，请使用管理设备功能");
		}
	}

	/// <summary>
	/// 设备列表落盘：host:port:name:vncPort|...
	/// </summary>
	private void SaveDeviceList()
	{
		try
		{
			string[] entries = devices.Select((DeviceInfo device) => $"{device.Host}:{device.Port}:{device.Name}:{device.VncPort}").ToArray();
			string joined = string.Join("|", entries);
			AppConfig.Instance.WriteValue("LocalNetworkDevices", joined);
			AppendLog("💾 设备列表已保存");
		}
		catch (Exception ex)
		{
			AppendLog("❌ 保存设备列表失败: " + ex.Message, NetworkLogLevel.Error);
		}
	}

	/// <summary>
	/// 从配置读取设备列表并填充 ListView
	/// </summary>
	private void LoadSavedDevices()
	{
		try
		{
			string raw = AppConfig.Instance.ReadValue("LocalNetworkDevices", "");
			if (string.IsNullOrEmpty(raw))
			{
				return;
			}
			string[] entries = raw.Split('|');
			foreach (string entry in entries)
			{
				if (string.IsNullOrEmpty(entry))
				{
					continue;
				}
				string[] fields = entry.Split(':');
				if (fields.Length >= 3)
				{
					DeviceInfo device = new DeviceInfo
					{
						Host = fields[0],
						Port = (int.TryParse(fields[1], out int port) ? port : 5555),
						Name = fields[2],
						VncPort = ((fields.Length >= 4 && int.TryParse(fields[3], out int vncPort)) ? vncPort : 5900),
						Remark = "未测试"
					};
					AddDeviceRow(device);
				}
			}
			AppendLog($"📂 已加载 {devices.Count} 个保存的设备");
		}
		catch (Exception ex)
		{
			AppendLog("❌ 加载设备列表失败: " + ex.Message, NetworkLogLevel.Error);
		}
	}

	/// <summary>
	/// 把一台设备加入列表并按备注状态着色
	/// </summary>
	private void AddDeviceRow(DeviceInfo device)
	{
		ListViewItem item = new ListViewItem(device.Name);
		item.SubItems.Add(device.Host);
		item.SubItems.Add(device.Port.ToString());
		item.SubItems.Add(device.VncPort.ToString());
		item.Tag = device;
		switch (device.Remark)
		{
			case "在线":
				item.ForeColor = Color.LimeGreen;
				break;
			case "离线":
				item.ForeColor = Color.Red;
				break;
			case "未知":
			case "未测试":
				item.ForeColor = Color.Orange;
				break;
			default:
				item.ForeColor = Color.White;
				break;
		}
		listViewDevices.Items.Add(item);
		devices.Add(device);
	}

	/// <summary>
	/// btn连接_点击。
	/// </summary>
	private void btnConnect_Click(object sender, EventArgs e)
	{
		if (listViewDevices.SelectedItems.Count == 0)
		{
			AppendLog("⚠️ 请先选择一个设备", NetworkLogLevel.Warning);
		}
		else if (!(listViewDevices.SelectedItems[0].Tag is DeviceInfo device))
		{
			AppendLog("❌ 获取设备信息失败", NetworkLogLevel.Error);
		}
		else
		{
			ConnectSelectedDevice(device);
		}
	}

	/// <summary>
	/// 连接选中设备：TCP 连通性测试 → DMA(RPC) + 键鼠
	/// 流程跑在线程池上，UI 更新统一 Invoke 回主线程。
	/// </summary>
	private void ConnectSelectedDevice(DeviceInfo device)
	{
		btnConnect.Text = "连接中...";
		btnConnect.Enabled = false;
		AppendLog($"🔗 正在连接到 {device.Host}:{device.Port}...");
		bool useVnc = rdoVnc.Checked;
		AppendLog("📱 使用" + (useVnc ? "VNC" : "硬件") + "键鼠模式");
		if (!useVnc)
		{
			string pid = txtPid.Text.Trim();
			string vid = txtVid.Text.Trim();
			string port = txtBoxPort.Text.Trim();
			if (string.IsNullOrEmpty(pid) || string.IsNullOrEmpty(vid) || string.IsNullOrEmpty(port))
			{
				AppendLog("❌ 硬件模式下PID、VID、端口不能为空", NetworkLogLevel.Error);
				btnConnect.Text = "连接";
				btnConnect.Enabled = true;
				return;
			}
			AppendLog("🔧 硬件参数: PID=" + pid + ", VID=" + vid + ", Port=" + port);
		}
		int keyMouseMode = 0;
		string[] keyMouseArgs = new string[2] { device.Host, device.VncPort.ToString() };
		if (rdoHardware.Checked)
		{
			keyMouseMode = 1;
			AppConfig.Instance.WriteValue("Pid", txtPid.Text);
			AppConfig.Instance.WriteValue("Vid", txtVid.Text);
			AppConfig.Instance.WriteValue("BoxPort", txtBoxPort.Text);
			AppConfig.Instance.WriteValue("BoxResolution", cmbResolution.SelectedIndex);
			AppConfig.Instance.WriteValue("LastVnc", false);
			(int width, int height) = GetResolution(cmbResolution.SelectedIndex);
			keyMouseArgs = new string[5] { txtPid.Text, txtVid.Text, txtBoxPort.Text, width.ToString(), height.ToString() };
		}
		else
		{
			AppConfig.Instance.WriteValue("LastVnc", true);
		}
		Task.Run(async delegate
		{
			try
			{
				bool reachable = await TestDeviceAsync(device);
				Invoke((Action)delegate
				{
					if (reachable)
					{
						if (ConnectDevice(device, keyMouseArgs, keyMouseMode, 0))
						{
							AppendLog($"✅ 成功连接到 {device.Host}:{device.Port}", NetworkLogLevel.Success);
							AppendLog("🎯 局域网连接已建立", NetworkLogLevel.Success);
							SaveConnectionSettings(device.Host, device.Port.ToString(), useVnc);
							Connected = true;
							HostName = device.Name;
							CompatIndex = 0;
							Global.g_TargetHost = device.Host;
							Global.g_CompatIndex = 0;
							base.DialogResult = DialogResult.OK;
							Close();
						}
						else
						{
							btnConnect.Text = "连接";
							btnConnect.Enabled = true;
						}
					}
					else
					{
						AppendLog($"❌ 无法连接到 {device.Host}:{device.Port}", NetworkLogLevel.Error);
						AppendLog("💡 请检查目标设备是否在线并开启了相应服务");
						btnConnect.Text = "连接";
						btnConnect.Enabled = true;
					}
				});
			}
			catch (Exception ex)
			{
				Invoke((Action)delegate
				{
					AppendLog("❌ 连接过程发生异常：" + ex.Message, NetworkLogLevel.Error);
					btnConnect.Text = "连接";
					btnConnect.Enabled = true;
				});
			}
		});
	}

	/// <summary>
	/// 建立 DMA（RPC）+ 键鼠连接
	/// </summary>
	private bool ConnectDevice(DeviceInfo device, string[] keyMouseArgs, int keyMouseMode, int compatibility = 0)
	{
		try
		{
			AppendLog($"🔗 正在建立到 {device.Host}:{device.Port} 的连接...");
			AppendLog("📊 连接模式: " + ((keyMouseMode == 0) ? "VNC" : "硬件键鼠"));
			AppendLog("📋 连接参数: [" + string.Join(", ", keyMouseArgs) + "]");
			AppendLog("🔧 兼容性模式: " + ((compatibility == 0) ? "兼容" : "极致"));
			AppendLog("🎯 目标设备IP: " + device.Host);
			if (DRV.Instance.ConnectRemote(device.Host, compatibility))
			{
				AppendLog("✅ DMA连接成功", NetworkLogLevel.Success);
				bool ok = SimulatedKeyMouse.Connect(keyMouseMode, keyMouseArgs);
				if (ok)
				{
					AppendLog("✅ 键鼠连接成功", NetworkLogLevel.Success);
				}
				else
				{
					AppendLog("❌ 键鼠连接失败", NetworkLogLevel.Error);
				}
				return ok;
			}
			AppendLog("❌ DMA连接失败", NetworkLogLevel.Error);
			return false;
		}
		catch (Exception ex)
		{
			AppendLog("❌ 连接异常: " + ex.Message, NetworkLogLevel.Error);
			return false;
		}
	}

	/// <summary>
	/// 分辨率下拉索引 → (宽, 高)
	/// </summary>
	private (int Width, int Height) GetResolution(int index)
	{
		return index switch
		{
			0 => (Width: 1920, Height: 1080),
			1 => (Width: 1680, Height: 1050),
			2 => (Width: 1600, Height: 1200),
			3 => (Width: 1440, Height: 900),
			4 => (Width: 1400, Height: 1050),
			5 => (Width: 1366, Height: 768),
			6 => (Width: 1280, Height: 1024),
			7 => (Width: 1280, Height: 960),
			8 => (Width: 1280, Height: 800),
			9 => (Width: 1280, Height: 768),
			10 => (Width: 1280, Height: 720),
			11 => (Width: 1152, Height: 864),
			_ => (Width: 1280, Height: 720),
		};
	}

	/// <summary>
	/// 本机端口是否可用（连不上 = 可用）
	/// </summary>
	private bool IsPortAvailable(int port)
	{
		try
		{
			using TcpClient tcpClient = new TcpClient();
			IAsyncResult asyncResult = tcpClient.BeginConnect("127.0.0.1", port, null, null);
			if (asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(100.0)))
			{
				try
				{
					tcpClient.EndConnect(asyncResult);
					return false;
				}
				catch
				{
					return true;
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	/// <summary>
	/// 从基础端口开始随机找一个可用端口
	/// </summary>
	private int FindAvailablePort(int basePort, int maxAttempts = 100)
	{
		Random random = new Random();
		for (int i = 0; i < maxAttempts; i++)
		{
			int candidate = basePort + random.Next(1, 10000);
			if (candidate > 65535)
			{
				candidate = basePort + random.Next(1, 1000);
			}
			if (IsPortAvailable(candidate))
			{
				AppendLog($"✅ 找到可用端口: {candidate}", NetworkLogLevel.Success);
				return candidate;
			}
			AppendLog($"⚠️ 端口 {candidate} 已被占用，继续查找...", NetworkLogLevel.Warning);
		}
		AppendLog($"❌ 未能找到可用端口 (基础端口: {basePort})", NetworkLogLevel.Error);
		return -1;
	}

	/// <summary>
	/// TCP 连通性测试：5 秒超时
	/// </summary>
	private async Task<bool> TestDeviceAsync(DeviceInfo device)
	{
		AppendLog($"🔍 正在测试TCP端口 {device.Port} 连接...");
		TcpClient tcpClient = new TcpClient();
		try
		{
			Task connectTask = tcpClient.ConnectAsync(device.Host, device.Port);
			Task completed = await Task.WhenAny(connectTask, Task.Delay(5000));
			if (completed == connectTask && tcpClient.Connected)
			{
				AppendLog($"✅ TCP端口 {device.Port} 连接成功", NetworkLogLevel.Success);
				return true;
			}
			AppendLog($"❌ TCP端口 {device.Port} 连接超时或失败", NetworkLogLevel.Error);
			return false;
		}
		catch (Exception ex)
		{
			AppendLog("❌ 连通性测试异常: " + ex.Message, NetworkLogLevel.Error);
			return false;
		}
		finally
		{
			tcpClient.Dispose();
		}
	}

	/// <summary>
	/// 追加一条带时间戳与颜色的日志
	/// </summary>
	internal void AppendLog(string message, NetworkLogLevel level = NetworkLogLevel.Info)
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
		string text = "[" + timestamp + "] " + message + "\r\n";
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
	private Color GetLevelColor(NetworkLogLevel level)
	{
		return level switch
		{
			NetworkLogLevel.Info => Color.White,
			NetworkLogLevel.Success => Color.LimeGreen,
			NetworkLogLevel.Warning => Color.Orange,
			NetworkLogLevel.Error => Color.Red,
			NetworkLogLevel.Detail => Color.Gray,
			NetworkLogLevel.Hint => Color.Cyan,
			_ => Color.White,
		};
	}

	/// <summary>
	/// listView设备s_选中序号变更。
	/// </summary>
	private void listViewDevices_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool hasSelection = listViewDevices.SelectedItems.Count > 0;
		btnConnect.Enabled = hasSelection;
	}

	/// <summary>
	/// listView设备s_双点击。
	/// </summary>
	private void listViewDevices_DoubleClick(object sender, EventArgs e)
	{
		if (listViewDevices.SelectedItems.Count > 0)
		{
			btnConnect_Click(sender, e);
		}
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
