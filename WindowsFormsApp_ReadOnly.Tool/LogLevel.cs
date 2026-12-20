namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 日志级别枚举
/// 定义日志的不同级别，用于分类和过滤日志信息
/// </summary>
public enum LogLevel
{
	/// <summary>
	/// 信息级别（普通信息）
	/// </summary>
	Info,

	/// <summary>
	/// 成功级别（操作成功）
	/// </summary>
	Success,

	/// <summary>
	/// 警告级别（需要注意但不影响运行）
	/// </summary>
	Warning,

	/// <summary>
	/// 错误级别（发生错误）
	/// </summary>
	Error,

	/// <summary>
	/// 调试级别（调试信息）
	/// </summary>
	Debug,

	/// <summary>
	/// 重要级别（重要信息）
	/// </summary>
	Important
}
