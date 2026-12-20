using System.Collections.Generic;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace map;

/// <summary>
/// 小地图。
/// </summary>
public class SmallMap
{
	/// <summary>
	/// DMA 读取器。
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 宽度。
	/// </summary>
	public int Width { get; set; }

	/// <summary>
	/// 高度。
	/// </summary>
	public int Height { get; set; }

	/// <summary>
	/// 格子。
	/// </summary>
	public int[][] Grid { get; set; }

	/// <summary>
	/// 点s。
	/// </summary>
	public List<Point> Points { get; set; } = new List<Point>();

	/// <summary>
	/// 是否Full。
	/// </summary>
	public bool IsFull { get; set; }

	/// <summary>
	/// isFull。
	/// </summary>
	public SmallMap(bool isFull = false)
	{
		long roomDatPointer = Data.GetRoomDatPointer();
		int num = drv.ReadInt(roomDatPointer + Address.索引偏移);
		Width = drv.ReadInt(drv.ReadInt64(roomDatPointer + Address.宽高偏移) + num * 8);
		Height = drv.ReadInt(drv.ReadInt64(roomDatPointer + Address.宽高偏移) + num * 8 + 4);
		if (IsFull)
		{
			GeneratePoints();
			Remove(Data.GetCurrentRoomCoordinate().X, Data.GetCurrentRoomCoordinate().Y);
			Remove(Data.GetBossCoordinate().X, Data.GetBossCoordinate().Y);
		}
		int num2 = Width * 3;
		int num3 = Height * 3;
		Grid = new int[num3][];
		for (int i = 0; i < num3; i++)
		{
			Grid[i] = new int[num2];
		}
		long num4 = drv.ReadInt64(drv.ReadInt64(roomDatPointer + Address.数组偏移) + 3 * num * 8);
		int num5 = Width * Height;
		List<int> list = new List<int>();
		for (int j = 0; j < num5; j++)
		{
			list.Add(drv.ReadInt(num4 + j * 4));
		}
		int num6 = 0;
		for (int k = 0; k < Height; k++)
		{
			for (int l = 0; l < Width; l++)
			{
				Grid[(k + 1) * 3 - 2][(l + 1) * 3 - 2] = 1;
				if (JudgeDirection(list[num6], 0))
				{
					Grid[(k + 1) * 3 - 2][(l + 1) * 3 - 3] = 1;
				}
				if (JudgeDirection(list[num6], 1))
				{
					Grid[(k + 1) * 3 - 2][(l + 1) * 3 - 1] = 1;
				}
				if (JudgeDirection(list[num6], 2))
				{
					Grid[(k + 1) * 3 - 3][(l + 1) * 3 - 2] = 1;
				}
				if (JudgeDirection(list[num6], 3))
				{
					Grid[(k + 1) * 3 - 1][(l + 1) * 3 - 2] = 1;
				}
				num6++;
			}
		}
		for (int m = 0; m < num3; m++)
		{
			for (int n = 0; n < num2; n++)
			{
				if (Grid[m][n] == 0)
				{
					Grid[m][n] = 1;
				}
				else
				{
					Grid[m][n] = 0;
				}
			}
		}
		Grid = Grid;
	}

	/// <summary>
	/// 获取方向。
	/// </summary>
	public int GetDirection()
	{
		if (Grid == null || Grid.Length == 0)
		{
			return 0;
		}
		int x = Data.GetCurrentRoomCoordinate().X;
		int y = Data.GetCurrentRoomCoordinate().Y;
		int x2 = Data.GetBossCoordinate().X;
		int y2 = Data.GetBossCoordinate().Y;
		if (x == x2 && y == y2)
		{
			return 0;
		}
		if (IsFull)
		{
			if (Points.Count != 0)
			{
				x2 = Points[Points.Count - 1].X;
				y2 = Points[Points.Count - 1].Y;
			}
			Remove(x, y);
		}
		AStar aStar = new AStar(ConvertJaggedArrayTo2DArray(Grid));
		Node start = new Node
		{
			X = (x + 1) * 3 - 2,
			Y = (y + 1) * 3 - 2
		};
		Node target = new Node
		{
			X = (x2 + 1) * 3 - 2,
			Y = (y2 + 1) * 3 - 2
		};
		List<Node> simulationRoute = aStar.FindPath(start, target);
		List<Node> list = new List<Node>();
		if (TidyCoord(simulationRoute, list) < 2)
		{
			if (IsFull)
			{
				Remove(x2, y2);
				return GetDirection();
			}
			return 0;
		}
		int num = list[0].X - list[1].X;
		int num2 = list[0].Y - list[1].Y;
		if (num == 0 && num2 == 0)
		{
			return 0;
		}
		if (num == 0)
		{
			if (num2 == 1)
			{
				return 2;
			}
			return 3;
		}
		if (num2 == 0)
		{
			if (num == 1)
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	/// <summary>
	/// TidyCoord。
	/// </summary>
	private uint TidyCoord(List<Node> simulationRoute, List<Node> realityRoute)
	{
		uint num = 0u;
		foreach (Node item2 in simulationRoute)
		{
			int num2 = (item2.X + 2) % 3;
			uint num3 = (uint)((item2.Y + 2) % 3);
			if (num2 == 0 && num3 == 0)
			{
				Node item = new Node
				{
					X = (item2.X + 2) / 3 - 1,
					Y = (item2.Y + 2) / 3 - 1
				};
				realityRoute.Add(item);
				num++;
			}
		}
		return num;
	}

	/// <summary>
	/// ReverseArray。
	/// </summary>
	private void ReverseArray(List<Node> arr)
	{
		int num = 0;
		int num2 = arr.Count - 1;
		while (num < num2)
		{
			Node value = arr[num];
			arr[num] = arr[num2];
			arr[num2] = value;
			num++;
			num2--;
		}
	}

	/// <summary>
	/// 转换JaggedArray到2DArray。
	/// </summary>
	public static int[,] ConvertJaggedArrayTo2DArray(int[][] jaggedArray)
	{
		int num = jaggedArray.Length;
		int num2 = jaggedArray[0].Length;
		int[,] array = new int[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				array[i, j] = jaggedArray[i][j];
			}
		}
		return array;
	}

	/// <summary>
	/// Generate点s。
	/// </summary>
	public void GeneratePoints()
	{
		Points = new List<Point>();
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				Points.Add(new Point(i, j));
			}
		}
	}

	/// <summary>
	/// 移除。
	/// </summary>
	/// <param name="x">横坐标。</param>
	/// <param name="y">纵坐标。</param>
	public void Remove(int x, int y)
	{
		Points.RemoveAll((Point p) => p.X == x && p.Y == y);
	}

	/// <summary>
	/// Judge方向。
	/// </summary>
	public bool JudgeDirection(int tx, int fx)
	{
		_ = new byte[4];
		byte[,] array = new byte[16, 4]
		{
			{ 0, 0, 0, 0 },
			{ 0, 1, 0, 0 },
			{ 0, 0, 1, 0 },
			{ 0, 1, 1, 0 },
			{ 1, 0, 0, 0 },
			{ 1, 1, 0, 0 },
			{ 1, 0, 1, 0 },
			{ 1, 1, 1, 0 },
			{ 0, 0, 0, 1 },
			{ 0, 1, 0, 1 },
			{ 0, 0, 1, 1 },
			{ 0, 1, 1, 1 },
			{ 1, 0, 0, 1 },
			{ 1, 1, 0, 1 },
			{ 1, 0, 1, 1 },
			{ 1, 1, 1, 1 }
		};
		return (new byte[4]
		{
			array[tx, 0],
			array[tx, 1],
			array[tx, 2],
			array[tx, 3]
		})[fx] == 1;
	}
}
