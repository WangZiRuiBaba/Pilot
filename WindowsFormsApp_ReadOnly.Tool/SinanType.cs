namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 司南类型结构体
/// 存储未央司南的相关信息，包括名称、类型、等级、交易类型等
/// </summary>
public struct SinanType
{
	/// <summary>
	/// 司南名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 司南类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 司南等级
	/// </summary>
	public int Level { get; set; }

	/// <summary>
	/// 交易类型
	/// </summary>
	public int Trade { get; set; }

	/// <summary>
	/// 是否可钻
	/// </summary>
	public bool Drill { get; set; }

	/// <summary>
	/// 是否入场
	/// </summary>
	public bool Entry { get; set; }

	/// <summary>
	/// 位置索引
	/// </summary>
	public int Pos { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="name">司南名称，默认为空字符串</param>
	/// <param name="type">司南类型，默认为 0</param>
	/// <param name="level">司南等级，默认为 0</param>
	/// <param name="trade">交易类型，默认为 0</param>
	/// <param name="drill">是否可钻，默认为 false</param>
	/// <param name="entry">是否入场，默认为 false</param>
	/// <param name="pos">位置索引，默认为 -1</param>
	public SinanType(string name = "", int type = 0, int level = 0, int trade = 0, bool drill = false, bool entry = false, int pos = -1)
	{
		Name = name;
		Type = type;
		Level = level;
		Trade = trade;
		Drill = drill;
		Entry = entry;
		Pos = pos;
	}
}
