using System;
using System.IO;
using System.Text;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 启动/运行期诊断日志。
/// WinExe 没有控制台，以前任何一步失败（基址表读不到、原生 DLL 加载失败、
/// 登录窗体构造异常）都是静默的，界面直接不出现，只能靠猜。
/// 这里统一写到程序目录的 startup.log，出问题时先看这个文件。
/// </summary>
public static class Diag
{
    /// <summary>
    /// Gate。
    /// </summary>
    private static readonly object Gate = new object();

    /// <summary>
    /// 日志路径。
    /// </summary>
    public static readonly string LogPath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "startup.log");

    /// <summary>
    /// 日志。
    /// </summary>
    public static void Log(string message)
    {
        try
        {
            lock (Gate)
            {
                File.AppendAllText(
                    LogPath,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "  " + message + Environment.NewLine,
                    Encoding.UTF8);
            }
        }
        catch
        {
            // 日志本身失败不能再抛，否则会把启动流程带崩
        }
    }
}
