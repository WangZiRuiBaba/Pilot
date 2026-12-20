// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _04B7D1B9 → SkillForm)
// 语义化窗体: SkillForm   WinForms 标题: 超级技能   控件数: 11   源行数: 1050
//
// 混淆名 → 语义名 对照（硬证据：Designer 里的 .Name / base.Name / 同构方法对齐）
//   _1E23F08A        → dragging                    （标题栏拖动状态）
//   _90A2AD1F        → dragOffset                  （拖动起点偏移）
//   _92BDAE8B        → extraTitle                  （构造时传入的副标题）
//   C79565B8         → skills                      （技能行缓存 List<SkillEntry>）
//   _299A080A        → components                  （IContainer）
//   _550F9AB2        → InitializeComponent
//   A2044F3F         → FadeIn
//   BCABFFBC         → FadeOutAndClose
//   _102E4032        → InitializePlaceholderTree
//   _3287E5BE        → BuildSkillTree
//   _739A3DA4        → FindSkillStructBySkillId    （按技能编号遍历技能栏找结构体）
//   _8D91383B        → UpdateNodeText
//   _5F2FF303        → CollectModifiedNodes
//   C43F252C         → ApplyConfigLines
//   E217BE3B         → ApplyConfigItem
//   _03B52DAE        → SkillEntry
//   _9C2E26A4<,>     → SkillEditTag                （Type + Skill）
//   _682FB10B<,,>    → SkillEditTag                （Type + Skill + Index，成长属性专用）
//   _35B83038        → 已内联为 LINQ 谓词
//   D39B1124 / _93BF473C / _65A33126 / A09FD991 / _8A0BDD10 → 反编译状态的闭包与 CallSite 缓存，已内联
//
// 6.16 → Pilot 接线映射
//   Data.FC208828()          → Data.GetRolePointer()
//   Data.A5A7CA96()          → Data.GetSkillTable()
//   Data.F237D99E(id)        → Data.GetSkillGrowthValues(id)
//   Data._79AAB00B(id)       → Data.GetSkillGrowthPointers(id)
//   Data.DF127995().Item2    → Data.GetOccupation().Item2
//   _6B9749A3._48211588(n)   → DRV.Instance.SetProcess(n)
//   _6B9749A3.ReadInt        → DRV.Instance.ReadInt
//   _6B9749A3._623F549B      → DRV.Instance.ReadInt64
//   _6B9749A3.A5383CBA       → DRV.Instance.WriteInt
//   _6B9749A3._8E3F5F27      → DRV.Instance.WriteInt64
//   _6B9749A3._6528E62D      → DRV.Instance.WriteFloat
//   Log._3E91F815(msg, lvl)  → Log.ToMainInfo / ToMainSuccess / ToMainError
// ============================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window
{
	/// <summary>
	/// ⚔️ 超级技能 —— 读取角色技能全表，支持双击修改等级/无色/冷却/成长属性/伤害，并可存盘/载入配置。
	/// </summary>
	public partial class SkillForm : Form
	{
		/// <summary>
		/// 技能行数据（对应混淆类 _03B52DAE）。
		/// </summary>
		internal sealed class SkillEntry
		{
			/// <summary>技能名称（_1226ACA9）</summary>
			public string Name;
			/// <summary>技能编号 ID（A61A291E）</summary>
			public int SkillId;
			/// <summary>当前等级（_3628200C）</summary>
			public int Level;
			/// <summary>等级上限（B02E610C）</summary>
			public int MaxLevel;
			/// <summary>冷却毫秒（_02B309AD）</summary>
			public int CooldownMs;
			/// <summary>成长属性条数（_638580A0）</summary>
			public int GrowthCount;
			/// <summary>技能结构体指针（_691BDB39）</summary>
			public long StructPointer;
			/// <summary>无色小晶块消耗（_4D33DAA2）</summary>
			public int NoColorCost;
			/// <summary>保留列 8（EC185701）</summary>
			public string Extra8;
			/// <summary>保留列 9（_14128F87）</summary>
			public string Extra9;
			/// <summary>保留列 10（F92A7000）</summary>
			public string Extra10;
			/// <summary>最低学习等级（A2917F01）</summary>
			public int MinLearnLevel;
			/// <summary>技能精通（_6291CD8E）</summary>
			public int Mastery;
			/// <summary>保留列 13（_7284D822）</summary>
			public string Extra13;
			/// <summary>伤害倍率（FB95EC88）</summary>
			public float Damage;
		}

		/// <summary>
		/// 双击编辑节点携带的上下文（对应混淆泛型 _9C2E26A4 / _682FB10B）。
		/// </summary>
		internal sealed class SkillEditTag
		{
			/// <summary>
			/// 类型。
			/// </summary>
			public string Type;
			/// <summary>
			/// 技能。
			/// </summary>
			public SkillEntry Skill;
			/// <summary>
			/// 序号。
			/// </summary>
			public int Index = -1;
		}

		/// <summary>
		/// extra标题。
		/// </summary>
		private readonly string extraTitle;
		/// <summary>
		/// skills。
		/// </summary>
		private readonly List<SkillEntry> skills = new List<SkillEntry>();
		/// <summary>
		/// dragging。
		/// </summary>
		private bool dragging;
		/// <summary>
		/// drag偏移。
		/// </summary>
		private Point dragOffset = new Point(0, 0);
		/// <summary>
		/// extra标题。
		/// </summary>
		public SkillForm(string extraTitle = "")
		{
			InitializeComponent();
			this.extraTitle = extraTitle;
			lblTitle.Text = string.IsNullOrEmpty(extraTitle) ? "⚔️ 超级技能" : "⚔️ 超级技能 - " + extraTitle;
			base.KeyPreview = true;
			treeViewSkills.NodeMouseDoubleClick += treeViewSkills_NodeMouseDoubleClick;
		}

		/// <summary>
		/// 技能窗体_加载。
		/// </summary>
		private void SkillForm_Load(object sender, EventArgs e)
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
			FadeIn();
			DRV.Instance.SetProcess("DNF.exe");
			InitializePlaceholderTree();
		}

		/// <summary>
		/// 初始占位树（对应 _102E4032）：刷新前先给一个 Skill 根节点。
		/// </summary>
		private void InitializePlaceholderTree()
		{
			treeViewSkills.Nodes.Clear();
			treeViewSkills.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular);
			treeViewSkills.ItemHeight = 22;
			TreeNode root = treeViewSkills.Nodes.Add("Skill");
			root.ForeColor = Color.White;
			root.NodeFont = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
			treeViewSkills.ExpandAll();
		}

		/// <summary>
		/// btn刷新_点击。
		/// </summary>
		private void btnRefresh_Click(object sender, EventArgs e)
		{
			try
			{
				Log.ToMainInfo("🔄 正在读取技能数据...");
				if (Data.GetRolePointer() == 0L)
				{
					MessageBox.Show("未检测到角色数据，请确保游戏已进入角色！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
				List<List<object>> table = Data.GetSkillTable();
				if (table == null || table.Count == 0)
				{
					MessageBox.Show("未读取到技能数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
				skills.Clear();
				foreach (List<object> row in table)
				{
					skills.Add(new SkillEntry
					{
						Name = row[0].ToString(),
						SkillId = Convert.ToInt32(row[1]),
						Level = Convert.ToInt32(row[2]),
						MaxLevel = Convert.ToInt32(row[3]),
						CooldownMs = Convert.ToInt32(row[4]),
						GrowthCount = Convert.ToInt32(row[5]),
						StructPointer = Convert.ToInt64(row[6]),
						NoColorCost = Convert.ToInt32(row[7]),
						Extra8 = row[8].ToString(),
						Extra9 = row[9].ToString(),
						Extra10 = row[10].ToString(),
						MinLearnLevel = Convert.ToInt32(row[11]),
						Mastery = Convert.ToInt32(row[12]),
						Extra13 = row[13].ToString(),
						Damage = Convert.ToSingle(row[14])
					});
				}
				BuildSkillTree();
				Log.ToMainSuccess($"✅ 成功读取 {skills.Count} 个技能");
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 读取技能失败: " + ex.Message);
				MessageBox.Show("读取技能失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		/// <summary>
		/// 建树（对应 _3287E5BE）：根 = 职业名，子 = 技能名[ID]（红字），
		/// 再挂技能精通 / 最低学习等级 / 技能等级 / 技能无色 / 技能冷却 / 技能指针 / 等级上限 / 成长属性 / 技能伤害。
		/// </summary>
		private void BuildSkillTree()
		{
			treeViewSkills.Nodes.Clear();
			treeViewSkills.ItemHeight = 22;
			treeViewSkills.CheckBoxes = false;
			string occupation = Data.GetOccupation().Item2;
			TreeNode root = treeViewSkills.Nodes.Add(occupation ?? "");
			root.ForeColor = Color.White;
			root.NodeFont = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
			foreach (SkillEntry skill in skills)
			{
				TreeNode skillNode = root.Nodes.Add($"{skill.Name}[{skill.SkillId}]");
				skillNode.ForeColor = Color.Red;
				skillNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				skillNode.Tag = skill;

				skillNode.Nodes.Add($"技能精通=[{skill.Mastery}]").ForeColor = Color.White;
				skillNode.Nodes.Add($"最低学习等级=[{skill.MinLearnLevel}]").ForeColor = Color.White;

				TreeNode levelNode = skillNode.Nodes.Add($"技能等级[双击修改] 当前值={skill.Level}");
				levelNode.ForeColor = Color.Lime;
				levelNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				levelNode.Tag = new SkillEditTag { Type = "技能等级", Skill = skill };

				TreeNode noColorNode = skillNode.Nodes.Add($"技能无色[双击修改] 当前值={skill.NoColorCost}");
				noColorNode.ForeColor = Color.Lime;
				noColorNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				noColorNode.Tag = new SkillEditTag { Type = "技能无色", Skill = skill };

				TreeNode cooldownNode = skillNode.Nodes.Add($"技能冷却[双击修改] 当前值={(float)skill.CooldownMs / 1000f:F2}");
				cooldownNode.ForeColor = Color.Lime;
				cooldownNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				cooldownNode.Tag = new SkillEditTag { Type = "技能冷却", Skill = skill };

				skillNode.Nodes.Add($"技能指针[{skill.StructPointer:X16}]").ForeColor = Color.White;
				skillNode.Nodes.Add($"等级上限[{skill.MaxLevel}]").ForeColor = Color.White;

				TreeNode growthNode = skillNode.Nodes.Add($"成长属性[{skill.GrowthCount}]");
				growthNode.ForeColor = Color.White;
				growthNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				if (skill.StructPointer > 0)
				{
					try
					{
						List<float> values = Data.GetSkillGrowthValues(skill.SkillId);
						for (int i = 0; i < values.Count; i++)
						{
							TreeNode growthItem = growthNode.Nodes.Add($"成长属性{i + 1}[双击修改],当前值={values[i]:F0}");
							growthItem.ForeColor = Color.Lime;
							growthItem.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
							growthItem.Tag = new SkillEditTag { Type = "成长属性", Skill = skill, Index = i };
						}
					}
					catch
					{
					}
				}

				TreeNode damageRoot = skillNode.Nodes.Add("技能伤害[1]");
				damageRoot.ForeColor = Color.White;
				damageRoot.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				TreeNode damageNode = damageRoot.Nodes.Add($"伤害属性[双击修改],当前值={skill.Damage:F0}");
				damageNode.ForeColor = Color.Lime;
				damageNode.NodeFont = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
				damageNode.Tag = new SkillEditTag { Type = "技能伤害", Skill = skill };
			}
			treeViewSkills.ExpandAll();
		}

		/// <summary>
		/// treeView技能s_节点鼠标双点击。
		/// </summary>
		private void treeViewSkills_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			TreeNode node = e.Node;
			if (node.Tag == null || !(node.Tag is SkillEditTag tag))
			{
				return;
			}
			try
			{
				string editType = tag.Type;
				SkillEntry skill = tag.Skill;
				string nodeText = node.Text;
				string oldValue = "";
				Match match = Regex.Match(nodeText, "当前值=([0-9.]+)");
				if (match.Success)
				{
					oldValue = match.Groups[1].Value;
				}
				string prompt = "请输入修改的数值";
				if (editType == "技能冷却")
				{
					prompt = "请输入冷却时间（秒）\n提示：1秒 = 1000毫秒";
				}
				using (Form dialog = new Form())
				{
					dialog.Text = nodeText.Split('[')[0];
					dialog.Size = new Size(400, 180);
					dialog.StartPosition = FormStartPosition.CenterParent;
					dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
					dialog.MaximizeBox = false;
					dialog.MinimizeBox = false;
					Label label = new Label
					{
						Text = prompt,
						Location = new Point(20, 20),
						Size = new Size(360, 40),
						Font = new Font("Microsoft YaHei UI", 9f)
					};
					TextBox textBox = new TextBox
					{
						Text = oldValue,
						Location = new Point(20, 65),
						Size = new Size(340, 25),
						Font = new Font("Microsoft YaHei UI", 10f)
					};
					Button okButton = new Button
					{
						Text = "确定",
						DialogResult = DialogResult.OK,
						Location = new Point(200, 100),
						Size = new Size(80, 30),
						Font = new Font("Microsoft YaHei UI", 9f)
					};
					Button cancelButton = new Button
					{
						Text = "取消",
						DialogResult = DialogResult.Cancel,
						Location = new Point(290, 100),
						Size = new Size(80, 30),
						Font = new Font("Microsoft YaHei UI", 9f)
					};
					dialog.Controls.AddRange(new Control[4] { label, textBox, okButton, cancelButton });
					dialog.AcceptButton = okButton;
					dialog.CancelButton = cancelButton;
					if (dialog.ShowDialog() != DialogResult.OK)
					{
						return;
					}
					string newValue = textBox.Text.Trim();
					if (string.IsNullOrEmpty(newValue))
					{
						return;
					}
					if (ModifySkillAttribute(editType, skill, newValue, tag))
					{
						UpdateNodeText(node, editType, newValue);
						node.ForeColor = Color.Lime;
						Log.ToMainSuccess("✅ 修改 " + skill.Name + " 的 " + editType + " 成功");
					}
					else
					{
						MessageBox.Show("修改失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 修改属性失败: " + ex.Message);
				MessageBox.Show("修改失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		/// <summary>
		/// 写入内存（对应 ModifySkillAttribute）。
		/// </summary>
		private bool ModifySkillAttribute(string editType, SkillEntry skill, string newValue, SkillEditTag tag)
		{
			try
			{
				DRV drv = DRV.Instance;
				long rolePointer = Data.GetRolePointer();
				if (rolePointer == 0L)
				{
					return false;
				}
				long structPointer = FindSkillStructBySkillId(rolePointer, skill.SkillId);
				if (structPointer == 0L)
				{
					return false;
				}
				switch (editType)
				{
				case "技能等级":
				{
					long maxLevelValue = drv.ReadInt64(structPointer + Address.技能上限等级);
					return drv.WriteInt64(structPointer + Address.技能等级 - 8, maxLevelValue);
				}
				case "技能无色":
				{
					if (int.TryParse(newValue, out int cost))
					{
						long costPointer = drv.ReadInt64(structPointer + Address.技能无色);
						if (costPointer > 0)
						{
							bool written = drv.WriteInt(costPointer, cost);
							bool writtenExtra = drv.WriteInt(costPointer + 8, cost);
							return written && writtenExtra;
						}
					}
					break;
				}
				case "技能冷却":
				{
					if (float.TryParse(newValue, out float seconds))
					{
						int cooldownMs = (int)(seconds * 1000f);
						int level = drv.ReadInt(structPointer + Address.技能等级);
						long cooldownTable = drv.ReadInt64(structPointer + Address.技能冷却 + drv.ReadInt(Address.转职判断偏移) * 24);
						return drv.WriteInt(cooldownTable + level * 4 - 4, cooldownMs);
					}
					break;
				}
				case "成长属性":
				{
					if (float.TryParse(newValue, out float growthValue))
					{
						int index = tag.Index;
						List<long> pointers = Data.GetSkillGrowthPointers(skill.SkillId);
						if (index >= 0 && index < pointers.Count)
						{
							return drv.WriteFloat(pointers[index], growthValue);
						}
					}
					break;
				}
				case "技能伤害":
				{
					if (float.TryParse(newValue, out float damage))
					{
						return drv.WriteFloat(structPointer + Address.技能伤害偏移, damage);
					}
					break;
				}
				}
				return false;
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 修改内存失败: " + ex.Message);
				return false;
			}
		}

		/// <summary>
		/// 按技能编号 ID 遍历技能栏找技能结构体（对应 _739A3DA4）。
		/// 注意：与 Data.GetSkillStructPointer 的“按 ID 索引直接寻址”不同，这里逐个比对技能编号。
		/// </summary>
		private long FindSkillStructBySkillId(long rolePointer, int skillId)
		{
			try
			{
				DRV drv = DRV.Instance;
				long skillBar = drv.ReadInt64(rolePointer + Address.技能栏);
				if (skillBar == 0L)
				{
					return 0L;
				}
				int skillKind = drv.ReadInt(rolePointer + Address.技能判断);
				long rangeStart = drv.ReadInt64(skillBar + skillKind * 40 + Address.技能栏偏移);
				int count = (int)((drv.ReadInt64(skillBar + skillKind * 40 + Address.技能栏偏移 + 8) - rangeStart) / 24);
				for (int i = 0; i < count; i++)
				{
					long entry = drv.ReadInt64(drv.ReadInt64(rangeStart + i * 24) + 16) - 16;
					if (entry > 0 && drv.ReadInt(entry + Address.技能编号ID) == skillId)
					{
						return entry;
					}
				}
				return 0L;
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 获取技能指针失败: " + ex.Message);
				return 0L;
			}
		}

		/// <summary>
		/// 修改成功后刷新节点文本（对应 _8D91383B）。
		/// </summary>
		private void UpdateNodeText(TreeNode node, string editType, string newValue)
		{
			switch (editType)
			{
			case "技能等级":
				node.Text = "技能等级[双击修改] 当前值=" + newValue;
				break;
			case "技能无色":
				node.Text = "技能无色[双击修改] 当前值=" + newValue;
				break;
			case "技能冷却":
				node.Text = "技能冷却[双击修改] 当前值=" + newValue;
				break;
			case "成长属性":
			{
				Match match = Regex.Match(node.Text, "成长属性(\\d+)");
				if (match.Success)
				{
					int index = int.Parse(match.Groups[1].Value);
					node.Text = $"成长属性{index}[双击修改],当前值={newValue}";
				}
				break;
			}
			case "技能伤害":
				node.Text = "伤害属性[双击修改],当前值=" + newValue;
				break;
			}
		}

		/// <summary>
		/// btn保存_点击。
		/// </summary>
		private void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				List<string> lines = new List<string>();
				if (treeViewSkills.Nodes.Count > 0)
				{
					CollectModifiedNodes(treeViewSkills.Nodes[0], lines);
				}
				if (lines.Count == 0)
				{
					MessageBox.Show("未发现修改的属性，请修改属性后再保存！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				string occupation = Data.GetOccupation().Item2;
				string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Skill");
				if (!Directory.Exists(directory))
				{
					Directory.CreateDirectory(directory);
				}
				string fileName = occupation + ".txt";
				File.WriteAllLines(Path.Combine(directory, fileName), lines, Encoding.GetEncoding("GBK"));
				MessageBox.Show($"属性文件 {fileName} 已保存到 Skill 文件夹\n共保存 {lines.Count} 个修改项", "保存成功", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				Log.ToMainSuccess("💾 配置已保存到: Skill\\" + fileName);
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 保存配置失败: " + ex.Message);
				MessageBox.Show("保存失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		/// <summary>
		/// 收集已修改节点（对应 _5F2FF303）：只收绿色（Lime）且有 Tag 的叶子。
		/// </summary>
		private void CollectModifiedNodes(TreeNode node, List<string> lines)
		{
			if (node == null)
			{
				return;
			}
			if (node.ForeColor == Color.Lime && node.Tag != null && node.Tag is SkillEditTag tag)
			{
				try
				{
					string editType = tag.Type;
					SkillEntry skill = tag.Skill;
					Match match = Regex.Match(node.Text, "当前值=([0-9.]+)");
					if (match.Success)
					{
						string value = match.Groups[1].Value;
						string skillName = skill.Name;
						int skillId = skill.SkillId;
						string key = "";
						string savedValue = value;
						switch (editType)
						{
						case "技能等级":
							key = "技能等级[双击修改]";
							savedValue = "";
							break;
						case "技能无色":
							key = "技能无色[双击修改]";
							break;
						case "技能冷却":
							key = "技能冷却[双击修改]";
							break;
						case "成长属性":
							key = $"属性{tag.Index + 1}";
							break;
						case "技能伤害":
							key = "技能伤害[双击修改]";
							break;
						}
						if (!string.IsNullOrEmpty(key))
						{
							lines.Add(string.IsNullOrEmpty(savedValue)
								? $"{key}|{skillName}[{skillId}]"
								: $"{key}={savedValue}|{skillName}[{skillId}]");
						}
					}
				}
				catch (Exception ex)
				{
					Log.ToMainError("❌ 收集节点失败: " + ex.Message);
				}
			}
			foreach (TreeNode child in node.Nodes)
			{
				CollectModifiedNodes(child, lines);
			}
		}

		/// <summary>
		/// btn加载_点击。
		/// </summary>
		private void btnLoad_Click(object sender, EventArgs e)
		{
			try
			{
				using (OpenFileDialog dialog = new OpenFileDialog())
				{
					dialog.Filter = "文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
					dialog.Title = "选择配置文件";
					string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Skill");
					if (!Directory.Exists(directory))
					{
						Directory.CreateDirectory(directory);
					}
					dialog.InitialDirectory = directory;
					if (dialog.ShowDialog() != DialogResult.OK)
					{
						return;
					}
					string[] lines = File.ReadAllLines(dialog.FileName, Encoding.GetEncoding("GBK"));
					if (lines.Length == 0)
					{
						MessageBox.Show("配置文件为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					else if (ApplyConfigLines(lines) > 0)
					{
						BuildSkillTree();
						Log.ToMainSuccess("📂 配置已加载: " + Path.GetFileName(dialog.FileName));
					}
					else
					{
						MessageBox.Show("选择的配置文件跟当前职业不符合", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 加载配置失败: " + ex.Message);
				MessageBox.Show("加载失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		/// <summary>
		/// 逐行应用配置文件（对应 C43F252C），返回成功条数。
		/// 行格式：<c>技能等级[双击修改]|技能名[ID]</c> 或 <c>属性N=值|技能名[ID]</c>。
		/// </summary>
		private int ApplyConfigLines(string[] lines)
		{
			int applied = 0;
			try
			{
				long rolePointer = Data.GetRolePointer();
				if (rolePointer == 0L)
				{
					MessageBox.Show("未检测到角色数据！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return 0;
				}
				foreach (string line in lines)
				{
					if (string.IsNullOrWhiteSpace(line))
					{
						continue;
					}
					string[] parts = line.Split('|');
					if (parts.Length != 2)
					{
						continue;
					}
					string key = parts[0].Trim();
					Match match = Regex.Match(parts[1].Trim(), "\\[(\\d+)\\]");
					if (!match.Success)
					{
						continue;
					}
					int skillId = int.Parse(match.Groups[1].Value);
					SkillEntry skill = skills.FirstOrDefault(entry => entry.SkillId == skillId);
					if (skill != null && ApplyConfigItem(key, skill, rolePointer))
					{
						applied++;
					}
				}
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 应用配置失败: " + ex.Message);
			}
			return applied;
		}

		/// <summary>
		/// 应用单条配置（对应 E217BE3B）。
		/// 注意「技能冷却」这里用的是 Address.技能冷却_2 + 等级上限索引，与双击编辑的二级索引写法不同 —— 与 6.16 一致。
		/// </summary>
		private bool ApplyConfigItem(string key, SkillEntry skill, long rolePointer)
		{
			try
			{
				DRV drv = DRV.Instance;
				long structPointer = FindSkillStructBySkillId(rolePointer, skill.SkillId);
				if (structPointer == 0L)
				{
					return false;
				}
				string value = "";
				if (key.Contains("="))
				{
					string[] pair = key.Split('=');
					if (pair.Length == 2)
					{
						value = pair[1].Trim();
					}
				}
				else
				{
					Match match = Regex.Match(key, "当前值=([0-9.]+)");
					if (match.Success)
					{
						value = match.Groups[1].Value;
					}
				}
				if (key.Contains("技能等级"))
				{
					long maxLevelValue = drv.ReadInt64(structPointer + Address.技能上限等级);
					return drv.WriteInt64(structPointer + Address.技能等级 - 8, maxLevelValue);
				}
				if (key.Contains("技能无色"))
				{
					if (int.TryParse(value, out int cost))
					{
						long costPointer = drv.ReadInt64(structPointer + Address.技能无色);
						if (costPointer > 0)
						{
							bool written = drv.WriteInt(costPointer, cost);
							bool writtenExtra = drv.WriteInt(costPointer + 8, cost);
							return written && writtenExtra;
						}
					}
				}
				else if (key.Contains("技能冷却"))
				{
					if (float.TryParse(value, out float seconds))
					{
						int cooldownMs = (int)(seconds * 1000f);
						int level = drv.ReadInt(structPointer + Address.技能上限等级);
						long cooldownTable = drv.ReadInt64(structPointer + Address.技能冷却_2);
						return drv.WriteInt(cooldownTable + level * 4 - 4, cooldownMs);
					}
				}
				else if ((key.Contains("属性") || key.Contains("成长属性")) && !key.Contains("固定"))
				{
					Match match = Regex.Match(key, "属性(\\d+)");
					if (match.Success && float.TryParse(value, out float growthValue))
					{
						int index = int.Parse(match.Groups[1].Value) - 1;
						List<long> pointers = Data.GetSkillGrowthPointers(skill.SkillId);
						if (index >= 0 && index < pointers.Count)
						{
							return drv.WriteFloat(pointers[index], growthValue);
						}
					}
				}
				else if ((key.Contains("技能伤害") || key.Contains("伤害属性")) && float.TryParse(value, out float damage))
				{
					return drv.WriteFloat(structPointer + Address.技能伤害偏移, damage);
				}
				return false;
			}
			catch (Exception ex)
			{
				Log.ToMainError("❌ 应用配置项失败: " + ex.Message);
				return false;
			}
		}

		/// <summary>
		/// btn应用_点击。
		/// </summary>
		private void btnApply_Click(object sender, EventArgs e)
		{
			Log.ToMainSuccess("✅ 技能配置已生效（修改已实时写入内存）");
			MessageBox.Show("当前所有修改已实时写入到游戏内存中", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		/// <summary>
		/// Fade在。
		/// </summary>
		private void FadeIn()
		{
			base.Opacity = 0.0;
			Timer timer = new Timer();
			timer.Interval = 10;
			timer.Tick += delegate
			{
				if (base.Opacity < 1.0)
				{
					base.Opacity += 0.05;
				}
				else
				{
					timer.Stop();
				}
			};
			timer.Start();
		}

		/// <summary>
		/// Fade输出与关闭。
		/// </summary>
		private void FadeOutAndClose(Action afterFadeOut)
		{
			Timer timer = new Timer();
			timer.Interval = 10;
			timer.Tick += delegate
			{
				if (base.Opacity > 0.0)
				{
					base.Opacity -= 0.05;
				}
				else
				{
					timer.Stop();
					afterFadeOut?.Invoke();
				}
			};
			timer.Start();
		}

		/// <summary>
		/// panelHeader_鼠标按下。
		/// </summary>
		private void panelHeader_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				dragging = true;
				dragOffset = new Point(e.X, e.Y);
			}
		}

		/// <summary>
		/// panelHeader_鼠标移动。
		/// </summary>
		private void panelHeader_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				Point screenPoint = PointToScreen(e.Location);
				base.Location = new Point(screenPoint.X - dragOffset.X, screenPoint.Y - dragOffset.Y);
			}
		}

		/// <summary>
		/// panelHeader_鼠标抬起。
		/// </summary>
		private void panelHeader_MouseUp(object sender, MouseEventArgs e)
		{
			dragging = false;
		}

		/// <summary>
		/// btn最小imize_点击。
		/// </summary>
		private void btnMinimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		/// <summary>
		/// btn关闭_点击。
		/// </summary>
		private void btnClose_Click(object sender, EventArgs e)
		{
			FadeOutAndClose(delegate
			{
				Close();
			});
		}

		/// <summary>
		/// 在窗体Closing。
		/// </summary>
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			try
			{
			}
			finally
			{
				base.OnFormClosing(e);
			}
		}

	}
}
