using System;

using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 组队人数探针。组队基址 / 组队人数两个键随风表本来就有（<see cref="Data.GetTeamNumberOfPeople"/> 早就写好了），
/// 但一直没人调用，等于死代码。这里把它接到圆桌与未央流程上，让「自己单刷 / 在队里」可判。
/// </summary>
/// <remarks>
/// 上限取 4，照抄样本 <c>GameStateReader.GetFromTeamCount</c>（`num &gt; 4 → 4`）。
/// 样本只做上限夹取，负数原样返回；Pilot 这里把负数一律归为 -1（读坏），避免把"读失败"当成"0 人"。
/// </remarks>
internal static class TeamProbe
{
	/// <summary>队伍人数上限（DNF 组队最多 4 人）。</summary>
	internal const int MaxMembers = 4;

	private static bool _soloWarned;

	/// <summary>把原始读数夹到合法区间：&lt;0 → -1（读坏），&gt;4 → 4，其余原样。</summary>
	internal static int Normalize(long raw)
	{
		if (raw < 0)
		{
			return -1;
		}

		return raw > MaxMembers ? MaxMembers : (int)raw;
	}

	/// <summary>读一次队伍人数；读不到（驱动未连/读失败）返回 -1。</summary>
	/// <summary>组队状态偏移是否可用（随风表配了才走链式读法）。</summary>
	internal static bool HasStateOffset
	{
		get { return Address.组队状态偏移 > 0L; }
	}

	/// <summary>
	/// 按「角色结构 + 组队状态偏移 → 指针 → +32」读；读不到返回 -1。
	/// 走法与样本 TeamRoundThread.cs:543 一致。
	/// </summary>
	internal static int TeamStateByOffset()
	{
		long offset = Address.组队状态偏移;
		if (offset <= 0L)
		{
			return -1;
		}

		try
		{
			long role = Data.GetRolePointer();
			if (role <= 0x10000L)
			{
				return -1;
			}

			long pointer = DRV.Instance.ReadInt64(role + offset);
			if (pointer <= 0x10000L)
			{
				return -1;
			}

			return Normalize(DRV.Instance.ReadInt(pointer + 32));
		}
		catch (Exception)
		{
			return -1;
		}
	}

	/// <summary>两个来源取谁：链式读到了就用它，否则退回组队基址计数。纯函数，便于自测。</summary>
	internal static int Resolve(int byOffset, int byTeamBase)
	{
		return byOffset >= 0 ? byOffset : byTeamBase;
	}

	internal static int TeamSize()
	{
		try
		{
			return Resolve(TeamStateByOffset(), Normalize(Data.GetTeamNumberOfPeople()));
		}
		catch
		{
			return -1;
		}
	}

	/// <summary>队伍人数说明，纯函数，便于自测。</summary>
	internal static string DescribeCore(int n)
	{
		if (n < 0)
		{
			return "未知（读不到组队基址）";
		}

		return n <= 1 ? n + "人（自己单刷）" : n + "人（在队）";
	}

	/// <summary>读一次并给出说明，写日志用。</summary>
	internal static string Describe()
	{
		return DescribeCore(TeamSize());
	}

	/// <summary>
	/// 圆桌开着、又分到了票面，但自己其实没在队里 —— 这只可能是掉队/没进队/队伍刚解散。
	/// 只提示一次，避免每轮刷屏。
	/// </summary>
	internal static void WarnIfSoloWithGrant(int grantedTicket)
	{
		if (grantedTicket <= 0 || _soloWarned)
		{
			return;
		}

		if (TeamSize() > 1)
		{
			return;
		}

		_soloWarned = true;
		Log.ToMainWarning("圆桌分到票面 " + grantedTicket + "，但组队人数只有 " + TeamSize() +
			" 人（自己单刷）。会按票面挑票，但进图是单人，注意别把队伍跑散。");
	}

	/// <summary>测试与重连后复位一次性告警。</summary>
	internal static void ResetWarnings()
	{
		_soloWarned = false;
	}
}
