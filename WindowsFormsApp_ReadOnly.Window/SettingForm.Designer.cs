using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// SettingForm 设计器代码
/// </summary>
public partial class SettingForm
{
	#region 控件字段声明

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal IContainer E09A6D04;

	/// <summary>
	/// panelHeader。
	/// </summary>
	internal Panel panelHeader;

	/// <summary>
	/// btn关闭。
	/// </summary>
	internal Button btnClose;

	/// <summary>
	/// btn最小imize。
	/// </summary>
	internal Button btnMinimize;

	/// <summary>
	/// lbl标题。
	/// </summary>
	internal Label lblTitle;

	/// <summary>
	/// panel主。
	/// </summary>
	internal Panel panelMain;

	/// <summary>
	/// panel程序入口设置s。
	/// </summary>
	internal Panel panelProgramSettings;

	/// <summary>
	/// lbl程序入口标题。
	/// </summary>
	internal Label lblProgramTitle;

	/// <summary>
	/// trackOpacity。
	/// </summary>
	internal TrackBar trackOpacity;

	/// <summary>
	/// lblOpacity值。
	/// </summary>
	internal Label lblOpacityValue;

	/// <summary>
	/// lblOpacity。
	/// </summary>
	internal Label lblOpacity;

	/// <summary>
	/// chkRemember位置ition。
	/// </summary>
	internal CheckBox chkRememberPosition;

	/// <summary>
	/// txt自定义输入。
	/// </summary>
	internal TextBox txtCustomInput;

	/// <summary>
	/// rdoMeowReminder。
	/// </summary>
	internal RadioButton rdoMeowReminder;

	/// <summary>
	/// rdoOther选项。
	/// </summary>
	internal RadioButton rdoOtherOption;

	/// <summary>
	/// panel游戏设置s。
	/// </summary>
	internal Panel panelGameSettings;

	/// <summary>
	/// lbl游戏标题。
	/// </summary>
	internal Label lblGameTitle;

	/// <summary>
	/// txt疲劳。
	/// </summary>
	internal TextBox txtFatigue;

	/// <summary>
	/// lbl疲劳。
	/// </summary>
	internal Label lblFatigue;

	/// <summary>
	/// txt角色数量。
	/// </summary>
	internal TextBox txtCharacterCount;

	/// <summary>
	/// lbl角色数量。
	/// </summary>
	internal Label lblCharacterCount;

	/// <summary>
	/// chk物品Filter。
	/// </summary>
	internal CheckBox chkItemFilter;

	/// <summary>
	/// chk材料Storage。
	/// </summary>
	internal CheckBox chkMaterialStorage;

	/// <summary>
	/// chkDeathRevive。
	/// </summary>
	internal CheckBox chkDeathRevive;

	/// <summary>
	/// chk技能清空。
	/// </summary>
	internal CheckBox chkSkillClear;

	/// <summary>
	/// txt刷新时间。
	/// </summary>
	internal TextBox txtRefreshTime;

	/// <summary>
	/// lbl刷新时间。
	/// </summary>
	internal Label lblRefreshTime;

	/// <summary>
	/// txt治疗thPercent。
	/// </summary>
	internal TextBox txtHealthPercent;

	/// <summary>
	/// lbl治疗thPercent。
	/// </summary>
	internal Label lblHealthPercent;

	/// <summary>
	/// txt材料Collection。
	/// </summary>
	internal TextBox txtMaterialCollection;

	/// <summary>
	/// chkSmart白图地图未央。
	/// </summary>
	internal CheckBox chkSmartWhiteMapWeiyang;

	/// <summary>
	/// txt未央Reputation最小。
	/// </summary>
	internal TextBox txtWeiyangReputationMin;

	/// <summary>
	/// txt未央Reputation最大。
	/// </summary>
	internal TextBox txtWeiyangReputationMax;

	/// <summary>
	/// lbl未央Reputation非e。
	/// </summary>
	internal Label lblWeiyangReputationNote;

	/// <summary>
	/// panel白图地图设置s。
	/// </summary>
	internal Panel panelWhiteMapSettings;

	/// <summary>
	/// lbl白图地图标题。
	/// </summary>
	internal Label lblWhiteMapTitle;

	/// <summary>
	/// chkClaim奖励。
	/// </summary>
	internal CheckBox chkClaimReward;

	/// <summary>
	/// chk首次Tier深渊。
	/// </summary>
	internal CheckBox chkFirstTierAbyss;

	/// <summary>
	/// cmbChosen副本等级。
	/// </summary>
	internal ComboBox cmbChosenDungeonLevel;

	/// <summary>
	/// lbl运行模式。
	/// </summary>
	internal Label lblRunMode;

	/// <summary>
	/// cmbLoot进程ing模式。
	/// </summary>
	internal ComboBox cmbLootProcessingMode;

	/// <summary>
	/// lblRepair模式。
	/// </summary>
	internal Label lblRepairMode;

	/// <summary>
	/// txt在ventory金币。
	/// </summary>
	internal TextBox txtInventoryGold;

	/// <summary>
	/// lbl在ventory金币。
	/// </summary>
	internal Label lblInventoryGold;

	/// <summary>
	/// chk畅玩。
	/// </summary>
	internal CheckBox chkOneday;

	/// <summary>
	/// txt畅玩1。
	/// </summary>
	internal TextBox txtOneday1;

	/// <summary>
	/// txt畅玩2。
	/// </summary>
	internal TextBox txtOneday2;

	/// <summary>
	/// panelSpecial设置s。
	/// </summary>
	internal Panel panelSpecialSettings;

	/// <summary>
	/// lblSpecial标题。
	/// </summary>
	internal Label lblSpecialTitle;

	/// <summary>
	/// chk兑换Cube用于司南票。
	/// </summary>
	internal CheckBox chkExchangeCubeForTicket;

	/// <summary>
	/// chk兑换Essence用于司南票。
	/// </summary>
	internal CheckBox chkExchangeEssenceForTicket;

	/// <summary>
	/// chk兑换Soul用于司南票。
	/// </summary>
	internal CheckBox chkExchangeSoulForTicket;

	/// <summary>
	/// cmbSpecial类型。
	/// </summary>
	internal ComboBox cmbSpecialType;

	/// <summary>
	/// lblSpecial类型。
	/// </summary>
	internal Label lblSpecialType;

	/// <summary>
	/// txtSp_O_J纵坐标min。
	/// </summary>
	internal TextBox txtSp_O_JYmin;

	/// <summary>
	/// lblSpecial整数erval。
	/// </summary>
	internal Label lblSpecialInterval;

	/// <summary>
	/// cmbPriority。
	/// </summary>
	internal ComboBox cmbPriority;

	/// <summary>
	/// lblPriority。
	/// </summary>
	internal Label lblPriority;

	/// <summary>
	/// txtSp_O_SPmin。
	/// </summary>
	internal TextBox txtSp_O_SPmin;

	/// <summary>
	/// lblSpecial数量。
	/// </summary>
	internal Label lblSpecialCount;

	/// <summary>
	/// txtWeilan1。
	/// </summary>
	internal TextBox txtWeilan1;

	/// <summary>
	/// chkWeilan。
	/// </summary>
	internal CheckBox chkWeilan;

	/// <summary>
	/// txtWeilan2。
	/// </summary>
	internal TextBox txtWeilan2;

	/// <summary>
	/// txtChenyue1。
	/// </summary>
	internal TextBox txtChenyue1;

	/// <summary>
	/// chkChenyue。
	/// </summary>
	internal CheckBox chkChenyue;

	/// <summary>
	/// 地形栅格走位（实验）勾选框。
	/// </summary>
	internal CheckBox chkGridNav;

	/// <summary>
	/// txtChenyue2。
	/// </summary>
	internal TextBox txtChenyue2;

	/// <summary>
	/// chk商店ping。
	/// </summary>
	internal CheckBox chkShopping;

	/// <summary>
	/// txt材料商店ping。
	/// </summary>
	internal TextBox txtMaterialShopping;

	/// <summary>
	/// group框自定义1。
	/// </summary>
	internal GroupBox groupBoxCustom1;

	/// <summary>
	/// group框自定义2。
	/// </summary>
	internal GroupBox groupBoxCustom2;

	/// <summary>
	/// group框自定义3。
	/// </summary>
	internal GroupBox groupBoxCustom3;

	/// <summary>
	/// group框自定义4。
	/// </summary>
	internal GroupBox groupBoxCustom4;

	/// <summary>
	/// group框自定义5。
	/// </summary>
	internal GroupBox groupBoxCustom5;

	/// <summary>
	/// group框1。
	/// </summary>
	internal GroupBox groupBox1;

	/// <summary>
	/// group框2。
	/// </summary>
	internal GroupBox groupBox2;

	/// <summary>
	/// txtFj_数量。
	/// </summary>
	internal TextBox txtFj_Count;

	/// <summary>
	/// label3。
	/// </summary>
	internal Label label3;

	/// <summary>
	/// label4。
	/// </summary>
	internal Label label4;

	/// <summary>
	/// txtSp_T_QT。
	/// </summary>
	internal TextBox txtSp_T_QT;

	/// <summary>
	/// txtSp_O_SLmax。
	/// </summary>
	internal TextBox txtSp_O_SLmax;

	/// <summary>
	/// txtSp_O_SPmax。
	/// </summary>
	internal TextBox txtSp_O_SPmax;

	/// <summary>
	/// txtSp_O_J纵坐标max。
	/// </summary>
	internal TextBox txtSp_O_JYmax;

	/// <summary>
	/// label5。
	/// </summary>
	internal Label label5;

	/// <summary>
	/// txtSp_O_SLmin。
	/// </summary>
	internal TextBox txtSp_O_SLmin;

	/// <summary>
	/// txtReservedFragments。
	/// </summary>
	internal TextBox txtReservedFragments;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label18;

	/// <summary>
	/// txtFusionDelay。
	/// </summary>
	internal TextBox txtFusionDelay;

	/// <summary>
	/// lblFusionDelay。
	/// </summary>
	internal Label lblFusionDelay;

	/// <summary>
	/// chkReceive邮件是否启用。
	/// </summary>
	internal CheckBox chkReceiveMailEnabled;

	/// <summary>
	/// chkPriority邮件是否启用。
	/// </summary>
	internal CheckBox chkPriorityMailEnabled;

	/// <summary>
	/// btn打开组队客户端。
	/// </summary>
	internal Button btnOpenTeamClient;

	/// <summary>
	/// txtSp_T_SLmax。
	/// </summary>
	internal TextBox txtSp_T_SLmax;

	/// <summary>
	/// txtSp_T_SPmax。
	/// </summary>
	internal TextBox txtSp_T_SPmax;

	/// <summary>
	/// txtSp_T_J纵坐标max。
	/// </summary>
	internal TextBox txtSp_T_JYmax;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label11;

	/// <summary>
	/// txtSp_T_SLmin。
	/// </summary>
	internal TextBox txtSp_T_SLmin;

	/// <summary>
	/// txtSp_T_SPmin。
	/// </summary>
	internal TextBox txtSp_T_SPmin;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label12;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label13;

	/// <summary>
	/// txtSp_T_J纵坐标min。
	/// </summary>
	internal TextBox txtSp_T_JYmin;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label10;

	/// <summary>
	/// cmbSp_DLL。
	/// </summary>
	internal ComboBox cmbSp_DLL;

	/// <summary>
	/// chkSp_PS。
	/// </summary>
	internal CheckBox chkSp_PS;

	/// <summary>
	/// label9。
	/// </summary>
	internal Label label9;

	/// <summary>
	/// cmbSp_CT。
	/// </summary>
	internal ComboBox cmbSp_CT;

	/// <summary>
	/// label8。
	/// </summary>
	internal Label label8;

	/// <summary>
	/// label7。
	/// </summary>
	internal Label label7;

	/// <summary>
	/// txtSp_O_CT。
	/// </summary>
	internal TextBox txtSp_O_CT;

	/// <summary>
	/// label6。
	/// </summary>
	internal Label label6;

	/// <summary>
	/// txtSp_O_QT。
	/// </summary>
	internal TextBox txtSp_O_QT;

	/// <summary>
	/// cmbFj_B横坐标纵坐标Grade。
	/// </summary>
	internal ComboBox cmbFj_BXYGrade;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label17;

	/// <summary>
	/// chkFj_affixFilter。
	/// </summary>
	internal CheckBox chkFj_affixFilter;

	/// <summary>
	/// grpAffixFilter。
	/// </summary>
	internal GroupBox grpAffixFilter;

	/// <summary>
	/// chk技能攻击。
	/// </summary>
	internal CheckBox chkSkillAttack;

	/// <summary>
	/// chk技能等级。
	/// </summary>
	internal CheckBox chkSkillLevel;

	/// <summary>
	/// chk治疗增益。
	/// </summary>
	internal CheckBox chkHealBuff;

	/// <summary>
	/// chk添加itionalDamage。
	/// </summary>
	internal CheckBox chkAdditionalDamage;

	/// <summary>
	/// chkElementalGrant。
	/// </summary>
	internal CheckBox chkElementalGrant;

	/// <summary>
	/// chkElementalResist。
	/// </summary>
	internal CheckBox chkElementalResist;

	/// <summary>
	/// chkAttribute值。
	/// </summary>
	internal CheckBox chkAttributeValue;

	/// <summary>
	/// cmbFj_B横坐标纵坐标交易Typ。
	/// </summary>
	internal ComboBox cmbFj_BXYTradeTyp;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label16;

	/// <summary>
	/// cmbFj_纵坐标R交易类型。
	/// </summary>
	internal ComboBox cmbFj_YRTradeType;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label15;

	/// <summary>
	/// txtFj纵坐标rlmax。
	/// </summary>
	internal TextBox txtFjYrlmax;

	/// <summary>
	/// txtFj纵坐标rlmin。
	/// </summary>
	internal TextBox txtFjYrlmin;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label14;

	/// <summary>
	/// txt横坐标p_数量。
	/// </summary>
	internal TextBox txtXp_Count;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label27;

	/// <summary>
	/// cmb司南票类型。
	/// </summary>
	internal ComboBox cmbTicketType;

	/// <summary>
	/// lbl司南票类型。
	/// </summary>
	internal Label lblTicketType;

	/// <summary>
	/// group框4。
	/// </summary>
	internal GroupBox groupBox4;

	/// <summary>
	/// cmb横坐标p_组队1Probability。
	/// </summary>
	internal ComboBox cmbXp_Team1Probability;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label21;

	/// <summary>
	/// cmb横坐标p_组队1Entry。
	/// </summary>
	internal ComboBox cmbXp_Team1Entry;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label22;

	/// <summary>
	/// txt横坐标p_组队1_max。
	/// </summary>
	internal TextBox txtXp_Team1_max;

	/// <summary>
	/// txt横坐标p_组队1_min。
	/// </summary>
	internal TextBox txtXp_Team1_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label23;

	/// <summary>
	/// group框3。
	/// </summary>
	internal GroupBox groupBox3;

	/// <summary>
	/// cmb横坐标p_Solo1Probability。
	/// </summary>
	internal ComboBox cmbXp_Solo1Probability;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label19;

	/// <summary>
	/// cmb横坐标p_Solo1Entry。
	/// </summary>
	internal ComboBox cmbXp_Solo1Entry;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label20;

	/// <summary>
	/// txt横坐标p_Solo1_max。
	/// </summary>
	internal TextBox txtXp_Solo1_max;

	/// <summary>
	/// txt横坐标p_Solo1_min。
	/// </summary>
	internal TextBox txtXp_Solo1_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label24;

	/// <summary>
	/// cmb交易类型。
	/// </summary>
	internal ComboBox cmbTradeType;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label33;

	/// <summary>
	/// txtMg纵坐标rlmax。
	/// </summary>
	internal TextBox txtMgYrlmax;

	/// <summary>
	/// txtMg纵坐标rlmin。
	/// </summary>
	internal TextBox txtMgYrlmin;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label32;

	/// <summary>
	/// group框6。
	/// </summary>
	internal GroupBox groupBox6;

	/// <summary>
	/// cmbT交易类型。
	/// </summary>
	internal ComboBox cmbTTradeType;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label28;

	/// <summary>
	/// txtMg_T_max。
	/// </summary>
	internal TextBox txtMg_T_max;

	/// <summary>
	/// txtMg_T_min。
	/// </summary>
	internal TextBox txtMg_T_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label31;

	/// <summary>
	/// group框5。
	/// </summary>
	internal GroupBox groupBox5;

	/// <summary>
	/// cmbO交易类型。
	/// </summary>
	internal ComboBox cmbOTradeType;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label29;

	/// <summary>
	/// txtMg_O_max。
	/// </summary>
	internal TextBox txtMg_O_max;

	/// <summary>
	/// txtMg_O_min。
	/// </summary>
	internal TextBox txtMg_O_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label30;

	/// <summary>
	/// txtSjT。
	/// </summary>
	internal CheckBox txtSjT;

	/// <summary>
	/// txtSjO。
	/// </summary>
	internal CheckBox txtSjO;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label36;

	/// <summary>
	/// txtSj_Conut。
	/// </summary>
	internal TextBox txtSj_Conut;

	/// <summary>
	/// cmbComparison。
	/// </summary>
	internal ComboBox cmbComparison;

	/// <summary>
	/// rdo默认。
	/// </summary>
	internal RadioButton rdoDefault;

	/// <summary>
	/// rdoOthers。
	/// </summary>
	internal RadioButton rdoOthers;

	/// <summary>
	/// chkDont出售Beast司南票。
	/// </summary>
	internal CheckBox chkDontSellBeastTicket;

	/// <summary>
	/// chkSj_strangeEntry。
	/// </summary>
	internal CheckBox chkSj_strangeEntry;

	/// <summary>
	/// chkSj_denyEntry。
	/// </summary>
	internal CheckBox chkSj_denyEntry;

	/// <summary>
	/// txtSj_T_max。
	/// </summary>
	internal TextBox txtSj_T_max;

	/// <summary>
	/// txtSj_T_min。
	/// </summary>
	internal TextBox txtSj_T_min;

	/// <summary>
	/// txtSj_O_max。
	/// </summary>
	internal TextBox txtSj_O_max;

	/// <summary>
	/// txtSj_O_min。
	/// </summary>
	internal TextBox txtSj_O_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label37;

	/// <summary>
	/// chkSj在。
	/// </summary>
	internal CheckBox chkSjOn;

	/// <summary>
	/// chk横坐标pON。
	/// </summary>
	internal CheckBox chkXpON;

	/// <summary>
	/// chkMg在。
	/// </summary>
	internal CheckBox chkMgOn;

	/// <summary>
	/// btnWash司南票。
	/// </summary>
	internal Button btnWashTicket;

	/// <summary>
	/// btnFull怪物。
	/// </summary>
	internal Button btnFullMonster;

	/// <summary>
	/// btn司南票。
	/// </summary>
	internal Button btnTicket;

	/// <summary>
	/// btn分解。
	/// </summary>
	internal Button btnDecompose;

	/// <summary>
	/// chkWear纵坐标urong。
	/// </summary>
	internal CheckBox chkWearYurong;

	/// <summary>
	/// cmb横坐标p_组队1怪物。
	/// </summary>
	internal ComboBox cmbXp_Team1Monster;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label39;

	/// <summary>
	/// chkSp_DB。
	/// </summary>
	internal CheckBox chkSp_DB;

	/// <summary>
	/// txtSp_T_DK。
	/// </summary>
	internal TextBox txtSp_T_DK;

	/// <summary>
	/// chkSp_DK。
	/// </summary>
	internal CheckBox chkSp_DK;

	/// <summary>
	/// txtSp_T_DB。
	/// </summary>
	internal TextBox txtSp_T_DB;

	/// <summary>
	/// chkMerge。
	/// </summary>
	internal CheckBox chkMerge;

	/// <summary>
	/// txtMergeSolo最大。
	/// </summary>
	internal TextBox txtMergeSoloMax;

	/// <summary>
	/// txtMergeSolo最小。
	/// </summary>
	internal TextBox txtMergeSoloMin;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label41;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label40;

	/// <summary>
	/// txtMerge组队最大。
	/// </summary>
	internal TextBox txtMergeTeamMax;

	/// <summary>
	/// txtMerge组队最小。
	/// </summary>
	internal TextBox txtMergeTeamMin;

	/// <summary>
	/// txt返回town时间。
	/// </summary>
	internal TextBox txtReturntownTime;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label42;

	/// <summary>
	/// group框7。
	/// </summary>
	internal GroupBox groupBox7;

	/// <summary>
	/// chkMergeCt。
	/// </summary>
	internal CheckBox chkMergeCt;

	/// <summary>
	/// chkMerge横坐标s。
	/// </summary>
	internal CheckBox chkMergeXs;

	/// <summary>
	/// chkMergeMg。
	/// </summary>
	internal CheckBox chkMergeMg;

	/// <summary>
	/// txt列表ed时间。
	/// </summary>
	internal TextBox txtListedTime;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label43;

	/// <summary>
	/// txtReservedHP。
	/// </summary>
	internal TextBox txtReservedHP;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label34;

	/// <summary>
	/// cmb价格序号。
	/// </summary>
	internal ComboBox cmbPriceIndex;

	/// <summary>
	/// cmb横坐标p_Solo2Probability。
	/// </summary>
	internal ComboBox cmbXp_Solo2Probability;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label44;

	/// <summary>
	/// cmb横坐标p_Solo2Entry。
	/// </summary>
	internal ComboBox cmbXp_Solo2Entry;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label45;

	/// <summary>
	/// txt横坐标p_Solo2_max。
	/// </summary>
	internal TextBox txtXp_Solo2_max;

	/// <summary>
	/// txt横坐标p_Solo2_min。
	/// </summary>
	internal TextBox txtXp_Solo2_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label46;

	/// <summary>
	/// cmb横坐标p_组队1B横坐标纵坐标Grade。
	/// </summary>
	internal ComboBox cmbXp_Team1BXYGrade;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label47;

	/// <summary>
	/// cmb横坐标p_组队1B横坐标纵坐标交易Typ。
	/// </summary>
	internal ComboBox cmbXp_Team1BXYTradeTyp;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label48;

	/// <summary>
	/// cmb横坐标p_组队2B横坐标纵坐标Grade。
	/// </summary>
	internal ComboBox cmbXp_Team2BXYGrade;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label49;

	/// <summary>
	/// cmb横坐标p_组队2B横坐标纵坐标交易Typ。
	/// </summary>
	internal ComboBox cmbXp_Team2BXYTradeTyp;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label50;

	/// <summary>
	/// cmb横坐标p_组队2怪物。
	/// </summary>
	internal ComboBox cmbXp_Team2Monster;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label51;

	/// <summary>
	/// cmb横坐标p_组队2Probability。
	/// </summary>
	internal ComboBox cmbXp_Team2Probability;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label52;

	/// <summary>
	/// cmb横坐标p_组队2Entry。
	/// </summary>
	internal ComboBox cmbXp_Team2Entry;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label53;

	/// <summary>
	/// txt横坐标p_组队2_max。
	/// </summary>
	internal TextBox txtXp_Team2_max;

	/// <summary>
	/// txt横坐标p_组队2_min。
	/// </summary>
	internal TextBox txtXp_Team2_min;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label54;

	/// <summary>
	/// cmb横坐标p_Solo2B横坐标纵坐标Grade。
	/// </summary>
	internal ComboBox cmbXp_Solo2BXYGrade;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label57;

	/// <summary>
	/// cmb横坐标p_Solo2B横坐标纵坐标交易Typ。
	/// </summary>
	internal ComboBox cmbXp_Solo2BXYTradeTyp;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label58;

	/// <summary>
	/// cmb横坐标p_Solo1B横坐标纵坐标Grade。
	/// </summary>
	internal ComboBox cmbXp_Solo1BXYGrade;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label56;

	/// <summary>
	/// cmb横坐标p_Solo1B横坐标纵坐标交易Typ。
	/// </summary>
	internal ComboBox cmbXp_Solo1BXYTradeTyp;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label55;

	/// <summary>
	/// group框邮件。
	/// </summary>
	internal GroupBox groupBoxMail;

	/// <summary>
	/// chk邮件BeforeChange角色。
	/// </summary>
	internal CheckBox chkMailBeforeChangeRole;

	/// <summary>
	/// lbl邮件开始数量。
	/// </summary>
	internal Label lblMailStartCount;

	/// <summary>
	/// txt邮件开始数量。
	/// </summary>
	internal TextBox txtMailStartCount;

	/// <summary>
	/// chk邮件Solo。
	/// </summary>
	internal CheckBox chkMailSolo;

	/// <summary>
	/// txt邮件Solo最小。
	/// </summary>
	internal TextBox txtMailSoloMin;

	/// <summary>
	/// txt邮件Solo最大。
	/// </summary>
	internal TextBox txtMailSoloMax;

	/// <summary>
	/// lbl邮件Solo类型。
	/// </summary>
	internal Label lblMailSoloType;

	/// <summary>
	/// cmb邮件Solo类型。
	/// </summary>
	internal ComboBox cmbMailSoloType;

	/// <summary>
	/// chk邮件组队。
	/// </summary>
	internal CheckBox chkMailTeam;

	/// <summary>
	/// txt邮件组队最小。
	/// </summary>
	internal TextBox txtMailTeamMin;

	/// <summary>
	/// txt邮件组队最大。
	/// </summary>
	internal TextBox txtMailTeamMax;

	/// <summary>
	/// lbl邮件组队类型。
	/// </summary>
	internal Label lblMailTeamType;

	/// <summary>
	/// cmb邮件组队类型。
	/// </summary>
	internal ComboBox cmbMailTeamType;

	/// <summary>
	/// chk邮件Full怪物。
	/// </summary>
	internal CheckBox chkMailFullMonster;

	/// <summary>
	/// chk邮件Trial。
	/// </summary>
	internal CheckBox chkMailTrial;

	/// <summary>
	/// txt邮件Trial最小。
	/// </summary>
	internal TextBox txtMailTrialMin;

	/// <summary>
	/// txt邮件Trial最大。
	/// </summary>
	internal TextBox txtMailTrialMax;

	/// <summary>
	/// chk金币Coin金库。
	/// </summary>
	internal CheckBox chkGoldCoinVault;

	/// <summary>
	/// txtBanknoteFragment。
	/// </summary>
	internal TextBox txtBanknoteFragment;

	/// <summary>
	/// 编译器生成的状态机字段，不要手改。
	/// </summary>
	internal Label label25;

	/// <summary>
	/// txt切换最大。
	/// </summary>
	internal TextBox txtSwitchMax;

	/// <summary>
	/// txt切换最小。
	/// </summary>
	internal TextBox txtSwitchMin;

	/// <summary>
	/// chk白图地图未央。
	/// </summary>
	internal CheckBox chkWhiteMapWeiyang;

	/// <summary>
	/// chk怀纳。
	/// </summary>
	internal CheckBox chkRadiance;

	/// <summary>
	/// chk此生。
	/// </summary>
	internal CheckBox chkLife;

	/// <summary>
	/// chk千海。
	/// </summary>
	internal CheckBox chkQianHai;

	#endregion

	/// <summary>
	/// 释放。
	/// </summary>
	protected override void Dispose(bool _2DAFF902)
	{
		if (_2DAFF902 && E09A6D04 != null)
		{
			E09A6D04.Dispose();
		}
		base.Dispose(_2DAFF902);
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingForm));
		panelHeader = new Panel();
		btnClose = new Button();
		btnMinimize = new Button();
		lblTitle = new Label();
		label37 = new Label();
		panelMain = new Panel();
		panelGameSettings = new Panel();
		txtMaterialCollection = new TextBox();
		txtSwitchMax = new TextBox();
		txtSwitchMin = new TextBox();
		chkWhiteMapWeiyang = new CheckBox();
		chkGoldCoinVault = new CheckBox();
		txtReturntownTime = new TextBox();
		label42 = new Label();
		lblGameTitle = new Label();
		txtFatigue = new TextBox();
		lblFatigue = new Label();
		txtCharacterCount = new TextBox();
		lblCharacterCount = new Label();
		chkItemFilter = new CheckBox();
		chkMaterialStorage = new CheckBox();
		chkSkillClear = new CheckBox();
		txtRefreshTime = new TextBox();
		lblRefreshTime = new Label();
		txtHealthPercent = new TextBox();
		lblHealthPercent = new Label();
		chkSmartWhiteMapWeiyang = new CheckBox();
		txtWeiyangReputationMax = new TextBox();
		txtWeiyangReputationMin = new TextBox();
		lblWeiyangReputationNote = new Label();
		chkDeathRevive = new CheckBox();
		btnOpenTeamClient = new Button();
		panelProgramSettings = new Panel();
		trackOpacity = new TrackBar();
		lblOpacityValue = new Label();
		rdoMeowReminder = new RadioButton();
		txtCustomInput = new TextBox();
		lblProgramTitle = new Label();
		lblOpacity = new Label();
		chkRememberPosition = new CheckBox();
		rdoOtherOption = new RadioButton();
		panelWhiteMapSettings = new Panel();
		chkQianHai = new CheckBox();
		chkRadiance = new CheckBox();
		chkLife = new CheckBox();
		txtOneday1 = new TextBox();
		chkOneday = new CheckBox();
		chkFirstTierAbyss = new CheckBox();
		txtMaterialShopping = new TextBox();
		chkShopping = new CheckBox();
		txtWeilan1 = new TextBox();
		chkWeilan = new CheckBox();
		txtWeilan2 = new TextBox();
		txtChenyue1 = new TextBox();
		chkChenyue = new CheckBox();
		chkGridNav = new CheckBox();
		txtChenyue2 = new TextBox();
		lblWhiteMapTitle = new Label();
		chkClaimReward = new CheckBox();
		cmbChosenDungeonLevel = new ComboBox();
		lblRunMode = new Label();
		cmbLootProcessingMode = new ComboBox();
		lblRepairMode = new Label();
		txtInventoryGold = new TextBox();
		lblInventoryGold = new Label();
		txtOneday2 = new TextBox();
		lblSpecialTitle = new Label();
		panelSpecialSettings = new Panel();
		groupBoxCustom5 = new GroupBox();
		cmbPriceIndex = new ComboBox();
		rdoOthers = new RadioButton();
		txtSjT = new CheckBox();
		txtSjO = new CheckBox();
		label36 = new Label();
		txtSj_Conut = new TextBox();
		cmbComparison = new ComboBox();
		rdoDefault = new RadioButton();
		chkSj_strangeEntry = new CheckBox();
		chkSj_denyEntry = new CheckBox();
		txtSj_T_max = new TextBox();
		txtSj_T_min = new TextBox();
		txtSj_O_max = new TextBox();
		txtSj_O_min = new TextBox();
		chkDontSellBeastTicket = new CheckBox();
		groupBoxMail = new GroupBox();
		chkMailBeforeChangeRole = new CheckBox();
		lblMailStartCount = new Label();
		txtMailStartCount = new TextBox();
		chkMailSolo = new CheckBox();
		txtMailSoloMin = new TextBox();
		txtMailSoloMax = new TextBox();
		lblMailSoloType = new Label();
		cmbMailSoloType = new ComboBox();
		chkMailTeam = new CheckBox();
		txtMailTeamMin = new TextBox();
		txtMailTeamMax = new TextBox();
		lblMailTeamType = new Label();
		cmbMailTeamType = new ComboBox();
		chkMailFullMonster = new CheckBox();
		chkMailTrial = new CheckBox();
		txtMailTrialMin = new TextBox();
		txtMailTrialMax = new TextBox();
		txtReservedHP = new TextBox();
		chkMerge = new CheckBox();
		label34 = new Label();
		txtListedTime = new TextBox();
		label43 = new Label();
		groupBox7 = new GroupBox();
		chkMergeMg = new CheckBox();
		chkMergeCt = new CheckBox();
		chkMergeXs = new CheckBox();
		txtMergeTeamMin = new TextBox();
		txtMergeSoloMin = new TextBox();
		label41 = new Label();
		label40 = new Label();
		txtMergeTeamMax = new TextBox();
		txtMergeSoloMax = new TextBox();
		chkWearYurong = new CheckBox();
		chkSjOn = new CheckBox();
		chkXpON = new CheckBox();
		chkMgOn = new CheckBox();
		txtReservedFragments = new TextBox();
		label18 = new Label();
		txtFusionDelay = new TextBox();
		lblFusionDelay = new Label();
		chkReceiveMailEnabled = new CheckBox();
		chkPriorityMailEnabled = new CheckBox();
		chkExchangeCubeForTicket = new CheckBox();
		chkExchangeEssenceForTicket = new CheckBox();
		chkExchangeSoulForTicket = new CheckBox();
		groupBoxCustom1 = new GroupBox();
		groupBox2 = new GroupBox();
		txtSp_T_DK = new TextBox();
		chkSp_DK = new CheckBox();
		txtSp_T_DB = new TextBox();
		chkSp_DB = new CheckBox();
		txtSp_T_SLmax = new TextBox();
		txtSp_T_SPmax = new TextBox();
		txtSp_T_JYmax = new TextBox();
		label11 = new Label();
		txtSp_T_SLmin = new TextBox();
		txtSp_T_SPmin = new TextBox();
		label12 = new Label();
		label13 = new Label();
		txtSp_T_JYmin = new TextBox();
		label10 = new Label();
		txtSp_T_QT = new TextBox();
		groupBox1 = new GroupBox();
		cmbSp_DLL = new ComboBox();
		chkSp_PS = new CheckBox();
		label9 = new Label();
		cmbSp_CT = new ComboBox();
		label8 = new Label();
		label7 = new Label();
		txtSp_O_CT = new TextBox();
		label6 = new Label();
		txtSp_O_QT = new TextBox();
		txtSp_O_SLmax = new TextBox();
		txtSp_O_SPmax = new TextBox();
		txtSp_O_JYmax = new TextBox();
		label5 = new Label();
		txtSp_O_SLmin = new TextBox();
		txtSp_O_SPmin = new TextBox();
		lblSpecialCount = new Label();
		lblPriority = new Label();
		txtSp_O_JYmin = new TextBox();
		lblSpecialType = new Label();
		cmbPriority = new ComboBox();
		lblSpecialInterval = new Label();
		cmbSpecialType = new ComboBox();
		groupBoxCustom2 = new GroupBox();
		grpAffixFilter = new GroupBox();
		chkSkillAttack = new CheckBox();
		chkSkillLevel = new CheckBox();
		chkHealBuff = new CheckBox();
		chkAdditionalDamage = new CheckBox();
		chkElementalGrant = new CheckBox();
		chkElementalResist = new CheckBox();
		chkAttributeValue = new CheckBox();
		cmbFj_BXYGrade = new ComboBox();
		label17 = new Label();
		chkFj_affixFilter = new CheckBox();
		cmbFj_BXYTradeTyp = new ComboBox();
		label16 = new Label();
		cmbFj_YRTradeType = new ComboBox();
		label15 = new Label();
		txtFjYrlmax = new TextBox();
		txtFjYrlmin = new TextBox();
		label14 = new Label();
		label4 = new Label();
		txtFj_Count = new TextBox();
		label3 = new Label();
		groupBoxCustom3 = new GroupBox();
		txtBanknoteFragment = new TextBox();
		label25 = new Label();
		txtXp_Count = new TextBox();
		label27 = new Label();
		cmbTicketType = new ComboBox();
		lblTicketType = new Label();
		groupBox4 = new GroupBox();
		cmbXp_Team2BXYGrade = new ComboBox();
		label49 = new Label();
		cmbXp_Team2BXYTradeTyp = new ComboBox();
		label50 = new Label();
		cmbXp_Team2Monster = new ComboBox();
		label51 = new Label();
		cmbXp_Team2Probability = new ComboBox();
		label52 = new Label();
		cmbXp_Team2Entry = new ComboBox();
		label53 = new Label();
		txtXp_Team2_max = new TextBox();
		txtXp_Team2_min = new TextBox();
		label54 = new Label();
		cmbXp_Team1BXYGrade = new ComboBox();
		label47 = new Label();
		cmbXp_Team1BXYTradeTyp = new ComboBox();
		label48 = new Label();
		cmbXp_Team1Monster = new ComboBox();
		label39 = new Label();
		cmbXp_Team1Probability = new ComboBox();
		label21 = new Label();
		cmbXp_Team1Entry = new ComboBox();
		label22 = new Label();
		txtXp_Team1_max = new TextBox();
		txtXp_Team1_min = new TextBox();
		label23 = new Label();
		groupBox3 = new GroupBox();
		cmbXp_Solo2BXYGrade = new ComboBox();
		label57 = new Label();
		cmbXp_Solo2BXYTradeTyp = new ComboBox();
		label58 = new Label();
		cmbXp_Solo1BXYGrade = new ComboBox();
		label56 = new Label();
		cmbXp_Solo1BXYTradeTyp = new ComboBox();
		label55 = new Label();
		cmbXp_Solo2Probability = new ComboBox();
		label44 = new Label();
		cmbXp_Solo2Entry = new ComboBox();
		label45 = new Label();
		txtXp_Solo2_max = new TextBox();
		txtXp_Solo2_min = new TextBox();
		label46 = new Label();
		cmbXp_Solo1Probability = new ComboBox();
		label19 = new Label();
		cmbXp_Solo1Entry = new ComboBox();
		label20 = new Label();
		txtXp_Solo1_max = new TextBox();
		txtXp_Solo1_min = new TextBox();
		label24 = new Label();
		groupBoxCustom4 = new GroupBox();
		cmbTradeType = new ComboBox();
		label33 = new Label();
		txtMgYrlmax = new TextBox();
		txtMgYrlmin = new TextBox();
		label32 = new Label();
		groupBox6 = new GroupBox();
		cmbTTradeType = new ComboBox();
		label28 = new Label();
		txtMg_T_max = new TextBox();
		txtMg_T_min = new TextBox();
		label31 = new Label();
		groupBox5 = new GroupBox();
		cmbOTradeType = new ComboBox();
		label29 = new Label();
		txtMg_O_max = new TextBox();
		txtMg_O_min = new TextBox();
		label30 = new Label();
		btnWashTicket = new Button();
		btnDecompose = new Button();
		btnTicket = new Button();
		btnFullMonster = new Button();
		panelHeader.SuspendLayout();
		panelMain.SuspendLayout();
		panelGameSettings.SuspendLayout();
		panelProgramSettings.SuspendLayout();
		((ISupportInitialize)trackOpacity).BeginInit();
		panelWhiteMapSettings.SuspendLayout();
		panelSpecialSettings.SuspendLayout();
		groupBoxCustom5.SuspendLayout();
		groupBoxMail.SuspendLayout();
		groupBox7.SuspendLayout();
		groupBoxCustom1.SuspendLayout();
		groupBox2.SuspendLayout();
		groupBox1.SuspendLayout();
		groupBoxCustom2.SuspendLayout();
		grpAffixFilter.SuspendLayout();
		groupBoxCustom3.SuspendLayout();
		groupBox4.SuspendLayout();
		groupBox3.SuspendLayout();
		groupBoxCustom4.SuspendLayout();
		groupBox6.SuspendLayout();
		groupBox5.SuspendLayout();
		SuspendLayout();
		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Controls.Add(label37);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(1418, 50);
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
		btnClose.Location = new Point(1380, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(35, 25);
		btnClose.TabIndex = 2;
		btnClose.Text = "x";
		btnClose.UseVisualStyleBackColor = false;
		btnClose.Click += btnClose_Click;
		btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMinimize.BackColor = Color.Transparent;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 65);
		btnMinimize.FlatStyle = FlatStyle.Flat;
		btnMinimize.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = Color.White;
		btnMinimize.Location = new Point(1342, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new Size(35, 25);
		btnMinimize.TabIndex = 1;
		btnMinimize.Text = "–";
		btnMinimize.UseVisualStyleBackColor = false;
		btnMinimize.Click += btnMinimize_Click;
		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblTitle.ForeColor = Color.White;
		lblTitle.Location = new Point(15, 15);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(39, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "配置";
		lblTitle.MouseDown += panelHeader_MouseDown;
		lblTitle.MouseMove += panelHeader_MouseMove;
		lblTitle.MouseUp += panelHeader_MouseUp;
		label37.AutoSize = true;
		label37.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		label37.ForeColor = Color.Red;
		label37.Location = new Point(592, 28);
		label37.Name = "label37";
		label37.Size = new Size(271, 19);
		label37.TabIndex = 33;
		label37.Text = "低调使用，请勿宣传/推广/装B/截图/倒卖";
		panelMain.BackColor = Color.FromArgb(32, 32, 36);
		panelMain.Controls.Add(panelGameSettings);
		panelMain.Controls.Add(btnOpenTeamClient);
		panelMain.Controls.Add(panelProgramSettings);
		panelMain.Controls.Add(panelWhiteMapSettings);
		panelMain.Controls.Add(lblSpecialTitle);
		panelMain.Controls.Add(panelSpecialSettings);
		panelMain.Controls.Add(btnWashTicket);
		panelMain.Controls.Add(btnDecompose);
		panelMain.Controls.Add(btnTicket);
		panelMain.Controls.Add(btnFullMonster);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 50);
		panelMain.Name = "panelMain";
		panelMain.Padding = new Padding(12);
		panelMain.Size = new Size(1418, 746);
		panelMain.TabIndex = 1;
		panelGameSettings.BackColor = Color.FromArgb(25, 25, 28);
		panelGameSettings.Controls.Add(txtMaterialCollection);
		panelGameSettings.Controls.Add(txtSwitchMax);
		panelGameSettings.Controls.Add(txtSwitchMin);
		panelGameSettings.Controls.Add(chkWhiteMapWeiyang);
		panelGameSettings.Controls.Add(chkGoldCoinVault);
		panelGameSettings.Controls.Add(txtReturntownTime);
		panelGameSettings.Controls.Add(label42);
		panelGameSettings.Controls.Add(lblGameTitle);
		panelGameSettings.Controls.Add(txtFatigue);
		panelGameSettings.Controls.Add(lblFatigue);
		panelGameSettings.Controls.Add(txtCharacterCount);
		panelGameSettings.Controls.Add(lblCharacterCount);
		panelGameSettings.Controls.Add(chkItemFilter);
		panelGameSettings.Controls.Add(chkMaterialStorage);
		panelGameSettings.Controls.Add(chkSkillClear);
		panelGameSettings.Controls.Add(txtRefreshTime);
		panelGameSettings.Controls.Add(lblRefreshTime);
		panelGameSettings.Controls.Add(txtHealthPercent);
		panelGameSettings.Controls.Add(lblHealthPercent);
		panelGameSettings.Controls.Add(chkSmartWhiteMapWeiyang);
		panelGameSettings.Controls.Add(txtWeiyangReputationMax);
		panelGameSettings.Controls.Add(txtWeiyangReputationMin);
		panelGameSettings.Controls.Add(lblWeiyangReputationNote);
		panelGameSettings.Controls.Add(chkDeathRevive);
		panelGameSettings.Location = new Point(15, 128);
		panelGameSettings.Name = "panelGameSettings";
		panelGameSettings.Size = new Size(453, 205);
		panelGameSettings.TabIndex = 1;
		txtMaterialCollection.BackColor = Color.FromArgb(40, 40, 44);
		txtMaterialCollection.BorderStyle = BorderStyle.FixedSingle;
		txtMaterialCollection.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMaterialCollection.ForeColor = Color.White;
		txtMaterialCollection.Location = new Point(226, 131);
		txtMaterialCollection.Multiline = true;
		txtMaterialCollection.Name = "txtMaterialCollection";
		txtMaterialCollection.ScrollBars = ScrollBars.Vertical;
		txtMaterialCollection.Size = new Size(221, 65);
		txtMaterialCollection.TabIndex = 14;
		txtMaterialCollection.Text = "碎布片*最下级砥石*破旧的皮革*生锈的铁片*最下级硬化剂*风化的碎骨*赫仑皇帝的印章*血滴石*钻石硬币*高级钻石硬币*黑曜石*金刚石*海蓝宝石*紫玛瑙*协调结晶体*炉岩核";
		txtSwitchMax.BackColor = Color.FromArgb(40, 40, 44);
		txtSwitchMax.BorderStyle = BorderStyle.FixedSingle;
		txtSwitchMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSwitchMax.ForeColor = Color.White;
		txtSwitchMax.Location = new Point(347, 97);
		txtSwitchMax.Name = "txtSwitchMax";
		txtSwitchMax.Size = new Size(58, 23);
		txtSwitchMax.TabIndex = 24;
		txtSwitchMax.Text = "70000";
		txtSwitchMax.TextAlign = HorizontalAlignment.Center;
		txtSwitchMin.BackColor = Color.FromArgb(40, 40, 44);
		txtSwitchMin.BorderStyle = BorderStyle.FixedSingle;
		txtSwitchMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSwitchMin.ForeColor = Color.White;
		txtSwitchMin.Location = new Point(283, 97);
		txtSwitchMin.Name = "txtSwitchMin";
		txtSwitchMin.Size = new Size(58, 23);
		txtSwitchMin.TabIndex = 23;
		txtSwitchMin.Text = "32451";
		txtSwitchMin.TextAlign = HorizontalAlignment.Center;
		chkWhiteMapWeiyang.AutoSize = true;
		chkWhiteMapWeiyang.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkWhiteMapWeiyang.ForeColor = Color.White;
		chkWhiteMapWeiyang.Location = new Point(154, 98);
		chkWhiteMapWeiyang.Name = "chkWhiteMapWeiyang";
		chkWhiteMapWeiyang.Size = new Size(131, 21);
		chkWhiteMapWeiyang.TabIndex = 22;
		chkWhiteMapWeiyang.Text = "切换未央模式(优先)";
		chkWhiteMapWeiyang.UseVisualStyleBackColor = true;
		chkGoldCoinVault.AutoSize = true;
		chkGoldCoinVault.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkGoldCoinVault.ForeColor = Color.White;
		chkGoldCoinVault.Location = new Point(304, 30);
		chkGoldCoinVault.Name = "chkGoldCoinVault";
		chkGoldCoinVault.Size = new Size(75, 21);
		chkGoldCoinVault.TabIndex = 21;
		chkGoldCoinVault.Text = "金币存仓";
		chkGoldCoinVault.UseVisualStyleBackColor = true;
		txtReturntownTime.BackColor = Color.FromArgb(40, 40, 44);
		txtReturntownTime.BorderStyle = BorderStyle.FixedSingle;
		txtReturntownTime.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtReturntownTime.ForeColor = Color.White;
		txtReturntownTime.Location = new Point(80, 157);
		txtReturntownTime.Name = "txtReturntownTime";
		txtReturntownTime.Size = new Size(58, 23);
		txtReturntownTime.TabIndex = 20;
		txtReturntownTime.Text = "300";
		txtReturntownTime.TextAlign = HorizontalAlignment.Center;
		label42.AutoSize = true;
		label42.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label42.ForeColor = Color.White;
		label42.Location = new Point(15, 159);
		label42.Name = "label42";
		label42.Size = new Size(56, 17);
		label42.TabIndex = 19;
		label42.Text = "卡图回城";
		lblGameTitle.AutoSize = true;
		lblGameTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblGameTitle.ForeColor = Color.FromArgb(0, 255, 127);
		lblGameTitle.Location = new Point(7, 7);
		lblGameTitle.Name = "lblGameTitle";
		lblGameTitle.Size = new Size(37, 19);
		lblGameTitle.TabIndex = 0;
		lblGameTitle.Text = "游戏";
		txtFatigue.BackColor = Color.FromArgb(40, 40, 44);
		txtFatigue.BorderStyle = BorderStyle.FixedSingle;
		txtFatigue.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtFatigue.ForeColor = Color.White;
		txtFatigue.Location = new Point(80, 29);
		txtFatigue.Name = "txtFatigue";
		txtFatigue.Size = new Size(58, 23);
		txtFatigue.TabIndex = 2;
		txtFatigue.Text = "156";
		txtFatigue.TextAlign = HorizontalAlignment.Center;
		lblFatigue.AutoSize = true;
		lblFatigue.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblFatigue.ForeColor = Color.White;
		lblFatigue.Location = new Point(15, 32);
		lblFatigue.Name = "lblFatigue";
		lblFatigue.Size = new Size(56, 17);
		lblFatigue.TabIndex = 1;
		lblFatigue.Text = "预留疲劳";
		txtCharacterCount.BackColor = Color.FromArgb(40, 40, 44);
		txtCharacterCount.BorderStyle = BorderStyle.FixedSingle;
		txtCharacterCount.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtCharacterCount.ForeColor = Color.White;
		txtCharacterCount.Location = new Point(80, 61);
		txtCharacterCount.Name = "txtCharacterCount";
		txtCharacterCount.Size = new Size(58, 23);
		txtCharacterCount.TabIndex = 4;
		txtCharacterCount.Text = "99";
		txtCharacterCount.TextAlign = HorizontalAlignment.Center;
		lblCharacterCount.AutoSize = true;
		lblCharacterCount.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblCharacterCount.ForeColor = Color.White;
		lblCharacterCount.Location = new Point(15, 63);
		lblCharacterCount.Name = "lblCharacterCount";
		lblCharacterCount.Size = new Size(56, 17);
		lblCharacterCount.TabIndex = 3;
		lblCharacterCount.Text = "角色数量";
		chkItemFilter.AutoSize = true;
		chkItemFilter.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkItemFilter.ForeColor = Color.White;
		chkItemFilter.Location = new Point(154, 128);
		chkItemFilter.Name = "chkItemFilter";
		chkItemFilter.Size = new Size(75, 21);
		chkItemFilter.TabIndex = 5;
		chkItemFilter.Text = "物品过滤";
		chkItemFilter.UseVisualStyleBackColor = true;
		chkMaterialStorage.AutoSize = true;
		chkMaterialStorage.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMaterialStorage.ForeColor = Color.White;
		chkMaterialStorage.Location = new Point(229, 30);
		chkMaterialStorage.Name = "chkMaterialStorage";
		chkMaterialStorage.Size = new Size(75, 21);
		chkMaterialStorage.TabIndex = 6;
		chkMaterialStorage.Text = "材料存仓";
		chkMaterialStorage.UseVisualStyleBackColor = true;
		chkSkillClear.AutoSize = true;
		chkSkillClear.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSkillClear.ForeColor = Color.White;
		chkSkillClear.Location = new Point(154, 30);
		chkSkillClear.Name = "chkSkillClear";
		chkSkillClear.Size = new Size(75, 21);
		chkSkillClear.TabIndex = 8;
		chkSkillClear.Text = "技能过图";
		chkSkillClear.UseVisualStyleBackColor = true;
		txtRefreshTime.BackColor = Color.FromArgb(40, 40, 44);
		txtRefreshTime.BorderStyle = BorderStyle.FixedSingle;
		txtRefreshTime.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtRefreshTime.ForeColor = Color.White;
		txtRefreshTime.Location = new Point(80, 93);
		txtRefreshTime.Name = "txtRefreshTime";
		txtRefreshTime.Size = new Size(58, 23);
		txtRefreshTime.TabIndex = 10;
		txtRefreshTime.Text = "-1";
		txtRefreshTime.TextAlign = HorizontalAlignment.Center;
		lblRefreshTime.AutoSize = true;
		lblRefreshTime.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblRefreshTime.ForeColor = Color.White;
		lblRefreshTime.Location = new Point(15, 96);
		lblRefreshTime.Name = "lblRefreshTime";
		lblRefreshTime.Size = new Size(56, 17);
		lblRefreshTime.TabIndex = 9;
		lblRefreshTime.Text = "重刷时间";
		txtHealthPercent.BackColor = Color.FromArgb(40, 40, 44);
		txtHealthPercent.BorderStyle = BorderStyle.FixedSingle;
		txtHealthPercent.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtHealthPercent.ForeColor = Color.White;
		txtHealthPercent.Location = new Point(80, 125);
		txtHealthPercent.Name = "txtHealthPercent";
		txtHealthPercent.Size = new Size(58, 23);
		txtHealthPercent.TabIndex = 12;
		txtHealthPercent.Text = "50";
		txtHealthPercent.TextAlign = HorizontalAlignment.Center;
		lblHealthPercent.AutoSize = true;
		lblHealthPercent.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblHealthPercent.ForeColor = Color.White;
		lblHealthPercent.Location = new Point(15, 127);
		lblHealthPercent.Name = "lblHealthPercent";
		lblHealthPercent.Size = new Size(56, 17);
		lblHealthPercent.TabIndex = 11;
		lblHealthPercent.Text = "吃药血量";
		chkSmartWhiteMapWeiyang.AutoSize = true;
		chkSmartWhiteMapWeiyang.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSmartWhiteMapWeiyang.ForeColor = Color.White;
		chkSmartWhiteMapWeiyang.Location = new Point(154, 69);
		chkSmartWhiteMapWeiyang.Name = "chkSmartWhiteMapWeiyang";
		chkSmartWhiteMapWeiyang.Size = new Size(123, 21);
		chkSmartWhiteMapWeiyang.TabIndex = 15;
		chkSmartWhiteMapWeiyang.Text = "未央去白图做行为";
		chkSmartWhiteMapWeiyang.UseVisualStyleBackColor = true;
		txtWeiyangReputationMax.BackColor = Color.FromArgb(40, 40, 44);
		txtWeiyangReputationMax.BorderStyle = BorderStyle.FixedSingle;
		txtWeiyangReputationMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtWeiyangReputationMax.ForeColor = Color.White;
		txtWeiyangReputationMax.Location = new Point(347, 67);
		txtWeiyangReputationMax.Name = "txtWeiyangReputationMax";
		txtWeiyangReputationMax.Size = new Size(58, 23);
		txtWeiyangReputationMax.TabIndex = 17;
		txtWeiyangReputationMax.Text = "70000";
		txtWeiyangReputationMax.TextAlign = HorizontalAlignment.Center;
		txtWeiyangReputationMin.BackColor = Color.FromArgb(40, 40, 44);
		txtWeiyangReputationMin.BorderStyle = BorderStyle.FixedSingle;
		txtWeiyangReputationMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtWeiyangReputationMin.ForeColor = Color.White;
		txtWeiyangReputationMin.Location = new Point(283, 67);
		txtWeiyangReputationMin.Name = "txtWeiyangReputationMin";
		txtWeiyangReputationMin.Size = new Size(58, 23);
		txtWeiyangReputationMin.TabIndex = 16;
		txtWeiyangReputationMin.Text = "32451";
		txtWeiyangReputationMin.TextAlign = HorizontalAlignment.Center;
		lblWeiyangReputationNote.AutoSize = true;
		lblWeiyangReputationNote.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblWeiyangReputationNote.ForeColor = Color.FromArgb(255, 165, 0);
		lblWeiyangReputationNote.Location = new Point(158, 49);
		lblWeiyangReputationNote.Name = "lblWeiyangReputationNote";
		lblWeiyangReputationNote.Size = new Size(292, 17);
		lblWeiyangReputationNote.TabIndex = 18;
		lblWeiyangReputationNote.Text = "智能行为：符合名望区间去白图频道！(未央选手勾选)";
		chkDeathRevive.AutoSize = true;
		chkDeathRevive.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkDeathRevive.ForeColor = Color.White;
		chkDeathRevive.Location = new Point(378, 30);
		chkDeathRevive.Name = "chkDeathRevive";
		chkDeathRevive.Size = new Size(75, 21);
		chkDeathRevive.TabIndex = 7;
		chkDeathRevive.Text = "死亡复活";
		chkDeathRevive.UseVisualStyleBackColor = true;
		btnOpenTeamClient.BackColor = Color.FromArgb(0, 122, 255);
		btnOpenTeamClient.FlatAppearance.BorderSize = 0;
		btnOpenTeamClient.FlatStyle = FlatStyle.Flat;
		btnOpenTeamClient.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
		btnOpenTeamClient.ForeColor = Color.White;
		btnOpenTeamClient.Location = new Point(1295, 1);
		btnOpenTeamClient.Name = "btnOpenTeamClient";
		btnOpenTeamClient.Size = new Size(87, 38);
		btnOpenTeamClient.TabIndex = 0;
		btnOpenTeamClient.Text = "圆桌";
		btnOpenTeamClient.UseVisualStyleBackColor = false;
		btnOpenTeamClient.Click += btnOpenTeamClient_Click;
		panelProgramSettings.BackColor = Color.FromArgb(25, 25, 28);
		panelProgramSettings.Controls.Add(trackOpacity);
		panelProgramSettings.Controls.Add(lblOpacityValue);
		panelProgramSettings.Controls.Add(rdoMeowReminder);
		panelProgramSettings.Controls.Add(txtCustomInput);
		panelProgramSettings.Controls.Add(lblProgramTitle);
		panelProgramSettings.Controls.Add(lblOpacity);
		panelProgramSettings.Controls.Add(chkRememberPosition);
		panelProgramSettings.Controls.Add(rdoOtherOption);
		panelProgramSettings.Location = new Point(15, 15);
		panelProgramSettings.Name = "panelProgramSettings";
		panelProgramSettings.Size = new Size(453, 98);
		panelProgramSettings.TabIndex = 0;
		trackOpacity.Location = new Point(122, 61);
		trackOpacity.Maximum = 100;
		trackOpacity.Minimum = 50;
		trackOpacity.Name = "trackOpacity";
		trackOpacity.Size = new Size(162, 45);
		trackOpacity.TabIndex = 2;
		trackOpacity.Value = 100;
		trackOpacity.Scroll += trackOpacity_Scroll;
		lblOpacityValue.AutoSize = true;
		lblOpacityValue.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblOpacityValue.ForeColor = Color.White;
		lblOpacityValue.Location = new Point(278, 66);
		lblOpacityValue.Name = "lblOpacityValue";
		lblOpacityValue.Size = new Size(40, 17);
		lblOpacityValue.TabIndex = 3;
		lblOpacityValue.Text = "100%";
		rdoMeowReminder.AutoSize = true;
		rdoMeowReminder.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoMeowReminder.ForeColor = Color.White;
		rdoMeowReminder.Location = new Point(264, 31);
		rdoMeowReminder.Name = "rdoMeowReminder";
		rdoMeowReminder.Size = new Size(62, 21);
		rdoMeowReminder.TabIndex = 9;
		rdoMeowReminder.TabStop = true;
		rdoMeowReminder.Text = "喵提醒";
		rdoMeowReminder.UseVisualStyleBackColor = true;
		txtCustomInput.BackColor = Color.FromArgb(40, 40, 44);
		txtCustomInput.BorderStyle = BorderStyle.FixedSingle;
		txtCustomInput.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtCustomInput.ForeColor = Color.White;
		txtCustomInput.Location = new Point(84, 29);
		txtCustomInput.Name = "txtCustomInput";
		txtCustomInput.Size = new Size(146, 23);
		txtCustomInput.TabIndex = 8;
		txtCustomInput.Text = "X";
		txtCustomInput.TextAlign = HorizontalAlignment.Center;
		lblProgramTitle.AutoSize = true;
		lblProgramTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblProgramTitle.ForeColor = Color.FromArgb(0, 255, 127);
		lblProgramTitle.Location = new Point(7, 7);
		lblProgramTitle.Name = "lblProgramTitle";
		lblProgramTitle.Size = new Size(37, 19);
		lblProgramTitle.TabIndex = 0;
		lblProgramTitle.Text = "程序";
		lblOpacity.AutoSize = true;
		lblOpacity.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblOpacity.ForeColor = Color.White;
		lblOpacity.Location = new Point(79, 66);
		lblOpacity.Name = "lblOpacity";
		lblOpacity.Size = new Size(44, 17);
		lblOpacity.TabIndex = 1;
		lblOpacity.Text = "透明度";
		chkRememberPosition.AutoSize = true;
		chkRememberPosition.Checked = true;
		chkRememberPosition.CheckState = CheckState.Checked;
		chkRememberPosition.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkRememberPosition.ForeColor = Color.White;
		chkRememberPosition.Location = new Point(324, 65);
		chkRememberPosition.Name = "chkRememberPosition";
		chkRememberPosition.Size = new Size(99, 21);
		chkRememberPosition.TabIndex = 4;
		chkRememberPosition.Text = "记住窗口位置";
		chkRememberPosition.UseVisualStyleBackColor = true;
		rdoOtherOption.AutoSize = true;
		rdoOtherOption.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoOtherOption.ForeColor = Color.White;
		rdoOtherOption.Location = new Point(361, 31);
		rdoOtherOption.Name = "rdoOtherOption";
		rdoOtherOption.Size = new Size(62, 21);
		rdoOtherOption.TabIndex = 10;
		rdoOtherOption.TabStop = true;
		rdoOtherOption.Text = "虾推啥";
		rdoOtherOption.UseVisualStyleBackColor = true;
		panelWhiteMapSettings.BackColor = Color.FromArgb(25, 25, 28);
		panelWhiteMapSettings.Controls.Add(chkQianHai);
		panelWhiteMapSettings.Controls.Add(chkRadiance);
		panelWhiteMapSettings.Controls.Add(chkLife);
		panelWhiteMapSettings.Controls.Add(txtOneday1);
		panelWhiteMapSettings.Controls.Add(chkOneday);
		panelWhiteMapSettings.Controls.Add(chkFirstTierAbyss);
		panelWhiteMapSettings.Controls.Add(txtMaterialShopping);
		panelWhiteMapSettings.Controls.Add(chkShopping);
		panelWhiteMapSettings.Controls.Add(txtWeilan1);
		panelWhiteMapSettings.Controls.Add(chkWeilan);
		panelWhiteMapSettings.Controls.Add(txtWeilan2);
		panelWhiteMapSettings.Controls.Add(txtChenyue1);
		panelWhiteMapSettings.Controls.Add(chkChenyue);
		panelWhiteMapSettings.Controls.Add(chkGridNav);
		panelWhiteMapSettings.Controls.Add(txtChenyue2);
		panelWhiteMapSettings.Controls.Add(lblWhiteMapTitle);
		panelWhiteMapSettings.Controls.Add(chkClaimReward);
		panelWhiteMapSettings.Controls.Add(cmbChosenDungeonLevel);
		panelWhiteMapSettings.Controls.Add(lblRunMode);
		panelWhiteMapSettings.Controls.Add(cmbLootProcessingMode);
		panelWhiteMapSettings.Controls.Add(lblRepairMode);
		panelWhiteMapSettings.Controls.Add(txtInventoryGold);
		panelWhiteMapSettings.Controls.Add(lblInventoryGold);
		panelWhiteMapSettings.Controls.Add(txtOneday2);
		panelWhiteMapSettings.Location = new Point(15, 347);
		panelWhiteMapSettings.Name = "panelWhiteMapSettings";
		panelWhiteMapSettings.Size = new Size(453, 380);
		panelWhiteMapSettings.TabIndex = 2;
		chkQianHai.AutoSize = true;
		chkQianHai.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkQianHai.ForeColor = Color.White;
		chkQianHai.Location = new Point(361, 44);
		chkQianHai.Name = "chkQianHai";
		chkQianHai.Size = new Size(75, 21);
		chkQianHai.TabIndex = 39;
		chkQianHai.Text = "千海之天";
		chkQianHai.UseVisualStyleBackColor = true;
		chkRadiance.AutoSize = true;
		chkRadiance.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkRadiance.ForeColor = Color.White;
		chkRadiance.Location = new Point(130, 44);
		chkRadiance.Name = "chkRadiance";
		chkRadiance.Size = new Size(75, 21);
		chkRadiance.TabIndex = 38;
		chkRadiance.Text = "光辉巡礼";
		chkRadiance.UseVisualStyleBackColor = true;
		chkLife.AutoSize = true;
		chkLife.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkLife.ForeColor = Color.White;
		chkLife.Location = new Point(246, 44);
		chkLife.Name = "chkLife";
		chkLife.Size = new Size(75, 21);
		chkLife.TabIndex = 37;
		chkLife.Text = "生命巡礼";
		chkLife.UseVisualStyleBackColor = true;
		txtOneday1.BackColor = Color.FromArgb(40, 40, 44);
		txtOneday1.BorderStyle = BorderStyle.FixedSingle;
		txtOneday1.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtOneday1.ForeColor = Color.White;
		txtOneday1.Location = new Point(92, 123);
		txtOneday1.Name = "txtOneday1";
		txtOneday1.Size = new Size(65, 23);
		txtOneday1.TabIndex = 11;
		txtOneday1.Text = "17000";
		txtOneday1.TextAlign = HorizontalAlignment.Center;
		chkOneday.AutoSize = true;
		chkOneday.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkOneday.ForeColor = Color.White;
		chkOneday.Location = new Point(18, 124);
		chkOneday.Name = "chkOneday";
		chkOneday.Size = new Size(78, 21);
		chkOneday.TabIndex = 9;
		chkOneday.Text = "启示:千海";
		chkOneday.UseVisualStyleBackColor = true;
		chkFirstTierAbyss.AutoSize = true;
		chkFirstTierAbyss.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkFirstTierAbyss.ForeColor = Color.White;
		chkFirstTierAbyss.Location = new Point(18, 44);
		chkFirstTierAbyss.Name = "chkFirstTierAbyss";
		chkFirstTierAbyss.Size = new Size(75, 21);
		chkFirstTierAbyss.TabIndex = 2;
		chkFirstTierAbyss.Text = "优先深渊";
		chkFirstTierAbyss.UseVisualStyleBackColor = true;
		txtMaterialShopping.BackColor = Color.FromArgb(40, 40, 44);
		txtMaterialShopping.BorderStyle = BorderStyle.FixedSingle;
		txtMaterialShopping.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMaterialShopping.ForeColor = Color.White;
		txtMaterialShopping.Location = new Point(18, 277);
		txtMaterialShopping.Multiline = true;
		txtMaterialShopping.Name = "txtMaterialShopping";
		txtMaterialShopping.ScrollBars = ScrollBars.Vertical;
		txtMaterialShopping.Size = new Size(421, 88);
		txtMaterialShopping.TabIndex = 29;
		txtMaterialShopping.Text = "妖气*闪闪明*玛瑙";
		chkShopping.AutoSize = true;
		chkShopping.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkShopping.ForeColor = Color.White;
		chkShopping.Location = new Point(18, 248);
		chkShopping.Name = "chkShopping";
		chkShopping.Size = new Size(99, 21);
		chkShopping.TabIndex = 28;
		chkShopping.Text = "通关商店购买";
		chkShopping.UseVisualStyleBackColor = true;
		txtWeilan1.BackColor = Color.FromArgb(40, 40, 44);
		txtWeilan1.BorderStyle = BorderStyle.FixedSingle;
		txtWeilan1.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtWeilan1.ForeColor = Color.White;
		txtWeilan1.Location = new Point(92, 206);
		txtWeilan1.Name = "txtWeilan1";
		txtWeilan1.Size = new Size(65, 23);
		txtWeilan1.TabIndex = 26;
		txtWeilan1.Text = "24000";
		txtWeilan1.TextAlign = HorizontalAlignment.Center;
		chkWeilan.AutoSize = true;
		chkWeilan.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkWeilan.ForeColor = Color.White;
		chkWeilan.Location = new Point(18, 207);
		chkWeilan.Name = "chkWeilan";
		chkWeilan.Size = new Size(63, 21);
		chkWeilan.TabIndex = 25;
		chkWeilan.Text = "蔚蓝号";
		chkWeilan.UseVisualStyleBackColor = true;
		txtWeilan2.BackColor = Color.FromArgb(40, 40, 44);
		txtWeilan2.BorderStyle = BorderStyle.FixedSingle;
		txtWeilan2.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtWeilan2.ForeColor = Color.White;
		txtWeilan2.Location = new Point(160, 206);
		txtWeilan2.Name = "txtWeilan2";
		txtWeilan2.Size = new Size(65, 23);
		txtWeilan2.TabIndex = 27;
		txtWeilan2.Text = "50000";
		txtWeilan2.TextAlign = HorizontalAlignment.Center;
		txtChenyue1.BackColor = Color.FromArgb(40, 40, 44);
		txtChenyue1.BorderStyle = BorderStyle.FixedSingle;
		txtChenyue1.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtChenyue1.ForeColor = Color.White;
		txtChenyue1.Location = new Point(92, 164);
		txtChenyue1.Name = "txtChenyue1";
		txtChenyue1.Size = new Size(65, 23);
		txtChenyue1.TabIndex = 23;
		txtChenyue1.Text = "17000";
		txtChenyue1.TextAlign = HorizontalAlignment.Center;
		chkChenyue.AutoSize = true;
		chkChenyue.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkChenyue.ForeColor = Color.White;
		chkChenyue.Location = new Point(18, 165);
		chkChenyue.Name = "chkChenyue";
		chkChenyue.Size = new Size(63, 21);
		chkChenyue.TabIndex = 22;
		chkChenyue.Text = "沉月湖";
		chkChenyue.UseVisualStyleBackColor = true;
		txtChenyue2.BackColor = Color.FromArgb(40, 40, 44);
		txtChenyue2.BorderStyle = BorderStyle.FixedSingle;
		txtChenyue2.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtChenyue2.ForeColor = Color.White;
		txtChenyue2.Location = new Point(160, 164);
		txtChenyue2.Name = "txtChenyue2";
		txtChenyue2.Size = new Size(65, 23);
		txtChenyue2.TabIndex = 24;
		txtChenyue2.Text = "50000";
		txtChenyue2.TextAlign = HorizontalAlignment.Center;
		lblWhiteMapTitle.AutoSize = true;
		lblWhiteMapTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblWhiteMapTitle.ForeColor = Color.FromArgb(0, 255, 127);
		lblWhiteMapTitle.Location = new Point(6, 7);
		lblWhiteMapTitle.Name = "lblWhiteMapTitle";
		lblWhiteMapTitle.Size = new Size(37, 19);
		lblWhiteMapTitle.TabIndex = 0;
		lblWhiteMapTitle.Text = "白图";
		chkGridNav.AutoSize = true;
		chkGridNav.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkGridNav.ForeColor = Color.LightSkyBlue;
		chkGridNav.Location = new Point(18, 312);
		chkGridNav.Name = "chkGridNav";
		chkGridNav.Size = new Size(200, 21);
		chkGridNav.TabIndex = 60;
		chkGridNav.Text = "地形栅格走位（实验）";
		chkGridNav.UseVisualStyleBackColor = true;
		chkClaimReward.AutoSize = true;
		chkClaimReward.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkClaimReward.ForeColor = Color.White;
		chkClaimReward.Location = new Point(18, 84);
		chkClaimReward.Name = "chkClaimReward";
		chkClaimReward.Size = new Size(75, 21);
		chkClaimReward.TabIndex = 1;
		chkClaimReward.Text = "领取畅玩";
		chkClaimReward.UseVisualStyleBackColor = true;
		cmbChosenDungeonLevel.BackColor = Color.FromArgb(40, 40, 44);
		cmbChosenDungeonLevel.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbChosenDungeonLevel.FlatStyle = FlatStyle.Flat;
		cmbChosenDungeonLevel.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbChosenDungeonLevel.ForeColor = Color.White;
		cmbChosenDungeonLevel.FormattingEnabled = true;
		cmbChosenDungeonLevel.Items.AddRange(new object[6] { "普通", "冒险", "勇士", "王者", "噩梦", "自适应" });
		cmbChosenDungeonLevel.Location = new Point(330, 163);
		cmbChosenDungeonLevel.Name = "cmbChosenDungeonLevel";
		cmbChosenDungeonLevel.Size = new Size(109, 25);
		cmbChosenDungeonLevel.TabIndex = 4;
		lblRunMode.AutoSize = true;
		lblRunMode.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblRunMode.ForeColor = Color.White;
		lblRunMode.Location = new Point(265, 166);
		lblRunMode.Name = "lblRunMode";
		lblRunMode.Size = new Size(56, 17);
		lblRunMode.TabIndex = 3;
		lblRunMode.Text = "选择难度";
		cmbLootProcessingMode.BackColor = Color.FromArgb(40, 40, 44);
		cmbLootProcessingMode.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbLootProcessingMode.FlatStyle = FlatStyle.Flat;
		cmbLootProcessingMode.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbLootProcessingMode.ForeColor = Color.White;
		cmbLootProcessingMode.FormattingEnabled = true;
		cmbLootProcessingMode.Items.AddRange(new object[4] { "不处理", "出售", "分解", "出售+分解" });
		cmbLootProcessingMode.Location = new Point(330, 203);
		cmbLootProcessingMode.Name = "cmbLootProcessingMode";
		cmbLootProcessingMode.Size = new Size(109, 25);
		cmbLootProcessingMode.TabIndex = 6;
		lblRepairMode.AutoSize = true;
		lblRepairMode.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblRepairMode.ForeColor = Color.White;
		lblRepairMode.Location = new Point(265, 206);
		lblRepairMode.Name = "lblRepairMode";
		lblRepairMode.Size = new Size(56, 17);
		lblRepairMode.TabIndex = 5;
		lblRepairMode.Text = "装备处理";
		txtInventoryGold.BackColor = Color.FromArgb(40, 40, 44);
		txtInventoryGold.BorderStyle = BorderStyle.FixedSingle;
		txtInventoryGold.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtInventoryGold.ForeColor = Color.White;
		txtInventoryGold.Location = new Point(330, 124);
		txtInventoryGold.Name = "txtInventoryGold";
		txtInventoryGold.Size = new Size(109, 23);
		txtInventoryGold.TabIndex = 8;
		txtInventoryGold.Text = "400000";
		txtInventoryGold.TextAlign = HorizontalAlignment.Center;
		lblInventoryGold.AutoSize = true;
		lblInventoryGold.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblInventoryGold.ForeColor = Color.White;
		lblInventoryGold.Location = new Point(264, 128);
		lblInventoryGold.Name = "lblInventoryGold";
		lblInventoryGold.Size = new Size(68, 17);
		lblInventoryGold.TabIndex = 7;
		lblInventoryGold.Text = "背包金币：";
		txtOneday2.BackColor = Color.FromArgb(40, 40, 44);
		txtOneday2.BorderStyle = BorderStyle.FixedSingle;
		txtOneday2.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtOneday2.ForeColor = Color.White;
		txtOneday2.Location = new Point(160, 123);
		txtOneday2.Name = "txtOneday2";
		txtOneday2.Size = new Size(65, 23);
		txtOneday2.TabIndex = 13;
		txtOneday2.Text = "41000";
		txtOneday2.TextAlign = HorizontalAlignment.Center;
		lblSpecialTitle.AutoSize = true;
		lblSpecialTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblSpecialTitle.ForeColor = Color.FromArgb(0, 255, 127);
		lblSpecialTitle.Location = new Point(485, 22);
		lblSpecialTitle.Name = "lblSpecialTitle";
		lblSpecialTitle.Size = new Size(37, 19);
		lblSpecialTitle.TabIndex = 0;
		lblSpecialTitle.Text = "未央";
		panelSpecialSettings.AutoScroll = true;
		panelSpecialSettings.BackColor = Color.FromArgb(25, 25, 28);
		panelSpecialSettings.Controls.Add(groupBoxCustom5);
		panelSpecialSettings.Controls.Add(groupBoxMail);
		panelSpecialSettings.Controls.Add(txtReservedHP);
		panelSpecialSettings.Controls.Add(chkMerge);
		panelSpecialSettings.Controls.Add(label34);
		panelSpecialSettings.Controls.Add(txtListedTime);
		panelSpecialSettings.Controls.Add(label43);
		panelSpecialSettings.Controls.Add(groupBox7);
		panelSpecialSettings.Controls.Add(chkWearYurong);
		panelSpecialSettings.Controls.Add(chkSjOn);
		panelSpecialSettings.Controls.Add(chkXpON);
		panelSpecialSettings.Controls.Add(chkMgOn);
		panelSpecialSettings.Controls.Add(txtReservedFragments);
		panelSpecialSettings.Controls.Add(label18);
		panelSpecialSettings.Controls.Add(txtFusionDelay);
		panelSpecialSettings.Controls.Add(lblFusionDelay);
		panelSpecialSettings.Controls.Add(chkReceiveMailEnabled);
		panelSpecialSettings.Controls.Add(chkPriorityMailEnabled);
		panelSpecialSettings.Controls.Add(chkExchangeCubeForTicket);
		panelSpecialSettings.Controls.Add(chkExchangeEssenceForTicket);
		panelSpecialSettings.Controls.Add(chkExchangeSoulForTicket);
		panelSpecialSettings.Controls.Add(groupBoxCustom1);
		panelSpecialSettings.Controls.Add(groupBoxCustom2);
		panelSpecialSettings.Controls.Add(groupBoxCustom3);
		panelSpecialSettings.Controls.Add(groupBoxCustom4);
		panelSpecialSettings.Location = new Point(482, 44);
		panelSpecialSettings.Name = "panelSpecialSettings";
		panelSpecialSettings.Size = new Size(924, 683);
		panelSpecialSettings.TabIndex = 3;
		groupBoxCustom5.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxCustom5.Controls.Add(cmbPriceIndex);
		groupBoxCustom5.Controls.Add(rdoOthers);
		groupBoxCustom5.Controls.Add(txtSjT);
		groupBoxCustom5.Controls.Add(txtSjO);
		groupBoxCustom5.Controls.Add(label36);
		groupBoxCustom5.Controls.Add(txtSj_Conut);
		groupBoxCustom5.Controls.Add(cmbComparison);
		groupBoxCustom5.Controls.Add(rdoDefault);
		groupBoxCustom5.Controls.Add(chkSj_strangeEntry);
		groupBoxCustom5.Controls.Add(chkSj_denyEntry);
		groupBoxCustom5.Controls.Add(txtSj_T_max);
		groupBoxCustom5.Controls.Add(txtSj_T_min);
		groupBoxCustom5.Controls.Add(txtSj_O_max);
		groupBoxCustom5.Controls.Add(txtSj_O_min);
		groupBoxCustom5.Controls.Add(chkDontSellBeastTicket);
		groupBoxCustom5.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxCustom5.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxCustom5.Location = new Point(14, 614);
		groupBoxCustom5.Name = "groupBoxCustom5";
		groupBoxCustom5.Size = new Size(384, 120);
		groupBoxCustom5.TabIndex = 16;
		groupBoxCustom5.TabStop = false;
		groupBoxCustom5.Text = "📦 上架";
		cmbPriceIndex.BackColor = Color.FromArgb(40, 40, 44);
		cmbPriceIndex.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbPriceIndex.FlatStyle = FlatStyle.Flat;
		cmbPriceIndex.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbPriceIndex.ForeColor = Color.White;
		cmbPriceIndex.FormattingEnabled = true;
		cmbPriceIndex.Items.AddRange(new object[6] { "1行", "2行", "3行", "4行", "5行", "6行" });
		cmbPriceIndex.Location = new Point(146, 87);
		cmbPriceIndex.Name = "cmbPriceIndex";
		cmbPriceIndex.Size = new Size(65, 25);
		cmbPriceIndex.TabIndex = 35;
		rdoOthers.AutoSize = true;
		rdoOthers.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoOthers.ForeColor = Color.White;
		rdoOthers.Location = new Point(104, 89);
		rdoOthers.Name = "rdoOthers";
		rdoOthers.Size = new Size(38, 21);
		rdoOthers.TabIndex = 25;
		rdoOthers.TabStop = true;
		rdoOthers.Text = "比";
		rdoOthers.UseVisualStyleBackColor = true;
		txtSjT.AutoSize = true;
		txtSjT.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSjT.ForeColor = Color.White;
		txtSjT.Location = new Point(18, 57);
		txtSjT.Name = "txtSjT";
		txtSjT.Size = new Size(51, 21);
		txtSjT.TabIndex = 33;
		txtSjT.Text = "组队";
		txtSjT.UseVisualStyleBackColor = true;
		txtSjO.AutoSize = true;
		txtSjO.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSjO.ForeColor = Color.White;
		txtSjO.Location = new Point(17, 28);
		txtSjO.Name = "txtSjO";
		txtSjO.Size = new Size(51, 21);
		txtSjO.TabIndex = 32;
		txtSjO.Text = "单人";
		txtSjO.UseVisualStyleBackColor = true;
		label36.AutoSize = true;
		label36.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label36.ForeColor = Color.White;
		label36.Location = new Point(322, 91);
		label36.Name = "label36";
		label36.Size = new Size(32, 17);
		label36.TabIndex = 31;
		label36.Text = "金币";
		txtSj_Conut.BackColor = Color.FromArgb(40, 40, 44);
		txtSj_Conut.BorderStyle = BorderStyle.FixedSingle;
		txtSj_Conut.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSj_Conut.ForeColor = Color.White;
		txtSj_Conut.Location = new Point(275, 88);
		txtSj_Conut.Name = "txtSj_Conut";
		txtSj_Conut.Size = new Size(41, 23);
		txtSj_Conut.TabIndex = 30;
		txtSj_Conut.Text = "1";
		txtSj_Conut.TextAlign = HorizontalAlignment.Center;
		cmbComparison.BackColor = Color.FromArgb(40, 40, 44);
		cmbComparison.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbComparison.FlatStyle = FlatStyle.Flat;
		cmbComparison.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbComparison.ForeColor = Color.White;
		cmbComparison.FormattingEnabled = true;
		cmbComparison.Items.AddRange(new object[2] { "低", "高" });
		cmbComparison.Location = new Point(213, 87);
		cmbComparison.Name = "cmbComparison";
		cmbComparison.Size = new Size(56, 25);
		cmbComparison.TabIndex = 26;
		rdoDefault.AutoSize = true;
		rdoDefault.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rdoDefault.ForeColor = Color.White;
		rdoDefault.Location = new Point(17, 89);
		rdoDefault.Name = "rdoDefault";
		rdoDefault.Size = new Size(74, 21);
		rdoDefault.TabIndex = 24;
		rdoDefault.TabStop = true;
		rdoDefault.Text = "默认价格";
		rdoDefault.UseVisualStyleBackColor = true;
		chkSj_strangeEntry.AutoSize = true;
		chkSj_strangeEntry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSj_strangeEntry.ForeColor = Color.White;
		chkSj_strangeEntry.Location = new Point(199, 57);
		chkSj_strangeEntry.Name = "chkSj_strangeEntry";
		chkSj_strangeEntry.Size = new Size(87, 21);
		chkSj_strangeEntry.TabIndex = 23;
		chkSj_strangeEntry.Text = "不卖满怪票";
		chkSj_strangeEntry.UseVisualStyleBackColor = true;
		chkSj_denyEntry.AutoSize = true;
		chkSj_denyEntry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSj_denyEntry.ForeColor = Color.White;
		chkSj_denyEntry.Location = new Point(199, 28);
		chkSj_denyEntry.Name = "chkSj_denyEntry";
		chkSj_denyEntry.Size = new Size(87, 21);
		chkSj_denyEntry.TabIndex = 22;
		chkSj_denyEntry.Text = "不卖词条票";
		chkSj_denyEntry.UseVisualStyleBackColor = true;
		txtSj_T_max.BackColor = Color.FromArgb(40, 40, 44);
		txtSj_T_max.BorderStyle = BorderStyle.FixedSingle;
		txtSj_T_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSj_T_max.ForeColor = Color.White;
		txtSj_T_max.Location = new Point(131, 55);
		txtSj_T_max.Name = "txtSj_T_max";
		txtSj_T_max.Size = new Size(58, 23);
		txtSj_T_max.TabIndex = 21;
		txtSj_T_max.Text = "18";
		txtSj_T_max.TextAlign = HorizontalAlignment.Center;
		txtSj_T_min.BackColor = Color.FromArgb(40, 40, 44);
		txtSj_T_min.BorderStyle = BorderStyle.FixedSingle;
		txtSj_T_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSj_T_min.ForeColor = Color.White;
		txtSj_T_min.Location = new Point(69, 55);
		txtSj_T_min.Name = "txtSj_T_min";
		txtSj_T_min.Size = new Size(54, 23);
		txtSj_T_min.TabIndex = 20;
		txtSj_T_min.Text = "1";
		txtSj_T_min.TextAlign = HorizontalAlignment.Center;
		txtSj_O_max.BackColor = Color.FromArgb(40, 40, 44);
		txtSj_O_max.BorderStyle = BorderStyle.FixedSingle;
		txtSj_O_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSj_O_max.ForeColor = Color.White;
		txtSj_O_max.Location = new Point(131, 26);
		txtSj_O_max.Name = "txtSj_O_max";
		txtSj_O_max.Size = new Size(58, 23);
		txtSj_O_max.TabIndex = 18;
		txtSj_O_max.Text = "18";
		txtSj_O_max.TextAlign = HorizontalAlignment.Center;
		txtSj_O_min.BackColor = Color.FromArgb(40, 40, 44);
		txtSj_O_min.BorderStyle = BorderStyle.FixedSingle;
		txtSj_O_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSj_O_min.ForeColor = Color.White;
		txtSj_O_min.Location = new Point(69, 26);
		txtSj_O_min.Name = "txtSj_O_min";
		txtSj_O_min.Size = new Size(54, 23);
		txtSj_O_min.TabIndex = 17;
		txtSj_O_min.Text = "1";
		txtSj_O_min.TextAlign = HorizontalAlignment.Center;
		chkDontSellBeastTicket.AutoSize = true;
		chkDontSellBeastTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkDontSellBeastTicket.ForeColor = Color.White;
		chkDontSellBeastTicket.Location = new Point(287, 27);
		chkDontSellBeastTicket.Name = "chkDontSellBeastTicket";
		chkDontSellBeastTicket.Size = new Size(87, 21);
		chkDontSellBeastTicket.TabIndex = 34;
		chkDontSellBeastTicket.Text = "不卖凶兽票";
		chkDontSellBeastTicket.UseVisualStyleBackColor = true;
		groupBoxMail.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxMail.Controls.Add(chkMailBeforeChangeRole);
		groupBoxMail.Controls.Add(lblMailStartCount);
		groupBoxMail.Controls.Add(txtMailStartCount);
		groupBoxMail.Controls.Add(chkMailSolo);
		groupBoxMail.Controls.Add(txtMailSoloMin);
		groupBoxMail.Controls.Add(txtMailSoloMax);
		groupBoxMail.Controls.Add(lblMailSoloType);
		groupBoxMail.Controls.Add(cmbMailSoloType);
		groupBoxMail.Controls.Add(chkMailTeam);
		groupBoxMail.Controls.Add(txtMailTeamMin);
		groupBoxMail.Controls.Add(txtMailTeamMax);
		groupBoxMail.Controls.Add(lblMailTeamType);
		groupBoxMail.Controls.Add(cmbMailTeamType);
		groupBoxMail.Controls.Add(chkMailFullMonster);
		groupBoxMail.Controls.Add(chkMailTrial);
		groupBoxMail.Controls.Add(txtMailTrialMin);
		groupBoxMail.Controls.Add(txtMailTrialMax);
		groupBoxMail.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxMail.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxMail.Location = new Point(13, 744);
		groupBoxMail.Name = "groupBoxMail";
		groupBoxMail.Size = new Size(375, 120);
		groupBoxMail.TabIndex = 57;
		groupBoxMail.TabStop = false;
		groupBoxMail.Text = "📧 邮寄";
		chkMailBeforeChangeRole.AutoSize = true;
		chkMailBeforeChangeRole.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMailBeforeChangeRole.ForeColor = Color.White;
		chkMailBeforeChangeRole.Location = new Point(15, 22);
		chkMailBeforeChangeRole.Name = "chkMailBeforeChangeRole";
		chkMailBeforeChangeRole.Size = new Size(87, 21);
		chkMailBeforeChangeRole.TabIndex = 0;
		chkMailBeforeChangeRole.Text = "换角前邮寄";
		chkMailBeforeChangeRole.UseVisualStyleBackColor = true;
		lblMailStartCount.AutoSize = true;
		lblMailStartCount.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblMailStartCount.ForeColor = Color.White;
		lblMailStartCount.Location = new Point(188, 24);
		lblMailStartCount.Name = "lblMailStartCount";
		lblMailStartCount.Size = new Size(68, 17);
		lblMailStartCount.TabIndex = 1;
		lblMailStartCount.Text = "张开始邮寄";
		txtMailStartCount.BackColor = Color.FromArgb(40, 40, 44);
		txtMailStartCount.BorderStyle = BorderStyle.FixedSingle;
		txtMailStartCount.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailStartCount.ForeColor = Color.White;
		txtMailStartCount.Location = new Point(138, 21);
		txtMailStartCount.Name = "txtMailStartCount";
		txtMailStartCount.Size = new Size(45, 23);
		txtMailStartCount.TabIndex = 2;
		txtMailStartCount.Text = "10";
		txtMailStartCount.TextAlign = HorizontalAlignment.Center;
		chkMailSolo.AutoSize = true;
		chkMailSolo.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMailSolo.ForeColor = Color.White;
		chkMailSolo.Location = new Point(15, 48);
		chkMailSolo.Name = "chkMailSolo";
		chkMailSolo.Size = new Size(63, 21);
		chkMailSolo.TabIndex = 3;
		chkMailSolo.Text = "单人票";
		chkMailSolo.UseVisualStyleBackColor = true;
		txtMailSoloMin.BackColor = Color.FromArgb(40, 40, 44);
		txtMailSoloMin.BorderStyle = BorderStyle.FixedSingle;
		txtMailSoloMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailSoloMin.ForeColor = Color.White;
		txtMailSoloMin.Location = new Point(83, 47);
		txtMailSoloMin.Name = "txtMailSoloMin";
		txtMailSoloMin.Size = new Size(45, 23);
		txtMailSoloMin.TabIndex = 4;
		txtMailSoloMin.TextAlign = HorizontalAlignment.Center;
		txtMailSoloMax.BackColor = Color.FromArgb(40, 40, 44);
		txtMailSoloMax.BorderStyle = BorderStyle.FixedSingle;
		txtMailSoloMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailSoloMax.ForeColor = Color.White;
		txtMailSoloMax.Location = new Point(138, 47);
		txtMailSoloMax.Name = "txtMailSoloMax";
		txtMailSoloMax.Size = new Size(45, 23);
		txtMailSoloMax.TabIndex = 5;
		txtMailSoloMax.TextAlign = HorizontalAlignment.Center;
		lblMailSoloType.AutoSize = true;
		lblMailSoloType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblMailSoloType.ForeColor = Color.White;
		lblMailSoloType.Location = new Point(189, 50);
		lblMailSoloType.Name = "lblMailSoloType";
		lblMailSoloType.Size = new Size(32, 17);
		lblMailSoloType.TabIndex = 6;
		lblMailSoloType.Text = "类型";
		cmbMailSoloType.BackColor = Color.FromArgb(40, 40, 44);
		cmbMailSoloType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbMailSoloType.FlatStyle = FlatStyle.Flat;
		cmbMailSoloType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbMailSoloType.ForeColor = Color.White;
		cmbMailSoloType.FormattingEnabled = true;
		cmbMailSoloType.Items.AddRange(new object[3] { "账绑", "交易", "全部" });
		cmbMailSoloType.Location = new Point(223, 45);
		cmbMailSoloType.Name = "cmbMailSoloType";
		cmbMailSoloType.Size = new Size(75, 25);
		cmbMailSoloType.TabIndex = 7;
		chkMailTeam.AutoSize = true;
		chkMailTeam.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMailTeam.ForeColor = Color.White;
		chkMailTeam.Location = new Point(15, 73);
		chkMailTeam.Name = "chkMailTeam";
		chkMailTeam.Size = new Size(63, 21);
		chkMailTeam.TabIndex = 8;
		chkMailTeam.Text = "组队票";
		chkMailTeam.UseVisualStyleBackColor = true;
		txtMailTeamMin.BackColor = Color.FromArgb(40, 40, 44);
		txtMailTeamMin.BorderStyle = BorderStyle.FixedSingle;
		txtMailTeamMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailTeamMin.ForeColor = Color.White;
		txtMailTeamMin.Location = new Point(83, 72);
		txtMailTeamMin.Name = "txtMailTeamMin";
		txtMailTeamMin.Size = new Size(45, 23);
		txtMailTeamMin.TabIndex = 9;
		txtMailTeamMin.TextAlign = HorizontalAlignment.Center;
		txtMailTeamMax.BackColor = Color.FromArgb(40, 40, 44);
		txtMailTeamMax.BorderStyle = BorderStyle.FixedSingle;
		txtMailTeamMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailTeamMax.ForeColor = Color.White;
		txtMailTeamMax.Location = new Point(138, 72);
		txtMailTeamMax.Name = "txtMailTeamMax";
		txtMailTeamMax.Size = new Size(45, 23);
		txtMailTeamMax.TabIndex = 10;
		txtMailTeamMax.TextAlign = HorizontalAlignment.Center;
		lblMailTeamType.AutoSize = true;
		lblMailTeamType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblMailTeamType.ForeColor = Color.White;
		lblMailTeamType.Location = new Point(189, 75);
		lblMailTeamType.Name = "lblMailTeamType";
		lblMailTeamType.Size = new Size(32, 17);
		lblMailTeamType.TabIndex = 11;
		lblMailTeamType.Text = "类型";
		cmbMailTeamType.BackColor = Color.FromArgb(40, 40, 44);
		cmbMailTeamType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbMailTeamType.FlatStyle = FlatStyle.Flat;
		cmbMailTeamType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbMailTeamType.ForeColor = Color.White;
		cmbMailTeamType.FormattingEnabled = true;
		cmbMailTeamType.Items.AddRange(new object[3] { "账绑", "交易", "全部" });
		cmbMailTeamType.Location = new Point(223, 70);
		cmbMailTeamType.Name = "cmbMailTeamType";
		cmbMailTeamType.Size = new Size(75, 25);
		cmbMailTeamType.TabIndex = 12;
		chkMailFullMonster.AutoSize = true;
		chkMailFullMonster.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMailFullMonster.ForeColor = Color.White;
		chkMailFullMonster.Location = new Point(304, 73);
		chkMailFullMonster.Name = "chkMailFullMonster";
		chkMailFullMonster.Size = new Size(63, 21);
		chkMailFullMonster.TabIndex = 13;
		chkMailFullMonster.Text = "满怪票";
		chkMailFullMonster.UseVisualStyleBackColor = true;
		chkMailTrial.AutoSize = true;
		chkMailTrial.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMailTrial.ForeColor = Color.White;
		chkMailTrial.Location = new Point(15, 97);
		chkMailTrial.Name = "chkMailTrial";
		chkMailTrial.Size = new Size(63, 21);
		chkMailTrial.TabIndex = 14;
		chkMailTrial.Text = "试炼票";
		chkMailTrial.UseVisualStyleBackColor = true;
		txtMailTrialMin.BackColor = Color.FromArgb(40, 40, 44);
		txtMailTrialMin.BorderStyle = BorderStyle.FixedSingle;
		txtMailTrialMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailTrialMin.ForeColor = Color.White;
		txtMailTrialMin.Location = new Point(83, 96);
		txtMailTrialMin.Name = "txtMailTrialMin";
		txtMailTrialMin.Size = new Size(45, 23);
		txtMailTrialMin.TabIndex = 15;
		txtMailTrialMin.TextAlign = HorizontalAlignment.Center;
		txtMailTrialMax.BackColor = Color.FromArgb(40, 40, 44);
		txtMailTrialMax.BorderStyle = BorderStyle.FixedSingle;
		txtMailTrialMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMailTrialMax.ForeColor = Color.White;
		txtMailTrialMax.Location = new Point(138, 96);
		txtMailTrialMax.Name = "txtMailTrialMax";
		txtMailTrialMax.Size = new Size(45, 23);
		txtMailTrialMax.TabIndex = 16;
		txtMailTrialMax.TextAlign = HorizontalAlignment.Center;
		txtReservedHP.BackColor = Color.FromArgb(40, 40, 44);
		txtReservedHP.BorderStyle = BorderStyle.FixedSingle;
		txtReservedHP.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtReservedHP.ForeColor = Color.White;
		txtReservedHP.Location = new Point(843, 681);
		txtReservedHP.Name = "txtReservedHP";
		txtReservedHP.Size = new Size(52, 23);
		txtReservedHP.TabIndex = 56;
		txtReservedHP.Text = "0";
		txtReservedHP.TextAlign = HorizontalAlignment.Center;
		chkMerge.AutoSize = true;
		chkMerge.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMerge.ForeColor = Color.White;
		chkMerge.Location = new Point(634, 654);
		chkMerge.Name = "chkMerge";
		chkMerge.Size = new Size(99, 21);
		chkMerge.TabIndex = 45;
		chkMerge.Text = "换角色前合票";
		chkMerge.UseVisualStyleBackColor = true;
		label34.AutoSize = true;
		label34.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label34.ForeColor = Color.White;
		label34.Location = new Point(753, 685);
		label34.Name = "label34";
		label34.Size = new Size(92, 17);
		label34.TabIndex = 55;
		label34.Text = "预留换票空格子";
		txtListedTime.BackColor = Color.FromArgb(40, 40, 44);
		txtListedTime.BorderStyle = BorderStyle.FixedSingle;
		txtListedTime.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtListedTime.ForeColor = Color.White;
		txtListedTime.Location = new Point(843, 651);
		txtListedTime.Name = "txtListedTime";
		txtListedTime.Size = new Size(52, 23);
		txtListedTime.TabIndex = 54;
		txtListedTime.Text = "60";
		txtListedTime.TextAlign = HorizontalAlignment.Center;
		label43.AutoSize = true;
		label43.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label43.ForeColor = Color.White;
		label43.Location = new Point(751, 655);
		label43.Name = "label43";
		label43.Size = new Size(56, 17);
		label43.TabIndex = 53;
		label43.Text = "上架超时";
		groupBox7.BackColor = Color.FromArgb(25, 25, 28);
		groupBox7.Controls.Add(chkMergeMg);
		groupBox7.Controls.Add(chkMergeCt);
		groupBox7.Controls.Add(chkMergeXs);
		groupBox7.Controls.Add(txtMergeTeamMin);
		groupBox7.Controls.Add(txtMergeSoloMin);
		groupBox7.Controls.Add(label41);
		groupBox7.Controls.Add(label40);
		groupBox7.Controls.Add(txtMergeTeamMax);
		groupBox7.Controls.Add(txtMergeSoloMax);
		groupBox7.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox7.ForeColor = Color.FromArgb(255, 165, 0);
		groupBox7.Location = new Point(709, 498);
		groupBox7.Name = "groupBox7";
		groupBox7.Size = new Size(195, 107);
		groupBox7.TabIndex = 52;
		groupBox7.TabStop = false;
		groupBox7.Text = "🔀 合票";
		chkMergeMg.AutoSize = true;
		chkMergeMg.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMergeMg.ForeColor = Color.White;
		chkMergeMg.Location = new Point(115, 23);
		chkMergeMg.Name = "chkMergeMg";
		chkMergeMg.Size = new Size(75, 21);
		chkMergeMg.TabIndex = 52;
		chkMergeMg.Text = "过滤满怪";
		chkMergeMg.UseVisualStyleBackColor = true;
		chkMergeCt.AutoSize = true;
		chkMergeCt.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMergeCt.ForeColor = Color.White;
		chkMergeCt.Location = new Point(115, 53);
		chkMergeCt.Name = "chkMergeCt";
		chkMergeCt.Size = new Size(75, 21);
		chkMergeCt.TabIndex = 54;
		chkMergeCt.Text = "过滤词条";
		chkMergeCt.UseVisualStyleBackColor = true;
		chkMergeXs.AutoSize = true;
		chkMergeXs.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMergeXs.ForeColor = Color.White;
		chkMergeXs.Location = new Point(115, 82);
		chkMergeXs.Name = "chkMergeXs";
		chkMergeXs.Size = new Size(75, 21);
		chkMergeXs.TabIndex = 53;
		chkMergeXs.Text = "过滤凶兽";
		chkMergeXs.UseVisualStyleBackColor = true;
		txtMergeTeamMin.BackColor = Color.FromArgb(40, 40, 44);
		txtMergeTeamMin.BorderStyle = BorderStyle.FixedSingle;
		txtMergeTeamMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMergeTeamMin.ForeColor = Color.White;
		txtMergeTeamMin.Location = new Point(35, 70);
		txtMergeTeamMin.Name = "txtMergeTeamMin";
		txtMergeTeamMin.Size = new Size(35, 23);
		txtMergeTeamMin.TabIndex = 48;
		txtMergeTeamMin.Text = "5";
		txtMergeTeamMin.TextAlign = HorizontalAlignment.Center;
		txtMergeSoloMin.BackColor = Color.FromArgb(40, 40, 44);
		txtMergeSoloMin.BorderStyle = BorderStyle.FixedSingle;
		txtMergeSoloMin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMergeSoloMin.ForeColor = Color.White;
		txtMergeSoloMin.Location = new Point(35, 31);
		txtMergeSoloMin.Name = "txtMergeSoloMin";
		txtMergeSoloMin.Size = new Size(35, 23);
		txtMergeSoloMin.TabIndex = 46;
		txtMergeSoloMin.Text = "5";
		txtMergeSoloMin.TextAlign = HorizontalAlignment.Center;
		label41.AutoSize = true;
		label41.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label41.ForeColor = Color.White;
		label41.Location = new Point(6, 73);
		label41.Name = "label41";
		label41.Size = new Size(32, 17);
		label41.TabIndex = 51;
		label41.Text = "组队";
		label40.AutoSize = true;
		label40.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label40.ForeColor = Color.White;
		label40.Location = new Point(6, 34);
		label40.Name = "label40";
		label40.Size = new Size(32, 17);
		label40.TabIndex = 50;
		label40.Text = "单人";
		txtMergeTeamMax.BackColor = Color.FromArgb(40, 40, 44);
		txtMergeTeamMax.BorderStyle = BorderStyle.FixedSingle;
		txtMergeTeamMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMergeTeamMax.ForeColor = Color.White;
		txtMergeTeamMax.Location = new Point(74, 70);
		txtMergeTeamMax.Name = "txtMergeTeamMax";
		txtMergeTeamMax.Size = new Size(35, 23);
		txtMergeTeamMax.TabIndex = 49;
		txtMergeTeamMax.Text = "8";
		txtMergeTeamMax.TextAlign = HorizontalAlignment.Center;
		txtMergeSoloMax.BackColor = Color.FromArgb(40, 40, 44);
		txtMergeSoloMax.BorderStyle = BorderStyle.FixedSingle;
		txtMergeSoloMax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMergeSoloMax.ForeColor = Color.White;
		txtMergeSoloMax.Location = new Point(74, 31);
		txtMergeSoloMax.Name = "txtMergeSoloMax";
		txtMergeSoloMax.Size = new Size(35, 23);
		txtMergeSoloMax.TabIndex = 47;
		txtMergeSoloMax.Text = "8";
		txtMergeSoloMax.TextAlign = HorizontalAlignment.Center;
		chkWearYurong.AutoSize = true;
		chkWearYurong.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkWearYurong.ForeColor = Color.White;
		chkWearYurong.Location = new Point(634, 624);
		chkWearYurong.Name = "chkWearYurong";
		chkWearYurong.Size = new Size(99, 21);
		chkWearYurong.TabIndex = 41;
		chkWearYurong.Text = "穿戴更高玉荣";
		chkWearYurong.UseVisualStyleBackColor = true;
		chkSjOn.AutoSize = true;
		chkSjOn.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSjOn.ForeColor = Color.White;
		chkSjOn.Location = new Point(518, 714);
		chkSjOn.Name = "chkSjOn";
		chkSjOn.Size = new Size(99, 21);
		chkSjOn.TabIndex = 36;
		chkSjOn.Text = "换角色前上架";
		chkSjOn.UseVisualStyleBackColor = true;
		chkXpON.AutoSize = true;
		chkXpON.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkXpON.ForeColor = Color.White;
		chkXpON.Location = new Point(518, 654);
		chkXpON.Name = "chkXpON";
		chkXpON.Size = new Size(99, 21);
		chkXpON.TabIndex = 35;
		chkXpON.Text = "换角色前洗票";
		chkXpON.UseVisualStyleBackColor = true;
		chkMgOn.AutoSize = true;
		chkMgOn.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkMgOn.ForeColor = Color.White;
		chkMgOn.Location = new Point(518, 684);
		chkMgOn.Name = "chkMgOn";
		chkMgOn.Size = new Size(99, 21);
		chkMgOn.TabIndex = 34;
		chkMgOn.Text = "换角色前满怪";
		chkMgOn.UseVisualStyleBackColor = true;
		txtReservedFragments.BackColor = Color.FromArgb(40, 40, 44);
		txtReservedFragments.BorderStyle = BorderStyle.FixedSingle;
		txtReservedFragments.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtReservedFragments.ForeColor = Color.White;
		txtReservedFragments.Location = new Point(843, 711);
		txtReservedFragments.Name = "txtReservedFragments";
		txtReservedFragments.Size = new Size(52, 23);
		txtReservedFragments.TabIndex = 21;
		txtReservedFragments.Text = "80";
		txtReservedFragments.TextAlign = HorizontalAlignment.Center;
		label18.AutoSize = true;
		label18.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label18.ForeColor = Color.White;
		label18.Location = new Point(753, 714);
		label18.Name = "label18";
		label18.Size = new Size(92, 17);
		label18.TabIndex = 20;
		label18.Text = "预留辟邪玉碎片";
		txtFusionDelay.BackColor = Color.FromArgb(40, 40, 44);
		txtFusionDelay.BorderStyle = BorderStyle.FixedSingle;
		txtFusionDelay.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtFusionDelay.ForeColor = Color.White;
		txtFusionDelay.Location = new Point(842, 622);
		txtFusionDelay.Name = "txtFusionDelay";
		txtFusionDelay.Size = new Size(52, 23);
		txtFusionDelay.TabIndex = 44;
		txtFusionDelay.Text = "2500";
		txtFusionDelay.TextAlign = HorizontalAlignment.Center;
		lblFusionDelay.AutoSize = true;
		lblFusionDelay.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblFusionDelay.ForeColor = Color.White;
		lblFusionDelay.Location = new Point(751, 625);
		lblFusionDelay.Name = "lblFusionDelay";
		lblFusionDelay.Size = new Size(56, 17);
		lblFusionDelay.TabIndex = 43;
		lblFusionDelay.Text = "融合延迟";
		chkReceiveMailEnabled.AutoSize = true;
		chkReceiveMailEnabled.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkReceiveMailEnabled.ForeColor = Color.White;
		chkReceiveMailEnabled.Location = new Point(518, 624);
		chkReceiveMailEnabled.Name = "chkReceiveMailEnabled";
		chkReceiveMailEnabled.Size = new Size(99, 21);
		chkReceiveMailEnabled.TabIndex = 19;
		chkReceiveMailEnabled.Text = "换角前领邮件";
		chkReceiveMailEnabled.UseVisualStyleBackColor = true;
		chkPriorityMailEnabled.AutoSize = true;
		chkPriorityMailEnabled.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkPriorityMailEnabled.ForeColor = Color.White;
		chkPriorityMailEnabled.Location = new Point(404, 714);
		chkPriorityMailEnabled.Name = "chkPriorityMailEnabled";
		chkPriorityMailEnabled.Size = new Size(99, 21);
		chkPriorityMailEnabled.TabIndex = 18;
		chkPriorityMailEnabled.Text = "优先邮箱领取";
		chkPriorityMailEnabled.UseVisualStyleBackColor = true;
		chkExchangeCubeForTicket.AutoSize = true;
		chkExchangeCubeForTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkExchangeCubeForTicket.ForeColor = Color.White;
		chkExchangeCubeForTicket.Location = new Point(404, 654);
		chkExchangeCubeForTicket.Name = "chkExchangeCubeForTicket";
		chkExchangeCubeForTicket.Size = new Size(99, 21);
		chkExchangeCubeForTicket.TabIndex = 1;
		chkExchangeCubeForTicket.Text = "无色晶体换票";
		chkExchangeCubeForTicket.UseVisualStyleBackColor = true;
		chkExchangeEssenceForTicket.AutoSize = true;
		chkExchangeEssenceForTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkExchangeEssenceForTicket.ForeColor = Color.White;
		chkExchangeEssenceForTicket.Location = new Point(404, 684);
		chkExchangeEssenceForTicket.Name = "chkExchangeEssenceForTicket";
		chkExchangeEssenceForTicket.Size = new Size(99, 21);
		chkExchangeEssenceForTicket.TabIndex = 2;
		chkExchangeEssenceForTicket.Text = "玉荣精华换票";
		chkExchangeEssenceForTicket.UseVisualStyleBackColor = true;
		chkExchangeSoulForTicket.AutoSize = true;
		chkExchangeSoulForTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkExchangeSoulForTicket.ForeColor = Color.White;
		chkExchangeSoulForTicket.Location = new Point(404, 624);
		chkExchangeSoulForTicket.Name = "chkExchangeSoulForTicket";
		chkExchangeSoulForTicket.Size = new Size(99, 21);
		chkExchangeSoulForTicket.TabIndex = 3;
		chkExchangeSoulForTicket.Text = "辟邪玉魂换票";
		chkExchangeSoulForTicket.UseVisualStyleBackColor = true;
		groupBoxCustom1.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxCustom1.Controls.Add(groupBox2);
		groupBoxCustom1.Controls.Add(groupBox1);
		groupBoxCustom1.Controls.Add(lblSpecialType);
		groupBoxCustom1.Controls.Add(cmbPriority);
		groupBoxCustom1.Controls.Add(lblSpecialInterval);
		groupBoxCustom1.Controls.Add(cmbSpecialType);
		groupBoxCustom1.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxCustom1.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxCustom1.Location = new Point(15, 4);
		groupBoxCustom1.Name = "groupBoxCustom1";
		groupBoxCustom1.Size = new Size(889, 146);
		groupBoxCustom1.TabIndex = 12;
		groupBoxCustom1.TabStop = false;
		groupBoxCustom1.Text = "📤 上票";
		groupBox2.BackColor = Color.FromArgb(25, 25, 28);
		groupBox2.Controls.Add(txtSp_T_DK);
		groupBox2.Controls.Add(chkSp_DK);
		groupBox2.Controls.Add(txtSp_T_DB);
		groupBox2.Controls.Add(chkSp_DB);
		groupBox2.Controls.Add(txtSp_T_SLmax);
		groupBox2.Controls.Add(txtSp_T_SPmax);
		groupBox2.Controls.Add(txtSp_T_JYmax);
		groupBox2.Controls.Add(label11);
		groupBox2.Controls.Add(txtSp_T_SLmin);
		groupBox2.Controls.Add(txtSp_T_SPmin);
		groupBox2.Controls.Add(label12);
		groupBox2.Controls.Add(label13);
		groupBox2.Controls.Add(txtSp_T_JYmin);
		groupBox2.Controls.Add(label10);
		groupBox2.Controls.Add(txtSp_T_QT);
		groupBox2.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox2.ForeColor = Color.HotPink;
		groupBox2.Location = new Point(566, 13);
		groupBox2.Name = "groupBox2";
		groupBox2.Size = new Size(316, 120);
		groupBox2.TabIndex = 16;
		groupBox2.TabStop = false;
		groupBox2.Text = "组队";
		txtSp_T_DK.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_DK.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_DK.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_DK.ForeColor = Color.White;
		txtSp_T_DK.Location = new Point(250, 88);
		txtSp_T_DK.Name = "txtSp_T_DK";
		txtSp_T_DK.Size = new Size(57, 23);
		txtSp_T_DK.TabIndex = 45;
		txtSp_T_DK.Text = "5";
		txtSp_T_DK.TextAlign = HorizontalAlignment.Center;
		chkSp_DK.AutoSize = true;
		chkSp_DK.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSp_DK.ForeColor = Color.White;
		chkSp_DK.Location = new Point(168, 90);
		chkSp_DK.Name = "chkSp_DK";
		chkSp_DK.Size = new Size(75, 21);
		chkSp_DK.TabIndex = 44;
		chkSp_DK.Text = "丢可交易";
		chkSp_DK.UseVisualStyleBackColor = true;
		txtSp_T_DB.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_DB.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_DB.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_DB.ForeColor = Color.White;
		txtSp_T_DB.Location = new Point(250, 61);
		txtSp_T_DB.Name = "txtSp_T_DB";
		txtSp_T_DB.Size = new Size(57, 23);
		txtSp_T_DB.TabIndex = 43;
		txtSp_T_DB.Text = "5";
		txtSp_T_DB.TextAlign = HorizontalAlignment.Center;
		chkSp_DB.AutoSize = true;
		chkSp_DB.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSp_DB.ForeColor = Color.White;
		chkSp_DB.Location = new Point(168, 63);
		chkSp_DB.Name = "chkSp_DB";
		chkSp_DB.Size = new Size(87, 21);
		chkSp_DB.TabIndex = 42;
		chkSp_DB.Text = "丢不可交易";
		chkSp_DB.UseVisualStyleBackColor = true;
		txtSp_T_SLmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_SLmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_SLmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_SLmax.ForeColor = Color.White;
		txtSp_T_SLmax.Location = new Point(101, 88);
		txtSp_T_SLmax.Name = "txtSp_T_SLmax";
		txtSp_T_SLmax.Size = new Size(41, 23);
		txtSp_T_SLmax.TabIndex = 28;
		txtSp_T_SLmax.Text = "18";
		txtSp_T_SLmax.TextAlign = HorizontalAlignment.Center;
		txtSp_T_SPmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_SPmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_SPmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_SPmax.ForeColor = Color.White;
		txtSp_T_SPmax.Location = new Point(101, 30);
		txtSp_T_SPmax.Name = "txtSp_T_SPmax";
		txtSp_T_SPmax.Size = new Size(41, 23);
		txtSp_T_SPmax.TabIndex = 27;
		txtSp_T_SPmax.Text = "18";
		txtSp_T_SPmax.TextAlign = HorizontalAlignment.Center;
		txtSp_T_JYmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_JYmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_JYmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_JYmax.ForeColor = Color.White;
		txtSp_T_JYmax.Location = new Point(101, 59);
		txtSp_T_JYmax.Name = "txtSp_T_JYmax";
		txtSp_T_JYmax.Size = new Size(41, 23);
		txtSp_T_JYmax.TabIndex = 26;
		txtSp_T_JYmax.Text = "18";
		txtSp_T_JYmax.TextAlign = HorizontalAlignment.Center;
		label11.AutoSize = true;
		label11.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label11.ForeColor = Color.White;
		label11.Location = new Point(16, 91);
		label11.Name = "label11";
		label11.Size = new Size(32, 17);
		label11.TabIndex = 25;
		label11.Text = "试炼";
		txtSp_T_SLmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_SLmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_SLmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_SLmin.ForeColor = Color.White;
		txtSp_T_SLmin.Location = new Point(54, 88);
		txtSp_T_SLmin.Name = "txtSp_T_SLmin";
		txtSp_T_SLmin.Size = new Size(41, 23);
		txtSp_T_SLmin.TabIndex = 24;
		txtSp_T_SLmin.Text = "1";
		txtSp_T_SLmin.TextAlign = HorizontalAlignment.Center;
		txtSp_T_SPmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_SPmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_SPmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_SPmin.ForeColor = Color.White;
		txtSp_T_SPmin.Location = new Point(54, 30);
		txtSp_T_SPmin.Name = "txtSp_T_SPmin";
		txtSp_T_SPmin.Size = new Size(41, 23);
		txtSp_T_SPmin.TabIndex = 23;
		txtSp_T_SPmin.Text = "1";
		txtSp_T_SPmin.TextAlign = HorizontalAlignment.Center;
		label12.AutoSize = true;
		label12.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label12.ForeColor = Color.White;
		label12.Location = new Point(16, 33);
		label12.Name = "label12";
		label12.Size = new Size(32, 17);
		label12.TabIndex = 22;
		label12.Text = "账绑";
		label13.AutoSize = true;
		label13.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label13.ForeColor = Color.White;
		label13.Location = new Point(16, 62);
		label13.Name = "label13";
		label13.Size = new Size(32, 17);
		label13.TabIndex = 21;
		label13.Text = "交易";
		txtSp_T_JYmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_JYmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_JYmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_JYmin.ForeColor = Color.White;
		txtSp_T_JYmin.Location = new Point(54, 59);
		txtSp_T_JYmin.Name = "txtSp_T_JYmin";
		txtSp_T_JYmin.Size = new Size(41, 23);
		txtSp_T_JYmin.TabIndex = 20;
		txtSp_T_JYmin.Text = "1";
		txtSp_T_JYmin.TextAlign = HorizontalAlignment.Center;
		label10.AutoSize = true;
		label10.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label10.ForeColor = Color.White;
		label10.Location = new Point(228, 35);
		label10.Name = "label10";
		label10.Size = new Size(80, 17);
		label10.TabIndex = 19;
		label10.Text = "阶以后刷全图";
		txtSp_T_QT.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_T_QT.BorderStyle = BorderStyle.FixedSingle;
		txtSp_T_QT.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_T_QT.ForeColor = Color.White;
		txtSp_T_QT.Location = new Point(168, 32);
		txtSp_T_QT.Name = "txtSp_T_QT";
		txtSp_T_QT.Size = new Size(57, 23);
		txtSp_T_QT.TabIndex = 7;
		txtSp_T_QT.Text = "1";
		txtSp_T_QT.TextAlign = HorizontalAlignment.Center;
		groupBox1.BackColor = Color.FromArgb(25, 25, 28);
		groupBox1.Controls.Add(cmbSp_DLL);
		groupBox1.Controls.Add(chkSp_PS);
		groupBox1.Controls.Add(label9);
		groupBox1.Controls.Add(cmbSp_CT);
		groupBox1.Controls.Add(label8);
		groupBox1.Controls.Add(label7);
		groupBox1.Controls.Add(txtSp_O_CT);
		groupBox1.Controls.Add(label6);
		groupBox1.Controls.Add(txtSp_O_QT);
		groupBox1.Controls.Add(txtSp_O_SLmax);
		groupBox1.Controls.Add(txtSp_O_SPmax);
		groupBox1.Controls.Add(txtSp_O_JYmax);
		groupBox1.Controls.Add(label5);
		groupBox1.Controls.Add(txtSp_O_SLmin);
		groupBox1.Controls.Add(txtSp_O_SPmin);
		groupBox1.Controls.Add(lblSpecialCount);
		groupBox1.Controls.Add(lblPriority);
		groupBox1.Controls.Add(txtSp_O_JYmin);
		groupBox1.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox1.ForeColor = Color.HotPink;
		groupBox1.Location = new Point(145, 12);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new Size(415, 121);
		groupBox1.TabIndex = 15;
		groupBox1.TabStop = false;
		groupBox1.Text = "单人";
		cmbSp_DLL.BackColor = Color.FromArgb(40, 40, 44);
		cmbSp_DLL.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbSp_DLL.FlatStyle = FlatStyle.Flat;
		cmbSp_DLL.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbSp_DLL.ForeColor = Color.White;
		cmbSp_DLL.FormattingEnabled = true;
		cmbSp_DLL.Items.AddRange(new object[6] { "25%", "50%", "75%", "100%", "125%", "150%" });
		cmbSp_DLL.Location = new Point(314, 63);
		cmbSp_DLL.Name = "cmbSp_DLL";
		cmbSp_DLL.Size = new Size(89, 25);
		cmbSp_DLL.TabIndex = 22;
		chkSp_PS.AutoSize = true;
		chkSp_PS.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkSp_PS.ForeColor = Color.White;
		chkSp_PS.Location = new Point(140, 93);
		chkSp_PS.Name = "chkSp_PS";
		chkSp_PS.Size = new Size(75, 21);
		chkSp_PS.TabIndex = 25;
		chkSp_PS.Text = "打破损票";
		chkSp_PS.UseVisualStyleBackColor = true;
		label9.AutoSize = true;
		label9.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label9.ForeColor = Color.White;
		label9.Location = new Point(273, 69);
		label9.Name = "label9";
		label9.Size = new Size(44, 17);
		label9.TabIndex = 23;
		label9.Text = "掉落率";
		cmbSp_CT.BackColor = Color.FromArgb(40, 40, 44);
		cmbSp_CT.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbSp_CT.FlatStyle = FlatStyle.Flat;
		cmbSp_CT.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbSp_CT.ForeColor = Color.White;
		cmbSp_CT.FormattingEnabled = true;
		cmbSp_CT.Items.AddRange(new object[3] { "司南", "辟邪玉、玉荣", "司南碎片" });
		cmbSp_CT.Location = new Point(178, 63);
		cmbSp_CT.Name = "cmbSp_CT";
		cmbSp_CT.Size = new Size(89, 25);
		cmbSp_CT.TabIndex = 24;
		label8.AutoSize = true;
		label8.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label8.ForeColor = Color.White;
		label8.Location = new Point(137, 68);
		label8.Name = "label8";
		label8.Size = new Size(32, 17);
		label8.TabIndex = 21;
		label8.Text = "词条";
		label7.AutoSize = true;
		label7.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label7.ForeColor = Color.White;
		label7.Location = new Point(317, 33);
		label7.Name = "label7";
		label7.Size = new Size(92, 17);
		label7.TabIndex = 20;
		label7.Text = "阶以后刷词条票";
		txtSp_O_CT.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_CT.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_CT.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_CT.ForeColor = Color.White;
		txtSp_O_CT.Location = new Point(270, 30);
		txtSp_O_CT.Name = "txtSp_O_CT";
		txtSp_O_CT.Size = new Size(41, 23);
		txtSp_O_CT.TabIndex = 19;
		txtSp_O_CT.Text = "1";
		txtSp_O_CT.TextAlign = HorizontalAlignment.Center;
		label6.AutoSize = true;
		label6.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label6.ForeColor = Color.White;
		label6.Location = new Point(185, 33);
		label6.Name = "label6";
		label6.Size = new Size(80, 17);
		label6.TabIndex = 18;
		label6.Text = "阶以后刷全图";
		txtSp_O_QT.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_QT.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_QT.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_QT.ForeColor = Color.White;
		txtSp_O_QT.Location = new Point(138, 30);
		txtSp_O_QT.Name = "txtSp_O_QT";
		txtSp_O_QT.Size = new Size(41, 23);
		txtSp_O_QT.TabIndex = 17;
		txtSp_O_QT.Text = "1";
		txtSp_O_QT.TextAlign = HorizontalAlignment.Center;
		txtSp_O_SLmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_SLmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_SLmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_SLmax.ForeColor = Color.White;
		txtSp_O_SLmax.Location = new Point(91, 88);
		txtSp_O_SLmax.Name = "txtSp_O_SLmax";
		txtSp_O_SLmax.Size = new Size(41, 23);
		txtSp_O_SLmax.TabIndex = 16;
		txtSp_O_SLmax.Text = "18";
		txtSp_O_SLmax.TextAlign = HorizontalAlignment.Center;
		txtSp_O_SPmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_SPmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_SPmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_SPmax.ForeColor = Color.White;
		txtSp_O_SPmax.Location = new Point(91, 30);
		txtSp_O_SPmax.Name = "txtSp_O_SPmax";
		txtSp_O_SPmax.Size = new Size(41, 23);
		txtSp_O_SPmax.TabIndex = 15;
		txtSp_O_SPmax.Text = "18";
		txtSp_O_SPmax.TextAlign = HorizontalAlignment.Center;
		txtSp_O_JYmax.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_JYmax.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_JYmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_JYmax.ForeColor = Color.White;
		txtSp_O_JYmax.Location = new Point(91, 59);
		txtSp_O_JYmax.Name = "txtSp_O_JYmax";
		txtSp_O_JYmax.Size = new Size(41, 23);
		txtSp_O_JYmax.TabIndex = 14;
		txtSp_O_JYmax.Text = "18";
		txtSp_O_JYmax.TextAlign = HorizontalAlignment.Center;
		label5.AutoSize = true;
		label5.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label5.ForeColor = Color.White;
		label5.Location = new Point(6, 91);
		label5.Name = "label5";
		label5.Size = new Size(32, 17);
		label5.TabIndex = 13;
		label5.Text = "试炼";
		txtSp_O_SLmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_SLmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_SLmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_SLmin.ForeColor = Color.White;
		txtSp_O_SLmin.Location = new Point(44, 88);
		txtSp_O_SLmin.Name = "txtSp_O_SLmin";
		txtSp_O_SLmin.Size = new Size(41, 23);
		txtSp_O_SLmin.TabIndex = 12;
		txtSp_O_SLmin.Text = "1";
		txtSp_O_SLmin.TextAlign = HorizontalAlignment.Center;
		txtSp_O_SPmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_SPmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_SPmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_SPmin.ForeColor = Color.White;
		txtSp_O_SPmin.Location = new Point(44, 30);
		txtSp_O_SPmin.Name = "txtSp_O_SPmin";
		txtSp_O_SPmin.Size = new Size(41, 23);
		txtSp_O_SPmin.TabIndex = 11;
		txtSp_O_SPmin.Text = "1";
		txtSp_O_SPmin.TextAlign = HorizontalAlignment.Center;
		lblSpecialCount.AutoSize = true;
		lblSpecialCount.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblSpecialCount.ForeColor = Color.White;
		lblSpecialCount.Location = new Point(6, 33);
		lblSpecialCount.Name = "lblSpecialCount";
		lblSpecialCount.Size = new Size(32, 17);
		lblSpecialCount.TabIndex = 10;
		lblSpecialCount.Text = "账绑";
		lblPriority.AutoSize = true;
		lblPriority.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblPriority.ForeColor = Color.White;
		lblPriority.Location = new Point(6, 62);
		lblPriority.Name = "lblPriority";
		lblPriority.Size = new Size(32, 17);
		lblPriority.TabIndex = 8;
		lblPriority.Text = "交易";
		txtSp_O_JYmin.BackColor = Color.FromArgb(40, 40, 44);
		txtSp_O_JYmin.BorderStyle = BorderStyle.FixedSingle;
		txtSp_O_JYmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtSp_O_JYmin.ForeColor = Color.White;
		txtSp_O_JYmin.Location = new Point(44, 59);
		txtSp_O_JYmin.Name = "txtSp_O_JYmin";
		txtSp_O_JYmin.Size = new Size(41, 23);
		txtSp_O_JYmin.TabIndex = 7;
		txtSp_O_JYmin.Text = "1";
		txtSp_O_JYmin.TextAlign = HorizontalAlignment.Center;
		lblSpecialType.AutoSize = true;
		lblSpecialType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblSpecialType.ForeColor = Color.White;
		lblSpecialType.Location = new Point(12, 28);
		lblSpecialType.Name = "lblSpecialType";
		lblSpecialType.Size = new Size(56, 17);
		lblSpecialType.TabIndex = 4;
		lblSpecialType.Text = "上票模式";
		cmbPriority.BackColor = Color.FromArgb(40, 40, 44);
		cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbPriority.FlatStyle = FlatStyle.Flat;
		cmbPriority.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbPriority.ForeColor = Color.White;
		cmbPriority.FormattingEnabled = true;
		cmbPriority.Items.AddRange(new object[3] { "鼠标回城", "按键回城", "图内上票" });
		cmbPriority.Location = new Point(15, 48);
		cmbPriority.Name = "cmbPriority";
		cmbPriority.Size = new Size(113, 25);
		cmbPriority.TabIndex = 9;
		lblSpecialInterval.AutoSize = true;
		lblSpecialInterval.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblSpecialInterval.ForeColor = Color.White;
		lblSpecialInterval.Location = new Point(12, 88);
		lblSpecialInterval.Name = "lblSpecialInterval";
		lblSpecialInterval.Size = new Size(56, 17);
		lblSpecialInterval.TabIndex = 6;
		lblSpecialInterval.Text = "上票顺序";
		cmbSpecialType.BackColor = Color.FromArgb(40, 40, 44);
		cmbSpecialType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbSpecialType.FlatStyle = FlatStyle.Flat;
		cmbSpecialType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbSpecialType.ForeColor = Color.White;
		cmbSpecialType.FormattingEnabled = true;
		cmbSpecialType.Items.AddRange(new object[4] { "格子顺序", "从低到高", "从高到低", "随机上票" });
		cmbSpecialType.Location = new Point(15, 108);
		cmbSpecialType.Name = "cmbSpecialType";
		cmbSpecialType.Size = new Size(113, 25);
		cmbSpecialType.TabIndex = 5;
		groupBoxCustom2.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxCustom2.Controls.Add(grpAffixFilter);
		groupBoxCustom2.Controls.Add(cmbFj_BXYGrade);
		groupBoxCustom2.Controls.Add(label17);
		groupBoxCustom2.Controls.Add(chkFj_affixFilter);
		groupBoxCustom2.Controls.Add(cmbFj_BXYTradeTyp);
		groupBoxCustom2.Controls.Add(label16);
		groupBoxCustom2.Controls.Add(cmbFj_YRTradeType);
		groupBoxCustom2.Controls.Add(label15);
		groupBoxCustom2.Controls.Add(txtFjYrlmax);
		groupBoxCustom2.Controls.Add(txtFjYrlmin);
		groupBoxCustom2.Controls.Add(label14);
		groupBoxCustom2.Controls.Add(label4);
		groupBoxCustom2.Controls.Add(txtFj_Count);
		groupBoxCustom2.Controls.Add(label3);
		groupBoxCustom2.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxCustom2.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxCustom2.Location = new Point(15, 153);
		groupBoxCustom2.Name = "groupBoxCustom2";
		groupBoxCustom2.Size = new Size(889, 92);
		groupBoxCustom2.TabIndex = 13;
		groupBoxCustom2.TabStop = false;
		groupBoxCustom2.Text = "🔨 分解";
		grpAffixFilter.Controls.Add(chkSkillAttack);
		grpAffixFilter.Controls.Add(chkSkillLevel);
		grpAffixFilter.Controls.Add(chkHealBuff);
		grpAffixFilter.Controls.Add(chkAdditionalDamage);
		grpAffixFilter.Controls.Add(chkElementalGrant);
		grpAffixFilter.Controls.Add(chkElementalResist);
		grpAffixFilter.Controls.Add(chkAttributeValue);
		grpAffixFilter.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		grpAffixFilter.ForeColor = Color.LightGray;
		grpAffixFilter.Location = new Point(537, 9);
		grpAffixFilter.Name = "grpAffixFilter";
		grpAffixFilter.Size = new Size(345, 69);
		grpAffixFilter.TabIndex = 38;
		grpAffixFilter.TabStop = false;
		grpAffixFilter.Text = "词条过滤";
		chkSkillAttack.AutoSize = true;
		chkSkillAttack.Font = new Font("Microsoft YaHei UI", 9f);
		chkSkillAttack.ForeColor = Color.White;
		chkSkillAttack.Location = new Point(15, 18);
		chkSkillAttack.Name = "chkSkillAttack";
		chkSkillAttack.Size = new Size(75, 21);
		chkSkillAttack.TabIndex = 0;
		chkSkillAttack.Text = "技能攻击";
		chkSkillAttack.UseVisualStyleBackColor = true;
		chkSkillLevel.AutoSize = true;
		chkSkillLevel.Font = new Font("Microsoft YaHei UI", 9f);
		chkSkillLevel.ForeColor = Color.White;
		chkSkillLevel.Location = new Point(15, 42);
		chkSkillLevel.Name = "chkSkillLevel";
		chkSkillLevel.Size = new Size(75, 21);
		chkSkillLevel.TabIndex = 1;
		chkSkillLevel.Text = "技能等级";
		chkSkillLevel.UseVisualStyleBackColor = true;
		chkHealBuff.AutoSize = true;
		chkHealBuff.Font = new Font("Microsoft YaHei UI", 9f);
		chkHealBuff.ForeColor = Color.White;
		chkHealBuff.Location = new Point(95, 18);
		chkHealBuff.Name = "chkHealBuff";
		chkHealBuff.Size = new Size(80, 21);
		chkHealBuff.TabIndex = 2;
		chkHealBuff.Text = "奶系BUFF";
		chkHealBuff.UseVisualStyleBackColor = true;
		chkAdditionalDamage.AutoSize = true;
		chkAdditionalDamage.Font = new Font("Microsoft YaHei UI", 9f);
		chkAdditionalDamage.ForeColor = Color.White;
		chkAdditionalDamage.Location = new Point(95, 42);
		chkAdditionalDamage.Name = "chkAdditionalDamage";
		chkAdditionalDamage.Size = new Size(75, 21);
		chkAdditionalDamage.TabIndex = 3;
		chkAdditionalDamage.Text = "附加伤害";
		chkAdditionalDamage.UseVisualStyleBackColor = true;
		chkElementalGrant.AutoSize = true;
		chkElementalGrant.Font = new Font("Microsoft YaHei UI", 9f);
		chkElementalGrant.ForeColor = Color.White;
		chkElementalGrant.Location = new Point(180, 18);
		chkElementalGrant.Name = "chkElementalGrant";
		chkElementalGrant.Size = new Size(75, 21);
		chkElementalGrant.TabIndex = 4;
		chkElementalGrant.Text = "属性赋予";
		chkElementalGrant.UseVisualStyleBackColor = true;
		chkElementalResist.AutoSize = true;
		chkElementalResist.Font = new Font("Microsoft YaHei UI", 9f);
		chkElementalResist.ForeColor = Color.White;
		chkElementalResist.Location = new Point(180, 42);
		chkElementalResist.Name = "chkElementalResist";
		chkElementalResist.Size = new Size(75, 21);
		chkElementalResist.TabIndex = 5;
		chkElementalResist.Text = "属性抗性";
		chkElementalResist.UseVisualStyleBackColor = true;
		chkAttributeValue.AutoSize = true;
		chkAttributeValue.Font = new Font("Microsoft YaHei UI", 9f);
		chkAttributeValue.ForeColor = Color.White;
		chkAttributeValue.Location = new Point(255, 18);
		chkAttributeValue.Name = "chkAttributeValue";
		chkAttributeValue.Size = new Size(87, 21);
		chkAttributeValue.TabIndex = 6;
		chkAttributeValue.Text = "能力值属性";
		chkAttributeValue.UseVisualStyleBackColor = true;
		cmbFj_BXYGrade.BackColor = Color.FromArgb(40, 40, 44);
		cmbFj_BXYGrade.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbFj_BXYGrade.FlatStyle = FlatStyle.Flat;
		cmbFj_BXYGrade.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbFj_BXYGrade.ForeColor = Color.White;
		cmbFj_BXYGrade.FormattingEnabled = true;
		cmbFj_BXYGrade.Items.AddRange(new object[3] { "稀有", "神器", "稀有+神器" });
		cmbFj_BXYGrade.Location = new Point(433, 17);
		cmbFj_BXYGrade.Name = "cmbFj_BXYGrade";
		cmbFj_BXYGrade.Size = new Size(89, 25);
		cmbFj_BXYGrade.TabIndex = 36;
		label17.AutoSize = true;
		label17.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label17.ForeColor = Color.White;
		label17.Location = new Point(376, 22);
		label17.Name = "label17";
		label17.Size = new Size(56, 17);
		label17.TabIndex = 37;
		label17.Text = "辟邪品级";
		chkFj_affixFilter.AutoSize = true;
		chkFj_affixFilter.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		chkFj_affixFilter.ForeColor = Color.White;
		chkFj_affixFilter.Location = new Point(411, 57);
		chkFj_affixFilter.Name = "chkFj_affixFilter";
		chkFj_affixFilter.Size = new Size(111, 21);
		chkFj_affixFilter.TabIndex = 35;
		chkFj_affixFilter.Text = "辟邪玉词条过滤";
		chkFj_affixFilter.UseVisualStyleBackColor = true;
		cmbFj_BXYTradeTyp.BackColor = Color.FromArgb(40, 40, 44);
		cmbFj_BXYTradeTyp.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbFj_BXYTradeTyp.FlatStyle = FlatStyle.Flat;
		cmbFj_BXYTradeTyp.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbFj_BXYTradeTyp.ForeColor = Color.White;
		cmbFj_BXYTradeTyp.FormattingEnabled = true;
		cmbFj_BXYTradeTyp.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbFj_BXYTradeTyp.Location = new Point(257, 51);
		cmbFj_BXYTradeTyp.Name = "cmbFj_BXYTradeTyp";
		cmbFj_BXYTradeTyp.Size = new Size(96, 25);
		cmbFj_BXYTradeTyp.TabIndex = 33;
		label16.AutoSize = true;
		label16.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label16.ForeColor = Color.White;
		label16.Location = new Point(180, 56);
		label16.Name = "label16";
		label16.Size = new Size(80, 17);
		label16.TabIndex = 34;
		label16.Text = "辟邪交易类型";
		cmbFj_YRTradeType.BackColor = Color.FromArgb(40, 40, 44);
		cmbFj_YRTradeType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbFj_YRTradeType.FlatStyle = FlatStyle.Flat;
		cmbFj_YRTradeType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbFj_YRTradeType.ForeColor = Color.White;
		cmbFj_YRTradeType.FormattingEnabled = true;
		cmbFj_YRTradeType.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbFj_YRTradeType.Location = new Point(257, 18);
		cmbFj_YRTradeType.Name = "cmbFj_YRTradeType";
		cmbFj_YRTradeType.Size = new Size(96, 25);
		cmbFj_YRTradeType.TabIndex = 31;
		label15.AutoSize = true;
		label15.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label15.ForeColor = Color.White;
		label15.Location = new Point(180, 23);
		label15.Name = "label15";
		label15.Size = new Size(80, 17);
		label15.TabIndex = 32;
		label15.Text = "玉荣交易类型";
		txtFjYrlmax.BackColor = Color.FromArgb(40, 40, 44);
		txtFjYrlmax.BorderStyle = BorderStyle.FixedSingle;
		txtFjYrlmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtFjYrlmax.ForeColor = Color.White;
		txtFjYrlmax.Location = new Point(123, 52);
		txtFjYrlmax.Name = "txtFjYrlmax";
		txtFjYrlmax.Size = new Size(41, 23);
		txtFjYrlmax.TabIndex = 30;
		txtFjYrlmax.Text = "30";
		txtFjYrlmax.TextAlign = HorizontalAlignment.Center;
		txtFjYrlmin.BackColor = Color.FromArgb(40, 40, 44);
		txtFjYrlmin.BorderStyle = BorderStyle.FixedSingle;
		txtFjYrlmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtFjYrlmin.ForeColor = Color.White;
		txtFjYrlmin.Location = new Point(78, 52);
		txtFjYrlmin.Name = "txtFjYrlmin";
		txtFjYrlmin.Size = new Size(41, 23);
		txtFjYrlmin.TabIndex = 29;
		txtFjYrlmin.Text = "1";
		txtFjYrlmin.TextAlign = HorizontalAlignment.Center;
		label14.AutoSize = true;
		label14.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label14.ForeColor = Color.White;
		label14.Location = new Point(13, 55);
		label14.Name = "label14";
		label14.Size = new Size(68, 17);
		label14.TabIndex = 28;
		label14.Text = "分解玉荣力";
		label4.AutoSize = true;
		label4.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label4.ForeColor = Color.White;
		label4.Location = new Point(121, 25);
		label4.Name = "label4";
		label4.Size = new Size(43, 17);
		label4.TabIndex = 8;
		label4.Text = "%分解";
		txtFj_Count.BackColor = Color.FromArgb(40, 40, 44);
		txtFj_Count.BorderStyle = BorderStyle.FixedSingle;
		txtFj_Count.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtFj_Count.ForeColor = Color.White;
		txtFj_Count.Location = new Point(78, 22);
		txtFj_Count.Name = "txtFj_Count";
		txtFj_Count.Size = new Size(41, 23);
		txtFj_Count.TabIndex = 11;
		txtFj_Count.Text = "80";
		txtFj_Count.TextAlign = HorizontalAlignment.Center;
		label3.AutoSize = true;
		label3.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label3.ForeColor = Color.White;
		label3.Location = new Point(14, 25);
		label3.Name = "label3";
		label3.Size = new Size(56, 17);
		label3.TabIndex = 10;
		label3.Text = "背包达到";
		groupBoxCustom3.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxCustom3.Controls.Add(txtBanknoteFragment);
		groupBoxCustom3.Controls.Add(label25);
		groupBoxCustom3.Controls.Add(txtXp_Count);
		groupBoxCustom3.Controls.Add(label27);
		groupBoxCustom3.Controls.Add(cmbTicketType);
		groupBoxCustom3.Controls.Add(lblTicketType);
		groupBoxCustom3.Controls.Add(groupBox4);
		groupBoxCustom3.Controls.Add(groupBox3);
		groupBoxCustom3.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxCustom3.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxCustom3.Location = new Point(15, 246);
		groupBoxCustom3.Name = "groupBoxCustom3";
		groupBoxCustom3.Size = new Size(889, 245);
		groupBoxCustom3.TabIndex = 14;
		groupBoxCustom3.TabStop = false;
		groupBoxCustom3.Text = "🧹 洗票";
		txtBanknoteFragment.BackColor = Color.FromArgb(40, 40, 44);
		txtBanknoteFragment.BorderStyle = BorderStyle.FixedSingle;
		txtBanknoteFragment.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtBanknoteFragment.ForeColor = Color.White;
		txtBanknoteFragment.Location = new Point(832, 86);
		txtBanknoteFragment.Name = "txtBanknoteFragment";
		txtBanknoteFragment.Size = new Size(50, 23);
		txtBanknoteFragment.TabIndex = 34;
		txtBanknoteFragment.Text = "40";
		txtBanknoteFragment.TextAlign = HorizontalAlignment.Center;
		label25.AutoSize = true;
		label25.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label25.ForeColor = Color.White;
		label25.Location = new Point(758, 89);
		label25.Name = "label25";
		label25.Size = new Size(56, 17);
		label25.TabIndex = 33;
		label25.Text = "预留碎片";
		txtXp_Count.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Count.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Count.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Count.ForeColor = Color.White;
		txtXp_Count.Location = new Point(832, 26);
		txtXp_Count.Name = "txtXp_Count";
		txtXp_Count.Size = new Size(50, 23);
		txtXp_Count.TabIndex = 30;
		txtXp_Count.Text = "10";
		txtXp_Count.TextAlign = HorizontalAlignment.Center;
		label27.AutoSize = true;
		label27.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label27.ForeColor = Color.White;
		label27.Location = new Point(758, 29);
		label27.Name = "label27";
		label27.Size = new Size(68, 17);
		label27.TabIndex = 29;
		label27.Text = "单票洗上限";
		cmbTicketType.BackColor = Color.FromArgb(40, 40, 44);
		cmbTicketType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbTicketType.FlatStyle = FlatStyle.Flat;
		cmbTicketType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbTicketType.ForeColor = Color.White;
		cmbTicketType.FormattingEnabled = true;
		cmbTicketType.Items.AddRange(new object[3] { "可交易", "不可交易", "全部" });
		cmbTicketType.Location = new Point(815, 55);
		cmbTicketType.Name = "cmbTicketType";
		cmbTicketType.Size = new Size(67, 25);
		cmbTicketType.TabIndex = 31;
		lblTicketType.AutoSize = true;
		lblTicketType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		lblTicketType.ForeColor = Color.White;
		lblTicketType.Location = new Point(758, 59);
		lblTicketType.Name = "lblTicketType";
		lblTicketType.Size = new Size(44, 17);
		lblTicketType.TabIndex = 32;
		lblTicketType.Text = "票类型";
		groupBox4.BackColor = Color.FromArgb(25, 25, 28);
		groupBox4.Controls.Add(cmbXp_Team2BXYGrade);
		groupBox4.Controls.Add(label49);
		groupBox4.Controls.Add(cmbXp_Team2BXYTradeTyp);
		groupBox4.Controls.Add(label50);
		groupBox4.Controls.Add(cmbXp_Team2Monster);
		groupBox4.Controls.Add(label51);
		groupBox4.Controls.Add(cmbXp_Team2Probability);
		groupBox4.Controls.Add(label52);
		groupBox4.Controls.Add(cmbXp_Team2Entry);
		groupBox4.Controls.Add(label53);
		groupBox4.Controls.Add(txtXp_Team2_max);
		groupBox4.Controls.Add(txtXp_Team2_min);
		groupBox4.Controls.Add(label54);
		groupBox4.Controls.Add(cmbXp_Team1BXYGrade);
		groupBox4.Controls.Add(label47);
		groupBox4.Controls.Add(cmbXp_Team1BXYTradeTyp);
		groupBox4.Controls.Add(label48);
		groupBox4.Controls.Add(cmbXp_Team1Monster);
		groupBox4.Controls.Add(label39);
		groupBox4.Controls.Add(cmbXp_Team1Probability);
		groupBox4.Controls.Add(label21);
		groupBox4.Controls.Add(cmbXp_Team1Entry);
		groupBox4.Controls.Add(label22);
		groupBox4.Controls.Add(txtXp_Team1_max);
		groupBox4.Controls.Add(txtXp_Team1_min);
		groupBox4.Controls.Add(label23);
		groupBox4.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox4.ForeColor = Color.HotPink;
		groupBox4.Location = new Point(398, 18);
		groupBox4.Name = "groupBox4";
		groupBox4.Size = new Size(358, 212);
		groupBox4.TabIndex = 17;
		groupBox4.TabStop = false;
		groupBox4.Text = "组队";
		cmbXp_Team2BXYGrade.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team2BXYGrade.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team2BXYGrade.FlatStyle = FlatStyle.Flat;
		cmbXp_Team2BXYGrade.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team2BXYGrade.ForeColor = Color.White;
		cmbXp_Team2BXYGrade.FormattingEnabled = true;
		cmbXp_Team2BXYGrade.Items.AddRange(new object[2] { "稀有", "神器" });
		cmbXp_Team2BXYGrade.Location = new Point(256, 178);
		cmbXp_Team2BXYGrade.Name = "cmbXp_Team2BXYGrade";
		cmbXp_Team2BXYGrade.Size = new Size(87, 25);
		cmbXp_Team2BXYGrade.TabIndex = 43;
		label49.AutoSize = true;
		label49.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label49.ForeColor = Color.White;
		label49.Location = new Point(194, 182);
		label49.Name = "label49";
		label49.Size = new Size(68, 17);
		label49.TabIndex = 44;
		label49.Text = "辟邪玉品级";
		cmbXp_Team2BXYTradeTyp.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team2BXYTradeTyp.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team2BXYTradeTyp.FlatStyle = FlatStyle.Flat;
		cmbXp_Team2BXYTradeTyp.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team2BXYTradeTyp.ForeColor = Color.White;
		cmbXp_Team2BXYTradeTyp.FormattingEnabled = true;
		cmbXp_Team2BXYTradeTyp.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbXp_Team2BXYTradeTyp.Location = new Point(109, 178);
		cmbXp_Team2BXYTradeTyp.Name = "cmbXp_Team2BXYTradeTyp";
		cmbXp_Team2BXYTradeTyp.Size = new Size(80, 25);
		cmbXp_Team2BXYTradeTyp.TabIndex = 45;
		label50.AutoSize = true;
		label50.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label50.ForeColor = Color.White;
		label50.Location = new Point(11, 183);
		label50.Name = "label50";
		label50.Size = new Size(92, 17);
		label50.TabIndex = 42;
		label50.Text = "辟邪玉交易类型";
		cmbXp_Team2Monster.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team2Monster.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team2Monster.FlatStyle = FlatStyle.Flat;
		cmbXp_Team2Monster.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team2Monster.ForeColor = Color.White;
		cmbXp_Team2Monster.FormattingEnabled = true;
		cmbXp_Team2Monster.Items.AddRange(new object[5] { "0%", "25%", "50%", "75%", "100%" });
		cmbXp_Team2Monster.Location = new Point(256, 119);
		cmbXp_Team2Monster.Name = "cmbXp_Team2Monster";
		cmbXp_Team2Monster.Size = new Size(87, 25);
		cmbXp_Team2Monster.TabIndex = 41;
		label51.AutoSize = true;
		label51.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label51.ForeColor = Color.White;
		label51.Location = new Point(194, 123);
		label51.Name = "label51";
		label51.Size = new Size(56, 17);
		label51.TabIndex = 40;
		label51.Text = "出凶视为";
		cmbXp_Team2Probability.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team2Probability.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team2Probability.FlatStyle = FlatStyle.Flat;
		cmbXp_Team2Probability.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team2Probability.ForeColor = Color.White;
		cmbXp_Team2Probability.FormattingEnabled = true;
		cmbXp_Team2Probability.Items.AddRange(new object[6] { "25%", "50%", "75%", "100%", "125%", "150%" });
		cmbXp_Team2Probability.Location = new Point(256, 148);
		cmbXp_Team2Probability.Name = "cmbXp_Team2Probability";
		cmbXp_Team2Probability.Size = new Size(87, 25);
		cmbXp_Team2Probability.TabIndex = 37;
		label52.AutoSize = true;
		label52.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label52.ForeColor = Color.White;
		label52.Location = new Point(194, 152);
		label52.Name = "label52";
		label52.Size = new Size(44, 17);
		label52.TabIndex = 38;
		label52.Text = "掉落率";
		cmbXp_Team2Entry.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team2Entry.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team2Entry.FlatStyle = FlatStyle.Flat;
		cmbXp_Team2Entry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team2Entry.ForeColor = Color.White;
		cmbXp_Team2Entry.FormattingEnabled = true;
		cmbXp_Team2Entry.Items.AddRange(new object[3] { "司南掉落", "辟邪、玉荣掉落", "司南碎片" });
		cmbXp_Team2Entry.Location = new Point(61, 148);
		cmbXp_Team2Entry.Name = "cmbXp_Team2Entry";
		cmbXp_Team2Entry.Size = new Size(125, 25);
		cmbXp_Team2Entry.TabIndex = 39;
		label53.AutoSize = true;
		label53.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label53.ForeColor = Color.White;
		label53.Location = new Point(11, 152);
		label53.Name = "label53";
		label53.Size = new Size(32, 17);
		label53.TabIndex = 36;
		label53.Text = "词条";
		txtXp_Team2_max.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Team2_max.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Team2_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Team2_max.ForeColor = Color.White;
		txtXp_Team2_max.Location = new Point(128, 119);
		txtXp_Team2_max.Name = "txtXp_Team2_max";
		txtXp_Team2_max.Size = new Size(58, 23);
		txtXp_Team2_max.TabIndex = 35;
		txtXp_Team2_max.Text = "18";
		txtXp_Team2_max.TextAlign = HorizontalAlignment.Center;
		txtXp_Team2_min.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Team2_min.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Team2_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Team2_min.ForeColor = Color.White;
		txtXp_Team2_min.Location = new Point(61, 119);
		txtXp_Team2_min.Name = "txtXp_Team2_min";
		txtXp_Team2_min.Size = new Size(54, 23);
		txtXp_Team2_min.TabIndex = 34;
		txtXp_Team2_min.Text = "12";
		txtXp_Team2_min.TextAlign = HorizontalAlignment.Center;
		label54.AutoSize = true;
		label54.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label54.ForeColor = Color.White;
		label54.Location = new Point(11, 122);
		label54.Name = "label54";
		label54.Size = new Size(32, 17);
		label54.TabIndex = 33;
		label54.Text = "阶数";
		cmbXp_Team1BXYGrade.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team1BXYGrade.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team1BXYGrade.FlatStyle = FlatStyle.Flat;
		cmbXp_Team1BXYGrade.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team1BXYGrade.ForeColor = Color.White;
		cmbXp_Team1BXYGrade.FormattingEnabled = true;
		cmbXp_Team1BXYGrade.Items.AddRange(new object[2] { "稀有", "神器" });
		cmbXp_Team1BXYGrade.Location = new Point(256, 76);
		cmbXp_Team1BXYGrade.Name = "cmbXp_Team1BXYGrade";
		cmbXp_Team1BXYGrade.Size = new Size(87, 25);
		cmbXp_Team1BXYGrade.TabIndex = 30;
		label47.AutoSize = true;
		label47.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label47.ForeColor = Color.White;
		label47.Location = new Point(194, 80);
		label47.Name = "label47";
		label47.Size = new Size(68, 17);
		label47.TabIndex = 31;
		label47.Text = "辟邪玉品级";
		cmbXp_Team1BXYTradeTyp.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team1BXYTradeTyp.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team1BXYTradeTyp.FlatStyle = FlatStyle.Flat;
		cmbXp_Team1BXYTradeTyp.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team1BXYTradeTyp.ForeColor = Color.White;
		cmbXp_Team1BXYTradeTyp.FormattingEnabled = true;
		cmbXp_Team1BXYTradeTyp.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbXp_Team1BXYTradeTyp.Location = new Point(109, 76);
		cmbXp_Team1BXYTradeTyp.Name = "cmbXp_Team1BXYTradeTyp";
		cmbXp_Team1BXYTradeTyp.Size = new Size(80, 25);
		cmbXp_Team1BXYTradeTyp.TabIndex = 32;
		label48.AutoSize = true;
		label48.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label48.ForeColor = Color.White;
		label48.Location = new Point(11, 81);
		label48.Name = "label48";
		label48.Size = new Size(92, 17);
		label48.TabIndex = 29;
		label48.Text = "辟邪玉交易类型";
		cmbXp_Team1Monster.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team1Monster.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team1Monster.FlatStyle = FlatStyle.Flat;
		cmbXp_Team1Monster.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team1Monster.ForeColor = Color.White;
		cmbXp_Team1Monster.FormattingEnabled = true;
		cmbXp_Team1Monster.Items.AddRange(new object[5] { "0%", "25%", "50%", "75%", "100%" });
		cmbXp_Team1Monster.Location = new Point(256, 17);
		cmbXp_Team1Monster.Name = "cmbXp_Team1Monster";
		cmbXp_Team1Monster.Size = new Size(87, 25);
		cmbXp_Team1Monster.TabIndex = 26;
		label39.AutoSize = true;
		label39.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label39.ForeColor = Color.White;
		label39.Location = new Point(194, 21);
		label39.Name = "label39";
		label39.Size = new Size(56, 17);
		label39.TabIndex = 25;
		label39.Text = "出凶视为";
		cmbXp_Team1Probability.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team1Probability.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team1Probability.FlatStyle = FlatStyle.Flat;
		cmbXp_Team1Probability.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team1Probability.ForeColor = Color.White;
		cmbXp_Team1Probability.FormattingEnabled = true;
		cmbXp_Team1Probability.Items.AddRange(new object[6] { "25%", "50%", "75%", "100%", "125%", "150%" });
		cmbXp_Team1Probability.Location = new Point(256, 46);
		cmbXp_Team1Probability.Name = "cmbXp_Team1Probability";
		cmbXp_Team1Probability.Size = new Size(87, 25);
		cmbXp_Team1Probability.TabIndex = 22;
		label21.AutoSize = true;
		label21.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label21.ForeColor = Color.White;
		label21.Location = new Point(194, 50);
		label21.Name = "label21";
		label21.Size = new Size(44, 17);
		label21.TabIndex = 23;
		label21.Text = "掉落率";
		cmbXp_Team1Entry.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Team1Entry.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Team1Entry.FlatStyle = FlatStyle.Flat;
		cmbXp_Team1Entry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Team1Entry.ForeColor = Color.White;
		cmbXp_Team1Entry.FormattingEnabled = true;
		cmbXp_Team1Entry.Items.AddRange(new object[3] { "司南掉落", "辟邪、玉荣掉落", "司南碎片" });
		cmbXp_Team1Entry.Location = new Point(61, 46);
		cmbXp_Team1Entry.Name = "cmbXp_Team1Entry";
		cmbXp_Team1Entry.Size = new Size(125, 25);
		cmbXp_Team1Entry.TabIndex = 24;
		label22.AutoSize = true;
		label22.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label22.ForeColor = Color.White;
		label22.Location = new Point(11, 50);
		label22.Name = "label22";
		label22.Size = new Size(32, 17);
		label22.TabIndex = 21;
		label22.Text = "词条";
		txtXp_Team1_max.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Team1_max.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Team1_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Team1_max.ForeColor = Color.White;
		txtXp_Team1_max.Location = new Point(128, 17);
		txtXp_Team1_max.Name = "txtXp_Team1_max";
		txtXp_Team1_max.Size = new Size(58, 23);
		txtXp_Team1_max.TabIndex = 15;
		txtXp_Team1_max.Text = "11";
		txtXp_Team1_max.TextAlign = HorizontalAlignment.Center;
		txtXp_Team1_min.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Team1_min.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Team1_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Team1_min.ForeColor = Color.White;
		txtXp_Team1_min.Location = new Point(61, 17);
		txtXp_Team1_min.Name = "txtXp_Team1_min";
		txtXp_Team1_min.Size = new Size(54, 23);
		txtXp_Team1_min.TabIndex = 11;
		txtXp_Team1_min.Text = "1";
		txtXp_Team1_min.TextAlign = HorizontalAlignment.Center;
		label23.AutoSize = true;
		label23.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label23.ForeColor = Color.White;
		label23.Location = new Point(11, 20);
		label23.Name = "label23";
		label23.Size = new Size(32, 17);
		label23.TabIndex = 10;
		label23.Text = "阶数";
		groupBox3.BackColor = Color.FromArgb(25, 25, 28);
		groupBox3.Controls.Add(cmbXp_Solo2BXYGrade);
		groupBox3.Controls.Add(label57);
		groupBox3.Controls.Add(cmbXp_Solo2BXYTradeTyp);
		groupBox3.Controls.Add(label58);
		groupBox3.Controls.Add(cmbXp_Solo1BXYGrade);
		groupBox3.Controls.Add(label56);
		groupBox3.Controls.Add(cmbXp_Solo1BXYTradeTyp);
		groupBox3.Controls.Add(label55);
		groupBox3.Controls.Add(cmbXp_Solo2Probability);
		groupBox3.Controls.Add(label44);
		groupBox3.Controls.Add(cmbXp_Solo2Entry);
		groupBox3.Controls.Add(label45);
		groupBox3.Controls.Add(txtXp_Solo2_max);
		groupBox3.Controls.Add(txtXp_Solo2_min);
		groupBox3.Controls.Add(label46);
		groupBox3.Controls.Add(cmbXp_Solo1Probability);
		groupBox3.Controls.Add(label19);
		groupBox3.Controls.Add(cmbXp_Solo1Entry);
		groupBox3.Controls.Add(label20);
		groupBox3.Controls.Add(txtXp_Solo1_max);
		groupBox3.Controls.Add(txtXp_Solo1_min);
		groupBox3.Controls.Add(label24);
		groupBox3.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox3.ForeColor = Color.HotPink;
		groupBox3.Location = new Point(17, 18);
		groupBox3.Name = "groupBox3";
		groupBox3.Size = new Size(374, 213);
		groupBox3.TabIndex = 16;
		groupBox3.TabStop = false;
		groupBox3.Text = "单人";
		cmbXp_Solo2BXYGrade.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo2BXYGrade.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo2BXYGrade.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo2BXYGrade.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo2BXYGrade.ForeColor = Color.White;
		cmbXp_Solo2BXYGrade.FormattingEnabled = true;
		cmbXp_Solo2BXYGrade.Items.AddRange(new object[2] { "稀有", "神器" });
		cmbXp_Solo2BXYGrade.Location = new Point(288, 182);
		cmbXp_Solo2BXYGrade.Name = "cmbXp_Solo2BXYGrade";
		cmbXp_Solo2BXYGrade.Size = new Size(80, 25);
		cmbXp_Solo2BXYGrade.TabIndex = 52;
		label57.AutoSize = true;
		label57.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label57.ForeColor = Color.White;
		label57.Location = new Point(191, 185);
		label57.Name = "label57";
		label57.Size = new Size(68, 17);
		label57.TabIndex = 53;
		label57.Text = "辟邪玉品级";
		cmbXp_Solo2BXYTradeTyp.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo2BXYTradeTyp.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo2BXYTradeTyp.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo2BXYTradeTyp.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo2BXYTradeTyp.ForeColor = Color.White;
		cmbXp_Solo2BXYTradeTyp.FormattingEnabled = true;
		cmbXp_Solo2BXYTradeTyp.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbXp_Solo2BXYTradeTyp.Location = new Point(288, 148);
		cmbXp_Solo2BXYTradeTyp.Name = "cmbXp_Solo2BXYTradeTyp";
		cmbXp_Solo2BXYTradeTyp.Size = new Size(80, 25);
		cmbXp_Solo2BXYTradeTyp.TabIndex = 51;
		label58.AutoSize = true;
		label58.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label58.ForeColor = Color.White;
		label58.Location = new Point(190, 153);
		label58.Name = "label58";
		label58.Size = new Size(92, 17);
		label58.TabIndex = 50;
		label58.Text = "辟邪玉交易类型";
		cmbXp_Solo1BXYGrade.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo1BXYGrade.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo1BXYGrade.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo1BXYGrade.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo1BXYGrade.ForeColor = Color.White;
		cmbXp_Solo1BXYGrade.FormattingEnabled = true;
		cmbXp_Solo1BXYGrade.Items.AddRange(new object[2] { "稀有", "神器" });
		cmbXp_Solo1BXYGrade.Location = new Point(288, 79);
		cmbXp_Solo1BXYGrade.Name = "cmbXp_Solo1BXYGrade";
		cmbXp_Solo1BXYGrade.Size = new Size(80, 25);
		cmbXp_Solo1BXYGrade.TabIndex = 48;
		label56.AutoSize = true;
		label56.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label56.ForeColor = Color.White;
		label56.Location = new Point(191, 82);
		label56.Name = "label56";
		label56.Size = new Size(68, 17);
		label56.TabIndex = 49;
		label56.Text = "辟邪玉品级";
		cmbXp_Solo1BXYTradeTyp.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo1BXYTradeTyp.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo1BXYTradeTyp.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo1BXYTradeTyp.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo1BXYTradeTyp.ForeColor = Color.White;
		cmbXp_Solo1BXYTradeTyp.FormattingEnabled = true;
		cmbXp_Solo1BXYTradeTyp.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbXp_Solo1BXYTradeTyp.Location = new Point(288, 45);
		cmbXp_Solo1BXYTradeTyp.Name = "cmbXp_Solo1BXYTradeTyp";
		cmbXp_Solo1BXYTradeTyp.Size = new Size(80, 25);
		cmbXp_Solo1BXYTradeTyp.TabIndex = 47;
		label55.AutoSize = true;
		label55.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label55.ForeColor = Color.White;
		label55.Location = new Point(190, 50);
		label55.Name = "label55";
		label55.Size = new Size(92, 17);
		label55.TabIndex = 46;
		label55.Text = "辟邪玉交易类型";
		cmbXp_Solo2Probability.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo2Probability.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo2Probability.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo2Probability.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo2Probability.ForeColor = Color.White;
		cmbXp_Solo2Probability.FormattingEnabled = true;
		cmbXp_Solo2Probability.Items.AddRange(new object[6] { "25%", "50%", "75%", "100%", "125%", "150%" });
		cmbXp_Solo2Probability.Location = new Point(56, 180);
		cmbXp_Solo2Probability.Name = "cmbXp_Solo2Probability";
		cmbXp_Solo2Probability.Size = new Size(125, 25);
		cmbXp_Solo2Probability.TabIndex = 29;
		label44.AutoSize = true;
		label44.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label44.ForeColor = Color.White;
		label44.Location = new Point(8, 185);
		label44.Name = "label44";
		label44.Size = new Size(44, 17);
		label44.TabIndex = 30;
		label44.Text = "掉落率";
		cmbXp_Solo2Entry.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo2Entry.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo2Entry.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo2Entry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo2Entry.ForeColor = Color.White;
		cmbXp_Solo2Entry.FormattingEnabled = true;
		cmbXp_Solo2Entry.Items.AddRange(new object[3] { "司南掉落", "辟邪、玉荣掉落", "司南碎片" });
		cmbXp_Solo2Entry.Location = new Point(56, 148);
		cmbXp_Solo2Entry.Name = "cmbXp_Solo2Entry";
		cmbXp_Solo2Entry.Size = new Size(125, 25);
		cmbXp_Solo2Entry.TabIndex = 31;
		label45.AutoSize = true;
		label45.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label45.ForeColor = Color.White;
		label45.Location = new Point(8, 154);
		label45.Name = "label45";
		label45.Size = new Size(32, 17);
		label45.TabIndex = 28;
		label45.Text = "词条";
		txtXp_Solo2_max.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Solo2_max.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Solo2_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Solo2_max.ForeColor = Color.White;
		txtXp_Solo2_max.Location = new Point(123, 120);
		txtXp_Solo2_max.Name = "txtXp_Solo2_max";
		txtXp_Solo2_max.Size = new Size(58, 23);
		txtXp_Solo2_max.TabIndex = 27;
		txtXp_Solo2_max.Text = "18";
		txtXp_Solo2_max.TextAlign = HorizontalAlignment.Center;
		txtXp_Solo2_min.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Solo2_min.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Solo2_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Solo2_min.ForeColor = Color.White;
		txtXp_Solo2_min.Location = new Point(56, 120);
		txtXp_Solo2_min.Name = "txtXp_Solo2_min";
		txtXp_Solo2_min.Size = new Size(54, 23);
		txtXp_Solo2_min.TabIndex = 26;
		txtXp_Solo2_min.Text = "11";
		txtXp_Solo2_min.TextAlign = HorizontalAlignment.Center;
		label46.AutoSize = true;
		label46.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label46.ForeColor = Color.White;
		label46.Location = new Point(8, 123);
		label46.Name = "label46";
		label46.Size = new Size(32, 17);
		label46.TabIndex = 25;
		label46.Text = "阶数";
		cmbXp_Solo1Probability.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo1Probability.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo1Probability.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo1Probability.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo1Probability.ForeColor = Color.White;
		cmbXp_Solo1Probability.FormattingEnabled = true;
		cmbXp_Solo1Probability.Items.AddRange(new object[6] { "25%", "50%", "75%", "100%", "125%", "150%" });
		cmbXp_Solo1Probability.Location = new Point(56, 77);
		cmbXp_Solo1Probability.Name = "cmbXp_Solo1Probability";
		cmbXp_Solo1Probability.Size = new Size(125, 25);
		cmbXp_Solo1Probability.TabIndex = 22;
		label19.AutoSize = true;
		label19.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label19.ForeColor = Color.White;
		label19.Location = new Point(8, 82);
		label19.Name = "label19";
		label19.Size = new Size(44, 17);
		label19.TabIndex = 23;
		label19.Text = "掉落率";
		cmbXp_Solo1Entry.BackColor = Color.FromArgb(40, 40, 44);
		cmbXp_Solo1Entry.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbXp_Solo1Entry.FlatStyle = FlatStyle.Flat;
		cmbXp_Solo1Entry.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbXp_Solo1Entry.ForeColor = Color.White;
		cmbXp_Solo1Entry.FormattingEnabled = true;
		cmbXp_Solo1Entry.Items.AddRange(new object[3] { "司南掉落", "辟邪、玉荣掉落", "司南碎片" });
		cmbXp_Solo1Entry.Location = new Point(56, 45);
		cmbXp_Solo1Entry.Name = "cmbXp_Solo1Entry";
		cmbXp_Solo1Entry.Size = new Size(125, 25);
		cmbXp_Solo1Entry.TabIndex = 24;
		label20.AutoSize = true;
		label20.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label20.ForeColor = Color.White;
		label20.Location = new Point(8, 51);
		label20.Name = "label20";
		label20.Size = new Size(32, 17);
		label20.TabIndex = 21;
		label20.Text = "词条";
		txtXp_Solo1_max.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Solo1_max.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Solo1_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Solo1_max.ForeColor = Color.White;
		txtXp_Solo1_max.Location = new Point(123, 17);
		txtXp_Solo1_max.Name = "txtXp_Solo1_max";
		txtXp_Solo1_max.Size = new Size(58, 23);
		txtXp_Solo1_max.TabIndex = 15;
		txtXp_Solo1_max.Text = "10";
		txtXp_Solo1_max.TextAlign = HorizontalAlignment.Center;
		txtXp_Solo1_min.BackColor = Color.FromArgb(40, 40, 44);
		txtXp_Solo1_min.BorderStyle = BorderStyle.FixedSingle;
		txtXp_Solo1_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtXp_Solo1_min.ForeColor = Color.White;
		txtXp_Solo1_min.Location = new Point(56, 17);
		txtXp_Solo1_min.Name = "txtXp_Solo1_min";
		txtXp_Solo1_min.Size = new Size(54, 23);
		txtXp_Solo1_min.TabIndex = 11;
		txtXp_Solo1_min.Text = "1";
		txtXp_Solo1_min.TextAlign = HorizontalAlignment.Center;
		label24.AutoSize = true;
		label24.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label24.ForeColor = Color.White;
		label24.Location = new Point(8, 20);
		label24.Name = "label24";
		label24.Size = new Size(32, 17);
		label24.TabIndex = 10;
		label24.Text = "阶数";
		groupBoxCustom4.BackColor = Color.FromArgb(25, 25, 28);
		groupBoxCustom4.Controls.Add(cmbTradeType);
		groupBoxCustom4.Controls.Add(label33);
		groupBoxCustom4.Controls.Add(txtMgYrlmax);
		groupBoxCustom4.Controls.Add(txtMgYrlmin);
		groupBoxCustom4.Controls.Add(label32);
		groupBoxCustom4.Controls.Add(groupBox6);
		groupBoxCustom4.Controls.Add(groupBox5);
		groupBoxCustom4.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBoxCustom4.ForeColor = Color.FromArgb(255, 165, 0);
		groupBoxCustom4.Location = new Point(14, 498);
		groupBoxCustom4.Name = "groupBoxCustom4";
		groupBoxCustom4.Size = new Size(688, 107);
		groupBoxCustom4.TabIndex = 15;
		groupBoxCustom4.TabStop = false;
		groupBoxCustom4.Text = "🧩 满怪";
		cmbTradeType.BackColor = Color.FromArgb(40, 40, 44);
		cmbTradeType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbTradeType.FlatStyle = FlatStyle.Flat;
		cmbTradeType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbTradeType.ForeColor = Color.White;
		cmbTradeType.FormattingEnabled = true;
		cmbTradeType.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbTradeType.Location = new Point(568, 63);
		cmbTradeType.Name = "cmbTradeType";
		cmbTradeType.Size = new Size(112, 25);
		cmbTradeType.TabIndex = 32;
		label33.AutoSize = true;
		label33.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label33.ForeColor = Color.White;
		label33.Location = new Point(488, 69);
		label33.Name = "label33";
		label33.Size = new Size(80, 17);
		label33.TabIndex = 31;
		label33.Text = "玉荣交易类型";
		txtMgYrlmax.BackColor = Color.FromArgb(40, 40, 44);
		txtMgYrlmax.BorderStyle = BorderStyle.FixedSingle;
		txtMgYrlmax.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMgYrlmax.ForeColor = Color.White;
		txtMgYrlmax.Location = new Point(627, 29);
		txtMgYrlmax.Name = "txtMgYrlmax";
		txtMgYrlmax.Size = new Size(53, 23);
		txtMgYrlmax.TabIndex = 30;
		txtMgYrlmax.Text = "30";
		txtMgYrlmax.TextAlign = HorizontalAlignment.Center;
		txtMgYrlmin.BackColor = Color.FromArgb(40, 40, 44);
		txtMgYrlmin.BorderStyle = BorderStyle.FixedSingle;
		txtMgYrlmin.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMgYrlmin.ForeColor = Color.White;
		txtMgYrlmin.Location = new Point(568, 29);
		txtMgYrlmin.Name = "txtMgYrlmin";
		txtMgYrlmin.Size = new Size(51, 23);
		txtMgYrlmin.TabIndex = 29;
		txtMgYrlmin.Text = "1";
		txtMgYrlmin.TextAlign = HorizontalAlignment.Center;
		label32.AutoSize = true;
		label32.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label32.ForeColor = Color.White;
		label32.Location = new Point(488, 33);
		label32.Name = "label32";
		label32.Size = new Size(68, 17);
		label32.TabIndex = 28;
		label32.Text = "选择玉荣力";
		groupBox6.BackColor = Color.FromArgb(25, 25, 28);
		groupBox6.Controls.Add(cmbTTradeType);
		groupBox6.Controls.Add(label28);
		groupBox6.Controls.Add(txtMg_T_max);
		groupBox6.Controls.Add(txtMg_T_min);
		groupBox6.Controls.Add(label31);
		groupBox6.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox6.ForeColor = Color.HotPink;
		groupBox6.Location = new Point(255, 18);
		groupBox6.Name = "groupBox6";
		groupBox6.Size = new Size(225, 79);
		groupBox6.TabIndex = 18;
		groupBox6.TabStop = false;
		groupBox6.Text = "组队";
		cmbTTradeType.BackColor = Color.FromArgb(40, 40, 44);
		cmbTTradeType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbTTradeType.FlatStyle = FlatStyle.Flat;
		cmbTTradeType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbTTradeType.ForeColor = Color.White;
		cmbTTradeType.FormattingEnabled = true;
		cmbTTradeType.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbTTradeType.Location = new Point(87, 45);
		cmbTTradeType.Name = "cmbTTradeType";
		cmbTTradeType.Size = new Size(120, 25);
		cmbTTradeType.TabIndex = 24;
		label28.AutoSize = true;
		label28.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label28.ForeColor = Color.White;
		label28.Location = new Point(16, 51);
		label28.Name = "label28";
		label28.Size = new Size(68, 17);
		label28.TabIndex = 21;
		label28.Text = "票交易类型";
		txtMg_T_max.BackColor = Color.FromArgb(40, 40, 44);
		txtMg_T_max.BorderStyle = BorderStyle.FixedSingle;
		txtMg_T_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMg_T_max.ForeColor = Color.White;
		txtMg_T_max.Location = new Point(149, 17);
		txtMg_T_max.Name = "txtMg_T_max";
		txtMg_T_max.Size = new Size(58, 23);
		txtMg_T_max.TabIndex = 15;
		txtMg_T_max.Text = "18";
		txtMg_T_max.TextAlign = HorizontalAlignment.Center;
		txtMg_T_min.BackColor = Color.FromArgb(40, 40, 44);
		txtMg_T_min.BorderStyle = BorderStyle.FixedSingle;
		txtMg_T_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMg_T_min.ForeColor = Color.White;
		txtMg_T_min.Location = new Point(87, 17);
		txtMg_T_min.Name = "txtMg_T_min";
		txtMg_T_min.Size = new Size(54, 23);
		txtMg_T_min.TabIndex = 11;
		txtMg_T_min.Text = "1";
		txtMg_T_min.TextAlign = HorizontalAlignment.Center;
		label31.AutoSize = true;
		label31.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label31.ForeColor = Color.White;
		label31.Location = new Point(16, 20);
		label31.Name = "label31";
		label31.Size = new Size(32, 17);
		label31.TabIndex = 10;
		label31.Text = "组队";
		groupBox5.BackColor = Color.FromArgb(25, 25, 28);
		groupBox5.Controls.Add(cmbOTradeType);
		groupBox5.Controls.Add(label29);
		groupBox5.Controls.Add(txtMg_O_max);
		groupBox5.Controls.Add(txtMg_O_min);
		groupBox5.Controls.Add(label30);
		groupBox5.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		groupBox5.ForeColor = Color.HotPink;
		groupBox5.Location = new Point(18, 18);
		groupBox5.Name = "groupBox5";
		groupBox5.Size = new Size(227, 79);
		groupBox5.TabIndex = 17;
		groupBox5.TabStop = false;
		groupBox5.Text = "单人";
		cmbOTradeType.BackColor = Color.FromArgb(40, 40, 44);
		cmbOTradeType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbOTradeType.FlatStyle = FlatStyle.Flat;
		cmbOTradeType.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		cmbOTradeType.ForeColor = Color.White;
		cmbOTradeType.FormattingEnabled = true;
		cmbOTradeType.Items.AddRange(new object[3] { "不可交易", "可交易", "全部" });
		cmbOTradeType.Location = new Point(85, 45);
		cmbOTradeType.Name = "cmbOTradeType";
		cmbOTradeType.Size = new Size(122, 25);
		cmbOTradeType.TabIndex = 24;
		label29.AutoSize = true;
		label29.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label29.ForeColor = Color.White;
		label29.Location = new Point(16, 51);
		label29.Name = "label29";
		label29.Size = new Size(68, 17);
		label29.TabIndex = 21;
		label29.Text = "票交易类型";
		txtMg_O_max.BackColor = Color.FromArgb(40, 40, 44);
		txtMg_O_max.BorderStyle = BorderStyle.FixedSingle;
		txtMg_O_max.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMg_O_max.ForeColor = Color.White;
		txtMg_O_max.Location = new Point(149, 17);
		txtMg_O_max.Name = "txtMg_O_max";
		txtMg_O_max.Size = new Size(58, 23);
		txtMg_O_max.TabIndex = 15;
		txtMg_O_max.Text = "18";
		txtMg_O_max.TextAlign = HorizontalAlignment.Center;
		txtMg_O_min.BackColor = Color.FromArgb(40, 40, 44);
		txtMg_O_min.BorderStyle = BorderStyle.FixedSingle;
		txtMg_O_min.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		txtMg_O_min.ForeColor = Color.White;
		txtMg_O_min.Location = new Point(85, 17);
		txtMg_O_min.Name = "txtMg_O_min";
		txtMg_O_min.Size = new Size(54, 23);
		txtMg_O_min.TabIndex = 11;
		txtMg_O_min.Text = "1";
		txtMg_O_min.TextAlign = HorizontalAlignment.Center;
		label30.AutoSize = true;
		label30.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		label30.ForeColor = Color.White;
		label30.Location = new Point(16, 20);
		label30.Name = "label30";
		label30.Size = new Size(32, 17);
		label30.TabIndex = 10;
		label30.Text = "单人";
		btnWashTicket.BackColor = Color.FromArgb(0, 122, 255);
		btnWashTicket.FlatAppearance.BorderSize = 0;
		btnWashTicket.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 86, 179);
		btnWashTicket.FlatAppearance.MouseOverBackColor = Color.FromArgb(23, 135, 255);
		btnWashTicket.FlatStyle = FlatStyle.Flat;
		btnWashTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnWashTicket.ForeColor = Color.White;
		btnWashTicket.Location = new Point(571, 8);
		btnWashTicket.Name = "btnWashTicket";
		btnWashTicket.Size = new Size(75, 30);
		btnWashTicket.TabIndex = 39;
		btnWashTicket.Text = "洗票";
		btnWashTicket.UseVisualStyleBackColor = false;
		btnWashTicket.Click += btnWashTicket_Click;
		btnDecompose.BackColor = Color.FromArgb(108, 117, 125);
		btnDecompose.FlatAppearance.BorderSize = 0;
		btnDecompose.FlatAppearance.MouseDownBackColor = Color.FromArgb(82, 88, 93);
		btnDecompose.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 138, 145);
		btnDecompose.FlatStyle = FlatStyle.Flat;
		btnDecompose.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnDecompose.ForeColor = Color.White;
		btnDecompose.Location = new Point(828, 8);
		btnDecompose.Name = "btnDecompose";
		btnDecompose.Size = new Size(75, 30);
		btnDecompose.TabIndex = 43;
		btnDecompose.Text = "分解";
		btnDecompose.UseVisualStyleBackColor = false;
		btnDecompose.Click += btnDecompose_Click;
		btnTicket.BackColor = Color.FromArgb(255, 193, 7);
		btnTicket.FlatAppearance.BorderSize = 0;
		btnTicket.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 160, 6);
		btnTicket.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 206, 58);
		btnTicket.FlatStyle = FlatStyle.Flat;
		btnTicket.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnTicket.ForeColor = Color.White;
		btnTicket.Location = new Point(743, 8);
		btnTicket.Name = "btnTicket";
		btnTicket.Size = new Size(75, 30);
		btnTicket.TabIndex = 42;
		btnTicket.Text = "上票";
		btnTicket.UseVisualStyleBackColor = false;
		btnTicket.Click += btnTicket_Click;
		btnFullMonster.BackColor = Color.FromArgb(40, 167, 69);
		btnFullMonster.FlatAppearance.BorderSize = 0;
		btnFullMonster.FlatAppearance.MouseDownBackColor = Color.FromArgb(33, 136, 56);
		btnFullMonster.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 183, 85);
		btnFullMonster.FlatStyle = FlatStyle.Flat;
		btnFullMonster.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnFullMonster.ForeColor = Color.White;
		btnFullMonster.Location = new Point(658, 8);
		btnFullMonster.Name = "btnFullMonster";
		btnFullMonster.Size = new Size(75, 30);
		btnFullMonster.TabIndex = 40;
		btnFullMonster.Text = "满怪";
		btnFullMonster.UseVisualStyleBackColor = false;
		btnFullMonster.Click += btnFullMonster_Click;
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.FromArgb(32, 32, 36);
		base.ClientSize = new Size(1418, 796);
		base.Controls.Add(panelMain);
		base.Controls.Add(panelHeader);
		base.FormBorderStyle = FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "SettingForm";
		base.StartPosition = FormStartPosition.CenterScreen;
		base.Load += SkillForm_Load;
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		panelMain.ResumeLayout(performLayout: false);
		panelMain.PerformLayout();
		panelGameSettings.ResumeLayout(performLayout: false);
		panelGameSettings.PerformLayout();
		panelProgramSettings.ResumeLayout(performLayout: false);
		panelProgramSettings.PerformLayout();
		((ISupportInitialize)trackOpacity).EndInit();
		panelWhiteMapSettings.ResumeLayout(performLayout: false);
		panelWhiteMapSettings.PerformLayout();
		panelSpecialSettings.ResumeLayout(performLayout: false);
		panelSpecialSettings.PerformLayout();
		groupBoxCustom5.ResumeLayout(performLayout: false);
		groupBoxCustom5.PerformLayout();
		groupBoxMail.ResumeLayout(performLayout: false);
		groupBoxMail.PerformLayout();
		groupBox7.ResumeLayout(performLayout: false);
		groupBox7.PerformLayout();
		groupBoxCustom1.ResumeLayout(performLayout: false);
		groupBoxCustom1.PerformLayout();
		groupBox2.ResumeLayout(performLayout: false);
		groupBox2.PerformLayout();
		groupBox1.ResumeLayout(performLayout: false);
		groupBox1.PerformLayout();
		groupBoxCustom2.ResumeLayout(performLayout: false);
		groupBoxCustom2.PerformLayout();
		grpAffixFilter.ResumeLayout(performLayout: false);
		grpAffixFilter.PerformLayout();
		groupBoxCustom3.ResumeLayout(performLayout: false);
		groupBoxCustom3.PerformLayout();
		groupBox4.ResumeLayout(performLayout: false);
		groupBox4.PerformLayout();
		groupBox3.ResumeLayout(performLayout: false);
		groupBox3.PerformLayout();
		groupBoxCustom4.ResumeLayout(performLayout: false);
		groupBoxCustom4.PerformLayout();
		groupBox6.ResumeLayout(performLayout: false);
		groupBox6.PerformLayout();
		groupBox5.ResumeLayout(performLayout: false);
		groupBox5.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
