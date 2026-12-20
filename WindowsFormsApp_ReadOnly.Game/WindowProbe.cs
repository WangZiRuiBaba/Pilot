using System;
using System.Collections.Generic;
using System.Reflection;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 窗口表探针：一次整表读出「当前有实例的窗口编号」，并把随风表里认识的编号翻译成中文。
/// </summary>
/// <remarks>
/// 为什么要它：样本团队功能缺的四个键（组队申请窗口 / 队伍信息窗口 / 未央创建队伍窗口 / 组队申请切换频道）
/// 全都只被 <c>GameStateReader.IsFromWindowCount(id)</c> 当谓词用 —— 也就是说缺的不是机制，是这四个编号。
/// Pilot 的窗口表按编号直接索引（<see cref="Data.IsOpenWindows"/>），所以整表扫一遍、减去已知编号，
/// 剩下的未知编号就是「屏幕上开着、但随风表还没登记」的窗口，现场开一次组队界面就能捞到。
///
/// 表结构：<c>table = R64(商店基址)</c>，每槽 24 字节，列表头 start/end 在 <c>+窗口数量</c> / <c>+窗口数量+8</c>。
/// </remarks>
internal static class WindowProbe
{
	/// <summary>窗口表槽位大小（字节）。</summary>
	internal const int SlotSize = 24;

	/// <summary>窗口编号上限（编号即槽位下标，随风表最大到 0xFFFF）。</summary>
	internal const int SlotCount = 0x10000;

	/// <summary>指针下限：小于它的 start 一定不是有效堆指针（判断"空槽"用）。</summary>
	internal const long MinValidPointer = 0x10000L;

	/// <summary>
	/// 纯解析：从整表原始字节里挑出有实例的编号。不读内存，便于自测。
	/// </summary>
	/// <param name="buffer">从表基址开始读到的原始字节（长度需 ≥ 槽位所需）。</param>
	/// <param name="listOffset">列表头偏移，即 <c>Address.窗口数量</c>。</param>
	/// <param name="slotSize">槽位大小，默认 24。</param>
	internal static List<int> ParseOpenIds(byte[] buffer, int listOffset, int slotSize)
	{
		List<int> ids = new List<int>();
		if (buffer == null || buffer.Length <= 0 || slotSize <= 0)
		{
			return ids;
		}

		int slots = buffer.Length / slotSize;
		if (slots > SlotCount)
		{
			slots = SlotCount;
		}

		for (int id = 1; id < slots; id++)
		{
			int at = id * slotSize + listOffset;
			if (at < 0 || at + 16 > buffer.Length)
			{
				break;
			}

			long start = BitConverter.ToInt64(buffer, at);
			long end = BitConverter.ToInt64(buffer, at + 8);
			if (start > MinValidPointer && end > start)
			{
				ids.Add(id);
			}
		}

		return ids;
	}

	/// <summary>随风表里所有「窗口/界面/分页」类编号 → 中文名。未加载地址表时返回空表。</summary>
	internal static Dictionary<int, string> KnownIds()
	{
		Dictionary<int, string> known = new Dictionary<int, string>();
		foreach (FieldInfo field in typeof(Address).GetFields(BindingFlags.Public | BindingFlags.Static))
		{
			if (field.FieldType != typeof(long))
			{
				continue;
			}

			string name = field.Name;
			if (name.IndexOf("窗口", StringComparison.Ordinal) < 0 &&
				name.IndexOf("界面", StringComparison.Ordinal) < 0 &&
				name.IndexOf("分页", StringComparison.Ordinal) < 0 &&
				!name.EndsWith("ID", StringComparison.Ordinal))
			{
				continue;
			}

			long value = (long)field.GetValue(null);
			if (value <= 0L || value > SlotCount)
			{
				continue;
			}

			int id = (int)value;
			if (!known.ContainsKey(id))
			{
				known.Add(id, name);
			}
		}

		return known;
	}

	/// <summary>开着的窗口里，随风表还没有登记的编号。</summary>
	internal static List<int> UnknownIds(IEnumerable<int> openIds, IDictionary<int, string> known)
	{
		List<int> unknown = new List<int>();
		if (openIds == null)
		{
			return unknown;
		}

		foreach (int id in openIds)
		{
			if (known == null || !known.ContainsKey(id))
			{
				unknown.Add(id);
			}
		}

		return unknown;
	}

	/// <summary>编号的显示名：认识的写中文，不认识的标「未知」。</summary>
	internal static string Describe(int id, IDictionary<int, string> known)
	{
		if (known != null && known.TryGetValue(id, out string name))
		{
			return name + "(0x" + id.ToString("X") + ")";
		}

		return "未知(0x" + id.ToString("X") + ")";
	}

	/// <summary>整表读一次并解析出有实例的编号。<paramref name="detail"/> 带回可读诊断。</summary>
	internal static List<int> ScanOpenIds(out string detail)
	{
		detail = null;
		try
		{
			long table = DRV.Instance.ReadInt64(Address.商店基址);
			if (table <= MinValidPointer)
			{
				detail = "窗口表基址为 0（没进游戏，或地址表没加载）";
				return new List<int>();
			}

			int offset = (int)Address.窗口数量;
			int size = SlotCount * SlotSize + offset + 16;
			byte[] buffer = DRV.Instance.ReadBytes(table, size);
			if (buffer == null || buffer.Length < SlotSize * 2)
			{
				detail = "窗口表读取失败，返回长度=" + (buffer == null ? 0 : buffer.Length) + "，期望=" + size;
				return new List<int>();
			}

			detail = "表基址=0X" + table.ToString("X") + " 读到=" + buffer.Length + " 字节 列表头偏移=0X" + offset.ToString("X");
			return ParseOpenIds(buffer, offset, SlotSize);
		}
		catch (Exception ex)
		{
			detail = "扫描异常: " + ex.Message;
			return new List<int>();
		}
	}

	/// <summary>
	/// W54：整表读一次后逐个读「打开窗口的标题文本」（按窗口编号升序，最多 <paramref name="maxWindows"/> 个候选）。
	/// 标题取自 <c>win + Address.窗口标题</c>（W51 探针同款：<c>ReadString(win + 0x38)</c>）。
	/// <paramref name="scanOk"/> = false 表示标题扫描不可用（地址表未加载 / 窗口表读失败 / 异常），调用方应回退到窗口 ID 检测。
	/// 槽位 start 指向窗口指针数组，第一个元素即窗口对象（与 <see cref="Data.GetwindowPrt"/> 等价，但复用同一次表读取，省掉逐窗口重读表）。
	/// </summary>
	internal static List<KeyValuePair<int, string>> ScanOpenTitles(int maxWindows, out string detail, out bool scanOk)
	{
		detail = null;
		scanOk = false;
		List<KeyValuePair<int, string>> result = new List<KeyValuePair<int, string>>();
		try
		{
			if (Address.商店基址 <= 0L || Address.窗口数量 <= 0L || Address.窗口标题 <= 0L)
			{
				detail = "窗口表/窗口标题偏移未加载（商店基址=0X" + Address.商店基址.ToString("X") + " 窗口数量=0X" + Address.窗口数量.ToString("X") + " 窗口标题=0X" + Address.窗口标题.ToString("X") + "）";
				return result;
			}

			long table = DRV.Instance.ReadInt64(Address.商店基址);
			if (table <= MinValidPointer)
			{
				detail = "窗口表基址为 0（没进游戏，或地址表没加载）";
				return result;
			}

			int offset = (int)Address.窗口数量;
			int size = SlotCount * SlotSize + offset + 16;
			byte[] buffer = DRV.Instance.ReadBytes(table, size);
			if (buffer == null || buffer.Length < SlotSize * 2)
			{
				detail = "窗口表读取失败，返回长度=" + (buffer == null ? 0 : buffer.Length) + "，期望=" + size;
				return result;
			}

			scanOk = true;
			List<int> open = ParseOpenIds(buffer, offset, SlotSize);
			int scanned = 0;
			foreach (int id in open)
			{
				if (scanned >= maxWindows)
				{
					break;
				}
				int at = id * SlotSize + offset;
				if (at < 0 || at + 8 > buffer.Length)
				{
					break;
				}
				long start = BitConverter.ToInt64(buffer, at);
				if (start <= MinValidPointer)
				{
					continue;
				}
				scanned++;
				try
				{
					long win = DRV.Instance.ReadInt64(start);
					if (win <= MinValidPointer)
					{
						continue;
					}
					string title = DRV.Instance.ReadString(win + Address.窗口标题, 66, false);
					if (!string.IsNullOrEmpty(title))
					{
						result.Add(new KeyValuePair<int, string>(id, title));
					}
				}
				catch
				{
					// 单个窗口读标题失败不影响其它窗口
				}
			}

			detail = "表基址=0X" + table.ToString("X") + " 打开=" + open.Count + " 读标题=" + scanned + " 有标题=" + result.Count + " 上限=" + maxWindows;
			return result;
		}
		catch (Exception ex)
		{
			detail = "标题扫描异常: " + ex.Message;
			scanOk = false;
			result.Clear();
			return result;
		}
	}
}
