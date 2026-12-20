using System.Diagnostics;
using System.Threading;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// DMA 读取计数与耗时累计，供性能探针统计「每秒读多少次、每次多少毫秒」。
/// 只在 <see cref="OptimizedMemoryReader.TryReadBytes"/> 这一处埋点，开销约 20ns/次。
/// </summary>
public static class ReadStats
{
	private static long _count;
	private static long _ticks;

	/// <summary>记录一次读取（传入 QPC 起始戳）。</summary>
	public static void Record(long startTimestamp)
	{
		Interlocked.Increment(ref _count);
		Interlocked.Add(ref _ticks, Stopwatch.GetTimestamp() - startTimestamp);
	}

	/// <summary>取走本统计窗口的读次数，并以 out 返回累计耗时（QPC tick）。</summary>
	public static long TakeAndReset(out long ticks)
	{
		ticks = Interlocked.Exchange(ref _ticks, 0L);
		return Interlocked.Exchange(ref _count, 0L);
	}
}
