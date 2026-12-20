using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 免责声明窗体。
/// 原来用 MessageBox.Show 显示 439 字的免责声明，实测在部分机器上要么迟迟不出现、
/// 要么被多开实例互相挡住，用户看到的就是"双击没反应"。改成普通 Form 后
/// 出现时机可控、可以置顶、还能把文本选中复制。
/// </summary>
public sealed class DisclaimerForm : Form
{
    public DisclaimerForm(string text)
    {
        SuspendLayout();

        Text = "免责声明！";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = true;
        TopMost = true;
        ClientSize = new Size(680, 460);
        Font = new Font("Microsoft YaHei UI", 9F);

        var box = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Text = text ?? string.Empty,
            BackColor = SystemColors.Window,
        };

        var btnYes = new Button { Text = "是（同意）", DialogResult = DialogResult.Yes, Size = new Size(120, 32) };
        var btnNo = new Button { Text = "否（退出）", DialogResult = DialogResult.No, Size = new Size(120, 32) };
        btnYes.Click += (_, __) => { DialogResult = DialogResult.Yes; Close(); };
        btnNo.Click += (_, __) => { DialogResult = DialogResult.No; Close(); };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 52,
            Padding = new Padding(0, 10, 10, 10),
        };
        buttons.Controls.Add(btnNo);
        buttons.Controls.Add(btnYes);

        Controls.Add(box);
        Controls.Add(buttons);
        AcceptButton = btnYes;
        CancelButton = btnNo;

        ResumeLayout(false);
    }

    /// <summary>显示免责声明，用户点"是"返回 true。</summary>
    public static bool Confirm(string text)
    {
        using var form = new DisclaimerForm(text);
        return form.ShowDialog() == DialogResult.Yes;
    }
}
