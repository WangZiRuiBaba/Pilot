namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 信息类型结构体
/// 存储角色和游戏相关的综合信息，包括等级、名望、金币、职业、坐标等
/// </summary>
public struct InfoType
{
	/// <summary>
	/// 角色等级
	/// </summary>
	public int Level { get; set; }

	/// <summary>
	/// 角色名望
	/// </summary>
	public int Fram { get; set; }

	/// <summary>
	/// 角色代码
	/// </summary>
	public int RCode { get; set; }

	/// <summary>
	/// 角色数量
	/// </summary>
	public int RNum { get; set; }

	/// <summary>
	/// 格子数量
	/// </summary>
	public int Grid { get; set; }

	/// <summary>
	/// 金币数量
	/// </summary>
	public int Money { get; set; }

	/// <summary>
	/// 血量值（用于判断是否需要吃药）
	/// </summary>
	public int Blood { get; set; }

	/// <summary>
	/// 职业类型1
	/// </summary>
	public string Type1 { get; set; }

	/// <summary>
	/// 职业类型2（一转职业）
	/// </summary>
	public string Type2 { get; set; }

	/// <summary>
	/// 是否在白云区域
	/// </summary>
	public bool Baiyun { get; set; }

	/// <summary>
	/// 是否在达利斯区域
	/// </summary>
	public bool Dls { get; set; }

	/// <summary>
	/// 背包起始坐标
	/// </summary>
	public CoordinateType Knapsack { get; set; }

	/// <summary>
	/// 装备库坐标
	/// </summary>
	public CoordinateType Equipment { get; set; }

	/// <summary>
	/// 未央分解按钮坐标
	/// </summary>
	public CoordinateType FJButton { get; set; }

	/// <summary>
	/// 穿戴玉荣按钮坐标
	/// </summary>
	public CoordinateType YRButton { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="knapsack">背包起始坐标</param>
	/// <param name="equipment">装备库坐标</param>
	/// <param name="fjButton">未央分解按钮坐标</param>
	/// <param name="yrButton">穿戴玉荣按钮坐标</param>
	/// <param name="lv">角色等级，默认为 0</param>
	/// <param name="mw">角色名望，默认为 0</param>
	/// <param name="money">金币数量，默认为 0</param>
	/// <param name="code">角色代码，默认为 0</param>
	/// <param name="num">角色数量，默认为 0</param>
	/// <param name="blood">血量值，默认为 0</param>
	/// <param name="by">是否在白云区域，默认为 false</param>
	/// <param name="dls">是否在达利斯区域，默认为 false</param>
	/// <param name="grid">格子数量，默认为 0</param>
	/// <param name="type1">职业类型1，默认为空字符串</param>
	/// <param name="type2">职业类型2，默认为空字符串</param>
	public InfoType(CoordinateType knapsack, CoordinateType equipment, CoordinateType fjButton, CoordinateType yrButton, int lv = 0, int mw = 0, int money = 0, int code = 0, int num = 0, int blood = 0, bool by = false, bool dls = false, int grid = 0, string type1 = "", string type2 = "")
	{
		Level = lv;
		Fram = mw;
		Blood = blood;
		Money = money;
		RCode = code;
		RNum = num;
		Baiyun = by;
		Dls = dls;
		Grid = grid;
		Type1 = type1;
		Type2 = type2;
		Knapsack = knapsack;
		Equipment = equipment;
		// 注意：以下代码似乎有误，会覆盖上面设置的值，可能是代码遗留问题
		Knapsack = default(CoordinateType);
		Equipment = default(CoordinateType);
		FJButton = default(CoordinateType);
		YRButton = default(CoordinateType);
	}

	/// <summary>
	/// 转换为字符串表示
	/// </summary>
	/// <returns>格式化的信息字符串</returns>
	public override string ToString()
	{
		return $"等级:{Level},名望:{Fram},金币:{Money},代码:{RCode},数量:{RNum},白云:{Baiyun},达里斯:{Dls},格子数{Grid},职业:{Type1}, 一转:{Type2},起始坐标:{Knapsack},装备库:{Equipment},未央分解:{FJButton},穿戴玉荣:{YRButton}, 吃药判断{Blood}";
	}
}
