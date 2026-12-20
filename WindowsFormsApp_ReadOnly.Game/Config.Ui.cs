namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 界面和通知配置。
/// </summary>
internal partial class Config
{
	#region 界面配置

	/// <summary>
	/// 窗口透明度（0-100）
	/// </summary>
	public static int g_Opacity = 100;

	/// <summary>
	/// 是否记住窗口位置
	/// </summary>
	public static bool g_RememberPosition = true;

	#endregion

	#region 通知配置

	/// <summary>
	/// 自定义输入文本（用于微信通知）
	/// </summary>
	public static string g_CustomInputText = string.Empty;

	/// <summary>
	/// 是否选择喵提醒（否则使用微信推送）
	/// </summary>
	public static bool g_IsMeowReminderSelected = true;

	#endregion
}
