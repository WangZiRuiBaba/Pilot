using System;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 鼠标按钮枚举（标志位）
/// 用于表示鼠标按键状态，支持组合使用
/// </summary>
[Flags]
public enum MouseButton : byte
{
	/// <summary>
	/// 无按键
	/// </summary>
	None = 0,

	/// <summary>
	/// 左键
	/// </summary>
	Left = 1,

	/// <summary>
	/// 中键（滚轮按下）
	/// </summary>
	Middle = 2,

	/// <summary>
	/// 右键
	/// </summary>
	Right = 4,

	/// <summary>
	/// 滚轮向上
	/// </summary>
	WheelUp = 8,

	/// <summary>
	/// 滚轮向下
	/// </summary>
	WheelDown = 0x10
}
