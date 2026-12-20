using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using map;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 搬砖处理类
/// 负责处理搬砖模式（BTWork）的所有业务逻辑，包括角色切换、城镇处理、地图选择、战斗等
/// 城镇、选图、过图和战斗分在 HandleBt.*.cs。
/// </summary>
internal partial class HandleBt
{
	/// <summary>
	/// DMA 读取器实例
	/// </summary>
	private static readonly DRV drv = DRV.Instance;

	/// <summary>
	/// 是否已进入白云区域
	/// </summary>
	public static bool BaiyunEnter = false;

	/// <summary>
	/// 是否已进入达利斯区域
	/// </summary>
	public static bool DarisEnter = false;

	/// <summary>
	/// 是否记录日志
	/// </summary>
	public static bool isLog = false;
	/// <summary>
	/// pass房间开始时刻。
	/// </summary>
	private static DateTime _passRoomStarted = DateTime.MinValue;
	/// <summary>
	/// settle截止。
	/// </summary>
	private static DateTime _settleUntil = DateTime.MinValue;

}
