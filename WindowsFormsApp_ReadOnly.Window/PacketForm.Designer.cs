using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// PacketForm 设计器代码
/// </summary>
partial class PacketForm
{
	/// <summary>
	/// components。
	/// </summary>
	private IContainer components;

	/// <summary>
	/// panel到p。
	/// </summary>
	private Panel panelTop;

	/// <summary>
	/// btn关闭。
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// btn最小imize。
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// label状态。
	/// </summary>
	private Label labelStatus;

	/// <summary>
	/// label标题。
	/// </summary>
	private Label labelTitle;

	/// <summary>
	/// splitContainer。
	/// </summary>
	private SplitContainer splitContainer;

	/// <summary>
	/// panel主。
	/// </summary>
	private Panel panelMain;

	/// <summary>
	/// splitContainer左。
	/// </summary>
	private SplitContainer splitContainerLeft;

	/// <summary>
	/// groupFeatures。
	/// </summary>
	private GroupBox groupFeatures;

	/// <summary>
	/// check抓取增益。
	/// </summary>
	private CheckBox checkCaptureBuff;

	/// <summary>
	/// check抓取地图。
	/// </summary>
	private CheckBox checkCaptureMap;

	/// <summary>
	/// checkNoDurability。
	/// </summary>
	private CheckBox checkNoDurability;

	/// <summary>
	/// checkNo颜色less。
	/// </summary>
	private CheckBox checkNoColorless;

	/// <summary>
	/// checkCd清空。
	/// </summary>
	private CheckBox checkCdClear;

	/// <summary>
	/// group封包s。
	/// </summary>
	private GroupBox groupPackets;

	/// <summary>
	/// listView封包s。
	/// </summary>
	private ListView listViewPackets;

	/// <summary>
	/// col编号。
	/// </summary>
	private ColumnHeader colId;

	/// <summary>
	/// col非e。
	/// </summary>
	private ColumnHeader colNote;

	/// <summary>
	/// colLength。
	/// </summary>
	private ColumnHeader colLength;

	/// <summary>
	/// col方向。
	/// </summary>
	private ColumnHeader colDirection;

	/// <summary>
	/// col触发器。
	/// </summary>
	private ColumnHeader colTrigger;

	/// <summary>
	/// panel封包按钮s。
	/// </summary>
	private Panel panelPacketButtons;

	/// <summary>
	/// btnCloudCommunity。
	/// </summary>
	private Button btnCloudCommunity;

	/// <summary>
	/// btn添加封包。
	/// </summary>
	private Button btnAddPacket;

	/// <summary>
	/// btn复制选中。
	/// </summary>
	private Button btnCopySelected;

	/// <summary>
	/// btnMerge封包s。
	/// </summary>
	private Button btnMergePackets;

	/// <summary>
	/// panel状态。
	/// </summary>
	private Panel panelStatus;

	/// <summary>
	/// label频道Feature。
	/// </summary>
	private Label labelChannelFeature;

	/// <summary>
	/// labelTarget端口。
	/// </summary>
	private Label labelTargetPort;

	/// <summary>
	/// label本地端口。
	/// </summary>
	private Label labelLocalPort;

	/// <summary>
	/// panel日志。
	/// </summary>
	private Panel panelLog;

	/// <summary>
	/// panel端口状态。
	/// </summary>
	private Panel panelPortStatus;

	/// <summary>
	/// rich文本框日志。
	/// </summary>
	private RichTextBox richTextBoxLog;

	/// <summary>
	/// label日志。
	/// </summary>
	private Label labelLog;

	/// <summary>
	/// checkDetails。
	/// </summary>
	private CheckBox checkDetails;

	/// <summary>
	/// col数据。
	/// </summary>
	private ColumnHeader colData;

	/// <summary>
	/// context菜单Strip封包s。
	/// </summary>
	private ContextMenuStrip contextMenuStripPackets;

	/// <summary>
	/// toolStrip菜单物品保存。
	/// </summary>
	private ToolStripMenuItem toolStripMenuItemSave;

	/// <summary>
	/// toolStrip菜单物品加载。
	/// </summary>
	private ToolStripMenuItem toolStripMenuItemLoad;

	/// <summary>
	/// toolStrip菜单物品Delete选中。
	/// </summary>
	private ToolStripMenuItem toolStripMenuItemDeleteSelected;

	/// <summary>
	/// toolStrip菜单物品Delete勾选。
	/// </summary>
	private ToolStripMenuItem toolStripMenuItemDeleteChecked;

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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PacketForm));
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.panelMain = new System.Windows.Forms.Panel();
            this.splitContainerLeft = new System.Windows.Forms.SplitContainer();
            this.groupFeatures = new System.Windows.Forms.GroupBox();
            this.checkNoColorless = new System.Windows.Forms.CheckBox();
            this.checkNoDurability = new System.Windows.Forms.CheckBox();
            this.checkCdClear = new System.Windows.Forms.CheckBox();
            this.checkCaptureBuff = new System.Windows.Forms.CheckBox();
            this.checkCaptureMap = new System.Windows.Forms.CheckBox();
            this.groupPackets = new System.Windows.Forms.GroupBox();
            this.listViewPackets = new System.Windows.Forms.ListView();
            this.colId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNote = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colLength = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDirection = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTrigger = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colData = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStripPackets = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemSave = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemLoad = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemDeleteSelected = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemDeleteChecked = new System.Windows.Forms.ToolStripMenuItem();
            this.panelPacketButtons = new System.Windows.Forms.Panel();
            this.btnAddPacket = new System.Windows.Forms.Button();
            this.btnCloudCommunity = new System.Windows.Forms.Button();
            this.btnCopySelected = new System.Windows.Forms.Button();
            this.btnMergePackets = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.labelChannelFeature = new System.Windows.Forms.Label();
            this.panelLog = new System.Windows.Forms.Panel();
            this.checkDetails = new System.Windows.Forms.CheckBox();
            this.richTextBoxLog = new System.Windows.Forms.RichTextBox();
            this.panelPortStatus = new System.Windows.Forms.Panel();
            this.labelLocalPort = new System.Windows.Forms.Label();
            this.labelTargetPort = new System.Windows.Forms.Label();
            this.labelLog = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerLeft)).BeginInit();
            this.splitContainerLeft.Panel1.SuspendLayout();
            this.splitContainerLeft.Panel2.SuspendLayout();
            this.splitContainerLeft.SuspendLayout();
            this.groupFeatures.SuspendLayout();
            this.groupPackets.SuspendLayout();
            this.contextMenuStripPackets.SuspendLayout();
            this.panelPacketButtons.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.panelLog.SuspendLayout();
            this.panelPortStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.btnMinimize);
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(766, 46);
            this.panelTop.TabIndex = 1;
            this.panelTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseDown);
            this.panelTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseMove);
            this.panelTop.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseUp);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(15)))), ((int)(((byte)(30)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(730, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 25);
            this.btnClose.TabIndex = 0;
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
            this.btnMinimize.Font = new System.Drawing.Font("Segoe UI Symbol", 10F, System.Drawing.FontStyle.Bold);
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(692, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(35, 25);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.Text = "–";
            this.btnMinimize.UseVisualStyleBackColor = false;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(15, 15);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(59, 19);
            this.labelTitle.TabIndex = 3;
            this.labelTitle.Text = "📦 封包";
            this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseDown);
            this.labelTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseMove);
            this.labelTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseUp);
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(77)))));
            this.labelStatus.Location = new System.Drawing.Point(4, 5);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(87, 17);
            this.labelStatus.TabIndex = 2;
            this.labelStatus.Text = "状态: 系统就绪";
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 46);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.panelMain);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.panelLog);
            this.splitContainer.Size = new System.Drawing.Size(766, 444);
            this.splitContainer.SplitterDistance = 459;
            this.splitContainer.TabIndex = 0;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelMain.Controls.Add(this.splitContainerLeft);
            this.panelMain.Controls.Add(this.panelStatus);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(12);
            this.panelMain.Size = new System.Drawing.Size(459, 444);
            this.panelMain.TabIndex = 0;
            // 
            // splitContainerLeft
            // 
            this.splitContainerLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerLeft.Location = new System.Drawing.Point(12, 37);
            this.splitContainerLeft.Name = "splitContainerLeft";
            this.splitContainerLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerLeft.Panel1
            // 
            this.splitContainerLeft.Panel1.Controls.Add(this.groupFeatures);
            // 
            // splitContainerLeft.Panel2
            // 
            this.splitContainerLeft.Panel2.Controls.Add(this.groupPackets);
            this.splitContainerLeft.Size = new System.Drawing.Size(435, 395);
            this.splitContainerLeft.SplitterDistance = 66;
            this.splitContainerLeft.TabIndex = 4;
            // 
            // groupFeatures
            // 
            this.groupFeatures.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.groupFeatures.Controls.Add(this.checkNoColorless);
            this.groupFeatures.Controls.Add(this.checkNoDurability);
            this.groupFeatures.Controls.Add(this.checkCdClear);
            this.groupFeatures.Controls.Add(this.checkCaptureBuff);
            this.groupFeatures.Controls.Add(this.checkCaptureMap);
            this.groupFeatures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupFeatures.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupFeatures.ForeColor = System.Drawing.Color.White;
            this.groupFeatures.Location = new System.Drawing.Point(0, 0);
            this.groupFeatures.Name = "groupFeatures";
            this.groupFeatures.Size = new System.Drawing.Size(435, 66);
            this.groupFeatures.TabIndex = 2;
            this.groupFeatures.TabStop = false;
            this.groupFeatures.Text = "功能";
            // 
            // checkNoColorless
            // 
            this.checkNoColorless.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkNoColorless.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkNoColorless.ForeColor = System.Drawing.Color.White;
            this.checkNoColorless.Location = new System.Drawing.Point(20, 30);
            this.checkNoColorless.Name = "checkNoColorless";
            this.checkNoColorless.Size = new System.Drawing.Size(78, 21);
            this.checkNoColorless.TabIndex = 0;
            this.checkNoColorless.Text = "免除无色";
            this.checkNoColorless.UseVisualStyleBackColor = false;
            this.checkNoColorless.CheckedChanged += new System.EventHandler(this.checkNoColorless_CheckedChanged);
            // 
            // checkNoDurability
            // 
            this.checkNoDurability.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkNoDurability.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkNoDurability.ForeColor = System.Drawing.Color.White;
            this.checkNoDurability.Location = new System.Drawing.Point(99, 30);
            this.checkNoDurability.Name = "checkNoDurability";
            this.checkNoDurability.Size = new System.Drawing.Size(77, 21);
            this.checkNoDurability.TabIndex = 1;
            this.checkNoDurability.Text = "免除耐久";
            this.checkNoDurability.UseVisualStyleBackColor = false;
            this.checkNoDurability.CheckedChanged += new System.EventHandler(this.checkNoDurability_CheckedChanged);
            // 
            // checkCdClear
            // 
            this.checkCdClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkCdClear.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkCdClear.ForeColor = System.Drawing.Color.White;
            this.checkCdClear.Location = new System.Drawing.Point(180, 30);
            this.checkCdClear.Name = "checkCdClear";
            this.checkCdClear.Size = new System.Drawing.Size(83, 21);
            this.checkCdClear.TabIndex = 2;
            this.checkCdClear.Text = "过图清CD";
            this.checkCdClear.UseVisualStyleBackColor = false;
            this.checkCdClear.CheckedChanged += new System.EventHandler(this.checkCdClear_CheckedChanged);
            // 
            // checkCaptureBuff
            // 
            this.checkCaptureBuff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkCaptureBuff.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkCaptureBuff.ForeColor = System.Drawing.Color.White;
            this.checkCaptureBuff.Location = new System.Drawing.Point(264, 30);
            this.checkCaptureBuff.Name = "checkCaptureBuff";
            this.checkCaptureBuff.Size = new System.Drawing.Size(79, 21);
            this.checkCaptureBuff.TabIndex = 6;
            this.checkCaptureBuff.Text = "抓Buff包";
            this.checkCaptureBuff.UseVisualStyleBackColor = false;
            this.checkCaptureBuff.CheckedChanged += new System.EventHandler(this.checkCaptureBuff_CheckedChanged);
            // 
            // checkCaptureMap
            // 
            this.checkCaptureMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkCaptureMap.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkCaptureMap.ForeColor = System.Drawing.Color.White;
            this.checkCaptureMap.Location = new System.Drawing.Point(350, 30);
            this.checkCaptureMap.Name = "checkCaptureMap";
            this.checkCaptureMap.Size = new System.Drawing.Size(81, 21);
            this.checkCaptureMap.TabIndex = 7;
            this.checkCaptureMap.Text = "抓地图包";
            this.checkCaptureMap.UseVisualStyleBackColor = false;
            this.checkCaptureMap.CheckedChanged += new System.EventHandler(this.checkCaptureMap_CheckedChanged);
            // 
            // groupPackets
            // 
            this.groupPackets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.groupPackets.Controls.Add(this.listViewPackets);
            this.groupPackets.Controls.Add(this.panelPacketButtons);
            this.groupPackets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPackets.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupPackets.ForeColor = System.Drawing.Color.White;
            this.groupPackets.Location = new System.Drawing.Point(0, 0);
            this.groupPackets.Name = "groupPackets";
            this.groupPackets.Size = new System.Drawing.Size(435, 325);
            this.groupPackets.TabIndex = 0;
            this.groupPackets.TabStop = false;
            this.groupPackets.Text = "数据包";
            // 
            // listViewPackets
            // 
            this.listViewPackets.AllowDrop = true;
            this.listViewPackets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.listViewPackets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewPackets.CheckBoxes = true;
            this.listViewPackets.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colNote,
            this.colLength,
            this.colDirection,
            this.colTrigger,
            this.colData});
            this.listViewPackets.ContextMenuStrip = this.contextMenuStripPackets;
            this.listViewPackets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewPackets.Font = new System.Drawing.Font("Consolas", 9F);
            this.listViewPackets.ForeColor = System.Drawing.Color.White;
            this.listViewPackets.FullRowSelect = true;
            this.listViewPackets.GridLines = true;
            this.listViewPackets.HideSelection = false;
            this.listViewPackets.Location = new System.Drawing.Point(3, 19);
            this.listViewPackets.Name = "listViewPackets";
            this.listViewPackets.Size = new System.Drawing.Size(429, 263);
            this.listViewPackets.TabIndex = 0;
            this.listViewPackets.UseCompatibleStateImageBehavior = false;
            this.listViewPackets.View = System.Windows.Forms.View.Details;
            this.listViewPackets.DragDrop += new System.Windows.Forms.DragEventHandler(this.listViewPackets_DragDrop);
            this.listViewPackets.DragEnter += new System.Windows.Forms.DragEventHandler(this.listViewPackets_DragEnter);
            this.listViewPackets.DoubleClick += new System.EventHandler(this.listViewPackets_DoubleClick);
            this.listViewPackets.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listViewPackets_MouseClick);
            // 
            // colId
            // 
            this.colId.Text = "ID";
            this.colId.Width = 50;
            // 
            // colNote
            // 
            this.colNote.Text = "备注";
            this.colNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colNote.Width = 215;
            // 
            // colLength
            // 
            this.colLength.Text = "长度";
            this.colLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colLength.Width = 50;
            // 
            // colDirection
            // 
            this.colDirection.Text = "端口";
            this.colDirection.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colDirection.Width = 50;
            // 
            // colTrigger
            // 
            this.colTrigger.Text = "触发";
            this.colTrigger.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTrigger.Width = 64;
            // 
            // colData
            // 
            this.colData.Text = "数据";
            this.colData.Width = 200;
            // 
            // contextMenuStripPackets
            // 
            this.contextMenuStripPackets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.contextMenuStripPackets.ForeColor = System.Drawing.Color.White;
            this.contextMenuStripPackets.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemSave,
            this.toolStripMenuItemLoad,
            this.toolStripMenuItemDeleteSelected,
            this.toolStripMenuItemDeleteChecked});
            this.contextMenuStripPackets.Name = "contextMenuStripPackets";
            this.contextMenuStripPackets.Size = new System.Drawing.Size(157, 92);
            // 
            // toolStripMenuItemSave
            // 
            this.toolStripMenuItemSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.toolStripMenuItemSave.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItemSave.Name = "toolStripMenuItemSave";
            this.toolStripMenuItemSave.Size = new System.Drawing.Size(156, 22);
            this.toolStripMenuItemSave.Text = "💾 保存勾选项";
            this.toolStripMenuItemSave.Click += new System.EventHandler(this.toolStripMenuItemSave_Click);
            // 
            // toolStripMenuItemLoad
            // 
            this.toolStripMenuItemLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.toolStripMenuItemLoad.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItemLoad.Name = "toolStripMenuItemLoad";
            this.toolStripMenuItemLoad.Size = new System.Drawing.Size(156, 22);
            this.toolStripMenuItemLoad.Text = "📁 加载文件";
            this.toolStripMenuItemLoad.Click += new System.EventHandler(this.toolStripMenuItemLoad_Click);
            // 
            // toolStripMenuItemDeleteSelected
            // 
            this.toolStripMenuItemDeleteSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.toolStripMenuItemDeleteSelected.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItemDeleteSelected.Name = "toolStripMenuItemDeleteSelected";
            this.toolStripMenuItemDeleteSelected.Size = new System.Drawing.Size(156, 22);
            this.toolStripMenuItemDeleteSelected.Text = "🗑️ 删除选中包";
            this.toolStripMenuItemDeleteSelected.Click += new System.EventHandler(this.toolStripMenuItemDeleteSelected_Click);
            // 
            // toolStripMenuItemDeleteChecked
            // 
            this.toolStripMenuItemDeleteChecked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.toolStripMenuItemDeleteChecked.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItemDeleteChecked.Name = "toolStripMenuItemDeleteChecked";
            this.toolStripMenuItemDeleteChecked.Size = new System.Drawing.Size(156, 22);
            this.toolStripMenuItemDeleteChecked.Text = "🗑️ 删除勾选包";
            this.toolStripMenuItemDeleteChecked.Click += new System.EventHandler(this.toolStripMenuItemDeleteChecked_Click);
            // 
            // panelPacketButtons
            // 
            this.panelPacketButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelPacketButtons.Controls.Add(this.btnAddPacket);
            this.panelPacketButtons.Controls.Add(this.btnCloudCommunity);
            this.panelPacketButtons.Controls.Add(this.btnCopySelected);
            this.panelPacketButtons.Controls.Add(this.btnMergePackets);
            this.panelPacketButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPacketButtons.Location = new System.Drawing.Point(3, 282);
            this.panelPacketButtons.Name = "panelPacketButtons";
            this.panelPacketButtons.Size = new System.Drawing.Size(429, 40);
            this.panelPacketButtons.TabIndex = 1;
            // 
            // btnAddPacket
            // 
            this.btnAddPacket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddPacket.FlatAppearance.BorderSize = 0;
            this.btnAddPacket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(140)))), ((int)(((byte)(55)))));
            this.btnAddPacket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(180)))), ((int)(((byte)(75)))));
            this.btnAddPacket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPacket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddPacket.ForeColor = System.Drawing.Color.White;
            this.btnAddPacket.Location = new System.Drawing.Point(10, 5);
            this.btnAddPacket.Name = "btnAddPacket";
            this.btnAddPacket.Size = new System.Drawing.Size(90, 30);
            this.btnAddPacket.TabIndex = 0;
            this.btnAddPacket.Text = "➕ 新增包";
            this.btnAddPacket.UseVisualStyleBackColor = false;
            this.btnAddPacket.Click += new System.EventHandler(this.btnAddPacket_Click);
            // 
            // btnCloudCommunity
            // 
            this.btnCloudCommunity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.btnCloudCommunity.FlatAppearance.BorderSize = 0;
            this.btnCloudCommunity.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(210)))));
            this.btnCloudCommunity.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(255)))));
            this.btnCloudCommunity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloudCommunity.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCloudCommunity.ForeColor = System.Drawing.Color.White;
            this.btnCloudCommunity.Location = new System.Drawing.Point(326, 5);
            this.btnCloudCommunity.Name = "btnCloudCommunity";
            this.btnCloudCommunity.Size = new System.Drawing.Size(90, 30);
            this.btnCloudCommunity.TabIndex = 1;
            this.btnCloudCommunity.Text = "☁️ 云包社区";
            this.btnCloudCommunity.UseVisualStyleBackColor = false;
            this.btnCloudCommunity.Click += new System.EventHandler(this.btnCloudCommunity_Click);
            // 
            // btnCopySelected
            // 
            this.btnCopySelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnCopySelected.FlatAppearance.BorderSize = 0;
            this.btnCopySelected.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(165)))), ((int)(((byte)(0)))));
            this.btnCopySelected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(205)))), ((int)(((byte)(40)))));
            this.btnCopySelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopySelected.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopySelected.ForeColor = System.Drawing.Color.Black;
            this.btnCopySelected.Location = new System.Drawing.Point(220, 5);
            this.btnCopySelected.Name = "btnCopySelected";
            this.btnCopySelected.Size = new System.Drawing.Size(90, 30);
            this.btnCopySelected.TabIndex = 2;
            this.btnCopySelected.Text = "📋 复制选中";
            this.btnCopySelected.UseVisualStyleBackColor = false;
            this.btnCopySelected.Click += new System.EventHandler(this.btnCopySelected_Click);
            // 
            // btnMergePackets
            // 
            this.btnMergePackets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnMergePackets.FlatAppearance.BorderSize = 0;
            this.btnMergePackets.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.btnMergePackets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(60)))), ((int)(((byte)(75)))));
            this.btnMergePackets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMergePackets.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMergePackets.ForeColor = System.Drawing.Color.White;
            this.btnMergePackets.Location = new System.Drawing.Point(115, 5);
            this.btnMergePackets.Name = "btnMergePackets";
            this.btnMergePackets.Size = new System.Drawing.Size(90, 30);
            this.btnMergePackets.TabIndex = 3;
            this.btnMergePackets.Text = "🔗 合并包";
            this.btnMergePackets.UseVisualStyleBackColor = false;
            this.btnMergePackets.Click += new System.EventHandler(this.btnMergePackets_Click);
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelStatus.Controls.Add(this.labelStatus);
            this.panelStatus.Controls.Add(this.labelChannelFeature);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStatus.Location = new System.Drawing.Point(12, 12);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(435, 25);
            this.panelStatus.TabIndex = 3;
            // 
            // labelChannelFeature
            // 
            this.labelChannelFeature.AutoSize = true;
            this.labelChannelFeature.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.labelChannelFeature.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.labelChannelFeature.Location = new System.Drawing.Point(141, 5);
            this.labelChannelFeature.Name = "labelChannelFeature";
            this.labelChannelFeature.Size = new System.Drawing.Size(111, 17);
            this.labelChannelFeature.TabIndex = 2;
            this.labelChannelFeature.Text = "频道特征码: 未检测";
            // 
            // panelLog
            // 
            this.panelLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelLog.Controls.Add(this.checkDetails);
            this.panelLog.Controls.Add(this.richTextBoxLog);
            this.panelLog.Controls.Add(this.panelPortStatus);
            this.panelLog.Controls.Add(this.labelLog);
            this.panelLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLog.Location = new System.Drawing.Point(0, 0);
            this.panelLog.Name = "panelLog";
            this.panelLog.Padding = new System.Windows.Forms.Padding(12);
            this.panelLog.Size = new System.Drawing.Size(303, 444);
            this.panelLog.TabIndex = 0;
            // 
            // checkDetails
            // 
            this.checkDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(36)))));
            this.checkDetails.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.checkDetails.ForeColor = System.Drawing.Color.White;
            this.checkDetails.Location = new System.Drawing.Point(210, 12);
            this.checkDetails.Name = "checkDetails";
            this.checkDetails.Size = new System.Drawing.Size(81, 21);
            this.checkDetails.TabIndex = 8;
            this.checkDetails.Text = "详情";
            this.checkDetails.UseVisualStyleBackColor = false;
            this.checkDetails.CheckedChanged += new System.EventHandler(this.checkDetails_CheckedChanged);
            // 
            // richTextBoxLog
            // 
            this.richTextBoxLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.richTextBoxLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxLog.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold);
            this.richTextBoxLog.ForeColor = System.Drawing.Color.White;
            this.richTextBoxLog.Location = new System.Drawing.Point(12, 56);
            this.richTextBoxLog.Name = "richTextBoxLog";
            this.richTextBoxLog.ReadOnly = true;
            this.richTextBoxLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextBoxLog.Size = new System.Drawing.Size(279, 376);
            this.richTextBoxLog.TabIndex = 0;
            this.richTextBoxLog.Text = "";
            // 
            // panelPortStatus
            // 
            this.panelPortStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelPortStatus.Controls.Add(this.labelLocalPort);
            this.panelPortStatus.Controls.Add(this.labelTargetPort);
            this.panelPortStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPortStatus.Location = new System.Drawing.Point(12, 31);
            this.panelPortStatus.Name = "panelPortStatus";
            this.panelPortStatus.Size = new System.Drawing.Size(279, 25);
            this.panelPortStatus.TabIndex = 2;
            // 
            // labelLocalPort
            // 
            this.labelLocalPort.AutoSize = true;
            this.labelLocalPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.labelLocalPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.labelLocalPort.Location = new System.Drawing.Point(5, 5);
            this.labelLocalPort.Name = "labelLocalPort";
            this.labelLocalPort.Size = new System.Drawing.Size(75, 17);
            this.labelLocalPort.TabIndex = 0;
            this.labelLocalPort.Text = "本地: 未连接";
            // 
            // labelTargetPort
            // 
            this.labelTargetPort.AutoSize = true;
            this.labelTargetPort.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.labelTargetPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.labelTargetPort.Location = new System.Drawing.Point(150, 5);
            this.labelTargetPort.Name = "labelTargetPort";
            this.labelTargetPort.Size = new System.Drawing.Size(75, 17);
            this.labelTargetPort.TabIndex = 1;
            this.labelTargetPort.Text = "目标: 未连接";
            // 
            // labelLog
            // 
            this.labelLog.AutoSize = true;
            this.labelLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelLog.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(66)))), ((int)(((byte)(77)))));
            this.labelLog.Location = new System.Drawing.Point(12, 12);
            this.labelLog.Name = "labelLog";
            this.labelLog.Size = new System.Drawing.Size(61, 19);
            this.labelLog.TabIndex = 1;
            this.labelLog.Text = "📈 日志";
            // 
            // PacketForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(766, 490);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PacketForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.splitContainerLeft.Panel1.ResumeLayout(false);
            this.splitContainerLeft.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerLeft)).EndInit();
            this.splitContainerLeft.ResumeLayout(false);
            this.groupFeatures.ResumeLayout(false);
            this.groupPackets.ResumeLayout(false);
            this.contextMenuStripPackets.ResumeLayout(false);
            this.panelPacketButtons.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.panelLog.ResumeLayout(false);
            this.panelLog.PerformLayout();
            this.panelPortStatus.ResumeLayout(false);
            this.panelPortStatus.PerformLayout();
            this.ResumeLayout(false);

	}
}
