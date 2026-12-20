using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// MainForm 设计器生成的代码
/// 此文件包含设计器生成的代码，不应手动编辑
/// </summary>
partial class MainForm
{
	/// <summary>
	/// 组件容器（用于管理设计器组件的生命周期）
	/// </summary>
	private IContainer components = null;

	#region 控件字段声明

	/// <summary>
	/// 日志输出文本框
	/// </summary>
	private RichTextBox txtLogOutput;

	/// <summary>
	/// 配置按钮
	/// </summary>
	private Button btnConfig;

	/// <summary>
	/// 启动/停止按钮
	/// </summary>
	private Button btnStartStop;

	/// <summary>
	/// 调整大小手柄标签
	/// </summary>
	private Label lblResizeGrip;

	/// <summary>
	/// 状态栏
	/// </summary>
	private StatusStrip statusStrip;

	/// <summary>
	/// 状态标签
	/// </summary>
	private ToolStripStatusLabel statusLabel;

	/// <summary>
	/// 状态进度条
	/// </summary>
	private ToolStripProgressBar statusProgressBar;

	/// <summary>
	/// 标题面板
	/// </summary>
	private Panel panelHeader;

	/// <summary>
	/// 标题标签
	/// </summary>
	private Label lblTitle;

	/// <summary>
	/// 最小化按钮
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// 关闭按钮
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// 主面板
	/// </summary>
	private Panel panelMain;

	/// <summary>
	/// 日志标题标签
	/// </summary>
	private Label lblLogTitle;

	/// <summary>
	/// 工具条状态标签1（占位符）
	/// </summary>
	private ToolStripStatusLabel toolStripStatusLabel1;

	/// <summary>
	/// 封包按钮
	/// </summary>
	private Button btnPacket;

	/// <summary>
	/// VNC 监控（6.16 样本同款）
	/// </summary>
	private Button btnMonitor;

	/// <summary>
	/// 底部快捷操作条（洗票/满怪/分解/上票/圆桌）
	/// </summary>
	private Panel panelQuickActions;

	/// <summary>
	/// btn快速Wash司南票。
	/// </summary>
	private Button btnQuickWashTicket;
	/// <summary>
	/// btn快速Full怪物。
	/// </summary>
	private Button btnQuickFullMonster;
	/// <summary>
	/// btn快速分解。
	/// </summary>
	private Button btnQuickDecompose;
	/// <summary>
	/// btn快速司南票。
	/// </summary>
	private Button btnQuickTicket;
	/// <summary>
	/// btn快速组队客户端。
	/// </summary>
	private Button btnQuickTeamClient;

	#endregion

	/// <summary>
	/// 清理正在使用的资源
	/// </summary>
	/// <param name="disposing">如果应释放托管资源，则为 true；否则为 false</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	/// <summary>
	/// 设计器支持所需的方法 - 不要使用代码编辑器修改此方法的内容
	/// </summary>
	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.txtLogOutput = new System.Windows.Forms.RichTextBox();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.btnPacket = new System.Windows.Forms.Button();
            this.btnMonitor = new System.Windows.Forms.Button();
            this.panelQuickActions = new System.Windows.Forms.Panel();
            this.btnQuickWashTicket = new System.Windows.Forms.Button();
            this.btnQuickFullMonster = new System.Windows.Forms.Button();
            this.btnQuickDecompose = new System.Windows.Forms.Button();
            this.btnQuickTicket = new System.Windows.Forms.Button();
            this.btnQuickTeamClient = new System.Windows.Forms.Button();
            this.lblResizeGrip = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.panelQuickActions.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtLogOutput
            // 
            this.txtLogOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.txtLogOutput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLogOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogOutput.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogOutput.ForeColor = System.Drawing.Color.White;
            this.txtLogOutput.Location = new System.Drawing.Point(12, 12);
            this.txtLogOutput.Name = "txtLogOutput";
            this.txtLogOutput.ReadOnly = true;
            this.txtLogOutput.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtLogOutput.Size = new System.Drawing.Size(765, 155);
            this.txtLogOutput.TabIndex = 0;
            this.txtLogOutput.Text = ">>> 系统初始化中...\n>>> 等待指令输入...\n";
            // 
            // btnConfig
            // 
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(77)))));
            this.btnConfig.FlatAppearance.BorderSize = 0;
            this.btnConfig.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.btnConfig.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(90)))));
            this.btnConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfig.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConfig.ForeColor = System.Drawing.Color.White;
            this.btnConfig.Location = new System.Drawing.Point(387, 8);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(90, 35);
            this.btnConfig.TabIndex = 1;
            this.btnConfig.Text = "⚙ 配置";
            this.btnConfig.UseVisualStyleBackColor = false;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // btnStartStop
            // 
            this.btnStartStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnStartStop.FlatAppearance.BorderSize = 0;
            this.btnStartStop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(140)))), ((int)(((byte)(55)))));
            this.btnStartStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(180)))), ((int)(((byte)(75)))));
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStartStop.ForeColor = System.Drawing.Color.White;
            this.btnStartStop.Location = new System.Drawing.Point(279, 8);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(90, 35);
            this.btnStartStop.TabIndex = 2;
            this.btnStartStop.Text = "🚀 领航开始";
            this.btnStartStop.UseVisualStyleBackColor = false;
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // btnPacket
            // 
            this.btnPacket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnPacket.FlatAppearance.BorderSize = 0;
            this.btnPacket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(165)))), ((int)(((byte)(0)))));
            this.btnPacket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(205)))), ((int)(((byte)(40)))));
            this.btnPacket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPacket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPacket.ForeColor = System.Drawing.Color.Black;
            this.btnPacket.Location = new System.Drawing.Point(495, 8);
            this.btnPacket.Name = "btnPacket";
            this.btnPacket.Size = new System.Drawing.Size(90, 35);
            this.btnPacket.TabIndex = 6;
            this.btnPacket.Text = "📦 封包";
            this.btnPacket.UseVisualStyleBackColor = false;
            this.btnPacket.Click += new System.EventHandler(this.btnPacket_Click);
            // 
            // btnMonitor
            // 
            this.btnMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnMonitor.FlatAppearance.BorderSize = 0;
            this.btnMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonitor.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnMonitor.ForeColor = System.Drawing.Color.White;
            this.btnMonitor.Location = new System.Drawing.Point(603, 8);
            this.btnMonitor.Name = "btnMonitor";
            this.btnMonitor.Size = new System.Drawing.Size(90, 35);
            this.btnMonitor.TabIndex = 7;
            this.btnMonitor.Text = "📹 监控";
            this.btnMonitor.UseVisualStyleBackColor = false;
            this.btnMonitor.Visible = false;
            this.btnMonitor.Click += new System.EventHandler(this.btnMonitor_Click);
            // 
            // panelQuickActions
            // 
            this.panelQuickActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.panelQuickActions.Controls.Add(this.btnQuickWashTicket);
            this.panelQuickActions.Controls.Add(this.btnQuickFullMonster);
            this.panelQuickActions.Controls.Add(this.btnQuickDecompose);
            this.panelQuickActions.Controls.Add(this.btnQuickTicket);
            this.panelQuickActions.Controls.Add(this.btnQuickTeamClient);
            this.panelQuickActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelQuickActions.Location = new System.Drawing.Point(0, 251);
            this.panelQuickActions.Name = "panelQuickActions";
            this.panelQuickActions.Size = new System.Drawing.Size(789, 40);
            this.panelQuickActions.TabIndex = 12;
            this.panelQuickActions.Visible = false;
            // 
            // btnQuickWashTicket
            // 
            this.btnQuickWashTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.btnQuickWashTicket.FlatAppearance.BorderSize = 0;
            this.btnQuickWashTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickWashTicket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickWashTicket.ForeColor = System.Drawing.Color.White;
            this.btnQuickWashTicket.Location = new System.Drawing.Point(15, 5);
            this.btnQuickWashTicket.Name = "btnQuickWashTicket";
            this.btnQuickWashTicket.Size = new System.Drawing.Size(80, 30);
            this.btnQuickWashTicket.TabIndex = 0;
            this.btnQuickWashTicket.Text = "洗票";
            this.btnQuickWashTicket.UseVisualStyleBackColor = false;
            this.btnQuickWashTicket.Click += new System.EventHandler(this.btnQuickWashTicket_Click);
            // 
            // btnQuickFullMonster
            // 
            this.btnQuickFullMonster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnQuickFullMonster.FlatAppearance.BorderSize = 0;
            this.btnQuickFullMonster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickFullMonster.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickFullMonster.ForeColor = System.Drawing.Color.White;
            this.btnQuickFullMonster.Location = new System.Drawing.Point(105, 5);
            this.btnQuickFullMonster.Name = "btnQuickFullMonster";
            this.btnQuickFullMonster.Size = new System.Drawing.Size(80, 30);
            this.btnQuickFullMonster.TabIndex = 1;
            this.btnQuickFullMonster.Text = "满怪";
            this.btnQuickFullMonster.UseVisualStyleBackColor = false;
            this.btnQuickFullMonster.Click += new System.EventHandler(this.btnQuickFullMonster_Click);
            // 
            // btnQuickDecompose
            // 
            this.btnQuickDecompose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnQuickDecompose.FlatAppearance.BorderSize = 0;
            this.btnQuickDecompose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickDecompose.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickDecompose.ForeColor = System.Drawing.Color.White;
            this.btnQuickDecompose.Location = new System.Drawing.Point(195, 5);
            this.btnQuickDecompose.Name = "btnQuickDecompose";
            this.btnQuickDecompose.Size = new System.Drawing.Size(80, 30);
            this.btnQuickDecompose.TabIndex = 2;
            this.btnQuickDecompose.Text = "分解";
            this.btnQuickDecompose.UseVisualStyleBackColor = false;
            this.btnQuickDecompose.Click += new System.EventHandler(this.btnQuickDecompose_Click);
            // 
            // btnQuickTicket
            // 
            this.btnQuickTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnQuickTicket.FlatAppearance.BorderSize = 0;
            this.btnQuickTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickTicket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickTicket.ForeColor = System.Drawing.Color.White;
            this.btnQuickTicket.Location = new System.Drawing.Point(285, 5);
            this.btnQuickTicket.Name = "btnQuickTicket";
            this.btnQuickTicket.Size = new System.Drawing.Size(80, 30);
            this.btnQuickTicket.TabIndex = 3;
            this.btnQuickTicket.Text = "上票";
            this.btnQuickTicket.UseVisualStyleBackColor = false;
            this.btnQuickTicket.Click += new System.EventHandler(this.btnQuickTicket_Click);
            // 
            // btnQuickTeamClient
            // 
            this.btnQuickTeamClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnQuickTeamClient.FlatAppearance.BorderSize = 0;
            this.btnQuickTeamClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickTeamClient.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickTeamClient.ForeColor = System.Drawing.Color.White;
            this.btnQuickTeamClient.Location = new System.Drawing.Point(375, 5);
            this.btnQuickTeamClient.Name = "btnQuickTeamClient";
            this.btnQuickTeamClient.Size = new System.Drawing.Size(80, 30);
            this.btnQuickTeamClient.TabIndex = 4;
            this.btnQuickTeamClient.Text = "圆桌";
            this.btnQuickTeamClient.UseVisualStyleBackColor = false;
            this.btnQuickTeamClient.Click += new System.EventHandler(this.btnQuickTeamClient_Click);
            // 
            // lblResizeGrip
            // 
            this.lblResizeGrip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResizeGrip.BackColor = System.Drawing.Color.Transparent;
            this.lblResizeGrip.Cursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.lblResizeGrip.Font = new System.Drawing.Font("Segoe MDL2 Assets", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResizeGrip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblResizeGrip.Location = new System.Drawing.Point(769, 271);
            this.lblResizeGrip.Name = "lblResizeGrip";
            this.lblResizeGrip.Size = new System.Drawing.Size(20, 20);
            this.lblResizeGrip.TabIndex = 10;
            this.lblResizeGrip.Text = "⋰";
            this.lblResizeGrip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblResizeGrip.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lblResizeGrip_MouseDown);
            this.lblResizeGrip.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lblResizeGrip_MouseMove);
            this.lblResizeGrip.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lblResizeGrip_MouseUp);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.statusProgressBar,
            this.toolStripStatusLabel1});
            this.statusStrip.Location = new System.Drawing.Point(0, 229);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(789, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            this.statusLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(77)))));
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(68, 17);
            this.statusLabel.Text = "状态：就绪";
            // 
            // statusProgressBar
            // 
            this.statusProgressBar.Name = "statusProgressBar";
            this.statusProgressBar.Size = new System.Drawing.Size(200, 16);
            this.statusProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Controls.Add(this.btnMinimize);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnMonitor);
            this.panelHeader.Controls.Add(this.btnPacket);
            this.panelHeader.Controls.Add(this.btnConfig);
            this.panelHeader.Controls.Add(this.btnStartStop);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(789, 50);
            this.panelHeader.TabIndex = 3;
            this.panelHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseDown);
            this.panelHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseMove);
            this.panelHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseUp);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(751, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 25);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "×";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(75)))));
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Segoe UI Symbol", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(713, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(35, 25);
            this.btnMinimize.TabIndex = 3;
            this.btnMinimize.Text = "–";
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(63, 19);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "🔥 Pilot";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseDown);
            this.lblTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseMove);
            this.lblTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelHeader_MouseUp);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelMain.Controls.Add(this.txtLogOutput);
            this.panelMain.Controls.Add(this.lblLogTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 50);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(12);
            this.panelMain.Size = new System.Drawing.Size(789, 179);
            this.panelMain.TabIndex = 4;
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.AutoSize = true;
            this.lblLogTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(77)))));
            this.lblLogTitle.Location = new System.Drawing.Point(15, 10);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(33, 19);
            this.lblLogTitle.TabIndex = 1;
            this.lblLogTitle.Text = "📊 ";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(789, 291);
            this.Controls.Add(this.lblResizeGrip);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelQuickActions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelQuickActions.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
