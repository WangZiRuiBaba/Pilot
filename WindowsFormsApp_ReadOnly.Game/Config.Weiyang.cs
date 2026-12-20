namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 未央门票、分解、洗票、满怪和上架。
/// </summary>
internal partial class Config
{
	#region 未央相关配置

	/// <summary>
	/// 是否穿戴熔融
	/// </summary>
	public static bool g_WearYurong = false;

	/// <summary>
	/// 是否用魔方换票
	/// </summary>
	public static bool g_ExchangeCubeForTicket = false;

	/// <summary>
	/// 是否用精髓换票
	/// </summary>
	public static bool g_ExchangeEssenceForTicket = false;

	/// <summary>
	/// 是否用灵魂换票
	/// </summary>
	public static bool g_ExchangeSoulForTicket = false;

	/// <summary>
	/// 优先邮件是否启用
	/// </summary>
	public static bool g_PriorityMailEnabled = false;

	/// <summary>
	/// 邮件获取门票是否启用
	/// </summary>
	public static bool g_MailGetTicket = false;

	/// <summary>
	/// 保留碎片数量
	/// </summary>
	public static int g_ReservedFragments = 40;

	/// <summary>
	/// 优先级（1=单刷, 2=组队等）
	/// </summary>
	public static int g_Priority = 1;

	/// <summary>
	/// 特殊类型
	/// </summary>
	public static int g_SpecialType = 1;

	/// <summary>
	/// 单刷门票最小值
	/// </summary>
	public static int g_SoloTicketMin = 1;

	/// <summary>
	/// 单刷门票最大值
	/// </summary>
	public static int g_SoloTicketMax = 18;

	/// <summary>
	/// 单刷交易最小值
	/// </summary>
	public static int g_SoloTradeMin = 1;

	/// <summary>
	/// 单刷交易最大值
	/// </summary>
	public static int g_SoloTradeMax = 18;

	/// <summary>
	/// 单刷试炼最小值
	/// </summary>
	public static int g_SoloTrialMin = 1;

	/// <summary>
	/// 单刷试炼最大值
	/// </summary>
	public static int g_SoloTrialMax = 18;

	/// <summary>
	/// 单刷全图后阶段
	/// </summary>
	public static int g_SoloFullMapAfterStage = 1;

	/// <summary>
	/// 单刷入场门票后阶段
	/// </summary>
	public static int g_SoloEntryTicketAfterStage = 8;

	/// <summary>
	/// 单刷入场选择
	/// </summary>
	public static int g_SoloEntrySelection = 0;

	/// <summary>
	/// 单刷掉落率选择
	/// </summary>
	public static int g_SoloDropRateSelection = 0;

	/// <summary>
	/// 单刷破碎门票是否启用
	/// </summary>
	public static bool g_SoloBrokenTicketEnabled = false;

	/// <summary>
	/// 组队门票最小值
	/// </summary>
	public static int g_TeamTicketMin = 1;

	/// <summary>
	/// 组队门票最大值
	/// </summary>
	public static int g_TeamTicketMax = 18;

	/// <summary>
	/// 组队交易最小值
	/// </summary>
	public static int g_TeamTradeMin = 1;

	/// <summary>
	/// 组队交易最大值
	/// </summary>
	public static int g_TeamTradeMax = 18;

	/// <summary>
	/// 组队试炼最小值
	/// </summary>
	public static int g_TeamTrialMin = 1;

	/// <summary>
	/// 组队试炼最大值
	/// </summary>
	public static int g_TeamTrialMax = 18;

	/// <summary>
	/// 组队全图后阶段
	/// </summary>
	public static int g_TeamFullMapAfterStage = 1;

	#endregion

	#region 分解配置

	/// <summary>
	/// 分解百分比
	/// </summary>
	public static int g_DecomposePercentage = 80;

	/// <summary>
	/// 分解最小值
	/// </summary>
	public static int g_DecomposeMin = 0;

	/// <summary>
	/// 分解最大值
	/// </summary>
	public static int g_DecomposeMax = 0;

	/// <summary>
	/// 分解精髓交易类型
	/// </summary>
	public static int g_DecomposeEssenceTradeType = 0;

	/// <summary>
	/// 分解玉石交易类型
	/// </summary>
	public static int g_DecomposeJadeTradeType = 0;

	/// <summary>
	/// 分解玉石等级
	/// </summary>
	public static int g_DecomposeJadeGrade = 0;

	/// <summary>
	/// 玉石入场过滤是否启用
	/// </summary>
	public static bool g_JadeEntryFilterEnabled = false;

	#endregion

	#region 洗票配置

	/// <summary>
	/// 洗票功能是否启用
	/// </summary>
	public static bool g_WashTicketEnabled = false;

	/// <summary>
	/// 单刷洗票最小值
	/// </summary>
	public static int g_WashSoloMin = 9;

	/// <summary>
	/// 单刷洗票最大值
	/// </summary>
	public static int g_WashSoloMax = 11;

	/// <summary>
	/// 单刷洗票入场选择
	/// </summary>
	public static int g_WashSoloEntrySelection = 0;

	/// <summary>
	/// 单刷洗票多入场
	/// </summary>
	public static int g_WashSoloMultiEntry = 0;

	/// <summary>
	/// 组队洗票最小值
	/// </summary>
	public static int g_WashTeamMin = 9;

	/// <summary>
	/// 组队洗票最大值
	/// </summary>
	public static int g_WashTeamMax = 11;

	/// <summary>
	/// 组队洗票入场选择
	/// </summary>
	public static int g_WashTeamEntrySelection = 0;

	/// <summary>
	/// 组队洗票多入场
	/// </summary>
	public static int g_WashTeamMultiEntry = 0;

	/// <summary>
	/// 洗票玉石交易类型
	/// </summary>
	public static int g_WashJadeTradeType = 0;

	/// <summary>
	/// 洗票玉石等级
	/// </summary>
	public static int g_WashJadeGrade = 0;

	/// <summary>
	/// 单张门票洗票最大值
	/// </summary>
	public static int g_SingleTicketWashMax = 10;

	/// <summary>
	/// 不洗交易门票
	/// </summary>
	public static bool g_NoWashTradeTicket = false;

	#endregion

	#region 全怪配置

	/// <summary>
	/// 全怪功能是否启用
	/// </summary>
	public static bool g_FullMonsterEnabled = false;

	/// <summary>
	/// 单刷门票类型
	/// </summary>
	public static int g_SoloTicketType = 0;

	/// <summary>
	/// 单刷全怪最小值
	/// </summary>
	public static int g_SoloFullMonsterMin = 9;

	/// <summary>
	/// 单刷全怪最大值
	/// </summary>
	public static int g_SoloFullMonsterMax = 11;

	/// <summary>
	/// 组队门票类型
	/// </summary>
	public static int g_TeamTicketType = 0;

	/// <summary>
	/// 组队全怪最小值
	/// </summary>
	public static int g_TeamFullMonsterMin = 9;

	/// <summary>
	/// 组队全怪最大值
	/// </summary>
	public static int g_TeamFullMonsterMax = 11;

	/// <summary>
	/// 全怪精髓最小值
	/// </summary>
	public static int g_FullMonsterEssenceMin = 1;

	/// <summary>
	/// 全怪精髓最大值
	/// </summary>
	public static int g_FullMonsterEssenceMax = 30;

	/// <summary>
	/// 全怪精髓交易类型
	/// </summary>
	public static int g_FullMonsterEssenceTradeType = 0;

	#endregion

	#region 上架配置

	/// <summary>
	/// 上架功能是否启用
	/// </summary>
	public static bool g_ListEnabled = false;

	/// <summary>
	/// 是否使用默认价格
	/// </summary>
	public static bool g_DefaultPrice = true;

	/// <summary>
	/// 价格高低选择（0=低到高, 1=高到低）
	/// </summary>
	public static int g_PriceHighLow = 0;

	/// <summary>
	/// 价格阈值
	/// </summary>
	public static int g_PriceThreshold = 0;

	/// <summary>
	/// 不上架入场门票
	/// </summary>
	public static bool g_NoListEntryTicket = false;

	/// <summary>
	/// 不上架全怪门票
	/// </summary>
	public static bool g_NoListFullMonsterTicket = false;

	/// <summary>
	/// 单刷上架是否启用
	/// </summary>
	public static bool g_SoloListingEnabled2 = false;

	/// <summary>
	/// 单刷上架最小值
	/// </summary>
	public static int g_SoloListingMin = 8;

	/// <summary>
	/// 单刷上架最大值
	/// </summary>
	public static int g_SoloListingMax = 12;

	/// <summary>
	/// 组队上架是否启用
	/// </summary>
	public static bool g_TeamListingEnabled2 = false;

	/// <summary>
	/// 组队上架最小值
	/// </summary>
	public static int g_TeamListingMin = 8;

	/// <summary>
	/// 组队上架最大值
	/// </summary>
	public static int g_TeamListingMax = 12;

	#endregion
}
