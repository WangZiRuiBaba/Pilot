using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 应用程序配置类（单例模式）
/// 负责读取和写入配置文件（Config.ini），管理应用程序的所有配置项
/// </summary>
public sealed class AppConfig
{
	/// <summary>
	/// 配置文件路径
	/// </summary>
	private string FilePath;

	/// <summary>
	/// 延迟初始化的单例实例
	/// </summary>
	private static readonly Lazy<AppConfig> lazy = new Lazy<AppConfig>(() => new AppConfig());

	/// <summary>
	/// 配置文件路径属性
	/// 如果路径以 \ 或 / 开头，则相对于应用程序基目录
	/// </summary>
	public string path
	{
		get
		{
			return FilePath;
		}
		set
		{
			if (value.Length > 0 && (value[0] == '\\' || value[0] == '/'))
			{
				FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, value.TrimStart('\\', '/'));
			}
			else
			{
				FilePath = value;
			}
		}
	}

	/// <summary>
	/// 获取 AppConfig 单例实例
	/// </summary>
	public static AppConfig Instance => lazy.Value;

	/// <summary>
	/// 卡号（只读）
	/// </summary>
	public string Card { get; private set; }

	/// <summary>
	/// 窗口位置
	/// </summary>
	public Point WindowPosition { get; set; }

	/// <summary>
	/// 窗口透明度（只读）
	/// </summary>
	public int Opacity { get; private set; }

	/// <summary>
	/// 是否记住窗口位置（只读）
	/// </summary>
	public bool RememberPosition { get; private set; }

	/// <summary>
	/// 私有构造函数（单例模式）
	/// 初始化配置文件路径，如果文件不存在则创建默认配置
	/// </summary>
	private AppConfig()
	{
		path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config.ini");
		if (!File.Exists(path))
		{
			CreateDefaultConfig();
		}
		else
		{
			UpgradeConfigIfNeeded();
		}
	}

	/// <summary>
	/// 获取默认配置物品s。
	/// </summary>
	private Dictionary<string, string> GetDefaultConfigItems()
	{
		return new Dictionary<string, string>
		{
			["Card"] = "",
			["Pid"] = "0",
			["Vid"] = "0",
			["Port"] = "0",
			["BoxResolution"] = "0",
			["Compatibility"] = "0",
			["Vnc"] = "true",
			["ActionLog"] = "1",          // 动作级日志总开关（每一步动作落盘 + 上界面）
			["ActionLogUi"] = "1",        // 动作日志是否同步显示到界面
			["ActionLogCoord"] = "1",     // 动作日志是否附加角色地图坐标
			["ActionLogMemory"] = "0",    // 内存读写日志（量很大，排查内存问题时再开）
			["Opacity"] = "100",
			["RememberPosition"] = "true",
			["WindowsX"] = "0",
			["WindowsY"] = "0",
			["rdoMeowReminder"] = "false",
			["txtCustomInput"] = "",
			["Resolution"] = "0",
			["VNCMK"] = "true",
			["BoxVID"] = "0",
			["BoxPID"] = "0",
			["BoxPort"] = "0",
			["Aggregate"] = "0",
			["chkBaiyun"] = "false",
			["chkDls"] = "false",
			["txtBaiyun1"] = "16316",
			["txtBaiyun2"] = "30000",
			["txtDls1"] = "23016",
			["txtDls2"] = "30000",
			["txtHealthPercent"] = "50",
			["txtCharacterCount"] = "99",
			["txtFatigue"] = "0",
			["txtRefreshTime"] = "-1",
			["chkSkillClear"] = "false",
			["chkDeathRevive"] = "false",
			["chkMaterialStorage"] = "false",
			["chkItemFilter"] = "false",
			["chkFirstTierAbyss"] = "false",
			["chkClaimReward"] = "false",
			["chkOneday"] = "false",
			["txtOneday1"] = "17000",
			["txtOneday2"] = "41000",
			["cmbChosenDungeonLevel"] = "5",
			["cmbLootProcessingMode"] = "0",
			["txtInventoryGold"] = "0",
			["txtMap1"] = "35000",
			["cmbMap1"] = "3",
			["txtMap2"] = "30000",
			["cmbMap2"] = "2",
			["txtMap3"] = "15000",
			["cmbMap3"] = "6",
			["chkShopping"] = "false",
			["chkWearYurong"] = "false",
			["chkExchangeCubeForTicket"] = "false",
			["chkExchangeEssenceForTicket"] = "false",
			["chkExchangeSoulForTicket"] = "false",
			["chkPriorityMailEnabled"] = "false",
			["chkReceiveMailEnabled"] = "false",
			["txtReservedFragments"] = "40",
			["cmbPriority"] = "0",
			["cmbSpecialType"] = "0",
			["txtSp_O_SPmin"] = "1",
			["txtSp_O_SPmax"] = "18",
			["txtSp_O_JYmin"] = "1",
			["txtSp_O_JYmax"] = "18",
			["txtSp_O_SLmin"] = "1",
			["txtSp_O_SLmax"] = "18",
			["txtSp_O_QT"] = "1",
			["txtSp_O_CT"] = "8",
			["cmbSp_CT"] = "0",
			["cmbSp_DLL"] = "0",
			["chkSp_PS"] = "false",
			["txtSp_T_SPmin"] = "1",
			["txtSp_T_SPmax"] = "18",
			["txtSp_T_JYmin"] = "1",
			["txtSp_T_JYmax"] = "18",
			["txtSp_T_SLmin"] = "1",
			["txtSp_T_SLmax"] = "18",
			["txtSp_T_QT"] = "1",
			["txtFj_Count"] = "80",
			["txtFjYrlmin"] = "1",
			["txtFjYrlmax"] = "30",
			["chkFj_affixFilter"] = "false",
			["cmbFj_YRTradeType"] = "0",
			["cmbFj_BXYTradeTyp"] = "0",
			["cmbFj_BXYGrade"] = "0",
			["chkXpON"] = "false",
			["txtXp_O_min"] = "9",
			["txtXp_O_max"] = "11",
			["cmbSp_OEntry"] = "0",
			["cmbSp_OProbability"] = "0",
			["txtXp_T_min"] = "9",
			["txtXp_T_max"] = "11",
			["cmbSp_TEntry"] = "0",
			["cmbSp_TProbability"] = "0",
			["chkXp_Negation"] = "false",
			["txtXp_Count"] = "10",
			["cmbXp_BXYTradeTyp"] = "0",
			["cmbXp_BXYGrade"] = "0",
			["chkMgOn"] = "false",
			["txtMg_O_min"] = "9",
			["txtMg_O_max"] = "11",
			["cmbOTradeType"] = "0",
			["txtMg_T_min"] = "9",
			["txtMg_T_max"] = "11",
			["cmbTTradeType"] = "0",
			["txtMgYrlmin"] = "1",
			["txtMgYrlmax"] = "30",
			["cmbTradeType"] = "0",
			["chkSjOn"] = "false",
			["txtSjO"] = "false",
			["txtSj_O_min"] = "8",
			["txtSj_O_max"] = "12",
			["txtSjT"] = "false",
			["txtSj_T_min"] = "8",
			["txtSj_T_max"] = "12",
			["chkSj_denyEntry"] = "false",
			["chkSj_strangeEntry"] = "false",
			["txtSj_Conut"] = "0",
			["rdoDefault"] = "true",
			["cmbComparison"] = "0",
			["txtTeamMemberCount"] = "4",
			["txtYzON"] = "false",
			["rdoCaptain"] = "false",
			["txtMaterialCollection"] = "碎布片*最下级砥石*破旧的皮革*生锈的铁片*最下级硬化剂*风化的碎骨*赫仑皇帝的印章*血滴石*钻石硬币*高级钻石硬币*黑曜石*金刚石*海蓝宝石*紫玛瑙*协调结晶体*炉岩核",
			["txtMaterialShopping"] = "妖气*闪闪明*玛瑙"
		};
	}

	/// <summary>
	/// 抬起grade配置IfNeeded。
	/// </summary>
	private void UpgradeConfigIfNeeded()
	{
		try
		{
			Dictionary<string, string> defaultConfigItems = GetDefaultConfigItems();
			HashSet<string> existingConfigKeys = GetExistingConfigKeys();
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> item2 in defaultConfigItems)
			{
				if (!existingConfigKeys.Contains(item2.Key))
				{
					list.Add(item2.Key);
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			List<string> list2 = new List<string>(File.ReadAllLines(path, Encoding.UTF8));
			int num = FindConfigSectionEnd(list2);
			foreach (string item3 in list)
			{
				string item = item3 + "=" + defaultConfigItems[item3];
				list2.Insert(num, item);
				num++;
			}
			File.WriteAllLines(path, list2, Encoding.UTF8);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 获取Existing配置按键。
	/// </summary>
	private HashSet<string> GetExistingConfigKeys(string section = "Config")
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (!File.Exists(path))
		{
			return hashSet;
		}
		string[] array = File.ReadAllLines(path, Encoding.UTF8);
		bool flag = false;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			if (string.IsNullOrEmpty(text) || text.StartsWith(";"))
			{
				continue;
			}
			if (text.StartsWith("[") && text.EndsWith("]"))
			{
				if (flag)
				{
					break;
				}
				flag = text.Trim('[', ']') == section;
			}
			else if (flag && text.Contains("="))
			{
				string item = text.Split(new char[1] { '=' }, 2)[0].Trim();
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	/// <summary>
	/// 查找配置SectionEnd。
	/// </summary>
	private int FindConfigSectionEnd(List<string> lines)
	{
		bool flag = false;
		for (int i = 0; i < lines.Count; i++)
		{
			string text = lines[i].Trim();
			if (text.StartsWith("[") && text.EndsWith("]"))
			{
				if (flag)
				{
					return i;
				}
				flag = text.Trim('[', ']') == "Config";
			}
		}
		return lines.Count;
	}

	/// <summary>
	/// 创建默认配置。
	/// </summary>
	private void CreateDefaultConfig()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, string> defaultConfigItems = GetDefaultConfigItems();
		stringBuilder.AppendLine("[Config]");
		foreach (KeyValuePair<string, string> item in defaultConfigItems)
		{
			stringBuilder.AppendLine(item.Key + "=" + item.Value);
		}
		File.AppendAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	/// <summary>
	/// 加载所有配置
	/// 从配置文件中读取所有基础配置项并更新属性
	/// </summary>
	public void LoadAll()
	{
		Card = ReadValue("Card", "");
		int x = ReadValue("WindowsX", 0);
		int y = ReadValue("WindowsY", 0);
		WindowPosition = new Point(x, y);
		Opacity = ReadValue("Opacity", 100);
		RememberPosition = ReadValue("RememberPosition", defaultValue: true);
	}

	/// <summary>
	/// default。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public async Task<T> ReadValueAsync<T>(string key, T defaultValue = default(T), string section = "Config")
	{
		return await Task.Run(() => ReadValue(key, defaultValue, section));
	}

	/// <summary>
	/// default。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public async Task WriteValueAsync<T>(string key, T defaultValue = default(T), string section = "Config")
	{
		await Task.Run(delegate
		{
			WriteValue(key, defaultValue, section);
		});
	}

	/// <summary>
	/// 移除Section异步。
	/// </summary>
	public async Task<bool> RemoveSectionAsync(string section)
	{
		return await Task.Run(() => RemoveSection(section));
	}

	/// <summary>
	/// Delete异步。
	/// </summary>
	public async Task DeleteAsync()
	{
		await Task.Run(delegate
		{
			Delete();
		});
	}

	/// <summary>
	/// Exists异步。
	/// </summary>
	public async Task<bool> ExistsAsync()
	{
		return await Task.Run(() => Exists());
	}

	private T ConvertValue<T>(string value, T defaultValue)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return defaultValue;
		}
		Type targetType = typeof(T);
		if (targetType == typeof(string))
		{
			return (T)(object)value;
		}
		try
		{
			if (targetType == typeof(int) && int.TryParse(value, out int intResult))
			{
				return (T)(object)intResult;
			}
			if (targetType == typeof(bool) && bool.TryParse(value, out bool boolResult))
			{
				return (T)(object)boolResult;
			}
			if (targetType == typeof(double) && double.TryParse(value, out double doubleResult))
			{
				return (T)(object)doubleResult;
			}
			if (targetType == typeof(float) && float.TryParse(value, out float floatResult))
			{
				return (T)(object)floatResult;
			}
			return (T)Convert.ChangeType(value, targetType);
		}
		catch
		{
			return defaultValue;
		}
	}

	/// <summary>
	/// 读取配置值
	/// 从配置文件的指定节中读取指定键的值
	/// </summary>
	/// <typeparam name="T">值的类型</typeparam>
	/// <param name="key">配置键名</param>
	/// <param name="defaultValue">默认值（如果读取失败或键不存在时返回）</param>
	/// <param name="section">配置节名称（默认为 "Config"）</param>
	/// <returns>读取到的配置值，失败时返回默认值</returns>
	public T ReadValue<T>(string key, T defaultValue = default(T), string section = "Config")
	{
		try
		{
			if (!File.Exists(path))
			{
				return defaultValue;
			}
			string[] array = File.ReadAllLines(path, Encoding.UTF8);
			bool flag = false;
			string[] array2 = array;
			// 遍历配置文件的所有行
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i].Trim();
				// 跳过空行和注释行
				if (string.IsNullOrEmpty(text) || text.StartsWith(";"))
				{
					continue;
				}
				// 检查是否是节标记 [Section]
				if (text.StartsWith("[") && text.EndsWith("]"))
				{
					if (flag)
					{
						break;
					}
					flag = text.Trim('[', ']').Equals(section, StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					// 只在目标节中查找键值对
					if (!flag || !text.Contains("="))
					{
						continue;
					}
				string[] array3 = text.Split('=', (char)2);
				if (array3.Length < 2)
				{
					continue;
				}
				string text2 = array3[0].Trim();
				// 移除行内注释（// 之后的内容）
				string text3 = array3[1].Split(new[] { "//" }, StringSplitOptions.None)[0].Trim();
					if (text2.Equals(key, StringComparison.OrdinalIgnoreCase))
					{
						return ConvertValue<T>(text3, defaultValue);
					}
				}
			}
		}
		catch
		{
			return defaultValue;
		}
		return defaultValue;
	}

	/// <summary>
	/// 写入配置值
	/// 向配置文件的指定节中写入指定键的值
	/// </summary>
	/// <typeparam name="T">值的类型</typeparam>
	/// <param name="key">配置键名</param>
	/// <param name="value">要写入的值</param>
	/// <param name="section">配置节名称（默认为 "Config"）</param>
	public void WriteValue<T>(string key, T value, string section = "Config")
	{
		string text = value.ToString();
		// 同步更新对应的属性
		switch (key)
		{
		case "Card":
			if (value is string card)
			{
				Card = card;
			}
			break;
		case "Opacity":
			if (value is int opacity)
			{
				Opacity = opacity;
			}
			break;
		case "WindowsX":
			if (value is int x)
			{
				WindowPosition = new Point(x, WindowPosition.Y);
			}
			break;
		case "WindowsY":
			if (value is int y)
			{
				WindowPosition = new Point(WindowPosition.X, y);
			}
			break;
		case "RememberPosition":
			if (value is bool rememberPosition)
			{
				RememberPosition = rememberPosition;
			}
			break;
		}
		List<string> list = new List<string>();
		if (File.Exists(path))
		{
			list.AddRange(File.ReadAllLines(path, Encoding.UTF8));
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int index = -1;
		for (int i = 0; i < list.Count; i++)
		{
			string text2 = list[i].Trim();
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				if (flag && !flag2)
				{
					list.Insert(i, key + "=" + text);
					flag2 = true;
					i++;
				}
				flag = text2.Trim('[', ']').Equals(section, StringComparison.OrdinalIgnoreCase);
				flag3 = flag3 || flag;
				if (flag)
				{
					index = i + 1;
				}
			}
			else
			{
				if (!flag || string.IsNullOrEmpty(text2) || text2.StartsWith(";"))
				{
					continue;
				}
				index = i + 1;
				if (text2.Contains("="))
				{
					string[] array = text2.Split(new char[1] { '=' }, 2);
					if (array.Length >= 2 && array[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
					{
						list[i] = key + "=" + text;
						flag2 = true;
					}
				}
			}
		}
		if (flag && !flag2 && flag3)
		{
			list.Insert(index, key + "=" + text);
			flag2 = true;
		}
		if (!flag3)
		{
			if (list.Count > 0 && !string.IsNullOrEmpty(list[list.Count - 1]))
			{
				list.Add("");
			}
			list.Add("[" + section + "]");
			list.Add(key + "=" + text);
		}
		File.WriteAllLines(path, list, Encoding.UTF8);
	}

	/// <summary>
	/// 移除Section。
	/// </summary>
	public bool RemoveSection(string section)
	{
		if (!File.Exists(path))
		{
			return false;
		}
		List<string> list = new List<string>(File.ReadAllLines(path, Encoding.UTF8));
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i].Trim();
			if (text.StartsWith("[") && text.EndsWith("]"))
			{
				if (flag)
				{
					flag2 = true;
					break;
				}
				flag = text.Trim('[', ']') == section;
			}
			if (flag)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (flag2)
		{
			File.WriteAllLines(path, list, Encoding.UTF8);
			return true;
		}
		return false;
	}

	/// <summary>
	/// Exists。
	/// </summary>
	public bool Exists()
	{
		return File.Exists(path);
	}

	/// <summary>
	/// Delete。
	/// </summary>
	public void Delete()
	{
		File.Delete(path);
	}

	/// <summary>
	/// 应用配置到全局
	/// 将配置文件中的所有配置项读取并应用到 Config 类的静态字段中
	/// </summary>
	public void ApplyToGlobal()
	{
		LoadAll();
		// 基础配置
		Config.g_Opacity = Opacity;
		Config.g_RememberPosition = RememberPosition;
		Config.g_CustomInputText = ReadValue("txtCustomInput", "");
		Config.g_IsMeowReminderSelected = ReadValue("rdoMeowReminder", defaultValue: false);
		Config.g_Fatigue = ReadValue("txtFatigue", 0);
		Config.g_CharacterCount = ReadValue("txtCharacterCount", 99);
		Config.g_RefreshTime = ReadValue("txtRefreshTime", -1);
		Config.g_HealthPercent = ReadValue("txtHealthPercent", 50);
		Config.g_FightAlignWithSample = ReadValue("chkFightAlignWithSample", false);
		Config.g_SkillClearEnabled = ReadValue("chkSkillClear", defaultValue: false);
		Config.g_DeathReviveEnabled = ReadValue("chkDeathRevive", defaultValue: false);
		Config.g_MaterialStorageEnabled = ReadValue("chkMaterialStorage", defaultValue: false);
		Config.g_ItemFilterEnabled = ReadValue("chkItemFilter", defaultValue: false);
		string text = ReadValue("txtMaterialCollection", "");
		Config.g_MaterialCollectionArray = ((!string.IsNullOrEmpty(text)) ? text.Split('*') : new string[0]);
		string text2 = ReadValue("txtMaterialShopping", "");
		Config.g_ShoppingCartArray = ((!string.IsNullOrEmpty(text2)) ? text2.Split('*') : new string[0]);
		Config.g_ClaimReward = ReadValue("chkClaimReward", defaultValue: false);
		Config.g_FirstTierAbyss = ReadValue("chkFirstTierAbyss", defaultValue: false);
		Config.g_ChosenDungeonLevel = ReadValue("cmbChosenDungeonLevel", 0);
		Config.g_LootProcessingMode = ReadValue("cmbLootProcessingMode", 0);
		Config.g_InventoryGold = ReadValue("txtInventoryGold", 0);
		Config.g_OtherEnabled = ReadValue("chkShopping", defaultValue: false);
		Config.g_OnedayDungeon = ReadValue("chkOneday", defaultValue: false);
		Config.g_OnedayFarmMin = ReadValue("txtOneday1", 17000);
		Config.g_OnedayFarmMax = ReadValue("txtOneday2", 41000);
		Config.g_ReputationRangeEnabled = false;
		Config.g_Life = ReadValue("chkLife", defaultValue: true);
		Config.g_Radiance = ReadValue("chkRadiance", defaultValue: true);
		Config.g_QianHai = ReadValue("chkQianHai", defaultValue: true);
		Config.g_SmartWhiteMapWeiyang = ReadValue("chkSmartWhiteMapWeiyang", defaultValue: false);
		Config.g_Map1Value = ReadValue("txtMap1", 0);
		Config.g_Map1Selection = ReadValue("cmbMap1", 0);
		Config.g_Map2Value = ReadValue("txtMap2", 0);
		Config.g_Map2Selection = ReadValue("cmbMap2", 0);
		Config.g_Map3Value = ReadValue("txtMap3", 0);
		Config.g_Map3Selection = ReadValue("cmbMap3", 0);
		Config.g_DlsEnabled = ReadValue("chkDls", defaultValue: false);
		Config.g_DlsValuemin = ReadValue("txtDls1", 0);
		Config.g_DlsValuemax = ReadValue("txtDls2", 0);
		Config.g_GridNavEnabled = ReadValue("chkGridNav", defaultValue: false);
		Config.g_BaiyunEnabled = ReadValue("chkBaiyun", defaultValue: false);
		Config.g_BaiyunValuemin = ReadValue("txtBaiyun1", 0);
		Config.g_BaiyunValuemax = ReadValue("txtBaiyun2", 0);
		Config.g_WearYurong = ReadValue("chkWearYurong", defaultValue: false);
		Config.g_ExchangeCubeForTicket = ReadValue("chkExchangeCubeForTicket", defaultValue: false);
		Config.g_ExchangeEssenceForTicket = ReadValue("chkExchangeEssenceForTicket", defaultValue: false);
		Config.g_ExchangeSoulForTicket = ReadValue("chkExchangeSoulForTicket", defaultValue: false);
		Config.g_PriorityMailEnabled = ReadValue("chkPriorityMailEnabled", defaultValue: false);
		Config.g_MailGetTicket = ReadValue("chkReceiveMailEnabled", defaultValue: false);
		Config.g_ReservedFragments = ReadValue("txtReservedFragments", 40);
		Config.g_Priority = ReadValue("cmbPriority", 0);
		Config.g_SpecialType = ReadValue("cmbSpecialType", 0);
		Config.g_SoloTicketMin = ReadValue("txtSp_O_SPmin", 1);
		Config.g_SoloTicketMax = ReadValue("txtSp_O_SPmax", 18);
		Config.g_SoloTradeMin = ReadValue("txtSp_O_JYmin", 1);
		Config.g_SoloTradeMax = ReadValue("txtSp_O_JYmax", 18);
		Config.g_SoloTrialMin = ReadValue("txtSp_O_SLmin", 1);
		Config.g_SoloTrialMax = ReadValue("txtSp_O_SLmax", 18);
		Config.g_SoloFullMapAfterStage = ReadValue("txtSp_O_QT", 1);
		Config.g_SoloEntryTicketAfterStage = ReadValue("txtSp_O_CT", 8);
		Config.g_SoloEntrySelection = ReadValue("cmbSp_CT", 0);
		Config.g_SoloDropRateSelection = ReadValue("cmbSp_DLL", 0);
		Config.g_SoloBrokenTicketEnabled = ReadValue("chkSp_PS", defaultValue: false);
		Config.g_TeamTicketMin = ReadValue("txtSp_T_SPmin", 1);
		Config.g_TeamTicketMax = ReadValue("txtSp_T_SPmax", 18);
		Config.g_TeamTradeMin = ReadValue("txtSp_T_JYmin", 1);
		Config.g_TeamTradeMax = ReadValue("txtSp_T_JYmax", 18);
		Config.g_TeamTrialMin = ReadValue("txtSp_T_SLmin", 1);
		Config.g_TeamTrialMax = ReadValue("txtSp_T_SLmax", 18);
		Config.g_TeamFullMapAfterStage = ReadValue("txtSp_T_QT", 0);
		Config.g_DecomposePercentage = ReadValue("txtFj_Count", 80);
		Config.g_DecomposeMin = ReadValue("txtFjYrlmin", 1);
		Config.g_DecomposeMax = ReadValue("txtFjYrlmax", 30);
		Config.g_JadeEntryFilterEnabled = ReadValue("chkFj_affixFilter", defaultValue: false);
		Config.g_DecomposeEssenceTradeType = ReadValue("cmbFj_YRTradeType", 0);
		Config.g_DecomposeJadeTradeType = ReadValue("cmbFj_BXYTradeTyp", 0);
		Config.g_DecomposeJadeGrade = ReadValue("cmbFj_BXYGrade", 0);
		Config.g_WashTicketEnabled = ReadValue("chkXpON", defaultValue: false);
		Config.g_WashSoloMin = ReadValue("txtXp_O_min", 9);
		Config.g_WashSoloMax = ReadValue("txtXp_O_max", 11);
		Config.g_WashSoloEntrySelection = ReadValue("cmbSp_OEntry", 0);
		Config.g_WashSoloMultiEntry = ReadValue("cmbSp_OProbability", 0);
		Config.g_WashTeamMin = ReadValue("txtXp_T_min", 9);
		Config.g_WashTeamMax = ReadValue("txtXp_T_max", 11);
		Config.g_WashTeamEntrySelection = ReadValue("cmbSp_TEntry", 0);
		Config.g_WashTeamMultiEntry = ReadValue("cmbSp_TProbability", 0);
		Config.g_NoWashTradeTicket = ReadValue("chkXp_Negation", defaultValue: false);
		Config.g_SingleTicketWashMax = ReadValue("txtXp_Count", 10);
		Config.g_WashJadeTradeType = ReadValue("cmbXp_BXYTradeTyp", 0);
		Config.g_WashJadeGrade = ReadValue("cmbXp_BXYGrade", 0);
		Config.g_FullMonsterEnabled = ReadValue("chkMgOn", defaultValue: false);
		Config.g_SoloFullMonsterMin = ReadValue("txtMg_O_min", 9);
		Config.g_SoloFullMonsterMax = ReadValue("txtMg_O_max", 11);
		Config.g_SoloTicketType = ReadValue("cmbOTradeType", 0);
		Config.g_TeamFullMonsterMin = ReadValue("txtMg_T_min", 9);
		Config.g_TeamFullMonsterMax = ReadValue("txtMg_T_max", 11);
		Config.g_TeamTicketType = ReadValue("cmbTTradeType", 0);
		Config.g_FullMonsterEssenceMin = ReadValue("txtMgYrlmin", 1);
		Config.g_FullMonsterEssenceMax = ReadValue("txtMgYrlmax", 30);
		Config.g_FullMonsterEssenceTradeType = ReadValue("cmbTradeType", 0);
		Config.g_ListEnabled = ReadValue("chkSjOn", defaultValue: false);
		Config.g_SoloListingEnabled2 = ReadValue("txtSjO", defaultValue: false);
		Config.g_SoloListingMin = ReadValue("txtSj_O_min", 8);
		Config.g_SoloListingMax = ReadValue("txtSj_O_max", 12);
		Config.g_TeamListingEnabled2 = ReadValue("txtSjT", defaultValue: false);
		Config.g_TeamListingMin = ReadValue("txtSj_T_min", 8);
		Config.g_TeamListingMax = ReadValue("txtSj_T_max", 12);
		Config.g_NoListEntryTicket = ReadValue("chkSj_denyEntry", defaultValue: false);
		Config.g_NoListFullMonsterTicket = ReadValue("chkSj_strangeEntry", defaultValue: false);
		Config.g_DefaultPrice = ReadValue("rdoDefault", defaultValue: false);
		Config.g_PriceHighLow = ReadValue("cmbComparison", 0);
		Config.g_PriceThreshold = ReadValue("txtSj_Conut", 0);
		Config.g_RoundTableEnabled = ReadValue("txtYzON", defaultValue: false);
		Config.g_TeamMemberCount = ReadValue("txtTeamMemberCount", 0);
		Config.g_IsCaptain = ReadValue("rdoCaptain", defaultValue: false);
	}
}
