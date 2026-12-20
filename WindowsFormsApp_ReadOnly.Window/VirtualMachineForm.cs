using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 虚拟机连接窗体
/// 提供虚拟机列表显示、连接选择、兼容性设置等功能
/// </summary>
public partial class VirtualMachineForm : Form
{
	/// <summary>
	/// 是否正在拖拽窗体
	/// </summary>
	private bool isDragging;

	/// <summary>
	/// 拖拽起始点坐标
	/// </summary>
	private Point startPoint = new Point(0, 0);

	/// <summary>
	/// 虚拟机列表
	/// </summary>
	private List<VirtualMachine> virtualMachines = new List<VirtualMachine>();

	/// <summary>
	/// 选中的虚拟机名称
	/// </summary>
	public string SelectedVMName { get; private set; } = "";

	/// <summary>
	/// 连接是否成功
	/// </summary>
	public bool ConnectionSuccess { get; private set; }

	/// <summary>
	/// 选中的兼容性模式（0=兼容, 1=极致）
	/// </summary>
	public int SelectedCompatibility { get; private set; }

	/// <summary>
	/// 构造函数
	/// 初始化虚拟机连接窗体，加载配置信息
	/// </summary>
	public VirtualMachineForm()
	{
		InitializeComponent();
		//Login.Start(); // 已注释的登录启动代码
		// 设置窗体在屏幕中央显示
		base.StartPosition = FormStartPosition.CenterScreen;
		// 从配置文件加载上次的设置
		txtPid.Text = AppConfig.Instance.ReadValue("Pid", "");
		txtVid.Text = AppConfig.Instance.ReadValue("Vid", "");
		txtPort.Text = AppConfig.Instance.ReadValue("Port", "");
		rdoVnc.Checked = AppConfig.Instance.ReadValue("Vnc", defaultValue: true);
		rdoBox.Checked = !rdoVnc.Checked;
		cmbResolution.SelectedIndex = AppConfig.Instance.ReadValue("BoxResolution", 0);
		cmbCompatibility.SelectedIndex = AppConfig.Instance.ReadValue("Compatibility", 0);
		// 注册 Box 连接方式变化事件
		rdoBox.CheckedChanged += rdoBox_CheckedChanged;
		// 根据当前连接方式更新控件状态
		UpdateControlsState();
		// 设置虚拟机列表视图的字体
		listViewVMs.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular);
		// 创建图像列表用于设置列表项行高
		ImageList smallImageList = new ImageList
		{
			ImageSize = new Size(1, 32) // 通过设置图像高度来控制行高
		};
		listViewVMs.SmallImageList = smallImageList;
	}

	/// <summary>
	/// 窗体加载事件处理
	/// 注册日志记录器并初始化加载虚拟机列表
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void VirtualMachineForm_Load(object sender, EventArgs e)
	{
		// 注册虚拟机窗体的日志记录器，将日志输出到界面
		Log.RegisterVirtualMachineFormLogger(delegate(string message, LogLevel level)
		{
			LogMessage(message, level);
		});
		Log.ToVMInfo("🔍 正在扫描虚拟机列表...");
		LoadVirtualMachines();
	}

	/// <summary>
	/// 加载虚拟机列表
	/// 从 VMware 获取所有虚拟机信息并显示在列表视图中
	/// </summary>
	private void LoadVirtualMachines()
	{
		try
		{
			// 清空现有列表
			listViewVMs.Items.Clear();
			virtualMachines.Clear();
			// 获取所有虚拟机信息
			virtualMachines = VMware.GetAllVMInfo();
			if (virtualMachines.Count == 0)
			{
				Log.ToVMError("⚠️ 未发现运行中的虚拟机");
				Log.ToVMError("💡 请确保已启动且有虚拟机正在运行");
				return;
			}
			// 遍历虚拟机列表，添加到 ListView
			foreach (VirtualMachine virtualMachine in virtualMachines)
			{
				ListViewItem listViewItem = new ListViewItem(virtualMachine.VMName);
				listViewItem.SubItems.Add(virtualMachine.IsRunning ? "运行中" : "已停止");
				listViewItem.SubItems.Add((virtualMachine.VNCPort > 0) ? virtualMachine.VNCPort.ToString() : "无");
				listViewItem.SubItems.Add(virtualMachine.PID.ToString());
				listViewItem.SubItems.Add(virtualMachine.UseNamedFile ? "TRUE" : "FALSE");
				// 将虚拟机对象存储在 Tag 中，方便后续使用
				listViewItem.Tag = virtualMachine;
				// 根据虚拟机状态设置不同的颜色
				// 红色：未使用命名文件（无法连接）
				if (!virtualMachine.UseNamedFile)
				{
					listViewItem.ForeColor = Color.Red;
				}
				// 绿色：运行中且配置正确
				else if (virtualMachine.IsRunning)
				{
					listViewItem.ForeColor = Color.LimeGreen;
				}
				// 橙色：已停止
				else
				{
					listViewItem.ForeColor = Color.Orange;
				}
				listViewVMs.Items.Add(listViewItem);
			}
			Log.ToVMSuccess($"✅ 发现 {virtualMachines.Count} 个虚拟机");
			VmPreference.FocusListView(listViewVMs, virtualMachines);
		}
		catch (Exception ex)
		{
			Log.ToVMError("❌ 加载虚拟机列表失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 刷新按钮点击事件处理
	/// 重新加载虚拟机列表
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnRefresh_Click(object sender, EventArgs e)
	{
		Log.ToVMInfo("🔄 正在刷新虚拟机列表...");
		LoadVirtualMachines();
	}

	/// <summary>
	/// 连接按钮点击事件处理
	/// 连接到选中的虚拟机，支持 VNC 和 Box 两种连接方式
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnConnect_Click(object sender, EventArgs e)
	{
		// 检查是否选中了虚拟机
		if (listViewVMs.SelectedItems.Count == 0)
		{
			Log.ToVMWarning("⚠️ 请先选择一个虚拟机");
			return;
		}
		if (!(listViewVMs.SelectedItems[0].Tag is VirtualMachine virtualMachine))
		{
			LogMessage("❌ 获取虚拟机信息失败", LogLevel.Error);
			return;
		}
		// 检查虚拟机是否使用命名文件（必须为 TRUE 才能连接）
		if (!virtualMachine.UseNamedFile)
		{
			LogMessage("❌ 虚拟机 '" + virtualMachine.VMName + "' 初始化为假，无法连接", LogLevel.Error);
			LogMessage("💡 请检查虚拟机的mainMem.useNamedFile配置");
			MessageBox.Show("虚拟机 '" + virtualMachine.VMName + "' 的初始化设置为假。\n\nmainMem.useNamedFile = \"FALSE\"\n\n此配置下无法正常连接，请修改为\"TRUE\"", "初始化配置错误", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		VmPreference.PrepareConnectionSession(virtualMachine.PID);
		LogMessage("🔗 正在连接到虚拟机: " + virtualMachine.VMName + "...");
		int index = 0;
		// 默认使用 VNC 连接方式
		string[] args = new string[2]
		{
			"localhost",
			virtualMachine.VNCPort.ToString()
		};
		// 如果选择 Box 连接方式，使用不同的参数
		if (rdoBox.Checked)
		{
			index = 1; // Box 连接方式索引为 1
			// 保存 Box 连接配置到配置文件
			AppConfig.Instance.WriteValue("Pid", txtPid.Text);
			AppConfig.Instance.WriteValue("Vid", txtVid.Text);
			AppConfig.Instance.WriteValue("Port", txtPort.Text);
			AppConfig.Instance.WriteValue("BoxResolution", cmbResolution.SelectedIndex);
			AppConfig.Instance.WriteValue("Vnc", value: false);
			// 获取选中的分辨率（宽度和高度）
			(int, int) tuple = SelectResolution(cmbResolution.SelectedIndex);
			string text = tuple.Item1.ToString(); // 宽度
			string text2 = tuple.Item2.ToString(); // 高度
			// Box 连接参数：PID, VID, Port, Width, Height
			args = new string[5] { txtPid.Text, txtVid.Text, txtPort.Text, text, text2 };
		}
		// 连接到虚拟机
		if (ConnectToVirtualMachine(virtualMachine, args, index, cmbCompatibility.SelectedIndex))
		{
			AppConfig.Instance.WriteValue("Compatibility", cmbCompatibility.SelectedIndex);
			// 设置连接结果属性
			VmPreference.RememberVm(virtualMachine);
			SelectedVMName = virtualMachine.VMName;
			SelectedCompatibility = cmbCompatibility.SelectedIndex;
			ConnectionSuccess = true;
			LogMessage("✅ 成功连接到虚拟机: " + virtualMachine.VMName, LogLevel.Success);
			// 注销日志记录器并关闭窗体
			Log.UnregisterVirtualMachineFormLogger();
			base.DialogResult = DialogResult.OK;
			Close();
		}
		else
		{
			LogMessage("❌ 连接虚拟机失败: " + virtualMachine.VMName, LogLevel.Error);
		}
	}

	/// <summary>
	/// 检查端口是否可用
	/// 通过尝试绑定端口来判断端口是否被占用
	/// </summary>
	/// <param name="port">要检查的端口号</param>
	/// <returns>端口是否可用</returns>
	private bool IsPortAvailable(int port)
	{
		try
		{
			using TcpClient tcpClient = new TcpClient();
			// 尝试异步连接到本地端口
			IAsyncResult asyncResult = tcpClient.BeginConnect("127.0.0.1", port, null, null);
			// 等待连接结果，超时时间 100 毫秒
			if (asyncResult.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(100.0)))
			{
				try
				{
					// 如果连接成功，说明端口已被占用
					tcpClient.EndConnect(asyncResult);
					return false;
				}
				catch
				{
					// 连接失败，说明端口可用
					return true;
				}
			}
			// 超时未连接，说明端口可用
			return true;
		}
		catch
		{
			// 发生异常，假设端口可用
			return true;
		}
	}

	/// <summary>
	/// 生成可用端口
	/// 在基础端口附近随机查找可用端口，最多尝试指定次数
	/// </summary>
	/// <param name="basePort">基础端口号</param>
	/// <param name="maxAttempts">最大尝试次数，默认 100 次</param>
	/// <returns>找到的可用端口号，如果未找到则返回 -1</returns>
	private int GenerateAvailablePort(int basePort, int maxAttempts = 100)
	{
		Random random = new Random();
		for (int i = 0; i < maxAttempts; i++)
		{
			// 在基础端口基础上随机增加一个偏移量
			int num = random.Next(1, 10000);
			int num2 = basePort + num;
			// 如果端口号超过最大值，使用较小的偏移量
			if (num2 > 65535)
			{
				num2 = basePort + random.Next(1, 1000);
			}
			// 检查端口是否可用
			if (IsPortAvailable(num2))
			{
				LogMessage($"✅ 找到可用端口: {num2}", LogLevel.Success);
				return num2;
			}
			LogMessage($"⚠️ 端口 {num2} 已被占用，继续查找...", LogLevel.Warning);
		}
		LogMessage($"❌ 未能找到可用端口 (基础端口: {basePort})", LogLevel.Error);
		return -1;
	}

	/// <summary>
	/// 连接到虚拟机
	/// 先连接 DMA（直接内存访问），然后连接模拟键鼠
	/// </summary>
	/// <param name="vm">虚拟机对象</param>
	/// <param name="args">连接参数数组（VNC 或 Box 连接参数）</param>
	/// <param name="index">连接方式索引（0=VNC, 1=Box）</param>
	/// <param name="compatibility">兼容性模式（0=兼容, 1=极致）</param>
	/// <returns>连接是否成功</returns>
	private bool ConnectToVirtualMachine(VirtualMachine vm, string[] args, int index, int compatibility)
	{
		// 先连接 DMA（直接内存访问）
		if (!DRV.Instance.ConnectDMA(vm.PID, compatibility))
		{
			return false;
		}
		// DNF 进程只影响读内存，键鼠通道不需要它。访客还没开游戏也放行，
		// 主循环（AotuThread）会每 5 秒静默补绑一次。
		if (!DRV.Instance.EnsureGameProcess("DNF.exe"))
		{
			Log.ToVMWarning("⚠️ 虚拟机已连上，访客内暂无 DNF.exe：键鼠先可用，游戏启动后自动补绑");
		}
		// 告诉 Hook 通道目标虚拟机进程（作者 6.16 用的就是这条）
		Tool.KeyMouse.KernelKeyMouse.VmPid = vm.PID;
		Tool.KeyMouse.HookKeyMouse.VmPid = vm.PID;
		// 然后连接模拟键鼠
		return SimulatedKeyMouse.Connect(index, args);
	}

	/// <summary>
	/// 选择分辨率
	/// 根据索引返回对应的分辨率（宽度和高度）
	/// </summary>
	/// <param name="index">分辨率索引（0-11）</param>
	/// <returns>分辨率元组（宽度, 高度）</returns>
	private (int Width, int Height) SelectResolution(int index)
	{
		return index switch
		{
			0 => (Width: 1920, Height: 1080),  // 1920x1080 (Full HD)
			1 => (Width: 1680, Height: 1050),  // 1680x1050
			2 => (Width: 1600, Height: 1200),  // 1600x1200
			3 => (Width: 1440, Height: 900),   // 1440x900
			4 => (Width: 1400, Height: 1050),  // 1400x1050
			5 => (Width: 1366, Height: 768),   // 1366x768
			6 => (Width: 1280, Height: 1024),  // 1280x1024
			7 => (Width: 1280, Height: 960),  // 1280x960
			8 => (Width: 1280, Height: 800),   // 1280x800
			9 => (Width: 1280, Height: 768),   // 1280x768
			10 => (Width: 1280, Height: 720),  // 1280x720 (HD)
			11 => (Width: 1152, Height: 864),  // 1152x864
			_ => (Width: 1280, Height: 720),   // 默认分辨率
		};
	}

	/// <summary>
	/// 记录日志消息
	/// 在日志输出框中显示带时间戳和颜色的日志消息（线程安全）
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="level">日志级别，默认为 Info</param>
	private void LogMessage(string message, LogLevel level = LogLevel.Info)
	{
		// 如果不在UI线程，则切换到UI线程
		if (txtLogOutput.InvokeRequired)
		{
			Invoke((Action)delegate
			{
				LogMessage(message, level);
			});
			return;
		}
		// 格式化日志消息（带时间戳）
		string text = DateTime.Now.ToString("HH:mm:ss");
		string text2 = "[" + text + "]\n" + message + "\r\n\n";
		Color logColor = GetLogColor(level);
		// 追加文本并设置颜色
		int length = txtLogOutput.Text.Length;
		txtLogOutput.AppendText(text2);
		txtLogOutput.SelectionStart = length;
		txtLogOutput.SelectionLength = text2.Length;
		txtLogOutput.SelectionColor = logColor;
		txtLogOutput.SelectionStart = txtLogOutput.Text.Length;
		txtLogOutput.SelectionLength = 0;
		// 滚动到底部
		txtLogOutput.ScrollToCaret();
	}

	/// <summary>
	/// 获取日志颜色
	/// 根据日志级别返回对应的颜色
	/// </summary>
	/// <param name="level">日志级别</param>
	/// <returns>日志颜色</returns>
	private Color GetLogColor(LogLevel level)
	{
		return level switch
		{
			LogLevel.Info => Color.White, 
			LogLevel.Success => Color.LimeGreen, 
			LogLevel.Warning => Color.Orange, 
			LogLevel.Error => Color.Red, 
			LogLevel.Debug => Color.Gray, 
			LogLevel.Important => Color.Cyan, 
			_ => Color.White, 
		};
	}

	/// <summary>
	/// 头部面板鼠标按下事件处理
	/// 开始拖拽窗体
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">鼠标事件参数</param>
	private void panelHeader_MouseDown(object sender, MouseEventArgs e)
	{
		// 只有左键按下时才开始拖拽
		if (e.Button == MouseButtons.Left)
		{
			isDragging = true;
			// 记录拖拽起始点（相对于面板的坐标）
			startPoint = new Point(e.X, e.Y);
		}
	}

	/// <summary>
	/// 头部面板鼠标移动事件处理
	/// 拖拽窗体移动
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">鼠标事件参数</param>
	private void panelHeader_MouseMove(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			// 将鼠标位置转换为屏幕坐标
			Point point = PointToScreen(e.Location);
			// 计算窗体新位置（屏幕坐标减去起始点偏移）
			base.Location = new Point(point.X - startPoint.X, point.Y - startPoint.Y);
		}
	}

	/// <summary>
	/// 头部面板鼠标释放事件处理
	/// 结束拖拽窗体
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">鼠标事件参数</param>
	private void panelHeader_MouseUp(object sender, MouseEventArgs e)
	{
		isDragging = false;
	}

	/// <summary>
	/// 最小化按钮点击事件处理
	/// 最小化窗体
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	/// <summary>
	/// 关闭按钮点击事件处理
	/// 注销日志记录器，设置对话框结果为取消，退出登录并关闭窗体
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnClose_Click(object sender, EventArgs e)
	{
		// 注销虚拟机窗体的日志记录器
		Log.UnregisterVirtualMachineFormLogger();
		// 设置对话框结果为取消
		base.DialogResult = DialogResult.Cancel;
		// 退出登录
		QPNative.LeaveLogin();
		Close();
	}

	/// <summary>
	/// 虚拟机列表双击事件处理
	/// 双击虚拟机项时触发连接操作
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void listViewVMs_DoubleClick(object sender, EventArgs e)
	{
		btnConnect_Click(sender, e);
	}

	/// <summary>
	/// 虚拟机列表选择变化事件处理
	/// 根据选中的虚拟机状态更新连接按钮的文本、颜色和启用状态
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void listViewVMs_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool flag = listViewVMs.SelectedItems.Count > 0;
		btnConnect.Enabled = flag;
		if (flag)
		{
			// 获取选中的虚拟机对象
			if (listViewVMs.SelectedItems[0].Tag is VirtualMachine virtualMachine)
			{
				// 只有运行中且使用命名文件的虚拟机才能连接
				btnConnect.Enabled = virtualMachine.IsRunning && virtualMachine.UseNamedFile;
				// 根据虚拟机状态设置按钮文本和颜色
				// 红色：未使用命名文件，无法连接
				if (!virtualMachine.UseNamedFile)
				{
					btnConnect.Text = "无法连接";
					btnConnect.BackColor = Color.FromArgb(220, 53, 69);
				}
				// 黄色：未运行
				else if (!virtualMachine.IsRunning)
				{
					btnConnect.Text = "未运行";
					btnConnect.BackColor = Color.FromArgb(255, 193, 7);
				}
				// 绿色：可以连接
				else
				{
					btnConnect.Text = "连接";
					btnConnect.BackColor = Color.FromArgb(40, 167, 69);
				}
			}
		}
		else
		{
			// 未选中任何项时，恢复默认状态
			btnConnect.Text = "连接";
			btnConnect.BackColor = Color.FromArgb(40, 167, 69);
		}
	}

	/// <summary>
	/// Box 连接方式单选按钮状态变化事件处理
	/// 当连接方式改变时更新相关控件的启用状态
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void rdoBox_CheckedChanged(object sender, EventArgs e)
	{
		UpdateControlsState();
	}

	/// <summary>
	/// 更新控件状态
	/// 根据连接方式（VNC 或 Box）启用或禁用相关控件
	/// </summary>
	private void UpdateControlsState()
	{
		// 只有选择 Box 连接方式时才启用这些控件
		bool enabled = rdoBox.Checked;
		txtPid.Enabled = enabled;
		txtVid.Enabled = enabled;
		txtPort.Enabled = enabled;
		cmbResolution.Enabled = enabled;
	}
}
