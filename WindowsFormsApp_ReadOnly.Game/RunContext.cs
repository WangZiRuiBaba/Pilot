using System;
using System.Diagnostics;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>刷图模式。与 <see cref="Global.g_ThreadID"/> 的 0/1/2 对齐。</summary>
internal enum RunMode
{
	Bt = 0,
	Jq = 1,
	Wy = 2,
}

/// <summary>一局副本里会变的进度。进程内只有一份。</summary>
internal sealed class DungeonRun
{
	public bool IsFirstRoom;
	public bool IsLastRoom;
	public bool BossSkillUsed;
	public int MapCode;
	public string MapName = string.Empty;
	public int PassDirection = -1;
	public bool ItemSkills;

	public void Reset()
	{
		IsFirstRoom = false;
		IsLastRoom = false;
		BossSkillUsed = false;
		MapCode = 0;
		MapName = string.Empty;
		PassDirection = -1;
		ItemSkills = false;
	}
}

/// <summary>副本超时用单调时钟。改系统时间不影响已经开始的计时。</summary>
internal sealed class RunClock
{
	readonly Stopwatch _clock = Stopwatch.StartNew();
	long _roleMark;
	long _roomMark;
	long _runMark;

	public void MarkRole()
	{
		_roleMark = _clock.ElapsedMilliseconds;
	}

	public void MarkRoom()
	{
		_roomMark = _clock.ElapsedMilliseconds;
	}

	public void MarkRun()
	{
		_runMark = _clock.ElapsedMilliseconds;
	}

	public void MarkAll()
	{
		MarkRole();
		MarkRoom();
		MarkRun();
	}

	public double RoleElapsedSeconds => (_clock.ElapsedMilliseconds - _roleMark) / 1000.0;

	public double RoomElapsedSeconds => (_clock.ElapsedMilliseconds - _roomMark) / 1000.0;

	public double RunElapsedSeconds => (_clock.ElapsedMilliseconds - _runMark) / 1000.0;

	/// <summary>给仍按 DateTime 相减的旧代码。结果与 <see cref="RoleElapsedSeconds"/> 一致。</summary>
	public DateTime RoleTime => DateTime.Now.AddMilliseconds(-(_clock.ElapsedMilliseconds - _roleMark));

	public DateTime RoomTime => DateTime.Now.AddMilliseconds(-(_clock.ElapsedMilliseconds - _roomMark));

	public DateTime RunTime => DateTime.Now.AddMilliseconds(-(_clock.ElapsedMilliseconds - _runMark));
}

/// <summary>一次领航进程里的当前局。多角色是再开一个 Pilot，这里不做并行。</summary>
internal sealed class RunContext
{
	public static readonly RunContext Current = new RunContext();

	public DungeonRun Run { get; } = new DungeonRun();

	public RunClock Clock { get; } = new RunClock();

	public DungeonRunLoop Loop { get; set; }

	public void BeginSession()
	{
		Run.Reset();
		Clock.MarkAll();
	}
}
