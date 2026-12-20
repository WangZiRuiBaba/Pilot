using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// MonitorForm 设计器代码
/// </summary>
public partial class MonitorForm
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
	/// btn关闭。
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// btn最小imize。
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// lbl标题。
	/// </summary>
	private Label lblTitle;

	/// <summary>
	/// panel主。
	/// </summary>
	private Panel panelMain;

	/// <summary>
	/// picture框监控。
	/// </summary>
	private PictureBox pictureBoxMonitor;

	/// <summary>
	/// lblResizeGrip。
	/// </summary>
	private Label lblResizeGrip;

	/// <summary>
	/// track栏Quality。
	/// </summary>
	private TrackBar trackBarQuality;

	/// <summary>
	/// lblQuality。
	/// </summary>
	private Label lblQuality;

	/// <summary>
	/// track栏Delay。
	/// </summary>
	private TrackBar trackBarDelay;

	/// <summary>
	/// lblDelay。
	/// </summary>
	private Label lblDelay;

	/// <summary>
	/// chkFollow窗口。
	/// </summary>
	private CheckBox chkFollowWindow;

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
	/// 初始化ializeComponent。
	/// </summary>
	private void InitializeComponent()
	{
		components = new Container();
		panelHeader = new Panel();
		btnClose = new Button();
		trackBarQuality = new TrackBar();
		lblQuality = new Label();
		trackBarDelay = new TrackBar();
		lblDelay = new Label();
		chkFollowWindow = new CheckBox();
		btnMinimize = new Button();
		lblTitle = new Label();
		panelMain = new Panel();
		pictureBoxMonitor = new PictureBox();
		lblResizeGrip = new Label();
		panelHeader.SuspendLayout();
		((ISupportInitialize)trackBarQuality).BeginInit();
		((ISupportInitialize)trackBarDelay).BeginInit();
		panelMain.SuspendLayout();
		((ISupportInitialize)pictureBoxMonitor).BeginInit();
		SuspendLayout();
		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(trackBarQuality);
		panelHeader.Controls.Add(lblQuality);
		panelHeader.Controls.Add(trackBarDelay);
		panelHeader.Controls.Add(lblDelay);
		panelHeader.Controls.Add(chkFollowWindow);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(824, 50);
		panelHeader.TabIndex = 0;
		panelHeader.MouseDown += panelHeader_MouseDown;
		panelHeader.MouseMove += panelHeader_MouseMove;
		panelHeader.MouseUp += panelHeader_MouseUp;
		btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnClose.BackColor = Color.Transparent;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 15, 30);
		btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
		btnClose.FlatStyle = FlatStyle.Flat;
		btnClose.Font = new Font("Segoe UI Symbol", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
		btnClose.ForeColor = Color.White;
		btnClose.Location = new Point(786, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(35, 25);
		btnClose.TabIndex = 2;
		btnClose.Text = "×";
		btnClose.UseVisualStyleBackColor = false;
		btnClose.Click += btnClose_Click;
		trackBarQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		trackBarQuality.AutoSize = false;
		trackBarQuality.Location = new Point(655, 10);
		trackBarQuality.Maximum = 2;
		trackBarQuality.Name = "trackBarQuality";
		trackBarQuality.Size = new Size(76, 30);
		trackBarQuality.TabIndex = 4;
		trackBarQuality.ValueChanged += trackBarQuality_ValueChanged;
		lblQuality.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		lblQuality.AutoSize = true;
		lblQuality.Font = new Font("Microsoft YaHei UI", 9f);
		lblQuality.ForeColor = Color.White;
		lblQuality.Location = new Point(591, 15);
		lblQuality.Name = "lblQuality";
		lblQuality.Size = new Size(56, 17);
		lblQuality.TabIndex = 3;
		lblQuality.Text = "清晰度：";
		lblQuality.MouseDown += panelHeader_MouseDown;
		lblQuality.MouseMove += panelHeader_MouseMove;
		lblQuality.MouseUp += panelHeader_MouseUp;
		trackBarDelay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		trackBarDelay.AutoSize = false;
		trackBarDelay.Location = new Point(500, 10);
		trackBarDelay.Maximum = 100;
		trackBarDelay.Name = "trackBarDelay";
		trackBarDelay.Size = new Size(76, 30);
		trackBarDelay.TabIndex = 6;
		trackBarDelay.ValueChanged += trackBarDelay_ValueChanged;
		lblDelay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		lblDelay.AutoSize = true;
		lblDelay.Font = new Font("Microsoft YaHei UI", 9f);
		lblDelay.ForeColor = Color.White;
		lblDelay.Location = new Point(416, 15);
		lblDelay.Name = "lblDelay";
		lblDelay.Size = new Size(87, 17);
		lblDelay.TabIndex = 5;
		lblDelay.Text = "流畅度：20ms";
		lblDelay.MouseDown += panelHeader_MouseDown;
		lblDelay.MouseMove += panelHeader_MouseMove;
		lblDelay.MouseUp += panelHeader_MouseUp;
		chkFollowWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		chkFollowWindow.AutoSize = true;
		chkFollowWindow.Font = new Font("Microsoft YaHei UI", 9f);
		chkFollowWindow.ForeColor = Color.White;
		chkFollowWindow.Location = new Point(320, 14);
		chkFollowWindow.Name = "chkFollowWindow";
		chkFollowWindow.Size = new Size(75, 21);
		chkFollowWindow.TabIndex = 7;
		chkFollowWindow.Text = "窗口跟随";
		chkFollowWindow.UseVisualStyleBackColor = true;
		chkFollowWindow.CheckedChanged += chkFollowWindow_CheckedChanged;
		btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMinimize.BackColor = Color.Transparent;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 50);
		btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 75);
		btnMinimize.FlatStyle = FlatStyle.Flat;
		btnMinimize.Font = new Font("Segoe UI Symbol", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = Color.White;
		btnMinimize.Location = new Point(748, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new Size(35, 25);
		btnMinimize.TabIndex = 1;
		btnMinimize.Text = "─";
		btnMinimize.UseVisualStyleBackColor = false;
		btnMinimize.Click += btnMinimize_Click;
		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblTitle.ForeColor = Color.White;
		lblTitle.Location = new Point(15, 15);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(59, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "📹 监控";
		lblTitle.MouseDown += panelHeader_MouseDown;
		lblTitle.MouseMove += panelHeader_MouseMove;
		lblTitle.MouseUp += panelHeader_MouseUp;
		panelMain.BackColor = Color.FromArgb(32, 32, 36);
		panelMain.Controls.Add(pictureBoxMonitor);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 50);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(12);
		panelMain.Size = new Size(824, 474);
		panelMain.TabIndex = 1;
		pictureBoxMonitor.BackColor = Color.FromArgb(25, 25, 28);
		pictureBoxMonitor.Dock = DockStyle.Fill;
		pictureBoxMonitor.Location = new Point(12, 12);
		pictureBoxMonitor.Name = "pictureBoxMonitor";
		pictureBoxMonitor.Size = new Size(800, 450);
		pictureBoxMonitor.SizeMode = PictureBoxSizeMode.Zoom;
		pictureBoxMonitor.TabIndex = 0;
		pictureBoxMonitor.TabStop = false;
		lblResizeGrip.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		lblResizeGrip.BackColor = Color.Transparent;
		lblResizeGrip.Cursor = Cursors.SizeNWSE;
		lblResizeGrip.Font = new Font("Segoe MDL2 Assets", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
		lblResizeGrip.ForeColor = Color.FromArgb(120, 120, 120);
		lblResizeGrip.Location = new Point(804, 504);
		lblResizeGrip.Name = "lblResizeGrip";
		lblResizeGrip.Size = new Size(20, 20);
		lblResizeGrip.TabIndex = 2;
		lblResizeGrip.Text = "\ue73f";
		lblResizeGrip.TextAlign = ContentAlignment.MiddleCenter;
		lblResizeGrip.MouseDown += lblResizeGrip_MouseDown;
		lblResizeGrip.MouseMove += lblResizeGrip_MouseMove;
		lblResizeGrip.MouseUp += lblResizeGrip_MouseUp;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(32, 32, 36);
		base.ClientSize = new Size(824, 524);
		base.Controls.Add(lblResizeGrip);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "MonitorForm";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "监控";
		base.Load += MonitorForm_Load;
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		((ISupportInitialize)trackBarQuality).EndInit();
		((ISupportInitialize)trackBarDelay).EndInit();
		panelMain.ResumeLayout(performLayout: false);
		((ISupportInitialize)pictureBoxMonitor).EndInit();
		ResumeLayout(performLayout: false);
	}
}
