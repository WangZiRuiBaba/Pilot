namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 疲劳、名望、选图和周本门槛。
/// </summary>
internal partial class Config
{
	#region 基础配置

	/// <summary>
	/// 疲劳值限制（0=不限制）
	/// </summary>
	public static int g_Fatigue = 0;

	/// <summary>
	/// 角色数量限制
	/// </summary>
	public static int g_CharacterCount = 99;

	/// <summary>
	/// 物品过滤是否启用
	/// </summary>
	public static bool g_ItemFilterEnabled = true;

	/// <summary>
	/// 材料存储是否启用
	/// </summary>
	public static bool g_MaterialStorageEnabled = true;

	/// <summary>
	/// 死亡复活是否启用
	/// </summary>
	public static bool g_DeathReviveEnabled = true;

	/// <summary>
	/// 技能清理是否启用
	/// </summary>
	public static bool g_SkillClearEnabled = true;

	/// <summary>
	/// 刷新时间（秒）
	/// </summary>
	public static int g_RefreshTime = 0;

	/// <summary>6.16 DE3F0B07：单局副本最大时长（秒），超时回城。</summary>
	public static int g_DungeonTimeoutSec = 60;

	/// <summary>
	/// 血量百分比阈值
	/// </summary>
	public static int g_HealthPercent = 50;

	/// <summary>
	/// 战斗顺序按样本对齐：样本 B8B9B680 的「转身 / Alt 觉醒」都包在到位分支里，
	/// Pilot 原来无条件执行。true = 只在到位后才转身/亮 Alt（与样本一致）；
	/// false = 保持历史行为。默认 false，避免改变已验证的搬砖手感。
	/// </summary>
	public static bool g_FightAlignWithSample = false;

	/// <summary>
	/// 材料收集数组（要收集的材料名称列表）
	/// </summary>
	public static string[] g_MaterialCollectionArray = new string[0];

	/// <summary>
	/// 其他功能是否启用
	/// </summary>
	public static bool g_OtherEnabled = true;

	/// <summary>
	/// 购物车数组（要购买的物品列表）
	/// </summary>
	public static string[] g_ShoppingCartArray = new string[0];

	/// <summary>
	/// 是否领取奖励
	/// </summary>
	public static bool g_ClaimReward = true;

	/// <summary>
	/// 是否开启一阶深渊
	/// </summary>
	public static bool g_FirstTierAbyss = true;

	/// <summary>
	/// 选择的副本等级
	/// </summary>
	public static int g_ChosenDungeonLevel = 0;

	/// <summary>
	/// 战利品处理模式（0=默认, 1=分解, 2=出售等）
	/// </summary>
	public static int g_LootProcessingMode = 0;

	/// <summary>
	/// 背包金币阈值
	/// </summary>
	public static int g_InventoryGold = 1000000;

	#endregion

	#region 名望配置

	/// <summary>
	/// 名望范围是否启用
	/// </summary>
	public static bool g_ReputationRangeEnabled = true;

	/// <summary>
	/// 名望最小值
	/// </summary>
	public static int g_ReputationMin = 17000;

	/// <summary>
	/// 名望最大值
	/// </summary>
	public static int g_ReputationMax = 41000;

	/// <summary>6.16 <c>_571F6AAE</c>：每日畅玩副本（100005065）。配置键 chkOneday。</summary>
	public static bool g_OnedayDungeon = false;

	/// <summary>6.16 <c>_493D0E1A</c>：每日副本能进的名望下限。配置键 txtOneday1。</summary>
	public static int g_OnedayFarmMin = 17000;

	/// <summary>6.16 <c>_9712ED92</c>：每日副本能进的名望上限。配置键 txtOneday2。</summary>
	public static int g_OnedayFarmMax = 41000;

	#endregion

	#region 地图配置

	/// <summary>
	/// 地图1选择（选择的地图索引）
	/// </summary>
	public static int g_Map1Selection = 0;

	/// <summary>
	/// 地图1值（地图代码或ID）
	/// </summary>
	public static int g_Map1Value = 0;

	/// <summary>
	/// 地图2选择
	/// </summary>
	public static int g_Map2Selection = 0;

	/// <summary>
	/// 地图2值
	/// </summary>
	public static int g_Map2Value = 0;

	/// <summary>
	/// 地图3选择
	/// </summary>
	public static int g_Map3Selection = 0;

	/// <summary>
	/// 地图3值
	/// </summary>
	public static int g_Map3Value = 0;

	#endregion

	#region 白云/达利斯配置

	/// <summary>
	/// 白云功能是否启用
	/// </summary>
	public static bool g_BaiyunEnabled = true;

	/// <summary>
	/// 白云最小值
	/// </summary>
	public static int g_BaiyunValuemin = 0;

	/// <summary>
	/// 白云最大值
	/// </summary>
	public static int g_BaiyunValuemax = 0;

	/// <summary>
	/// 达利斯功能是否启用
	/// </summary>
	public static bool g_DlsEnabled = true;

	/// <summary>
	/// 达利斯最小值
	/// </summary>
	public static int g_DlsValuemin = 0;

	/// <summary>
	/// 达利斯最大值
	/// </summary>
	public static int g_DlsValuemax = 0;

	/// <summary>
	/// 走位卡住时是否改用房间地形栅格寻路（默认关；关掉就是原来的贴墙侧滑）。
	/// </summary>
	public static bool g_GridNavEnabled = false;

	#endregion
}
