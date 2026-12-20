using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>仓库 <c>随风基址/</c> 按文件名日期取最新 <c>*基址*.txt</c>。</summary>
public static class SuifengTablePath
{
	static readonly Regex SuifengDate = new Regex(@"(\d{4})年(\d{1,2})月(\d{1,2})日", RegexOptions.Compiled);

	/// <summary>解析 Pilot 应载入的基址表路径（未启用随风时返回 null，沿用 AddressData.txt）。</summary>
	public static string ResolveOptionalTablePath()
	{
		try
		{
			string custom = AppConfig.Instance.ReadValue("AddressTable", "");
			if (!string.IsNullOrWhiteSpace(custom))
			{
				custom = custom.Trim().Trim('"');
				if (File.Exists(custom))
				{
					return Path.GetFullPath(custom);
				}
			}
			bool useSuifeng = AppConfig.Instance.ReadValue("AddressTableUseSuifeng", 0) != 0
				|| string.Equals(AppConfig.Instance.ReadValue("AddressTableUseSuifeng", ""), "true", StringComparison.OrdinalIgnoreCase);
			if (!useSuifeng)
			{
				return null;
			}
			return GetLatestSuifengTablePath();
		}
		catch
		{
			return null;
		}
	}

	/// <summary>
	/// 获取Latest随风表路径。
	/// </summary>
	public static string GetLatestSuifengTablePath(string workspaceRoot = null)
	{
		workspaceRoot ??= DetectWorkspaceRoot();
		if (string.IsNullOrEmpty(workspaceRoot))
		{
			return null;
		}
		string dir = Path.Combine(workspaceRoot, "随风基址");
		if (!Directory.Exists(dir))
		{
			return null;
		}
		string best = null;
		DateTime bestDate = DateTime.MinValue;
		foreach (string file in Directory.EnumerateFiles(dir, "*基址*.txt"))
		{
			string name = Path.GetFileName(file);
			DateTime d = ParseSuifengDate(name) ?? File.GetLastWriteTime(file);
			if (d > bestDate)
			{
				bestDate = d;
				best = file;
			}
		}
		return best;
	}

	/// <summary>
	/// Detect工作循环space根。
	/// </summary>
	public static string DetectWorkspaceRoot()
	{
		string dir = AppDomain.CurrentDomain.BaseDirectory;
		for (int i = 0; i < 10; i++)
		{
			if (File.Exists(Path.Combine(dir, "AGENTS.md")) || Directory.Exists(Path.Combine(dir, "随风基址")))
			{
				return Path.GetFullPath(dir);
			}
			dir = Path.GetDirectoryName(dir);
			if (string.IsNullOrEmpty(dir))
			{
				break;
			}
		}
		return null;
	}

	static DateTime? ParseSuifengDate(string name)
	{
		Match m = SuifengDate.Match(name ?? "");
		if (!m.Success)
		{
			return null;
		}
		int y = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
		int mo = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
		int d = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
		try
		{
			return new DateTime(y, mo, d);
		}
		catch
		{
			return null;
		}
	}
}