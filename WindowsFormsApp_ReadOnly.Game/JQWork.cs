using System;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 剧情工作任务。循环体在 <see cref="JqRunLoop"/>。
/// </summary>
internal class JQWork
{
	public static void Work(CancellationToken token)
	{
		JqRunLoop loop = new JqRunLoop();
		RunContext.Current.Loop = loop;
		while (!token.IsCancellationRequested && Global.g_ThreadID == 1)
		{
			try
			{
				loop.Tick(token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				Log.ToMainError("线程错误：" + ex2.Message);
			}
		}
	}
}
