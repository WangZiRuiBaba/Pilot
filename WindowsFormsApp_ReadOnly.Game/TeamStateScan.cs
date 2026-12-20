using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>扫描出来的一个「疑似组队状态」槽位：偏移 + 取到的值。</summary>
internal struct TeamStateSlot
{
	/// <summary>相对角色结构的字节偏移。</summary>
	public long Offset;

	/// <summary>按「指针 + 32」取到的 4 字节值。</summary>
	public int Value;
}

/// <summary>
/// 组队状态偏移的候选扫描器。
/// </summary>
/// <remarks>
/// 样本 `TeamRoundThread.cs:543` 的取法是 <c>ReadInt32(ReadInt64(ReadInt64(OffCharBase2) + 组队状态偏移) + 32)</c>，
/// 也就是「角色结构 + 偏移 → 指针 → +32 → int」。随风表里没有这个偏移，样本自己也有 <c>? 11 : 0</c> 的兜底，
/// 所以这里不猜值，只**列出所有形状对得上的槽位**，由真机在组队前后各跑一次、差分出真正的那个。
/// </remarks>
internal static class TeamStateScan
{
	/// <summary>扫描窗口大小：角色结构前 8 KB。</summary>
	internal const int ScanSize = 0x2000;

	/// <summary>槽位步长（4 字节对齐，覆盖 int 字段）。</summary>
	internal const int Stride = 4;

	/// <summary>低于此值不当作指针（用户态地址下限）。</summary>
	internal const long MinPointer = 0x10000L;

	/// <summary>高于此值不当作指针（用户态地址上限）。</summary>
	internal const long MaxPointer = 0x7FFFFFFF_FFFFL;

	/// <summary>样本里状态值的合理区间（0=无队伍、1..4=队伍人数、11=申请中）。扫描时放宽到 -1..64。</summary>
	internal const int MinValue = -1;

	/// <summary>同上。</summary>
	internal const int MaxValue = 64;

	/// <summary>指针末尾再偏移多少字节取值（样本是 +32）。</summary>
	internal const int ValueDelta = 32;

	/// <summary>
	/// 纯解析：从角色结构的原始字节里挑出「槽位是合理指针、且指针+32 处的 int 落在区间内」的候选。
	/// </summary>
	/// <param name="buffer">角色结构字节。</param>
	/// <param name="stride">槽位步长。</param>
	/// <param name="readAt">给定绝对地址读 int32；测试时可注入。</param>
	internal static List<TeamStateSlot> Parse(byte[] buffer, int stride, Func<long, int> readAt)
	{
		List<TeamStateSlot> list = new List<TeamStateSlot>();
		if (buffer == null || buffer.Length < 8 || stride < 4 || readAt == null)
		{
			return list;
		}

		for (long off = 0L; off + 8L <= buffer.LongLength; off += stride)
		{
			long ptr = BitConverter.ToInt64(buffer, (int)off);
			if (ptr < MinPointer || ptr > MaxPointer || (ptr & 3L) != 0L)
			{
				continue;
			}

			int value;
			try
			{
				value = readAt(ptr + ValueDelta);
			}
			catch (Exception)
			{
				continue;
			}

			if (value < MinValue || value > MaxValue)
			{
				continue;
			}

			list.Add(new TeamStateSlot { Offset = off, Value = value });
		}

		return list;
	}

	/// <summary>真机扫描：读角色结构 → <see cref="Parse"/>。失败时 detail 说明原因。</summary>
	internal static List<TeamStateSlot> Scan(out string detail)
	{
		detail = string.Empty;
		long rolePtr = Data.GetRolePointer();
		if (rolePtr <= MinPointer)
		{
			detail = "人物基址读不到（不在城镇/角色未加载）";
			return new List<TeamStateSlot>();
		}

		byte[] buffer;
		try
		{
			buffer = DRV.Instance.ReadBytes(rolePtr, ScanSize);
		}
		catch (Exception ex)
		{
			detail = "ReadBytes 失败：" + ex.Message;
			return new List<TeamStateSlot>();
		}

		if (buffer == null || buffer.Length < 8)
		{
			detail = "ReadBytes 返回空（rolePtr=0X" + rolePtr.ToString("X") + "）";
			return new List<TeamStateSlot>();
		}

		List<TeamStateSlot> list = Parse(buffer, Stride, addr => DRV.Instance.ReadInt(addr));
		detail = $"rolePtr=0X{rolePtr:X} 读入={buffer.Length} 字节 候选={list.Count}";
		return list;
	}

	/// <summary>把一次扫描写盘（文件名带时间戳），供组队前后差分。</summary>
	internal static string Save(List<TeamStateSlot> slots, string directory)
	{
		string name = "teamstate_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".txt";
		string path = Path.Combine(directory ?? ".", name);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("# " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " 候选数=" + slots.Count);
		foreach (TeamStateSlot slot in slots)
		{
			sb.AppendLine("0X" + slot.Offset.ToString("X") + " = " + slot.Value);
		}

		File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
		return path;
	}

	/// <summary>读一份扫描结果文本 → 偏移与值的字典（解析失败的行忽略）。</summary>
	internal static Dictionary<long, int> ParseDump(string text)
	{
		Dictionary<long, int> dict = new Dictionary<long, int>();
		if (string.IsNullOrEmpty(text))
		{
			return dict;
		}

		foreach (string raw in text.Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			int eq = line.IndexOf('=');
			if (eq <= 0)
			{
				continue;
			}

			string left = line.Substring(0, eq).Trim();
			string right = line.Substring(eq + 1).Trim();
			if (!left.StartsWith("0X", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			long off;
			int value;
			if (long.TryParse(left.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out off) &&
				int.TryParse(right, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
			{
				dict[off] = value;
			}
		}

		return dict;
	}

	/// <summary>差分两份扫描：返回「值变了 / 新出现 / 消失了」的可读行。</summary>
	internal static List<string> Diff(Dictionary<long, int> before, Dictionary<long, int> after)
	{
		List<string> lines = new List<string>();
		if (before == null || after == null)
		{
			return lines;
		}

		List<long> offsets = new List<long>(after.Keys);
		foreach (long key in before.Keys)
		{
			if (!after.ContainsKey(key))
			{
				offsets.Add(key);
			}
		}

		offsets.Sort();
		foreach (long off in offsets)
		{
			bool inBefore = before.TryGetValue(off, out int oldValue);
			bool inAfter = after.TryGetValue(off, out int newValue);
			if (inBefore && inAfter)
			{
				if (oldValue != newValue)
				{
					lines.Add($"值变化 0X{off:X}: {oldValue} → {newValue}");
				}
			}
			else if (inAfter)
			{
				lines.Add($"新出现 0X{off:X}: {newValue}");
			}
			else
			{
				lines.Add($"消失   0X{off:X}: 原 {oldValue}");
			}
		}

		return lines;
	}
}
