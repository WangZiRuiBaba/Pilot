namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 圆桌开关和 6.16 新增配置。
/// </summary>
internal partial class Config
{
	#region 其他配置

	/// <summary>
	/// 队伍成员数量
	/// </summary>
	public static int g_TeamMemberCount = 1;

	/// <summary>
	/// 圆桌功能是否启用
	/// </summary>
	public static bool g_RoundTableEnabled = false;

	/// <summary>
	/// 是否是队长
	/// </summary>
	public static bool g_IsCaptain = false;

	#endregion

	#region WeChat6.16 新增配置项（95 项）

	// 来源：WeChat6.16 配置类混淆字段 _61A1CF3C，经 ReadValue/WriteValue 调用点
	// 反推出配置键（SettingsForm 里的控件名），再按配置键与 Pilot 现有字段 join，
	// 下表是 Pilot 缺少的 95 个配置键。字段名 = 配置键去控件前缀后的 PascalCase。

	/// <summary>
	/// 配置键 <c>PacketAutoRunHotkeySleep</c>；6.16 混淆字段 <c>_9EA3B887</c>，默认值 <c>1000</c>。
	/// </summary>
	public static int g_PacketAutoRunHotkeySleep = 1000;

	/// <summary>
	/// 配置键 <c>PacketAutoRunPreDelay</c>；6.16 混淆字段 <c>B315BFA4</c>，默认值 <c>500</c>。
	/// </summary>
	public static int g_PacketAutoRunPreDelay = 500;

	/// <summary>
	/// 配置键 <c>RtBindMax</c>；6.16 混淆字段 <c>_6D32132E</c>，默认值 <c>5</c>。
	/// </summary>
	public static int g_RoundTableBindMax = 5;

	/// <summary>
	/// 配置键 <c>RtBindMin</c>；6.16 混淆字段 <c>E32FEE14</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_RoundTableBindMin = 1;

	/// <summary>
	/// 配置键 <c>RtDecompose</c>；6.16 混淆字段 <c>_278312BF</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_RoundTableDecompose = false;

	/// <summary>
	/// 配置键 <c>RtDecomposeCount</c>；6.16 混淆字段 <c>CB8741AD</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_RoundTableDecomposeCount = 0;

	/// <summary>
	/// 配置键 <c>RtFullMonster</c>；6.16 混淆字段 <c>_96B36328</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_RoundTableFullMonster = false;

	/// <summary>
	/// 配置键 <c>RtInviteCode</c>；6.16 混淆字段 <c>DD2DF73C</c>，默认值 <c>string.Empty</c>。
	/// </summary>
	public static string g_RoundTableInviteCode = string.Empty;

	/// <summary>
	/// 配置键 <c>RtOnlyFullMonster</c>；6.16 混淆字段 <c>_96113F24</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_RoundTableOnlyFullMonster = false;

	/// <summary>
	/// 配置键 <c>RtPlayModeIndex</c>；6.16 混淆字段 <c>F915A52B</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_RoundTablePlayModeIndex = 0;

	/// <summary>
	/// 配置键 <c>RtServerIndex</c>；6.16 混淆字段 <c>_5226D028</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_RoundTableServerIndex = 0;

	/// <summary>
	/// 配置键 <c>RtTeamCount</c>；6.16 混淆字段 <c>D093D913</c>，默认值 <c>4</c>。
	/// </summary>
	public static int g_RoundTableTeamCount = 4;

	/// <summary>
	/// 配置键 <c>RtTeamModeIndex</c>；6.16 混淆字段 <c>_4213B196</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_RoundTableTeamModeIndex = 0;

	/// <summary>
	/// 配置键 <c>RtTradeMax</c>；6.16 混淆字段 <c>EA3BA204</c>，默认值 <c>5</c>。
	/// </summary>
	public static int g_RoundTableTradeMax = 5;

	/// <summary>
	/// 配置键 <c>RtTradeMin</c>；6.16 混淆字段 <c>_87B557A5</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_RoundTableTradeMin = 1;

	/// <summary>
	/// 配置键 <c>RtTrialMax</c>；6.16 混淆字段 <c>D11D2FAE</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_RoundTableTrialMax = 1;

	/// <summary>
	/// 配置键 <c>RtTrialMin</c>；6.16 混淆字段 <c>AFA78600</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_RoundTableTrialMin = 1;

	/// <summary>
	/// 配置键 <c>RtYurongMax</c>；6.16 混淆字段 <c>B4B6DBB6</c>，默认值 <c>50</c>。
	/// </summary>
	public static int g_RoundTableYurongMax = 50;

	/// <summary>
	/// 配置键 <c>RtYurongMin</c>；6.16 混淆字段 <c>_92305892</c>，默认值 <c>20</c>。
	/// </summary>
	public static int g_RoundTableYurongMin = 20;

	/// <summary>
	/// 配置键 <c>chkDontSellBeastTicket</c>；6.16 混淆字段 <c>C53E168F</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_DontSellBeastTicket = false;

	/// <summary>
	/// 配置键 <c>chkDreamDress</c>；6.16 混淆字段 <c>_1496B035</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_DreamDress = false;

	/// <summary>
	/// 配置键 <c>chkGoldCoinVault</c>；6.16 混淆字段 <c>_7AB59100</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_GoldCoinVault = false;

	/// <summary>
	/// 配置键 <c>chkLife</c>；6.16 混淆字段 <c>_611FE32C</c>，默认值 <c>true</c>。
	/// </summary>
	public static bool g_Life = true;

	/// <summary>
	/// 配置键 <c>chkMailBeforeChangeRole</c>；6.16 混淆字段 <c>D21EAE9B</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MailBeforeChangeRole = false;

	/// <summary>
	/// 配置键 <c>chkMailFullMonster</c>；6.16 混淆字段 <c>DF80D327</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MailFullMonster = false;

	/// <summary>
	/// 配置键 <c>chkMailSolo</c>；6.16 混淆字段 <c>_999D5C94</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MailSolo = false;

	/// <summary>
	/// 配置键 <c>chkMailTeam</c>；6.16 混淆字段 <c>_5F083822</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MailTeam = false;

	/// <summary>
	/// 配置键 <c>chkMailTrial</c>；6.16 混淆字段 <c>B93F2F2F</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MailTrial = false;

	/// <summary>
	/// 配置键 <c>chkMerge</c>；6.16 混淆字段 <c>_7798E90C</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_Merge = false;

	/// <summary>
	/// 配置键 <c>chkMergeCt</c>；6.16 混淆字段 <c>_1C9D4293</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MergeCt = false;

	/// <summary>
	/// 配置键 <c>chkMergeMg</c>；6.16 混淆字段 <c>_193C7C2F</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MergeMg = false;

	/// <summary>
	/// 配置键 <c>chkMergeXs</c>；6.16 混淆字段 <c>_82998433</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_MergeXs = false;

	/// <summary>
	/// 配置键 <c>chkPacketAutoRun</c>；6.16 混淆字段 <c>_9E2843BA</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_PacketAutoRun = false;

	/// <summary>
	/// 封包顺图的全局热键（不支持组合键，存 Keys 键码）。
	/// 配置键 <c>PacketAutoRunHotkey</c>；6.16 混淆字段 <c>_71BF6F8A</c>，默认值 <c>Keys.None</c>。
	/// </summary>
	public static System.Windows.Forms.Keys g_PacketAutoRunHotkey = System.Windows.Forms.Keys.None;

	/// <summary>
	/// 配置键 <c>chkQianHai</c>；6.16 混淆字段 <c>B8169209</c>，默认值 <c>true</c>。
	/// </summary>
	public static bool g_QianHai = true;

	/// <summary>
	/// 配置键 <c>chkRadiance</c>；6.16 混淆字段 <c>_8AA06104</c>，默认值 <c>true</c>。
	/// </summary>
	public static bool g_Radiance = true;

	/// <summary>
	/// 配置键 <c>chkSmartWhiteMapWeiyang</c>；6.16 混淆字段 <c>_0A81FE1D</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_SmartWhiteMapWeiyang = false;

	/// <summary>
	/// 配置键 <c>chkSp_DB</c>；6.16 混淆字段 <c>_118DAF96</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_SpDB = false;

	/// <summary>
	/// 配置键 <c>chkSp_DK</c>；6.16 混淆字段 <c>AD2DA52D</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_SpDK = false;

	/// <summary>
	/// 配置键 <c>chkSpeed</c>；6.16 混淆字段 <c>_993C1A19</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_Speed = false;

	/// <summary>
	/// 配置键 <c>chkSpeedTown</c>；6.16 混淆字段 <c>BD2B3F9B</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_SpeedTown = false;

	/// <summary>
	/// 配置键 <c>chkWhiteMapWeiyang</c>；6.16 混淆字段 <c>AF212709</c>，默认值 <c>false</c>。
	/// </summary>
	public static bool g_WhiteMapWeiyang = false;

	/// <summary>
	/// 配置键 <c>cmbDreamDressSet</c>；6.16 混淆字段 <c>_1EB408A1</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_DreamDressSet = 0;

	/// <summary>
	/// 配置键 <c>cmbMailSoloType</c>；6.16 混淆字段 <c>_5A9BB703</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MailSoloType = 0;

	/// <summary>
	/// 配置键 <c>cmbMailTeamType</c>；6.16 混淆字段 <c>CF995E93</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MailTeamType = 0;

	/// <summary>
	/// 配置键 <c>cmbMailTrialType</c>；6.16 混淆字段 <c>_04004A80</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MailTrialType = 0;

	/// <summary>
	/// 配置键 <c>cmbPriceIndex</c>；6.16 混淆字段 <c>_90BDED04</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_PriceIndex = 0;

	/// <summary>
	/// 配置键 <c>cmbTicketType</c>；6.16 混淆字段 <c>_4CB3730C</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_TicketType = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo1BXYGrade</c>；6.16 混淆字段 <c>D8345DA5</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo1BXYGrade = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo1BXYTradeTyp</c>；6.16 混淆字段 <c>_8CAA86B1</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo1BXYTradeTyp = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo1Entry</c>；6.16 混淆字段 <c>_73BFB236</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo1Entry = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo1Probability</c>；6.16 混淆字段 <c>_78224E08</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo1Probability = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo2BXYGrade</c>；6.16 混淆字段 <c>A000C239</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo2BXYGrade = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo2BXYTradeTyp</c>；6.16 混淆字段 <c>A22C0607</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo2BXYTradeTyp = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo2Entry</c>；6.16 混淆字段 <c>_2E38AAAB</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo2Entry = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Solo2Probability</c>；6.16 混淆字段 <c>_39A59099</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpSolo2Probability = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team1BXYGrade</c>；6.16 混淆字段 <c>A7BD0208</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam1BXYGrade = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team1BXYTradeTyp</c>；6.16 混淆字段 <c>_8F1FDD2E</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam1BXYTradeTyp = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team1Entry</c>；6.16 混淆字段 <c>_7E96638E</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam1Entry = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team1Monster</c>；6.16 混淆字段 <c>A8ACF505</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam1Monster = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team1Probability</c>；6.16 混淆字段 <c>_53808E8A</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam1Probability = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team2BXYGrade</c>；6.16 混淆字段 <c>DA88798D</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam2BXYGrade = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team2BXYTradeTyp</c>；6.16 混淆字段 <c>D4A9C381</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam2BXYTradeTyp = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team2Entry</c>；6.16 混淆字段 <c>_291B99A8</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam2Entry = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team2Monster</c>；6.16 混淆字段 <c>_22803C96</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam2Monster = 0;

	/// <summary>
	/// 配置键 <c>cmbXp_Team2Probability</c>；6.16 混淆字段 <c>_05B0D916</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_XpTeam2Probability = 0;

	/// <summary>
	/// 配置键 <c>txtBanknoteFragment</c>；6.16 混淆字段 <c>_5482BBA1</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_BanknoteFragment = 0;

	/// <summary>
	/// 配置键 <c>txtFusionDelay</c>；6.16 混淆字段 <c>_02303624</c>，默认值 <c>1000</c>。
	/// </summary>
	public static int g_FusionDelay = 1000;

	/// <summary>
	/// 配置键 <c>txtListedTime</c>；6.16 混淆字段 <c>F58C40A2</c>，默认值 <c>60</c>。
	/// </summary>
	public static int g_ListedTime = 60;

	/// <summary>
	/// 配置键 <c>txtMailSoloMax</c>；6.16 混淆字段 <c>_5A06BC95</c>，默认值 <c>18</c>。
	/// </summary>
	public static int g_MailSoloMax = 18;

	/// <summary>
	/// 配置键 <c>txtMailSoloMin</c>；6.16 混淆字段 <c>F0A97938</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_MailSoloMin = 1;

	/// <summary>
	/// 配置键 <c>txtMailStartCount</c>；6.16 混淆字段 <c>_50A1241D</c>，默认值 <c>10</c>。
	/// </summary>
	public static int g_MailStartCount = 10;

	/// <summary>
	/// 配置键 <c>txtMailTeamMax</c>；6.16 混淆字段 <c>AB36D033</c>，默认值 <c>18</c>。
	/// </summary>
	public static int g_MailTeamMax = 18;

	/// <summary>
	/// 配置键 <c>txtMailTeamMin</c>；6.16 混淆字段 <c>C5256224</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_MailTeamMin = 1;

	/// <summary>
	/// 配置键 <c>txtMailTrialMax</c>；6.16 混淆字段 <c>BC06D7AC</c>，默认值 <c>18</c>。
	/// </summary>
	public static int g_MailTrialMax = 18;

	/// <summary>
	/// 配置键 <c>txtMailTrialMin</c>；6.16 混淆字段 <c>_47872900</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_MailTrialMin = 1;

	/// <summary>
	/// 配置键 <c>txtMergeSoloMax</c>；6.16 混淆字段 <c>A69CD72A</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MergeSoloMax = 0;

	/// <summary>
	/// 配置键 <c>txtMergeSoloMin</c>；6.16 混淆字段 <c>_9F96273A</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MergeSoloMin = 0;

	/// <summary>
	/// 配置键 <c>txtMergeTeamMax</c>；6.16 混淆字段 <c>_5514FDAC</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MergeTeamMax = 0;

	/// <summary>
	/// 配置键 <c>txtMergeTeamMin</c>；6.16 混淆字段 <c>A099D080</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_MergeTeamMin = 0;

	/// <summary>
	/// 配置键 <c>txtReservedHP</c>；6.16 混淆字段 <c>_03817E2B</c>，默认值 <c>0</c>。
	/// </summary>
	public static int g_ReservedHP = 0;

	/// <summary>
	/// 配置键 <c>txtSp_T_DB</c>；6.16 混淆字段 <c>_0E274D8C</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_SpTDB = 1;

	/// <summary>
	/// 配置键 <c>txtSp_T_DK</c>；6.16 混淆字段 <c>_1522289E</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_SpTDK = 1;

	/// <summary>
	/// 配置键 <c>txtSpeed</c>；6.16 混淆字段 <c>_962913B7</c>，默认值 <c>1</c>。
	/// </summary>
	public static int g_SpeedMultiplier = 1;

	/// <summary>
	/// 配置键 <c>txtSwitchMax</c>；6.16 混淆字段 <c>_3C9BD094</c>，默认值 <c>70000</c>。
	/// </summary>
	public static int g_SwitchMax = 70000;

	/// <summary>
	/// 配置键 <c>txtSwitchMin</c>；6.16 混淆字段 <c>B522183B</c>，默认值 <c>32451</c>。
	/// </summary>
	public static int g_SwitchMin = 32451;

	/// <summary>
	/// 配置键 <c>txtWeiyangReputationMax</c>；6.16 混淆字段 <c>_7930C08A</c>，默认值 <c>70000</c>。
	/// </summary>
	public static int g_WeiyangReputationMax = 70000;

	/// <summary>
	/// 配置键 <c>txtWeiyangReputationMin</c>；6.16 混淆字段 <c>_17027697</c>，默认值 <c>32451</c>。
	/// </summary>
	public static int g_WeiyangReputationMin = 32451;

	/// <summary>
	/// 配置键 <c>txtXp_Solo1_max</c>；6.16 混淆字段 <c>_85100413</c>，默认值 <c>11</c>。
	/// </summary>
	public static int g_XpSolo1Max = 11;

	/// <summary>
	/// 配置键 <c>txtXp_Solo1_min</c>；6.16 混淆字段 <c>_5914011E</c>，默认值 <c>9</c>。
	/// </summary>
	public static int g_XpSolo1Min = 9;

	/// <summary>
	/// 配置键 <c>txtXp_Solo2_max</c>；6.16 混淆字段 <c>C72BAAAE</c>，默认值 <c>11</c>。
	/// </summary>
	public static int g_XpSolo2Max = 11;

	/// <summary>
	/// 配置键 <c>txtXp_Solo2_min</c>；6.16 混淆字段 <c>DF3ED939</c>，默认值 <c>9</c>。
	/// </summary>
	public static int g_XpSolo2Min = 9;

	/// <summary>
	/// 配置键 <c>txtXp_Team1_max</c>；6.16 混淆字段 <c>B13A5A33</c>，默认值 <c>11</c>。
	/// </summary>
	public static int g_XpTeam1Max = 11;

	/// <summary>
	/// 配置键 <c>txtXp_Team1_min</c>；6.16 混淆字段 <c>BE2A0290</c>，默认值 <c>9</c>。
	/// </summary>
	public static int g_XpTeam1Min = 9;

	/// <summary>
	/// 配置键 <c>txtXp_Team2_max</c>；6.16 混淆字段 <c>_06AF841D</c>，默认值 <c>11</c>。
	/// </summary>
	public static int g_XpTeam2Max = 11;

	/// <summary>
	/// 配置键 <c>txtXp_Team2_min</c>；6.16 混淆字段 <c>_33B8B51E</c>，默认值 <c>9</c>。
	/// </summary>
	public static int g_XpTeam2Min = 9;

	#endregion
}
