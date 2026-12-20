using System;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 搬砖工作任务。循环体在 <see cref="BtRunLoop"/>。
/// </summary>
internal class BTWork
{
	public static void Work(CancellationToken token)
	{
		BtRunLoop loop = new BtRunLoop();
		RunContext.Current.Loop = loop;
		while (!token.IsCancellationRequested && Global.g_ThreadID == 0)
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
