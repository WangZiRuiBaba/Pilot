using System;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 未央工作任务。循环体在 <see cref="WyRunLoop"/>。没有选图状态。
/// </summary>
internal class WYWork
{
	public static void Work(CancellationToken token)
	{
		WyRunLoop loop = new WyRunLoop();
		RunContext.Current.Loop = loop;
		while (!token.IsCancellationRequested && Global.g_ThreadID == 2)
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
