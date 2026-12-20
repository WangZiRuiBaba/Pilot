#nullable enable annotations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using VmnatCaptureApp;
using WindowsFormsApp_ReadOnly.Sunny;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 数据包窗体
/// 提供网络数据包捕获、编辑、发送等功能，支持自定义数据包和实时捕获
/// </summary>
public partial class PacketForm : Form
{
	/// <summary>
	/// 数据包信息类
	/// 存储自定义数据包的所有信息
	/// </summary>
	public class PacketInfo
	{
		/// <summary>
		/// 数据包ID
		/// </summary>
		public string Id { get; set; } = "";

		/// <summary>
		/// 备注信息
		/// </summary>
		public string Note { get; set; } = "";

		/// <summary>
		/// 数据包长度
		/// </summary>
		public string Length { get; set; } = "";

		/// <summary>
		/// 本地端口
		/// </summary>
		public string LocalPort { get; set; } = "";

		/// <summary>
		/// 数据方向（发送/接收）
		/// </summary>
		public string Direction { get; set; } = "";

		/// <summary>
		/// 触发条件
		/// </summary>
		public string Trigger { get; set; } = "";

		/// <summary>
		/// 数据包字节数组
		/// </summary>
		public byte[] Data { get; set; } = Array.Empty<byte>();

		/// <summary>
		/// 是否发送到客户端
		/// </summary>
		public bool SendToClient { get; set; }
	}

	/// <summary>
	/// 捕获的数据包信息类
	/// 存储从网络捕获的数据包信息
	/// </summary>
	public class CapturedPacketInfo
	{
		/// <summary>
		/// 数据包字节数组
		/// </summary>
		public byte[] Data { get; set; } = Array.Empty<byte>();

		/// <summary>
		/// 本地地址
		/// </summary>
		public string LocalAddress { get; set; } = "";

		/// <summary>
		/// 远程地址
		/// </summary>
		public string RemoteAddress { get; set; } = "";

		/// <summary>
		/// 数据方向（发送/接收）
		/// </summary>
		public string Direction { get; set; } = "";

		/// <summary>
		/// 时间戳
		/// </summary>
		public DateTime Timestamp { get; set; } = DateTime.Now;

		/// <summary>
		/// 进程ID
		/// </summary>
		public int ProcessId { get; set; }
	}

	/// <summary>
	/// 是否首次打开窗体
	/// </summary>
	private static bool isFirstTimeOpened = true;

	/// <summary>
	/// 后台任务是否正在运行
	/// </summary>
	private static bool isBackgroundRunning = false;

	/// <summary>
	/// 后台线程
	/// </summary>
	private static Thread backgroundThread = null;

	/// <summary>
	/// 是否正在拖拽窗体
	/// </summary>
	private bool isDragging;

	/// <summary>
	/// 拖拽起始点坐标
	/// </summary>
	private Point dragStartPoint = Point.Empty;

	/// <summary>
	/// 状态更新定时器
	/// </summary>
	private System.Windows.Forms.Timer? _statusTimer;

	/// <summary>
	/// 自定义数据包列表
	/// </summary>
	private readonly List<PacketInfo> _customPackets = new List<PacketInfo>();

	/// <summary>
	/// 编辑用的文本框
	/// </summary>
	private TextBox _editTextBox;

	/// <summary>
	/// 编辑用的下拉框
	/// </summary>
	private ComboBox _editComboBox;

	/// <summary>
	/// 正在编辑的列表项
	/// </summary>
	private ListViewItem _editingItem;

	/// <summary>
	/// 正在编辑的子项索引
	/// </summary>
	private int _editingSubItem;

	/// <summary>
	/// 是否正在编辑
	/// </summary>
	private bool _isEditing;

	/// <summary>
	/// 数据包列表
	/// </summary>
	private readonly List<PacketInfo> packetList = new List<PacketInfo>();

	/// <summary>
	/// 当前状态文本
	/// </summary>
	private string _currentStatus = "系统就绪";

	/// <summary>
	/// 当前本地端口
	/// </summary>
	private string _currentLocalPort = "8888";

	/// <summary>
	/// 当前目标端口
	/// </summary>
	private string _currentTargetPort = "未连接";

	/// <summary>
	/// 是否锁定无色
	/// </summary>
	private bool _isNoColorless;

	/// <summary>
	/// 是否锁定耐久
	/// </summary>
	private bool _isNoDurability;

	/// <summary>
	/// 是否清除CD
	/// </summary>
	private bool _isCdClear;

	/// <summary>
	/// 是否捕获Buff
	/// </summary>
	private bool _isCaptureBuff;

	/// <summary>
	/// 是否捕获地图
	/// </summary>
	private bool _isCaptureMap;

	public PacketForm()
	{
		InitializeComponent();
		InitializeForm();
	}

	/// <summary>
	/// 初始化ialize窗体。
	/// </summary>
	private void InitializeForm()
	{
		Log.RegisterPacketFormLogger(OnLogReceived);
		MainFunction.RegisterStatusUpdateCallback(OnStatusUpdated);
		MainFunction.RegisterPortUpdateCallback(OnPortsUpdated);
		MainFunction.RegisterPacketCapturedCallback(OnPacketCaptured);
		SetWindowStyle();
		if (isFirstTimeOpened)
		{
			Log.ToPacketImportant("🚀 封包系统首次启动，正在初始化...");
			InitializeFirstTime();
			isFirstTimeOpened = false;
		}
		else
		{
			RestoreState();
		}
	}

	/// <summary>
	/// 初始化ialize首次时间。
	/// </summary>
	private void InitializeFirstTime()
	{
		try
		{
			InitializeTimer();
			UpdateStatusDisplay();
			UpdateChannelFeatureDisplay();
			UpdateFeatureControls();
			StartBackgroundWorker();
			Task.Run(async delegate
			{
				await Task.Delay(1000);
				Invoke(new Action(StartProxy));
			});
			Log.ToPacketSuccess("✅ 封包系统初始化完成");
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 初始化失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 在窗体Closing。
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
			Hide();
			Log.ToPacketSuccess("📦 封包窗口已隐藏，后台线程继续运行");
			return;
		}
		StopBackgroundWorker();
		if (_statusTimer != null)
		{
			_statusTimer.Stop();
			_statusTimer.Dispose();
		}
		Log.UnregisterPacketFormLogger();
		MainFunction.UnregisterCallbacks();
		base.OnFormClosing(e);
	}

	/// <summary>
	/// 停止Background工作循环er。
	/// </summary>
	private void StopBackgroundWorker()
	{
		isBackgroundRunning = false;
		if (backgroundThread != null && backgroundThread.IsAlive)
		{
			backgroundThread.Join(1000);
		}
	}

	/// <summary>
	/// 设置窗口Style。
	/// </summary>
	private void SetWindowStyle()
	{
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Size = new Size(766, 490);
		BackColor = Color.FromArgb(32, 32, 36);
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
	}

	/// <summary>
	/// Restore状态。
	/// </summary>
	private void RestoreState()
	{
		UpdateStatusDisplay();
		UpdateChannelFeatureDisplay();
		UpdateFeatureControls();
		RefreshPacketList();
	}

	/// <summary>
	/// 更新状态Display。
	/// </summary>
	private void UpdateStatusDisplay()
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action(UpdateStatusDisplay));
			return;
		}
		string currentStatus = MainFunction.CurrentStatus;
		string currentLocalPort = MainFunction.CurrentLocalPort;
		string currentTargetPort = MainFunction.CurrentTargetPort;
		if (labelStatus != null)
		{
			labelStatus.Text = "状态: " + currentStatus;
		}
		if (labelLocalPort != null)
		{
			labelLocalPort.Text = "本地: " + currentLocalPort;
		}
		if (labelTargetPort != null)
		{
			labelTargetPort.Text = "目标: " + currentTargetPort;
		}
		if (labelChannelFeature != null)
		{
			labelChannelFeature.Text = "频道特征码: " + (string.IsNullOrEmpty(EventTrigger._currentChannelFeature) ? "未检测" : EventTrigger._currentChannelFeature);
		}
	}

	/// <summary>
	/// 更新FeatureControls。
	/// </summary>
	private void UpdateFeatureControls()
	{
		if (checkNoColorless != null)
		{
			checkNoColorless.Checked = _isNoColorless;
		}
		if (checkNoDurability != null)
		{
			checkNoDurability.Checked = _isNoDurability;
		}
		if (checkCdClear != null)
		{
			checkCdClear.Checked = _isCdClear;
		}
	}

	/// <summary>
	/// 刷新封包列表。
	/// </summary>
	private void RefreshPacketList()
	{
		if (listViewPackets == null)
		{
			return;
		}
		listViewPackets.Items.Clear();
		foreach (PacketInfo packet in packetList)
		{
			ListViewItem listViewItem = new ListViewItem(packet.Id.ToString());
			listViewItem.SubItems.Add(packet.Note);
			listViewItem.SubItems.Add(packet.Length.ToString());
			listViewItem.SubItems.Add(packet.Direction);
			listViewItem.SubItems.Add(packet.Trigger);
			listViewItem.Tag = packet;
			listViewPackets.Items.Add(listViewItem);
		}
	}

	/// <summary>
	/// 开始Background工作循环er。
	/// </summary>
	private void StartBackgroundWorker()
	{
		if (!isBackgroundRunning)
		{
			isBackgroundRunning = true;
			backgroundThread = new Thread(BackgroundWork)
			{
				IsBackground = true,
				Name = "PacketBackgroundThread"
			};
			backgroundThread.Start();
		}
	}

	/// <summary>
	/// Background工作循环。
	/// </summary>
	private void BackgroundWork()
	{
		while (isBackgroundRunning)
		{
			try
			{
				Thread.Sleep(2000);
				if (base.IsHandleCreated && !base.IsDisposed)
				{
					BeginInvoke((Action)delegate
					{
						UpdateStatusDisplay();
						UpdateChannelFeatureDisplay();
					});
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				if (base.IsHandleCreated && !base.IsDisposed)
				{
					BeginInvoke((Action)delegate
					{
						Log.ToActive("后台线程错误: " + ex3.Message);
					});
				}
			}
		}
	}

	/// <summary>
	/// panel到p_鼠标按下。
	/// </summary>
	private void panelTop_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isDragging = true;
			dragStartPoint = e.Location;
		}
	}

	/// <summary>
	/// panel到p_鼠标移动。
	/// </summary>
	private void panelTop_MouseMove(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			Point location = base.Location;
			location.X += e.X - dragStartPoint.X;
			location.Y += e.Y - dragStartPoint.Y;
			base.Location = location;
		}
	}

	/// <summary>
	/// panel到p_鼠标抬起。
	/// </summary>
	private void panelTop_MouseUp(object sender, MouseEventArgs e)
	{
		isDragging = false;
	}

	/// <summary>
	/// btn关闭_点击。
	/// </summary>
	private void btnClose_Click(object sender, EventArgs e)
	{
		Hide();
	}

	/// <summary>
	/// btn最小imize_点击。
	/// </summary>
	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	/// <summary>
	/// 在日志Received。
	/// </summary>
	private void OnLogReceived(string message, WindowsFormsApp_ReadOnly.Tool.LogLevel level)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<string, WindowsFormsApp_ReadOnly.Tool.LogLevel>(OnLogReceived), message, level);
			return;
		}
		LogMessage(message, level switch
		{
			WindowsFormsApp_ReadOnly.Tool.LogLevel.Info => Color.White, 
			WindowsFormsApp_ReadOnly.Tool.LogLevel.Success => Color.Green, 
			WindowsFormsApp_ReadOnly.Tool.LogLevel.Warning => Color.Orange, 
			WindowsFormsApp_ReadOnly.Tool.LogLevel.Error => Color.Red, 
			WindowsFormsApp_ReadOnly.Tool.LogLevel.Important => Color.Yellow, 
			_ => Color.Gray, 
		});
	}

	/// <summary>
	/// 日志消息。
	/// </summary>
	private void LogMessage(string message, Color color)
	{
		if (richTextBoxLog == null || richTextBoxLog.IsDisposed)
		{
			return;
		}
		if (richTextBoxLog.InvokeRequired)
		{
			richTextBoxLog.Invoke((Action)delegate
			{
				LogMessage(message, color);
			});
			return;
		}
		string text = DateTime.Now.ToString("HH:mm:ss");
		string text2 = "[" + text + "]\n " + message + "\r\n";
		richTextBoxLog.SelectionStart = richTextBoxLog.TextLength;
		richTextBoxLog.SelectionLength = 0;
		richTextBoxLog.SelectionColor = color;
		richTextBoxLog.AppendText(text2);
		richTextBoxLog.ScrollToCaret();
	}

	/// <summary>
	/// 在状态更新d。
	/// </summary>
	private void OnStatusUpdated(string status)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<string>(OnStatusUpdated), status);
		}
		else
		{
			_currentStatus = status;
			UpdateStatusDisplay();
		}
	}

	/// <summary>
	/// 在端口s更新d。
	/// </summary>
	private void OnPortsUpdated(string localPort, string targetPort)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<string, string>(OnPortsUpdated), localPort, targetPort);
		}
		else
		{
			_currentLocalPort = localPort;
			_currentTargetPort = targetPort;
			UpdateStatusDisplay();
		}
	}

	/// <summary>
	/// 更新频道FeatureDisplay。
	/// </summary>
	private void UpdateChannelFeatureDisplay()
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action(UpdateChannelFeatureDisplay));
		}
		else if (labelChannelFeature != null)
		{
			if (string.IsNullOrEmpty(EventTrigger._currentChannelFeature))
			{
				labelChannelFeature.Text = "频道特征码: 未检测";
			}
			else
			{
				labelChannelFeature.Text = "频道特征码: " + EventTrigger._currentChannelFeature;
			}
		}
	}

	/// <summary>
	/// 初始化ialize时间r。
	/// </summary>
	private void InitializeTimer()
	{
		_statusTimer = new System.Windows.Forms.Timer
		{
			Interval = 3000,
			Enabled = false
		};
		_statusTimer.Tick += StatusTimer_Tick;
	}

	/// <summary>
	/// 状态时间r_Tick。
	/// </summary>
	private void StatusTimer_Tick(object sender, EventArgs e)
	{
		CheckTargetProcess();
	}

	/// <summary>
	/// 检查Target进程。
	/// </summary>
	private void CheckTargetProcess()
	{
		MainFunction.CheckTargetProcess();
	}

	/// <summary>
	/// 开始Proxy。
	/// </summary>
	private void StartProxy()
	{
		MainFunction.StartProxy();
	}

	/// <summary>
	/// checkNo颜色less_勾选变更。
	/// </summary>
	private void checkNoColorless_CheckedChanged(object sender, EventArgs e)
	{
		_isNoColorless = checkNoColorless.Checked;
		Log.ToPacketImportant("免除无色: " + (checkNoColorless.Checked ? "启用" : "禁用"));
	}

	/// <summary>
	/// checkNoDurability_勾选变更。
	/// </summary>
	private void checkNoDurability_CheckedChanged(object sender, EventArgs e)
	{
		_isNoDurability = checkNoDurability.Checked;
		Log.ToPacketImportant("免除耐久: " + (checkNoDurability.Checked ? "启用" : "禁用"));
	}

	/// <summary>
	/// checkCd清空_勾选变更。
	/// </summary>
	private void checkCdClear_CheckedChanged(object sender, EventArgs e)
	{
		_isCdClear = checkCdClear.Checked;
		Log.ToPacketImportant("过图清CD: " + (checkCdClear.Checked ? "启用" : "禁用"));
	}

	/// <summary>
	/// check抓取增益_勾选变更。
	/// </summary>
	private void checkCaptureBuff_CheckedChanged(object sender, EventArgs e)
	{
		_isCaptureBuff = checkCaptureBuff.Checked;
		Log.ToPacketImportant("抓Buff包: " + (checkCaptureBuff.Checked ? "启用" : "禁用"));
	}

	/// <summary>
	/// check抓取地图_勾选变更。
	/// </summary>
	private void checkCaptureMap_CheckedChanged(object sender, EventArgs e)
	{
		_isCaptureMap = checkCaptureMap.Checked;
		Log.ToPacketImportant("抓地图包: " + (checkCaptureBuff.Checked ? "启用" : "禁用"));
	}

	/// <summary>
	/// btnCloudCommunity_点击。
	/// </summary>
	private void btnCloudCommunity_Click(object sender, EventArgs e)
	{
		try
		{
			new CloudForm().Show();
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 打开云包社区失败: " + ex.Message);
		}
	}

	/// <summary>
	/// btn添加封包_点击。
	/// </summary>
	private void btnAddPacket_Click(object sender, EventArgs e)
	{
	}

	/// <summary>
	/// btn复制选中_点击。
	/// </summary>
	private void btnCopySelected_Click(object sender, EventArgs e)
	{
		if (listViewPackets.SelectedItems.Count == 0)
		{
			MessageBox.Show("请选择要复制的数据包", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Log.ToPacketWarning($"📋 已复制 {listViewPackets.SelectedItems.Count} 个数据包");
		}
	}

	/// <summary>
	/// btnMerge封包s_点击。
	/// </summary>
	private void btnMergePackets_Click(object sender, EventArgs e)
	{
		if (listViewPackets.CheckedItems.Count < 2)
		{
			MessageBox.Show("请选择至少两个数据包进行合并", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			Log.ToPacketWarning($"🔗 合并 {listViewPackets.CheckedItems.Count} 个数据包");
		}
	}

	/// <summary>
	/// 在封包抓取d。
	/// </summary>
	private void OnPacketCaptured(CapturedPacketInfo packetInfo)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<CapturedPacketInfo>(OnPacketCaptured), packetInfo);
			return;
		}
		if (EventTrigger._dungeonDetectionEnabled && ContainsPattern(packetInfo.Data, EventTrigger._dungeonPattern))
		{
			OnDungeonDetected(packetInfo);
		}
		if (EventTrigger._enterDungeonDetectionEnabled)
		{
			if (ContainsPattern(packetInfo.Data, EventTrigger._enterDungeonPattern))
			{
				OnEnterDungeonDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._clearDungeonPattern))
			{
				OnClearDungeonDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._exitDungeonPattern))
			{
				OnExitDungeonDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._bossDeathPattern))
			{
				OnBossDeathDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._clearCardPattern))
			{
				OnClearCardDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._cardFlipPattern))
			{
				OnCardFlipDetected(packetInfo);
			}
			if (ContainsPattern(packetInfo.Data, EventTrigger._retryChallengePattern))
			{
				OnRetryChallengeDetected(packetInfo);
			}
		}
		CheckChannelFeature(packetInfo.Data);
		CheckDurabilityFeatures(packetInfo);
		if (EventTrigger._captureBuffEnabled && ContainsPattern(packetInfo.Data, EventTrigger._buffPattern))
		{
			CaptureBuff(packetInfo);
		}
		if (EventTrigger._captureMapEnabled && ContainsPattern(packetInfo.Data, EventTrigger._mapPattern))
		{
			CaptureMap(packetInfo);
		}
	}

	/// <summary>
	/// ContainsPattern。
	/// </summary>
	private bool ContainsPattern(byte[] data, byte[] pattern)
	{
		if (data.Length < pattern.Length)
		{
			return false;
		}
		for (int i = 0; i <= data.Length - pattern.Length; i++)
		{
			bool flag = true;
			for (int j = 0; j < pattern.Length; j++)
			{
				if (data[i + j] != pattern[j])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 查找Pattern序号。
	/// </summary>
	private int FindPatternIndex(byte[] data, byte[] pattern)
	{
		for (int i = 0; i <= data.Length - pattern.Length; i++)
		{
			bool flag = true;
			for (int j = 0; j < pattern.Length; j++)
			{
				if (data[i + j] != pattern[j])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>
	/// 查找Pattern序号Reverse。
	/// </summary>
	private int FindPatternIndexReverse(byte[] data, byte[] pattern)
	{
		for (int num = data.Length - pattern.Length; num >= 0; num--)
		{
			bool flag = true;
			for (int i = 0; i < pattern.Length; i++)
			{
				if (data[num + i] != pattern[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return num;
			}
		}
		return -1;
	}

	/// <summary>
	/// 在连接更新d。
	/// </summary>
	private void OnConnectionUpdated(ConnectionInfo connectionInfo)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<ConnectionInfo>(OnConnectionUpdated), connectionInfo);
			return;
		}
		string[] array = connectionInfo.LocalAddress.Split(':');
		string[] array2 = connectionInfo.RemoteAddress.Split(':');
		_currentLocalPort = ((array.Length > 1) ? array[1] : "未知");
		_currentTargetPort = ((array2.Length > 1) ? (array2[0] + ":" + array2[1]) : connectionInfo.RemoteAddress);
		UpdateStatusDisplay();
	}

	/// <summary>
	/// 在副本Detected。
	/// </summary>
	private void OnDungeonDetected(CapturedPacketInfo packetInfo)
	{
		BitConverter.ToString(EventTrigger._dungeonPattern).Replace("-", " ");
		if (_isCdClear)
		{
			Log.ToPacketInfo("🔄 检测到过图，触发CD清包发送...");
			SendCdClearPacket();
		}
		if (EventTrigger._isInDungeon)
		{
			EventTrigger._isInDungeon = false;
			Log.ToPacketSuccess("✅ 过图完成，进图状态已重置，耐久功能暂停");
		}
		List<PacketInfo> list = _customPackets.Where((PacketInfo p) => p.Trigger == "过图发送").ToList();
		if (list.Count > 0)
		{
			foreach (PacketInfo packet in list)
			{
				try
				{
					Task.Delay(500).ContinueWith(delegate
					{
						Invoke((Action)delegate
						{
							ExecuteManualPacket(packet);
							Log.ToPacketInfo("✅ 自动执行过图触发包: " + packet.Note);
						});
					});
				}
				catch (Exception ex)
				{
					Log.ToPacketError("❌ 执行过图触发包失败: " + packet.Note + " - " + ex.Message);
				}
			}
			return;
		}
		Log.ToPacketError("❌ 没有设置过图时触发的数据包");
	}

	/// <summary>
	/// 在进入副本Detected。
	/// </summary>
	private void OnEnterDungeonDetected(CapturedPacketInfo packetInfo)
	{
		BitConverter.ToString(EventTrigger._enterDungeonPattern).Replace("-", " ");
		Log.ToPacketInfo("检测到首次进图数据! 方向: " + packetInfo.Direction);
		EventTrigger._isInDungeon = true;
		Log.ToPacketImportant("首次进图，进图状态已设置为 true，耐久功能和无色检测开始工作");
		List<PacketInfo> list = _customPackets.Where((PacketInfo p) => p.Trigger == "进图发送").ToList();
		if (list.Count > 0)
		{
			Log.ToPacketWarning($"发现 {list.Count} 个进图时触发的数据包，开始按流程执行...");
			List<PacketInfo> mapPackets = list.Where((PacketInfo p) => IsMapPacket(p)).ToList();
			List<PacketInfo> buffPackets = list.Where((PacketInfo p) => IsBuffPacket(p)).ToList();
			List<PacketInfo> otherPackets = list.Where((PacketInfo p) => !IsMapPacket(p) && !IsBuffPacket(p)).ToList();
			ExecuteEnterDungeonSequence(mapPackets, buffPackets, otherPackets);
		}
		else
		{
			Log.ToPacketInfo("没有设置进图时触发的数据包");
		}
	}

	/// <summary>
	/// 在清空副本Detected。
	/// </summary>
	private void OnClearDungeonDetected(CapturedPacketInfo packetInfo)
	{
		BitConverter.ToString(EventTrigger._clearDungeonPattern).Replace("-", " ");
		Log.ToPacketImportant("检测到通关数据! 方向: " + packetInfo.Direction);
		Log.ToPacketInfo("通关完成");
	}

	/// <summary>
	/// 在退出副本Detected。
	/// </summary>
	private void OnExitDungeonDetected(CapturedPacketInfo packetInfo)
	{
		if (EventTrigger._isInDungeon)
		{
			BitConverter.ToString(EventTrigger._exitDungeonPattern).Replace("-", " ");
			Log.ToPacketInfo("检测到出图数据! 方向: " + packetInfo.Direction);
			EventTrigger._isInDungeon = false;
			Log.ToPacketInfo("出图完成，进图状态已重置为 false");
		}
	}

	/// <summary>
	/// 在首领DeathDetected。
	/// </summary>
	private void OnBossDeathDetected(CapturedPacketInfo packetInfo)
	{
		Log.ToPacketInfo("检测到领主死亡! 方向: " + packetInfo.Direction);
	}

	/// <summary>
	/// 在清空卡密Detected。
	/// </summary>
	private void OnClearCardDetected(CapturedPacketInfo packetInfo)
	{
		Log.ToPacketInfo("检测到通关翻牌! 方向: " + packetInfo.Direction);
	}

	/// <summary>
	/// 在卡密FlipDetected。
	/// </summary>
	private void OnCardFlipDetected(CapturedPacketInfo packetInfo)
	{
		Log.ToPacketInfo("检测到翻牌操作! 方向: " + packetInfo.Direction);
	}

	/// <summary>
	/// 在重试ChallengeDetected。
	/// </summary>
	private void OnRetryChallengeDetected(CapturedPacketInfo packetInfo)
	{
		Log.ToPacketInfo("检测到再次挑战触发! 方向: " + packetInfo.Direction);
	}

	/// <summary>
	/// 是否地图封包。
	/// </summary>
	private bool IsMapPacket(PacketInfo packet)
	{
		if (packet.Note.Contains("地图") || packet.Note.Contains("Map") || packet.Note.Contains("map"))
		{
			return true;
		}
		if (packet.Data != null && ContainsPattern(packet.Data, EventTrigger._mapPattern))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 是否增益封包。
	/// </summary>
	private bool IsBuffPacket(PacketInfo packet)
	{
		if (packet.Note.Contains("Buff") || packet.Note.Contains("buff") || packet.Note.Contains("BUFF"))
		{
			return true;
		}
		if (packet.Data != null && ContainsPattern(packet.Data, EventTrigger._buffPattern))
		{
			return true;
		}
		return false;
	}

	/// <summary>
	/// 检查频道Feature。
	/// </summary>
	private void CheckChannelFeature(byte[] data)
	{
		try
		{
			string text = BitConverter.ToString(data).Replace("-", " ");
			string value = "00 D9 01 28";
			int num = text.LastIndexOf(value, StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				return;
			}
			int num2 = num + 72;
			if (num2 + 23 <= text.Length)
			{
				string text2 = text.Substring(num2, 24);
				string text3 = "";
				for (int i = 0; i < text2.Length; i += 2)
				{
					if (i > 0)
					{
						text3 += " ";
					}
					if (i + 1 < text2.Length)
					{
						text3 += text2.Substring(i, 2);
					}
				}
				EventTrigger._currentChannelFeature = text3.ToUpper();
				UpdateChannelFeatureDisplay();
				Log.ToPacketInfo("已进入频道");
			}
			else
			{
				Log.ToPacketError("频道数据包长度不足，无法提取特征码");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("频道特征码检测异常: " + ex.Message);
		}
	}

	/// <summary>
	/// 检查DurabilityFeatures。
	/// </summary>
	private void CheckDurabilityFeatures(CapturedPacketInfo packetInfo)
	{
		try
		{
			byte[] data = packetInfo.Data;
			if (_isNoDurability && packetInfo.Direction == "本地端" && EventTrigger._isInDungeon && FindPatternIndexReverse(data, EventTrigger._durabilityPattern) != -1)
			{
				EventTrigger._durabilityCount++;
				Log.ToPacketImportant($"耐久功能: 检测到耐久包，计数: {EventTrigger._durabilityCount}");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketImportant("耐久检测失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 发送Cd清空封包。
	/// </summary>
	private void SendCdClearPacket()
	{
		MainFunction.SendCdClearPacket();
	}

	/// <summary>
	/// Execute手动封包。
	/// </summary>
	private void ExecuteManualPacket(PacketInfo packet)
	{
		Log.ToPacketSuccess("正在执行数据包: " + packet.Note);
		string text = GenerateDataPreview(packet.Data, 16);
		Log.ToPacketSuccess("发送数据: " + text);
		if (SendPacketData(packet.Data, packet.Direction))
		{
			Log.ToPacketSuccess("数据包 " + packet.Note + " 发送成功");
			if (packet.Note.Contains("CD"))
			{
				Log.ToPacketSuccess("技能冷却时间已重置");
			}
		}
		else
		{
			Log.ToPacketError("数据包 " + packet.Note + " 发送失败");
			Log.ToPacketError("提示: 请确保游戏已连接且代理正常工作");
		}
	}

	/// <summary>
	/// Execute进入副本Sequence。
	/// </summary>
	private async void ExecuteEnterDungeonSequence(List<PacketInfo> mapPackets, List<PacketInfo> buffPackets, List<PacketInfo> otherPackets)
	{
		_ = 5;
		try
		{
			Log.ToPacketError("进图触发，等待2秒后开始发送数据包...");
			await Task.Delay(2000);
			if (mapPackets.Count > 0)
			{
				Log.ToPacketError($"开始发送 {mapPackets.Count} 个地图包...");
				foreach (PacketInfo packet in mapPackets)
				{
					Invoke((Action)delegate
					{
						ExecuteManualPacket(packet);
						Log.ToPacketError("执行地图包: " + packet.Note);
					});
					await Task.Delay(100);
				}
				Log.ToPacketError("地图包发送完成，等待2秒后发送BUFF包...");
				await Task.Delay(2000);
			}
			if (buffPackets.Count > 0)
			{
				Log.ToPacketError($"开始发送 {buffPackets.Count} 个BUFF包...");
				foreach (PacketInfo packet2 in buffPackets)
				{
					Invoke((Action)delegate
					{
						ExecuteManualPacket(packet2);
						Log.ToPacketError("执行BUFF包: " + packet2.Note);
					});
					await Task.Delay(100);
				}
				if (otherPackets.Count > 0)
				{
					Log.ToPacketError("BUFF包发送完成，开始发送其他类型数据包...");
					await Task.Delay(200);
				}
			}
			if (otherPackets.Count > 0)
			{
				Log.ToPacketError($"开始发送 {otherPackets.Count} 个其他类型数据包...");
				foreach (PacketInfo packet3 in otherPackets)
				{
					Invoke((Action)delegate
					{
						ExecuteManualPacket(packet3);
						Log.ToPacketError("执行其他数据包: " + packet3.Note);
					});
					await Task.Delay(100);
				}
			}
			Log.ToPacketError("所有进图数据包执行完成");
		}
		catch (Exception ex)
		{
			Log.ToPacketWarning("执行进图数据包序列失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 抓取增益。
	/// </summary>
	private void CaptureBuff(CapturedPacketInfo packetInfo)
	{
		try
		{
			byte[] array = MainFunction.ExtractDataFromPattern(packetInfo.Data, EventTrigger._buffPattern, 40);
			if (array != null && array.Length != 0)
			{
				PacketInfo packetInfo2 = new PacketInfo
				{
					Id = GenerateUniquePacketId(),
					Note = "Buff包",
					Length = $"{array.Length}",
					LocalPort = ExtractPortFromAddress(packetInfo.LocalAddress),
					Direction = packetInfo.Direction,
					Trigger = "自动抓取",
					Data = array,
					SendToClient = (packetInfo.Direction == "本地端")
				};
				AddPacketToList(packetInfo2);
				Log.ToPacketSuccess($"抓取到Buff包: {packetInfo2.Note} ({array.Length} 字节)");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("抓取Buff包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 抓取地图。
	/// </summary>
	private void CaptureMap(CapturedPacketInfo packetInfo)
	{
		try
		{
			byte[] array = MainFunction.ExtractDataFromPattern(packetInfo.Data, EventTrigger._mapPattern, 104);
			if (array != null && array.Length != 0)
			{
				PacketInfo packetInfo2 = new PacketInfo
				{
					Id = GenerateUniquePacketId(),
					Note = "地图包",
					Length = $"{array.Length}",
					LocalPort = ExtractPortFromAddress(packetInfo.LocalAddress),
					Direction = packetInfo.Direction,
					Trigger = "自动抓取",
					Data = array,
					SendToClient = (packetInfo.Direction == "本地端")
				};
				AddPacketToList(packetInfo2);
				Log.ToPacketSuccess($"抓取到地图包: {packetInfo2.Note} ({array.Length} 字节)");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("抓取地图包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// Extract端口从基址。
	/// </summary>
	/// <param name="address">内存地址。</param>
	private string ExtractPortFromAddress(string address)
	{
		string[] array = address.Split(':');
		if (array.Length <= 1)
		{
			return "0";
		}
		return array[array.Length - 1];
	}

	/// <summary>
	/// Generate数据上一个iew。
	/// </summary>
	private string GenerateDataPreview(byte[] data, int maxLength)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < Math.Min(data.Length, maxLength); i++)
		{
			stringBuilder.Append($"{data[i]:X2} ");
			stringBuilder2.Append((char)((data[i] >= 32 && data[i] <= 126) ? data[i] : 46));
		}
		string text = "[HEX] " + stringBuilder.ToString().Trim();
		if (data.Length > maxLength)
		{
			text += "...";
		}
		return text;
	}

	/// <summary>
	/// 发送封包数据。
	/// </summary>
	/// <param name="direction">滚轮方向。</param>
	private bool SendPacketData(byte[] data, string direction)
	{
		return MainFunction.SendPacketData(data, direction);
	}

	/// <summary>
	/// 在自动地址绑定ingDetected。
	/// </summary>
	private void OnAutoIpBindingDetected(string ip)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<string>(OnAutoIpBindingDetected), ip);
		}
	}

	/// <summary>
	/// 在触发器ExecutionRequested。
	/// </summary>
	private void OnTriggerExecutionRequested(string triggerType)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<string>(OnTriggerExecutionRequested), triggerType);
			return;
		}
		List<PacketInfo> list = _customPackets.Where((PacketInfo p) => p.Trigger == triggerType).ToList();
		if (list.Any())
		{
			foreach (PacketInfo item in list)
			{
				try
				{
					ExecuteTablePacket(item);
				}
				catch (Exception)
				{
				}
			}
			return;
		}
		Log.ToPacketError("未找到" + triggerType + "触发器的数据包");
	}

	/// <summary>
	/// Execute表封包。
	/// </summary>
	private void ExecuteTablePacket(PacketInfo packet)
	{
		MainFunction.ExecuteTablePacket(packet.Data, packet.SendToClient, packet.Note);
	}

	/// <summary>
	/// checkDetails_勾选变更。
	/// </summary>
	private void checkDetails_CheckedChanged(object sender, EventArgs e)
	{
		if (checkDetails.Checked)
		{
			checkDetails.Checked = false;
		}
	}

	/// <summary>
	/// GenerateUnique封包编号。
	/// </summary>
	private string GenerateUniquePacketId()
	{
		int num = 0;
		foreach (PacketInfo customPacket in _customPackets)
		{
			if (int.TryParse(customPacket.Id, out var result))
			{
				num = Math.Max(num, result);
			}
		}
		return (num + 1).ToString("D2");
	}

	/// <summary>
	/// 添加封包到列表。
	/// </summary>
	private void AddPacketToList(PacketInfo packet)
	{
		if (base.InvokeRequired)
		{
			Invoke(new Action<PacketInfo>(AddPacketToList), packet);
			return;
		}
		try
		{
			_customPackets.Add(packet);
			packetList.Add(packet);
			ListViewItem listViewItem = new ListViewItem(new string[6]
			{
				packet.Id,
				packet.Note,
				packet.Length,
				packet.Direction,
				packet.Trigger,
				BitConverter.ToString(packet.Data).Replace("-", " ")
			});
			listViewItem.Tag = packet;
			listViewPackets.Items.Add(listViewItem);
			if (listViewPackets.Items.Count > 0)
			{
				listViewPackets.EnsureVisible(listViewPackets.Items.Count - 1);
			}
			Log.ToPacketSuccess("✅ 数据包已添加: ID=" + packet.Id + ", 备注=" + packet.Note);
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 添加数据包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// listView封包s_双点击。
	/// </summary>
	private void listViewPackets_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (base.InvokeRequired)
			{
				Invoke(new Action<object, EventArgs>(listViewPackets_DoubleClick), sender, e);
				return;
			}
			if (_isEditing)
			{
				EndEdit(saveChanges: true);
			}
			if (!(sender is ListView listView) || listView.SelectedItems.Count <= 0)
			{
				return;
			}
			ListViewItem item = listView.SelectedItems[0];
			ListViewHitTestInfo listViewHitTestInfo = listView.HitTest(listView.PointToClient(Control.MousePosition));
			if (listViewHitTestInfo.Item != null && listViewHitTestInfo.SubItem != null)
			{
				int num = listViewHitTestInfo.Item.SubItems.IndexOf(listViewHitTestInfo.SubItem);
				switch (num)
				{
				case 1:
					StartTextEdit(item, num);
					break;
				case 4:
					StartComboEdit(item, num);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ ListView双击事件处理失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 开始文本Edit。
	/// </summary>
	private void StartTextEdit(ListViewItem item, int subItemIndex)
	{
		try
		{
			_editingItem = item;
			_editingSubItem = subItemIndex;
			_isEditing = true;
			Rectangle bounds = item.SubItems[subItemIndex].Bounds;
			_editTextBox = new TextBox
			{
				Text = item.SubItems[subItemIndex].Text,
				Bounds = bounds,
				Font = listViewPackets.Font,
				BackColor = Color.FromArgb(45, 45, 48),
				ForeColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle
			};
			_editTextBox.KeyDown += EditTextBox_KeyDown;
			_editTextBox.LostFocus += EditTextBox_LostFocus;
			listViewPackets.Controls.Add(_editTextBox);
			_editTextBox.Focus();
			_editTextBox.SelectAll();
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 开始文本编辑失败: " + ex.Message);
			EndEdit(saveChanges: false);
		}
	}

	/// <summary>
	/// 开始ComboEdit。
	/// </summary>
	private void StartComboEdit(ListViewItem item, int subItemIndex)
	{
		try
		{
			_editingItem = item;
			_editingSubItem = subItemIndex;
			_isEditing = true;
			Rectangle bounds = item.SubItems[subItemIndex].Bounds;
			_editComboBox = new ComboBox
			{
				Text = item.SubItems[subItemIndex].Text,
				Bounds = bounds,
				Font = listViewPackets.Font,
				BackColor = Color.FromArgb(45, 45, 48),
				ForeColor = Color.White,
				DropDownStyle = ComboBoxStyle.DropDownList
			};
			ComboBox.ObjectCollection items = _editComboBox.Items;
			object[] items2 = new string[4] { "手动", "进图发送", "过图发送", "自动抓取" };
			items.AddRange(items2);
			int num = _editComboBox.Items.IndexOf(item.SubItems[subItemIndex].Text);
			if (num >= 0)
			{
				_editComboBox.SelectedIndex = num;
			}
			_editComboBox.KeyDown += EditComboBox_KeyDown;
			_editComboBox.LostFocus += EditComboBox_LostFocus;
			_editComboBox.SelectedIndexChanged += EditComboBox_SelectedIndexChanged;
			listViewPackets.Controls.Add(_editComboBox);
			_editComboBox.Focus();
			_editComboBox.DroppedDown = true;
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 开始下拉框编辑失败: " + ex.Message);
			EndEdit(saveChanges: false);
		}
	}

	/// <summary>
	/// Edit文本框_按键按下。
	/// </summary>
	private void EditTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			EndEdit(saveChanges: true);
		}
		else if (e.KeyCode == Keys.Escape)
		{
			EndEdit(saveChanges: false);
		}
	}

	/// <summary>
	/// Edit文本框_Lost焦点。
	/// </summary>
	private void EditTextBox_LostFocus(object sender, EventArgs e)
	{
		EndEdit(saveChanges: true);
	}

	/// <summary>
	/// EditCombo框_按键按下。
	/// </summary>
	private void EditComboBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			EndEdit(saveChanges: true);
		}
		else if (e.KeyCode == Keys.Escape)
		{
			EndEdit(saveChanges: false);
		}
	}

	/// <summary>
	/// EditCombo框_Lost焦点。
	/// </summary>
	private void EditComboBox_LostFocus(object sender, EventArgs e)
	{
		EndEdit(saveChanges: true);
	}

	/// <summary>
	/// EditCombo框_选中序号变更。
	/// </summary>
	private void EditComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		Task.Delay(100).ContinueWith((Task _) => Invoke((Action)delegate
		{
			EndEdit(saveChanges: true);
		}));
	}

	/// <summary>
	/// EndEdit。
	/// </summary>
	private void EndEdit(bool saveChanges)
	{
		try
		{
			if (!_isEditing || _editingItem == null)
			{
				return;
			}
			string text = "";
			if (_editTextBox != null)
			{
				text = _editTextBox.Text;
				listViewPackets.Controls.Remove(_editTextBox);
				_editTextBox.Dispose();
				_editTextBox = null;
			}
			else if (_editComboBox != null)
			{
				text = _editComboBox.SelectedItem?.ToString() ?? _editComboBox.Text;
				listViewPackets.Controls.Remove(_editComboBox);
				_editComboBox.Dispose();
				_editComboBox = null;
			}
			if (saveChanges && !string.IsNullOrEmpty(text))
			{
				string text2 = _editingItem.SubItems[_editingSubItem].Text;
				_editingItem.SubItems[_editingSubItem].Text = text;
				if (_editingItem.Tag is PacketInfo packetInfo)
				{
					if (_editingSubItem == 1)
					{
						packetInfo.Note = text;
						Log.ToPacketSuccess("✅ 备注已更新: " + text2 + " → " + text);
					}
					else if (_editingSubItem == 4)
					{
						packetInfo.Trigger = text;
						Log.ToPacketSuccess("✅ 触发已更新: " + text2 + " → " + text);
					}
				}
			}
			_isEditing = false;
			_editingItem = null;
			_editingSubItem = -1;
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 结束编辑失败: " + ex.Message);
		}
	}

	/// <summary>
	/// toolStrip菜单物品保存_点击。
	/// </summary>
	private void toolStripMenuItemSave_Click(object sender, EventArgs e)
	{
		try
		{
			List<PacketInfo> list = new List<PacketInfo>();
			foreach (ListViewItem checkedItem in listViewPackets.CheckedItems)
			{
				if (checkedItem.Tag is PacketInfo item)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				MessageBox.Show("请勾选要保存的数据包项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "数据包文件 (*.niu)|*.niu";
			saveFileDialog.DefaultExt = "niu";
			saveFileDialog.InitialDirectory = Application.StartupPath;
			saveFileDialog.FileName = $"packets_{DateTime.Now:yyyyMMdd_HHmmss}.niu";
			if (saveFileDialog.ShowDialog() == DialogResult.OK && MainFunction.SavePacketsToFile(list, saveFileDialog.FileName))
			{
				Log.ToPacketSuccess($"✅ 已保存 {list.Count} 个数据包到: {Path.GetFileName(saveFileDialog.FileName)}");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 保存数据包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// toolStrip菜单物品加载_点击。
	/// </summary>
	private void toolStripMenuItemLoad_Click(object sender, EventArgs e)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "数据包文件 (*.niu)|*.niu";
			openFileDialog.InitialDirectory = Application.StartupPath;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				LoadPacketsFromFile(openFileDialog.FileName);
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 加载数据包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// listView封包s_鼠标点击。
	/// </summary>
	private void listViewPackets_MouseClick(object sender, MouseEventArgs e)
	{
		_ = e.Button;
		_ = 2097152;
	}

	/// <summary>
	/// listView封包s_拖拽进入。
	/// </summary>
	private void listViewPackets_DragEnter(object sender, DragEventArgs e)
	{
		try
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				if (((string[])e.Data.GetData(DataFormats.FileDrop)).Any((string file) => Path.GetExtension(file).ToLower() == ".niu"))
				{
					e.Effect = DragDropEffects.Copy;
				}
				else
				{
					e.Effect = DragDropEffects.None;
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 拖拽进入处理失败: " + ex.Message);
			e.Effect = DragDropEffects.None;
		}
	}

	/// <summary>
	/// listView封包s_拖拽掉落。
	/// </summary>
	private void listViewPackets_DragDrop(object sender, DragEventArgs e)
	{
		try
		{
			if (!e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				return;
			}
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
			foreach (string text in array)
			{
				if (Path.GetExtension(text).ToLower() == ".niu")
				{
					LoadPacketsFromFile(text);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 拖拽放下处理失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 保存封包s到文件。
	/// </summary>
	private void SavePacketsToFile(List<PacketInfo> packets, string filePath)
	{
		try
		{
			var obj = new
			{
				Version = "1.0",
				Timestamp = DateTime.Now,
				Count = packets.Count,
				Packets = packets.Select((PacketInfo p) => new
				{
					Id = p.Id,
					Note = p.Note,
					Length = p.Length,
					LocalPort = p.LocalPort,
					Direction = p.Direction,
					Trigger = p.Trigger,
					Data = Convert.ToBase64String(p.Data),
					SendToClient = p.SendToClient
				}).ToArray()
			};
			string contents = MainFunction.EncryptString(new JavaScriptSerializer().Serialize(obj), MainFunction.EncryptionKey);
			File.WriteAllText(filePath, contents, Encoding.UTF8);
			Log.ToPacketSuccess($"✅ 成功保存 {packets.Count} 个数据包");
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 保存文件失败: " + ex.Message);
			throw;
		}
	}

	/// <summary>
	/// 加载封包s从文件。
	/// </summary>
	private void LoadPacketsFromFile(string filePath)
	{
		try
		{
			List<PacketInfo> list = MainFunction.LoadPacketsFromFile(filePath);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			foreach (PacketInfo item in list)
			{
				item.Id = GenerateUniquePacketId();
				AddPacketToList(item);
			}
			Log.ToPacketSuccess($"✅ 成功加载 {list.Count} 个数据包从: {Path.GetFileName(filePath)}");
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 加载文件失败: " + ex.Message);
			MessageBox.Show("加载文件失败: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// toolStrip菜单物品Delete选中_点击。
	/// </summary>
	private void toolStripMenuItemDeleteSelected_Click(object sender, EventArgs e)
	{
		try
		{
			if (listViewPackets.SelectedItems.Count == 0)
			{
				MessageBox.Show("请先选择要删除的数据包项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				if (MessageBox.Show($"确定要删除选中的 {listViewPackets.SelectedItems.Count} 个数据包吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
				{
					return;
				}
				List<ListViewItem> list = new List<ListViewItem>();
				List<PacketInfo> list2 = new List<PacketInfo>();
				foreach (ListViewItem selectedItem in listViewPackets.SelectedItems)
				{
					list.Add(selectedItem);
					if (selectedItem.Tag is PacketInfo item)
					{
						list2.Add(item);
					}
				}
				foreach (ListViewItem item2 in list)
				{
					listViewPackets.Items.Remove(item2);
				}
				foreach (PacketInfo item3 in list2)
				{
					_customPackets.Remove(item3);
					packetList.Remove(item3);
				}
				Log.ToPacketSuccess($"✅ 已删除 {list.Count} 个选中的数据包");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 删除选中包失败: " + ex.Message);
		}
	}

	/// <summary>
	/// toolStrip菜单物品Delete勾选_点击。
	/// </summary>
	private void toolStripMenuItemDeleteChecked_Click(object sender, EventArgs e)
	{
		try
		{
			if (listViewPackets.CheckedItems.Count == 0)
			{
				MessageBox.Show("请先勾选要删除的数据包项", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				if (MessageBox.Show($"确定要删除勾选的 {listViewPackets.CheckedItems.Count} 个数据包吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
				{
					return;
				}
				List<ListViewItem> list = new List<ListViewItem>();
				List<PacketInfo> list2 = new List<PacketInfo>();
				foreach (ListViewItem checkedItem in listViewPackets.CheckedItems)
				{
					list.Add(checkedItem);
					if (checkedItem.Tag is PacketInfo item)
					{
						list2.Add(item);
					}
				}
				foreach (ListViewItem item2 in list)
				{
					listViewPackets.Items.Remove(item2);
				}
				foreach (PacketInfo item3 in list2)
				{
					_customPackets.Remove(item3);
					packetList.Remove(item3);
				}
				Log.ToPacketSuccess($"✅ 已删除 {list.Count} 个勾选的数据包");
			}
		}
		catch (Exception ex)
		{
			Log.ToPacketError("❌ 删除勾选包失败: " + ex.Message);
		}
	}
}
