using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 设置窗体。
/// 状态机闭包在 SettingForm.State，控件初始化在 SettingForm.Layout。
/// </summary>
public partial class SettingForm : Form
{
	/// <summary>
	/// DMA 读取器。
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal bool D025DC16;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Point F715560C = new Point(0, 0);

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal bool EC3675AA;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal EventHandler _31B46796;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal EventHandler A9BD992A;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal const int _7CBCD990 = 160;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal const int _8893F397 = 327;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal const int EA2793B8 = 28;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal const int _3B2AF683 = 300;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal CancellationTokenSource _4F2D673B;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Task _501C4B29;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal bool _3EA20FA9;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal CancellationTokenSource FC2CE22D;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Task _211FD7BF;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal bool _03A5A79C;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal CancellationTokenSource _7235D9A1;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Task C603D39B;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal bool _162AE01C;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal CancellationTokenSource _65A2DDBD;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Task D886EB0D;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal bool _13A20C90;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Color _03B54E8A;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Color _79A7AB20;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Color _1A31771A;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Color _4303D818;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal string B1904AA9;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal string C694F918;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal string _6E982B06;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal string D32FCC0A;

	/// <summary>
	/// quick入口窗体。
	/// </summary>
	internal QuickAccessForm quickAccessForm;

	/// <summary>
	/// auxiliary窗体。
	/// </summary>
	internal AuxiliaryForm auxiliaryForm;

	public bool C920FEBA
	{
		[CompilerGenerated]
		get
		{
			return EC3675AA;
		}
		[CompilerGenerated]
		internal set
		{
			EC3675AA = value;
		}
	}

	public event EventHandler SettingsSaved
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = _31B46796;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref _31B46796, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = _31B46796;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref _31B46796, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler QuickPanelLayoutChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = A9BD992A;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref A9BD992A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = A9BD992A;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref A9BD992A, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public SettingForm()
	{
		InitializeComponent();
		FormTitle.SetWindowTitleWithLabels(this, "设置", "lblTitle");
		base.KeyPreview = true;
	}

	/// <summary>
	/// 技能窗体_加载。
	/// </summary>
	internal void SkillForm_Load(object C1112081, EventArgs _969C8734)
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		_3B9D91AB();
		D337A7B1();
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _3B9D91AB()
	{
		AppConfig appCfg = AppConfig.Instance;
		int num = appCfg.Opacity;
		trackOpacity.Value = num;
		lblOpacityValue.Text = $"{num}%";
		base.Opacity = (double)num / 100.0;
		chkRememberPosition.Checked = appCfg.RememberPosition;
		txtCustomInput.Text = appCfg.ReadValue("txtCustomInput", "");
		rdoMeowReminder.Checked = appCfg.ReadValue("rdoMeowReminder", defaultValue: false);
		rdoOtherOption.Checked = !rdoMeowReminder.Checked;
		txtReturntownTime.Text = appCfg.ReadValue("txtReturntownTime", "");
		txtFatigue.Text = appCfg.ReadValue("txtFatigue", "");
		txtCharacterCount.Text = appCfg.ReadValue("txtCharacterCount", "");
		txtRefreshTime.Text = appCfg.ReadValue("txtRefreshTime", "");
		txtHealthPercent.Text = appCfg.ReadValue("txtHealthPercent", "");
		chkSkillClear.Checked = appCfg.ReadValue("chkSkillClear", defaultValue: false);
		chkDeathRevive.Checked = appCfg.ReadValue("chkDeathRevive", defaultValue: false);
		chkMaterialStorage.Checked = appCfg.ReadValue("chkMaterialStorage", defaultValue: false);
		chkGoldCoinVault.Checked = appCfg.ReadValue("chkGoldCoinVault", defaultValue: false);
		chkItemFilter.Checked = appCfg.ReadValue("chkItemFilter", defaultValue: false);
		txtMaterialCollection.Text = appCfg.ReadValue("txtMaterialCollection", "");
		chkSmartWhiteMapWeiyang.Checked = appCfg.ReadValue("chkSmartWhiteMapWeiyang", defaultValue: false);
		txtWeiyangReputationMin.Text = appCfg.ReadValue("txtWeiyangReputationMin", "");
		txtWeiyangReputationMax.Text = appCfg.ReadValue("txtWeiyangReputationMax", "");
		chkWhiteMapWeiyang.Checked = appCfg.ReadValue("chkWhiteMapWeiyang", defaultValue: false);
		txtSwitchMin.Text = appCfg.ReadValue("txtSwitchMin", "");
		txtSwitchMax.Text = appCfg.ReadValue("txtSwitchMax", "");
		chkQianHai.Checked = appCfg.ReadValue("chkQianHai", defaultValue: false);
		chkLife.Checked = appCfg.ReadValue("chkLife", defaultValue: false);
		chkRadiance.Checked = appCfg.ReadValue("chkRadiance", defaultValue: false);
		chkClaimReward.Checked = appCfg.ReadValue("chkClaimReward", defaultValue: false);
		chkFirstTierAbyss.Checked = appCfg.ReadValue("chkFirstTierAbyss", defaultValue: false);
		chkOneday.Checked = appCfg.ReadValue("chkOneday", defaultValue: false);
		txtOneday1.Text = appCfg.ReadValue("txtOneday1", "");
		txtOneday2.Text = appCfg.ReadValue("txtOneday2", "");
		chkChenyue.Checked = appCfg.ReadValue("chkBaiyun", defaultValue: false);
		chkGridNav.Checked = appCfg.ReadValue("chkGridNav", defaultValue: false);
		txtChenyue1.Text = appCfg.ReadValue("txtBaiyun1", "");
		txtChenyue2.Text = appCfg.ReadValue("txtBaiyun2", "");
		chkWeilan.Checked = appCfg.ReadValue("chkDls", defaultValue: false);
		txtWeilan1.Text = appCfg.ReadValue("txtDls1", "");
		txtWeilan2.Text = appCfg.ReadValue("txtDls2", "");
		cmbChosenDungeonLevel.SelectedIndex = appCfg.ReadValue("cmbChosenDungeonLevel", 0);
		cmbLootProcessingMode.SelectedIndex = appCfg.ReadValue("cmbLootProcessingMode", 0);
		txtInventoryGold.Text = appCfg.ReadValue("txtInventoryGold", "");
		chkShopping.Checked = appCfg.ReadValue("chkShopping", defaultValue: false);
		txtMaterialShopping.Text = appCfg.ReadValue("txtMaterialShopping", "");
		chkWearYurong.Checked = appCfg.ReadValue("chkWearYurong", defaultValue: false);
		chkExchangeCubeForTicket.Checked = appCfg.ReadValue("chkExchangeCubeForTicket", defaultValue: false);
		chkExchangeEssenceForTicket.Checked = appCfg.ReadValue("chkExchangeEssenceForTicket", defaultValue: false);
		chkExchangeSoulForTicket.Checked = appCfg.ReadValue("chkExchangeSoulForTicket", defaultValue: false);
		chkPriorityMailEnabled.Checked = appCfg.ReadValue("chkPriorityMailEnabled", defaultValue: false);
		chkPriorityMailEnabled.Checked = appCfg.ReadValue("chkPriorityMailEnabled", defaultValue: false);
		chkReceiveMailEnabled.Checked = appCfg.ReadValue("chkReceiveMailEnabled", defaultValue: false);
		chkXpON.Checked = appCfg.ReadValue("chkXpON", defaultValue: false);
		chkMgOn.Checked = appCfg.ReadValue("chkMgOn", defaultValue: false);
		chkSjOn.Checked = appCfg.ReadValue("chkSjOn", defaultValue: false);
		txtReservedFragments.Text = appCfg.ReadValue("txtReservedFragments", "");
		txtFusionDelay.Text = appCfg.ReadValue("txtFusionDelay", "");
		cmbPriority.SelectedIndex = appCfg.ReadValue("cmbPriority", 0);
		cmbSpecialType.SelectedIndex = appCfg.ReadValue("cmbSpecialType", 0);
		txtSp_O_SPmin.Text = appCfg.ReadValue("txtSp_O_SPmin", "");
		txtSp_O_SPmax.Text = appCfg.ReadValue("txtSp_O_SPmax", "");
		txtSp_O_JYmin.Text = appCfg.ReadValue("txtSp_O_JYmin", "");
		txtSp_O_JYmax.Text = appCfg.ReadValue("txtSp_O_JYmax", "");
		txtSp_O_SLmin.Text = appCfg.ReadValue("txtSp_O_SLmin", "");
		txtSp_O_SLmax.Text = appCfg.ReadValue("txtSp_O_SLmax", "");
		txtSp_O_QT.Text = appCfg.ReadValue("txtSp_O_QT", "");
		txtSp_O_CT.Text = appCfg.ReadValue("txtSp_O_CT", "");
		cmbSp_CT.SelectedIndex = appCfg.ReadValue("cmbSp_CT", 0);
		cmbSp_DLL.SelectedIndex = appCfg.ReadValue("cmbSp_DLL", 0);
		chkSp_PS.Checked = appCfg.ReadValue("chkSp_PS", defaultValue: false);
		txtSp_T_SPmin.Text = appCfg.ReadValue("txtSp_T_SPmin", "");
		txtSp_T_SPmax.Text = appCfg.ReadValue("txtSp_T_SPmax", "");
		txtSp_T_JYmin.Text = appCfg.ReadValue("txtSp_T_JYmin", "");
		txtSp_T_JYmax.Text = appCfg.ReadValue("txtSp_T_JYmax", "");
		txtSp_T_SLmin.Text = appCfg.ReadValue("txtSp_T_SLmin", "");
		txtSp_T_SLmax.Text = appCfg.ReadValue("txtSp_T_SLmax", "");
		txtSp_T_QT.Text = appCfg.ReadValue("txtSp_T_QT", "");
		chkSp_DB.Checked = appCfg.ReadValue("chkSp_DB", defaultValue: false);
		chkSp_DK.Checked = appCfg.ReadValue("chkSp_DK", defaultValue: false);
		txtSp_T_DB.Text = appCfg.ReadValue("txtSp_T_DB", "");
		txtSp_T_DK.Text = appCfg.ReadValue("txtSp_T_DK", "");
		txtFj_Count.Text = appCfg.ReadValue("txtFj_Count", "");
		txtFjYrlmin.Text = appCfg.ReadValue("txtFjYrlmin", "");
		txtFjYrlmax.Text = appCfg.ReadValue("txtFjYrlmax", "");
		chkFj_affixFilter.Checked = appCfg.ReadValue("chkFj_affixFilter", defaultValue: false);
		chkSkillAttack.Checked = appCfg.ReadValue("chkSkillAttack", defaultValue: false);
		chkSkillLevel.Checked = appCfg.ReadValue("chkSkillLevel", defaultValue: false);
		chkHealBuff.Checked = appCfg.ReadValue("chkHealBuff", defaultValue: false);
		chkAdditionalDamage.Checked = appCfg.ReadValue("chkAdditionalDamage", defaultValue: false);
		chkElementalGrant.Checked = appCfg.ReadValue("chkElementalGrant", defaultValue: false);
		chkElementalResist.Checked = appCfg.ReadValue("chkElementalResist", defaultValue: false);
		chkAttributeValue.Checked = appCfg.ReadValue("chkAttributeValue", defaultValue: false);
		cmbFj_YRTradeType.SelectedIndex = appCfg.ReadValue("cmbFj_YRTradeType", 0);
		cmbFj_BXYTradeTyp.SelectedIndex = appCfg.ReadValue("cmbFj_BXYTradeTyp", 0);
		cmbFj_BXYGrade.SelectedIndex = appCfg.ReadValue("cmbFj_BXYGrade", 0);
		chkMailBeforeChangeRole.Checked = appCfg.ReadValue("chkMailBeforeChangeRole", defaultValue: false);
		txtMailStartCount.Text = appCfg.ReadValue("txtMailStartCount", "10");
		chkMailSolo.Checked = appCfg.ReadValue("chkMailSolo", defaultValue: false);
		txtMailSoloMin.Text = appCfg.ReadValue("txtMailSoloMin", "");
		txtMailSoloMax.Text = appCfg.ReadValue("txtMailSoloMax", "");
		cmbMailSoloType.SelectedIndex = appCfg.ReadValue("cmbMailSoloType", 0);
		chkMailTeam.Checked = appCfg.ReadValue("chkMailTeam", defaultValue: false);
		txtMailTeamMin.Text = appCfg.ReadValue("txtMailTeamMin", "");
		txtMailTeamMax.Text = appCfg.ReadValue("txtMailTeamMax", "");
		cmbMailTeamType.SelectedIndex = appCfg.ReadValue("cmbMailTeamType", 0);
		chkMailFullMonster.Checked = appCfg.ReadValue("chkMailFullMonster", defaultValue: false);
		chkMailTrial.Checked = appCfg.ReadValue("chkMailTrial", defaultValue: false);
		txtMailTrialMin.Text = appCfg.ReadValue("txtMailTrialMin", "");
		txtMailTrialMax.Text = appCfg.ReadValue("txtMailTrialMax", "");
		txtXp_Solo1_min.Text = appCfg.ReadValue("txtXp_Solo1_min", "0");
		txtXp_Solo1_max.Text = appCfg.ReadValue("txtXp_Solo1_max", "0");
		cmbXp_Solo1Entry.SelectedIndex = appCfg.ReadValue("cmbXp_Solo1Entry", 0);
		cmbXp_Solo1Probability.SelectedIndex = appCfg.ReadValue("cmbXp_Solo1Probability", 0);
		cmbXp_Solo1BXYTradeTyp.SelectedIndex = appCfg.ReadValue("cmbXp_Solo1BXYTradeTyp", 0);
		cmbXp_Solo1BXYGrade.SelectedIndex = appCfg.ReadValue("cmbXp_Solo1BXYGrade", 0);
		txtXp_Solo2_min.Text = appCfg.ReadValue("txtXp_Solo2_min", "0");
		txtXp_Solo2_max.Text = appCfg.ReadValue("txtXp_Solo2_max", "0");
		cmbXp_Solo2Entry.SelectedIndex = appCfg.ReadValue("cmbXp_Solo2Entry", 0);
		cmbXp_Solo2Probability.SelectedIndex = appCfg.ReadValue("cmbXp_Solo2Probability", 0);
		cmbXp_Solo2BXYTradeTyp.SelectedIndex = appCfg.ReadValue("cmbXp_Solo2BXYTradeTyp", 0);
		cmbXp_Solo2BXYGrade.SelectedIndex = appCfg.ReadValue("cmbXp_Solo2BXYGrade", 0);
		txtXp_Team1_min.Text = appCfg.ReadValue("txtXp_Team1_min", "0");
		txtXp_Team1_max.Text = appCfg.ReadValue("txtXp_Team1_max", "0");
		cmbXp_Team1Entry.SelectedIndex = appCfg.ReadValue("cmbXp_Team1Entry", 0);
		cmbXp_Team1Probability.SelectedIndex = appCfg.ReadValue("cmbXp_Team1Probability", 0);
		cmbXp_Team1BXYTradeTyp.SelectedIndex = appCfg.ReadValue("cmbXp_Team1BXYTradeTyp", 0);
		cmbXp_Team1BXYGrade.SelectedIndex = appCfg.ReadValue("cmbXp_Team1BXYGrade", 0);
		cmbXp_Team1Monster.SelectedIndex = appCfg.ReadValue("cmbXp_Team1Monster", 0);
		txtXp_Team2_min.Text = appCfg.ReadValue("txtXp_Team2_min", "0");
		txtXp_Team2_max.Text = appCfg.ReadValue("txtXp_Team2_max", "0");
		cmbXp_Team2Entry.SelectedIndex = appCfg.ReadValue("cmbXp_Team2Entry", 0);
		cmbXp_Team2Probability.SelectedIndex = appCfg.ReadValue("cmbXp_Team2Probability", 0);
		cmbXp_Team2BXYTradeTyp.SelectedIndex = appCfg.ReadValue("cmbXp_Team2BXYTradeTyp", 0);
		cmbXp_Team2BXYGrade.SelectedIndex = appCfg.ReadValue("cmbXp_Team2BXYGrade", 0);
		cmbXp_Team2Monster.SelectedIndex = appCfg.ReadValue("cmbXp_Team2Monster", 0);
		cmbTicketType.SelectedIndex = appCfg.ReadValue("cmbTicketType", 0);
		txtXp_Count.Text = appCfg.ReadValue("txtXp_Count", "");
		txtBanknoteFragment.Text = appCfg.ReadValue("txtBanknoteFragment", "");
		txtMg_O_min.Text = appCfg.ReadValue("txtMg_O_min", "");
		txtMg_O_max.Text = appCfg.ReadValue("txtMg_O_max", "");
		cmbOTradeType.SelectedIndex = appCfg.ReadValue("cmbOTradeType", 0);
		txtMg_T_min.Text = appCfg.ReadValue("txtMg_T_min", "");
		txtMg_T_max.Text = appCfg.ReadValue("txtMg_T_max", "");
		cmbTTradeType.SelectedIndex = appCfg.ReadValue("cmbTTradeType", 0);
		txtMgYrlmin.Text = appCfg.ReadValue("txtMgYrlmin", "");
		txtMgYrlmax.Text = appCfg.ReadValue("txtMgYrlmax", "");
		cmbTradeType.SelectedIndex = appCfg.ReadValue("cmbTradeType", 0);
		txtSjO.Checked = appCfg.ReadValue("txtSjO", defaultValue: false);
		txtSj_O_min.Text = appCfg.ReadValue("txtSj_O_min", "");
		txtSj_O_max.Text = appCfg.ReadValue("txtSj_O_max", "");
		txtSjT.Checked = appCfg.ReadValue("txtSjT", defaultValue: false);
		txtSj_T_min.Text = appCfg.ReadValue("txtSj_T_min", "");
		txtSj_T_max.Text = appCfg.ReadValue("txtSj_T_max", "");
		chkSj_denyEntry.Checked = appCfg.ReadValue("chkSj_denyEntry", defaultValue: false);
		chkSj_strangeEntry.Checked = appCfg.ReadValue("chkSj_strangeEntry", defaultValue: false);
		cmbComparison.SelectedIndex = appCfg.ReadValue("cmbComparison", 0);
		txtSj_Conut.Text = appCfg.ReadValue("txtSj_Conut", "");
		rdoDefault.Checked = appCfg.ReadValue("rdoDefault", defaultValue: false);
		rdoOthers.Checked = !rdoDefault.Checked;
		chkDontSellBeastTicket.Checked = appCfg.ReadValue("chkDontSellBeastTicket", defaultValue: false);
		chkMerge.Checked = appCfg.ReadValue("chkMerge", defaultValue: false);
		txtMergeSoloMin.Text = appCfg.ReadValue("txtMergeSoloMin", "");
		txtMergeSoloMax.Text = appCfg.ReadValue("txtMergeSoloMax", "");
		txtMergeTeamMin.Text = appCfg.ReadValue("txtMergeTeamMin", "");
		txtMergeTeamMax.Text = appCfg.ReadValue("txtMergeTeamMax", "");
		chkMergeMg.Checked = appCfg.ReadValue("chkMergeMg", defaultValue: false);
		chkMergeCt.Checked = appCfg.ReadValue("chkMergeCt", defaultValue: false);
		chkMergeXs.Checked = appCfg.ReadValue("chkMergeXs", defaultValue: false);
		txtListedTime.Text = appCfg.ReadValue("txtListedTime", "");
		txtReservedHP.Text = appCfg.ReadValue("txtReservedHP", "");
		cmbPriceIndex.Text = appCfg.ReadValue("cmbPriceIndex", "");
		_38B33724();
	}

	/// <summary>
	/// btn打开组队客户端_点击。
	/// </summary>
	internal void btnOpenTeamClient_Click(object E2083D1A, EventArgs E636E310)
	{
		try
		{
			ClientForm aCBAE69E = ClientForm.GetInstance();
			if (!aCBAE69E.Visible)
			{
				aCBAE69E.Show(this);
				return;
			}
			aCBAE69E.Activate();
			if (aCBAE69E.WindowState == FormWindowState.Minimized)
			{
				aCBAE69E.WindowState = FormWindowState.Normal;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("打开圆桌客户端失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// panelHeader_鼠标按下。
	/// </summary>
	internal void panelHeader_MouseDown(object _951B42AB, MouseEventArgs DC229E02)
	{
		if (DC229E02.Button == MouseButtons.Left)
		{
			D025DC16 = true;
			F715560C = new Point(DC229E02.X, DC229E02.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标移动。
	/// </summary>
	internal void panelHeader_MouseMove(object D23A0CB4, MouseEventArgs C58B361C)
	{
		if (D025DC16)
		{
			Point point = PointToScreen(C58B361C.Location);
			base.Location = new Point(point.X - F715560C.X, point.Y - F715560C.Y);
		}
	}

	/// <summary>
	/// panelHeader_鼠标抬起。
	/// </summary>
	internal void panelHeader_MouseUp(object _588F5DB1, MouseEventArgs E5AF5735)
	{
		D025DC16 = false;
	}

	/// <summary>
	/// btn最小imize_点击。
	/// </summary>
	internal void btnMinimize_Click(object _96BB93AD, EventArgs B0811D91)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	/// <summary>
	/// btn关闭_点击。
	/// </summary>
	internal void btnClose_Click(object B506F8B8, EventArgs _263AF6A9)
	{
		F8351C92();
		AppConfig.Instance.ApplyToGlobal();
		Hide();
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _38B33724()
	{
		try
		{
			_03B54E8A = btnWashTicket.BackColor;
			B1904AA9 = btnWashTicket.Text;
			_79A7AB20 = btnFullMonster.BackColor;
			C694F918 = btnFullMonster.Text;
			_1A31771A = btnTicket.BackColor;
			_6E982B06 = btnTicket.Text;
			_4303D818 = btnDecompose.BackColor;
			D32FCC0A = btnDecompose.Text;
		}
		catch
		{
			_03B54E8A = Color.FromArgb(0, 122, 255);
			B1904AA9 = "洗票";
			_79A7AB20 = Color.FromArgb(40, 167, 69);
			C694F918 = "满怪";
			_1A31771A = Color.FromArgb(255, 193, 7);
			_6E982B06 = "上票";
			_4303D818 = Color.FromArgb(108, 117, 125);
			D32FCC0A = "分解";
		}
	}

	/// <summary>
	/// btnWash司南票_点击。
	/// </summary>
	internal void btnWashTicket_Click(object C1ADB608, EventArgs _4B1B2300)
	{
		if (_3EA20FA9)
		{
			_4E8DE12B();
		}
		else if (_03A5A79C)
		{
			MessageBox.Show("满怪功能正在运行，请先停止再启动洗票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_162AE01C)
		{
			MessageBox.Show("上票功能正在运行，请先停止再启动洗票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_13A20C90)
		{
			MessageBox.Show("分解功能正在运行，请先停止再启动洗票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			C2A4AE88();
		}
	}

	/// <summary>
	/// btn司南票_点击。
	/// </summary>
	internal void btnTicket_Click(object F687658B, EventArgs C397DA11)
	{
		if (_162AE01C)
		{
			_92210E8A();
		}
		else if (_3EA20FA9)
		{
			MessageBox.Show("洗票功能正在运行，请先停止再启动上票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_03A5A79C)
		{
			MessageBox.Show("满怪功能正在运行，请先停止再启动上票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_13A20C90)
		{
			MessageBox.Show("分解功能正在运行，请先停止再启动上票功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			E7AA22AF();
		}
	}

	/// <summary>
	/// btnFull怪物_点击。
	/// </summary>
	internal void btnFullMonster_Click(object _27AC4301, EventArgs _8D3E09BA)
	{
		if (_03A5A79C)
		{
			B1B350BE();
		}
		else if (_3EA20FA9)
		{
			MessageBox.Show("洗票功能正在运行，请先停止再启动满怪功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_162AE01C)
		{
			MessageBox.Show("上票功能正在运行，请先停止再启动满怪功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_13A20C90)
		{
			MessageBox.Show("分解功能正在运行，请先停止再启动满怪功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			_74AA169E();
		}
	}

	/// <summary>
	/// btn分解_点击。
	/// </summary>
	internal void btnDecompose_Click(object _4A1A0011, EventArgs D68CBA2F)
	{
		if (_13A20C90)
		{
			_06B3F72A();
		}
		else if (_3EA20FA9)
		{
			MessageBox.Show("洗票功能正在运行，请先停止再启动分解功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_03A5A79C)
		{
			MessageBox.Show("满怪功能正在运行，请先停止再启动分解功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else if (_162AE01C)
		{
			MessageBox.Show("上票功能正在运行，请先停止再启动分解功能。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			_9C3F2634();
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void C2A4AE88()
	{
		try
		{
			if (!drv.SetProcess("DNF.exe"))
			{
				MessageBox.Show("未找到DNF进程", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string obj = QPNative.FetchServerVar("BaseAddress_0");
			Address.UpdateAddress2(obj);
			Address.UpdateAddress2(obj);
			_4F2D673B = new CancellationTokenSource();
			_3EA20FA9 = true;
			C9A88F97(C015E8B4: true);
			_501C4B29 = Task.Run([AsyncStateMachine(typeof(FBA8C035))] () =>
			{
				FBA8C035 stateMachine = default(FBA8C035);
				stateMachine.A1867812 = AsyncTaskMethodBuilder.Create();
				stateMachine._7005729C = this;
				stateMachine._6C08D984 = -1;
				stateMachine.A1867812.Start(ref stateMachine);
				return stateMachine.A1867812.Task;
			}, _4F2D673B.Token);
		}
		catch (Exception ex)
		{
			MessageBox.Show("启动洗票线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_95116CAC(null);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _4E8DE12B()
	{
		try
		{
			_4F2D673B?.Cancel();
			if (_501C4B29 != null && !_501C4B29.IsCompleted)
			{
				Task.Run([AsyncStateMachine(typeof(A83DD20F))] () =>
				{
					A83DD20F stateMachine = default(A83DD20F);
					stateMachine.B3882B8C = AsyncTaskMethodBuilder.Create();
					stateMachine._2F9AB70F = this;
					stateMachine._2B20B83F = -1;
					stateMachine.B3882B8C.Start(ref stateMachine);
					return stateMachine.B3882B8C.Task;
				});
			}
			else
			{
				_95116CAC(_501C4B29);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("停止洗票线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_95116CAC(_501C4B29);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void E7AA22AF()
	{
		try
		{
			if (!drv.SetProcess("DNF.exe"))
			{
				MessageBox.Show("未找到DNF进程", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string obj = QPNative.FetchServerVar("BaseAddress_0");
			Address.UpdateAddress2(obj);
			Address.UpdateAddress2(obj);
			_7235D9A1 = new CancellationTokenSource();
			_162AE01C = true;
			B391908B(FA1A28A7: true);
			C603D39B = Task.Run([AsyncStateMachine(typeof(ACA5480D))] () =>
			{
				ACA5480D stateMachine = default(ACA5480D);
				stateMachine.CF0FE59B = AsyncTaskMethodBuilder.Create();
				stateMachine._931D488F = this;
				stateMachine.A5281207 = -1;
				stateMachine.CF0FE59B.Start(ref stateMachine);
				return stateMachine.CF0FE59B.Task;
			}, _7235D9A1.Token);
		}
		catch (Exception ex)
		{
			MessageBox.Show("启动上票线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_10BCC486(null);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _92210E8A()
	{
		try
		{
			_7235D9A1?.Cancel();
			if (C603D39B != null && !C603D39B.IsCompleted)
			{
				Task.Run([AsyncStateMachine(typeof(ED905B02))] () =>
				{
					ED905B02 stateMachine = default(ED905B02);
					stateMachine.E7B29F35 = AsyncTaskMethodBuilder.Create();
					stateMachine._3BA9323A = this;
					stateMachine._5F8764AC = -1;
					stateMachine.E7B29F35.Start(ref stateMachine);
					return stateMachine.E7B29F35.Task;
				});
			}
			else
			{
				_10BCC486(C603D39B);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("停止上票线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_10BCC486(C603D39B);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _74AA169E()
	{
		try
		{
			if (!drv.SetProcess("DNF.exe"))
			{
				MessageBox.Show("未找到DNF进程", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string obj = QPNative.FetchServerVar("BaseAddress_0");
			Address.UpdateAddress2(obj);
			Address.UpdateAddress2(obj);
			FC2CE22D = new CancellationTokenSource();
			_03A5A79C = true;
			C10D5D24(C598DC99: true);
			_211FD7BF = Task.Run([AsyncStateMachine(typeof(F887B607))] () =>
			{
				F887B607 stateMachine = default(F887B607);
				stateMachine._5BB466A5 = AsyncTaskMethodBuilder.Create();
				stateMachine.E327331A = this;
				stateMachine._3818EF9D = -1;
				stateMachine._5BB466A5.Start(ref stateMachine);
				return stateMachine._5BB466A5.Task;
			}, FC2CE22D.Token);
		}
		catch (Exception ex)
		{
			MessageBox.Show("启动满怪线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			E58015A5(null);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void B1B350BE()
	{
		try
		{
			FC2CE22D?.Cancel();
			if (_211FD7BF != null && !_211FD7BF.IsCompleted)
			{
				Task.Run([AsyncStateMachine(typeof(B3303F1F))] () =>
				{
					B3303F1F stateMachine = default(B3303F1F);
					stateMachine._23B99834 = AsyncTaskMethodBuilder.Create();
					stateMachine._67A0C639 = this;
					stateMachine._1DA7A685 = -1;
					stateMachine._23B99834.Start(ref stateMachine);
					return stateMachine._23B99834.Task;
				});
			}
			else
			{
				E58015A5(_211FD7BF);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("停止满怪线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			E58015A5(_211FD7BF);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _9C3F2634()
	{
		try
		{
			if (!drv.SetProcess("DNF.exe"))
			{
				MessageBox.Show("未找到DNF进程", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string obj = QPNative.FetchServerVar("BaseAddress_0");
			Address.UpdateAddress2(obj);
			Address.UpdateAddress2(obj);
			_65A2DDBD = new CancellationTokenSource();
			_13A20C90 = true;
			_0D23A8A9(F4949122: true);
			D886EB0D = Task.Run([AsyncStateMachine(typeof(A515BC81))] () =>
			{
				A515BC81 stateMachine = default(A515BC81);
				stateMachine._92177822 = AsyncTaskMethodBuilder.Create();
				stateMachine._7F301223 = this;
				stateMachine.E682C7AE = -1;
				stateMachine._92177822.Start(ref stateMachine);
				return stateMachine._92177822.Task;
			}, _65A2DDBD.Token);
		}
		catch (Exception ex)
		{
			MessageBox.Show("启动分解线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_0D181299(null);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _06B3F72A()
	{
		try
		{
			_65A2DDBD?.Cancel();
			if (D886EB0D != null && !D886EB0D.IsCompleted)
			{
				Task.Run([AsyncStateMachine(typeof(B9053C93))] () =>
				{
					B9053C93 stateMachine = default(B9053C93);
					stateMachine.AA99EB8E = AsyncTaskMethodBuilder.Create();
					stateMachine._8AB26B25 = this;
					stateMachine._5D9D6BB5 = -1;
					stateMachine.AA99EB8E.Start(ref stateMachine);
					return stateMachine.AA99EB8E.Task;
				});
			}
			else
			{
				_0D181299(D886EB0D);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("停止分解线程失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			_0D181299(D886EB0D);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _95116CAC(Task _1F3A3304)
	{
		_3EA20FA9 = false;
		C9A88F97(C015E8B4: false);
		_4F2D673B?.Dispose();
		_4F2D673B = null;
		_501C4B29 = null;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _10BCC486(Task FE3F0EA8)
	{
		_162AE01C = false;
		B391908B(FA1A28A7: false);
		_7235D9A1?.Dispose();
		_7235D9A1 = null;
		C603D39B = null;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void E58015A5(Task FE8C6D09)
	{
		_03A5A79C = false;
		C10D5D24(C598DC99: false);
		FC2CE22D?.Dispose();
		FC2CE22D = null;
		_211FD7BF = null;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _0D181299(Task A816E887)
	{
		_13A20C90 = false;
		_0D23A8A9(F4949122: false);
		_65A2DDBD?.Dispose();
		_65A2DDBD = null;
		D886EB0D = null;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void C9A88F97(bool C015E8B4)
	{
		try
		{
			if (base.InvokeRequired)
			{
				Invoke(new Action<bool>(C9A88F97), C015E8B4);
				return;
			}
			if (C015E8B4)
			{
				btnWashTicket.Text = "停止";
				btnWashTicket.BackColor = Color.FromArgb(220, 53, 69);
			}
			else
			{
				btnWashTicket.Text = B1904AA9;
				btnWashTicket.BackColor = _03B54E8A;
			}
			A9BD992A?.Invoke(this, EventArgs.Empty);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void B391908B(bool FA1A28A7)
	{
		try
		{
			if (base.InvokeRequired)
			{
				Invoke(new Action<bool>(B391908B), FA1A28A7);
				return;
			}
			if (FA1A28A7)
			{
				btnTicket.Text = "停止";
				btnTicket.BackColor = Color.FromArgb(220, 53, 69);
			}
			else
			{
				btnTicket.Text = _6E982B06;
				btnTicket.BackColor = _1A31771A;
			}
			A9BD992A?.Invoke(this, EventArgs.Empty);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void C10D5D24(bool C598DC99)
	{
		try
		{
			if (base.InvokeRequired)
			{
				Invoke(new Action<bool>(C10D5D24), C598DC99);
				return;
			}
			if (C598DC99)
			{
				btnFullMonster.Text = "停止";
				btnFullMonster.BackColor = Color.FromArgb(220, 53, 69);
			}
			else
			{
				btnFullMonster.Text = C694F918;
				btnFullMonster.BackColor = _79A7AB20;
			}
			A9BD992A?.Invoke(this, EventArgs.Empty);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _0D23A8A9(bool F4949122)
	{
		try
		{
			if (base.InvokeRequired)
			{
				Invoke(new Action<bool>(_0D23A8A9), F4949122);
				return;
			}
			if (F4949122)
			{
				btnDecompose.Text = "停止";
				btnDecompose.BackColor = Color.FromArgb(220, 53, 69);
			}
			else
			{
				btnDecompose.Text = D32FCC0A;
				btnDecompose.BackColor = _4303D818;
			}
			A9BD992A?.Invoke(this, EventArgs.Empty);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _383E87A9()
	{
		try
		{
			if (_3EA20FA9)
			{
				_4F2D673B?.Cancel();
				_3EA20FA9 = false;
			}
			if (_03A5A79C)
			{
				FC2CE22D?.Cancel();
				_03A5A79C = false;
			}
			if (_162AE01C)
			{
				_7235D9A1?.Cancel();
				_162AE01C = false;
			}
			if (_13A20C90)
			{
				_65A2DDBD?.Cancel();
				_13A20C90 = false;
			}
			Task.Run(delegate
			{
				try
				{
					_501C4B29?.Wait(3000);
					_211FD7BF?.Wait(3000);
					C603D39B?.Wait(3000);
					D886EB0D?.Wait(3000);
				}
				catch
				{
				}
				finally
				{
					_4F2D673B?.Dispose();
					FC2CE22D?.Dispose();
					_7235D9A1?.Dispose();
					_65A2DDBD?.Dispose();
					_4F2D673B = null;
					FC2CE22D = null;
					_7235D9A1 = null;
					_65A2DDBD = null;
					_501C4B29 = null;
					_211FD7BF = null;
					C603D39B = null;
					D886EB0D = null;
				}
			});
			C9A88F97(C015E8B4: false);
			C10D5D24(C598DC99: false);
			B391908B(FA1A28A7: false);
			_0D23A8A9(F4949122: false);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(E9AC7332))]
	internal Task _723380B2(CancellationToken _25357037)
	{
		E9AC7332 stateMachine = default(E9AC7332);
		stateMachine._373FA700 = AsyncTaskMethodBuilder.Create();
		stateMachine._62B809BE = _25357037;
		stateMachine.C313AF8A = -1;
		stateMachine._373FA700.Start(ref stateMachine);
		return stateMachine._373FA700.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(D23E0F1D))]
	internal Task _4F05B1BF(CancellationToken ED1048AC)
	{
		D23E0F1D stateMachine = default(D23E0F1D);
		stateMachine.D3B9E5B0 = AsyncTaskMethodBuilder.Create();
		stateMachine._4F33ED1E = ED1048AC;
		stateMachine._0F01A791 = -1;
		stateMachine.D3B9E5B0.Start(ref stateMachine);
		return stateMachine.D3B9E5B0.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(B2117BB4))]
	internal Task A0AD9B91(CancellationToken F2B64895)
	{
		B2117BB4 stateMachine = default(B2117BB4);
		stateMachine._5385F329 = AsyncTaskMethodBuilder.Create();
		stateMachine._0C3912B5 = F2B64895;
		stateMachine._6D34B20E = -1;
		stateMachine._5385F329.Start(ref stateMachine);
		return stateMachine._5385F329.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(CEA37EB7))]
	internal Task C837C811(CancellationToken _2916FA9A)
	{
		CEA37EB7 stateMachine = default(CEA37EB7);
		stateMachine.AB9FABB2 = AsyncTaskMethodBuilder.Create();
		stateMachine._75A94790 = _2916FA9A;
		stateMachine.C532B102 = -1;
		stateMachine.AB9FABB2.Start(ref stateMachine);
		return stateMachine.AB9FABB2.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	public void F8351C92()
	{
		AppConfig appCfg = AppConfig.Instance;
		appCfg.WriteValue("Opacity", trackOpacity.Value);
		appCfg.WriteValue("RememberPosition", chkRememberPosition.Checked);
		if (chkRememberPosition.Checked)
		{
			MainForm _4B8FEE22 = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
			if (_4B8FEE22 != null)
			{
				appCfg.WriteValue("WindowsX", _4B8FEE22.Location.X);
				appCfg.WriteValue("WindowsY", _4B8FEE22.Location.Y);
			}
		}
		else
		{
			appCfg.WriteValue("WindowsX", 0);
			appCfg.WriteValue("WindowsY", 0);
		}
		appCfg.WriteValue("txtReturntownTime", txtReturntownTime.Text);
		appCfg.WriteValue("txtCustomInput", txtCustomInput.Text);
		appCfg.WriteValue("rdoMeowReminder", rdoMeowReminder.Checked);
		appCfg.WriteValue("txtFatigue", txtFatigue.Text);
		appCfg.WriteValue("txtCharacterCount", txtCharacterCount.Text);
		appCfg.WriteValue("txtRefreshTime", txtRefreshTime.Text);
		appCfg.WriteValue("txtHealthPercent", txtHealthPercent.Text);
		appCfg.WriteValue("chkSkillClear", chkSkillClear.Checked);
		appCfg.WriteValue("chkDeathRevive", chkDeathRevive.Checked);
		appCfg.WriteValue("chkMaterialStorage", chkMaterialStorage.Checked);
		appCfg.WriteValue("chkGoldCoinVault", chkGoldCoinVault.Checked);
		appCfg.WriteValue("chkItemFilter", chkItemFilter.Checked);
		appCfg.WriteValue("txtMaterialCollection", txtMaterialCollection.Text);
		appCfg.WriteValue("chkSmartWhiteMapWeiyang", chkSmartWhiteMapWeiyang.Checked);
		appCfg.WriteValue("txtWeiyangReputationMin", txtWeiyangReputationMin.Text);
		appCfg.WriteValue("txtWeiyangReputationMax", txtWeiyangReputationMax.Text);
		appCfg.WriteValue("chkWhiteMapWeiyang", chkWhiteMapWeiyang.Checked);
		appCfg.WriteValue("txtSwitchMin", txtSwitchMin.Text);
		appCfg.WriteValue("txtSwitchMax", txtSwitchMax.Text);
		appCfg.WriteValue("chkQianHai", chkQianHai.Checked);
		appCfg.WriteValue("chkLife", chkLife.Checked);
		appCfg.WriteValue("chkRadiance", chkRadiance.Checked);
		appCfg.WriteValue("chkClaimReward", chkClaimReward.Checked);
		appCfg.WriteValue("chkFirstTierAbyss", chkFirstTierAbyss.Checked);
		appCfg.WriteValue("chkOneday", chkOneday.Checked);
		appCfg.WriteValue("txtOneday1", txtOneday1.Text);
		appCfg.WriteValue("txtOneday2", txtOneday2.Text);
		appCfg.WriteValue("chkBaiyun", chkChenyue.Checked);
		appCfg.WriteValue("chkGridNav", chkGridNav.Checked);
		Config.g_GridNavEnabled = chkGridNav.Checked;
		appCfg.WriteValue("txtBaiyun1", txtChenyue1.Text);
		appCfg.WriteValue("txtBaiyun2", txtChenyue2.Text);
		appCfg.WriteValue("chkDls", chkWeilan.Checked);
		appCfg.WriteValue("txtDls1", txtWeilan1.Text);
		appCfg.WriteValue("txtDls2", txtWeilan2.Text);
		appCfg.WriteValue("cmbChosenDungeonLevel", cmbChosenDungeonLevel.SelectedIndex);
		appCfg.WriteValue("cmbLootProcessingMode", cmbLootProcessingMode.SelectedIndex);
		appCfg.WriteValue("txtInventoryGold", txtInventoryGold.Text);
		appCfg.WriteValue("chkShopping", chkShopping.Checked);
		appCfg.WriteValue("txtMaterialShopping", txtMaterialShopping.Text);
		appCfg.WriteValue("chkWearYurong", chkWearYurong.Checked);
		appCfg.WriteValue("chkExchangeCubeForTicket", chkExchangeCubeForTicket.Checked);
		appCfg.WriteValue("chkExchangeEssenceForTicket", chkExchangeEssenceForTicket.Checked);
		appCfg.WriteValue("chkExchangeSoulForTicket", chkExchangeSoulForTicket.Checked);
		appCfg.WriteValue("chkPriorityMailEnabled", chkPriorityMailEnabled.Checked);
		appCfg.WriteValue("chkReceiveMailEnabled", chkReceiveMailEnabled.Checked);
		appCfg.WriteValue("txtReservedFragments", txtReservedFragments.Text);
		appCfg.WriteValue("txtFusionDelay", txtFusionDelay.Text);
		appCfg.WriteValue("chkXpON", chkXpON.Checked);
		appCfg.WriteValue("chkMgOn", chkMgOn.Checked);
		appCfg.WriteValue("chkSjOn", chkSjOn.Checked);
		appCfg.WriteValue("cmbPriority", cmbPriority.SelectedIndex);
		appCfg.WriteValue("cmbSpecialType", cmbSpecialType.SelectedIndex);
		appCfg.WriteValue("txtSp_O_SPmin", txtSp_O_SPmin.Text);
		appCfg.WriteValue("txtSp_O_SPmax", txtSp_O_SPmax.Text);
		appCfg.WriteValue("txtSp_O_JYmin", txtSp_O_JYmin.Text);
		appCfg.WriteValue("txtSp_O_JYmax", txtSp_O_JYmax.Text);
		appCfg.WriteValue("txtSp_O_SLmin", txtSp_O_SLmin.Text);
		appCfg.WriteValue("txtSp_O_SLmax", txtSp_O_SLmax.Text);
		appCfg.WriteValue("txtSp_O_QT", txtSp_O_QT.Text);
		appCfg.WriteValue("txtSp_O_CT", txtSp_O_CT.Text);
		appCfg.WriteValue("cmbSp_CT", cmbSp_CT.SelectedIndex);
		appCfg.WriteValue("cmbSp_DLL", cmbSp_DLL.SelectedIndex);
		appCfg.WriteValue("chkSp_PS", chkSp_PS.Checked);
		appCfg.WriteValue("txtSp_T_SPmin", txtSp_T_SPmin.Text);
		appCfg.WriteValue("txtSp_T_SPmax", txtSp_T_SPmax.Text);
		appCfg.WriteValue("txtSp_T_JYmin", txtSp_T_JYmin.Text);
		appCfg.WriteValue("txtSp_T_JYmax", txtSp_T_JYmax.Text);
		appCfg.WriteValue("txtSp_T_SLmin", txtSp_T_SLmin.Text);
		appCfg.WriteValue("txtSp_T_SLmax", txtSp_T_SLmax.Text);
		appCfg.WriteValue("txtSp_T_QT", txtSp_T_QT.Text);
		appCfg.WriteValue("chkSp_DB", chkSp_DB.Checked);
		appCfg.WriteValue("chkSp_DK", chkSp_DK.Checked);
		appCfg.WriteValue("txtSp_T_DB", txtSp_T_DB.Text);
		appCfg.WriteValue("txtSp_T_DK", txtSp_T_DK.Text);
		appCfg.WriteValue("txtFj_Count", txtFj_Count.Text);
		appCfg.WriteValue("txtFjYrlmin", txtFjYrlmin.Text);
		appCfg.WriteValue("txtFjYrlmax", txtFjYrlmax.Text);
		appCfg.WriteValue("chkFj_affixFilter", chkFj_affixFilter.Checked);
		appCfg.WriteValue("chkSkillAttack", chkSkillAttack.Checked);
		appCfg.WriteValue("chkSkillLevel", chkSkillLevel.Checked);
		appCfg.WriteValue("chkHealBuff", chkHealBuff.Checked);
		appCfg.WriteValue("chkAdditionalDamage", chkAdditionalDamage.Checked);
		appCfg.WriteValue("chkElementalGrant", chkElementalGrant.Checked);
		appCfg.WriteValue("chkElementalResist", chkElementalResist.Checked);
		appCfg.WriteValue("chkAttributeValue", chkAttributeValue.Checked);
		appCfg.WriteValue("cmbFj_YRTradeType", cmbFj_YRTradeType.SelectedIndex);
		appCfg.WriteValue("cmbFj_BXYTradeTyp", cmbFj_BXYTradeTyp.SelectedIndex);
		appCfg.WriteValue("cmbFj_BXYGrade", cmbFj_BXYGrade.SelectedIndex);
		appCfg.WriteValue("chkMailBeforeChangeRole", chkMailBeforeChangeRole.Checked);
		appCfg.WriteValue("txtMailStartCount", txtMailStartCount.Text);
		appCfg.WriteValue("chkMailSolo", chkMailSolo.Checked);
		appCfg.WriteValue("txtMailSoloMin", txtMailSoloMin.Text);
		appCfg.WriteValue("txtMailSoloMax", txtMailSoloMax.Text);
		appCfg.WriteValue("cmbMailSoloType", cmbMailSoloType.SelectedIndex);
		appCfg.WriteValue("chkMailTeam", chkMailTeam.Checked);
		appCfg.WriteValue("txtMailTeamMin", txtMailTeamMin.Text);
		appCfg.WriteValue("txtMailTeamMax", txtMailTeamMax.Text);
		appCfg.WriteValue("cmbMailTeamType", cmbMailTeamType.SelectedIndex);
		appCfg.WriteValue("chkMailFullMonster", chkMailFullMonster.Checked);
		appCfg.WriteValue("chkMailTrial", chkMailTrial.Checked);
		appCfg.WriteValue("txtMailTrialMin", txtMailTrialMin.Text);
		appCfg.WriteValue("txtMailTrialMax", txtMailTrialMax.Text);
		Config.g_MailBeforeChangeRole = chkMailBeforeChangeRole.Checked;
		Config.g_MailStartCount = (int.TryParse(txtMailStartCount.Text, out var result) ? result : 10);
		Config.g_MailSolo = chkMailSolo.Checked;
		Config.g_MailSoloMin = ((!int.TryParse(txtMailSoloMin.Text, out var result2)) ? 1 : result2);
		Config.g_MailSoloMax = (int.TryParse(txtMailSoloMax.Text, out var result3) ? result3 : 18);
		Config.g_MailSoloType = cmbMailSoloType.SelectedIndex;
		Config.g_MailTeam = chkMailTeam.Checked;
		Config.g_MailTeamMin = ((!int.TryParse(txtMailTeamMin.Text, out var result4)) ? 1 : result4);
		Config.g_MailTeamMax = (int.TryParse(txtMailTeamMax.Text, out var result5) ? result5 : 18);
		Config.g_MailTeamType = cmbMailTeamType.SelectedIndex;
		Config.g_MailFullMonster = chkMailFullMonster.Checked;
		Config.g_MailTrial = chkMailTrial.Checked;
		Config.g_MailTrialMin = ((!int.TryParse(txtMailTrialMin.Text, out var result6)) ? 1 : result6);
		Config.g_MailTrialMax = (int.TryParse(txtMailTrialMax.Text, out var result7) ? result7 : 18);
		appCfg.WriteValue("txtXp_Solo1_min", txtXp_Solo1_min.Text);
		appCfg.WriteValue("txtXp_Solo1_max", txtXp_Solo1_max.Text);
		appCfg.WriteValue("cmbXp_Solo1Entry", cmbXp_Solo1Entry.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo1Probability", cmbXp_Solo1Probability.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo1BXYTradeTyp", cmbXp_Solo1BXYTradeTyp.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo1BXYGrade", cmbXp_Solo1BXYGrade.SelectedIndex);
		appCfg.WriteValue("txtXp_Solo2_min", txtXp_Solo2_min.Text);
		appCfg.WriteValue("txtXp_Solo2_max", txtXp_Solo2_max.Text);
		appCfg.WriteValue("cmbXp_Solo2Entry", cmbXp_Solo2Entry.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo2Probability", cmbXp_Solo2Probability.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo2BXYTradeTyp", cmbXp_Solo2BXYTradeTyp.SelectedIndex);
		appCfg.WriteValue("cmbXp_Solo2BXYGrade", cmbXp_Solo2BXYGrade.SelectedIndex);
		appCfg.WriteValue("txtXp_Team1_min", txtXp_Team1_min.Text);
		appCfg.WriteValue("txtXp_Team1_max", txtXp_Team1_max.Text);
		appCfg.WriteValue("cmbXp_Team1Entry", cmbXp_Team1Entry.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team1Monster", cmbXp_Team1Monster.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team1BXYGrade", cmbXp_Team1BXYGrade.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team1Probability", cmbXp_Team1Probability.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team1BXYTradeTyp", cmbXp_Team1BXYTradeTyp.SelectedIndex);
		appCfg.WriteValue("txtXp_Team2_min", txtXp_Team2_min.Text);
		appCfg.WriteValue("txtXp_Team2_max", txtXp_Team2_max.Text);
		appCfg.WriteValue("cmbXp_Team2Entry", cmbXp_Team2Entry.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team2Monster", cmbXp_Team2Monster.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team2BXYGrade", cmbXp_Team2BXYGrade.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team2Probability", cmbXp_Team2Probability.SelectedIndex);
		appCfg.WriteValue("cmbXp_Team2BXYTradeTyp", cmbXp_Team2BXYTradeTyp.SelectedIndex);
		appCfg.WriteValue("cmbTicketType", cmbTicketType.SelectedIndex);
		appCfg.WriteValue("txtXp_Count", txtXp_Count.Text);
		appCfg.WriteValue("txtBanknoteFragment", txtBanknoteFragment.Text);
		appCfg.WriteValue("txtMg_O_min", txtMg_O_min.Text);
		appCfg.WriteValue("txtMg_O_max", txtMg_O_max.Text);
		appCfg.WriteValue("cmbOTradeType", cmbOTradeType.SelectedIndex);
		appCfg.WriteValue("txtMg_T_min", txtMg_T_min.Text);
		appCfg.WriteValue("txtMg_T_max", txtMg_T_max.Text);
		appCfg.WriteValue("cmbTTradeType", cmbTTradeType.SelectedIndex);
		appCfg.WriteValue("txtMgYrlmin", txtMgYrlmin.Text);
		appCfg.WriteValue("txtMgYrlmax", txtMgYrlmax.Text);
		appCfg.WriteValue("cmbTradeType", cmbTradeType.SelectedIndex);
		appCfg.WriteValue("txtSjO", txtSjO.Checked);
		appCfg.WriteValue("txtSj_O_min", txtSj_O_min.Text);
		appCfg.WriteValue("txtSj_O_max", txtSj_O_max.Text);
		appCfg.WriteValue("txtSjT", txtSjT.Checked);
		appCfg.WriteValue("txtSj_T_min", txtSj_T_min.Text);
		appCfg.WriteValue("txtSj_T_max", txtSj_T_max.Text);
		appCfg.WriteValue("chkSj_denyEntry", chkSj_denyEntry.Checked);
		appCfg.WriteValue("chkSj_strangeEntry", chkSj_strangeEntry.Checked);
		appCfg.WriteValue("cmbComparison", cmbComparison.SelectedIndex);
		appCfg.WriteValue("txtSj_Conut", txtSj_Conut.Text);
		appCfg.WriteValue("rdoDefault", rdoDefault.Checked);
		appCfg.WriteValue("chkDontSellBeastTicket", chkDontSellBeastTicket.Checked);
		appCfg.WriteValue("chkMerge", chkMerge.Checked);
		appCfg.WriteValue("txtMergeSoloMin", txtMergeSoloMin.Text);
		appCfg.WriteValue("txtMergeSoloMax", txtMergeSoloMax.Text);
		appCfg.WriteValue("txtMergeTeamMin", txtMergeTeamMin.Text);
		appCfg.WriteValue("txtMergeTeamMax", txtMergeTeamMax.Text);
		appCfg.WriteValue("chkMergeMg", chkMergeMg.Checked);
		appCfg.WriteValue("chkMergeCt", chkMergeCt.Checked);
		appCfg.WriteValue("chkMergeXs", chkMergeXs.Checked);
		appCfg.WriteValue("txtListedTime", txtListedTime.Text);
		appCfg.WriteValue("txtReservedHP", txtReservedHP.Text);
		appCfg.WriteValue("cmbPriceIndex", cmbPriceIndex.Text);
		C920FEBA = true;
		_31B46796?.Invoke(this, EventArgs.Empty);
	}

	/// <summary>
	/// trackOpacity_滚动。
	/// </summary>
	internal void trackOpacity_Scroll(object AA2AC003, EventArgs _96AD9A33)
	{
		int value = trackOpacity.Value;
		lblOpacityValue.Text = $"{value}%";
		base.Opacity = (double)value / 100.0;
		C920FEBA = true;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void D337A7B1()
	{
		base.Opacity = 0.0;
		System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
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
	/// 进程Cmd按键。
	/// </summary>
	protected override bool ProcessCmdKey(ref Message BA90B39C, Keys keyData)
	{
		switch (keyData)
		{
		case Keys.A | Keys.Control:
			_650A6CB5();
			return true;
		case Keys.D | Keys.Control:
			_0197E521();
			return true;
		default:
			return base.ProcessCmdKey(ref BA90B39C, keyData);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _650A6CB5()
	{
		try
		{
			if (quickAccessForm == null || quickAccessForm.IsDisposed)
			{
				quickAccessForm = new QuickAccessForm();
				quickAccessForm.FormClosed += delegate
				{
					quickAccessForm = null;
				};
				quickAccessForm.Show(this);
			}
			else
			{
				quickAccessForm.Close();
				quickAccessForm = null;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("打开快捷面板失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	internal void _0197E521()
	{
		try
		{
			if (auxiliaryForm == null || auxiliaryForm.IsDisposed)
			{
				auxiliaryForm = new AuxiliaryForm(this);
				auxiliaryForm.FormClosed += delegate
				{
					auxiliaryForm = null;
				};
				auxiliaryForm.Show(this);
			}
			else if (auxiliaryForm.Visible)
			{
				auxiliaryForm.Hide();
			}
			else
			{
				auxiliaryForm.Show();
				auxiliaryForm.Activate();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("打开辅助功能窗口失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	public void _26834C15()
	{
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(FBA8C035))]
	[CompilerGenerated]
	internal Task _3AA27CBE()
	{
		FBA8C035 stateMachine = default(FBA8C035);
		stateMachine.A1867812 = AsyncTaskMethodBuilder.Create();
		stateMachine._7005729C = this;
		stateMachine._6C08D984 = -1;
		stateMachine.A1867812.Start(ref stateMachine);
		return stateMachine.A1867812.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _9E129598()
	{
		_95116CAC(_501C4B29);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(A83DD20F))]
	[CompilerGenerated]
	internal Task _992FAEB7()
	{
		A83DD20F stateMachine = default(A83DD20F);
		stateMachine.B3882B8C = AsyncTaskMethodBuilder.Create();
		stateMachine._2F9AB70F = this;
		stateMachine._2B20B83F = -1;
		stateMachine.B3882B8C.Start(ref stateMachine);
		return stateMachine.B3882B8C.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal bool FF3EBD19()
	{
		return _501C4B29.Wait(TimeSpan.FromSeconds(5.0));
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void F72E2837()
	{
		_95116CAC(_501C4B29);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(ACA5480D))]
	[CompilerGenerated]
	internal Task _6DBF6333()
	{
		ACA5480D stateMachine = default(ACA5480D);
		stateMachine.CF0FE59B = AsyncTaskMethodBuilder.Create();
		stateMachine._931D488F = this;
		stateMachine.A5281207 = -1;
		stateMachine.CF0FE59B.Start(ref stateMachine);
		return stateMachine.CF0FE59B.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _8EADD8BA()
	{
		_10BCC486(C603D39B);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(ED905B02))]
	[CompilerGenerated]
	internal Task _8981C020()
	{
		ED905B02 stateMachine = default(ED905B02);
		stateMachine.E7B29F35 = AsyncTaskMethodBuilder.Create();
		stateMachine._3BA9323A = this;
		stateMachine._5F8764AC = -1;
		stateMachine.E7B29F35.Start(ref stateMachine);
		return stateMachine.E7B29F35.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal bool _0A920A33()
	{
		return C603D39B.Wait(TimeSpan.FromSeconds(5.0));
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void E3B23C25()
	{
		_10BCC486(C603D39B);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(F887B607))]
	[CompilerGenerated]
	internal Task _900FB21A()
	{
		F887B607 stateMachine = default(F887B607);
		stateMachine._5BB466A5 = AsyncTaskMethodBuilder.Create();
		stateMachine.E327331A = this;
		stateMachine._3818EF9D = -1;
		stateMachine._5BB466A5.Start(ref stateMachine);
		return stateMachine._5BB466A5.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _573D5096()
	{
		E58015A5(_211FD7BF);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(B3303F1F))]
	[CompilerGenerated]
	internal Task E80566AF()
	{
		B3303F1F stateMachine = default(B3303F1F);
		stateMachine._23B99834 = AsyncTaskMethodBuilder.Create();
		stateMachine._67A0C639 = this;
		stateMachine._1DA7A685 = -1;
		stateMachine._23B99834.Start(ref stateMachine);
		return stateMachine._23B99834.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal bool _84B70A24()
	{
		return _211FD7BF.Wait(TimeSpan.FromSeconds(5.0));
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void C9AEEC24()
	{
		E58015A5(_211FD7BF);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(A515BC81))]
	[CompilerGenerated]
	internal Task _6CBB2C0A()
	{
		A515BC81 stateMachine = default(A515BC81);
		stateMachine._92177822 = AsyncTaskMethodBuilder.Create();
		stateMachine._7F301223 = this;
		stateMachine.E682C7AE = -1;
		stateMachine._92177822.Start(ref stateMachine);
		return stateMachine._92177822.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _43966C12()
	{
		_0D181299(D886EB0D);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[AsyncStateMachine(typeof(B9053C93))]
	[CompilerGenerated]
	internal Task _27B7F0B1()
	{
		B9053C93 stateMachine = default(B9053C93);
		stateMachine.AA99EB8E = AsyncTaskMethodBuilder.Create();
		stateMachine._8AB26B25 = this;
		stateMachine._5D9D6BB5 = -1;
		stateMachine.AA99EB8E.Start(ref stateMachine);
		return stateMachine.AA99EB8E.Task;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal bool _4805432E()
	{
		return D886EB0D.Wait(TimeSpan.FromSeconds(5.0));
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void C2356B22()
	{
		_0D181299(D886EB0D);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _5396741C()
	{
		try
		{
			_501C4B29?.Wait(3000);
			_211FD7BF?.Wait(3000);
			C603D39B?.Wait(3000);
			D886EB0D?.Wait(3000);
		}
		catch
		{
		}
		finally
		{
			_4F2D673B?.Dispose();
			FC2CE22D?.Dispose();
			_7235D9A1?.Dispose();
			_65A2DDBD?.Dispose();
			_4F2D673B = null;
			FC2CE22D = null;
			_7235D9A1 = null;
			_65A2DDBD = null;
			_501C4B29 = null;
			_211FD7BF = null;
			C603D39B = null;
			D886EB0D = null;
		}
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _350B8C30(object _4737C1B3, FormClosedEventArgs _74A96CB4)
	{
		quickAccessForm = null;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal void _3AACBB93(object FDB428B6, FormClosedEventArgs _501BA5AD)
	{
		auxiliaryForm = null;
	}
}
