using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 性能探针：每 5 秒把「轮数 / 各段耗时 p50·p95 / DMA 读次数与平均延迟」打一行日志。
/// 用途是别再靠猜判断卡顿来自读数、日志还是处理逻辑。
/// </summary>
internal static class PerfProbe
{
	private const int WindowMs = 5000;

	private const int MaxSamples = 8192;

	private static readonly object _lock = new object();

	private static readonly Dictionary<string, List<double>> _samples = new Dictionary<string, List<double>>();

	private static int _ticks;

	private static long _lastDump = Stopwatch.GetTimestamp();

	/// <summary>开始计时。</summary>
	public static long Begin()
	{
		return Stopwatch.GetTimestamp();
	}

	/// <summary>从开始时刻到现在过了多少毫秒（不记录样本，用于空转节流判断）。</summary>
	public static double LastElapsedMs(long startTimestamp)
	{
		return ToMs(Stopwatch.GetTimestamp() - startTimestamp);
	}

	/// <summary>记录某一段耗时。</summary>
	public static void Add(string key, long startTimestamp)
	{
		double ms = ToMs(Stopwatch.GetTimestamp() - startTimestamp);
		lock (_lock)
		{
			if (!_samples.TryGetValue(key, out List<double> list))
			{
				list = new List<double>(2048);
				_samples[key] = list;
			}
			if (list.Count < MaxSamples)
			{
				list.Add(ms);
			}
		}
	}

	/// <summary>累加一轮。</summary>
	public static void CountTick()
	{
		lock (_lock)
		{
			_ticks++;
		}
	}

	/// <summary>到点就落地一行统计。</summary>
	public static void FlushIfDue()
	{
		long now = Stopwatch.GetTimestamp();
		if (ToMs(now - _lastDump) < (double)WindowMs)
		{
			return;
		}
		int ticks;
		Dictionary<string, List<double>> copy;
		lock (_lock)
		{
			ticks = _ticks;
			_ticks = 0;
			copy = new Dictionary<string, List<double>>(_samples);
			_samples.Clear();
		}
		_lastDump = now;
		long readTicks;
		long reads = ReadStats.TakeAndReset(out readTicks);
		StringBuilder sb = new StringBuilder(220);
		sb.Append("轮数=").Append(ticks);
		foreach (KeyValuePair<string, List<double>> pair in copy)
		{
			List<double> list = pair.Value;
			if (list.Count == 0)
			{
				continue;
			}
			list.Sort();
			double p50 = list[list.Count / 2];
			double p95 = list[Math.Min(list.Count - 1, (int)(list.Count * 0.95))];
			sb.Append(' ').Append(pair.Key).Append(":p50=").Append(p50.ToString("F1")).Append("/p95=").Append(p95.ToString("F1"));
		}
		sb.Append(" DMA读=").Append(reads);
		if (reads > 0L)
		{
			sb.Append(" 平均=").Append(ToMs(readTicks / reads).ToString("F2")).Append("ms");
		}
		ActionLog.Step("性能", "5s统计", sb.ToString());
	}

	private static double ToMs(long stopwatchTicks)
	{
		return (double)stopwatchTicks * 1000.0 / (double)Stopwatch.Frequency;
	}
}
