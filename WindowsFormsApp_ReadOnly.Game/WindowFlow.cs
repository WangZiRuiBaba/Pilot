using System;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 窗口开/关的通用重试模板。
/// <para>
/// 语义 1:1 对齐样本 <c>DailyTaskThread.cs:64-75</c> 的领奖段：样本是「窗口仍然开着就再按一次 Esc，
/// 最多 5 次」，Pilot 原来各处只按一次，窗口卡在动画里就漏掉整段流程。这里把它做成一个模板，
/// 领奖、分解、商店、周本等所有「按键开窗/关窗」的调用点统一走这里。
/// </para>
/// <para>
/// 重试口径：每次先读窗口状态，已达标就立刻返回，未达标按一次键再读；<see cref="DefaultRetries"/> 次后
/// 仍未达标才算失败，并且只在失败时打一条 warning（成功不打日志，避免刷屏）。
/// </para>
/// </summary>
internal static class WindowFlow
{
    /// <summary>默认重试次数（对齐样本的 5 次）。</summary>
    public const int DefaultRetries = 5;

    /// <summary>默认按键后等待毫秒。</summary>
    public const int DefaultIntervalMs = 200;

    /// <summary>
    /// 按 <paramref name="key"/> 反复重试，直到 <paramref name="isOpen"/> 的读数和 <paramref name="wantOpen"/> 一致。
    /// </summary>
    /// <param name="isOpen">窗口是否打开的探测委托（通常是 <c>() =&gt; Data.IsOpenWindows(Address.某窗口ID)</c>）。</param>
    /// <param name="key">用来开关这个窗口的按键。</param>
    /// <param name="wantOpen">期望状态：true=要它开，false=要它关。</param>
    /// <param name="label">日志里的窗口名；为空时用按键名。</param>
    /// <param name="retries">最多按几次。</param>
    /// <param name="intervalMs">每次按键后等待毫秒。</param>
    /// <returns>最终状态是否达标。</returns>
    public static bool Ensure(Func<bool> isOpen, Keys key, bool wantOpen,
        string label = null, int retries = DefaultRetries, int intervalMs = DefaultIntervalMs)
    {
        if (isOpen == null)
        {
            return false;
        }
        string name = string.IsNullOrEmpty(label) ? key.ToString() : label;
        for (int i = 0; i < retries; i++)
        {
            if (isOpen() == wantOpen)
            {
                return true;
            }
            SimulatedKeyMouse.KeyPress(key, intervalMs);
        }
        if (isOpen() == wantOpen)
        {
            return true;
        }
        Log.ToMainWarning("⚠️ " + name + " 连续 " + retries + " 次仍未" + (wantOpen ? "打开" : "关闭") + "，继续后续流程");
        return false;
    }

    /// <summary>反复按 <paramref name="key"/> 直到窗口关闭（样本关窗口径）。</summary>
    public static bool CloseByKey(Func<bool> isOpen, Keys key,
        string label = null, int retries = DefaultRetries, int intervalMs = DefaultIntervalMs)
    {
        return Ensure(isOpen, key, wantOpen: false, label, retries, intervalMs);
    }

    /// <summary>反复按 <paramref name="key"/> 直到窗口打开（样本开窗口径）。</summary>
    public static bool OpenByKey(Func<bool> isOpen, Keys key,
        string label = null, int retries = DefaultRetries, int intervalMs = DefaultIntervalMs)
    {
        return Ensure(isOpen, key, wantOpen: true, label, retries, intervalMs);
    }

    /// <summary>
    /// 反复点同一个坐标直到窗口关闭。用于只能靠鼠标关闭的窗口（点「确定」「关闭」按钮）。
    /// </summary>
    /// <param name="isOpen">窗口是否打开的探测委托。</param>
    /// <param name="coordinate">要点击的坐标。</param>
    /// <param name="label">日志里的窗口名。</param>
    /// <param name="retries">最多点几次。</param>
    /// <param name="intervalMs">每次点击后等待毫秒。</param>
    /// <returns>最终是否已关闭。</returns>
    public static bool CloseByClick(Func<bool> isOpen, CoordinateType coordinate,
        string label = null, int retries = DefaultRetries, int intervalMs = 500)
    {
        if (isOpen == null)
        {
            return false;
        }
        string name = string.IsNullOrEmpty(label) ? "窗口" : label;
        for (int i = 0; i < retries; i++)
        {
            if (!isOpen())
            {
                return true;
            }
            SimulatedKeyMouse.MouseClick(coordinate, MouseButton.Left, 30, intervalMs);
        }
        if (!isOpen())
        {
            return true;
        }
        Log.ToMainWarning("⚠️ " + name + " 连续 " + retries + " 次点击仍未关闭，继续后续流程");
        return false;
    }
}
