using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>读内存门面。指针为 0 或过小视为这次读取失败，并打 <see cref="RunEvents.OnAbnormal"/>。</summary>
internal static class GameMemory
{
	public static bool TryReadInt64(long address, out long value, string key, bool useCache = false)
	{
		value = 0L;
		if (address == 0L)
		{
			RunEvents.OnAbnormal("读地址为0", key);
			return false;
		}
		value = DRV.Instance.ReadInt64(address, useCache);
		return true;
	}

	public static bool TryReadInt32(long address, out int value, string key, bool useCache = false)
	{
		value = 0;
		if (address == 0L)
		{
			RunEvents.OnAbnormal("读地址为0", key);
			return false;
		}
		value = DRV.Instance.ReadInt(address, useCache);
		return true;
	}

	public static bool TryReadPointer(long address, out long value, string key, bool useCache = false)
	{
		value = 0L;
		if (!TryReadInt64(address, out long raw, key, useCache))
		{
			return false;
		}
		if (raw <= 0x10000L)
		{
			RunEvents.OnAbnormal("指针读取失败", key + "=0X" + raw.ToString("X"));
			return false;
		}
		value = raw;
		return true;
	}
}
