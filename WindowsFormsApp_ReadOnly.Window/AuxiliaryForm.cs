using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window
{
	/// <summary>
	/// 辅助功能窗口（高危功能开关集合）。
	/// <para>
	/// 语义来源：WeChat6.16 混淆类型 <c>_76B88DAD</c>（20 控件，382×187）。
	/// 混淆名 → 语义名对照：
	/// <list type="bullet">
	/// <item><c>F400483C</c> → <see cref="InitializeComponent"/></item>
	/// <item><c>_3E8D7937</c> → <see cref="LoadSettings"/></item>
	/// <item><c>_48B97DBB</c> → <see cref="FadeIn"/></item>
	/// <item><c>SkillForm_Load</c>（反编译残留名）→ <see cref="AuxiliaryForm_Load"/></item>
	/// <item><c>_9F34F000</c> → <see cref="AutoApplySavedSettings"/></item>
	/// <item><c>_0B853D3F</c> → <see cref="ApplyDreamDress"/></item>
	/// <item><c>_60AA8084</c> → <see cref="dragging"/></item>
	/// <item><c>_5D18ACA3</c> → <see cref="dragOffset"/></item>
	/// <item><c>_820483B5</c> → <see cref="settingsForm"/></item>
	/// <item><c>_6FBCE730</c> → <see cref="loadingSettings"/></item>
	/// <item><c>_9B0E292B</c> → <see cref="components"/></item>
	/// <item><c>CB2BDDAA</c> → 淡入用 Timer 闭包（已内联到 <see cref="FadeIn"/>）</item>
	/// </list>
	/// </para>
	/// <para>
	/// 后端接线：倍攻/锁定无色/锁定耐久/变速/无限聚物 全部走 <see cref="DRV"/> 实例，
	/// 配置项走 <see cref="Config"/> 静态字段并同步落盘 <see cref="AppConfig"/>。
	/// 梦幻换装的执行端（装备槽读写 + 原装备记录 + 异步换装）尚未移植，见 <see cref="ApplyDreamDress"/>。
	/// </para>
	/// </summary>
	public partial class AuxiliaryForm : Form
	{
		/// <summary>标题栏拖动状态。</summary>
		internal bool dragging;

		/// <summary>标题栏拖动起始点。</summary>
		internal Point dragOffset = new Point(0, 0);

		/// <summary>打开本窗口的设置窗体（关闭时用于回调，可为 null）。</summary>
		internal SettingForm settingsForm;

		/// <summary>是否正在批量载入配置（期间不触发联动逻辑）。</summary>
		internal bool loadingSettings;

		/// <summary>
		/// 构造辅助功能窗口。
		/// </summary>
		/// <param name="settingsForm">打开本窗口的设置窗体（原实现会在关闭时回调其空方法，可为 null）。</param>
		public AuxiliaryForm(SettingForm settingsForm = null)
		{
			InitializeComponent();
			this.settingsForm = settingsForm;
			FormTitle.SetWindowTitleWithLabels(this, "辅助功能", "lblTitle");
			string baseAddress = QPNative.GetVars("BaseAddress_0");
			Address.UpdateAddress1(baseAddress);
			Address.UpdateAddress2(baseAddress);
		}

		/// <summary>
		/// 辅助窗体_加载。
		/// </summary>
		internal void AuxiliaryForm_Load(object sender, EventArgs e)
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
			LoadSettings();
			FadeIn();
		}

		/// <summary>
		/// 从配置文件读取全部开关状态。
		/// </summary>
		internal void LoadSettings()
		{
			loadingSettings = true;
			AppConfig config = AppConfig.Instance;
			chkDragonRobe.Checked = config.ReadValue("chkDragonRobe", false);
			chkAttack.Checked = config.ReadValue("chkAttack", false);
			txtMultiple.Text = config.ReadValue("txtMultiple", "1");
			chkPenetrate.Checked = config.ReadValue("chkPenetrate", false);
			chkLockLoss.Checked = config.ReadValue("chkLockLoss", false);
			chkLockMaterial.Checked = config.ReadValue("chkLockMaterial", false);
			chkSpeed.Checked = config.ReadValue("chkSpeed", false);
			txtSpeed.Text = config.ReadValue("txtSpeed", "1");
			chkSpeedTown.Checked = config.ReadValue("chkSpeedTown", false);
			chkGather.Checked = config.ReadValue("chkGather", false);
			chkNoInjury.Checked = config.ReadValue("chkNoInjury", false);
			chkDreamDress.Checked = config.ReadValue("chkDreamDress", false);
			int setIndex = config.ReadValue("cmbDreamDressSet", 0);
			cmbDreamDressSet.SelectedIndex = ((setIndex >= 0 && setIndex < cmbDreamDressSet.Items.Count) ? setIndex : 0);
			loadingSettings = false;
		}

		/// <summary>
		/// panelHeader_鼠标按下。
		/// </summary>
		internal void panelHeader_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				dragging = true;
				dragOffset = new Point(e.X, e.Y);
			}
		}

		/// <summary>
		/// panelHeader_鼠标移动。
		/// </summary>
		internal void panelHeader_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				Point screenPoint = PointToScreen(e.Location);
				base.Location = new Point(screenPoint.X - dragOffset.X, screenPoint.Y - dragOffset.Y);
			}
		}

		/// <summary>
		/// panelHeader_鼠标抬起。
		/// </summary>
		internal void panelHeader_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		/// <summary>
		/// btn最小imize_点击。
		/// </summary>
		internal void btnMinimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		/// <summary>
		/// btn关闭_点击。
		/// </summary>
		internal void btnClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		/// <summary>
		/// 淡入动画（20ms 一跳，透明度 +0.05）。
		/// </summary>
		internal void FadeIn()
		{
			base.Opacity = 0.0;
			Timer timer = new Timer();
			timer.Interval = 20;
			timer.Tick += delegate
			{
				if (base.Opacity < 1.0)
				{
					base.Opacity += 0.05;
				}
				else
				{
					base.Opacity = 1.0;
					timer.Stop();
					timer.Dispose();
				}
			};
			timer.Start();
		}

		/// <summary>
		/// 在窗体Closing。
		/// </summary>
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			// 原实现调用 SettingForm 上的空方法 _26834C15()（无副作用），此处不做等价调用。
			base.OnFormClosing(e);
		}

		/// <summary>
		/// 确保已绑定 DNF 进程（对应原 <c>_6B9749A3._48211588("DNF.exe")</c>）。
		/// </summary>
		internal static bool EnsureGameProcess()
		{
			return DRV.Instance.SetProcess("DNF.exe");
		}

		/// <summary>
		/// chk龙袍披风_点击。
		/// </summary>
		internal void chkDragonRobe_Click(object sender, EventArgs e)
		{
			Global.g_DragonRobe = chkDragonRobe.Checked;
			AppConfig.Instance.WriteValue("chkDragonRobe", chkDragonRobe.Checked);
		}

		/// <summary>
		/// chk攻击_点击。
		/// </summary>
		internal void chkAttack_Click(object sender, EventArgs e)
		{
			if (chkAttack.Checked)
			{
				if (string.IsNullOrWhiteSpace(txtMultiple.Text) || !int.TryParse(txtMultiple.Text, out int multiple))
				{
					Log.ToMainInfo("倍攻倍数必须是有效数字！");
					chkAttack.Checked = false;
					return;
				}
				if (!EnsureGameProcess())
				{
					chkAttack.Checked = false;
					return;
				}
				float value = (float)multiple * 0.001f;
				if (DRV.Instance.WriteFloat(Address.副本三速, value))
				{
					Log.ToMainInfo($"开启三速倍攻{multiple}倍成功！");
				}
				else
				{
					Log.ToMainInfo("开启三速倍攻失败！");
					chkAttack.Checked = false;
				}
			}
			else
			{
				if (!EnsureGameProcess())
				{
					return;
				}
				DRV.Instance.WriteFloat(Address.副本三速, 0.001f);
			}
			AppConfig.Instance.WriteValue("chkAttack", chkAttack.Checked);
			AppConfig.Instance.WriteValue("txtMultiple", txtMultiple.Text);
		}

		/// <summary>
		/// chkNo在jury_勾选变更。
		/// </summary>
		internal void chkNoInjury_CheckedChanged(object sender, EventArgs e)
		{
			Global.g_NoInjury = chkNoInjury.Checked;
			AppConfig.Instance.WriteValue("chkNoInjury", chkNoInjury.Checked);
		}

		/// <summary>
		/// chk穿透_点击。
		/// </summary>
		internal void chkPenetrate_Click(object sender, EventArgs e)
		{
			Global.g_Penetrate = chkPenetrate.Checked;
			AppConfig.Instance.WriteValue("chkPenetrate", chkPenetrate.Checked);
		}

		/// <summary>
		/// chk锁材料_点击。
		/// </summary>
		internal void chkLockMaterial_Click(object sender, EventArgs e)
		{
			if (chkLockMaterial.Checked)
			{
				if (!EnsureGameProcess())
				{
					return;
				}
				if (DRV.Instance.WriteBytes(Address.锁定无色, new byte[2] { 15, 132 }))
				{
					Log.ToMainInfo("开启锁定无色成功！");
				}
				else
				{
					Log.ToMainInfo("开启锁定无色失败！");
				}
			}
			AppConfig.Instance.WriteValue("chkLockMaterial", chkLockMaterial.Checked);
		}

		/// <summary>
		/// chk锁Loss_点击。
		/// </summary>
		internal void chkLockLoss_Click(object sender, EventArgs e)
		{
			if (chkLockLoss.Checked)
			{
				if (!EnsureGameProcess())
				{
					return;
				}
				if (DRV.Instance.WriteBytes(Address.锁定耐久, new byte[2] { 15, 133 }))
				{
					Log.ToMainInfo("开启锁定耐久成功！");
				}
				else
				{
					Log.ToMainInfo("开启锁定耐久失败！");
				}
			}
			AppConfig.Instance.WriteValue("chkLockLoss", chkLockLoss.Checked);
		}

		/// <summary>
		/// chk速度_点击。
		/// </summary>
		internal void chkSpeed_Click(object sender, EventArgs e)
		{
			if (chkSpeed.Checked)
			{
				if (string.IsNullOrWhiteSpace(txtSpeed.Text) || !int.TryParse(txtSpeed.Text, out int speed))
				{
					Log.ToMainInfo("变速倍数必须是有效数字！");
					chkSpeed.Checked = false;
					return;
				}
				Config.g_SpeedMultiplier = speed;
			}
			Config.g_Speed = chkSpeed.Checked;
			Config.g_SpeedTown = chkSpeedTown.Checked;
			AppConfig.Instance.WriteValue("chkSpeed", chkSpeed.Checked);
			AppConfig.Instance.WriteValue("txtSpeed", txtSpeed.Text);
			AppConfig.Instance.WriteValue("chkSpeedTown", chkSpeedTown.Checked);
			if (EnsureGameProcess())
			{
				SpeedHack.Apply();
				Log.ToMainInfo(Config.g_Speed ? $"开启变速{Config.g_SpeedMultiplier}倍成功！" : "变速已关闭，恢复默认速度");
			}
		}

		/// <summary>
		/// chkGather_点击。
		/// </summary>
		internal void chkGather_Click(object sender, EventArgs e)
		{
			if (chkGather.Checked)
			{
				if (!EnsureGameProcess())
				{
					return;
				}
				if (DRV.Instance.WriteBytes(Address.独家Hook聚物, new byte[10] { 199, 135, 236, 1, 1, 0, 0, 0, 0, 0 }))
				{
					Global.g_Gather = true;
					Log.ToMainInfo("开启无限聚物成功！");
				}
				else
				{
					Global.g_Gather = false;
					Log.ToMainInfo("开启无限聚物失败！");
				}
			}
			AppConfig.Instance.WriteValue("chkGather", chkGather.Checked);
		}

		/// <summary>
		/// 程序启动时按已保存的配置自动开启辅助功能。
		/// </summary>
		public static void AutoApplySavedSettings()
		{
			try
			{
				AppConfig config = AppConfig.Instance;
				Global.g_DragonRobe = config.ReadValue("chkDragonRobe", false);
				Global.g_Penetrate = config.ReadValue("chkPenetrate", false);
				Global.g_NoInjury = config.ReadValue("chkNoInjury", false);
				Config.g_SpeedTown = config.ReadValue("chkSpeedTown", false);
				Config.g_Speed = config.ReadValue("chkSpeed", false);
				Config.g_SpeedMultiplier = config.ReadValue("txtSpeed", 1);
				Config.g_DreamDress = config.ReadValue("chkDreamDress", false);
				Config.g_DreamDressSet = config.ReadValue("cmbDreamDressSet", 0);
				if (!DRV.Instance.SetProcess("DNF.exe"))
				{
					return;
				}
				if (config.ReadValue("chkAttack", false) && int.TryParse(config.ReadValue("txtMultiple", "1"), out int multiple))
				{
					float value = (float)multiple * 0.001f;
					if (DRV.Instance.WriteFloat(Address.副本三速, value))
					{
						Log.ToMainInfo($"自动开启三速倍攻{multiple}倍成功！");
					}
				}
				if (config.ReadValue("chkLockLoss", false) && DRV.Instance.WriteBytes(Address.锁定耐久, new byte[2] { 15, 133 }))
				{
					Log.ToMainInfo("自动开启锁定耐久成功！");
				}
				if (config.ReadValue("chkLockMaterial", false) && DRV.Instance.WriteBytes(Address.锁定无色, new byte[2] { 15, 132 }))
				{
					Log.ToMainInfo("自动开启锁定无色成功！");
				}
				if (config.ReadValue("chkGather", false) && DRV.Instance.WriteBytes(Address.独家Hook聚物, new byte[10] { 199, 135, 236, 1, 1, 0, 0, 0, 0, 0 }))
				{
					Global.g_Gather = true;
					Log.ToMainInfo("自动开启无限聚物成功！");
				}
				SpeedHack.Apply();
				if (Config.g_Speed)
				{
					Log.ToMainInfo($"自动开启变速{Config.g_SpeedMultiplier}倍成功！");
				}
			}
			catch (Exception ex)
			{
				Log.ToMainInfo("自动开启辅助功能异常: " + ex.Message);
			}
		}

		/// <summary>
		/// chk速度城镇_勾选变更。
		/// </summary>
		internal void chkSpeedTown_CheckedChanged(object sender, EventArgs e)
		{
			Config.g_SpeedTown = chkSpeedTown.Checked;
			AppConfig.Instance.WriteValue("chkSpeedTown", chkSpeedTown.Checked);
			if (!loadingSettings && Config.g_Speed && EnsureGameProcess())
			{
				SpeedHack.Apply();
			}
		}

		/// <summary>
		/// chkDreamDress_点击。
		/// </summary>
		internal void chkDreamDress_Click(object sender, EventArgs e)
		{
			Config.g_DreamDress = chkDreamDress.Checked;
			AppConfig.Instance.WriteValue("chkDreamDress", chkDreamDress.Checked);
			if (EnsureGameProcess())
			{
				ApplyDreamDress();
			}
		}

		/// <summary>
		/// cmbDreamDress设置_选择ionChangeCommitted。
		/// </summary>
		internal void cmbDreamDressSet_SelectionChangeCommitted(object sender, EventArgs e)
		{
			Config.g_DreamDressSet = cmbDreamDressSet.SelectedIndex;
			AppConfig.Instance.WriteValue("cmbDreamDressSet", cmbDreamDressSet.SelectedIndex);
			if (Config.g_DreamDress && EnsureGameProcess())
			{
				ApplyDreamDress();
			}
		}

		/// <summary>
		/// 梦幻换装：按所选套装把角色装备槽的外形代码改为目标套装代码，关闭时写回原装备。
		/// <para>
		/// 执行端尚未移植。原实现（<c>B03ABFB0</c>）需要以下能力，Pilot 侧目前都不具备：
		/// 装备目录基址（<c>Address._273C3EB0</c>）、装备代码字段偏移（<c>Address._18A0110A</c>）、
		/// 装备槽指针表基址（<c>Address.C2A4DB0C</c>）、槽位原值缓存、以及含取消令牌的异步换装协程。
		/// 套装代码表已确认：<c>精灵套</c> = (100401603, 部位 38..48) + (100610077, 部位 49)，
		/// <c>领域套</c> = (100401643, 部位 38..48) + (100610075, 部位 49)。
		/// </para>
		/// </summary>
		internal static void ApplyDreamDress()
		{
			Log.ToMainInfo("梦幻换装：执行端尚未移植，本次仅保存配置。");
		}

	}
}
