using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 登录窗体
/// 提供用户登录界面，支持卡密登录、保存登录信息、解绑等功能
/// </summary>
public partial class LoginForm : Form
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
	/// 函数哈希字典（用于某些验证功能）
	/// </summary>
	private Dictionary<string, string> functionHashes = new Dictionary<string, string>();

	/// <summary>
	/// 登录是否成功
	/// </summary>
	public bool LoginSuccess { get; private set; }

	/// <summary>
	/// 访问密钥（卡密）
	/// </summary>
	public string AccessKey { get; private set; } = "";

	/// <summary>
	/// 构造函数
	/// 初始化登录窗体
	/// </summary>
	public LoginForm()
	{
		InitializeComponent();
	}

	/// <summary>
	/// 窗体加载事件处理
	/// 初始化配置、登录验证系统、加载上次登录信息等
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void LoginForm_Load(object sender, EventArgs e)
	{
		AppConfig.Instance.LoadAll();
		Login.ProxyVerifyInit();
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		LoadLastLoginInfo();
		txtInput.Focus();
		RestoreOriginalMessage();
		AddTextBoxBorder();
	}

	/// <summary>
	/// 保存登录信息
	/// 将登录密钥保存到配置文件
	/// </summary>
	/// <param name="loginKey">登录密钥（卡密）</param>
	private void SaveLoginInfo(string loginKey)
	{
		try
		{
			AppConfig.Instance.WriteValue("Card", loginKey);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 加载上次登录信息
	/// 从配置文件读取上次使用的卡密并填充到输入框
	/// </summary>
	private void LoadLastLoginInfo()
	{
		try
		{
			string card = AppConfig.Instance.Card;
			if (!string.IsNullOrWhiteSpace(card))
			{
				txtInput.Text = card;
				txtInput.SelectionStart = txtInput.Text.Length;
				txtInput.SelectionLength = 0;
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 添加文本框边框
	/// 为输入框添加绿色边框效果
	/// </summary>
	private void AddTextBoxBorder()
	{
		Panel panel = new Panel();
		panel.BackColor = Color.FromArgb(0, 255, 127);
		panel.Size = new Size(txtInput.Width + 4, txtInput.Height + 4);
		panel.Location = new Point(txtInput.Location.X - 2, txtInput.Location.Y - 2);
		txtInput.Parent = panel;
		txtInput.Location = new Point(2, 2);
		panelMain.Controls.Add(panel);
		panel.BringToFront();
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
	/// 设置对话框结果为取消并关闭窗体
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnClose_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	/// <summary>
	/// 登录按钮点击事件处理
	/// 执行登录操作
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnLogin_Click(object sender, EventArgs e)
	{
		Perform();
	}

	/// <summary>
	/// 输入框按键事件处理
	/// 当按下回车键时执行登录
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void txtInput_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Perform();
		}
	}

	/// <summary>
	/// 执行登录
	/// 验证卡密并处理登录结果（异步执行）
	/// </summary>
	private void Perform()
	{
		string inputKey = txtInput.Text.Trim();
		if (string.IsNullOrEmpty(inputKey))
		{
			ShowMessage("❌ 请输入领航员工号", Color.FromArgb(255, 100, 100));
			return;
		}
		// 禁用按钮和输入框，显示"打卡中"状态，防止重复提交
		btnLogin.Text = "🔄 打卡中";
		btnLogin.Enabled = false;
		txtInput.Enabled = false;
		// 异步执行登录验证，避免阻塞 UI 线程
		Task.Run(delegate
		{
			try
			{
				(bool Success, string Message) loginResult = Login.UserLogin(inputKey);
				Invoke((Action)delegate
				{
					if (loginResult.Success)
					{
						// 登录成功：保存信息、显示成功消息、延迟后关闭窗体
						LoginSuccess = true;
						AccessKey = inputKey;
						ShowMessage("✅ " + loginResult.Message, Color.FromArgb(0, 255, 127));
						SaveLoginInfo(inputKey);
						Task.Delay(1500).ContinueWith(delegate
						{
							Invoke((Action)delegate
							{
								base.DialogResult = DialogResult.OK;
								Close();
							});
						});
					}
					else
					{
						// 登录失败：显示错误消息、恢复按钮状态
						ShowMessage("❌ " + loginResult.Message, Color.FromArgb(255, 100, 100));
						txtInput.Clear();
						txtInput.Focus();
						btnLogin.Text = "🚀 打卡";
						btnLogin.Enabled = true;
						txtInput.Enabled = true;
					}
				});
			}
			catch (Exception ex)
			{
				// 异常处理：显示异常消息、恢复按钮状态
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Invoke((Action)delegate
				{
					ShowMessage("❌ 登录过程发生异常：" + ex3.Message, Color.FromArgb(255, 100, 100));
					btnLogin.Text = "🚀 打卡";
					btnLogin.Enabled = true;
					txtInput.Enabled = true;
					txtInput.Focus();
				});
			}
		});
	}

	/// <summary>
	/// 解绑按钮点击事件处理
	/// 解绑当前卡密
	/// </summary>
	/// <param name="sender">事件源</param>
	/// <param name="e">事件参数</param>
	private void btnUnbind_Click(object sender, EventArgs e)
	{
		string text = txtInput.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			ShowMessage("❌ 请输入领航员工号", Color.FromArgb(255, 100, 100));
		}
		else
		{
			Login.UserUnbound(text);
		}
	}

	/// <summary>
	/// 显示消息
	/// 在界面上显示消息，3秒后自动恢复原始消息
	/// </summary>
	/// <param name="message">要显示的消息</param>
	/// <param name="color">消息颜色</param>
	private void ShowMessage(string message, Color color)
	{
		OptimizeMessageDisplay(message, color);
		Task.Delay(3000).ContinueWith(delegate
		{
			if (base.IsHandleCreated && !base.IsDisposed)
			{
				Invoke((Action)delegate
				{
					if (lblSubtitle.Text == message)
					{
						RestoreOriginalMessage();
					}
				});
			}
		});
	}

	/// <summary>
	/// 优化消息显示
	/// 根据消息长度自动调整标签大小和位置，支持长文本自动换行
	/// </summary>
	/// <param name="message">要显示的消息</param>
	/// <param name="color">消息颜色</param>
	private void OptimizeMessageDisplay(string message, Color color)
	{
		lblSubtitle.ForeColor = color;
		// 计算可用宽度（面板宽度减去边距）
		int num = panelMain.Width - 60;
		// 如果文本宽度超过可用宽度，使用长文本处理
		if (TextRenderer.MeasureText(message, lblSubtitle.Font).Width > num)
		{
			HandleLongText(message, color, num);
			return;
		}
		// 短文本：使用自动大小，居中对齐
		lblSubtitle.AutoSize = true;
		lblSubtitle.MaximumSize = new Size(0, 0);
		lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
		lblSubtitle.Text = message;
		lblSubtitle.Refresh();
		// 计算居中位置
		int num2 = (panelMain.Width - lblSubtitle.Width) / 2;
		lblSubtitle.Location = new Point(num2, lblSubtitle.Location.Y);
	}

	/// <summary>
	/// 处理长文本显示
	/// 将长文本自动换行显示，并调整标签高度和位置
	/// </summary>
	/// <param name="message">要显示的消息</param>
	/// <param name="color">消息颜色</param>
	/// <param name="maxWidth">最大宽度</param>
	private void HandleLongText(string message, Color color, int maxWidth)
	{
		// 禁用自动大小，使用固定宽度
		lblSubtitle.AutoSize = false;
		lblSubtitle.Width = maxWidth;
		lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
		lblSubtitle.Text = message;
		// 测量文本所需的高度（支持自动换行）
		Size size = TextRenderer.MeasureText(message, lblSubtitle.Font, new Size(maxWidth, int.MaxValue), TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
		// 设置标签高度（至少 20 像素）
		lblSubtitle.Height = Math.Max(size.Height, 20);
		// 计算居中位置
		int num = (panelMain.Width - maxWidth) / 2;
		lblSubtitle.Location = new Point(num, lblSubtitle.Location.Y);
		lblSubtitle.ForeColor = color;
	}

	/// <summary>
	/// 恢复原始消息
	/// 将标签恢复为默认的提示文本和样式
	/// </summary>
	private void RestoreOriginalMessage()
	{
		lblSubtitle.Text = "请输入您的领航员工号";
		lblSubtitle.ForeColor = Color.FromArgb(180, 180, 180);
		// 恢复自动大小和默认位置
		lblSubtitle.AutoSize = true;
		lblSubtitle.MaximumSize = new Size(0, 0);
		lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
		lblSubtitle.Location = new Point(135, 20);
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
