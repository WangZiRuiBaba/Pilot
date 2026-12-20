using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// HyperVForm 设计器代码
/// </summary>
public partial class HyperVForm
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
	/// listViewVMs。
	/// </summary>
	private ListView listViewVMs;

	/// <summary>
	/// column虚拟机名称。
	/// </summary>
	private ColumnHeader columnVmName;

	/// <summary>
	/// column状态。
	/// </summary>
	private ColumnHeader columnState;

	/// <summary>
	/// column序号。
	/// </summary>
	private ColumnHeader columnIndex;

	/// <summary>
	/// lblVM标题。
	/// </summary>
	private Label lblVMTitle;

	/// <summary>
	/// btn刷新。
	/// </summary>
	private Button btnRefresh;

	/// <summary>
	/// txt日志输出。
	/// </summary>
	private RichTextBox txtLogOutput;

	/// <summary>
	/// lbl日志标题。
	/// </summary>
	private Label lblLogTitle;

	/// <summary>
	/// btn连接。
	/// </summary>
	private Button btnConnect;

	/// <summary>
	/// cmbCompatibility。
	/// </summary>
	private ComboBox cmbCompatibility;

	/// <summary>
	/// lblCompatibility。
	/// </summary>
	private Label lblCompatibility;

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
		listViewVMs = new ListView();
		columnVmName = new ColumnHeader();
		columnState = new ColumnHeader();
		columnIndex = new ColumnHeader();
		lblVMTitle = new Label();
		btnRefresh = new Button();
		cmbCompatibility = new ComboBox();
		lblCompatibility = new Label();
		btnConnect = new Button();
		lblLogTitle = new Label();
		txtLogOutput = new RichTextBox();
		panelHeader.SuspendLayout();
		panelMain.SuspendLayout();
		SuspendLayout();
		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(400, 50);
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
		btnClose.Location = new Point(365, 0);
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
		btnMinimize.Location = new Point(327, 0);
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
		lblTitle.Size = new Size(123, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "🖥️ Hyper-V连接";
		panelMain.BackColor = Color.FromArgb(28, 28, 32);
		panelMain.Controls.Add(listViewVMs);
		panelMain.Controls.Add(lblVMTitle);
		panelMain.Controls.Add(btnRefresh);
		panelMain.Controls.Add(cmbCompatibility);
		panelMain.Controls.Add(lblCompatibility);
		panelMain.Controls.Add(btnConnect);
		panelMain.Controls.Add(lblLogTitle);
		panelMain.Controls.Add(txtLogOutput);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 50);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(15);
		panelMain.Size = new Size(400, 350);
		panelMain.TabIndex = 1;
		listViewVMs.BackColor = Color.FromArgb(25, 25, 28);
		listViewVMs.BorderStyle = BorderStyle.None;
		listViewVMs.Columns.AddRange(new ColumnHeader[3] { columnVmName, columnState, columnIndex });
		listViewVMs.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		listViewVMs.ForeColor = Color.White;
		listViewVMs.FullRowSelect = true;
		listViewVMs.GridLines = true;
		listViewVMs.HideSelection = false;
		listViewVMs.Location = new Point(15, 25);
		listViewVMs.MultiSelect = false;
		listViewVMs.Name = "listViewVMs";
		listViewVMs.Size = new Size(365, 120);
		listViewVMs.TabIndex = 8;
		listViewVMs.UseCompatibleStateImageBehavior = false;
		listViewVMs.View = View.Details;
		listViewVMs.SelectedIndexChanged += listViewVMs_SelectedIndexChanged;
		listViewVMs.DoubleClick += listViewVMs_DoubleClick;
		columnVmName.Text = "虚拟机名称";
		columnVmName.Width = 120;
		columnState.Text = "状态";
		columnState.TextAlign = HorizontalAlignment.Center;
		columnState.Width = 70;
		columnIndex.Text = "序号";
		columnIndex.TextAlign = HorizontalAlignment.Center;
		lblVMTitle.AutoSize = true;
		lblVMTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblVMTitle.ForeColor = Color.White;
		lblVMTitle.Location = new Point(15, 5);
		lblVMTitle.Name = "lblVMTitle";
		lblVMTitle.Size = new Size(140, 17);
		lblVMTitle.TabIndex = 10;
		lblVMTitle.Text = "🖥️ Hyper-V虚拟机列表";
		btnRefresh.BackColor = Color.FromArgb(60, 60, 65);
		btnRefresh.FlatAppearance.BorderSize = 0;
		btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 40, 45);
		btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 80, 85);
		btnRefresh.FlatStyle = FlatStyle.Flat;
		btnRefresh.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnRefresh.ForeColor = Color.White;
		btnRefresh.Location = new Point(200, 268);
		btnRefresh.Name = "btnRefresh";
		btnRefresh.Size = new Size(80, 35);
		btnRefresh.TabIndex = 11;
		btnRefresh.Text = "🔄 刷新";
		btnRefresh.UseVisualStyleBackColor = false;
		btnRefresh.Click += btnRefresh_Click;
		cmbCompatibility.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		cmbCompatibility.BackColor = Color.FromArgb(40, 40, 44);
		cmbCompatibility.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbCompatibility.FlatStyle = FlatStyle.Flat;
		cmbCompatibility.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbCompatibility.ForeColor = Color.White;
		cmbCompatibility.FormattingEnabled = true;
		cmbCompatibility.Items.AddRange(new object[2] { "兼容", "极致" });
		cmbCompatibility.Location = new Point(100, 275);
		cmbCompatibility.Name = "cmbCompatibility";
		cmbCompatibility.Size = new Size(80, 25);
		cmbCompatibility.TabIndex = 5;
		lblCompatibility.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		lblCompatibility.AutoSize = true;
		lblCompatibility.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblCompatibility.ForeColor = Color.White;
		lblCompatibility.Location = new Point(20, 278);
		lblCompatibility.Name = "lblCompatibility";
		lblCompatibility.Size = new Size(68, 17);
		lblCompatibility.TabIndex = 4;
		lblCompatibility.Text = "选择兼容：";
		btnConnect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		btnConnect.BackColor = Color.FromArgb(0, 122, 255);
		btnConnect.FlatAppearance.BorderSize = 0;
		btnConnect.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 210);
		btnConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 255);
		btnConnect.FlatStyle = FlatStyle.Flat;
		btnConnect.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnConnect.ForeColor = Color.White;
		btnConnect.Location = new Point(290, 268);
		btnConnect.Name = "btnConnect";
		btnConnect.Size = new Size(90, 35);
		btnConnect.TabIndex = 3;
		btnConnect.Text = "🔗 连接";
		btnConnect.UseVisualStyleBackColor = false;
		btnConnect.Click += btnConnect_Click;
		lblLogTitle.AutoSize = true;
		lblLogTitle.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblLogTitle.ForeColor = Color.White;
		lblLogTitle.Location = new Point(15, 155);
		lblLogTitle.Name = "lblLogTitle";
		lblLogTitle.Size = new Size(75, 17);
		lblLogTitle.TabIndex = 1;
		lblLogTitle.Text = "📋 操作日志";
		txtLogOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		txtLogOutput.BackColor = Color.FromArgb(25, 25, 28);
		txtLogOutput.BorderStyle = BorderStyle.None;
		txtLogOutput.Font = new Font("Consolas", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtLogOutput.ForeColor = Color.White;
		txtLogOutput.Location = new Point(15, 175);
		txtLogOutput.Name = "txtLogOutput";
		txtLogOutput.ReadOnly = true;
		txtLogOutput.ScrollBars = RichTextBoxScrollBars.Vertical;
		txtLogOutput.Size = new Size(365, 90);
		txtLogOutput.TabIndex = 0;
		txtLogOutput.Text = ">>> Hyper-V连接界面已启动...\n>>> 点击连接按钮开始连接...\n";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(28, 28, 32);
		base.ClientSize = new Size(400, 400);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Name = "HyperVForm";
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Load += HyperVForm_Load;
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		panelMain.ResumeLayout(performLayout: false);
		panelMain.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
