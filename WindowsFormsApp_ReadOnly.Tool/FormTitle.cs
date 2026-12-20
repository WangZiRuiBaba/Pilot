using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 窗体标题工具。
/// 来源：WeChat6.16 混淆类 <c>E7A67486</c>，语义化后逐方法对应：
///   <c>C506379A</c>     -> <see cref="AppName"/>           程序名（执行文件名，取不到时用「应用程序」）
///   <c>A51AADAB</c>     -> <see cref="SetWindowTitle"/>    设置 Text = 程序名 + " - " + 标题，并同步 lblTitle
///   <c>_2C0D5E10</c>    -> <see cref="SyncTitleLabel"/>    把名为 lblTitle 的 Label 同步成程序名
///   <c>DC3E4DA4</c>     -> <see cref="AttachTitle"/>       设标题 + 注册 Load 事件重设 + 记到 Tag
///   <c>_68123114_Load</c> -> <see cref="OnFormLoadRestoreTitle"/>
///   <c>_51228BB2</c>    -> <see cref="ApplyTitle"/>        只设 Text，不动 lblTitle
///   <c>F9AEC41A</c>     -> <see cref="SetWindowTitleWithLabels"/>
///   <c>CBA327AF</c>     -> <see cref="FindControlByName"/>
/// 6.16 里所有新建窗体的标题都经过这里，Pilot 直接复用即可。
/// </summary>
public static class FormTitle
{
	/// <summary>
	/// app名称。
	/// </summary>
	private static string _appName = "";

	/// <summary>
	/// 程序名：优先取当前可执行文件名（不含扩展名），失败时回退为「应用程序」。
	/// </summary>
	public static string AppName
	{
		get
		{
			if (string.IsNullOrEmpty(_appName))
			{
				try
				{
					_appName = Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().Location);
				}
				catch
				{
					_appName = "应用程序";
				}
			}
			return _appName;
		}
	}

	/// <summary>
	/// 设置窗体标题为「程序名 - caption」，并把窗体内部的 lblTitle 标签同步成程序名。
	/// </summary>
	public static void SetWindowTitle(Form form, string caption = "")
	{
		if (form == null)
		{
			return;
		}
		try
		{
			form.Text = string.IsNullOrEmpty(caption) ? AppName : AppName + " - " + caption;
			SyncTitleLabel(form);
		}
		catch (Exception)
		{
			// 标题设置失败不影响窗体功能，6.16 原实现同样静默
		}
	}

	/// <summary>
	/// 把窗体里名为 lblTitle 的标签同步成程序名。
	/// </summary>
	private static void SyncTitleLabel(Form form)
	{
		try
		{
			if (FindControlByName(form, "lblTitle") is Label label)
			{
				label.Text = AppName;
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 设标题并把标题信息写进 Tag，同时挂 Load 事件在每次显示时重新应用（标题会被 Designer 覆盖的场景）。
	/// </summary>
	public static void AttachTitle(Form form, string caption = "")
	{
		if (form == null)
		{
			return;
		}
		SetWindowTitle(form, caption);
		form.Load -= OnFormLoadRestoreTitle;
		form.Load += OnFormLoadRestoreTitle;
		form.Tag = caption;
	}

	/// <summary>
	/// 在窗体加载Restore标题。
	/// </summary>
	private static void OnFormLoadRestoreTitle(object sender, EventArgs e)
	{
		if (sender is Form { Tag: var tag } form)
		{
			SetWindowTitle(form, tag?.ToString() ?? "");
		}
	}

	/// <summary>
	/// 只设置窗体 Text（不改 lblTitle）。
	/// </summary>
	public static void ApplyTitle(Form form, string caption = "")
	{
		if (form == null)
		{
			return;
		}
		try
		{
			form.Text = string.IsNullOrEmpty(caption) ? AppName : AppName + " - " + caption;
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 设置窗体标题，并把指定名字的 Label 都同步成程序名（传空数组则只同步 lblTitle）。
	/// </summary>
	public static void SetWindowTitleWithLabels(Form form, string caption, params string[] labelNames)
	{
		if (form == null)
		{
			return;
		}
		try
		{
			form.Text = string.IsNullOrEmpty(caption) ? AppName : AppName + " - " + caption;
			if (labelNames != null && labelNames.Length != 0)
			{
				foreach (string name in labelNames)
				{
					if (!string.IsNullOrWhiteSpace(name) && FindControlByName(form, name) is Label label)
					{
						label.Text = AppName;
					}
				}
			}
			else
			{
				SyncTitleLabel(form);
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 按控件名在控件树里递归查找（忽略大小写）。
	/// </summary>
	public static Control FindControlByName(Control root, string name)
	{
		if (root == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		foreach (Control child in root.Controls)
		{
			if (string.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return child;
			}
			if (child.HasChildren)
			{
				Control found = FindControlByName(child, name);
				if (found != null)
				{
					return found;
				}
			}
		}
		return null;
	}
}
