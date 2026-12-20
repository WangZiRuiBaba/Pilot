using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 未央处理类
/// 负责处理未央模式（WYWork）的所有业务逻辑，包括角色切换、城镇处理、司南处理、战斗等
/// 选角城镇、路线、通关、司南、洗票满怪分在 HandleWy.*.cs。
/// </summary>
internal partial class HandleWy
{
	/// <summary>
	/// 玉荣信息类
	/// 存储玉荣的名称、值和坐标信息
	/// </summary>
	public class YrInfo
	{
		/// <summary>
		/// 坐标信息
		/// </summary>
		private CoordinateType _coor;

		/// <summary>
		/// 玉荣名称
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// 玉荣值
		/// </summary>
		public int Value { get; set; }

		/// <summary>
		/// 坐标属性
		/// </summary>
		public CoordinateType Coor
		{
			get
			{
				return _coor;
			}
			set
			{
				_coor = value;
			}
		}

		/// <summary>
		/// 更新坐标（仅更新Y坐标）
		/// </summary>
		/// <param name="deltaY">Y坐标偏移量</param>
		public void UpdateCoordinate(int deltaY)
		{
			_coor = new CoordinateType
			{
				X = _coor.X,
				Y = _coor.Y + deltaY
			};
		}
	}

	/// <summary>
	/// 元素信息类
	/// 存储元素的位置、大小和状态信息
	/// </summary>
	public class Element
	{
		/// <summary>
		/// 位置
		/// </summary>
		public int Pos { get; set; }

		/// <summary>
		/// 大小
		/// </summary>
		public int Size { get; set; }

		/// <summary>
		/// 状态
		/// </summary>
		public bool Statue { get; set; }
	}

	/// <summary>
	/// DMA 读取器实例
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 概率数组（用于某些概率计算）
	/// </summary>
	private static int[] Probability = new int[6] { 25, 50, 75, 100, 125, 150 };

	/// <summary>
	/// 辟邪玉入场集合数组（用于判断辟邪玉类型）
	/// </summary>
	private static HashSet<int>[] BXYEntrySets = new HashSet<int>[3]
	{
		new HashSet<int> { 6, 129 },
		new HashSet<int> { 39, 40, 41, 42, 43, 44, 45, 46, 47 },
		new HashSet<int> { 13, 14, 15, 16, 17, 18 }
	};

	/// <summary>
	/// 相同类型列表（用于某些处理逻辑）
	/// </summary>
	private static List<long> SameType = new List<long>();

	/// <summary>
	/// 魔化值数组（用于计算魔化值对应的位置）
	/// </summary>
	private static readonly int[] Mhz = new int[19]
	{
		0, 32, 38, 45, 94, 147, 208, 265, 336, 399,
		464, 531, 610, 704, 804, 910, 1022, 1140, 1264
	};

	/// <summary>
	/// 纵坐标r地图ping。
	/// </summary>
	private static Dictionary<int, YrInfo> YrMapping = new Dictionary<int, YrInfo>
	{
		[201] = new YrInfo
		{
			Name = "红1",
			Value = 0,
			Coor = new CoordinateType(284, 160)
		},
		[202] = new YrInfo
		{
			Name = "红2",
			Value = 0,
			Coor = new CoordinateType(334, 160)
		},
		[203] = new YrInfo
		{
			Name = "红3",
			Value = 0,
			Coor = new CoordinateType(384, 160)
		},
		[207] = new YrInfo
		{
			Name = "绿1",
			Value = 0,
			Coor = new CoordinateType(284, 210)
		},
		[208] = new YrInfo
		{
			Name = "绿2",
			Value = 0,
			Coor = new CoordinateType(384, 210)
		},
		[204] = new YrInfo
		{
			Name = "蓝1",
			Value = 0,
			Coor = new CoordinateType(284, 260)
		},
		[205] = new YrInfo
		{
			Name = "蓝2",
			Value = 0,
			Coor = new CoordinateType(334, 260)
		},
		[206] = new YrInfo
		{
			Name = "蓝3",
			Value = 0,
			Coor = new CoordinateType(384, 260)
		}
	};

	/// <summary>
	/// Element地图ping。
	/// </summary>
	private static Dictionary<int, Element> ElementMapping = new Dictionary<int, Element>
	{
		[201] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[202] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[203] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[207] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[208] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[204] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[205] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		},
		[206] = new Element
		{
			Pos = -1,
			Size = 0,
			Statue = false
		}
	};

}
