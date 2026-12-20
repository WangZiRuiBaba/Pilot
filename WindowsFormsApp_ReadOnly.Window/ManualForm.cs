using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window
{
    /// <summary>
    /// 使用手册窗口（左侧章节导航 + 右侧富文本正文）。
    /// 来源：WeChat6.16 混淆类型 _7831D396（窗体原名 ManualForm，9 个控件）。
    /// 语义化说明：
    ///   _8E3D65A2  -> InitializeComponent
    ///   _533652B9  -> BuildManualSections   填充四章手册正文
    ///   FB15DBA7   -> CreateNavButtons      生成左侧章节按钮
    ///   _65BDB398  -> ShowSection           切换正文
    ///   _202E3037  -> SetActiveNavButton    高亮当前章节
    ///   B51CA907   -> dragging / _430654A4 -> dragOffset
    ///   _2891C695  -> navButtons / _8D21B5A8 -> activeNavButton / _3C9CC49B -> activeIndex
    ///   _278E6D89  -> sections（章节标题 -> 正文）
    ///   _3F9BCC3C  -> components
    /// </summary>
    public partial class ManualForm : Form
    {
        /// <summary>章节顺序，导航按钮与正文索引共用。</summary>
        private static readonly string[] SectionNames = { "准备活动", "游戏设置", "隐藏功能", "常见问题" };

        /// <summary>
        /// dragging。
        /// </summary>
        private bool dragging;

        /// <summary>
        /// drag偏移。
        /// </summary>
        private Point dragOffset = new Point(0, 0);

        /// <summary>
        /// nav按钮s。
        /// </summary>
        private readonly List<Button> navButtons = new List<Button>();

        /// <summary>
        /// activeNav按钮。
        /// </summary>
        private Button activeNavButton;

        /// <summary>
        /// active序号。
        /// </summary>
        private int activeIndex;

        /// <summary>
        /// sections。
        /// </summary>
        private readonly Dictionary<string, string> sections = new Dictionary<string, string>();

        public ManualForm()
        {
            InitializeComponent();
            BuildManualSections();
            CreateNavButtons();
            ShowSection(0);
        }

        /// <summary>
        /// 四章手册正文。原文与 WeChat6.16 完全一致（未做删改）。
        /// </summary>
        private void BuildManualSections()
        {
            sections["准备活动"] =
                "📚 准备活动指南\r\n\r\n" +
                "欢迎使用本系统！以下是快速上手指南：\r\n\r\n" +
                "【虚拟机环境】\r\n" +
                "   • 支持VM10,VM16版本\r\n" +
                "   • 支持Window10，Window7系统\r\n" +
                "   • 推荐Window7系统\r\n\r\n" +
                "【物理机环境】\r\n" +
                "   • 支持全系统\r\n\r\n" +
                "【键鼠环境】\r\n" +
                "   • 支持VNC键鼠(虚拟机自带，需手动开启)\r\n" +
                "   • 支持硬件键鼠(双头易键鼠6.4)\r\n" +
                "   • 推荐配置：虚拟机Window7系统 + VNC键鼠(硬件键鼠)\r\n\r\n" +
                "💡 提示：如有问题，请查看对常见问题章节。";

            sections["游戏设置"] =
                "🔐 游戏设置说明\r\n\r\n" +
                "【画面设置】\r\n" +
                "  • 请确定游戏窗口在虚拟机窗口左上角，如不在左上角，请查看【常见问题】相关解答\r\n" +
                "  • 游戏画面分辨率：比例【16：9】，分辨率【1067x600】\r\n" +
                "  • 关闭放大模式\r\n" +
                "  • UI设置-重置UI固定位置，点击【初始化】按钮\r\n\r\n" +
                "【按键设置】\r\n" +
                "  • 打开快捷键设置\r\n" +
                "  • 【默认】所有按键\r\n" +
                "  • 频道选择窗口：7\r\n" +
                "  • 邮件箱：8\r\n" +
                "  • 瞬移至赛丽亚房间：0\r\n" +
                "  • 装备库：=\r\n" +
                "  • 聚物(//移动物品)：V\r\n\r\n" +
                "【技能设置】\r\n" +
                "  • BUFF技能：Ctrl\r\n" +
                "  • BOSS技能：Alt\r\n" +
                "  • 其他随意摆放，注意！切勿放置前置技能如 剑魂【流心】【流心：跃】等\r\n\r\n" +
                "💡 提示：如有问题，请查看常见问题章节。";

            sections["隐藏功能"] =
                "⚡ 隐藏功能说明\r\n\r\n" +
                "【热键窗口】\r\n" +
                "   • Ctrl + D 【内存功能】(在配置界面) 注意！此功能有风险，存在制裁可能性！\r\n" +
                "   • Ctrl + K 【超级技能】(在日志界面) 注意！此功能有风险，存在制裁可能性！\r\n" +
                "   • Ctrl + F 【未央按钮】(在日志界面) ！\r\n\r\n" +
                "【物品栏】\r\n" +
                "   • 一号物品栏放置【对应数量的红玫瑰刷指定白图】\r\n" +
                "   • 二号物品栏放置【血药】(需要设置配置里吃药血量)\r\n" +
                "   • 五号物品栏放置【任意数量红玫瑰指定当前角色刷黄龙】\r\n" +
                "   • 六号物品栏放置【任意数量红玫瑰完成刷图任务】(相当于配置里的 [刷图角色] 功能)\r\n\r\n" +
                "【重刷时间】\r\n" +
                "   • -1 不操作，停止线程！\r\n" +
                "   • -2 关闭虚拟机！\r\n" +
                "   • -3 先关机虚拟机，再关机主机！\r\n\r\n" +
                "💡 提示：如有问题，请查看常见问题章节. ";

            sections["常见问题"] =
                "❓ 常见问题解答\r\n\r\n" +
                "【虚拟机相关】\r\n" +
                "Q: 连接虚拟机时\"初始化失败\"？\r\n" +
                "A: 多数出现在系统为Window10的虚拟机，一般是由于长时间脚本未连接虚拟机或多次连接导致，解决方法为重启虚拟机！\r\n\r\n" +
                "Q: 连接虚拟机时\"连接远程地址禁止访问\"？\r\n" +
                "A: 原因：未开启VNC，解决方法右键虚拟机子窗口\"设置\" - \"选项\" - \"VNC连接\" - \"启动VNC连接\" - \"确定\"！\r\n\r\n" +
                "【游戏相关】\r\n" +
                "Q: 游戏不在虚拟机窗口左上角？\r\n" +
                "A: 右键虚拟机桌面(win7-屏幕分辨率)(win10-显示设置)，调整分辨率为800x600，是否保留 点击恢复即可！\r\n\r\n" +
                "Q: 点不到NPC？\r\n" +
                "A: 多数原因为开启了放大模式，关闭即可！\r\n\r\n" +
                "Q: 拾取不到物品？\r\n" +
                "A: 多数是出现在脚本运行初期前几把，等待即可，如果之前 刷过白图 再却换到未央 也会拾取不到，这种必须重启虚拟机，重启脚本！\r\n\r\n";
        }

        /// <summary>
        /// 生成左侧章节导航按钮。
        /// </summary>
        private void CreateNavButtons()
        {
            int buttonWidth = 120;
            int buttonHeight = 35;
            int leftMargin = 10;
            int firstTop = 60;
            int verticalGap = 5;
            for (int i = 0; i < SectionNames.Length; i++)
            {
                Button button = new Button
                {
                    Text = SectionNames[i],
                    Size = new Size(buttonWidth, buttonHeight),
                    Location = new Point(leftMargin, firstTop + i * (buttonHeight + verticalGap)),
                    BackColor = Color.FromArgb(32, 32, 36),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Microsoft YaHei UI", 9f),
                    Cursor = Cursors.Hand,
                    Tag = i
                };
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 55);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 70, 75);
                button.Click += NavButton_Click;
                panelNav.Controls.Add(button);
                navButtons.Add(button);
            }
            if (navButtons.Count > 0)
            {
                SetActiveNavButton(navButtons[0], 0);
            }
        }

        /// <summary>
        /// Nav按钮_点击。
        /// </summary>
        private void NavButton_Click(object sender, EventArgs e)
        {
            if (sender is Button { Tag: not null } button)
            {
                int index = (int)button.Tag;
                ShowSection(index);
                SetActiveNavButton(button, index);
            }
        }

        /// <summary>
        /// 把选中按钮高亮，其余恢复常态。
        /// </summary>
        private void SetActiveNavButton(Button selected, int index)
        {
            if (activeNavButton != null)
            {
                activeNavButton.BackColor = Color.FromArgb(32, 32, 36);
                activeNavButton.Font = new Font("Microsoft YaHei UI", 9f);
            }
            selected.BackColor = Color.FromArgb(0, 122, 255);
            selected.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            activeNavButton = selected;
            activeIndex = index;
        }

        /// <summary>
        /// 按索引把正文切到对应章节。
        /// </summary>
        private void ShowSection(int index)
        {
            if (index < 0 || index >= SectionNames.Length)
            {
                return;
            }
            string key = SectionNames[index];
            if (sections.ContainsKey(key))
            {
                contentTextBox.Text = sections[key];
                contentTextBox.SelectionStart = 0;
                contentTextBox.SelectionLength = 0;
                contentTextBox.ScrollToCaret();
            }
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
                Point point = PointToScreen(e.Location);
                Location = new Point(point.X - dragOffset.X, point.Y - dragOffset.Y);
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
            WindowState = FormWindowState.Minimized;
        }

        /// <summary>
        /// btn关闭_点击。
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
