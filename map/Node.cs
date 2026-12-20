namespace map;

/// <summary>
/// 节点。
/// </summary>
public class Node
{
	/// <summary>
	/// 横坐标。
	/// </summary>
	public int X { get; set; }

	/// <summary>
	/// 纵坐标。
	/// </summary>
	public int Y { get; set; }

	/// <summary>
	/// GCost。
	/// </summary>
	public float GCost { get; set; }

	/// <summary>
	/// HCost。
	/// </summary>
	public float HCost { get; set; }

	/// <summary>
	/// FCost。
	/// </summary>
	public float FCost => GCost + HCost;

	/// <summary>
	/// Parent。
	/// </summary>
	public Node Parent { get; set; }

	public Node(int x, int y)
	{
		X = x;
		Y = y;
	}

	public Node()
	{
	}
}
