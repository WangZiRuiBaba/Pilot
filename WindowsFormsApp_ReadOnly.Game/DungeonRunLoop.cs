using System;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>副本内优先级只写一次。三种模式只覆盖超时、进本钩子和档案。</summary>
internal abstract class DungeonRunLoop
{
	public abstract string LogName { get; }

	public abstract RunMode Mode { get; }

	protected abstract int RoomTimeoutMs { get; }

	protected abstract bool HasDungeonTimeout { get; }

	/// <summary>上次「本轮判定」打印的游戏状态，以及打印时刻（只用于日志节流）。</summary>
	private int _lastStatus = int.MinValue;

	private DateTime _lastStatusAt = DateTime.MinValue;

	/// <summary>上次「副本判定」的怪物/物品指针与时刻（只用于日志节流）。</summary>
	private long _lastMonsterPtr = long.MinValue;

	private long _lastGoodsPtr = long.MinValue;

	private DateTime _lastDungeonLogAt = DateTime.MinValue;

	/// <summary>上次打过「动作=打怪」日志的目标（只用于日志节流）。</summary>
	private long _lastEngagedMonsterPtr = long.MinValue;

	protected abstract FightProfile Profile { get; }

	protected abstract IMonsterSelector Monsters { get; }

	public void Tick(CancellationToken token)
	{
		Global.g_WorkThread = true;
		long t0 = PerfProbe.Begin();
		int gameStatus = Data.GetGameStatus();
		PerfProbe.Add("读状态", t0);
		// 「本轮判定」以前每轮一行：30ms 一轮就是每秒 30 行，每行都要读一次坐标 + 刷盘 + 镜像到 UI。
		// 现在状态没变就 1s 才打一行。
		if (gameStatus != _lastStatus || (DateTime.Now - _lastStatusAt).TotalMilliseconds >= 1000.0)
		{
			ActionLog.Step(LogName, "本轮判定", "游戏状态=" + gameStatus + GameStatusText(gameStatus));
			_lastStatus = gameStatus;
			_lastStatusAt = DateTime.Now;
		}
		long t1 = PerfProbe.Begin();
		// 变速续写：游戏每帧会把移速常量写回，样本是在坐标等待循环里每轮补写一次。
		// 这里放在状态机每轮最前，内部按 200ms 节流，未开启时是零成本空转。
		SpeedHack.Tick();
		GameStateTable.Resolve(gameStatus).Handle(token, Mode);
		PerfProbe.Add("处理", t1);
		PerfProbe.Add("整轮", t0);
		PerfProbe.CountTick();
		PerfProbe.FlushIfDue();
		// 空转节流：没有活干的窗口原来能跑到 1400+ 轮/5s（处理 p50=0.6ms），
		// 主线程 100% 抢 CPU 会和游戏渲染打架，手感发飘。整轮不到 5ms 就歇 5ms。
		if (PerfProbe.LastElapsedMs(t0) < 5.0)
		{
			Thread.Sleep(5);
		}
	}

	public void OnInDungeon(CancellationToken token)
	{
		BeforeDungeonTick(token);
		if (Data.ShouldEnterPassGameFlow())
		{
			ActionLog.Step(LogName, "动作=处理通关");
			PassGame(token);
			return;
		}

		long monsterPointer;
		Monsters.TryGet(out monsterPointer);
		long goodsPointer = General.GetGoodsPointer();
		// 同理：指针没变就 800ms 才打一行，别每轮都读坐标刷盘
		if (monsterPointer != _lastMonsterPtr || goodsPointer != _lastGoodsPtr
			|| (DateTime.Now - _lastDungeonLogAt).TotalMilliseconds >= 800.0)
		{
			ActionLog.Step(LogName, "副本判定", "怪物指针=0X" + monsterPointer.ToString("X")
			+ " 物品指针=0X" + goodsPointer.ToString("X")
			+ " 首房=" + Global.g_IsFirstRoom
			+ " 角色空闲=" + (int)RunContext.Current.Clock.RoleElapsedSeconds + "s"
			+ " 房间用时=" + (int)RunContext.Current.Clock.RoomElapsedSeconds + "s");
			_lastMonsterPtr = monsterPointer;
			_lastGoodsPtr = goodsPointer;
			_lastDungeonLogAt = DateTime.Now;
		}

		if (!Global.g_IsFirstRoom)
		{
			ActionLog.Step(LogName, "动作=首房初始化");
			EnterFirstRoom(token);
			return;
		}
		if (HasDungeonTimeout && RunContext.Current.Clock.RunElapsedSeconds > Config.g_DungeonTimeoutSec)
		{
			ActionLog.Step(LogName, "动作=副本超时回城");
			General.DungeonRunTimeoutReturnTown(token, Config.g_DungeonTimeoutSec, resetTimerOnLongMaps: true);
			return;
		}
		// 先战斗/捡物/过门，再超时兜底。否则门已开、人站 2s 会先进 RoleTimeOut（剧情=右下方向键），永远走不到 PassRoom。
		if (monsterPointer > 0)
		{
			if (monsterPointer != _lastEngagedMonsterPtr)
			{
				ActionLog.Step(LogName, "动作=打怪", "怪物指针=0X" + monsterPointer.ToString("X"));
				_lastEngagedMonsterPtr = monsterPointer;
			}
			HandleFight.Engage(monsterPointer, Profile);
			return;
		}
		if (goodsPointer > 0)
		{
			ActionLog.Step(LogName, "动作=拾取物品", "物品指针=0X" + goodsPointer.ToString("X"));
			General.PickUpItems(goodsPointer);
			return;
		}
		if (Data.IsOpenDoor())
		{
			ActionLog.Step(LogName, "动作=过房间门", "roomStatus=" + Data.GetRoomStatus());
			PassRoom(token);
			return;
		}
		if (RunContext.Current.Clock.RoleElapsedSeconds > 2.0)
		{
			if (AnnounceRoleTimeout)
			{
				ActionLog.Step(LogName, "动作=角色超时处理", "空闲秒=" + (int)RunContext.Current.Clock.RoleElapsedSeconds);
			}
			General.RoleTimeOut(token, monsterPointer);
			return;
		}
		if (RunContext.Current.Clock.RoomElapsedSeconds > RoomTimeoutMs / 1000.0)
		{
			if (AnnounceRoomTimeout)
			{
				ActionLog.Step(LogName, "动作=房间超时处理", "房间秒=" + (int)RunContext.Current.Clock.RoomElapsedSeconds);
			}
			General.RoomTimeOut(goodsPointer);
			return;
		}
		if (AnnounceIdle)
		{
			ActionLog.Step(LogName, "动作=等待（无怪/无物品/门未开）");
		}
		RunEvents.OnAbnormal("副本空闲", RunEvents.DungeonContext(monsterPointer, goodsPointer)
			+ " 门开=" + Data.IsOpenDoor() + " roomStatus=" + Data.GetRoomStatus()
			+ " 活怪=" + Data.CountLiveMonsters());
	}

	protected virtual void BeforeDungeonTick(CancellationToken token)
	{
	}

	protected virtual bool AnnounceRoleTimeout => false;

	protected virtual bool AnnounceRoomTimeout => false;

	protected virtual bool AnnounceIdle => false;

	protected abstract void EnterFirstRoom(CancellationToken token);

	protected abstract void PassGame(CancellationToken token);

	protected abstract void PassRoom(CancellationToken token);

	protected abstract string GameStatusText(int status);
}

internal sealed class BtRunLoop : DungeonRunLoop
{
	public override string LogName => "搬砖";

	public override RunMode Mode => RunMode.Bt;

	protected override int RoomTimeoutMs => 12000;

	protected override bool HasDungeonTimeout => true;

	protected override FightProfile Profile => FightProfile.Bt;

	protected override IMonsterSelector Monsters => BtMonsterSelector.Instance;

	protected override bool AnnounceRoleTimeout => true;

	protected override bool AnnounceRoomTimeout => true;

	protected override bool AnnounceIdle => true;

	protected override void EnterFirstRoom(CancellationToken token)
	{
		SpeedHack.Apply();
		HandleBt.FirstInit(token);
	}

	protected override void PassGame(CancellationToken token)
	{
		HandleBt.PassGame(token);
	}

	protected override void PassRoom(CancellationToken token)
	{
		HandleBt.PassRoom(token);
	}

	protected override string GameStatusText(int status)
	{
		switch (status)
		{
			case 0: return "(角色选择界面)";
			case 1: return "(城镇界面)";
			case 2: return "(地图选择界面)";
			case 3: return "(副本中)";
			case 5: return "(频道切换/加载中)";
			case 19: return "(上票场景)";
			default: return "(未分类状态)";
		}
	}
}

internal sealed class JqRunLoop : DungeonRunLoop
{
	public override string LogName => "剧情";

	public override RunMode Mode => RunMode.Jq;

	protected override int RoomTimeoutMs => 20000;

	protected override bool HasDungeonTimeout => false;

	protected override FightProfile Profile => FightProfile.Jq;

	protected override IMonsterSelector Monsters => JqMonsterSelector.Instance;

	protected override void BeforeDungeonTick(CancellationToken token)
	{
		if (Data.Ischat())
		{
			HandleJq.ChatHandle(default(TaskType));
		}
	}

	protected override void EnterFirstRoom(CancellationToken token)
	{
		HandleJq.FirstInit(token);
	}

	protected override void PassGame(CancellationToken token)
	{
		HandleJq.PassGame(token);
	}

	protected override void PassRoom(CancellationToken token)
	{
		HandleJq.PassRoom(token);
	}

	protected override string GameStatusText(int status)
	{
		switch (status)
		{
			case 0: return "(角色选择界面)";
			case 1: return "(城镇界面)";
			case 2: return "(地图选择界面)";
			case 3: return "(副本中)";
			default: return "(其他状态)";
		}
	}
}

internal sealed class WyRunLoop : DungeonRunLoop
{
	public override string LogName => "未央";

	public override RunMode Mode => RunMode.Wy;

	protected override int RoomTimeoutMs => 20000;

	protected override bool HasDungeonTimeout => false;

	protected override FightProfile Profile => FightProfile.Wy;

	protected override IMonsterSelector Monsters => WyMonsterSelector.Instance;

	protected override void EnterFirstRoom(CancellationToken token)
	{
		HandleWy.FirstInit();
	}

	protected override void PassGame(CancellationToken token)
	{
		HandleWy.PassGame(token);
	}

	protected override void PassRoom(CancellationToken token)
	{
		HandleWy.PassRoom(token);
	}

	protected override string GameStatusText(int status)
	{
		switch (status)
		{
			case 0: return "(角色选择界面)";
			case 1: return "(城镇界面)";
			case 3: return "(副本中)";
			default: return "(其他状态)";
		}
	}
}
