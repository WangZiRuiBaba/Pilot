using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 界面窗口 ID。
/// </summary>
internal partial class Address
{
	#region 窗口ID

	/// <summary>
	/// 冒险指南窗口ID
	/// </summary>
	public static long 冒险指南;

	/// <summary>
	/// 菜单窗口ID
	/// </summary>
	public static long 菜单ID;

	/// <summary>
	/// 动作窗口ID
	/// </summary>
	public static long 动作ID;

	/// <summary>
	/// 方向窗口ID
	/// </summary>
	public static long 方向ID;

	/// <summary>
	/// 对话窗口ID
	/// </summary>
	public static long 对话ID;

	/// <summary>
	/// 商店窗口ID
	/// </summary>
	public static long 商店ID;

	/// <summary>
	/// 仓库窗口ID
	/// </summary>
	public static long 仓库ID;

	/// <summary>
	/// 邮箱窗口ID
	/// </summary>
	public static long 邮箱ID;

	/// <summary>
	/// 传送阵窗口ID
	/// </summary>
	public static long 传送阵ID;

	/// <summary>
	/// 零点窗口ID
	/// </summary>
	public static long 零点窗口;

	/// <summary>
	/// 选图窗口ID
	/// </summary>
	public static long 选图窗口;

	/// <summary>
	/// 任务窗口ID
	/// </summary>
	public static long 任务窗口ID;

	/// <summary>
	/// 畅玩窗口ID
	/// </summary>
	public static long 畅玩窗口ID;

	/// <summary>
	/// W50：放弃/超时回城后的「进入虚弱状态」确认弹窗编号（0 = 未配置，跳过检测）。
	/// 现场用 Pilot.exe --scan-windows 扫出编号后填 AddressData.txt 的 虚弱确认窗口ID。
	/// </summary>
	public static long 虚弱确认窗口ID;

	/// <summary>6.16 A6323D16：畅玩地图 RCX。</summary>
	public static long 畅玩地图RCX;

	/// <summary>6.16 _2414D519：动态地图目录。</summary>
	public static long 动态地图目录;

	/// <summary>6.16 _850CEDA5：普通地图目录。</summary>
	public static long 普通地图目录;

	/// <summary>6.16 畅玩绑定_1 偏移。</summary>
	public static long 畅玩绑定_1;

	/// <summary>6.16 ACAD5B91：畅玩绑定_2 偏移。</summary>
	public static long 畅玩绑定_2;

	/// <summary>
	/// 选中地图ID
	/// </summary>
	public static long 选中地图ID;

	/// <summary>
	/// 剧情分支窗口ID
	/// </summary>
	public static long 剧情分支窗口ID;

	/// <summary>
	/// 商店出售窗口ID
	/// </summary>
	public static long 商店出售窗口ID;

	/// <summary>
	/// 商店分解窗口ID
	/// </summary>
	public static long 商店分解窗口ID;

	/// <summary>
	/// 上架拍卖页签编号（0x48D，= 窗口组件1）。它是「打开界面CALL」的组件参数，
	/// 不在窗口表里 —— 拿它查 IsOpenWindows/GetwindowPrt 恒为 0。
	/// </summary>
	public static long 上架拍卖ID;

	/// <summary>
	/// 拍卖行窗口编号（0xF10）。窗口表索引，判定拍卖行开没开、取窗口对象都用这个。
	/// </summary>
	public static long 拍卖窗口ID;

	/// <summary>
	/// 司南背包窗口ID
	/// </summary>
	public static long 司南背包ID;

	/// <summary>
	/// 单人司南窗口ID
	/// </summary>
	public static long 单人司南窗口;

	/// <summary>
	/// 组队司南窗口ID
	/// </summary>
	public static long 组队司南窗口;

	/// <summary>
	/// 创建队伍窗口ID
	/// </summary>
	public static long 创建队伍窗口;

	/// <summary>
	/// 队伍名称窗口ID
	/// </summary>
	public static long 队伍名称窗口;

	/// <summary>
	/// 融合司南界面ID
	/// </summary>
	public static long 融合司南界面ID;

	// ── 团队四键（占位，0 = 未配置）─────────────────────────────────────────
	// 样本 TeamRoundThread 里只用它们做「窗口开没开」的判定，机制 Pilot 已有
	// （Data.IsOpenWindows）。抓到编号后：填随风表 AddressData.txt 同名行，
	// 并在 Address.cs 的两处 ConvertAddress 列表里加一行即可，不需要改判定代码。

	/// <summary>剧情支线窗口编号（0 = 未配置）。样本 DailyTaskThread.cs:303 用它判「先 Esc」。</summary>
	public static long 剧情支线窗口;

	/// <summary>频道窗口编号（0 = 未配置）。样本 DailyTaskThread.cs:303 与支线窗口一起判。</summary>
	public static long 频道窗口;

	/// <summary>组队申请窗口编号（0 = 未配置）。</summary>
	public static long 组队申请窗口;

	/// <summary>队伍信息窗口编号（0 = 未配置）。</summary>
	public static long 队伍信息窗口;

	/// <summary>未央创建队伍窗口编号（0 = 未配置）。</summary>
	public static long 未央创建队伍窗口;

	/// <summary>组队申请切换频道编号（0 = 未配置）。</summary>
	public static long 组队申请切换频道;

	#endregion
}
