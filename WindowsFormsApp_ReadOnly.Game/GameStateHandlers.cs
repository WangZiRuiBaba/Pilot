using System.Collections.Generic;
using System.Threading;

namespace WindowsFormsApp_ReadOnly.Game;

internal interface IGameStateHandler
{
	void Handle(CancellationToken token, RunMode mode);
}

internal static class GameStateTable
{
	static readonly IGameStateHandler SelectRole = new SelectRoleHandler();
	static readonly IGameStateHandler Town = new TownHandler();
	static readonly IGameStateHandler SelectMap = new SelectMapHandler();
	static readonly IGameStateHandler Loading = new LoadingHandler();
	static readonly IGameStateHandler InDungeon = new InDungeonHandler();
	static readonly IGameStateHandler None = new NoOpHandler();

	static readonly Dictionary<int, IGameStateHandler> Handlers = new Dictionary<int, IGameStateHandler>
	{
		{ 0, SelectRole },
		{ 1, Town },
		{ 2, SelectMap },
		{ 3, InDungeon },
		{ 5, Loading },
		{ 19, Loading },
	};

	public static IGameStateHandler Resolve(int gameStatus)
	{
		IGameStateHandler handler;
		if (Handlers.TryGetValue(gameStatus, out handler))
		{
			return handler;
		}
		return None;
	}

	static string ModeName(RunMode mode)
	{
		switch (mode)
		{
			case RunMode.Jq: return "剧情";
			case RunMode.Wy: return "未央";
			default: return "搬砖";
		}
	}

	sealed class NoOpHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
		}
	}

	sealed class SelectRoleHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
			ActionLogStep(mode, "动作=切换角色");
			switch (mode)
			{
				case RunMode.Jq:
					HandleJq.SwitchRole(token);
					break;
				case RunMode.Wy:
					HandleWy.SwitchRole(token);
					break;
				default:
					HandleBt.SwitchRole(token);
					break;
			}
		}
	}

	sealed class TownHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
			ActionLogStep(mode, "动作=城镇处理");
			switch (mode)
			{
				case RunMode.Jq:
					HandleJq.TownHandle(token);
					break;
				case RunMode.Wy:
					HandleWy.TownHandle(token);
					break;
				default:
					HandleBt.TownHandle(token);
					break;
			}
		}
	}

	sealed class SelectMapHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
			if (mode == RunMode.Wy)
			{
				return;
			}
			ActionLogStep(mode, "动作=选择地图");
			if (mode == RunMode.Jq)
			{
				HandleJq.SelectMap(token);
			}
			else
			{
				HandleBt.SelectMap(token);
			}
		}
	}

	sealed class LoadingHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
			Thread.Sleep(300);
		}
	}

	sealed class InDungeonHandler : IGameStateHandler
	{
		public void Handle(CancellationToken token, RunMode mode)
		{
			DungeonRunLoop loop = RunContext.Current.Loop;
			if (loop != null)
			{
				loop.OnInDungeon(token);
			}
		}
	}

	static void ActionLogStep(RunMode mode, string action)
	{
		WindowsFormsApp_ReadOnly.Tool.ActionLog.Step(ModeName(mode), action);
	}
}
