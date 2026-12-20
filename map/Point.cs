namespace map;

/// <summary>
/// 点。
/// </summary>
public class Point
{
	/// <summary>
	/// 横坐标。
	/// </summary>
	public int X { get; set; }

	/// <summary>
	/// 纵坐标。
	/// </summary>
	public int Y { get; set; }

	public Point(int x, int y)
	{
		X = x;
		Y = y;
	}
}
