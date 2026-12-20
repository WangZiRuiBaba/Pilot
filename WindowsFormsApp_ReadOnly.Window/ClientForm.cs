using System;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 圆桌客户端窗体（6.16）。完整逻辑见阶段3 port；当前为 SettingForm 编译占位。
/// </summary>
public partial class ClientForm : Form
{
	/// <summary>
	/// instance。
	/// </summary>
	private static ClientForm _instance;

	/// <summary>
	/// 获取单例。
	/// </summary>
	public static ClientForm GetInstance()
	{
		return _instance ??= new ClientForm();
	}

	public ClientForm()
	{
		Text = "圆桌客户端";
		StartPosition = FormStartPosition.CenterParent;
		Width = 480;
		Height = 360;
	}
}
