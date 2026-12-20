using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace WindowsFormsApp_ReadOnly.Properties;

/// <summary>
/// Resources。
/// </summary>
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	/// <summary>
	/// resourceMan。
	/// </summary>
	private static ResourceManager resourceMan;

	/// <summary>
	/// resourceCulture。
	/// </summary>
	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("WindowsFormsApp_ReadOnly.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	/// <summary>
	/// QPMod横坐标64__618813623。
	/// </summary>
	internal static byte[] QPModX64__618813623 => (byte[])ResourceManager.GetObject("QPModX64_-618813623", resourceCulture);

	internal Resources()
	{
	}
}
