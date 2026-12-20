using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// ⚡ 快捷面板（WeChat6.16 新增窗体）。
/// 来源：混淆类型 <c>_1D2F5421</c>，WinForms 窗体名 <c>QuickAccessForm</c>，12 个控件。
/// 功能：封包顺图开关 + 全局热键录制 + 顺图前后延时。
/// 混淆名 → 语义名对照（硬证据：控件 Name 字符串 + 同构方法对齐）：
///   <c>_03132D39</c>   -> <see cref="dragging"/>
///   <c>B03C7D89</c>    -> <see cref="dragOffset"/>
///   <c>_97176BB9</c>   -> <see cref="waitingForHotkey"/>
///   <c>_6F0EEFA1</c>   -> <see cref="hotkey"/>
///   <c>A4001098</c>    -> <see cref="originalHotkey"/>
///   <c>_69ACF783</c>   -> <see cref="components"/>
///   <c>_628B2C1A</c>   -> <see cref="InitializeComponent"/>
///   <c>SkillForm_Load</c> -> <see cref="QuickAccessForm_Load"/>（反编译残留的错误事件名，已更正）
///   <c>C424EE2B</c>    -> <see cref="LoadSettings"/>
///   <c>_25A75A8E</c>   -> <see cref="SaveSettings"/>
///   <c>_34B3A995</c>   -> <see cref="FadeIn"/>
///   <c>C197C818</c>    -> <see cref="UpdateHotkeyLabel"/>
///   <c>_15188238</c>   -> <see cref="HotkeyToString"/>
///   <c>AppConfig._90AFB431</c> -> <see cref="AppConfig.ReadValue{T}"/>
///   <c>AppConfig._808E7EAE</c> -> <see cref="AppConfig.WriteValue{T}"/>
///   <c>_61A1CF3C</c>   -> <see cref="Config"/>
///   <c>_61A1CF3C.B315BFA4</c> -> <see cref="Config.g_PacketAutoRunPreDelay"/>
///   <c>_61A1CF3C._9EA3B887</c> -> <see cref="Config.g_PacketAutoRunHotkeySleep"/>
///   <c>_61A1CF3C._9E2843BA</c> -> <see cref="Config.g_PacketAutoRun"/>
///   <c>_61A1CF3C._71BF6F8A</c> -> <see cref="Config.g_PacketAutoRunHotkey"/>
///   <c>Log.A0123C2D</c> -> <see cref="Log.ToMainInfo"/>
///   <c>E7A67486.F9AEC41A</c> -> <see cref="FormTitle.SetWindowTitleWithLabels"/>
/// </summary>
public partial class QuickAccessForm : Form
{
	/// <summary>面板是否正在拖动。</summary>
	private bool dragging;

	/// <summary>拖动起点（相对面板的鼠标坐标）。</summary>
	private Point dragOffset = new Point(0, 0);

	/// <summary>是否处于「按下按键」的录制状态。</summary>
	private bool waitingForHotkey;

	/// <summary>当前设置的顺图热键。</summary>
	private Keys hotkey;

	/// <summary>打开面板时的原始热键，用于关闭时判断是否变更过。</summary>
	private Keys originalHotkey;

	public QuickAccessForm()
	{
		InitializeComponent();
		FormTitle.SetWindowTitleWithLabels(this, "快捷面板", "lblTitle");
		base.KeyPreview = true;
	}

	/// <summary>
	/// 快速入口窗体_加载。
	/// </summary>
	private void QuickAccessForm_Load(object sender, EventArgs e)
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		LoadSettings();
		FadeIn();
	}

	/// <summary>
	/// 从配置文件读回四项设置：顺图开关、热键、顺图前延时、顺图后延时。
	/// 读取期间临时解绑事件，避免赋值触发校验写回。
	/// </summary>
	private void LoadSettings()
	{
		AppConfig appConfig = AppConfig.Instance;
		chkPacketAutoRun.CheckedChanged -= chkPacketAutoRun_CheckedChanged;
		txtAutoRunPreDelay.TextChanged -= txtAutoRunPreDelay_TextChanged;
		txtHotkeySleep.TextChanged -= txtHotkeySleep_TextChanged;
		try
		{
			chkPacketAutoRun.Checked = appConfig.ReadValue("chkPacketAutoRun", false);
			hotkey = (Keys)appConfig.ReadValue("PacketAutoRunHotkey", 0);
			originalHotkey = hotkey;
			UpdateHotkeyLabel();

			txtAutoRunPreDelay.Text = appConfig.ReadValue("PacketAutoRunPreDelay", 1000).ToString();
			txtHotkeySleep.Text = appConfig.ReadValue("PacketAutoRunHotkeySleep", 1000).ToString();
		}
		finally
		{
			chkPacketAutoRun.CheckedChanged += chkPacketAutoRun_CheckedChanged;
			txtAutoRunPreDelay.TextChanged += txtAutoRunPreDelay_TextChanged;
			txtHotkeySleep.TextChanged += txtHotkeySleep_TextChanged;
		}
	}

	/// <summary>
	/// 把四项设置写回配置文件并同步到 <see cref="Config"/> 的运行时字段。
	/// </summary>
	private void SaveSettings()
	{
		AppConfig appConfig = AppConfig.Instance;
		appConfig.WriteValue("chkPacketAutoRun", chkPacketAutoRun.Checked);
		appConfig.WriteValue("PacketAutoRunHotkey", (int)hotkey);

		if (int.TryParse(txtAutoRunPreDelay.Text, out int preDelay))
		{
			appConfig.WriteValue("PacketAutoRunPreDelay", preDelay);
			Config.g_PacketAutoRunPreDelay = preDelay;
		}
		if (int.TryParse(txtHotkeySleep.Text, out int hotkeySleep))
		{
			appConfig.WriteValue("PacketAutoRunHotkeySleep", hotkeySleep);
			Config.g_PacketAutoRunHotkeySleep = hotkeySleep;
		}

		Config.g_PacketAutoRun = chkPacketAutoRun.Checked;
		Config.g_PacketAutoRunHotkey = hotkey;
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
		Close();
	}

	/// <summary>淡入显示（0 → 1，每 20ms 增加 0.05）。</summary>
	private void FadeIn()
	{
		base.Opacity = 0.0;
		Timer timer = new Timer();
		timer.Interval = 20;
		timer.Tick += delegate
		{
			if (base.Opacity < 1.0)
			{
				base.Opacity += 0.05;
			}
			else
			{
				base.Opacity = 1.0;
				timer.Stop();
				timer.Dispose();
			}
		};
		timer.Start();
	}

	/// <summary>
	/// chk封包自动运行_勾选变更。
	/// </summary>
	private void chkPacketAutoRun_CheckedChanged(object sender, EventArgs e)
	{
		Config.g_PacketAutoRun = chkPacketAutoRun.Checked;
	}

	/// <summary>
	/// lblHotkey_点击。
	/// </summary>
	private void lblHotkey_Click(object sender, EventArgs e)
	{
		if (!waitingForHotkey)
		{
			waitingForHotkey = true;
			lblHotkey.Text = "顺图热键(不支持组合键)：[请按下按键]";
			lblHotkey.ForeColor = Color.Yellow;
			lblHotkey.Focus();
		}
	}

	/// <summary>
	/// lblHotkey_鼠标进入。
	/// </summary>
	private void lblHotkey_MouseEnter(object sender, EventArgs e)
	{
		if (!waitingForHotkey)
		{
			lblHotkey.Cursor = Cursors.Hand;
			lblHotkey.ForeColor = Color.FromArgb(100, 181, 246);
		}
	}

	/// <summary>
	/// lblHotkey_鼠标Leave。
	/// </summary>
	private void lblHotkey_MouseLeave(object sender, EventArgs e)
	{
		if (!waitingForHotkey)
		{
			lblHotkey.Cursor = Cursors.Default;
			lblHotkey.ForeColor = Color.White;
		}
	}

	/// <summary>
	/// 录制全局热键：等待状态下按 Esc 取消，按其它任意键即为新热键。
	/// </summary>
	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (waitingForHotkey)
		{
			if (keyData == Keys.Escape)
			{
				waitingForHotkey = false;
				UpdateHotkeyLabel();
				return true;
			}

			hotkey = keyData;
			UpdateHotkeyLabel();
			waitingForHotkey = false;
			lblHotkey.ForeColor = Color.LightGreen;
			Config.g_PacketAutoRunHotkey = hotkey;

			Timer resetColorTimer = new Timer();
			resetColorTimer.Interval = 500;
			resetColorTimer.Tick += delegate
			{
				lblHotkey.ForeColor = Color.White;
				resetColorTimer.Stop();
				resetColorTimer.Dispose();
			};
			resetColorTimer.Start();
			return true;
		}
		return base.ProcessCmdKey(ref msg, keyData);
	}

	/// <summary>刷新热键标签文案。</summary>
	private void UpdateHotkeyLabel()
	{
		if (hotkey == Keys.None)
		{
			lblHotkey.Text = "顺图热键(不支持组合键)：[未设置]";
		}
		else
		{
			lblHotkey.Text = "顺图热键(不支持组合键)：" + HotkeyToString(hotkey);
		}
		lblHotkey.ForeColor = Color.White;
	}

	/// <summary>把 Keys 转成可读文本（修饰键 + 符号键名）。</summary>
	private string HotkeyToString(Keys keyData)
	{
		string text = "";
		if ((keyData & Keys.Control) == Keys.Control)
		{
			text += "Ctrl+";
		}
		if ((keyData & Keys.Shift) == Keys.Shift)
		{
			text += "Shift+";
		}
		if ((keyData & Keys.Alt) == Keys.Alt)
		{
			text += "Alt+";
		}
		Keys keyCode = keyData & Keys.KeyCode;
		return keyCode switch
		{
			Keys.Oemtilde => text + "`",
			Keys.OemMinus => text + "-",
			Keys.Oemplus => text + "=",
			Keys.OemOpenBrackets => text + "[",
			Keys.OemCloseBrackets => text + "]",
			Keys.OemPipe => text + "\\",
			Keys.OemSemicolon => text + ";",
			Keys.OemQuotes => text + "'",
			Keys.Oemcomma => text + ",",
			Keys.OemPeriod => text + ".",
			Keys.OemQuestion => text + "/",
			Keys.Space => text + "Space",
			_ => text + keyCode,
		};
	}

	/// <summary>
	/// txt自动运行PreDelay_文本变更。
	/// </summary>
	private void txtAutoRunPreDelay_TextChanged(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtAutoRunPreDelay.Text))
		{
			return;
		}
		if (!int.TryParse(txtAutoRunPreDelay.Text, out int value))
		{
			txtAutoRunPreDelay.Text = Config.g_PacketAutoRunPreDelay.ToString();
		}
		else if (value < 10)
		{
			txtAutoRunPreDelay.Text = "10";
		}
		else if (value > 10000)
		{
			txtAutoRunPreDelay.Text = "10000";
		}
		else
		{
			Config.g_PacketAutoRunPreDelay = value;
		}
	}

	/// <summary>
	/// txtHotkey休眠_文本变更。
	/// </summary>
	private void txtHotkeySleep_TextChanged(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtHotkeySleep.Text))
		{
			return;
		}
		if (!int.TryParse(txtHotkeySleep.Text, out int value))
		{
			txtHotkeySleep.Text = Config.g_PacketAutoRunHotkeySleep.ToString();
		}
		else if (value < 10)
		{
			txtHotkeySleep.Text = "10";
		}
		else if (value > 10000)
		{
			txtHotkeySleep.Text = "10000";
		}
		else
		{
			Config.g_PacketAutoRunHotkeySleep = value;
		}
	}

	/// <summary>
	/// 在窗体Closing。
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		SaveSettings();
		if (hotkey != originalHotkey)
		{
			if (hotkey != Keys.None)
			{
				Log.ToMainInfo($"⚙️ 封包顺图热键已设置为: {HotkeyToString(hotkey)} (键码: {(int)hotkey})");
			}
			else
			{
				Log.ToMainInfo("⚙️ 封包顺图热键: [未设置]");
			}
		}
		base.OnFormClosing(e);
	}

}
