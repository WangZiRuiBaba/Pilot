// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _F1102301)
// 语义化窗体: MonitorForm —— VNC 监控画面（异步抓帧循环 + 窗口跟随 + 可拖拽缩放）
// 控件数: 13   窗口: 824 x 524   标题栏: 50
//
// 混淆名 → 语义名：
//     _F1102301  -> MonitorForm                _15395C07  -> InitializeComponent
//     _192C9A3F  -> dragging                   _8238319D  -> dragOffset
//     A9B4BB0E   -> resizing                   _74A2CB9E  -> resizeStartMouse
//     _8F89C3B9  -> resizeStartSize            _710F3810  -> captureCts
//     FF122638   -> captureTask                D7AC4537   -> captureRunning
//     _61AE6C02  -> captureDelayMs (默认 80)    EDB49DB3   -> consecutiveFailures
//     _4132EB22  -> MaxFailureCount (const 20) _1B060C01  -> monitorName
//     _508913A0  -> mainForm                   _431D5D8D  -> followWindow
//     _991A6686  -> components
//     _6C0D4530  -> LoadFollowWindowSetting     _3F9B4489  -> FollowMainForm
//     _2D0D062F  -> ApplyQualityLevel           D1277136   -> UpdateQualityLabel
//     E90324A5   -> UpdateDelayLabel            C2B98899   -> ApplyDefaultBounds
//     F0839609   -> RestoreWindowBounds         CCA15999   -> SaveWindowBounds
//     F11A218A   -> StartCaptureLoop            _28368F1F  -> StopCaptureLoop
//     B5123D04   -> CaptureLoopAsync            _6EB322BB  -> CaptureOnce
//     _2F98842D  -> ReleaseImage                _3BA1E428  -> ShowFrame
//     E7190E31   -> CloseSafe                   _22035789  -> CaptureLoopAsync（无参重载，已内联）
//     A82785BE   -> Close                       SkillForm_Load -> MonitorForm_Load
//     EA183D2E   -> 等待循环状态机（已改写为 async/await）
//     CAA1AC94   -> 抓帧循环状态机（已改写为 async/await）
//     FC1A7383 / A2B26A37 -> Invoke 闭包（已内联为 lambda）
//
// Pilot 侧接线：
//     VNCKeyMouse._9E0C9B9C        -> VNCKeyMouse.Instance
//     VNCKeyMouse.DCACEB05         -> IsConnected
//     VNCKeyMouse._320B4326()      -> CaptureScreen()
//     VNCKeyMouse._94A918B5(rect)  -> RequestFramebufferUpdate(x, y, w, h, false)
//     VNCKeyMouse.C2BAA22C(bool)   -> Pilot 侧 VNC 实现无「启用抓帧」开关，此处不调用
//     VNCKeyMouse.C71BE123(level)  -> Pilot 侧 VNC 实现无压缩级别，仅记录偏好到配置
//     VNCKeyMouse._190A0331        -> 质量枚举（Low/Medium/High），Pilot 侧无对应类型
//     Log._3F297B0F / _741DE5AA    -> Log.ToMainWarning / Log.ToMainError
//     E7A67486.DC3E4DA4            -> FormTitle.AttachTitle
//     AppConfig.Instance._90AFB431 / _808E7EAE -> ReadValue / WriteValue
// ============================================================================
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// VNC 监控窗口
/// 以固定间隔从 VNCKeyMouse 抓取整屏帧并显示，可选让目标窗口跟随本窗体的位置与尺寸。
/// </summary>
public partial class MonitorForm : Form
{
	/// <summary>连续抓帧失败达到该次数即判定 VNC 断开</summary>
	private const int MaxFailureCount = 20;

	/// <summary>
	/// dragging。
	/// </summary>
	private bool dragging;
	/// <summary>
	/// drag偏移。
	/// </summary>
	private Point dragOffset = new Point(0, 0);
	/// <summary>
	/// resizing。
	/// </summary>
	private bool resizing;
	/// <summary>
	/// resize开始鼠标。
	/// </summary>
	private Point resizeStartMouse = new Point(0, 0);
	/// <summary>
	/// resize开始Size。
	/// </summary>
	private Size resizeStartSize = new Size(0, 0);
	/// <summary>
	/// captureCts。
	/// </summary>
	private CancellationTokenSource captureCts;
	/// <summary>
	/// capture任务。
	/// </summary>
	private Task captureTask;
	/// <summary>
	/// capture运行ning。
	/// </summary>
	private bool captureRunning;
	/// <summary>
	/// captureDelayMs。
	/// </summary>
	private int captureDelayMs = 80;
	/// <summary>
	/// consecutive失败ures。
	/// </summary>
	private int consecutiveFailures;
	/// <summary>
	/// monitor名称。
	/// </summary>
	private string monitorName = string.Empty;
	/// <summary>
	/// main窗体。
	/// </summary>
	private MainForm mainForm;
	/// <summary>
	/// follow窗口。
	/// </summary>
	private bool followWindow;
	/// <summary>
	/// main窗体。
	/// </summary>
	public MonitorForm(string monitorName, MainForm mainForm = null)
	{
		InitializeComponent();
		this.monitorName = monitorName;
		this.mainForm = mainForm;
	}

	/// <summary>
	/// 监控窗体_加载。
	/// </summary>
	private void MonitorForm_Load(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(monitorName))
		{
			lblTitle.Text = "📹 " + FormTitle.AppName + " - " + monitorName;
			Text = monitorName + " - 监控";
		}
		else
		{
			lblTitle.Text = "📹 监控";
			Text = "监控";
		}
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		RestoreWindowBounds();
		try
		{
			VNCKeyMouse vnc = VNCKeyMouse.Instance;
			vnc.RequestFramebufferUpdate(0, 0, 1067, 600, incremental: false);
			int quality = AppConfig.Instance.ReadValue("MonitorQualityLevel", 2);
			quality = Math.Max(0, Math.Min(2, quality));
			trackBarQuality.Value = quality;
			ApplyQualityLevel();
			UpdateQualityLabel();
			int delay = AppConfig.Instance.ReadValue("MonitorCaptureDelayMs", 20);
			captureDelayMs = Math.Max(0, Math.Min(100, delay));
			try
			{
				trackBarDelay.Minimum = 0;
				trackBarDelay.Maximum = 100;
				trackBarDelay.Value = 100 - captureDelayMs;
			}
			catch
			{
			}
			UpdateDelayLabel();
		}
		catch
		{
		}
		LoadFollowWindowSetting();
		StartCaptureLoop();
	}

	/// <summary>
	/// 读取「窗口跟随」开关
	/// </summary>
	private void LoadFollowWindowSetting()
	{
		try
		{
			bool follow = AppConfig.Instance.ReadValue("MonitorFollowWindow", false);
			chkFollowWindow.Checked = follow;
			followWindow = follow;
		}
		catch
		{
			chkFollowWindow.Checked = false;
			followWindow = false;
		}
	}

	/// <summary>
	/// chkFollow窗口_勾选变更。
	/// </summary>
	private void chkFollowWindow_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			followWindow = chkFollowWindow.Checked;
			AppConfig.Instance.WriteValue("MonitorFollowWindow", followWindow);
			if (followWindow)
			{
				FollowMainForm();
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 让目标窗口贴到监控窗口下方，超出工作区时自动翻转到上方并夹紧边界
	/// </summary>
	private void FollowMainForm()
	{
		try
		{
			if (!followWindow || mainForm == null || mainForm.IsDisposed)
			{
				return;
			}
			Rectangle workingArea = Screen.FromControl(this).WorkingArea;
			int x = base.Location.X;
			int y = base.Location.Y + base.Height;
			Size size = new Size(base.Width, mainForm.Height);
			if (y + size.Height > workingArea.Bottom)
			{
				y = base.Location.Y - size.Height;
			}
			if (x + size.Width > workingArea.Right)
			{
				x = workingArea.Right - size.Width;
			}
			if (x < workingArea.Left)
			{
				x = workingArea.Left;
			}
			if (y < workingArea.Top)
			{
				y = workingArea.Top;
			}
			Point targetLocation = new Point(x, y);
			if (mainForm.InvokeRequired)
			{
				mainForm.BeginInvoke((Action)delegate
				{
					mainForm.Size = size;
					mainForm.Location = targetLocation;
				});
			}
			else
			{
				mainForm.Size = size;
				mainForm.Location = targetLocation;
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// track栏Quality_值变更。
	/// </summary>
	private void trackBarQuality_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			ApplyQualityLevel();
			AppConfig.Instance.WriteValue("MonitorQualityLevel", trackBarQuality.Value);
			UpdateQualityLabel();
		}
		catch
		{
		}
	}

	/// <summary>
	/// 把滑块档位映射为 VNC 质量偏好
	/// 6.16 里调用 VNCKeyMouse 的压缩级别设置；Pilot 侧 VNC 实现未暴露该开关，
	/// 这里保留偏好落盘与标签反馈，真正的压缩级别待 VNC 层补齐后再接。
	/// </summary>
	private void ApplyQualityLevel()
	{
		switch (trackBarQuality.Value)
		{
		case 0:
			AppConfig.Instance.WriteValue("MonitorQualityName", "低");
			break;
		case 1:
			AppConfig.Instance.WriteValue("MonitorQualityName", "中");
			break;
		case 2:
			AppConfig.Instance.WriteValue("MonitorQualityName", "高");
			break;
		}
	}

	/// <summary>
	/// 更新Quality标签。
	/// </summary>
	private void UpdateQualityLabel()
	{
		try
		{
			string text = "";
			switch (trackBarQuality.Value)
			{
			case 0:
				text = "低";
				break;
			case 1:
				text = "中";
				break;
			case 2:
				text = "高";
				break;
			}
			if (lblQuality != null)
			{
				lblQuality.Text = "清晰度：" + text;
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// 更新Delay标签。
	/// </summary>
	private void UpdateDelayLabel()
	{
		try
		{
			if (lblDelay != null)
			{
				lblDelay.Text = $"流畅度：{captureDelayMs}ms";
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// track栏Delay_值变更。
	/// </summary>
	private void trackBarDelay_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			int delay = (captureDelayMs = 100 - Math.Max(0, Math.Min(100, trackBarDelay.Value)));
			AppConfig.Instance.WriteValue("MonitorCaptureDelayMs", delay);
			UpdateDelayLabel();
		}
		catch
		{
		}
	}

	/// <summary>
	/// 默认窗口尺寸与位置
	/// </summary>
	private void ApplyDefaultBounds()
	{
		base.Size = new Size(824, 524);
		base.StartPosition = FormStartPosition.CenterScreen;
	}

	/// <summary>
	/// 从配置恢复窗口尺寸与位置（尺寸下限 344x254，位置需落在主屏工作区内）
	/// </summary>
	private void RestoreWindowBounds()
	{
		try
		{
			AppConfig config = AppConfig.Instance;
			int width = config.ReadValue("MonitorWindowWidth", 0);
			int height = config.ReadValue("MonitorWindowHeight", 0);
			if (width > 0 && height > 0)
			{
				if (width >= 344 && height >= 254)
				{
					base.Size = new Size(width, height);
				}
				else
				{
					ApplyDefaultBounds();
				}
			}
			else
			{
				ApplyDefaultBounds();
			}
			int x = config.ReadValue("MonitorWindowX", 0);
			int y = config.ReadValue("MonitorWindowY", 0);
			if (x > 0 && y > 0)
			{
				Point point = new Point(x, y);
				Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
				if (workingArea.Contains(point) && point.X + base.Width <= workingArea.Right && point.Y + base.Height <= workingArea.Bottom)
				{
					base.StartPosition = FormStartPosition.Manual;
					base.Location = point;
				}
				else
				{
					base.StartPosition = FormStartPosition.CenterScreen;
				}
			}
			else
			{
				base.StartPosition = FormStartPosition.CenterScreen;
			}
		}
		catch (Exception)
		{
			ApplyDefaultBounds();
		}
	}

	/// <summary>
	/// 窗口正常态时把尺寸位置写回配置
	/// </summary>
	private void SaveWindowBounds()
	{
		try
		{
			if (base.WindowState == FormWindowState.Normal)
			{
				AppConfig config = AppConfig.Instance;
				config.WriteValue("MonitorWindowX", base.Location.X);
				config.WriteValue("MonitorWindowY", base.Location.Y);
				config.WriteValue("MonitorWindowWidth", base.Size.Width);
				config.WriteValue("MonitorWindowHeight", base.Size.Height);
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 启动抓帧循环
	/// </summary>
	private void StartCaptureLoop()
	{
		if (captureRunning)
		{
			return;
		}
		captureRunning = true;
		captureCts = new CancellationTokenSource();
		CancellationToken token = captureCts.Token;
		captureTask = Task.Run(() => CaptureLoopAsync(token));
	}

	/// <summary>
	/// 停止抓帧循环并等待其退出（最多 1 秒）
	/// </summary>
	private void StopCaptureLoop()
	{
		if (!captureRunning)
		{
			return;
		}
		captureRunning = false;
		captureCts?.Cancel();
		try
		{
			captureTask?.Wait(1000);
		}
		catch (Exception)
		{
		}
		captureCts?.Dispose();
		captureCts = null;
		captureTask = null;
		ReleaseImage();
	}

	/// <summary>
	/// 抓帧循环：成功则按设定间隔继续，连续失败 MaxFailureCount 次判定 VNC 断开
	/// </summary>
	private async Task CaptureLoopAsync(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				if (CaptureOnce())
				{
					consecutiveFailures = 0;
				}
				else
				{
					consecutiveFailures++;
					if (consecutiveFailures >= MaxFailureCount)
					{
						Log.ToMainWarning("⚠️ VNC 连接已断开，关闭监控窗口");
						CloseSafe();
						break;
					}
				}
				await Task.Delay(Math.Max(0, Math.Min(100, captureDelayMs)), token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
				try
				{
					await Task.Delay(500, token);
				}
				catch (OperationCanceledException)
				{
					break;
				}
			}
		}
	}

	/// <summary>
	/// 抓一帧并送到 PictureBox，返回是否成功
	/// </summary>
	private bool CaptureOnce()
	{
		try
		{
			VNCKeyMouse vnc = VNCKeyMouse.Instance;
			if (vnc == null || !vnc.IsConnected)
			{
				return false;
			}
			Bitmap frame = vnc.CaptureScreen();
			if (frame == null)
			{
				return false;
			}
			if (base.InvokeRequired)
			{
				BeginInvoke((Action)delegate
				{
					ShowFrame(frame);
				});
			}
			else
			{
				ShowFrame(frame);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 释放当前显示的画面
	/// </summary>
	private void ReleaseImage()
	{
		try
		{
			if (pictureBoxMonitor?.Image != null)
			{
				pictureBoxMonitor.Image.Dispose();
				pictureBoxMonitor.Image = null;
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// 替换 PictureBox 的画面（旧图先释放）
	/// </summary>
	private void ShowFrame(Bitmap frame)
	{
		try
		{
			if (pictureBoxMonitor != null && frame != null)
			{
				if (pictureBoxMonitor.Image != null)
				{
					pictureBoxMonitor.Image.Dispose();
				}
				pictureBoxMonitor.Image = frame;
			}
		}
		catch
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
		if (followWindow)
		{
			FollowMainForm();
		}
	}

	/// <summary>
	/// lblResizeGrip_鼠标按下。
	/// </summary>
	private void lblResizeGrip_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			resizing = true;
			resizeStartMouse = Control.MousePosition;
			resizeStartSize = base.Size;
		}
	}

	/// <summary>
	/// 右下角拖拽缩放，保持 16:9 画面比例（画面区 = 宽-24，高 = 画面/1.777... + 50 标题 + 24 边框）
	/// </summary>
	private void lblResizeGrip_MouseMove(object sender, MouseEventArgs e)
	{
		if (!resizing)
		{
			return;
		}
		Point mousePosition = Control.MousePosition;
		int deltaX = mousePosition.X - resizeStartMouse.X;
		int width = resizeStartSize.Width + deltaX;
		int height = (int)((double)(width - 24) / 1.7777777777777777) + 50 + 24;
		if (width < 344)
		{
			width = 344;
			height = 254;
		}
		Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
		int maxWidth = workingArea.Width - base.Location.X;
		int maxHeight = workingArea.Height - base.Location.Y;
		if (width > maxWidth)
		{
			width = maxWidth;
			height = (int)((double)(width - 24) / 1.7777777777777777) + 50 + 24;
		}
		if (height > maxHeight)
		{
			height = maxHeight;
			width = (int)((double)(height - 50 - 24) * 1.7777777777777777) + 24;
		}
		base.Size = new Size(width, height);
	}

	/// <summary>
	/// lblResizeGrip_鼠标抬起。
	/// </summary>
	private void lblResizeGrip_MouseUp(object sender, MouseEventArgs e)
	{
		resizing = false;
		if (followWindow)
		{
			FollowMainForm();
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
		Close();
	}

	/// <summary>
	/// 跨线程安全关闭（抓帧线程判定断开时调用）
	/// </summary>
	private void CloseSafe()
	{
		try
		{
			if (base.InvokeRequired)
			{
				BeginInvoke((Action)delegate
				{
					Close();
				});
			}
			else
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			Log.ToMainError("❌ 关闭监控窗口时出错: " + ex.Message);
		}
	}

	/// <summary>
	/// 在窗体Closing。
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		SaveWindowBounds();
		StopCaptureLoop();
		ReleaseImage();
		base.OnFormClosing(e);
	}

}
