using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// VirtualMachineForm 设计器代码
/// </summary>
partial class VirtualMachineForm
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
	/// 右侧面板
	/// </summary>
	private Panel panelRight;

	/// <summary>
	/// 日志输出文本框
	/// </summary>
	private RichTextBox txtLogOutput;

	/// <summary>
	/// 左侧面板
	/// </summary>
	private Panel panelLeft;

	/// <summary>
	/// 虚拟机列表视图
	/// </summary>
	private ListView listViewVMs;

	/// <summary>
	/// 虚拟机名称列
	/// </summary>
	private ColumnHeader columnName;

	/// <summary>
	/// 状态列
	/// </summary>
	private ColumnHeader columnStatus;

	/// <summary>
	/// 端口列
	/// </summary>
	private ColumnHeader columnPort;

	/// <summary>
	/// 进程ID列
	/// </summary>
	private ColumnHeader columnPID;

	/// <summary>
	/// 命名文件列
	/// </summary>
	private ColumnHeader columnNamedFile;

	/// <summary>
	/// 虚拟机标题标签
	/// </summary>
	private Label lblVMTitle;

	/// <summary>
	/// 刷新按钮
	/// </summary>
	private Button btnRefresh;

	/// <summary>
	/// 连接按钮
	/// </summary>
	private Button btnConnect;

	/// <summary>
	/// 兼容性模式下拉框
	/// </summary>
	private ComboBox cmbCompatibility;

	/// <summary>
	/// 兼容性标签
	/// </summary>
	private Label lblCompatibility;

	/// <summary>
	/// 日志标题标签
	/// </summary>
	private Label lblLogTitle;

	/// <summary>
	/// Box 连接方式单选按钮
	/// </summary>
	private RadioButton rdoBox;

	/// <summary>
	/// VNC 连接方式单选按钮
	/// </summary>
	private RadioButton rdoVnc;

	/// <summary>
	/// 端口输入框
	/// </summary>
	private TextBox txtPort;

	/// <summary>
	/// 端口标签
	/// </summary>
	private Label label2;

	/// <summary>
	/// VID 输入框
	/// </summary>
	private TextBox txtVid;

	/// <summary>
	/// VID 标签
	/// </summary>
	private Label label1;

	/// <summary>
	/// PID 输入框
	/// </summary>
	private TextBox txtPid;

	/// <summary>
	/// 特殊计数标签
	/// </summary>
	private Label lblSpecialCount;

	/// <summary>
	/// 分辨率下拉框
	/// </summary>
	private ComboBox cmbResolution;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsFormsApp_ReadOnly.Window.VirtualMachineForm));
		this.panelHeader = new System.Windows.Forms.Panel();
		this.btnClose = new System.Windows.Forms.Button();
		this.btnMinimize = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
		this.panelMain = new System.Windows.Forms.Panel();
		this.panelRight = new System.Windows.Forms.Panel();
		this.cmbResolution = new System.Windows.Forms.ComboBox();
		this.txtPort = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.txtVid = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.txtPid = new System.Windows.Forms.TextBox();
		this.lblSpecialCount = new System.Windows.Forms.Label();
		this.rdoBox = new System.Windows.Forms.RadioButton();
		this.rdoVnc = new System.Windows.Forms.RadioButton();
		this.lblLogTitle = new System.Windows.Forms.Label();
		this.txtLogOutput = new System.Windows.Forms.RichTextBox();
		this.panelLeft = new System.Windows.Forms.Panel();
		this.btnConnect = new System.Windows.Forms.Button();
		this.cmbCompatibility = new System.Windows.Forms.ComboBox();
		this.lblCompatibility = new System.Windows.Forms.Label();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.lblVMTitle = new System.Windows.Forms.Label();
		this.listViewVMs = new System.Windows.Forms.ListView();
		this.columnName = new System.Windows.Forms.ColumnHeader();
		this.columnStatus = new System.Windows.Forms.ColumnHeader();
		this.columnPort = new System.Windows.Forms.ColumnHeader();
		this.columnPID = new System.Windows.Forms.ColumnHeader();
		this.columnNamedFile = new System.Windows.Forms.ColumnHeader();
		this.panelHeader.SuspendLayout();
		this.panelMain.SuspendLayout();
		this.panelRight.SuspendLayout();
		this.panelLeft.SuspendLayout();
		base.SuspendLayout();
		this.panelHeader.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		this.panelHeader.Controls.Add(this.btnClose);
		this.panelHeader.Controls.Add(this.btnMinimize);
		this.panelHeader.Controls.Add(this.lblTitle);
		this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
		this.panelHeader.Location = new System.Drawing.Point(0, 0);
		this.panelHeader.Name = "panelHeader";
		this.panelHeader.Size = new System.Drawing.Size(750, 50);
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
		this.btnClose.Location = new System.Drawing.Point(715, 0);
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
		this.btnMinimize.Location = new System.Drawing.Point(677, 0);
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
		this.lblTitle.Size = new System.Drawing.Size(89, 19);
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "🖥️ 选择窗口";
		this.panelMain.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
		this.panelMain.Controls.Add(this.panelRight);
		this.panelMain.Controls.Add(this.panelLeft);
		this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelMain.Location = new System.Drawing.Point(0, 50);
		this.panelMain.Name = "panelMain";
		this.panelMain.Padding = new System.Windows.Forms.Padding(15);
		this.panelMain.Size = new System.Drawing.Size(750, 330);
		this.panelMain.TabIndex = 1;
		this.panelRight.Controls.Add(this.cmbResolution);
		this.panelRight.Controls.Add(this.txtPort);
		this.panelRight.Controls.Add(this.label2);
		this.panelRight.Controls.Add(this.txtVid);
		this.panelRight.Controls.Add(this.label1);
		this.panelRight.Controls.Add(this.txtPid);
		this.panelRight.Controls.Add(this.lblSpecialCount);
		this.panelRight.Controls.Add(this.rdoBox);
		this.panelRight.Controls.Add(this.rdoVnc);
		this.panelRight.Controls.Add(this.lblLogTitle);
		this.panelRight.Controls.Add(this.txtLogOutput);
		this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelRight.Location = new System.Drawing.Point(439, 15);
		this.panelRight.Name = "panelRight";
		this.panelRight.Size = new System.Drawing.Size(296, 300);
		this.panelRight.TabIndex = 1;
		this.cmbResolution.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cmbResolution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbResolution.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbResolution.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.cmbResolution.ForeColor = System.Drawing.Color.White;
		this.cmbResolution.FormattingEnabled = true;
		this.cmbResolution.Items.AddRange(new object[12]
		{
			"1920*1080", "1680*1050", "1600*1200", "1440*900", "1400*1050", "1366*768", "1280*1024", "1280*960", "1280*800", "1280*768",
			"1280*720", "1152*864"
		});
		this.cmbResolution.Location = new System.Drawing.Point(203, 261);
		this.cmbResolution.Name = "cmbResolution";
		this.cmbResolution.Size = new System.Drawing.Size(80, 25);
		this.cmbResolution.TabIndex = 44;
		this.txtPort.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.txtPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txtPort.ForeColor = System.Drawing.Color.White;
		this.txtPort.Location = new System.Drawing.Point(135, 262);
		this.txtPort.Name = "txtPort";
		this.txtPort.Size = new System.Drawing.Size(53, 23);
		this.txtPort.TabIndex = 43;
		this.txtPort.Text = "0";
		this.txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label2.ForeColor = System.Drawing.Color.White;
		this.label2.Location = new System.Drawing.Point(104, 265);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(32, 17);
		this.label2.TabIndex = 42;
		this.label2.Text = "端口";
		this.txtVid.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.txtVid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtVid.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txtVid.ForeColor = System.Drawing.Color.White;
		this.txtVid.Location = new System.Drawing.Point(230, 219);
		this.txtVid.Name = "txtVid";
		this.txtVid.Size = new System.Drawing.Size(53, 23);
		this.txtVid.TabIndex = 41;
		this.txtVid.Text = "1";
		this.txtVid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.ForeColor = System.Drawing.Color.White;
		this.label1.Location = new System.Drawing.Point(199, 222);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(29, 17);
		this.label1.TabIndex = 40;
		this.label1.Text = "VID";
		this.txtPid.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.txtPid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPid.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.txtPid.ForeColor = System.Drawing.Color.White;
		this.txtPid.Location = new System.Drawing.Point(135, 218);
		this.txtPid.Name = "txtPid";
		this.txtPid.Size = new System.Drawing.Size(53, 23);
		this.txtPid.TabIndex = 39;
		this.txtPid.Text = "1";
		this.txtPid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblSpecialCount.AutoSize = true;
		this.lblSpecialCount.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lblSpecialCount.ForeColor = System.Drawing.Color.White;
		this.lblSpecialCount.Location = new System.Drawing.Point(104, 221);
		this.lblSpecialCount.Name = "lblSpecialCount";
		this.lblSpecialCount.Size = new System.Drawing.Size(28, 17);
		this.lblSpecialCount.TabIndex = 38;
		this.lblSpecialCount.Text = "PID";
		this.rdoBox.AutoSize = true;
		this.rdoBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.rdoBox.ForeColor = System.Drawing.Color.White;
		this.rdoBox.Location = new System.Drawing.Point(11, 264);
		this.rdoBox.Name = "rdoBox";
		this.rdoBox.Size = new System.Drawing.Size(74, 21);
		this.rdoBox.TabIndex = 37;
		this.rdoBox.TabStop = true;
		this.rdoBox.Text = "硬件键鼠";
		this.rdoBox.UseVisualStyleBackColor = true;
		this.rdoVnc.AutoSize = true;
		this.rdoVnc.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.rdoVnc.ForeColor = System.Drawing.Color.White;
		this.rdoVnc.Location = new System.Drawing.Point(11, 220);
		this.rdoVnc.Name = "rdoVnc";
		this.rdoVnc.Size = new System.Drawing.Size(76, 21);
		this.rdoVnc.TabIndex = 36;
		this.rdoVnc.TabStop = true;
		this.rdoVnc.Text = "VNC键鼠";
		this.rdoVnc.UseVisualStyleBackColor = true;
		this.lblLogTitle.AutoSize = true;
		this.lblLogTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.lblLogTitle.ForeColor = System.Drawing.Color.White;
		this.lblLogTitle.Location = new System.Drawing.Point(5, 5);
		this.lblLogTitle.Name = "lblLogTitle";
		this.lblLogTitle.Size = new System.Drawing.Size(75, 17);
		this.lblLogTitle.TabIndex = 1;
		this.lblLogTitle.Text = "📋 操作日志";
		this.txtLogOutput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtLogOutput.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.txtLogOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtLogOutput.Font = new System.Drawing.Font("Consolas", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtLogOutput.ForeColor = System.Drawing.Color.White;
		this.txtLogOutput.Location = new System.Drawing.Point(5, 25);
		this.txtLogOutput.Name = "txtLogOutput";
		this.txtLogOutput.ReadOnly = true;
		this.txtLogOutput.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
		this.txtLogOutput.Size = new System.Drawing.Size(286, 175);
		this.txtLogOutput.TabIndex = 0;
		this.txtLogOutput.Text = ">>> 虚拟机选择界面已启动...\n>>> 可双击虚拟机列表连接...\n";
		this.panelLeft.Controls.Add(this.btnConnect);
		this.panelLeft.Controls.Add(this.cmbCompatibility);
		this.panelLeft.Controls.Add(this.lblCompatibility);
		this.panelLeft.Controls.Add(this.btnRefresh);
		this.panelLeft.Controls.Add(this.lblVMTitle);
		this.panelLeft.Controls.Add(this.listViewVMs);
		this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
		this.panelLeft.Location = new System.Drawing.Point(15, 15);
		this.panelLeft.Name = "panelLeft";
		this.panelLeft.Size = new System.Drawing.Size(424, 300);
		this.panelLeft.TabIndex = 0;
		this.cmbCompatibility.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmbCompatibility.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cmbCompatibility.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCompatibility.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbCompatibility.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.cmbCompatibility.ForeColor = System.Drawing.Color.White;
		this.cmbCompatibility.FormattingEnabled = true;
		this.cmbCompatibility.Items.AddRange(new object[2] { "兼容", "极致" });
		this.cmbCompatibility.Location = new System.Drawing.Point(200, 262);
		this.cmbCompatibility.Name = "cmbCompatibility";
		this.cmbCompatibility.Size = new System.Drawing.Size(80, 25);
		this.cmbCompatibility.TabIndex = 5;
		this.lblCompatibility.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lblCompatibility.AutoSize = true;
		this.lblCompatibility.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.lblCompatibility.ForeColor = System.Drawing.Color.White;
		this.lblCompatibility.Location = new System.Drawing.Point(127, 265);
		this.lblCompatibility.Name = "lblCompatibility";
		this.lblCompatibility.Size = new System.Drawing.Size(68, 17);
		this.lblCompatibility.TabIndex = 4;
		this.lblCompatibility.Text = "选择兼容性";
		this.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnConnect.BackColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.btnConnect.Enabled = false;
		this.btnConnect.FlatAppearance.BorderSize = 0;
		this.btnConnect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 50, 60);
		this.btnConnect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 80, 90);
		this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnConnect.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.btnConnect.ForeColor = System.Drawing.Color.White;
		this.btnConnect.Location = new System.Drawing.Point(320, 255);
		this.btnConnect.Name = "btnConnect";
		this.btnConnect.Size = new System.Drawing.Size(80, 35);
		this.btnConnect.TabIndex = 3;
		this.btnConnect.Text = "🔗 连接";
		this.btnConnect.UseVisualStyleBackColor = false;
		this.btnConnect.Click += new System.EventHandler(btnConnect_Click);
		this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
		this.btnRefresh.FlatAppearance.BorderSize = 0;
		this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 40, 45);
		this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(80, 80, 85);
		this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnRefresh.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.btnRefresh.ForeColor = System.Drawing.Color.White;
		this.btnRefresh.Location = new System.Drawing.Point(15, 255);
		this.btnRefresh.Name = "btnRefresh";
		this.btnRefresh.Size = new System.Drawing.Size(80, 35);
		this.btnRefresh.TabIndex = 2;
		this.btnRefresh.Text = "🔄 刷新";
		this.btnRefresh.UseVisualStyleBackColor = false;
		this.btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
		this.lblVMTitle.AutoSize = true;
		this.lblVMTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.lblVMTitle.ForeColor = System.Drawing.Color.White;
		this.lblVMTitle.Location = new System.Drawing.Point(15, 5);
		this.lblVMTitle.Name = "lblVMTitle";
		this.lblVMTitle.Size = new System.Drawing.Size(89, 17);
		this.lblVMTitle.TabIndex = 1;
		this.lblVMTitle.Text = "🖥️ 虚拟机列表";
		this.listViewVMs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.listViewVMs.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.listViewVMs.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.listViewVMs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.columnName, this.columnStatus, this.columnPort, this.columnPID, this.columnNamedFile });
		this.listViewVMs.Font = new System.Drawing.Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.listViewVMs.ForeColor = System.Drawing.Color.White;
		this.listViewVMs.FullRowSelect = true;
		this.listViewVMs.GridLines = true;
		this.listViewVMs.HideSelection = false;
		this.listViewVMs.Location = new System.Drawing.Point(15, 25);
		this.listViewVMs.MultiSelect = false;
		this.listViewVMs.Name = "listViewVMs";
		this.listViewVMs.Size = new System.Drawing.Size(391, 220);
		this.listViewVMs.TabIndex = 0;
		this.listViewVMs.UseCompatibleStateImageBehavior = false;
		this.listViewVMs.View = System.Windows.Forms.View.Details;
		this.listViewVMs.SelectedIndexChanged += new System.EventHandler(listViewVMs_SelectedIndexChanged);
		this.listViewVMs.DoubleClick += new System.EventHandler(listViewVMs_DoubleClick);
		this.columnName.Text = "虚拟机名称";
		this.columnName.Width = 150;
		this.columnStatus.Text = "状态";
		this.columnStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.columnPort.Text = "端口";
		this.columnPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.columnPID.Text = "进程ID";
		this.columnPID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.columnNamedFile.Text = "初始化";
		this.columnNamedFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		base.ClientSize = new System.Drawing.Size(750, 380);
		base.Controls.Add(this.panelMain);
		base.Controls.Add(this.panelHeader);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "VirtualMachineForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.Load += new System.EventHandler(VirtualMachineForm_Load);
		this.panelHeader.ResumeLayout(false);
		this.panelHeader.PerformLayout();
		this.panelMain.ResumeLayout(false);
		this.panelRight.ResumeLayout(false);
		this.panelRight.PerformLayout();
		this.panelLeft.ResumeLayout(false);
		this.panelLeft.PerformLayout();
		base.ResumeLayout(false);
	}
}
