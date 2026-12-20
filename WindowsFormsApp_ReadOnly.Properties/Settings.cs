using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace WindowsFormsApp_ReadOnly.Properties;

/// <summary>
/// 设置s。
/// </summary>
[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	/// <summary>
	/// default单例。
	/// </summary>
	private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

	/// <summary>
	/// 默认。
	/// </summary>
	public static Settings Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("100")]
	public int Opacity
	{
		get
		{
			return (int)this["Opacity"];
		}
		set
		{
			this["Opacity"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool RememberPosition
	{
		get
		{
			return (bool)this["RememberPosition"];
		}
		set
		{
			this["RememberPosition"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("100, 100")]
	public Point WindowPosition
	{
		get
		{
			return (Point)this["WindowPosition"];
		}
		set
		{
			this["WindowPosition"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("")]
	public string LastLogin
	{
		get
		{
			return (string)this["LastLogin"];
		}
		set
		{
			this["LastLogin"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("672, 291")]
	public Size WindowSize
	{
		get
		{
			return (Size)this["WindowSize"];
		}
		set
		{
			this["WindowSize"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool RememberSize
	{
		get
		{
			return (bool)this["RememberSize"];
		}
		set
		{
			this["RememberSize"] = value;
		}
	}
}
