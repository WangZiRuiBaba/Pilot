using System;
using System.Collections.Generic;
using System.Linq;

namespace map;

/// <summary>
/// A星寻路。
/// </summary>
public class AStar
{
	/// <summary>
	/// grid。
	/// </summary>
	private readonly int[,] _grid;

	/// <summary>
	/// open列表。
	/// </summary>
	private readonly List<Node> _openList = new List<Node>();

	/// <summary>
	/// closed列表。
	/// </summary>
	private readonly HashSet<Node> _closedList = new HashSet<Node>();

	public AStar(int[,] grid)
	{
		_grid = grid;
	}

	/// <summary>
	/// Print路径。
	/// </summary>
	public void PrintPath(List<Node> path, Node start, Node target)
	{
		char[,] array = new char[_grid.GetLength(0), _grid.GetLength(1)];
		for (int i = 0; i < _grid.GetLength(0); i++)
		{
			for (int j = 0; j < _grid.GetLength(1); j++)
			{
				array[i, j] = ((_grid[i, j] == 1) ? '#' : '.');
			}
		}
		foreach (Node item in path)
		{
			if (item != start && item != target)
			{
				array[item.Y, item.X] = '*';
			}
		}
		array[start.Y, start.X] = 'S';
		array[target.Y, target.X] = 'E';
		for (int k = 0; k < array.GetLength(0); k++)
		{
			for (int l = 0; l < array.GetLength(1); l++)
			{
				Console.Write(array[k, l] + " ");
			}
			Console.WriteLine();
		}
	}

	/// <summary>
	/// 查找路径。
	/// </summary>
	public List<Node> FindPath(Node start, Node target)
	{
		if (GetNeighbors(target).Count == 0)
		{
			return new List<Node>();
		}
		_openList.Add(start);
		while (_openList.Count > 0)
		{
			Node node = (from n in _openList
				orderby n.FCost, n.HCost
				select n).First();
			if (node.X == target.X && node.Y == target.Y)
			{
				return RetracePath(start, node);
			}
			_openList.Remove(node);
			_closedList.Add(node);
			foreach (Node neighbor in GetNeighbors(node))
			{
				if (_closedList.Contains(neighbor) || _grid[neighbor.Y, neighbor.X] == 1)
				{
					continue;
				}
				float num = node.GCost + GetDistance(node, neighbor);
				if (num < neighbor.GCost || !_openList.Any((Node n) => n.X == neighbor.X && n.Y == neighbor.Y))
				{
					neighbor.GCost = num;
					neighbor.HCost = GetDistance(neighbor, target);
					neighbor.Parent = node;
					if (!_openList.Any((Node n) => n.X == neighbor.X && n.Y == neighbor.Y))
					{
						_openList.Add(neighbor);
					}
				}
			}
		}
		return new List<Node>();
	}

	/// <summary>
	/// Retrace路径。
	/// </summary>
	private List<Node> RetracePath(Node start, Node end)
	{
		List<Node> list = new List<Node>();
		for (Node node = end; node != null; node = node.Parent)
		{
			list.Add(node);
		}
		list.Reverse();
		return list;
	}

	/// <summary>
	/// 获取Neighbors。
	/// </summary>
	private List<Node> GetNeighbors(Node node)
	{
		List<Node> list = new List<Node>();
		int[,] array = new int[4, 2]
		{
			{ 0, 1 },
			{ 1, 0 },
			{ 0, -1 },
			{ -1, 0 }
		};
		for (int i = 0; i < array.GetLength(0); i++)
		{
			int num = node.X + array[i, 0];
			int num2 = node.Y + array[i, 1];
			if (num >= 0 && num2 >= 0 && num < _grid.GetLength(1) && num2 < _grid.GetLength(0) && _grid[num2, num] == 0)
			{
				list.Add(new Node
				{
					X = num,
					Y = num2
				});
			}
		}
		return list;
	}

	/// <summary>
	/// 获取Distance。
	/// </summary>
	private float GetDistance(Node a, Node b)
	{
		int num = Math.Abs(a.X - b.X);
		int num2 = Math.Abs(a.Y - b.Y);
		return num + num2;
	}
}
