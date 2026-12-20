using System;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 刷图执行器种类。对齐样本 <c>ThreadRunnerBase._71AE67B3</c> 里「按模式 switch 到 DungeonRunnerA–E」的分派，
/// 但样本的五个分支里只有三种在本版本可达（详见 <see cref="Describe"/> 与 产物/对齐/刷图主编排对照.md）。
/// </summary>
internal enum RunnerKind
{
	/// <summary>未识别/无对应执行器：外层必须退避，不能空转。</summary>
	None = -1,

	/// <summary>搬砖（样本 RunnerA）。</summary>
	Bt = 0,

	/// <summary>剧情（样本 RunnerC）。</summary>
	Jq = 1,

	/// <summary>未央（样本 RunnerB）；圆桌开启时同一区域兼作团队模式（样本 RunnerE 的语义）。</summary>
	Wy = 2
}

/// <summary>
/// 模式 → 执行器的分派表。纯函数、不读游戏内存，便于自测。
/// </summary>
/// <remarks>
/// 样本 <c>DungeonModeDetector._6F9CA104</c> 只会返回 0 / 1 / 2 / 4 / -1：
/// 主区域 126 → <c>GlobalConfig.v1100 ? 4 : 2</c>；其余往 <c>Getl()==115 ? 0 : 1</c>；区域 0 → -1。
/// 所以 <c>DungeonRunnerD</c>（case 3，疲劳重置）在本版本是死代码，不搬；
/// 模式 4（团队）在样本里是服务器下发的开关，Pilot 侧对应「圆桌已启用」这个本地开关。
/// </remarks>
internal static class DungeonRunnerTable
{
	/// <summary>未识别外部模式时的退避间隔（毫秒）。样本 -1 时外层 while 会立即重跑，属于同样的空转缺陷。</summary>
	internal const int UnknownIdleMs = 500;

	/// <summary>把线程号映射成执行器。</summary>
	internal static RunnerKind Resolve(int threadId)
	{
		switch (threadId)
		{
			case 0:
				return RunnerKind.Bt;
			case 1:
				return RunnerKind.Jq;
			case 2:
				return RunnerKind.Wy;
			default:
				return RunnerKind.None;
		}
	}

	/// <summary>线程号的中文说明，写日志用。</summary>
	internal static string Describe(int threadId)
	{
		switch (threadId)
		{
			case 0:
				return "搬砖";
			case 1:
				return "剧情";
			case 2:
				return "未央";
			case 4:
				return "团队(样本模式4)";
			case -1:
				return "未识别";
			default:
				return "无对应模式";
		}
	}

	/// <summary>
	/// 是否处于团队语境：126 区域（未央/团队同区域）且圆桌已启用。
	/// 注意这只是「语义标记」，Pilot 不会因此多开一条循环——圆桌动作挂在未央流程里。
	/// </summary>
	internal static bool IsTeamContext(int threadId, bool roundTableEnabled)
	{
		return threadId == 2 && roundTableEnabled;
	}

	/// <summary>本轮没匹配到执行器时该睡多久；正常模式返回 0（节流由各 Work 自己负责）。</summary>
	internal static int IdleDelayMs(int threadId)
	{
		return Resolve(threadId) == RunnerKind.None ? UnknownIdleMs : 0;
	}
}
