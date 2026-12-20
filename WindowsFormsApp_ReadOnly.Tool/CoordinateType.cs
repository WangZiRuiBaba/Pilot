namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 坐标类型结构体
/// 表示二维坐标点（X, Y），用于游戏中的位置定位
/// </summary>
public struct CoordinateType
{
	/// <summary>
	/// X 坐标
	/// </summary>
	public int X { get; set; }

	/// <summary>
	/// Y 坐标
	/// </summary>
	public int Y { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="x">X 坐标，默认为 0</param>
	/// <param name="y">Y 坐标，默认为 0</param>
	public CoordinateType(int x = 0, int y = 0)
	{
		X = x;
		Y = y;
	}

	/// <summary>
	/// 转换为字符串表示
	/// </summary>
	/// <returns>格式为 "[X,Y]" 的字符串</returns>
	public override string ToString()
	{
		return $"[{X},{Y}]";
	}
}
