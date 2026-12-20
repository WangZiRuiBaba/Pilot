using System;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 游戏坐标类
/// 定义游戏中所有UI元素的坐标点，用于鼠标点击和位置定位
/// </summary>
internal class GameCoor
{
	#region 背包相关

	/// <summary>
	/// 背包起始坐标（用于背包操作）
	/// </summary>
	public static CoordinateType 背包起始 = new CoordinateType(630, 326);

	#endregion

	#region 副本相关

	/// <summary>
	/// 副本-深渊材料坐标
	/// </summary>
	public static readonly CoordinateType 副本_深渊材料 = new CoordinateType(315, 215);

	/// <summary>
	/// 副本-妖气门票坐标
	/// </summary>
	public static readonly CoordinateType 副本_妖气门票 = new CoordinateType(160, 460);
	/// <summary>商店「深渊入场」特殊条目点击坐标（样本 DailyTaskThread.cs:916 / v855.cs:3 = 315,215）</summary>
	public static readonly CoordinateType 副本_妖气入场 = new CoordinateType(315, 215);

	#endregion

	#region 出售相关

	/// <summary>
	/// 出售-出售按钮坐标
	/// </summary>
	public static readonly CoordinateType 出售_出售按钮 = new CoordinateType(400, 420);


	#endregion

	#region 菜单相关

	/// <summary>
	/// 菜单-选择角色坐标
	/// </summary>
	public static readonly CoordinateType 菜单_选择角色 = new CoordinateType(505, 488);

	/// <summary>
	/// 菜单-返回城镇坐标
	/// </summary>
	public static readonly CoordinateType 菜单_返回城镇 = new CoordinateType(630, 500);

	/// <summary>
	/// 菜单-菜单图标坐标
	/// </summary>
	public static readonly CoordinateType 菜单_菜单图标 = new CoordinateType(833, 577);

	#endregion

	#region 系统相关

	/// <summary>
	/// 系统-接收邮件坐标
	/// </summary>
	public static readonly CoordinateType 系统_接收邮件 = new CoordinateType(415, 456);

	/// <summary>
	/// 系统-再次挑战坐标
	/// </summary>
	public static readonly CoordinateType 系统_再次挑战 = new CoordinateType(935, 85);

	/// <summary>
	/// 系统-12点弹窗坐标（弹窗「确认」按钮中心；W36 修正：样本 E4949A2E / Phoenix 为 530,488）
	/// </summary>
	public static readonly CoordinateType 系统_12点弹窗 = new CoordinateType(530, 488);

	/// <summary>
	/// 系统-「进入虚弱状态」确认弹窗「确认」按钮坐标（W51 实测：弹窗「确认」按钮客显坐标 guest≈(533,347)，host≈(753.5,396.5)）
	/// </summary>
	public static readonly CoordinateType 系统_虚弱确认 = new CoordinateType(533, 347);

	/// <summary>
	/// 系统-畅玩直通坐标
	/// </summary>
	public static readonly CoordinateType 系统_畅玩直通 = new CoordinateType(500, 440);

	/// <summary>
	/// 系统-全部领取坐标
	/// </summary>
	public static readonly CoordinateType 系统_全部领取 = new CoordinateType(487, 510);

	/// <summary>
	/// 系统-上票按钮坐标
	/// </summary>
	public static readonly CoordinateType 系统_上票按钮 = new CoordinateType(333, 555);

	/// <summary>
	/// 系统-单人确认坐标
	/// </summary>
	public static readonly CoordinateType 系统_单人确认 = new CoordinateType(505, 335);

	/// <summary>
	/// 系统-组队确认坐标
	/// </summary>
	public static readonly CoordinateType 系统_组队确认 = new CoordinateType(505, 358);

	/// <summary>
	/// 系统-拍卖上架坐标
	/// </summary>
	public static readonly CoordinateType 系统_拍卖上架 = new CoordinateType(190, 540);

	/// <summary>
	/// 系统-取出金币坐标
	/// </summary>
	public static readonly CoordinateType 系统_取出金币 = new CoordinateType(559, 424);

	/// <summary>
	/// 系统-仓库位置坐标
	/// </summary>
	public static readonly CoordinateType 系统_仓库位置 = new CoordinateType(360, 372);

	/// <summary>
	/// 系统-转移确认坐标
	/// </summary>
	public static readonly CoordinateType 系统_转移确认 = new CoordinateType(505, 360);

	/// <summary>
	/// 系统-右下空白坐标（用于重置鼠标焦点）
	/// </summary>
	public static readonly CoordinateType 系统_右下空白 = new CoordinateType(1030, 575);

	#endregion

	/// <summary>
	/// 界面坐标：任务主线任务。
	/// </summary>
	public static readonly CoordinateType 任务_主线任务 = new CoordinateType(980, 200);

	/// <summary>
	/// 界面坐标：任务任务提示。
	/// </summary>
	public static readonly CoordinateType 任务_任务提示 = new CoordinateType(870, 545);

	/// <summary>
	/// 界面坐标：任务完成空白。
	/// </summary>
	public static readonly CoordinateType 任务_完成空白 = new CoordinateType(690, 540);

	/// <summary>
	/// 界面坐标：任务跳过任务。
	/// </summary>
	public static readonly CoordinateType 任务_跳过任务 = new CoordinateType(730, 540);

	/// <summary>
	/// 界面坐标：任务跳过确认。
	/// </summary>
	public static readonly CoordinateType 任务_跳过确认 = new CoordinateType(500, 350);

	/// <summary>
	/// 界面坐标：任务剧情指南。
	/// </summary>
	public static readonly CoordinateType 任务_剧情指南 = new CoordinateType(440, 390);

	/// <summary>
	/// 界面坐标：任务完成任务。
	/// </summary>
	public static readonly CoordinateType 任务_完成任务 = new CoordinateType(745, 545);

	/// <summary>
	/// 界面坐标：任务比拉谢尔。
	/// </summary>
	public static readonly CoordinateType 任务_比拉谢尔 = new CoordinateType(650, 200);

	/// <summary>
	/// 界面坐标：传送天界。
	/// </summary>
	public static readonly CoordinateType 传送_天界 = new CoordinateType(240, 80);

	/// <summary>
	/// 界面坐标：传送终末崇拜者。
	/// </summary>
	public static readonly CoordinateType 传送_终末崇拜者 = new CoordinateType(120, 120);

	/// <summary>世界地图(N) 左侧收藏栏第 1 格中心；每格高度约 45px。</summary>
	public const int WorldMapFavoriteBaseX = 120;
	/// <summary>
	/// 世界地图Favorite基址纵坐标。
	/// </summary>
	public const int WorldMapFavoriteBaseY = 120;
	/// <summary>
	/// 世界地图Favorite行步骤。
	/// </summary>
	public const int WorldMapFavoriteRowStep = 45;

	/// <summary>
	/// 获取世界地图Favorite槽位。
	/// </summary>
	/// <param name="index">从 0 开始的序号。</param>
	public static CoordinateType GetWorldMapFavoriteSlot(int index)
	{
		if (index < 0 || index > 9)
		{
			return default(CoordinateType);
		}
		return new CoordinateType(WorldMapFavoriteBaseX, WorldMapFavoriteBaseY + index * WorldMapFavoriteRowStep);
	}

	/// <summary>
	/// 界面坐标：传送比拉谢尔号。
	/// </summary>
	public static readonly CoordinateType 传送_比拉谢尔号 = new CoordinateType(120, 170);

	/// <summary>
	/// 界面坐标：传送海伯伦。
	/// </summary>
	public static readonly CoordinateType 传送_海伯伦 = new CoordinateType(925, 85);

	/// <summary>
	/// 界面坐标：传送海伯伦传送点。
	/// </summary>
	public static readonly CoordinateType 传送_海伯伦传送点 = new CoordinateType(340, 485);

	/// <summary>
	/// 界面坐标：传送散星庇佑所。
	/// </summary>
	public static readonly CoordinateType 传送_散星庇佑所 = new CoordinateType(310, 310);

	/// <summary>
	/// 界面坐标：传送艾尔罗斯。
	/// </summary>
	public static readonly CoordinateType 传送_艾尔罗斯 = new CoordinateType(700, 195);

	/// <summary>
	/// 界面坐标：移动赛丽亚。
	/// </summary>
	public static readonly CoordinateType 移动_赛丽亚 = new CoordinateType(560, 110);

	/// <summary>
	/// 界面坐标：移动深渊门。
	/// </summary>
	public static readonly CoordinateType 移动_深渊门 = new CoordinateType(45, 165);

	/// <summary>
	/// 界面坐标：移动深渊门中转。
	/// </summary>
	public static readonly CoordinateType 移动_深渊门中转 = new CoordinateType(275, 180);

	/// <summary>
	/// 界面坐标：移动散星庇护所门。
	/// </summary>
	public static readonly CoordinateType 移动_散星庇护所门 = new CoordinateType(540, 200);

	/// <summary>
	/// 界面坐标：移动赛丽亚初始。
	/// </summary>
	public static readonly CoordinateType 移动_赛丽亚初始 = new CoordinateType(565, 245);

	/// <summary>
	/// 界面坐标：移动怀隐处理材料。
	/// </summary>
	public static readonly CoordinateType 移动_怀隐处理材料 = new CoordinateType(1030, 420);

	/// <summary>
	/// 界面坐标：移动云珂中转。
	/// </summary>
	public static readonly CoordinateType 移动_云珂中转 = new CoordinateType(637, 335);

	/// <summary>
	/// 界面坐标：移动云珂上票。
	/// </summary>
	public static readonly CoordinateType 移动_云珂上票 = new CoordinateType(815, 230);

	/// <summary>
	/// 界面坐标：移动云珂换票。
	/// </summary>
	public static readonly CoordinateType 移动_云珂换票 = new CoordinateType(500, 240);

	/// <summary>
	/// 界面坐标：移动周本创建队伍。
	/// </summary>
	public static readonly CoordinateType 移动_周本创建队伍 = new CoordinateType(660, 200);

	/// <summary>
	/// 界面坐标：移动周本创建中转。
	/// </summary>
	public static readonly CoordinateType 移动_周本创建中转 = new CoordinateType(660, 310);

	/// <summary>
	/// 界面坐标：移动周本进入副本白云。
	/// </summary>
	public static readonly CoordinateType 移动_周本进入副本_白云 = new CoordinateType(1252, 290);

	/// <summary>
	/// 界面坐标：移动周本进入副本达里斯。
	/// </summary>
	public static readonly CoordinateType 移动_周本进入副本_达里斯 = new CoordinateType(1235, 290);

	/// <summary>
	/// 界面坐标：点击周本队伍创建。
	/// </summary>
	public static readonly CoordinateType 点击_周本队伍创建 = new CoordinateType(505, 465);

	/// <summary>
	/// 界面坐标：点击周本队伍名称。
	/// </summary>
	public static readonly CoordinateType 点击_周本队伍名称 = new CoordinateType(505, 390);

	/// <summary>
	/// 界面坐标：点击周本进入副本。
	/// </summary>
	public static readonly CoordinateType 点击_周本进入副本 = new CoordinateType(505, 350);

	/// <summary>
	/// 界面坐标：点击周本退出队伍。
	/// </summary>
	public static readonly CoordinateType 点击_周本退出队伍 = new CoordinateType(505, 347);

	/// <summary>
	/// 界面坐标：点击每日进入副本。
	/// </summary>
	public static readonly CoordinateType 点击_每日进入副本 = new CoordinateType(505, 335);

	/// <summary>
	/// 界面坐标：点击换角游戏开始。
	/// </summary>
	public static readonly CoordinateType 点击_换角游戏开始 = new CoordinateType(545, 570);

	/// <summary>1067×600 选角槽头像中心（槽1≈95px，步进148px，Y=305）</summary>
	private const int RoleSelectFirstSlotX = 95;
	/// <summary>
	/// 角色选择槽位步骤横坐标。
	/// </summary>
	private const int RoleSelectSlotStepX = 148;
	/// <summary>
	/// 角色选择槽位纵坐标。
	/// </summary>
	private const int RoleSelectSlotY = 305;

	/// <summary>
	/// 获取角色选择槽位。
	/// </summary>
	public static CoordinateType GetRoleSelectSlot(int oneBasedIndex)
	{
		int max = Global.g_RoleTotal > 0 ? Global.g_RoleTotal : 12;
		int idx = Math.Max(1, Math.Min(max, oneBasedIndex)) - 1;
		return new CoordinateType(RoleSelectFirstSlotX + idx * RoleSelectSlotStepX, RoleSelectSlotY);
	}

	/// <summary>
	/// 界面坐标：点击通关翻牌。
	/// </summary>
	public static readonly CoordinateType 点击_通关翻牌 = new CoordinateType(900, 60);

	/// <summary>
	/// 界面坐标：换票玉荣司南。
	/// </summary>
	public static readonly CoordinateType 换票_玉荣司南 = new CoordinateType(300, 300);

	/// <summary>
	/// 界面坐标：换票辟邪司南。
	/// </summary>
	public static readonly CoordinateType 换票_辟邪司南 = new CoordinateType(300, 240);

	/// <summary>
	/// 界面坐标：换票无色司南。
	/// </summary>
	public static readonly CoordinateType 换票_无色司南 = new CoordinateType(300, 175);

	/// <summary>
	/// 界面坐标：换票辟邪礼盒。
	/// </summary>
	public static readonly CoordinateType 换票_辟邪礼盒 = new CoordinateType(480, 340);

	/// <summary>
	/// 界面坐标：换票司南栏。
	/// </summary>
	public static readonly CoordinateType 换票_司南栏 = new CoordinateType(250, 130);

	/// <summary>
	/// 界面坐标：换票玉魂栏。
	/// </summary>
	public static readonly CoordinateType 换票_玉魂栏 = new CoordinateType(350, 130);

	/// <summary>
	/// 界面坐标：购买取仓库材料。
	/// </summary>
	public static readonly CoordinateType 购买_取仓库材料 = new CoordinateType(300, 510);

	/// <summary>
	/// 界面坐标：购买同意仓库材料。
	/// </summary>
	public static readonly CoordinateType 购买_同意仓库材料 = new CoordinateType(500, 300);

	/// <summary>
	/// 界面坐标：购买同意仓库确定。
	/// </summary>
	public static readonly CoordinateType 购买_同意仓库确定 = new CoordinateType(500, 425);

	/// <summary>
	/// 界面坐标：分解辟邪玉栏。
	/// </summary>
	public static readonly CoordinateType 分解_辟邪玉栏 = new CoordinateType(666, 120);

	/// <summary>
	/// 界面坐标：分解玉荣栏。
	/// </summary>
	public static readonly CoordinateType 分解_玉荣栏 = new CoordinateType(720, 115);

	/// <summary>
	/// 界面坐标：分解怀隐分解。
	/// </summary>
	public static readonly CoordinateType 分解_怀隐分解 = new CoordinateType(400, 210);

	/// <summary>
	/// 界面坐标：出售赛利亚商店。
	/// </summary>
	public static readonly CoordinateType 出售_赛利亚商店 = new CoordinateType(560, 195);

	/// <summary>
	/// 界面坐标：拍卖我的拍卖行。
	/// </summary>
	public static readonly CoordinateType 拍卖_我的拍卖行 = new CoordinateType(245, 65);

	/// <summary>
	/// 界面坐标：拍卖司南窗口顶。
	/// </summary>
	public static readonly CoordinateType 拍卖_司南窗口顶 = new CoordinateType(403, 50);

	/// <summary>
	/// 界面坐标：拍卖上架票位置。
	/// </summary>
	public static readonly CoordinateType 拍卖_上架票位置 = new CoordinateType(390, 570);

	/// <summary>
	/// 界面坐标：拍卖开始拍卖按钮。
	/// </summary>
	public static readonly CoordinateType 拍卖_开始拍卖按钮 = new CoordinateType(469, 547);

	/// <summary>
	/// 界面坐标：拍卖上架完成提示。
	/// </summary>
	public static readonly CoordinateType 拍卖_上架完成提示 = new CoordinateType(469, 547);

	/// <summary>
	/// 界面坐标：洗票稀有玉碎片。
	/// </summary>
	public static readonly CoordinateType 洗票_稀有玉碎片 = new CoordinateType(230, 460);

	/// <summary>
	/// 界面坐标：洗票神器玉碎片。
	/// </summary>
	public static readonly CoordinateType 洗票_神器玉碎片 = new CoordinateType(335, 460);

	/// <summary>
	/// 界面坐标：洗票融合按钮。
	/// </summary>
	public static readonly CoordinateType 洗票_融合按钮 = new CoordinateType(380, 572);

	/// <summary>
	/// 界面坐标：满怪司南背包。
	/// </summary>
	public static readonly CoordinateType 满怪_司南背包 = new CoordinateType(795, 50);

	/// <summary>
	/// 界面坐标：满怪玉荣背包。
	/// </summary>
	public static readonly CoordinateType 满怪_玉荣背包 = new CoordinateType(735, 50);

	/// <summary>
	/// 界面坐标：剧情自动加点。
	/// </summary>
	public static readonly CoordinateType 剧情_自动加点 = new CoordinateType(674, 32);

	/// <summary>
	/// 界面坐标：剧情技能流派。
	/// </summary>
	public static readonly CoordinateType 剧情_技能流派 = new CoordinateType(503, 358);

	/// <summary>
	/// 界面坐标：剧情额外属性。
	/// </summary>
	public static readonly CoordinateType 剧情_额外属性 = new CoordinateType(500, 310);

	/// <summary>
	/// 界面坐标：剧情加点确定。
	/// </summary>
	public static readonly CoordinateType 剧情_加点确定 = new CoordinateType(505, 410);
}
