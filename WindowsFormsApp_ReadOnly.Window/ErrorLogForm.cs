using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window
{
    /// <summary>
    /// 调试日志窗口。
    /// 来源：WeChat6.16 混淆类型 _D1ACE63A（窗体原名 ErrorLogForm，7 个控件）。
    /// 语义化说明：
    ///   _9436A308        -> InitializeComponent
    ///   _3632FC20        -> dragging            拖动状态
    ///   _31911313        -> dragOffset          拖动起点
    ///   C2B3AF0E         -> components          设计器容器
    ///   _16B2C203        -> InitializeLogHeader 写入首行标题
    ///   _4822AC0D        -> AppendLog           追加一行带时间戳的日志
    ///   _7833739F        -> FadeIn              淡入动画
    ///   SkillForm_Load   -> ErrorLogForm_Load   （反编译残留的错误事件名，已按窗体名更正）
    /// 接线：
    ///   QPNative._0433F50E -> QPNative.GetVars
    ///   Address._00BFDFBD  -> Address.UpdateAddress1
    ///   Address._638D760E  -> Address.UpdateAddress2
    ///   Log._453B1423      -> Log.ToMainInfo
    ///   Data.D30FAC10      -> 角色诊断（改为读取 Pilot 已有的角色指针/等级）
    /// </summary>
    public partial class ErrorLogForm : Form
    {
        /// <summary>
        /// dragging。
        /// </summary>
        private bool dragging;

        /// <summary>
        /// drag偏移。
        /// </summary>
        private Point dragOffset = new Point(0, 0);

        public ErrorLogForm()
        {
            InitializeComponent();
            lblTitle.Text = "📋 调试日志";
            LoadAddressFromCard();
        }

        /// <summary>
        /// 卡密模式下从 QP SDK 取 BaseAddress_0 文本基址表并刷新 Address。
        /// 与 WeChat6.16 构造里的两步 UpdateAddress 保持一致。
        /// </summary>
        private void LoadAddressFromCard()
        {
            try
            {
                string resData = QPNative.GetVars("BaseAddress_0");
                if (string.IsNullOrEmpty(resData))
                {
                    return;
                }
                Address.UpdateAddress1(resData);
                Address.UpdateAddress2(resData);
            }
            catch (Exception ex)
            {
                AppendLog("读取基址表失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 错误日志窗体_加载。
        /// </summary>
        private void ErrorLogForm_Load(object sender, EventArgs e)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
            TopMost = true;
            InitializeLogHeader();
            FadeIn();
        }

        /// <summary>
        /// 初始化ialize日志Header。
        /// </summary>
        private void InitializeLogHeader()
        {
            txtLogOutput.Text = "[调试日志窗口]\r\n";
        }

        /// <summary>
        /// 供其它模块跨线程追加日志。
        /// </summary>
        public void AppendLog(string message)
        {
            if (txtLogOutput.InvokeRequired)
            {
                Invoke((Action)delegate
                {
                    AppendLog(message);
                });
                return;
            }
            string time = DateTime.Now.ToString("HH:mm:ss");
            txtLogOutput.AppendText("[" + time + "] " + message + "\r\n");
            txtLogOutput.SelectionStart = txtLogOutput.Text.Length;
            txtLogOutput.SelectionLength = 0;
            txtLogOutput.ScrollToCaret();
        }

        /// <summary>
        /// btn调试_点击。
        /// </summary>
        private void btnDebug_Click(object sender, EventArgs e)
        {
            Log.ToMainInfo("===========================================");
            AppendLog("--- 诊断信息 ---");
            AppendLog("角色指针: 0x" + Data.GetRolePointer().ToString("X"));
            AppendLog("角色等级: " + Data.GetRoleLevel());
            AppendLog("角色血量: " + Data.GetRoleBlood() + " / " + Data.GetRoleMaxBlood());
            AppendLog("角色动作: " + Data.GetRoleAction() + "，角色状态: " + Data.GetRoleType());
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

        /// <summary>
        /// Fade在。
        /// </summary>
        private void FadeIn()
        {
            Opacity = 0.0;
            Timer timer = new Timer();
            timer.Interval = 20;
            timer.Tick += delegate
            {
                if (Opacity < 1.0)
                {
                    Opacity += 0.05;
                }
                else
                {
                    Opacity = 1.0;
                    timer.Stop();
                    timer.Dispose();
                }
            };
            timer.Start();
        }

    }
}
