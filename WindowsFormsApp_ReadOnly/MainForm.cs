using System;
using System.Collections.Generic;
using System.Reflection;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;
using WindowsFormsApp_ReadOnly.Window;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// 主窗体类
/// 应用程序的核心界面，负责游戏自动化控制、日志显示、状态监控等功能
/// </summary>
/// <remarks>
/// 设计器代码已分离到 MainForm.Designer.cs 文件中
/// </remarks>
public partial class MainForm : Form
{
	/// <summary>
	/// 是否正在监控/运行自动化任务
	/// </summary>
	private bool isMonitoring;

	/// <summary>
	/// 游戏自动化线程对象，负责执行游戏自动化任务
	/// </summary>
	private AotuThread gameAutoThread;

	/// <summary>
	/// 启动/停止按钮是否启用
	/// </summary>
	private bool isStartStopButtonEnabled = true;

	/// <summary>
	/// 配置按钮是否启用
	/// </summary>
	private bool isConfigButtonEnabled = true;

	/// <summary>
	/// 封包功能是否启用
	/// </summary>
	private bool isPacketFeatureEnabled;

	/// <summary>
	/// VNC 监控按钮是否启用（6.16：虚拟机/局域网连接后显示）
	/// </summary>
	private bool isMonitorFeatureEnabled = true;

	/// <summary>
	/// monitor窗体单例。
	/// </summary>
	private MonitorForm monitorFormInstance;
	/// <summary>
	/// 是否正在拖拽窗体
	/// </summary>
	private bool isDragging;

	/// <summary>
	/// 拖拽起始点坐标
	/// </summary>
	private Point startPoint = new Point(0, 0);

	/// <summary>
	/// 是否正在调整窗体大小
	/// </summary>
	private bool isResizing;

	/// <summary>
	/// 调整大小起始点坐标
	/// </summary>
	private Point resizeStartPoint = new Point(0, 0);

	/// <summary>
	/// 调整大小起始尺寸
	/// </summary>
	private Size resizeStartSize = new Size(0, 0);

	/// <summary>
	/// 已连接的虚拟机名称
	/// </summary>
	private string connectedVMName = "";

	/// <summary>
	/// 选中的兼容性模式（0=兼容，1=极致）
	/// </summary>
	private int selectedCompatibility;

	/// <summary>
	/// 设置窗体实例
	/// </summary>
	private SettingForm settingFormInstance;

	/// <summary>
	/// 封包窗体实例
	/// </summary>
	private PacketForm packetFormInstance;

	/// <summary>
	/// 监控窗体实例
	/// </summary>

	// 注意：控件字段声明和 InitializeComponent 方法已移至 MainForm.Designer.cs

	/// <summary>
	/// 主窗体单例实例
	/// </summary>
	public static MainForm Instance { get; private set; }

	/// <summary>
	/// 启动/停止按钮是否启用
	/// </summary>
	public bool IsStartStopButtonEnabled => isStartStopButtonEnabled;

	/// <summary>
	/// 配置按钮是否启用
	/// </summary>
	public bool IsConfigButtonEnabled => isConfigButtonEnabled;

	/// <summary>
	/// 封包功能是否启用
	/// </summary>
	public bool IsPacketFeatureEnabled => isPacketFeatureEnabled;

	/// <summary>
	/// 监控按钮是否启用
	/// </summary>

	/// <summary>
	/// 默认构造函数
	/// </summary>
	public MainForm()
	{
		InitializeComponent();
		Instance = this;
		// 注册日志输出回调
		Log.RegisterMainFormLogger(delegate(string message, LogLevel level)
		{
			LogMessage(message, level);
		});
		// 初始化游戏自动化线程
		gameAutoThread = new AotuThread();
		gameAutoThread.OnStatusUpdate += UpdateStatus;
		General.RoleStatusChanged += line =>
		{
			InvokeIfRequired(() =>
			{
				string compat = GetCompatibilityDisplayText();
				statusLabel.Text = $"{compat} · {line}";
			});
		};
		// 应用全局配置
		AppConfig.Instance.ApplyToGlobal();
	}

	/// <summary>
	/// 带虚拟机名称的构造函数
	/// </summary>
	/// <param name="vmName">虚拟机名称</param>
	public MainForm(string vmName)
		: this()
	{
		connectedVMName = vmName;
	}

	/// <summary>
	/// 带虚拟机名称和兼容性模式的构造函数
	/// </summary>
	/// <param name="vmName">虚拟机名称</param>
	/// <param name="compatibility">兼容性模式（0=兼容，1=极致）</param>
	public MainForm(string vmName, int compatibility)
		: this()
	{
		connectedVMName = vmName;
		selectedCompatibility = compatibility;
	}

	/// <summary>
	/// 窗体加载事件处理
	/// 初始化窗体界面、加载配置（画面监控已移除）
	/// </summary>
	private void MainForm_Load(object sender, EventArgs e)
	{
		// 动作日志的地图坐标来源：读不到（未进图/未连上）时返回 null，不影响主流程
		ActionLog.GameCoordProvider = delegate
		{
			try
			{
				return (CoordinateType?)Data.GetRoleCoordinate();
			}
			catch (Exception)
			{
				return null;
			}
		};
		ActionLog.Step("界面", "主窗体加载", "虚拟机=" + connectedVMName);
		if (!string.IsNullOrEmpty(connectedVMName))
		{
			lblTitle.Text = "🖥️ " + connectedVMName;
            lblLogTitle.Text = $"{lblLogTitle.Text}\t Version版本号 - {AppConfig.Instance.ReadValue("Card", "")}";
            Text = connectedVMName;
			LogMessage("🔗 已连接到虚拟机: " + connectedVMName, LogLevel.Success);
		}
		else
		{
			lblTitle.Text = "🎮 未成功连接到虚拟机";
		}
		LoadWindowSettings();
		SetPacketFeatureEnabled(false);
		SetMonitorFeatureEnabled(!string.IsNullOrEmpty(connectedVMName));
		AdjustButtonPositions();
		UpdatePacketButtonVisibility();
		base.SizeChanged += MainForm_SizeChanged;
		UpdateStatus("程序已就绪");
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		Log.ToActive("🚀 系统初始化完成");
		Log.ToActive("🔥 系统就绪，等待指令...");
	}

	/// <summary>
	/// 启动/停止按钮点击事件处理
	/// 切换自动化任务的启动和停止状态
	/// </summary>
	private void btnStartStop_Click(object sender, EventArgs e)
	{
		ActionLog.Step("界面", "点击启动/停止按钮", "当前状态=" + (isMonitoring ? "运行中" : "已停止"));
		if (!isMonitoring)
		{
			StartMonitoringThread();
		}
		else
		{
			StopMonitoringThread();
		}
	}

	/// <summary>
	/// 配置按钮点击事件处理
	/// 打开或激活设置窗体
	/// </summary>
	private void btnConfig_Click(object sender, EventArgs e)
	{
		ActionLog.Step("界面", "点击配置按钮");
		if (settingFormInstance != null && !settingFormInstance.IsDisposed)
		{
			// 2026-12-15 W25：SettingForm 的关闭按钮 btnClose_Click 走 Hide()，不会触发 FormClosed，
			// settingFormInstance 仍指向已隐藏窗体；旧写法只 Activate/BringToFront 对隐藏窗体无效，
			// 表现为「配置打开一次、关闭后再点打不开」。隐藏或最小化时先还原显示再前置。
			if (!settingFormInstance.Visible)
			{
				settingFormInstance.Show();
			}
			if (settingFormInstance.WindowState == FormWindowState.Minimized)
			{
				settingFormInstance.WindowState = FormWindowState.Normal;
			}
			settingFormInstance.Activate();
			settingFormInstance.BringToFront();
			return;
		}
		settingFormInstance = new SettingForm();
		settingFormInstance.SettingsSaved += delegate
		{
			LoadWindowSettings();
			LogMessage("✅ 新配置已成功应用！", LogLevel.Success);
			if (panelQuickActions != null)
			{
				panelQuickActions.Visible = true;
				AdjustQuickActionLayout();
			}
		};
		settingFormInstance.FormClosed += delegate
		{
			settingFormInstance = null;
		};
		settingFormInstance.Show();
	}

	/// <summary>
	/// btn封包_点击。
	/// </summary>
	private void btnPacket_Click(object sender, EventArgs e)
	{
		ActionLog.Step("界面", "点击封包按钮");
		if (packetFormInstance != null && !packetFormInstance.IsDisposed)
		{
			if (packetFormInstance.Visible)
			{
				packetFormInstance.Activate();
				packetFormInstance.BringToFront();
			}
			else
			{
				packetFormInstance.Show();
				packetFormInstance.Activate();
			}
		}
		else
		{
			packetFormInstance = new PacketForm();
			packetFormInstance.FormClosed += delegate
			{
				packetFormInstance = null;
			};
			packetFormInstance.Show();
		}
	}

	/// <summary>
	/// 设置开始停止按钮是否启用。
	/// </summary>
	public void SetStartStopButtonEnabled(bool enabled)
	{
		if (isStartStopButtonEnabled != enabled)
		{
			isStartStopButtonEnabled = enabled;
			UpdateAllButtonsVisibility();
		}
	}

	/// <summary>
	/// 设置配置按钮是否启用。
	/// </summary>
	public void SetConfigButtonEnabled(bool enabled)
	{
		if (isConfigButtonEnabled != enabled)
		{
			isConfigButtonEnabled = enabled;
			UpdateAllButtonsVisibility();
		}
	}

	/// <summary>
	/// 设置监控Feature是否启用。
	/// </summary>
	public void SetMonitorFeatureEnabled(bool enabled)
	{
		if (isMonitorFeatureEnabled != enabled)
		{
			isMonitorFeatureEnabled = enabled;
			UpdateAllButtonsVisibility();
		}
	}

	/// <summary>
	/// btn监控_点击。
	/// </summary>
	private void btnMonitor_Click(object sender, EventArgs e)
	{
		if (monitorFormInstance != null && !monitorFormInstance.IsDisposed)
		{
			if (monitorFormInstance.Visible)
			{
				monitorFormInstance.Activate();
				monitorFormInstance.BringToFront();
			}
			else
			{
				monitorFormInstance.Show();
				monitorFormInstance.Activate();
			}
			return;
		}
		btnMonitor.Enabled = false;
		btnMonitor.Text = "📹 监控中...";
		btnMonitor.BackColor = Color.FromArgb(88, 97, 105);
		monitorFormInstance = new MonitorForm(connectedVMName, this);
		monitorFormInstance.FormClosed += delegate
		{
			btnMonitor.Enabled = true;
			btnMonitor.Text = "📹 监控";
			btnMonitor.BackColor = Color.FromArgb(108, 117, 125);
			monitorFormInstance = null;
		};
		monitorFormInstance.Show();
	}

	/// <summary>
	/// 获取或创建设置窗体。
	/// </summary>
	private SettingForm GetOrCreateSettingForm()
	{
		if (settingFormInstance != null && !settingFormInstance.IsDisposed)
		{
			return settingFormInstance;
		}
		settingFormInstance = new SettingForm();
		settingFormInstance.SettingsSaved += delegate
		{
			LoadWindowSettings();
			LogMessage("✅ 新配置已成功应用！", LogLevel.Success);
		};
		settingFormInstance.FormClosed += delegate
		{
			settingFormInstance = null;
		};
		return settingFormInstance;
	}

	/// <summary>
	/// 在voke设置按钮点击。
	/// </summary>
	private void InvokeSettingButtonClick(string methodName, object sender, EventArgs e)
	{
		SettingForm form = GetOrCreateSettingForm();
		if (!form.Visible)
		{
			form.Show();
		}
		form.Activate();
		MethodInfo mi = typeof(SettingForm).GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
		mi?.Invoke(form, new object[2] { sender, e });
	}

	/// <summary>
	/// btn快速Wash司南票_点击。
	/// </summary>
	private void btnQuickWashTicket_Click(object sender, EventArgs e) => InvokeSettingButtonClick("btnWashTicket_Click", sender, e);

	/// <summary>
	/// btn快速Full怪物_点击。
	/// </summary>
	private void btnQuickFullMonster_Click(object sender, EventArgs e) => InvokeSettingButtonClick("btnFullMonster_Click", sender, e);

	/// <summary>
	/// btn快速分解_点击。
	/// </summary>
	private void btnQuickDecompose_Click(object sender, EventArgs e) => InvokeSettingButtonClick("btnDecompose_Click", sender, e);

	/// <summary>
	/// btn快速司南票_点击。
	/// </summary>
	private void btnQuickTicket_Click(object sender, EventArgs e) => InvokeSettingButtonClick("btnTicket_Click", sender, e);

	/// <summary>
	/// btn快速组队客户端_点击。
	/// </summary>
	private void btnQuickTeamClient_Click(object sender, EventArgs e)
	{
		try
		{
			ClientForm client = ClientForm.GetInstance();
			if (!client.Visible)
			{
				client.Show(this);
				return;
			}
			client.Activate();
			if (client.WindowState == FormWindowState.Minimized)
			{
				client.WindowState = FormWindowState.Normal;
			}
		}
		catch (Exception ex)
		{
			LogMessage("打开圆桌客户端失败：" + ex.Message, LogLevel.Error);
		}
	}

	/// <summary>
	/// 到ggle快速动作s面板。
	/// </summary>
	private void ToggleQuickActionsPanel()
	{
		if (panelQuickActions == null)
		{
			return;
		}
		panelQuickActions.Visible = !panelQuickActions.Visible;
		AdjustQuickActionLayout();
	}

	/// <summary>
	/// Adjust快速动作Layout。
	/// </summary>
	private void AdjustQuickActionLayout()
	{
		if (panelQuickActions == null)
		{
			return;
		}
		int extra = panelQuickActions.Visible ? panelQuickActions.Height : 0;
		if (panelMain != null)
		{
			panelMain.Height = Math.Max(120, base.ClientSize.Height - statusStrip.Height - panelHeader.Height - extra - lblResizeGrip.Height);
		}
	}

	/// <summary>
	/// 设置封包Feature是否启用。
	/// </summary>
	public void SetPacketFeatureEnabled(bool enabled)
	{
		if (isPacketFeatureEnabled != enabled)
		{
			isPacketFeatureEnabled = enabled;
			UpdateAllButtonsVisibility();
		}
	}

	/// <summary>
	/// 设置按钮s是否启用。
	/// </summary>
	public void SetButtonsEnabled(bool startStop, bool config, bool packet)
	{
		bool flag = false;
		if (isStartStopButtonEnabled != startStop)
		{
			isStartStopButtonEnabled = startStop;
			flag = true;
		}
		if (isConfigButtonEnabled != config)
		{
			isConfigButtonEnabled = config;
			flag = true;
		}
		if (isPacketFeatureEnabled != packet)
		{
			isPacketFeatureEnabled = packet;
			flag = true;
		}
		if (flag)
		{
			UpdateAllButtonsVisibility();
		}
	}

	/// <summary>
	/// 更新全部按钮sVisibility。
	/// </summary>
	public void UpdateAllButtonsVisibility()
	{
		if (btnStartStop != null)
		{
			btnStartStop.Visible = isStartStopButtonEnabled;
		}
		if (btnConfig != null)
		{
			btnConfig.Visible = isConfigButtonEnabled;
		}
		if (btnPacket != null)
		{
			bool visible = isPacketFeatureEnabled && !string.IsNullOrEmpty(connectedVMName);
			btnPacket.Visible = visible;
		}
		if (btnMonitor != null)
		{
			btnMonitor.Visible = isMonitorFeatureEnabled && !string.IsNullOrEmpty(connectedVMName);
		}
		AdjustButtonPositions();
		AdjustQuickActionLayout();
	}

	/// <summary>
	/// 更新封包按钮Visibility。
	/// </summary>
	public void UpdatePacketButtonVisibility()
	{
		UpdateAllButtonsVisibility();
	}

	/// <summary>
	/// 启动监控线程
	/// 连接到游戏进程并启动自动化任务
	/// </summary>
	private void StartMonitoringThread()
	{
		// 键鼠 hook 不依赖 DNF 进程：游戏还没启动也允许启动领航，
		// AotuThread 主循环每 5 秒会静默补绑一次，游戏一起来就自动接管读内存。
		if (!DRV.Instance.IsGameProcessAttached)
		{
			DRV.Instance.TryAttachGameProcess("DNF.exe");
		}
		bool memoryReady = DRV.Instance.IsGameProcessAttached;
		if (!memoryReady && !SimulatedKeyMouse.IsKeyMouseReady)
		{
			UpdateStatus("❌ 被迫辞退");
			LogMessage("❌ 既没有 DNF 进程、也没有键鼠连接：先点「Hook 连接」再启动领航", LogLevel.Error);
			return;
		}
		if (!memoryReady)
		{
			LogMessage("⚠️ 访客里还没开游戏：先按键鼠可用状态启动，游戏启动后自动补绑 DNF.exe", LogLevel.Warning);
		}
		if (isMonitoring)
		{
			return;
		}
		isMonitoring = true;
		gameAutoThread.ToggleThread();
		LogMessage("🎯 领航已启动", LogLevel.Success);
		UpdateStatus("🔍 领航中...");
		InvokeIfRequired(() =>
		{
			statusProgressBar.Style = ProgressBarStyle.Marquee;
			statusProgressBar.MarqueeAnimationSpeed = 30;
			btnStartStop.Text = "⏹️ 休息";
			btnStartStop.BackColor = Color.FromArgb(220, 53, 69);
		});
	}

	/// <summary>
	/// 停止监控线程
	/// 停止自动化任务并释放相关资源
	/// </summary>
	public void StopMonitoringThread()
	{
		if (!isMonitoring)
		{
			return;
		}
		isMonitoring = false;
		gameAutoThread.ToggleThread();
		Task.Run(() =>
		{
			SimulatedKeyMouse.ReleaseAllKeys();
			Thread.Sleep(1000);
			InvokeIfRequired(() =>
			{
				statusProgressBar.Style = ProgressBarStyle.Continuous;
				statusProgressBar.Value = 0;
				btnStartStop.Text = "🚀 领航";
				btnStartStop.BackColor = Color.FromArgb(40, 167, 69);
			});
		});
	}

	/// <summary>
	/// 记录日志消息（使用默认 Info 级别）
	/// </summary>
	/// <param name="message">日志消息</param>
	public void LogMessage(string message)
	{
		LogMessage(message, LogLevel.Info);
	}

	/// <summary>
	/// 记录日志消息（带日志级别）
	/// </summary>
	/// <param name="message">日志消息</param>
	/// <param name="level">日志级别</param>
	private void LogMessage(string message, LogLevel level)
	{
		InvokeIfRequired(() =>
		{
			string timestamp = DateTime.Now.ToString("HH:mm:ss");
			string logText = $"[{timestamp}] {message}\r\n";
			Color logColor = GetLogColor(level);
			int startPosition = txtLogOutput.Text.Length;
			txtLogOutput.AppendText(logText);
			txtLogOutput.SelectionStart = startPosition;
			txtLogOutput.SelectionLength = logText.Length;
			txtLogOutput.SelectionColor = logColor;
			txtLogOutput.SelectionStart = txtLogOutput.Text.Length;
			txtLogOutput.SelectionLength = 0;
			txtLogOutput.ScrollToCaret();
		});
	}

	/// <summary>
	/// 获取日志颜色。
	/// </summary>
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
	/// 更新状态栏显示
	/// </summary>
	/// <param name="status">状态文本</param>
	private void UpdateStatus(string status)
	{
		InvokeIfRequired(() =>
		{
			string compatibilityDisplayText = GetCompatibilityDisplayText();
			statusLabel.Text = $"{compatibilityDisplayText} - 状态：{status}";
		});
	}

	/// <summary>
	/// 获取CompatibilityDisplay文本。
	/// </summary>
	private string GetCompatibilityDisplayText()
	{
		return selectedCompatibility switch
		{
			0 => "兼容", 
			1 => "极致", 
			_ => "未知", 
		};
	}

	/// <summary>
	/// 如果需要在 UI 线程上执行，则调用 Invoke，否则直接执行
	/// </summary>
	/// <param name="action">要执行的操作</param>
	private void InvokeIfRequired(Action action)
	{
		if (InvokeRequired)
		{
			Invoke(action);
		}
		else
		{
			action();
		}
	}

	/// <summary>
	/// 加载窗口设置s。
	/// </summary>
	private void LoadWindowSettings()
	{
		try
		{
			AppConfig.Instance.LoadAll();
			AppConfig instance = AppConfig.Instance;
			int opacity = instance.Opacity;
			if (opacity >= 50 && opacity <= 100)
			{
				base.Opacity = (double)opacity / 100.0;
			}
			Point windowPosition = instance.WindowPosition;
			if (!windowPosition.IsEmpty && Screen.PrimaryScreen.WorkingArea.Contains(windowPosition))
			{
				base.StartPosition = FormStartPosition.Manual;
				base.Location = windowPosition;
			}
		}
		catch (Exception ex)
		{
			LogMessage("加载窗口设置失败: " + ex.Message, LogLevel.Error);
		}
	}

	/// <summary>
	/// 保存窗口设置s。
	/// </summary>
	private void SaveWindowSettings()
	{
		try
		{
			if (base.WindowState == FormWindowState.Normal)
			{
				AppConfig.Instance.WriteValue("WindowsX", base.Location.X.ToString());
				AppConfig.Instance.WriteValue("WindowsY", base.Location.Y.ToString());
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// panelHeader_鼠标按下。
	/// </summary>
	private void panelHeader_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isDragging = true;
			startPoint = new Point(e.X, e.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标移动。
	/// </summary>
	private void panelHeader_MouseMove(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			Point point = PointToScreen(e.Location);
			base.Location = new Point(point.X - startPoint.X, point.Y - startPoint.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标抬起。
	/// </summary>
	private void panelHeader_MouseUp(object sender, MouseEventArgs e)
	{
		isDragging = false;
	}

	/// <summary>
	/// lblResizeGrip_鼠标按下。
	/// </summary>
	private void lblResizeGrip_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isResizing = true;
			resizeStartPoint = Control.MousePosition;
			resizeStartSize = base.Size;
		}
	}

	/// <summary>
	/// lblResizeGrip_鼠标移动。
	/// </summary>
	private void lblResizeGrip_MouseMove(object sender, MouseEventArgs e)
	{
		if (isResizing)
		{
			Point mousePosition = Control.MousePosition;
			int num = mousePosition.X - resizeStartPoint.X;
			int num2 = mousePosition.Y - resizeStartPoint.Y;
			int num3 = resizeStartSize.Width + num;
			int num4 = resizeStartSize.Height + num2;
			if (num3 < 600)
			{
				num3 = 600;
			}
			if (num4 < 250)
			{
				num4 = 250;
			}
			Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
			int num5 = workingArea.Width - base.Location.X;
			int num6 = workingArea.Height - base.Location.Y;
			if (num3 > num5)
			{
				num3 = num5;
			}
			if (num4 > num6)
			{
				num4 = num6;
			}
			base.Size = new Size(num3, num4);
		}
	}

	/// <summary>
	/// lblResizeGrip_鼠标抬起。
	/// </summary>
	private void lblResizeGrip_MouseUp(object sender, MouseEventArgs e)
	{
		if (isResizing)
		{
			isResizing = false;
			SaveWindowSettings();
		}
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
		ActionLog.Step("界面", "点击关闭按钮");
		LogMessage("🔄 正在打卡下班...");
		OnFormClosing(new FormClosingEventArgs(CloseReason.UserClosing, cancel: false));
		LogMessage("👋 感谢使用！");
		QPNative.LeaveLogin();
		Close();
	}

	/// <summary>
	/// 主窗体_Size变更。
	/// </summary>
	private void MainForm_SizeChanged(object sender, EventArgs e)
	{
		AdjustButtonPositions();
	}

	/// <summary>
	/// Adjust按钮位置itions。
	/// </summary>
	private void AdjustButtonPositions()
	{
		if (btnStartStop == null || btnConfig == null || btnPacket == null || btnMonitor == null || btnMinimize == null || btnClose == null)
		{
			return;
		}
		int num = base.ClientSize.Width - 5 - 35;
		int num2 = num - 35;
		btnClose.Location = new Point(num, btnClose.Location.Y);
		btnMinimize.Location = new Point(num2, btnMinimize.Location.Y);
		int num3 = num2 - 15;
		List<(Button, string)> list = new List<(Button, string)>();
		if (btnStartStop.Visible)
		{
			list.Add((btnStartStop, "启动"));
		}
		if (btnConfig.Visible)
		{
			list.Add((btnConfig, "配置"));
		}
		if (btnPacket.Visible)
		{
			list.Add((btnPacket, "封包"));
		}
		if (btnMonitor.Visible)
		{
			list.Add((btnMonitor, "监控"));
		}
		int count = list.Count;
		int num4 = count * 90;
		int num5 = Math.Max(0, count - 1) * 8;
		int num6 = num4 + num5;
		int num7 = num3 - num6;
		if (num7 < 10)
		{
			num7 = 10;
		}
		foreach (var item in list)
		{
			item.Item1.Location = new Point(num7, item.Item1.Location.Y);
			num7 += 98;
		}
	}

	/// <summary>
	/// 在窗体Closing。
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		SaveWindowSettings();
		if (settingFormInstance != null && !settingFormInstance.IsDisposed)
		{
			settingFormInstance.Close();
			settingFormInstance = null;
		}
		if (packetFormInstance != null && !packetFormInstance.IsDisposed)
		{
			packetFormInstance.Close();
			packetFormInstance = null;
		}
		if (monitorFormInstance != null && !monitorFormInstance.IsDisposed)
		{
			monitorFormInstance.Close();
			monitorFormInstance = null;
		}
		StopMonitoringThread();
		if (isMonitoring)
		{
			gameAutoThread?.ToggleThread();
		}
		Log.UnregisterMainFormLogger();
		base.OnFormClosing(e);
	}

	// 注意：Dispose 和 InitializeComponent 方法已移至 MainForm.Designer.cs
}
