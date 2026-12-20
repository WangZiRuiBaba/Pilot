using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 云数据包窗体
/// 提供云端数据包的浏览、搜索、下载、上传等功能
/// </summary>
public partial class CloudForm : Form
{
	/// <summary>
	/// 云数据包信息类
	/// 存储云端数据包的所有信息
	/// </summary>
	public class CloudPacketInfo
	{
		/// <summary>
		/// 数据包名称
		/// </summary>
		public string PacketName { get; set; } = "";

		/// <summary>
		/// 区域
		/// </summary>
		public string Region { get; set; } = "";

		/// <summary>
		/// 分类
		/// </summary>
		public string Category { get; set; } = "";

		/// <summary>
		/// 功能类型
		/// </summary>
		public string FunctionType { get; set; } = "";

		/// <summary>
		/// 数据方向（发送/接收）
		/// </summary>
		public string Direction { get; set; } = "";

		/// <summary>
		/// 数据大小
		/// </summary>
		public string DataSize { get; set; } = "";

		/// <summary>
		/// 上传者
		/// </summary>
		public string Uploader { get; set; } = "";

		/// <summary>
		/// 上传时间
		/// </summary>
		public string UploadTime { get; set; } = "";

		/// <summary>
		/// 数据包字节数组
		/// </summary>
		public byte[] PacketData { get; set; } = new byte[0];
	}

	/// <summary>
	/// 是否正在拖拽窗体
	/// </summary>
	private bool isDragging;

	/// <summary>
	/// 拖拽起始点坐标
	/// </summary>
	private Point dragStartPoint = Point.Empty;

	/// <summary>
	/// 所有数据包列表
	/// </summary>
	private List<CloudPacketInfo> _allPackets = new List<CloudPacketInfo>();

	/// <summary>
	/// 过滤后的数据包列表
	/// </summary>
	private List<CloudPacketInfo> _filteredPackets = new List<CloudPacketInfo>();

	/// <summary>
	/// 刷新定时器
	/// </summary>
	private Timer _refreshTimer;

	/// <summary>
	/// 当前频道功能
	/// </summary>
	private string _currentChannelFeature;

	/// <summary>
	/// 当前状态文本
	/// </summary>
	private string currentStatus = "准备就绪";

	public CloudForm()
	{
		InitializeComponent();
		InitializeForm();
	}

	public CloudForm(string channelFeature)
		: this()
	{
		_currentChannelFeature = channelFeature;
		if (!string.IsNullOrEmpty(_currentChannelFeature) && _currentChannelFeature != "00 00 00 00")
		{
			btnSearchByChannel.Visible = true;
			btnSearchByChannel.Text = "搜索频道包 (" + _currentChannelFeature + ")";
		}
	}

	/// <summary>
	/// 初始化ialize窗体。
	/// </summary>
	private void InitializeForm()
	{
		SetWindowStyle();
		LogMessage("\n🚀 云包社区启动，正在初始化...", Color.LimeGreen);
		InitializeSystem();
		LogMessage("✅ 云包社区初始化完成", Color.LimeGreen);
	}

	/// <summary>
	/// 设置窗口Style。
	/// </summary>
	private void SetWindowStyle()
	{
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Size = new Size(568, 600);
		BackColor = Color.FromArgb(32, 32, 36);
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
	}

	/// <summary>
	/// 初始化ializeSystem。
	/// </summary>
	private void InitializeSystem()
	{
		try
		{
			InitializeTimer();
			InitializeListView();
			InitializeFilters();
			InitializeUploadForm();
			LoadTestData();
			LoadPacketsAsync();
			UpdateStatusDisplay();
		}
		catch (Exception ex)
		{
			LogMessage("❌ 初始化失败: " + ex.Message, Color.Red);
		}
	}

	/// <summary>
	/// 初始化ialize时间r。
	/// </summary>
	private void InitializeTimer()
	{
		_refreshTimer = new Timer
		{
			Interval = 30000,
			Enabled = true
		};
		_refreshTimer.Tick += delegate
		{
			LoadPacketsAsync();
		};
	}

	/// <summary>
	/// 初始化ialize列表View。
	/// </summary>
	private void InitializeListView()
	{
		listViewPackets.View = View.Details;
		listViewPackets.FullRowSelect = true;
		listViewPackets.GridLines = true;
		listViewPackets.CheckBoxes = true;
		listViewPackets.MultiSelect = true;
		listViewPackets.Columns.Add("包名称", 180);
		listViewPackets.Columns.Add("跨区", 80);
		listViewPackets.Columns.Add("分类", 80);
		listViewPackets.Columns.Add("功能类型", 100);
		listViewPackets.Columns.Add("方向", 60);
		listViewPackets.Columns.Add("大小", 80);
		listViewPackets.Columns.Add("上传人", 120);
		listViewPackets.Columns.Add("上传时间", 140);
	}

	/// <summary>
	/// 初始化ializeFilters。
	/// </summary>
	private void InitializeFilters()
	{
		ComboBox.ObjectCollection items = comboRegionFilter.Items;
		object[] items2 = new string[9] { "全部", "跨一", "跨二", "跨三", "跨四", "跨五", "跨六", "跨七", "跨八" };
		items.AddRange(items2);
		comboRegionFilter.SelectedIndex = 0;
	}

	/// <summary>
	/// 加载Test数据。
	/// </summary>
	private void LoadTestData()
	{
		_allPackets.Clear();
		_allPackets.Add(new CloudPacketInfo
		{
			PacketName = "测试包1",
			Region = "跨一",
			Category = "功能包",
			FunctionType = "账号",
			Direction = "发送",
			DataSize = "1.2KB",
			Uploader = "测试用户1",
			UploadTime = "12-25 14:30"
		});
		_allPackets.Add(new CloudPacketInfo
		{
			PacketName = "技能包示例",
			Region = "跨二",
			Category = "技能包",
			FunctionType = "技能",
			Direction = "接收",
			DataSize = "2.5KB",
			Uploader = "测试用户2",
			UploadTime = "12-25 15:45"
		});
		_allPackets.Add(new CloudPacketInfo
		{
			PacketName = "CD清除器",
			Region = "跨三",
			Category = "CD包",
			FunctionType = "冷却",
			Direction = "发送",
			DataSize = "800B",
			Uploader = "测试用户3",
			UploadTime = "12-25 16:20"
		});
		RefreshPacketList();
	}

	/// <summary>
	/// 加载封包s异步。
	/// </summary>
	private void LoadPacketsAsync()
	{
		LogMessage("🔄 正在刷新云包列表...", Color.Blue);
	}

	/// <summary>
	/// 刷新封包列表。
	/// </summary>
	private void RefreshPacketList()
	{
		listViewPackets.Items.Clear();
		_filteredPackets = new List<CloudPacketInfo>(_allPackets);
		ApplyFilters();
		foreach (CloudPacketInfo filteredPacket in _filteredPackets)
		{
			ListViewItem listViewItem = new ListViewItem(filteredPacket.PacketName);
			listViewItem.SubItems.Add(filteredPacket.Region);
			listViewItem.SubItems.Add(filteredPacket.Category);
			listViewItem.SubItems.Add(filteredPacket.FunctionType);
			listViewItem.SubItems.Add(filteredPacket.Direction);
			listViewItem.SubItems.Add(filteredPacket.DataSize);
			listViewItem.SubItems.Add(filteredPacket.Uploader);
			listViewItem.SubItems.Add(filteredPacket.UploadTime);
			listViewItem.Tag = filteredPacket;
			listViewPackets.Items.Add(listViewItem);
		}
		labelPacketCount.Text = $"显示 {_filteredPackets.Count} 个包";
	}

	/// <summary>
	/// 应用Filters。
	/// </summary>
	private void ApplyFilters()
	{
		List<CloudPacketInfo> list = new List<CloudPacketInfo>(_allPackets);
		if (comboRegionFilter.SelectedItem?.ToString() != "全部")
		{
			string selectedRegion = comboRegionFilter.SelectedItem?.ToString();
			list = list.FindAll((CloudPacketInfo p) => p.Region == selectedRegion);
		}
		if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
		{
			string keyword = textBoxSearch.Text.ToLower();
			list = list.FindAll((CloudPacketInfo p) => p.PacketName.ToLower().Contains(keyword) || p.Category.ToLower().Contains(keyword) || p.FunctionType.ToLower().Contains(keyword));
		}
		_filteredPackets = list;
	}

	/// <summary>
	/// 更新状态Display。
	/// </summary>
	private void UpdateStatusDisplay()
	{
		if (labelStatus != null)
		{
			labelStatus.Text = currentStatus;
		}
	}

	/// <summary>
	/// 日志消息。
	/// </summary>
	private void LogMessage(string message, Color color)
	{
	}

	/// <summary>
	/// 在窗体Closing。
	/// </summary>
	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		LogMessage("💼 云包社区窗口已关闭", Color.Orange);
		if (_refreshTimer != null)
		{
			_refreshTimer.Stop();
			_refreshTimer.Dispose();
		}
		base.OnFormClosing(e);
	}

	/// <summary>
	/// panel标题栏_鼠标按下。
	/// </summary>
	private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isDragging = true;
			dragStartPoint = e.Location;
		}
	}

	/// <summary>
	/// panel标题栏_鼠标移动。
	/// </summary>
	private void panelTitleBar_MouseMove(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			Point location = base.Location;
			location.X += e.X - dragStartPoint.X;
			location.Y += e.Y - dragStartPoint.Y;
			base.Location = location;
		}
	}

	/// <summary>
	/// panel标题栏_鼠标抬起。
	/// </summary>
	private void panelTitleBar_MouseUp(object sender, MouseEventArgs e)
	{
		isDragging = false;
	}

	/// <summary>
	/// btn关闭_点击。
	/// </summary>
	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	/// <summary>
	/// btn最小imize_点击。
	/// </summary>
	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	/// <summary>
	/// btn刷新_点击。
	/// </summary>
	private void btnRefresh_Click(object sender, EventArgs e)
	{
		LogMessage("🔄 手动刷新列表", Color.Blue);
		LoadPacketsAsync();
		RefreshPacketList();
	}

	/// <summary>
	/// btnSearch按频道_点击。
	/// </summary>
	private void btnSearchByChannel_Click(object sender, EventArgs e)
	{
		LogMessage("🔍 按频道搜索: " + _currentChannelFeature, Color.Blue);
	}

	/// <summary>
	/// btn抬起load封包_点击。
	/// </summary>
	private void btnUploadPacket_Click(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(textBoxUploader.Text))
			{
				MessageBox.Show("请输入上传人姓名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				textBoxUploader.Focus();
				return;
			}
			if (string.IsNullOrWhiteSpace(textBoxRemark.Text))
			{
				MessageBox.Show("请输入包备注信息", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				textBoxRemark.Focus();
				return;
			}
			if (string.IsNullOrWhiteSpace(textBoxChannel.Text))
			{
				MessageBox.Show("请输入频道信息", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				textBoxChannel.Focus();
				return;
			}
			if (comboCrossRegion.SelectedIndex == -1)
			{
				MessageBox.Show("请选择跨区", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				comboCrossRegion.Focus();
				return;
			}
			if (listViewPackets.SelectedItems.Count == 0)
			{
				MessageBox.Show("请先选择要上传的数据包", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (!(listViewPackets.SelectedItems[0].Tag is CloudPacketInfo cloudPacketInfo))
			{
				MessageBox.Show("无法获取选中的数据包信息", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			var uploadInfo = new
			{
				PacketName = cloudPacketInfo.PacketName,
				CrossRegion = comboCrossRegion.Text,
				Uploader = textBoxUploader.Text.Trim(),
				Remark = textBoxRemark.Text.Trim(),
				Channel = textBoxChannel.Text.Trim(),
				PacketData = cloudPacketInfo.PacketData,
				UploadTime = DateTime.Now
			};
			if (UploadPacketToCloud(uploadInfo))
			{
				LogMessage("✅ 成功上传云包: " + cloudPacketInfo.PacketName, Color.Green);
				MessageBox.Show("云包 " + cloudPacketInfo.PacketName + " 上传成功！", "上传成功", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				ClearUploadForm();
			}
			else
			{
				LogMessage("❌ 上传云包失败: " + cloudPacketInfo.PacketName, Color.Red);
				MessageBox.Show("上传失败，请检查网络连接或稍后重试", "上传失败", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		catch (Exception ex)
		{
			LogMessage("❌ 上传云包异常: " + ex.Message, Color.Red);
			MessageBox.Show("上传过程中发生错误: " + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// btn按下load_点击。
	/// </summary>
	private void btnDownload_Click(object sender, EventArgs e)
	{
		if (listViewPackets.SelectedItems.Count == 0)
		{
			MessageBox.Show("请选择要下载的数据包", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			LogMessage("⬇️ 下载数据包: " + (listViewPackets.SelectedItems[0].Tag as CloudPacketInfo)?.PacketName, Color.Green);
		}
	}

	/// <summary>
	/// combo区域Filter_选中序号变更。
	/// </summary>
	private void comboRegionFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		RefreshPacketList();
	}

	/// <summary>
	/// combo抬起loaderFilter_选中序号变更。
	/// </summary>
	private void comboUploaderFilter_SelectedIndexChanged(object sender, EventArgs e)
	{
		RefreshPacketList();
	}

	/// <summary>
	/// text框Search_文本变更。
	/// </summary>
	private void textBoxSearch_TextChanged(object sender, EventArgs e)
	{
		RefreshPacketList();
	}

	/// <summary>
	/// listView封包s_选中序号变更。
	/// </summary>
	private void listViewPackets_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listViewPackets.SelectedItems.Count > 0)
		{
			_ = listViewPackets.SelectedItems[0].Tag is CloudPacketInfo;
		}
	}

	/// <summary>
	/// 抬起load封包到Cloud。
	/// </summary>
	private bool UploadPacketToCloud(dynamic uploadInfo)
	{
		try
		{
			LogMessage($"🔄 正在上传云包: {(object)uploadInfo.PacketName}", Color.Blue);
			LogMessage($"   跨区: {(object)uploadInfo.CrossRegion}", Color.White);
			LogMessage($"   上传人: {(object)uploadInfo.Uploader}", Color.White);
			LogMessage($"   备注: {(object)uploadInfo.Remark}", Color.White);
			LogMessage($"   频道: {(object)uploadInfo.Channel}", Color.White);
			LogMessage($"   数据大小: {(object)(uploadInfo.PacketData?.Length ?? ((object)0))} 字节", Color.White);
			return true;
		}
		catch (Exception ex)
		{
			LogMessage("❌ 上传云包异常: " + ex.Message, Color.Red);
			return false;
		}
	}

	/// <summary>
	/// 清空抬起load窗体。
	/// </summary>
	private void ClearUploadForm()
	{
		comboCrossRegion.SelectedIndex = -1;
		textBoxUploader.Clear();
		textBoxRemark.Clear();
		textBoxChannel.Clear();
	}

	/// <summary>
	/// 初始化ialize抬起load窗体。
	/// </summary>
	private void InitializeUploadForm()
	{
		comboCrossRegion.SelectedIndex = 0;
		textBoxUploader.Text = "";
		textBoxRemark.Text = "";
		textBoxChannel.Text = "";
		textBoxUploader.TextChanged += delegate
		{
			ValidateUploadForm();
		};
		textBoxRemark.TextChanged += delegate
		{
			ValidateUploadForm();
		};
		textBoxChannel.TextChanged += delegate
		{
			ValidateUploadForm();
		};
		comboCrossRegion.SelectedIndexChanged += delegate
		{
			ValidateUploadForm();
		};
	}

	/// <summary>
	/// 虚拟地址lidate抬起load窗体。
	/// </summary>
	private void ValidateUploadForm()
	{
		bool flag = !string.IsNullOrWhiteSpace(textBoxUploader.Text) && !string.IsNullOrWhiteSpace(textBoxRemark.Text) && !string.IsNullOrWhiteSpace(textBoxChannel.Text) && comboCrossRegion.SelectedIndex != -1;
		btnUploadPacket.Enabled = flag;
		if (flag)
		{
			btnUploadPacket.BackColor = Color.FromArgb(0, 122, 255);
			btnUploadPacket.Text = "☁️ 上传包";
		}
		else
		{
			btnUploadPacket.BackColor = Color.FromArgb(64, 64, 64);
			btnUploadPacket.Text = "☁️ 上传包 (请填写完整信息)";
		}
	}
}
