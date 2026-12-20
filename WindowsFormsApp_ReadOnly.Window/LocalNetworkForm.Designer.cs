using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// LocalNetworkForm 设计器代码
/// </summary>
public partial class LocalNetworkForm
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
	/// panel右。
	/// </summary>
	private Panel panelRight;

	/// <summary>
	/// panel左。
	/// </summary>
	private Panel panelLeft;

	/// <summary>
	/// lbl设备标题。
	/// </summary>
	private Label lblDeviceTitle;

	/// <summary>
	/// listView设备s。
	/// </summary>
	private ListView listViewDevices;

	/// <summary>
	/// column设备名称。
	/// </summary>
	private ColumnHeader columnDeviceName;

	/// <summary>
	/// column主机。
	/// </summary>
	private ColumnHeader columnHost;

	/// <summary>
	/// column端口。
	/// </summary>
	private ColumnHeader columnPort;

	/// <summary>
	/// column远程画面端口。
	/// </summary>
	private ColumnHeader columnVncPort;

	/// <summary>
	/// btnManage设备s。
	/// </summary>
	private Button btnManageDevices;

	/// <summary>
	/// btn连接。
	/// </summary>
	private Button btnConnect;

	/// <summary>
	/// lbl日志标题。
	/// </summary>
	private Label lblLogTitle;

	/// <summary>
	/// txt日志输出。
	/// </summary>
	private RichTextBox txtLogOutput;

	/// <summary>
	/// rdo远程画面。
	/// </summary>
	private RadioButton rdoVnc;

	/// <summary>
	/// rdo硬件。
	/// </summary>
	private RadioButton rdoHardware;

	/// <summary>
	/// lbl进程号。
	/// </summary>
	private Label lblPid;

	/// <summary>
	/// txt进程号。
	/// </summary>
	private TextBox txtPid;

	/// <summary>
	/// lblVid。
	/// </summary>
	private Label lblVid;

	/// <summary>
	/// txtVid。
	/// </summary>
	private TextBox txtVid;

	/// <summary>
	/// lbl框端口。
	/// </summary>
	private Label lblBoxPort;

	/// <summary>
	/// txt框端口。
	/// </summary>
	private TextBox txtBoxPort;

	/// <summary>
	/// cmbResolution。
	/// </summary>
	private ComboBox cmbResolution;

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
		btnMinimize = new Button();
		lblTitle = new Label();
		panelMain = new Panel();
		panelRight = new Panel();
		cmbResolution = new ComboBox();
		txtBoxPort = new TextBox();
		lblBoxPort = new Label();
		txtVid = new TextBox();
		lblVid = new Label();
		txtPid = new TextBox();
		lblPid = new Label();
		rdoHardware = new RadioButton();
		rdoVnc = new RadioButton();
		lblLogTitle = new Label();
		txtLogOutput = new RichTextBox();
		panelLeft = new Panel();
		btnConnect = new Button();
		btnManageDevices = new Button();
		lblDeviceTitle = new Label();
		listViewDevices = new ListView();
		columnDeviceName = new ColumnHeader();
		columnHost = new ColumnHeader();
		columnPort = new ColumnHeader();
		columnVncPort = new ColumnHeader();
		panelHeader.SuspendLayout();
		panelMain.SuspendLayout();
		panelRight.SuspendLayout();
		panelLeft.SuspendLayout();
		SuspendLayout();
		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(750, 50);
		panelHeader.TabIndex = 0;
		panelHeader.MouseDown += panelHeader_MouseDown;
		panelHeader.MouseMove += panelHeader_MouseMove;
		panelHeader.MouseUp += panelHeader_MouseUp;
		btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnClose.BackColor = Color.Transparent;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
		btnClose.FlatStyle = FlatStyle.Flat;
		btnClose.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnClose.ForeColor = Color.White;
		btnClose.Location = new Point(715, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(35, 25);
		btnClose.TabIndex = 2;
		btnClose.Text = "×";
		btnClose.UseVisualStyleBackColor = false;
		btnClose.Click += btnClose_Click;
		btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMinimize.BackColor = Color.Transparent;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 65);
		btnMinimize.FlatStyle = FlatStyle.Flat;
		btnMinimize.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = Color.White;
		btnMinimize.Location = new Point(677, 0);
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
		lblTitle.Size = new Size(103, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "🌐 局域网连接";
		panelMain.BackColor = Color.FromArgb(28, 28, 32);
		panelMain.Controls.Add(panelRight);
		panelMain.Controls.Add(panelLeft);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 50);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(15);
		panelMain.Size = new Size(750, 330);
		panelMain.TabIndex = 1;
		panelRight.Controls.Add(cmbResolution);
		panelRight.Controls.Add(txtBoxPort);
		panelRight.Controls.Add(lblBoxPort);
		panelRight.Controls.Add(txtVid);
		panelRight.Controls.Add(lblVid);
		panelRight.Controls.Add(txtPid);
		panelRight.Controls.Add(lblPid);
		panelRight.Controls.Add(rdoHardware);
		panelRight.Controls.Add(rdoVnc);
		panelRight.Controls.Add(lblLogTitle);
		panelRight.Controls.Add(txtLogOutput);
		panelRight.Dock = DockStyle.Fill;
		panelRight.Location = new Point(439, 15);
		panelRight.Name = "panelRight";
		panelRight.Size = new Size(296, 300);
		panelRight.TabIndex = 1;
		cmbResolution.BackColor = Color.FromArgb(40, 40, 44);
		cmbResolution.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbResolution.FlatStyle = FlatStyle.Flat;
		cmbResolution.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbResolution.ForeColor = Color.White;
		cmbResolution.FormattingEnabled = true;
		cmbResolution.Items.AddRange(new object[12]
		{
			"1920*1080", "1680*1050", "1600*1200", "1440*900", "1400*1050", "1366*768", "1280*1024", "1280*960", "1280*800", "1280*768",
			"1280*720", "1152*864"
		});
		cmbResolution.Location = new Point(203, 261);
		cmbResolution.Name = "cmbResolution";
		cmbResolution.Size = new Size(80, 25);
		cmbResolution.TabIndex = 44;
		txtBoxPort.BackColor = Color.FromArgb(40, 40, 44);
		txtBoxPort.BorderStyle = BorderStyle.FixedSingle;
		txtBoxPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtBoxPort.ForeColor = Color.White;
		txtBoxPort.Location = new Point(135, 262);
		txtBoxPort.Name = "txtBoxPort";
		txtBoxPort.Size = new Size(53, 23);
		txtBoxPort.TabIndex = 43;
		txtBoxPort.Text = "0";
		txtBoxPort.TextAlign = HorizontalAlignment.Center;
		lblBoxPort.AutoSize = true;
		lblBoxPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblBoxPort.ForeColor = Color.White;
		lblBoxPort.Location = new Point(104, 265);
		lblBoxPort.Name = "lblBoxPort";
		lblBoxPort.Size = new Size(32, 17);
		lblBoxPort.TabIndex = 42;
		lblBoxPort.Text = "端口";
		txtVid.BackColor = Color.FromArgb(40, 40, 44);
		txtVid.BorderStyle = BorderStyle.FixedSingle;
		txtVid.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtVid.ForeColor = Color.White;
		txtVid.Location = new Point(230, 219);
		txtVid.Name = "txtVid";
		txtVid.Size = new Size(53, 23);
		txtVid.TabIndex = 41;
		txtVid.Text = "1";
		txtVid.TextAlign = HorizontalAlignment.Center;
		lblVid.AutoSize = true;
		lblVid.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblVid.ForeColor = Color.White;
		lblVid.Location = new Point(199, 222);
		lblVid.Name = "lblVid";
		lblVid.Size = new Size(29, 17);
		lblVid.TabIndex = 40;
		lblVid.Text = "VID";
		txtPid.BackColor = Color.FromArgb(40, 40, 44);
		txtPid.BorderStyle = BorderStyle.FixedSingle;
		txtPid.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtPid.ForeColor = Color.White;
		txtPid.Location = new Point(135, 218);
		txtPid.Name = "txtPid";
		txtPid.Size = new Size(53, 23);
		txtPid.TabIndex = 39;
		txtPid.Text = "1";
		txtPid.TextAlign = HorizontalAlignment.Center;
		lblPid.AutoSize = true;
		lblPid.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblPid.ForeColor = Color.White;
		lblPid.Location = new Point(104, 221);
		lblPid.Name = "lblPid";
		lblPid.Size = new Size(28, 17);
		lblPid.TabIndex = 38;
		lblPid.Text = "PID";
		rdoHardware.AutoSize = true;
		rdoHardware.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoHardware.ForeColor = Color.White;
		rdoHardware.Location = new Point(11, 264);
		rdoHardware.Name = "rdoHardware";
		rdoHardware.Size = new Size(74, 21);
		rdoHardware.TabIndex = 37;
		rdoHardware.TabStop = true;
		rdoHardware.Text = "硬件键鼠";
		rdoHardware.UseVisualStyleBackColor = true;
		rdoHardware.CheckedChanged += rdoHardware_CheckedChanged;
		rdoVnc.AutoSize = true;
		rdoVnc.Checked = true;
		rdoVnc.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoVnc.ForeColor = Color.White;
		rdoVnc.Location = new Point(11, 220);
		rdoVnc.Name = "rdoVnc";
		rdoVnc.Size = new Size(76, 21);
		rdoVnc.TabIndex = 36;
		rdoVnc.TabStop = true;
		rdoVnc.Text = "VNC键鼠";
		rdoVnc.UseVisualStyleBackColor = true;
		lblLogTitle.AutoSize = true;
		lblLogTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblLogTitle.ForeColor = Color.White;
		lblLogTitle.Location = new Point(5, 5);
		lblLogTitle.Name = "lblLogTitle";
		lblLogTitle.Size = new Size(75, 17);
		lblLogTitle.TabIndex = 1;
		lblLogTitle.Text = "📋 操作日志";
		txtLogOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		txtLogOutput.BackColor = Color.FromArgb(25, 25, 28);
		txtLogOutput.BorderStyle = BorderStyle.None;
		txtLogOutput.Font = new Font("Consolas", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtLogOutput.ForeColor = Color.White;
		txtLogOutput.Location = new Point(5, 25);
		txtLogOutput.Name = "txtLogOutput";
		txtLogOutput.ReadOnly = true;
		txtLogOutput.ScrollBars = RichTextBoxScrollBars.Vertical;
		txtLogOutput.Size = new Size(286, 175);
		txtLogOutput.TabIndex = 0;
		txtLogOutput.Text = "";
		panelLeft.Controls.Add(btnConnect);
		panelLeft.Controls.Add(btnManageDevices);
		panelLeft.Controls.Add(lblDeviceTitle);
		panelLeft.Controls.Add(listViewDevices);
		panelLeft.Dock = DockStyle.Left;
		panelLeft.Location = new Point(15, 15);
		panelLeft.Name = "panelLeft";
		panelLeft.Size = new Size(424, 300);
		panelLeft.TabIndex = 0;
		btnConnect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		btnConnect.BackColor = Color.FromArgb(0, 122, 255);
		btnConnect.Enabled = false;
		btnConnect.FlatAppearance.BorderSize = 0;
		btnConnect.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 210);
		btnConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 255);
		btnConnect.FlatStyle = FlatStyle.Flat;
		btnConnect.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnConnect.ForeColor = Color.White;
		btnConnect.Location = new Point(320, 255);
		btnConnect.Name = "btnConnect";
		btnConnect.Size = new Size(80, 35);
		btnConnect.TabIndex = 8;
		btnConnect.Text = "🔗 连接";
		btnConnect.UseVisualStyleBackColor = false;
		btnConnect.Click += btnConnect_Click;
		btnManageDevices.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		btnManageDevices.BackColor = Color.FromArgb(60, 60, 65);
		btnManageDevices.FlatAppearance.BorderSize = 0;
		btnManageDevices.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 45);
		btnManageDevices.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 85);
		btnManageDevices.FlatStyle = FlatStyle.Flat;
		btnManageDevices.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnManageDevices.ForeColor = Color.White;
		btnManageDevices.Location = new Point(15, 255);
		btnManageDevices.Name = "btnManageDevices";
		btnManageDevices.Size = new Size(100, 35);
		btnManageDevices.TabIndex = 6;
		btnManageDevices.Text = "⚙️ 管理设备";
		btnManageDevices.UseVisualStyleBackColor = false;
		btnManageDevices.Click += btnManageDevices_Click;
		lblDeviceTitle.AutoSize = true;
		lblDeviceTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblDeviceTitle.ForeColor = Color.White;
		lblDeviceTitle.Location = new Point(15, 5);
		lblDeviceTitle.Name = "lblDeviceTitle";
		lblDeviceTitle.Size = new Size(109, 17);
		lblDeviceTitle.TabIndex = 1;
		lblDeviceTitle.Text = "🖥局域网网络设备";
		listViewDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		listViewDevices.BackColor = Color.FromArgb(40, 40, 44);
		listViewDevices.BorderStyle = BorderStyle.None;
		listViewDevices.Columns.AddRange(new ColumnHeader[4] { columnDeviceName, columnHost, columnPort, columnVncPort });
		listViewDevices.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		listViewDevices.ForeColor = Color.White;
		listViewDevices.FullRowSelect = true;
		listViewDevices.GridLines = true;
		listViewDevices.HideSelection = false;
		listViewDevices.Location = new Point(15, 25);
		listViewDevices.MultiSelect = false;
		listViewDevices.Name = "listViewDevices";
		listViewDevices.Size = new Size(385, 195);
		listViewDevices.TabIndex = 0;
		listViewDevices.UseCompatibleStateImageBehavior = false;
		listViewDevices.View = View.Details;
		listViewDevices.SelectedIndexChanged += listViewDevices_SelectedIndexChanged;
		listViewDevices.DoubleClick += listViewDevices_DoubleClick;
		columnDeviceName.Text = "设备名称";
		columnDeviceName.Width = 120;
		columnHost.Text = "通讯IP";
		columnHost.TextAlign = HorizontalAlignment.Center;
		columnHost.Width = 100;
		columnPort.Text = "通讯端口";
		columnPort.TextAlign = HorizontalAlignment.Center;
		columnPort.Width = 80;
		columnVncPort.Text = "VNC端口";
		columnVncPort.TextAlign = HorizontalAlignment.Center;
		columnVncPort.Width = 80;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(750, 380);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "LocalNetworkForm";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "局域网连接";
		base.Load += LocalNetworkForm_Load;
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		panelMain.ResumeLayout(performLayout: false);
		panelRight.ResumeLayout(performLayout: false);
		panelRight.PerformLayout();
		panelLeft.ResumeLayout(performLayout: false);
		panelLeft.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
