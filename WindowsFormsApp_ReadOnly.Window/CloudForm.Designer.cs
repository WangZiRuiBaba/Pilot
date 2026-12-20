using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// CloudForm 设计器代码
/// </summary>
partial class CloudForm
{
	/// <summary>
	/// components。
	/// </summary>
	private IContainer components = null;

	/// <summary>
	/// panel标题栏。
	/// </summary>
	private Panel panelTitleBar;

	/// <summary>
	/// btn最小imize。
	/// </summary>
	private Button btnMinimize;

	/// <summary>
	/// btn关闭。
	/// </summary>
	private Button btnClose;

	/// <summary>
	/// label标题。
	/// </summary>
	private Label labelTitle;

	/// <summary>
	/// panelFilters。
	/// </summary>
	private Panel panelFilters;

	/// <summary>
	/// btnSearch按频道。
	/// </summary>
	private Button btnSearchByChannel;

	/// <summary>
	/// text框Search。
	/// </summary>
	private TextBox textBoxSearch;

	/// <summary>
	/// labelSearch。
	/// </summary>
	private Label labelSearch;

	/// <summary>
	/// combo区域Filter。
	/// </summary>
	private ComboBox comboRegionFilter;

	/// <summary>
	/// label区域Filter。
	/// </summary>
	private Label labelRegionFilter;

	/// <summary>
	/// btn刷新。
	/// </summary>
	private Button btnRefresh;

	/// <summary>
	/// splitContainer1。
	/// </summary>
	private SplitContainer splitContainer1;

	/// <summary>
	/// panel封包列表。
	/// </summary>
	private Panel panelPacketList;

	/// <summary>
	/// listView封包s。
	/// </summary>
	private ListView listViewPackets;

	/// <summary>
	/// panel列表Bottom。
	/// </summary>
	private Panel panelListBottom;

	/// <summary>
	/// btn按下load。
	/// </summary>
	private Button btnDownload;

	/// <summary>
	/// label封包数量。
	/// </summary>
	private Label labelPacketCount;

	/// <summary>
	/// group框抬起load。
	/// </summary>
	private GroupBox groupBoxUpload;

	/// <summary>
	/// comboCross区域。
	/// </summary>
	private ComboBox comboCrossRegion;

	/// <summary>
	/// text框抬起loader。
	/// </summary>
	private TextBox textBoxUploader;

	/// <summary>
	/// text框Remark。
	/// </summary>
	private TextBox textBoxRemark;

	/// <summary>
	/// text框频道。
	/// </summary>
	private TextBox textBoxChannel;

	/// <summary>
	/// labelCross区域。
	/// </summary>
	private Label labelCrossRegion;

	/// <summary>
	/// label抬起loader。
	/// </summary>
	private Label labelUploader;

	/// <summary>
	/// labelRemark。
	/// </summary>
	private Label labelRemark;

	/// <summary>
	/// label频道。
	/// </summary>
	private Label labelChannel;

	/// <summary>
	/// btn抬起load封包。
	/// </summary>
	private Button btnUploadPacket;

	/// <summary>
	/// panelBottom。
	/// </summary>
	private Panel panelBottom;

	/// <summary>
	/// label状态。
	/// </summary>
	private Label labelStatus;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsFormsApp_ReadOnly.Window.CloudForm));
		this.panelTitleBar = new System.Windows.Forms.Panel();
		this.btnMinimize = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.labelTitle = new System.Windows.Forms.Label();
		this.panelFilters = new System.Windows.Forms.Panel();
		this.btnSearchByChannel = new System.Windows.Forms.Button();
		this.textBoxSearch = new System.Windows.Forms.TextBox();
		this.labelSearch = new System.Windows.Forms.Label();
		this.comboRegionFilter = new System.Windows.Forms.ComboBox();
		this.labelRegionFilter = new System.Windows.Forms.Label();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.splitContainer1 = new System.Windows.Forms.SplitContainer();
		this.panelPacketList = new System.Windows.Forms.Panel();
		this.listViewPackets = new System.Windows.Forms.ListView();
		this.panelListBottom = new System.Windows.Forms.Panel();
		this.btnUploadPacket = new System.Windows.Forms.Button();
		this.btnDownload = new System.Windows.Forms.Button();
		this.labelPacketCount = new System.Windows.Forms.Label();
		this.groupBoxUpload = new System.Windows.Forms.GroupBox();
		this.comboCrossRegion = new System.Windows.Forms.ComboBox();
		this.textBoxUploader = new System.Windows.Forms.TextBox();
		this.textBoxRemark = new System.Windows.Forms.TextBox();
		this.textBoxChannel = new System.Windows.Forms.TextBox();
		this.labelCrossRegion = new System.Windows.Forms.Label();
		this.labelUploader = new System.Windows.Forms.Label();
		this.labelRemark = new System.Windows.Forms.Label();
		this.labelChannel = new System.Windows.Forms.Label();
		this.panelBottom = new System.Windows.Forms.Panel();
		this.labelStatus = new System.Windows.Forms.Label();
		this.panelTitleBar.SuspendLayout();
		this.panelFilters.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
		this.splitContainer1.Panel1.SuspendLayout();
		this.splitContainer1.Panel2.SuspendLayout();
		this.splitContainer1.SuspendLayout();
		this.panelPacketList.SuspendLayout();
		this.panelListBottom.SuspendLayout();
		this.groupBoxUpload.SuspendLayout();
		this.panelBottom.SuspendLayout();
		base.SuspendLayout();
		this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		this.panelTitleBar.Controls.Add(this.btnMinimize);
		this.panelTitleBar.Controls.Add(this.btnClose);
		this.panelTitleBar.Controls.Add(this.labelTitle);
		this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
		this.panelTitleBar.Location = new System.Drawing.Point(0, 0);
		this.panelTitleBar.Name = "panelTitleBar";
		this.panelTitleBar.Size = new System.Drawing.Size(568, 40);
		this.panelTitleBar.TabIndex = 0;
		this.panelTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseDown);
		this.panelTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseMove);
		this.panelTitleBar.MouseUp += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseUp);
		this.btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
		this.btnMinimize.FlatAppearance.BorderSize = 0;
		this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(45, 45, 50);
		this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(70, 70, 75);
		this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnMinimize.Font = new System.Drawing.Font("Segoe UI Symbol", 10f, System.Drawing.FontStyle.Bold);
		this.btnMinimize.ForeColor = System.Drawing.Color.White;
		this.btnMinimize.Location = new System.Drawing.Point(492, 8);
		this.btnMinimize.Name = "btnMinimize";
		this.btnMinimize.Size = new System.Drawing.Size(32, 24);
		this.btnMinimize.TabIndex = 1;
		this.btnMinimize.Text = "–";
		this.btnMinimize.UseVisualStyleBackColor = false;
		this.btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.BackColor = System.Drawing.Color.Transparent;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(180, 15, 30);
		this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(232, 17, 35);
		this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnClose.Font = new System.Drawing.Font("Segoe UI Symbol", 9f, System.Drawing.FontStyle.Bold);
		this.btnClose.ForeColor = System.Drawing.Color.White;
		this.btnClose.Location = new System.Drawing.Point(528, 8);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(32, 24);
		this.btnClose.TabIndex = 2;
		this.btnClose.Text = "×";
		this.btnClose.UseVisualStyleBackColor = false;
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.labelTitle.AutoSize = true;
		this.labelTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold);
		this.labelTitle.ForeColor = System.Drawing.Color.White;
		this.labelTitle.Location = new System.Drawing.Point(16, 12);
		this.labelTitle.Name = "labelTitle";
		this.labelTitle.Size = new System.Drawing.Size(58, 19);
		this.labelTitle.TabIndex = 0;
		this.labelTitle.Text = "☁️ 云包";
		this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseDown);
		this.labelTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseMove);
		this.labelTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(panelTitleBar_MouseUp);
		this.panelFilters.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
		this.panelFilters.Controls.Add(this.btnSearchByChannel);
		this.panelFilters.Controls.Add(this.textBoxSearch);
		this.panelFilters.Controls.Add(this.labelSearch);
		this.panelFilters.Controls.Add(this.comboRegionFilter);
		this.panelFilters.Controls.Add(this.labelRegionFilter);
		this.panelFilters.Controls.Add(this.btnRefresh);
		this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
		this.panelFilters.Location = new System.Drawing.Point(0, 40);
		this.panelFilters.Name = "panelFilters";
		this.panelFilters.Size = new System.Drawing.Size(568, 67);
		this.panelFilters.TabIndex = 1;
		this.btnSearchByChannel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSearchByChannel.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
		this.btnSearchByChannel.FlatAppearance.BorderSize = 0;
		this.btnSearchByChannel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnSearchByChannel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnSearchByChannel.ForeColor = System.Drawing.Color.White;
		this.btnSearchByChannel.Location = new System.Drawing.Point(465, 20);
		this.btnSearchByChannel.Name = "btnSearchByChannel";
		this.btnSearchByChannel.Size = new System.Drawing.Size(85, 30);
		this.btnSearchByChannel.TabIndex = 7;
		this.btnSearchByChannel.Text = "🔍 搜索包";
		this.btnSearchByChannel.UseVisualStyleBackColor = false;
		this.btnSearchByChannel.Visible = false;
		this.btnSearchByChannel.Click += new System.EventHandler(btnSearchByChannel_Click);
		this.textBoxSearch.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBoxSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxSearch.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.textBoxSearch.ForeColor = System.Drawing.Color.White;
		this.textBoxSearch.Location = new System.Drawing.Point(320, 23);
		this.textBoxSearch.Name = "textBoxSearch";
		this.textBoxSearch.Size = new System.Drawing.Size(116, 23);
		this.textBoxSearch.TabIndex = 6;
		this.textBoxSearch.TextChanged += new System.EventHandler(textBoxSearch_TextChanged);
		this.labelSearch.AutoSize = true;
		this.labelSearch.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelSearch.ForeColor = System.Drawing.Color.White;
		this.labelSearch.Location = new System.Drawing.Point(245, 26);
		this.labelSearch.Name = "labelSearch";
		this.labelSearch.Size = new System.Drawing.Size(71, 17);
		this.labelSearch.TabIndex = 5;
		this.labelSearch.Text = "关键词搜索:";
		this.comboRegionFilter.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.comboRegionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboRegionFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboRegionFilter.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.comboRegionFilter.ForeColor = System.Drawing.Color.White;
		this.comboRegionFilter.Location = new System.Drawing.Point(165, 22);
		this.comboRegionFilter.Name = "comboRegionFilter";
		this.comboRegionFilter.Size = new System.Drawing.Size(60, 25);
		this.comboRegionFilter.TabIndex = 2;
		this.comboRegionFilter.SelectedIndexChanged += new System.EventHandler(comboRegionFilter_SelectedIndexChanged);
		this.labelRegionFilter.AutoSize = true;
		this.labelRegionFilter.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelRegionFilter.ForeColor = System.Drawing.Color.White;
		this.labelRegionFilter.Location = new System.Drawing.Point(130, 26);
		this.labelRegionFilter.Name = "labelRegionFilter";
		this.labelRegionFilter.Size = new System.Drawing.Size(35, 17);
		this.labelRegionFilter.TabIndex = 1;
		this.labelRegionFilter.Text = "跨区:";
		this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.btnRefresh.FlatAppearance.BorderSize = 0;
		this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnRefresh.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnRefresh.ForeColor = System.Drawing.Color.White;
		this.btnRefresh.Location = new System.Drawing.Point(20, 20);
		this.btnRefresh.Name = "btnRefresh";
		this.btnRefresh.Size = new System.Drawing.Size(90, 30);
		this.btnRefresh.TabIndex = 0;
		this.btnRefresh.Text = "🔄 刷新列表";
		this.btnRefresh.UseVisualStyleBackColor = false;
		this.btnRefresh.Click += new System.EventHandler(btnRefresh_Click);
		this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer1.Location = new System.Drawing.Point(0, 107);
		this.splitContainer1.Name = "splitContainer1";
		this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer1.Panel1.Controls.Add(this.panelPacketList);
		this.splitContainer1.Panel2.Controls.Add(this.groupBoxUpload);
		this.splitContainer1.Size = new System.Drawing.Size(568, 463);
		this.splitContainer1.SplitterDistance = 322;
		this.splitContainer1.TabIndex = 2;
		this.panelPacketList.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
		this.panelPacketList.Controls.Add(this.listViewPackets);
		this.panelPacketList.Controls.Add(this.panelListBottom);
		this.panelPacketList.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelPacketList.Location = new System.Drawing.Point(0, 0);
		this.panelPacketList.Name = "panelPacketList";
		this.panelPacketList.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
		this.panelPacketList.Size = new System.Drawing.Size(568, 322);
		this.panelPacketList.TabIndex = 0;
		this.listViewPackets.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.listViewPackets.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.listViewPackets.Dock = System.Windows.Forms.DockStyle.Fill;
		this.listViewPackets.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.listViewPackets.ForeColor = System.Drawing.Color.White;
		this.listViewPackets.FullRowSelect = true;
		this.listViewPackets.GridLines = true;
		this.listViewPackets.HideSelection = false;
		this.listViewPackets.Location = new System.Drawing.Point(12, 8);
		this.listViewPackets.Name = "listViewPackets";
		this.listViewPackets.Size = new System.Drawing.Size(544, 266);
		this.listViewPackets.TabIndex = 0;
		this.listViewPackets.UseCompatibleStateImageBehavior = false;
		this.listViewPackets.View = System.Windows.Forms.View.Details;
		this.listViewPackets.SelectedIndexChanged += new System.EventHandler(listViewPackets_SelectedIndexChanged);
		this.panelListBottom.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.panelListBottom.Controls.Add(this.btnUploadPacket);
		this.panelListBottom.Controls.Add(this.btnDownload);
		this.panelListBottom.Controls.Add(this.labelPacketCount);
		this.panelListBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panelListBottom.Location = new System.Drawing.Point(12, 274);
		this.panelListBottom.Name = "panelListBottom";
		this.panelListBottom.Size = new System.Drawing.Size(544, 40);
		this.panelListBottom.TabIndex = 1;
		this.btnUploadPacket.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnUploadPacket.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
		this.btnUploadPacket.FlatAppearance.BorderSize = 0;
		this.btnUploadPacket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnUploadPacket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnUploadPacket.ForeColor = System.Drawing.Color.Black;
		this.btnUploadPacket.Location = new System.Drawing.Point(362, 6);
		this.btnUploadPacket.Name = "btnUploadPacket";
		this.btnUploadPacket.Size = new System.Drawing.Size(85, 28);
		this.btnUploadPacket.TabIndex = 2;
		this.btnUploadPacket.Text = "☁️ 上传包";
		this.btnUploadPacket.UseVisualStyleBackColor = false;
		this.btnUploadPacket.Click += new System.EventHandler(btnUploadPacket_Click);
		this.btnDownload.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnDownload.BackColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.btnDownload.FlatAppearance.BorderSize = 0;
		this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnDownload.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnDownload.ForeColor = System.Drawing.Color.White;
		this.btnDownload.Location = new System.Drawing.Point(453, 6);
		this.btnDownload.Name = "btnDownload";
		this.btnDownload.Size = new System.Drawing.Size(85, 28);
		this.btnDownload.TabIndex = 1;
		this.btnDownload.Text = "⬇️ 下载包";
		this.btnDownload.UseVisualStyleBackColor = false;
		this.btnDownload.Click += new System.EventHandler(btnDownload_Click);
		this.labelPacketCount.AutoSize = true;
		this.labelPacketCount.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelPacketCount.ForeColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.labelPacketCount.Location = new System.Drawing.Point(10, 12);
		this.labelPacketCount.Name = "labelPacketCount";
		this.labelPacketCount.Size = new System.Drawing.Size(71, 17);
		this.labelPacketCount.TabIndex = 0;
		this.labelPacketCount.Text = "显示 0 个包";
		this.groupBoxUpload.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
		this.groupBoxUpload.Controls.Add(this.btnUploadPacket);
		this.groupBoxUpload.Controls.Add(this.textBoxChannel);
		this.groupBoxUpload.Controls.Add(this.textBoxRemark);
		this.groupBoxUpload.Controls.Add(this.textBoxUploader);
		this.groupBoxUpload.Controls.Add(this.comboCrossRegion);
		this.groupBoxUpload.Controls.Add(this.labelChannel);
		this.groupBoxUpload.Controls.Add(this.labelRemark);
		this.groupBoxUpload.Controls.Add(this.labelUploader);
		this.groupBoxUpload.Controls.Add(this.labelCrossRegion);
		this.groupBoxUpload.Dock = System.Windows.Forms.DockStyle.Fill;
		this.groupBoxUpload.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.groupBoxUpload.ForeColor = System.Drawing.Color.White;
		this.groupBoxUpload.Location = new System.Drawing.Point(0, 0);
		this.groupBoxUpload.Name = "groupBoxUpload";
		this.groupBoxUpload.Size = new System.Drawing.Size(568, 137);
		this.groupBoxUpload.TabIndex = 0;
		this.groupBoxUpload.TabStop = false;
		this.groupBoxUpload.Text = "☁️ 上传云包";
		this.comboCrossRegion.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.comboCrossRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboCrossRegion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboCrossRegion.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.comboCrossRegion.ForeColor = System.Drawing.Color.White;
		this.comboCrossRegion.FormattingEnabled = true;
		this.comboCrossRegion.Items.AddRange(new object[8] { "跨一", "跨二", "跨三", "跨四", "跨五", "跨六", "跨七", "跨八" });
		this.comboCrossRegion.Location = new System.Drawing.Point(80, 25);
		this.comboCrossRegion.Name = "comboCrossRegion";
		this.comboCrossRegion.Size = new System.Drawing.Size(100, 25);
		this.comboCrossRegion.TabIndex = 0;
		this.textBoxUploader.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBoxUploader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxUploader.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.textBoxUploader.ForeColor = System.Drawing.Color.White;
		this.textBoxUploader.Location = new System.Drawing.Point(280, 25);
		this.textBoxUploader.Name = "textBoxUploader";
		this.textBoxUploader.Size = new System.Drawing.Size(120, 23);
		this.textBoxUploader.TabIndex = 1;
		this.textBoxRemark.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBoxRemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxRemark.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.textBoxRemark.ForeColor = System.Drawing.Color.White;
		this.textBoxRemark.Location = new System.Drawing.Point(80, 60);
		this.textBoxRemark.Name = "textBoxRemark";
		this.textBoxRemark.Size = new System.Drawing.Size(320, 23);
		this.textBoxRemark.TabIndex = 2;
		this.textBoxChannel.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBoxChannel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxChannel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.textBoxChannel.ForeColor = System.Drawing.Color.White;
		this.textBoxChannel.Location = new System.Drawing.Point(80, 95);
		this.textBoxChannel.Name = "textBoxChannel";
		this.textBoxChannel.Size = new System.Drawing.Size(320, 23);
		this.textBoxChannel.TabIndex = 3;
		this.labelCrossRegion.AutoSize = true;
		this.labelCrossRegion.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelCrossRegion.ForeColor = System.Drawing.Color.White;
		this.labelCrossRegion.Location = new System.Drawing.Point(20, 28);
		this.labelCrossRegion.Name = "labelCrossRegion";
		this.labelCrossRegion.Size = new System.Drawing.Size(35, 17);
		this.labelCrossRegion.TabIndex = 4;
		this.labelCrossRegion.Text = "跨区:";
		this.labelUploader.AutoSize = true;
		this.labelUploader.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelUploader.ForeColor = System.Drawing.Color.White;
		this.labelUploader.Location = new System.Drawing.Point(220, 28);
		this.labelUploader.Name = "labelUploader";
		this.labelUploader.Size = new System.Drawing.Size(47, 17);
		this.labelUploader.TabIndex = 5;
		this.labelUploader.Text = "上传人:";
		this.labelRemark.AutoSize = true;
		this.labelRemark.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelRemark.ForeColor = System.Drawing.Color.White;
		this.labelRemark.Location = new System.Drawing.Point(20, 63);
		this.labelRemark.Name = "labelRemark";
		this.labelRemark.Size = new System.Drawing.Size(35, 17);
		this.labelRemark.TabIndex = 6;
		this.labelRemark.Text = "备注:";
		this.labelChannel.AutoSize = true;
		this.labelChannel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelChannel.ForeColor = System.Drawing.Color.White;
		this.labelChannel.Location = new System.Drawing.Point(20, 98);
		this.labelChannel.Name = "labelChannel";
		this.labelChannel.Size = new System.Drawing.Size(35, 17);
		this.labelChannel.TabIndex = 7;
		this.labelChannel.Text = "频道:";
		this.btnUploadPacket.BackColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.btnUploadPacket.FlatAppearance.BorderSize = 0;
		this.btnUploadPacket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnUploadPacket.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold);
		this.btnUploadPacket.ForeColor = System.Drawing.Color.White;
		this.btnUploadPacket.Location = new System.Drawing.Point(420, 25);
		this.btnUploadPacket.Name = "btnUploadPacket";
		this.btnUploadPacket.Size = new System.Drawing.Size(120, 30);
		this.btnUploadPacket.TabIndex = 8;
		this.btnUploadPacket.Text = "☁️ 上传包";
		this.btnUploadPacket.UseVisualStyleBackColor = false;
		this.btnUploadPacket.Click += new System.EventHandler(btnUploadPacket_Click);
		this.panelBottom.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.panelBottom.Controls.Add(this.labelStatus);
		this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.panelBottom.Location = new System.Drawing.Point(0, 570);
		this.panelBottom.Name = "panelBottom";
		this.panelBottom.Size = new System.Drawing.Size(568, 30);
		this.panelBottom.TabIndex = 3;
		this.labelStatus.AutoSize = true;
		this.labelStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(255, 66, 77);
		this.labelStatus.Location = new System.Drawing.Point(10, 8);
		this.labelStatus.Name = "labelStatus";
		this.labelStatus.Size = new System.Drawing.Size(56, 17);
		this.labelStatus.TabIndex = 0;
		this.labelStatus.Text = "准备就绪";
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
		base.ClientSize = new System.Drawing.Size(568, 600);
		base.Controls.Add(this.splitContainer1);
		base.Controls.Add(this.panelBottom);
		base.Controls.Add(this.panelFilters);
		base.Controls.Add(this.panelTitleBar);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "CloudForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.panelTitleBar.ResumeLayout(false);
		this.panelTitleBar.PerformLayout();
		this.panelFilters.ResumeLayout(false);
		this.panelFilters.PerformLayout();
		this.splitContainer1.Panel1.ResumeLayout(false);
		this.splitContainer1.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
		this.splitContainer1.ResumeLayout(false);
		this.panelPacketList.ResumeLayout(false);
		this.panelListBottom.ResumeLayout(false);
		this.panelListBottom.PerformLayout();
		this.groupBoxUpload.ResumeLayout(false);
		this.panelBottom.ResumeLayout(false);
		this.panelBottom.PerformLayout();
		base.ResumeLayout(false);
	}
}
