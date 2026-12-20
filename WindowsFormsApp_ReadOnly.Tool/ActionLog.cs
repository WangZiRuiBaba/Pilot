using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 动作级日志（排查调试用）
/// <para>目标：游戏自动化里的**每一个动作**都能在日志里找到一行记录，且**带上坐标**。</para>
/// <para>输出：程序目录 Logs\action_yyyyMMdd_HH.log（UTF-8，按小时切分，行内带毫秒时间、线程、序号）。</para>
/// <para>设计要点：</para>
/// <list type="bullet">
/// <item>输入类动作（点击/移动/按键/滚轮/拖拽）由 SimulatedKeyMouse 统一打点，屏幕坐标必带，地图坐标自动附加。</item>
/// <item>内存类动作（读/写）默认关闭（量太大），需要时把 AppConfig 的 ActionLogMemory 设为 true。</item>
/// <item>耗时用 using 作用域记录：using (ActionLog.Scope("线程", "搬砖一步")) { ... }</item>
/// </list>
/// </summary>
public static class ActionLog
{
	/// <summary>日志目录名（相对程序目录）</summary>
	public const string DirName = "Logs";

	/// <summary>
	/// lock。
	/// </summary>
	private static readonly object _lock = new object();

	/// <summary>
	/// uptime。
	/// </summary>
	private static readonly Stopwatch _uptime = Stopwatch.StartNew();

	/// <summary>
	/// writer。
	/// </summary>
	private static StreamWriter _writer;

	/// <summary>
	/// file路径。
	/// </summary>
	private static string _filePath = string.Empty;

	/// <summary>
	/// fileDay。
	/// </summary>
	private static string _fileDay = string.Empty;

	/// <summary>
	/// seq。
	/// </summary>
	private static long _seq;

	/// <summary>
	/// suppressDepth。
	/// </summary>
	private static int _suppressDepth;

	/// <summary>总开关（AppConfig: ActionLog）</summary>
	public static bool Enabled { get; set; } = true;

	/// <summary>是否把动作同步显示到界面日志（AppConfig: ActionLogUi）</summary>
	public static bool MirrorToUi { get; set; } = true;

	/// <summary>是否记录内存读写（AppConfig: ActionLogMemory，默认关）</summary>
	public static bool LogMemory { get; set; }

	/// <summary>是否在每条动作后附加当前角色地图坐标（由 Game 层注入读取器）</summary>
	public static bool WithGameCoord { get; set; } = true;

	/// <summary>
	/// 地图坐标提供者：返回当前角色所处的游戏内坐标；读不到返回 null。
	/// 由 Game 层在初始化时注入，避免 Tool 层直接依赖 DRV。
	/// </summary>
	public static Func<CoordinateType?> GameCoordProvider { get; set; }

	/// <summary>当前日志文件完整路径</summary>
	public static string CurrentFile
	{
		get
		{
			lock (_lock)
			{
				return _filePath;
			}
		}
	}

	/// <summary>从 AppConfig 读取开关并初始化日志目录</summary>
	public static void Init()
	{
		try
		{
			AppConfig instance = AppConfig.Instance;
			Enabled = instance.ReadValue("ActionLog", 1) != 0;
			MirrorToUi = instance.ReadValue("ActionLogUi", 1) != 0;
			LogMemory = instance.ReadValue("ActionLogMemory", 0) != 0;
			WithGameCoord = instance.ReadValue("ActionLogCoord", 1) != 0;
		}
		catch (Exception)
		{
			// 配置读不到时保持默认值，不能因为日志把主流程带崩
		}
		EnsureWriter();
		PurgeOldLogs(keepDays: 3);
		Step("ActionLog", "初始化", $"文件={CurrentFile} 内存日志={(LogMemory ? "开" : "关")} 坐标={(WithGameCoord ? "开" : "关")}");
	}

	/// <summary>
	/// 记录一个动作步骤（无坐标）
	/// </summary>
	/// <param name="module">模块名，如 输入 / 内存 / 搬砖 / 界面</param>
	/// <param name="action">动作名，如 点击 / 读取 / 切换线程</param>
	/// <param name="detail">附加信息（键值对式，建议用空格分隔）</param>
	public static void Step(string module, string action, string detail = null)
	{
		Write(module, action, detail, null, LogLevel.Info, mirror: true);
	}

	/// <summary>
	/// 记录带屏幕坐标的动作（点击/移动到/滚轮等）
	/// </summary>
	public static void At(string module, string action, int x, int y, string detail = null)
	{
		Write(module, action, detail, $"屏幕坐标=({x},{y})", LogLevel.Info, mirror: true);
	}

	/// <summary>
	/// 记录带起止坐标的动作（拖拽/滑动等）
	/// </summary>
	public static void FromTo(string module, string action, int x1, int y1, int x2, int y2, string detail = null)
	{
		Write(module, action, detail, $"屏幕坐标=({x1},{y1})->({x2},{y2})", LogLevel.Info, mirror: true);
	}

	/// <summary>
	/// 记录一条异常/失败动作（会以警告级别落盘并上界面）
	/// </summary>
	public static void Fail(string module, string action, string detail)
	{
		Write(module, action, detail, null, LogLevel.Warning, mirror: true);
	}

	/// <summary>
	/// 记录内存读写（受 <see cref="LogMemory"/> 控制；地址即内存"坐标"）
	/// </summary>
	/// <param name="module">模块名</param>
	/// <param name="action">动作，如 读取/写入</param>
	/// <param name="address">内存地址</param>
	/// <param name="value">读到的值或写入的值</param>
	/// <param name="write">true=写入</param>
	/// <param name="extra">附加信息（如 useCache、长度）</param>
	public static void Mem(string module, string action, long address, object value, bool write, string extra = null)
	{
		if (!LogMemory)
		{
			return;
		}
		string detail = $"内存坐标=0X{address:X} 值={value} {(write ? "写" : "读")}";
		if (!string.IsNullOrEmpty(extra))
		{
			detail += " " + extra;
		}
		Write(module, action, detail, null, LogLevel.Info, mirror: false);
	}

	/// <summary>
	/// 计时作用域：using (ActionLog.Scope("搬砖", "寻路一步")) { ... } 结束时记录耗时
	/// </summary>
	public static IDisposable Scope(string module, string action, string detail = null)
	{
		return new TimerScope(module, action, detail);
	}

	/// <summary>
	/// 临时抑制日志（避免日志自身触发的读内存动作被再次记录，防递归）
	/// </summary>
	public static IDisposable Suppress()
	{
		Interlocked.Increment(ref _suppressDepth);
		return new SuppressScope();
	}

	/// <summary>
	/// 强制把缓冲刷到磁盘
	/// </summary>
	public static void Flush()
	{
		lock (_lock)
		{
			try
			{
				_writer?.Flush();
			}
			catch (Exception)
			{
			}
		}
	}

	/// <summary>
	/// 写入。
	/// </summary>
	private static void Write(string module, string action, string detail, string coordText, LogLevel level, bool mirror)
	{
		if (!Enabled)
		{
			return;
		}
		if (Volatile.Read(ref _suppressDepth) > 0)
		{
			return;
		}
		string line = Compose(module, action, detail, coordText);
		lock (_lock)
		{
			try
			{
				EnsureWriterNoLock();
				_writer.WriteLine(line);
			}
			catch (Exception)
			{
			}
		}
		if (mirror && MirrorToUi)
		{
			try
			{
				Log.ToActive("🧭 " + module + " | " + action + " | " + detail + (coordText == null ? "" : " " + coordText), level);
			}
			catch (Exception)
			{
			}
		}
	}

	/// <summary>
	/// Compose。
	/// </summary>
	private static string Compose(string module, string action, string detail, string coordText)
	{
		long seq = Interlocked.Increment(ref _seq);
		string coord = coordText;
		if (coord == null && WithGameCoord)
		{
			coord = TryGameCoord();
		}
		StringBuilder sb = new StringBuilder(160);
		sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		sb.Append(" [T").Append(Thread.CurrentThread.ManagedThreadId.ToString("00"));
		sb.Append(" #").Append(seq.ToString("D6"));
		sb.Append(" +").Append(_uptime.ElapsedMilliseconds).Append("ms] ");
		sb.Append(module).Append(" | ").Append(action).Append(" | ");
		if (!string.IsNullOrEmpty(detail))
		{
			sb.Append(detail);
		}
		if (!string.IsNullOrEmpty(coord))
		{
			if (!string.IsNullOrEmpty(detail))
			{
				sb.Append(' ');
			}
			sb.Append(coord);
		}
		return sb.ToString();
	}

	/// <summary>
	/// 读取当前角色地图坐标（带递归保护：读坐标本身产生的内存日志会被抑制）
	/// 250ms 内复用上次结果：日志一多，每条都穿一遍角色坐标链，光这一项就能吃掉大半天时间片。
	/// </summary>
	private static string TryGameCoord()
	{
		long now = DateTime.Now.Ticks;
		string cached = _coordTextCache;
		if (cached != null && now - _coordTextAt < TimeSpan.TicksPerMillisecond * 250L)
		{
			return cached;
		}
		Func<CoordinateType?> provider = GameCoordProvider;
		if (provider == null)
		{
			return null;
		}
		try
		{
			using (Suppress())
			{
				CoordinateType? coordinateType = provider();
				if (!coordinateType.HasValue)
				{
					return null;
				}
				CoordinateType value = coordinateType.GetValueOrDefault();
				if (value.X == 0 && value.Y == 0)
				{
					return null;
				}
				string text = $"地图坐标=({value.X},{value.Y})";
				_coordTextCache = text;
				_coordTextAt = now;
				return text;
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>坐标文本缓存（见 <see cref="TryGameCoord"/>）。</summary>
	private static string _coordTextCache;

	private static long _coordTextAt;

	/// <summary>
	/// 确保写入r。
	/// </summary>
	private static void EnsureWriter()
	{
		lock (_lock)
		{
			EnsureWriterNoLock();
		}
	}

	/// <summary>
	/// 清理超过保留天数的历史动作日志（默认保留 3 天，避免 Logs 目录无限膨胀）
	/// </summary>
	private static void PurgeOldLogs(int keepDays)
	{
		try
		{
			string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DirName);
			if (!Directory.Exists(dir))
			{
				return;
			}
			DateTime limit = DateTime.Now.AddDays(-keepDays);
			string[] files = Directory.GetFiles(dir, "action_*.log");
			int removed = 0;
			foreach (string file in files)
			{
				try
				{
					if (File.GetLastWriteTime(file) < limit)
					{
						File.Delete(file);
						removed++;
					}
				}
				catch (Exception)
				{
				}
			}
			if (removed > 0)
			{
				Step("ActionLog", "清理历史日志", $"删除={removed} 保留天数={keepDays}");
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>必须在持有 _lock 的情况下调用</summary>
	private static void EnsureWriterNoLock()
	{
		string day = DateTime.Now.ToString("yyyyMMdd_HH");
		if (_writer != null && _fileDay == day)
		{
			return;
		}
		try
		{
			_writer?.Flush();
			_writer?.Dispose();
		}
		catch (Exception)
		{
		}
		_writer = null;
		try
		{
			string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DirName);
			Directory.CreateDirectory(dir);
			_filePath = Path.Combine(dir, "action_" + day + ".log");
			FileStream stream = new FileStream(_filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			_writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			_writer.AutoFlush = true;
			_fileDay = day;
		}
		catch (Exception)
		{
			_writer = null;
		}
	}

	/// <summary>计时作用域实现</summary>
	private sealed class TimerScope : IDisposable
	{
		/// <summary>
		/// module。
		/// </summary>
		private readonly string _module;

		/// <summary>
		/// action。
		/// </summary>
		private readonly string _action;

		/// <summary>
		/// detail。
		/// </summary>
		private readonly string _detail;

		/// <summary>
		/// watch。
		/// </summary>
		private readonly Stopwatch _watch = Stopwatch.StartNew();

		public TimerScope(string module, string action, string detail)
		{
			_module = module;
			_action = action;
			_detail = detail;
		}

		/// <summary>
		/// 释放。
		/// </summary>
		public void Dispose()
		{
			_watch.Stop();
			string detail = _detail;
			string cost = $"耗时={_watch.ElapsedMilliseconds}ms";
			detail = string.IsNullOrEmpty(detail) ? cost : detail + " " + cost;
			Write(_module, _action, detail, null, LogLevel.Info, mirror: false);
		}
	}

	/// <summary>抑制作用域实现</summary>
	private sealed class SuppressScope : IDisposable
	{
		/// <summary>
		/// disposed。
		/// </summary>
		private bool _disposed;

		/// <summary>
		/// 释放。
		/// </summary>
		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
				Interlocked.Decrement(ref _suppressDepth);
			}
		}
	}
}
