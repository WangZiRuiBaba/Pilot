using System;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

internal interface IRunEventListener
{
	void OnAbnormal(string reason, string context);
}

/// <summary>默认把异常写进现有动作日志。同一原因 2 秒内只记一条，避免空转刷盘。</summary>
internal sealed class ActionLogRunListener : IRunEventListener
{
	public static readonly ActionLogRunListener Instance = new ActionLogRunListener();

	string _lastReason = string.Empty;
	int _lastTick;

	public void OnAbnormal(string reason, string context)
	{
		int now = Environment.TickCount;
		if (string.Equals(_lastReason, reason, StringComparison.Ordinal) && (uint)(now - _lastTick) < 2000)
		{
			return;
		}
		_lastReason = reason ?? string.Empty;
		_lastTick = now;
		ActionLog.Step("异常", reason, context);
	}
}

internal static class RunEvents
{
	public static IRunEventListener Listener = ActionLogRunListener.Instance;

	public static void OnAbnormal(string reason, string context)
	{
		IRunEventListener listener = Listener;
		if (listener != null)
		{
			listener.OnAbnormal(reason, context);
		}
	}

	public static string DungeonContext(long monsterPointer, long goodsPointer)
	{
		return "地图=" + Global.g_CurMapCode
			+ " 名=" + Global.g_MapName
			+ " 首房=" + Global.g_IsFirstRoom
			+ " 怪=0X" + monsterPointer.ToString("X")
			+ " 物品=0X" + goodsPointer.ToString("X");
	}
}
