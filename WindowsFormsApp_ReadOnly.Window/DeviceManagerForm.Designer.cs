using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// DeviceManagerForm 设计器代码
/// </summary>
public partial class DeviceManagerForm
{
	#region 控件字段声明

	/// <summary>
	/// components。
	/// </summary>
	private IContainer components;

	/// <summary>
	/// panel主。
	/// </summary>
	private Panel panelMain;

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
	/// txtIP基址。
	/// </summary>
	private TextBox txtIPAddress;

	/// <summary>
	/// lblIP基址。
	/// </summary>
	private Label lblIPAddress;

	/// <summary>
	/// txt端口。
	/// </summary>
	private TextBox txtPort;

	/// <summary>
	/// lbl端口。
	/// </summary>
	private Label lblPort;

	/// <summary>
	/// txt设备名称。
	/// </summary>
	private TextBox txtDeviceName;

	/// <summary>
	/// lbl设备名称。
	/// </summary>
	private Label lblDeviceName;

	/// <summary>
	/// txt远程画面端口。
	/// </summary>
	private TextBox txtVncPort;

	/// <summary>
	/// lbl远程画面端口。
	/// </summary>
	private Label lblVncPort;

	/// <summary>
	/// btn添加设备。
	/// </summary>
	private Button btnAddDevice;

	/// <summary>
	/// btn保存。
	/// </summary>
	private Button btnSave;

	/// <summary>
	/// btnDelete设备。
	/// </summary>
	private Button btnDeleteDevice;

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

	/// <summary>界面构建（原 <c>A1195C1D</c>）。布局数值与 6.16 完全一致：365×200、标题栏 50 高。</summary>
	private void InitializeComponent()
	{
		components = new Container();
		panelMain = new Panel();
		btnSave = new Button();
		btnAddDevice = new Button();
		btnDeleteDevice = new Button();
		lblDeviceName = new Label();
		txtDeviceName = new TextBox();
		lblVncPort = new Label();
		txtVncPort = new TextBox();
		lblPort = new Label();
		txtPort = new TextBox();
		lblIPAddress = new Label();
		txtIPAddress = new TextBox();
		panelHeader = new Panel();
		btnClose = new Button();
		btnMinimize = new Button();
		lblTitle = new Label();
		panelMain.SuspendLayout();
		panelHeader.SuspendLayout();
		SuspendLayout();

		panelMain.BackColor = Color.FromArgb(28, 28, 32);
		panelMain.Controls.Add(btnSave);
		panelMain.Controls.Add(btnAddDevice);
		panelMain.Controls.Add(btnDeleteDevice);
		panelMain.Controls.Add(lblDeviceName);
		panelMain.Controls.Add(txtDeviceName);
		panelMain.Controls.Add(lblVncPort);
		panelMain.Controls.Add(txtVncPort);
		panelMain.Controls.Add(lblPort);
		panelMain.Controls.Add(txtPort);
		panelMain.Controls.Add(lblIPAddress);
		panelMain.Controls.Add(txtIPAddress);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 50);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(15);
		panelMain.Size = new Size(365, 150);
		panelMain.TabIndex = 0;

		btnSave.BackColor = Color.FromArgb(40, 167, 69);
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 140, 50);
		btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 180, 80);
		btnSave.FlatStyle = FlatStyle.Flat;
		btnSave.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnSave.ForeColor = Color.White;
		btnSave.Location = new Point(267, 93);
		btnSave.Name = "btnSave";
		btnSave.Size = new Size(75, 35);
		btnSave.TabIndex = 9;
		btnSave.Text = "💾 保存";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += btnSave_Click;

		btnAddDevice.BackColor = Color.FromArgb(0, 122, 255);
		btnAddDevice.FlatAppearance.BorderSize = 0;
		btnAddDevice.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 210);
		btnAddDevice.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 255);
		btnAddDevice.FlatStyle = FlatStyle.Flat;
		btnAddDevice.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnAddDevice.ForeColor = Color.White;
		btnAddDevice.Location = new Point(141, 93);
		btnAddDevice.Name = "btnAddDevice";
		btnAddDevice.Size = new Size(75, 35);
		btnAddDevice.TabIndex = 6;
		btnAddDevice.Text = "➕ 添加";
		btnAddDevice.UseVisualStyleBackColor = false;
		btnAddDevice.Click += btnAddDevice_Click;

		btnDeleteDevice.BackColor = Color.FromArgb(220, 53, 69);
		btnDeleteDevice.FlatAppearance.BorderSize = 0;
		btnDeleteDevice.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 40, 55);
		btnDeleteDevice.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 60, 75);
		btnDeleteDevice.FlatStyle = FlatStyle.Flat;
		btnDeleteDevice.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnDeleteDevice.ForeColor = Color.White;
		btnDeleteDevice.Location = new Point(18, 93);
		btnDeleteDevice.Name = "btnDeleteDevice";
		btnDeleteDevice.Size = new Size(75, 35);
		btnDeleteDevice.TabIndex = 7;
		btnDeleteDevice.Text = "🗑️ 删除";
		btnDeleteDevice.UseVisualStyleBackColor = false;
		btnDeleteDevice.Click += btnDeleteDevice_Click;

		lblDeviceName.AutoSize = true;
		lblDeviceName.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblDeviceName.ForeColor = Color.White;
		lblDeviceName.Location = new Point(15, 55);
		lblDeviceName.Name = "lblDeviceName";
		lblDeviceName.Size = new Size(68, 17);
		lblDeviceName.TabIndex = 15;
		lblDeviceName.Text = "设备名称：";

		txtDeviceName.BackColor = Color.FromArgb(40, 40, 45);
		txtDeviceName.BorderStyle = BorderStyle.FixedSingle;
		txtDeviceName.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtDeviceName.ForeColor = Color.White;
		txtDeviceName.Location = new Point(90, 53);
		txtDeviceName.Name = "txtDeviceName";
		txtDeviceName.Size = new Size(100, 23);
		txtDeviceName.TabIndex = 4;

		lblVncPort.AutoSize = true;
		lblVncPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblVncPort.ForeColor = Color.White;
		lblVncPort.Location = new Point(208, 59);
		lblVncPort.Name = "lblVncPort";
		lblVncPort.Size = new Size(70, 17);
		lblVncPort.TabIndex = 17;
		lblVncPort.Text = "VNC端口：";

		txtVncPort.BackColor = Color.FromArgb(40, 40, 45);
		txtVncPort.BorderStyle = BorderStyle.FixedSingle;
		txtVncPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtVncPort.ForeColor = Color.White;
		txtVncPort.Location = new Point(284, 55);
		txtVncPort.Name = "txtVncPort";
		txtVncPort.Size = new Size(60, 23);
		txtVncPort.TabIndex = 5;
		txtVncPort.Text = "5900";

		lblPort.AutoSize = true;
		lblPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblPort.ForeColor = Color.White;
		lblPort.Location = new Point(208, 20);
		lblPort.Name = "lblPort";
		lblPort.Size = new Size(68, 17);
		lblPort.TabIndex = 13;
		lblPort.Text = "通讯端口：";

		txtPort.BackColor = Color.FromArgb(40, 40, 45);
		txtPort.BorderStyle = BorderStyle.FixedSingle;
		txtPort.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtPort.ForeColor = Color.White;
		txtPort.Location = new Point(284, 18);
		txtPort.Name = "txtPort";
		txtPort.Size = new Size(60, 23);
		txtPort.TabIndex = 3;
		txtPort.Text = "28474";

		lblIPAddress.AutoSize = true;
		lblIPAddress.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblIPAddress.ForeColor = Color.White;
		lblIPAddress.Location = new Point(15, 20);
		lblIPAddress.Name = "lblIPAddress";
		lblIPAddress.Size = new Size(55, 17);
		lblIPAddress.TabIndex = 11;
		lblIPAddress.Text = "通讯IP：";

		txtIPAddress.BackColor = Color.FromArgb(40, 40, 45);
		txtIPAddress.BorderStyle = BorderStyle.FixedSingle;
		txtIPAddress.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtIPAddress.ForeColor = Color.White;
		txtIPAddress.Location = new Point(90, 18);
		txtIPAddress.Name = "txtIPAddress";
		txtIPAddress.Size = new Size(100, 23);
		txtIPAddress.TabIndex = 2;

		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(365, 50);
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
		btnClose.Location = new Point(330, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(35, 25);
		btnClose.TabIndex = 4;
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
		btnMinimize.Location = new Point(295, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new Size(35, 25);
		btnMinimize.TabIndex = 3;
		btnMinimize.Text = "─";
		btnMinimize.UseVisualStyleBackColor = false;
		btnMinimize.Click += btnMinimize_Click;

		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblTitle.ForeColor = Color.White;
		lblTitle.Location = new Point(15, 15);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(89, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "⚙️ 设备管理";

		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(365, 200);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "DeviceManagerForm";
		base.StartPosition = FormStartPosition.CenterParent;
		Text = "设备管理";
		base.Load += DeviceManagerForm_Load;

		panelMain.ResumeLayout(performLayout: false);
		panelMain.PerformLayout();
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
