using System.Text;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>四个团队窗口键的槽位。</summary>
internal enum TeamWindowSlot
{
	/// <summary>组队申请界面。</summary>
	Apply = 0,

	/// <summary>队伍信息面板（自己建队后）。</summary>
	Info = 1,

	/// <summary>未央创建队伍界面。</summary>
	Weiyang = 2,

	/// <summary>组队申请里的「切换频道」。</summary>
	SwitchChannel = 3
}

/// <summary>
/// 团队四键的读口：编号未配置时一律返回 false，让上层逻辑自然降级，不抛不炸。
/// </summary>
/// <remarks>
/// 编号来自随风表（同名行）。抓编号用 <c>Pilot.exe --scan-windows</c>；
/// 流程见 产物/对齐/窗口ID抓取.md。占位期间 <see cref="ConfiguredCount"/> 为 0，
/// 所有调用点行为与改动前完全一致。
/// </remarks>
internal static class TeamWindowKeys
{
	/// <summary>槽位对应的编号；未配置为 0。</summary>
	internal static long IdOf(TeamWindowSlot slot)
	{
		switch (slot)
		{
			case TeamWindowSlot.Apply:
				return Address.组队申请窗口;
			case TeamWindowSlot.Info:
				return Address.队伍信息窗口;
			case TeamWindowSlot.Weiyang:
				return Address.未央创建队伍窗口;
			case TeamWindowSlot.SwitchChannel:
				return Address.组队申请切换频道;
			default:
				return 0L;
		}
	}

	/// <summary>该槽位是否已配置编号。</summary>
	internal static bool IsConfigured(TeamWindowSlot slot)
	{
		return IdOf(slot) > 0L;
	}

	/// <summary>已配置的槽位数（0..4）。</summary>
	internal static int ConfiguredCount
	{
		get
		{
			int count = 0;
			foreach (TeamWindowSlot slot in new[]
			{
				TeamWindowSlot.Apply,
				TeamWindowSlot.Info,
				TeamWindowSlot.Weiyang,
				TeamWindowSlot.SwitchChannel
			})
			{
				if (IsConfigured(slot))
				{
					count++;
				}
			}

			return count;
		}
	}

	/// <summary>该槽位对应窗口是否开着；编号未配置直接 false。</summary>
	internal static bool IsOpen(TeamWindowSlot slot)
	{
		long id = IdOf(slot);
		return id > 0L && Data.IsOpenWindows(id);
	}

	/// <summary>四个槽位的可读状态串，写日志用。</summary>
	internal static string DescribeAll()
	{
		StringBuilder sb = new StringBuilder();
		AppendSlot(sb, TeamWindowSlot.Apply, "组队申请");
		AppendSlot(sb, TeamWindowSlot.Info, "队伍信息");
		AppendSlot(sb, TeamWindowSlot.Weiyang, "未央建队");
		AppendSlot(sb, TeamWindowSlot.SwitchChannel, "切换频道");
		return sb.ToString();
	}

	private static void AppendSlot(StringBuilder sb, TeamWindowSlot slot, string label)
	{
		long id = IdOf(slot);
		if (sb.Length > 0)
		{
			sb.Append("  ");
		}

		sb.Append(label).Append('=');
		sb.Append(id > 0L ? "0X" + id.ToString("X") : "未配置");
	}
}
