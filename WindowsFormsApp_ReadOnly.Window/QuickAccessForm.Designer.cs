using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// QuickAccessForm 设计器代码
/// </summary>
public partial class QuickAccessForm
{
	#region 控件字段声明

	/// <summary>
	/// components。
	/// </summary>
	private IContainer components;

	/// <summary>
	/// panelHeader。
	/// </summary>
	private Panel panelHeader;

	/// <summary>
	/// btn最小imize。
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// btn关闭。
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// lbl标题。
	/// </summary>
	private Label lblTitle;

	/// <summary>
	/// panel主。
	/// </summary>
	private Panel panelMain;

	/// <summary>
	/// lblHotkey。
	/// </summary>
	private Label lblHotkey;

	/// <summary>
	/// chk封包自动运行。
	/// </summary>
	private CheckBox chkPacketAutoRun;

	/// <summary>
	/// txt自动运行PreDelay。
	/// </summary>
	private TextBox txtAutoRunPreDelay;

	/// <summary>
	/// lbl自动运行PreDelay。
	/// </summary>
	private Label lblAutoRunPreDelay;

	/// <summary>
	/// txtHotkey休眠。
	/// </summary>
	private TextBox txtHotkeySleep;

	/// <summary>
	/// lblHotkey休眠。
	/// </summary>
	private Label lblHotkeySleep;

	#endregion

	/// <summary>
	/// 释放。
	/// </summary>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary>
	/// 界面构建（原 <c>_628B2C1A</c>）。布局数值与 6.16 完全一致：269×240、标题栏 40 高。
	/// </summary>
	private void InitializeComponent()
	{
		components = new Container();
		panelHeader = new Panel();
		btnMinimize = new Button();
		btnClose = new Button();
		lblTitle = new Label();
		panelMain = new Panel();
		txtAutoRunPreDelay = new TextBox();
		lblAutoRunPreDelay = new Label();
		txtHotkeySleep = new TextBox();
		lblHotkeySleep = new Label();
		lblHotkey = new Label();
		chkPacketAutoRun = new CheckBox();
		panelHeader.SuspendLayout();
		panelMain.SuspendLayout();
		SuspendLayout();

		panelHeader.BackColor = Color.FromArgb(45, 45, 48);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(269, 40);
		panelHeader.TabIndex = 0;
		panelHeader.MouseDown += panelHeader_MouseDown;
		panelHeader.MouseMove += panelHeader_MouseMove;
		panelHeader.MouseUp += panelHeader_MouseUp;

		btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMinimize.BackColor = Color.FromArgb(45, 45, 48);
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
		btnMinimize.FlatStyle = FlatStyle.Flat;
		btnMinimize.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = Color.White;
		btnMinimize.Location = new Point(189, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new Size(40, 40);
		btnMinimize.TabIndex = 2;
		btnMinimize.Text = "_";
		btnMinimize.UseVisualStyleBackColor = false;
		btnMinimize.Click += btnMinimize_Click;

		btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnClose.BackColor = Color.FromArgb(45, 45, 48);
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
		btnClose.FlatStyle = FlatStyle.Flat;
		btnClose.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnClose.ForeColor = Color.White;
		btnClose.Location = new Point(229, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(40, 40);
		btnClose.TabIndex = 1;
		btnClose.Text = "×";
		btnClose.UseVisualStyleBackColor = false;
		btnClose.Click += btnClose_Click;

		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblTitle.ForeColor = Color.White;
		lblTitle.Location = new Point(12, 9);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(101, 22);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "⚡ 快捷面板";

		panelMain.BackColor = Color.FromArgb(37, 37, 38);
		panelMain.Controls.Add(txtAutoRunPreDelay);
		panelMain.Controls.Add(lblAutoRunPreDelay);
		panelMain.Controls.Add(txtHotkeySleep);
		panelMain.Controls.Add(lblHotkeySleep);
		panelMain.Controls.Add(lblHotkey);
		panelMain.Controls.Add(chkPacketAutoRun);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 40);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(20);
		panelMain.Size = new Size(269, 200);
		panelMain.TabIndex = 1;

		txtAutoRunPreDelay.BackColor = Color.FromArgb(50, 50, 50);
		txtAutoRunPreDelay.BorderStyle = BorderStyle.FixedSingle;
		txtAutoRunPreDelay.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtAutoRunPreDelay.ForeColor = Color.White;
		txtAutoRunPreDelay.Location = new Point(144, 60);
		txtAutoRunPreDelay.Name = "txtAutoRunPreDelay";
		txtAutoRunPreDelay.Size = new Size(51, 23);
		txtAutoRunPreDelay.TabIndex = 6;
		txtAutoRunPreDelay.Text = "1000";
		txtAutoRunPreDelay.TextAlign = HorizontalAlignment.Center;
		txtAutoRunPreDelay.TextChanged += txtAutoRunPreDelay_TextChanged;

		lblAutoRunPreDelay.AutoSize = true;
		lblAutoRunPreDelay.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblAutoRunPreDelay.ForeColor = Color.White;
		lblAutoRunPreDelay.Location = new Point(19, 61);
		lblAutoRunPreDelay.Name = "lblAutoRunPreDelay";
		lblAutoRunPreDelay.Size = new Size(117, 20);
		lblAutoRunPreDelay.TabIndex = 5;
		lblAutoRunPreDelay.Text = "顺图前延(毫秒)：";

		txtHotkeySleep.BackColor = Color.FromArgb(50, 50, 50);
		txtHotkeySleep.BorderStyle = BorderStyle.FixedSingle;
		txtHotkeySleep.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtHotkeySleep.ForeColor = Color.White;
		txtHotkeySleep.Location = new Point(144, 104);
		txtHotkeySleep.Name = "txtHotkeySleep";
		txtHotkeySleep.Size = new Size(51, 23);
		txtHotkeySleep.TabIndex = 4;
		txtHotkeySleep.Text = "1000";
		txtHotkeySleep.TextAlign = HorizontalAlignment.Center;
		txtHotkeySleep.TextChanged += txtHotkeySleep_TextChanged;

		lblHotkeySleep.AutoSize = true;
		lblHotkeySleep.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblHotkeySleep.ForeColor = Color.White;
		lblHotkeySleep.Location = new Point(19, 105);
		lblHotkeySleep.Name = "lblHotkeySleep";
		lblHotkeySleep.Size = new Size(117, 20);
		lblHotkeySleep.TabIndex = 3;
		lblHotkeySleep.Text = "顺图后延(毫秒)：";

		lblHotkey.AutoSize = true;
		lblHotkey.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblHotkey.ForeColor = Color.White;
		lblHotkey.Location = new Point(19, 151);
		lblHotkey.Name = "lblHotkey";
		lblHotkey.Size = new Size(225, 20);
		lblHotkey.TabIndex = 2;
		lblHotkey.Text = "顺图热键(不支持组合键)：[未设置]";
		lblHotkey.Click += lblHotkey_Click;
		lblHotkey.MouseEnter += lblHotkey_MouseEnter;
		lblHotkey.MouseLeave += lblHotkey_MouseLeave;

		chkPacketAutoRun.AutoSize = true;
		chkPacketAutoRun.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkPacketAutoRun.ForeColor = Color.White;
		chkPacketAutoRun.Location = new Point(23, 18);
		chkPacketAutoRun.Name = "chkPacketAutoRun";
		chkPacketAutoRun.Size = new Size(84, 24);
		chkPacketAutoRun.TabIndex = 1;
		chkPacketAutoRun.Text = "封包顺图";
		chkPacketAutoRun.UseVisualStyleBackColor = true;
		chkPacketAutoRun.CheckedChanged += chkPacketAutoRun_CheckedChanged;

		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(37, 37, 38);
		base.ClientSize = new Size(269, 240);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "QuickAccessForm";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "快捷面板";
		base.Load += QuickAccessForm_Load;

		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		panelMain.ResumeLayout(performLayout: false);
		panelMain.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
