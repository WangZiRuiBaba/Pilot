namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 任务类型结构体
/// 存储游戏任务的相关信息，包括名称、条件、编号、等级、地图和区域
/// </summary>
public struct TaskType
{
	/// <summary>
	/// 任务名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 任务条件
	/// </summary>
	public string Condition { get; set; }

	/// <summary>
	/// 任务编号（代码）
	/// </summary>
	public int Code { get; set; }

	/// <summary>
	/// 任务等级
	/// </summary>
	public int Level { get; set; }

	/// <summary>
	/// 任务地图ID
	/// </summary>
	public int Map { get; set; }

	/// <summary>
	/// 任务区域坐标
	/// </summary>
	public CoordinateType Region { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="name">任务名称，默认为空字符串</param>
	/// <param name="condition">任务条件，默认为空字符串</param>
	/// <param name="code">任务编号，默认为 0</param>
	/// <param name="level">任务等级，默认为 0</param>
	/// <param name="map">任务地图ID，默认为 0</param>
	/// <param name="region">任务区域坐标，默认为默认值</param>
	public TaskType(string name = "", string condition = "", int code = 0, int level = 0, int map = 0, CoordinateType region = default(CoordinateType))
	{
		Name = name;
		Condition = condition;
		Level = level;
		Code = code;
		Map = map;
		Region = region;
	}

	/// <summary>
	/// 转换为字符串表示
	/// </summary>
	/// <returns>格式化的任务信息字符串</returns>
	public override string ToString()
	{
		return $"名称[{Name}],编号[{Code}],等级[{Level}],地图[{Map}],区域[{Region.ToString()}]";
	}
}
