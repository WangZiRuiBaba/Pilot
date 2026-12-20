using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 剧情处理类
/// 负责处理剧情模式（JQWork）的所有业务逻辑，包括角色切换、城镇处理、任务处理、战斗等
/// 城镇任务、战斗过图和任务状态分在 HandleJq.*.cs。
/// </summary>
internal partial class HandleJq
{
	/// <summary>
	/// DMA 读取器实例
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 移动计数（用于某些移动逻辑）
	/// </summary>
	private static int MoveCount = 0;

	/// <summary>
	/// 剧情模式需要禁用的技能列表
	/// </summary>
	public static string[] StorySkill = new string[6] { "流心", "属性变换", "魔剑降临", "超负荷装填", "受身蹲伏", "后跳" };

	/// <summary>
	/// 剧情模式特殊怪物列表（需要特殊处理／不主动选为目标）。
	/// <para>对齐样本 <c>ClassSkillData.cs:59</c> 的四条名单，原来漏了「丛林枯灵」。</para>
	/// </summary>
	public static string[] StoryMonster = new string[4] { "丛林枯灵", "傀儡领主", "烛台开关", "海草" };

	/// <summary>
	/// 剧情模式优先选怪名单：命中即优先打（样本 <c>ClassSkillData.cs:61</c> 的 arr5）。
	/// <para>每局临时副本里投石车不清掉会一直砸，领主则是必须清的目标。</para>
	/// </summary>
	public static string[] StoryPriorityMonster = new string[2] { "哥布林投石车", "领主" };

}
