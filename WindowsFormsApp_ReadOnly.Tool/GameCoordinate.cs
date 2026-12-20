namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 游戏坐标类
/// 定义游戏中常用的固定坐标点，用于鼠标点击和位置重置
/// </summary>
public class GameCoordinate
{
	/// <summary>
	/// 重置坐标0（用于重置鼠标焦点）
	/// 坐标：(1030, 610)
	/// </summary>
	public static readonly CoordinateType reset0 = new CoordinateType(1030, 610);

	/// <summary>
	/// 重置坐标1（用于重置鼠标焦点）
	/// 坐标：(1030, 575)
	/// </summary>
	public static readonly CoordinateType reset1 = new CoordinateType(1030, 575);
}
