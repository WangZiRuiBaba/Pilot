namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 建筑类型结构体
/// 表示游戏中的建筑区域，包含位置和尺寸信息
/// </summary>
public struct BuildingType
{
	/// <summary>
	/// 建筑中心点 X 坐标
	/// </summary>
	public int X { get; set; }

	/// <summary>
	/// 建筑中心点 Y 坐标
	/// </summary>
	public int Y { get; set; }

	/// <summary>
	/// 建筑高度
	/// </summary>
	public int Height { get; set; }

	/// <summary>
	/// 建筑宽度
	/// </summary>
	public int Width { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="x">中心点 X 坐标</param>
	/// <param name="y">中心点 Y 坐标</param>
	/// <param name="height">高度</param>
	/// <param name="width">宽度</param>
	public BuildingType(int x, int y, int height, int width)
	{
		X = x;
		Y = y;
		Height = height;
		Width = width;
	}

	/// <summary>
	/// 判断点是否在建筑区域内
	/// 检查指定坐标点是否位于建筑的矩形区域内
	/// </summary>
	/// <param name="point">要检查的坐标点</param>
	/// <returns>如果点在建筑区域内返回 true，否则返回 false</returns>
	public bool IsPointInside(CoordinateType point)
	{
		// 计算建筑区域的边界（以中心点为基准）
		int num = X - Width / 2;  // 左边界
		int num2 = Y - Height / 2; // 上边界
		int num3 = X + Width / 2;  // 右边界
		int num4 = Y + Height / 2; // 下边界
		// 检查点是否在矩形区域内
		if (point.X >= num && point.X <= num3 && point.Y >= num2)
		{
			return point.Y <= num4;
		}
		return false;
	}

	/// <summary>
	/// 转换为字符串表示
	/// </summary>
	/// <returns>格式为 "X[x],Y[y],H[height],W[width]" 的字符串</returns>
	public override string ToString()
	{
		return $"X[{X}],Y[{Y}],H[{Height}],W[{Width}]";
	}
}
