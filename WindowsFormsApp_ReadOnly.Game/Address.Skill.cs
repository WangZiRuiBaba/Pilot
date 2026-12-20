using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 技能栏和技能结构偏移。
/// </summary>
internal partial class Address
{
	#region 技能相关

	/// <summary>
	/// 技能偏移量（固定值：160）
	/// </summary>
	public static long 技能偏移 = 160L;

	/// <summary>
	/// 技能栏基址
	/// </summary>
	public static long 技能栏;

	/// <summary>
	/// 技能Ctrl键基址
	/// </summary>
	public static long 技能Ctrl;

	/// <summary>
	/// 技能名称基址
	/// </summary>
	public static long 技能名称;

	/// <summary>
	/// 技能判断基址
	/// </summary>
	public static long 技能判断;

	/// <summary>
	/// 技能等级基址
	/// </summary>
	public static long 技能等级;

	/// <summary>
	/// 技能状态基址
	/// </summary>
	public static long 技能状态;

	/// <summary>
	/// 技能禁用基址
	/// </summary>
	public static long 技能禁用;

	/// <summary>
	/// 技能栏偏移量
	/// </summary>
	public static long 技能栏偏移;

	/// <summary>
	/// 技能编号 ID（技能结构体内的技能编号，6.16 新增）
	/// </summary>
	public static long 技能编号ID;

	/// <summary>
	/// 技能最低学习等级（6.16 新增）
	/// </summary>
	public static long 最低学习等级;

	/// <summary>
	/// 技能精通（6.16 新增）
	/// </summary>
	public static long 技能精通;

	/// <summary>
	/// 技能无色标志指针（非 0 表示该技能消耗无色，6.16 新增）
	/// </summary>
	public static long 技能无色;

	/// <summary>
	/// 技能上限等级（6.16 新增）
	/// </summary>
	public static long 技能上限等级;

	/// <summary>
	/// 技能冷却（6.16 新增）
	/// </summary>
	public static long 技能冷却;

	/// <summary>
	/// 技能冷却二级指针（6.16 新增，配置键 技能冷却_2）
	/// </summary>
	public static long 技能冷却_2;

	/// <summary>
	/// 转职判断偏移（配合技能冷却做二级索引，6.16 新增）
	/// </summary>
	public static long 转职判断偏移;

	/// <summary>
	/// 技能属性树根（成长属性/被动加成表，6.16 新增）
	/// </summary>
	public static long 技能属性;

	/// <summary>
	/// 技能伤害偏移（技能结构体内的伤害 float，6.16 新增）
	/// </summary>
	public static long 技能伤害偏移;

	/// <summary>
	/// 技能 ID 指针偏移 2（按角色索引定位技能结构体，6.16 新增）
	/// </summary>
	public static long 技能ID指针偏移_2;

	/// <summary>
	/// 窗口标题（技能所在窗口名称指针，6.16 新增）
	/// </summary>
	public static long 窗口标题;

	/// <summary>
	/// 主动技能基址1
	/// </summary>
	public static long 主动技能_1;

	/// <summary>
	/// 主动技能基址2
	/// </summary>
	public static long 主动技能_2;

	/// <summary>
	/// 已学技能栏ID
	/// </summary>
	public static long 已学技能栏ID;

	/// <summary>
	/// 技能学习窗口ID
	/// </summary>
	public static long 技能学习窗口ID;

	/// <summary>
	/// 技能学习提示ID
	/// </summary>
	public static long 技能学习提示ID;

	/// <summary>
	/// 技能点数（全局槽地址；SP = ReadInt32(ReadInt64(技能点数) + 技能SP点)）
	/// </summary>
	public static long 技能点数;

	/// <summary>
	/// 技能SP点（相对「技能点数」指针的结构偏移）
	/// </summary>
	public static long 技能SP点;

	#endregion
}
