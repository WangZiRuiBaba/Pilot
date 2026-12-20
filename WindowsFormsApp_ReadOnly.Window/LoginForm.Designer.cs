using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// LoginForm 设计器代码
/// </summary>
partial class LoginForm
{
	/// <summary>
	/// 组件容器
	/// </summary>
	private IContainer components = null;

	/// <summary>
	/// 窗体头部面板
	/// </summary>
	private Panel panelHeader;

	/// <summary>
	/// 关闭按钮
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// 最小化按钮
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// 标题标签
	/// </summary>
	private Label lblTitle;

	/// <summary>
	/// 主面板
	/// </summary>
	private Panel panelMain;

	/// <summary>
	/// 输入框（用于输入卡密）
	/// </summary>
	private TextBox txtInput;

	/// <summary>
	/// 输入提示标签
	/// </summary>
	private Label lblInputHint;

	/// <summary>
	/// 登录按钮
	/// </summary>
	private Button btnLogin;

	/// <summary>
	/// 页脚标签
	/// </summary>
	private Label lblFooter;

	/// <summary>
	/// 副标题标签
	/// </summary>
	private Label lblSubtitle;

	/// <summary>
	/// 解绑按钮
	/// </summary>
	private Button btnUnbind;

	/// <summary>
	/// 清理所有正在使用的资源
	/// </summary>
	/// <param name="disposing">如果应释放托管资源，为 true；否则为 false</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary>
	/// 设计器支持所需的方法 - 不要使用代码编辑器修改
	/// 此方法的内容
	/// </summary>
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsFormsApp_ReadOnly.Window.LoginForm));
		this.panelHeader = new System.Windows.Forms.Panel();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnMinimize = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
		this.panelMain = new System.Windows.Forms.Panel();
		this.btnUnbind = new System.Windows.Forms.Button();
		this.lblFooter = new System.Windows.Forms.Label();
		this.btnLogin = new System.Windows.Forms.Button();
		this.lblInputHint = new System.Windows.Forms.Label();
		this.txtInput = new System.Windows.Forms.TextBox();
		this.lblSubtitle = new System.Windows.Forms.Label();
		this.panelHeader.SuspendLayout();
		this.panelMain.SuspendLayout();
		base.SuspendLayout();
		this.panelHeader.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		this.panelHeader.Controls.Add(this.btnClose);
		this.panelHeader.Controls.Add(this.btnMinimize);
		this.panelHeader.Controls.Add(this.lblTitle);
		this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
		this.panelHeader.Location = new System.Drawing.Point(0, 0);
		this.panelHeader.Name = "panelHeader";
		this.panelHeader.Size = new System.Drawing.Size(358, 50);
		this.panelHeader.TabIndex = 0;
		this.panelHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseDown);
		this.panelHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseMove);
		this.panelHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseUp);
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.BackColor = System.Drawing.Color.Transparent;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 17, 35);
		this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnClose.Font = new System.Drawing.Font("Segoe MDL2 Assets", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.ForeColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(323, 0);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(35, 25);
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "✕";
		this.btnClose.UseVisualStyleBackColor = false;
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(60, 60, 65);
		this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnMinimize.Font = new System.Drawing.Font("Segoe MDL2 Assets", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnMinimize.ForeColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(285, 0);
		this.btnMinimize.Name = "btnMinimize";
		this.btnMinimize.Size = new System.Drawing.Size(35, 25);
		this.btnMinimize.TabIndex = 1;
		this.btnMinimize.Text = "🗕";
		this.btnMinimize.UseVisualStyleBackColor = false;
		this.btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.lblTitle.ForeColor = System.Drawing.Color.White;
		this.lblTitle.Location = new System.Drawing.Point(15, 15);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Size = new System.Drawing.Size(29, 19);
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "🔐 ";
		this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseDown);
		this.lblTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseMove);
		this.lblTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(panelHeader_MouseUp);
		this.panelMain.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
		this.panelMain.Controls.Add(this.btnUnbind);
		this.panelMain.Controls.Add(this.lblFooter);
		this.panelMain.Controls.Add(this.btnLogin);
		this.panelMain.Controls.Add(this.lblInputHint);
		this.panelMain.Controls.Add(this.txtInput);
		this.panelMain.Controls.Add(this.lblSubtitle);
		this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelMain.Location = new System.Drawing.Point(0, 50);
		this.panelMain.Name = "panelMain";
		this.panelMain.Padding = new System.Windows.Forms.Padding(30);
		this.panelMain.Size = new System.Drawing.Size(358, 203);
		this.panelMain.TabIndex = 1;
		this.btnUnbind.BackColor = System.Drawing.Color.LimeGreen;
		this.btnUnbind.FlatAppearance.BorderSize = 0;
		this.btnUnbind.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 100, 210);
		this.btnUnbind.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 140, 255);
		this.btnUnbind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnUnbind.Font = new System.Drawing.Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.btnUnbind.ForeColor = System.Drawing.Color.White;
		this.btnUnbind.Location = new System.Drawing.Point(189, 101);
		this.btnUnbind.Name = "btnUnbind";
		this.btnUnbind.Size = new System.Drawing.Size(91, 45);
		this.btnUnbind.TabIndex = 6;
		this.btnUnbind.Text = "🔗 跳槽";
		this.btnUnbind.UseVisualStyleBackColor = false;
		this.btnUnbind.Click += new System.EventHandler(btnUnbind_Click);
		this.lblFooter.AutoSize = true;
		this.lblFooter.Font = new System.Drawing.Font("Microsoft YaHei UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
		this.lblFooter.Location = new System.Drawing.Point(110, 169);
		this.lblFooter.Name = "lblFooter";
		this.lblFooter.Size = new System.Drawing.Size(130, 16);
		this.lblFooter.TabIndex = 5;
		this.lblFooter.Text = "⚡ Powered by Pilot";
		this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnLogin.BackColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.btnLogin.FlatAppearance.BorderSize = 0;
		this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 50, 60);
		this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 80, 90);
		this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnLogin.Font = new System.Drawing.Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.btnLogin.ForeColor = System.Drawing.Color.White;
		this.btnLogin.Location = new System.Drawing.Point(75, 101);
		this.btnLogin.Name = "btnLogin";
		this.btnLogin.Size = new System.Drawing.Size(91, 45);
		this.btnLogin.TabIndex = 4;
		this.btnLogin.Text = "🔑 打卡";
		this.btnLogin.UseVisualStyleBackColor = false;
		this.btnLogin.Click += new System.EventHandler(btnLogin_Click);
		this.lblInputHint.AutoSize = true;
		this.lblInputHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lblInputHint.ForeColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.lblInputHint.Location = new System.Drawing.Point(25, 44);
		this.lblInputHint.Name = "lblInputHint";
		this.lblInputHint.Size = new System.Drawing.Size(69, 16);
		this.lblInputHint.TabIndex = 3;
		this.lblInputHint.Text = "🔑 领航员工号";
		this.txtInput.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtInput.Font = new System.Drawing.Font("Consolas", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtInput.ForeColor = System.Drawing.Color.White;
		this.txtInput.Location = new System.Drawing.Point(25, 64);
		this.txtInput.Name = "txtInput";
		this.txtInput.Size = new System.Drawing.Size(300, 19);
		this.txtInput.TabIndex = 2;
		this.txtInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtInput.KeyDown += new System.Windows.Forms.KeyEventHandler(txtInput_KeyDown);
		this.lblSubtitle.AutoSize = true;
		this.lblSubtitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
		this.lblSubtitle.Location = new System.Drawing.Point(106, 16);
		this.lblSubtitle.Name = "lblSubtitle";
		this.lblSubtitle.Size = new System.Drawing.Size(37, 20);
		this.lblSubtitle.TabIndex = 1;
		this.lblSubtitle.Text = "领航员工号";
		this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		base.ClientSize = new System.Drawing.Size(358, 253);
		base.Controls.Add(this.panelMain);
		base.Controls.Add(this.panelHeader);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "LoginForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.Load += new System.EventHandler(LoginForm_Load);
		this.panelHeader.ResumeLayout(false);
		this.panelHeader.PerformLayout();
		this.panelMain.ResumeLayout(false);
		this.panelMain.PerformLayout();
		base.ResumeLayout(false);
	}
}
