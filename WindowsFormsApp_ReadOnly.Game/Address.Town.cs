using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 城镇、背包、未央和角色结构偏移。
/// </summary>
internal partial class Address
{
	#region 城镇相关

	/// <summary>
	/// 城镇对象数组首地址
	/// </summary>
	public static long 城镇首;

	/// <summary>
	/// 城镇对象数组尾地址
	/// </summary>
	public static long 城镇尾;

	/// <summary>
	/// 玩家信息基址
	/// </summary>
	public static long 玩家信息;

	/// <summary>
	/// 金库总格子数基址
	/// </summary>
	public static long 金库总格;

	/// 未央分页（相对 选中界面偏移 的偏移，作者 0x610）
	public static long 未央分页;

	/// <summary>12.03 随风：未央窗口上的入场确认节点偏移（0x538）。</summary>
	public static long 未央入场确认_1;

	/// <summary>12.03 随风：入场确认节点内的标志偏移（0x148）。</summary>
	public static long 未央入场确认_2;

	/// 选中金库分页（绝对地址，作者 0x150651EE0）
	public static long 选中金库分页;

	/// 物品价格（偏移，作者 0xF0）
	public static long 物品价格;

	/// 窗口矩形（相对窗口对象，作者 0xE0）
	public static long 窗口矩形;

	/// 窗口位置X（相对矩形对象，作者 0x19C；位置Y 就是 +4）
	public static long 窗口位置X;

	/// 邮箱基址（绝对地址，作者 0x14FC6D4E8）
	public static long 邮箱基址;

	/// 页签选中项（相对页签对象，作者 0x28）
	public static long 页签选中项;

	/// <summary>
	/// 特效基址
	/// </summary>
	public static long 特效基址;

	/// <summary>
	/// 周本基址
	/// </summary>
	public static long 周本基址;

	/// <summary>
	/// 周本偏移量
	/// </summary>
	public static long 周本偏移;

	/// <summary>
	/// 账号奖励指针起点（样本 <c>OffAccountRewardRcx</c>，表键「账号奖励RCX」）
	/// </summary>
	public static long 账号奖励RCX;

	/// <summary>
	/// 账号奖励一级偏移（样本 <c>OffAccountReward</c>，表键「账号奖励_1」）
	/// </summary>
	public static long 账号奖励_1;

	/// <summary>
	/// 账号奖励二级偏移（样本 <c>OffAccountReward2</c>，表键「账号奖励_2」）
	/// </summary>
	public static long 账号奖励_2;

	/// <summary>
	/// 周本账号绑定基址（样本 <c>OffWeeklyDungeonAccountBind</c>，表键「周本账号绑定」）
	/// </summary>
	public static long 周本账号绑定;

	/// <summary>
	/// 周本账号绑定偏移（样本 <c>OffWeeklyDungeonAccountBindOffset</c>，表键「周本账号绑定偏移」）
	/// </summary>
	public static long 周本账号绑定偏移;

	/// <summary>
	/// 评分基址
	/// </summary>
	public static long 评分基址;

	/// <summary>
	/// 通关时间基址
	/// </summary>
	public static long 通关时间;

	/// <summary>
	/// 武器偏移量
	/// </summary>
	public static long 武器偏移;

	/// <summary>
	/// 强化偏移量
	/// </summary>
	public static long 强化偏移;

	/// <summary>
	/// 上衣偏移量
	/// </summary>
	public static long 上衣偏移;

	/// <summary>
	/// 头肩偏移量
	/// </summary>
	public static long 头肩偏移;

	/// <summary>
	/// 下装偏移量
	/// </summary>
	public static long 下装偏移;

	/// <summary>
	/// 鞋子偏移量
	/// </summary>
	public static long 鞋子偏移;

	/// <summary>
	/// 腰带偏移量
	/// </summary>
	public static long 腰带偏移;

	/// <summary>
	/// 项链偏移量
	/// </summary>
	public static long 项链偏移;

	/// <summary>
	/// 手镯偏移量
	/// </summary>
	public static long 手镯偏移;

	/// <summary>
	/// 当前血量基址
	/// </summary>
	public static long 当前血量;

	/// <summary>
	/// 满血偏移量
	/// </summary>
	public static long 满血偏移;

	/// <summary>
	/// 组队基址
	/// </summary>
	public static long 组队基址;

	/// <summary>
	/// 组队结构内人数字段偏移（随风表 组队人数）
	/// </summary>
	public static long 组队人数;

	/// <summary>
	/// 组队状态偏移（相对角色结构；0 = 未配置）。
	/// 取法同样本 TeamRoundThread.cs:543：角色结构 + 本偏移 → 指针 → +32 → int。
	/// 抓这个偏移用 Pilot.exe --teamstate / --teamstate-diff。
	/// </summary>
	public static long 组队状态偏移;

	/// <summary>公会名称指针槽（R64 后为公会相关对象）。</summary>
	public static long 公会名称;

	/// <summary>公会名称字符串字段在对象上的偏移。</summary>
	public static long 公会名称偏移;

	/// <summary>公会仓库指针槽。</summary>
	public static long 公会仓库;

	/// <summary>
	/// 副本三速基址（移动速度、攻击速度、施放速度）
	/// </summary>
	public static long 副本三速;
	/// <summary>
	/// 游戏状态基址
	/// </summary>
	public static long 游戏状态;

	/// <summary>
	/// 人物基址
	/// </summary>
	public static long 人物基址;

	/// <summary>
	/// 房间编号基址
	/// </summary>
	public static long 房间编号;

	/// <summary>
	/// 角色类型基址
	/// </summary>
	public static long 角色类型;

	/// <summary>
	/// 角色等级基址
	/// </summary>
	public static long 角色等级;

	/// <summary>
	/// 当前疲劳值基址
	/// </summary>
	public static long 当前疲劳;

	/// <summary>
	/// 最大疲劳值基址
	/// </summary>
	public static long 最大疲劳;

	/// <summary>
	/// 区域基址
	/// </summary>
	public static long 区域基址;

	/// <summary>
	/// 商店基址
	/// </summary>
	public static long 商店基址;

	/// <summary>
	/// 背包基址
	/// </summary>
	public static long 背包基址;

	/// <summary>
	/// 负重基址
	/// </summary>
	public static long 负重基址;

	/// <summary>
	/// 副本名称基址
	/// </summary>
	public static long 副本名称;

	/// <summary>
	/// 通关次数基址
	/// </summary>
	public static long 通关次数;

	/// <summary>
	/// 副本编号基址
	/// </summary>
	public static long 副本编号;

	/// <summary>
	/// 地图边距基址
	/// </summary>
	public static long 地图边距;

	/// <summary>
	/// 角色基址
	/// </summary>
	public static long 角色基址;

	/// <summary>
	/// 玩家基址
	/// </summary>
	public static long 玩家基址;

	/// <summary>
	/// 技能Ctrl键基址（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能Ctrl;

	/// <summary>
	/// 装备红字基址
	/// </summary>
	public static long 装备红字;

	/// <summary>
	/// 副职业基址（角色对象指针链起点，样本 <c>OffSubJobBase</c>）
	/// </summary>
	public static long 副职业基址;

	/// <summary>
	/// 副职业编号偏移（3 = 分解师，样本 <c>OffSubJobIndex</c>）
	/// </summary>
	public static long 副职业编号;

	/// <summary>
	/// 一键分解窗口 ID（副职业分解机打开后的窗口，样本 <c>OffShopDisassembleWindowId</c>）
	/// </summary>
	public static long 一键分解窗口;

	/// <summary>
	/// 装备品级基址
	/// </summary>
	public static long 装备品级;

	/// <summary>
	/// 装备名望基址
	/// </summary>
	public static long 装备名望;

	/// <summary>
	/// 商店开始位置基址
	/// </summary>
	public static long 商店开始;

	/// <summary>
	/// 商店结束位置基址
	/// </summary>
	public static long 商店结束;

	/// <summary>
	/// 技能名称基址（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能名称;

	/// <summary>
	/// 篝火判断基址
	/// </summary>
	public static long 篝火判断;

	/// <summary>
	/// 窗口开始位置基址
	/// </summary>
	public static long 窗口开始;

	/// <summary>
	/// 人物方向基址
	/// </summary>
	public static long 人物方向;

	/// <summary>
	/// 人物名望基址
	/// </summary>
	public static long 人物名望;

	/// <summary>
	/// 选图窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 选图窗口;

	/// <summary>
	/// 是否开门判断基址
	/// </summary>
	public static long 是否开门;

	/// <summary>
	/// 背包指针基址
	/// </summary>
	public static long 背包指针;

	/// <summary>
	/// 时间基址
	/// </summary>
	public static long 时间基址;

	/// <summary>
	/// 窗口数量基址
	/// </summary>
	public static long 窗口数量;

	/// <summary>
	/// 怪物血量基址
	/// </summary>
	public static long 怪物血量;

	/// <summary>
	/// 地面物品基址
	/// </summary>
	public static long 地面物品;

	/// <summary>
	/// 地形偏移量
	/// </summary>
	public static long 地形偏移;

	/// <summary>
	/// 物品代码基址
	/// </summary>
	public static long 物品代码;

	/// <summary>
	/// 物品名称基址
	/// </summary>
	public static long 物品名称;

	/// <summary>
	/// 名称偏移量
	/// </summary>
	public static long 名称偏移;

	/// <summary>
	/// 炉子状态基址
	/// </summary>
	public static long 炉子状态;

	/// <summary>
	/// 词条编号基址
	/// </summary>
	public static long 词条编号;

	/// <summary>
	/// 玉荣背包基址
	/// </summary>
	public static long 玉荣背包;

	/// <summary>
	/// 司南背包基址
	/// </summary>
	public static long 司南背包;

	/// <summary>
	/// 坐标顺图基址
	/// </summary>
	public static long 坐标顺图;

	/// <summary>
	/// 地图高度基址
	/// </summary>
	public static long 地图高度;

	/// <summary>
	/// 地形开始位置基址
	/// </summary>
	public static long 地形开始;

	/// <summary>
	/// 地图宽度基址
	/// </summary>
	public static long 地图宽度;

	/// <summary>
	/// 类型偏移量
	/// </summary>
	public static long 类型偏移;

	/// <summary>
	/// 阵营偏移量
	/// </summary>
	public static long 阵营偏移;

	/// <summary>
	/// 方向偏移量
	/// </summary>
	public static long 方向偏移;

	/// <summary>
	/// 地形结束位置基址
	/// </summary>
	public static long 地形结束;

	/// <summary>
	/// 地图偏移量
	/// </summary>
	public static long 地图偏移;

	/// <summary>
	/// 房间偏移量
	/// </summary>
	public static long 房间偏移;

	/// <summary>
	/// 索引偏移量
	/// </summary>
	public static long 索引偏移;

	/// <summary>
	/// 宽高偏移量
	/// </summary>
	public static long 宽高偏移;

	/// <summary>
	/// 数组偏移量
	/// </summary>
	public static long 数组偏移;

	/// <summary>
	/// 顺图偏移量
	/// </summary>
	public static long 顺图偏移;

	/// <summary>
	/// 门型偏移量
	/// </summary>
	public static long 门型偏移;

	/// <summary>
	/// 数量偏移量
	/// </summary>
	public static long 数量偏移;

	/// <summary>
	/// 代码偏移量
	/// </summary>
	public static long 代码偏移;

	/// <summary>
	/// 装备推荐基址
	/// </summary>
	public static long 装备推荐;

	/// <summary>
	/// 物品类型基址
	/// </summary>
	public static long 物品类型;

	/// <summary>
	/// 共享金库基址
	/// </summary>
	public static long 共享金库;

	/// <summary>
	/// 技能判断基址（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能判断;

	/// <summary>
	/// 技能等级基址（城镇相关区域重复声明）
	/// </summary>
	//public static long 技能等级;

	/// <summary>
	/// 技能状态基址（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能状态;

	/// <summary>
	/// 技能禁用基址（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能禁用;

	/// <summary>
	/// 区域参数基址
	/// </summary>
	public static long 区域参数;

	/// <summary>
	/// 任务区域基址
	/// </summary>
	public static long 任务区域;

	/// <summary>
	/// 区域偏移量
	/// </summary>
	public static long 区域偏移;

	/// <summary>
	/// 任务基址
	/// </summary>
	public static long 任务基址;

	/// <summary>
	/// 任务类型基址
	/// </summary>
	public static long 任务类型;

	/// <summary>
	/// 任务大小基址
	/// </summary>
	public static long 任务大小;

	/// <summary>
	/// 任务等级基址
	/// </summary>
	public static long 任务等级;

	/// <summary>
	/// 任务条件基址
	/// </summary>
	public static long 任务条件;

	/// <summary>
	/// 任务副本基址
	/// </summary>
	public static long 任务副本;

	/// <summary>
	/// 建筑穿透基址
	/// </summary>
	public static long 建筑穿透;

	/// <summary>
	/// 地图穿透基址
	/// </summary>
	public static long 地图穿透;

	/// <summary>
	/// 锁定无色基址
	/// </summary>
	public static long 锁定无色;

	/// <summary>
	/// HOOK 城镇移速基址（6.16 新增，变速功能的代码地址）
	/// </summary>
	public static long HOOK城镇移速;

	/// <summary>
	/// 独家 Hook 聚物基址（6.16 新增，无限聚物的代码地址）
	/// </summary>
	public static long 独家Hook聚物;

	/// <summary>
	/// 锁定耐久基址
	/// </summary>
	public static long 锁定耐久;

	/// <summary>
	/// 玉荣颜色基址
	/// </summary>
	public static long 玉荣颜色;

	/// <summary>
	/// BOSS个数基址
	/// </summary>
	public static long BOSS个数;

	/// <summary>
	/// 指引偏移量1
	/// </summary>
	public static long 指引偏移1;

	/// <summary>
	/// 指引偏移量2
	/// </summary>
	public static long 指引偏移2;

	/// <summary>
	/// 对话基址B
	/// </summary>
	public static long 对话基址B;

	/// <summary>
	/// 城镇对象X坐标基址
	/// </summary>
	public static long 城镇对象X;

	/// <summary>
	/// 城镇对象Y坐标基址
	/// </summary>
	public static long 城镇对象Y;

	/// <summary>
	/// 箭头指引X坐标基址
	/// </summary>
	public static long 箭头指引X;

	/// <summary>
	/// 箭头指引Y坐标基址
	/// </summary>
	public static long 箭头指引Y;

	/// <summary>
	/// 城镇坐标X基址
	/// </summary>
	public static long 城镇坐标X;

	/// <summary>
	/// 城镇坐标Y基址
	/// </summary>
	public static long 城镇坐标Y;

	/// <summary>
	/// 地图开始位置2基址
	/// </summary>
	public static long 地图开始2;

	/// <summary>
	/// 地图结束位置2基址
	/// </summary>
	public static long 地图结束2;

	/// <summary>
	/// 当前房间X坐标基址
	/// </summary>
	public static long 当前房间X;

	/// <summary>
	/// 当前房间Y坐标基址
	/// </summary>
	public static long 当前房间Y;

	/// <summary>
	/// BOSS房间X坐标基址
	/// </summary>
	public static long BOSS房间X;

	/// <summary>
	/// BOSS房间Y坐标基址
	/// </summary>
	public static long BOSS房间Y;

	/// <summary>
	/// 脚下物品基址2
	/// </summary>
	public static long 脚下物品_2;

	/// <summary>
	/// 主动技能基址1（城镇相关区域重复声明）
	/// </summary>
	// public static long 主动技能_1;

	/// <summary>
	/// 主动技能基址2（城镇相关区域重复声明）
	/// </summary>
	// public static long 主动技能_2;

	/// <summary>
	/// 世界地图基址1
	/// </summary>
	public static long 世界地图_1;

	/// <summary>
	/// 世界地图基址2
	/// </summary>
	public static long 世界地图_2;

	/// <summary>
	/// 世界地图基址3
	/// </summary>
	public static long 世界地图_3;

	/// <summary>
	/// 世界地图基址4
	/// </summary>
	public static long 世界地图_4;

	/// <summary>
	/// 世界地图基址5
	/// </summary>
	public static long 世界地图_5;

	/// <summary>
	/// 司南类型基址1
	/// </summary>
	public static long 司南类型_1;

	/// <summary>
	/// 司南类型基址2
	/// </summary>
	public static long 司南类型_2;

	/// <summary>
	/// 冷却参数基址1
	/// </summary>
	public static long 冷却参数_1;

	/// <summary>
	/// 冷却参数基址2
	/// </summary>
	public static long 冷却参数_2;

	/// <summary>
	/// 判断冷却基址1
	/// </summary>
	public static long 判断冷却_1;

	/// <summary>
	/// 房间状态基址1
	/// </summary>
	public static long 房间状态_1;

	/// <summary>
	/// 房间状态基址2
	/// </summary>
	public static long 房间状态_2;

	/// <summary>
	/// 司南背包窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 司南背包ID;

	/// <summary>
	/// 上架拍卖窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 上架拍卖ID;

	/// <summary>
	/// 任务窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 任务窗口ID;

	/// <summary>
	/// 畅玩窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 畅玩窗口ID;

	/// <summary>
	/// 选中地图ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 选中地图ID;

	/// <summary>
	/// 司南魔化值基址
	/// </summary>
	public static long 司南魔化值;

	/// <summary>
	/// 角色玉荣力基址
	/// </summary>
	public static long 角色玉荣力;

	/// <summary>
	/// 玉荣力偏移量
	/// </summary>
	public static long 玉荣力偏移;

	/// <summary>
	/// 技能栏偏移量（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能栏偏移;

	/// <summary>
	/// 物品栏偏移量
	/// </summary>
	public static long 物品栏偏移;

	/// <summary>
	/// 快捷栏第 1 格相对背包 inner 的偏移（表内「物品栏1」，一般为 0x18）
	/// </summary>
	public static long 物品栏1;

	/// <summary>
	/// 城镇小区域基址
	/// </summary>
	public static long 城镇小区域;

	/// <summary>
	/// 城镇大区域基址
	/// </summary>
	public static long 城镇大区域;

	/// <summary>
	/// ESC对话基址
	/// </summary>
	public static long ESC对话基址;

	/// <summary>
	/// 上架价格开始位置基址
	/// </summary>
	public static long 上架价格开始;

	/// <summary>
	/// 上架推荐价格基址
	/// </summary>
	public static long 上架推荐价格;

	/// <summary>
	/// 上架选中偏移量
	/// </summary>
	public static long 上架选中偏移;

	/// <summary>
	/// 单人司南窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 单人司南窗口;

	/// <summary>
	/// 组队司南窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 组队司南窗口;

	/// <summary>
	/// 物品交易类型基址
	/// </summary>
	public static long 物品交易类型;

	/// <summary>
	/// 司南属性偏移量
	/// </summary>
	public static long 思南属性偏移;

	/// <summary>
	/// 打开未央偏移量
	/// </summary>
	public static long 打开未央偏移;

	/// <summary>
	/// 选中地图难度基址
	/// </summary>
	public static long 选中地图难度;

	/// <summary>
	/// 翻牌判断偏移量
	/// </summary>
	public static long 翻牌判断偏移;

	/// <summary>
	/// 角色初始指针基址
	/// </summary>
	public static long 角色初始指针;

	/// <summary>
	/// 角色总数偏移量
	/// </summary>
	public static long 角色总数偏移;

	/// <summary>
	/// 偏爱角色数量基址
	/// </summary>
	public static long 偏爱角色数量;

	/// <summary>
	/// 偏爱角色位置基址
	/// </summary>
	public static long 偏爱角色位置;

	/// <summary>
	/// 普通角色数量基址
	/// </summary>
	public static long 普通角色数量;

	/// <summary>
	/// 普通角色位置基址
	/// </summary>
	public static long 普通角色位置;

	/// <summary>
	/// 选中界面偏移量
	/// </summary>
	public static long 选中界面偏移;

	/// <summary>
	/// 角色指针：6.16 起服务端下发的是“偏移”（0x158），
	/// 需配合 Data.GetRolePtr() 走 R64(R64(角色基址) + 角色指针)；
	/// 旧表这里是静态槽地址（0x1450F5F08 那一代），GetRolePtr() 两种都兼容。
	/// </summary>
	public static long 角色指针基址;

	/// <summary>
	/// 无限聚物基址
	/// </summary>
	public static long 无限聚物基址;

	/// <summary>
	/// 技能无CD基址
	/// </summary>
	public static long 技能无CD基址;

	/// <summary>
	/// 创建队伍窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 创建队伍窗口;

	/// <summary>
	/// 队伍名称窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 队伍名称窗口;

	/// <summary>
	/// 仓库数量偏移量
	/// </summary>
	public static long 仓库数量偏移;

	/// <summary>
	/// 城镇指针偏移量
	/// </summary>
	public static long 城镇指针偏移;

	/// <summary>
	/// 区域指针偏移量
	/// </summary>
	public static long 区域指针偏移;

	/// <summary>
	/// 城镇对象类型基址
	/// </summary>
	public static long 城镇对象类型;

	/// <summary>
	/// 玩家名称偏移量
	/// </summary>
	public static long 玩家名称偏移;

	/// <summary>
	/// 选中仓库基址
	/// </summary>
	public static long 选中仓库基址;

	/// <summary>
	/// 已学技能栏ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 已学技能栏ID;

	/// <summary>
	/// 选中仓库偏移量1
	/// </summary>
	public static long 选中仓库偏移1;

	/// <summary>
	/// 选中仓库偏移量2
	/// </summary>
	public static long 选中仓库偏移2;

	/// <summary>
	/// 已接任务首地址基址
	/// </summary>
	public static long 已接任务首地址;

	/// <summary>
	/// 已接任务尾地址基址
	/// </summary>
	public static long 已接任务尾地址;

	/// <summary>
	/// 全部任务首地址基址
	/// </summary>
	public static long 全部任务首地址;

	/// <summary>
	/// 全部任务尾地址基址
	/// </summary>
	public static long 全部任务尾地址;

	/// <summary>
	/// 方框提示偏移量2
	/// </summary>
	public static long 方框提示偏移_2;

	/// <summary>
	/// 换票仓库提示框基址
	/// </summary>
	public static long 换票仓库提示框;

	/// <summary>
	/// 剧情分支窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 剧情分支窗口ID;

	/// <summary>
	/// 商店出售窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 商店出售窗口ID;

	/// <summary>
	/// 商店分解窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 商店分解窗口ID;

	/// <summary>
	/// 技能学习窗口ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能学习窗口ID;

	/// <summary>
	/// 技能学习提示ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 技能学习提示ID;

	/// <summary>
	/// 融合司南界面ID（城镇相关区域重复声明）
	/// </summary>
	// public static long 融合司南界面ID;

	/// <summary>
	/// 融合司南添加偏移量1
	/// </summary>
	public static long 融合司南添加偏移_1;
	#endregion
}
