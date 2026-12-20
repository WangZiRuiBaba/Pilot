namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 容差常量类
/// 定义不同对象类型的坐标容差值，用于判断是否到达目标位置
/// </summary>
public class Fault
{
	/// <summary>
	/// 怪物坐标容差（X: 100, Y: 20）
	/// </summary>
	public static readonly CoordinateType Monster = new CoordinateType(100, 20);

	/// <summary>
	/// 物品坐标容差（X: 15, Y: 15）
	/// </summary>
	public static readonly CoordinateType Goods = new CoordinateType(15, 15);

	/// <summary>
	/// 门坐标容差（X: 15, Y: 15）
	/// </summary>
	public static readonly CoordinateType Door = new CoordinateType(15, 15);

	/// <summary>
	/// 城镇坐标容差（X: 20, Y: 20）
	/// </summary>
	public static readonly CoordinateType Town = new CoordinateType(20, 20);
}
