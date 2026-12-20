using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// ErrorLogForm 设计器代码
/// </summary>
public partial class ErrorLogForm
{
	#region 控件字段声明

        /// <summary>
        /// components。
        /// </summary>
        private IContainer components;

        /// <summary>
        /// panelHeader。
        /// </summary>
        private Panel panelHeader;

        /// <summary>
        /// btn最小imize。
        /// </summary>
        private Button btnMinimize;

        /// <summary>
        /// btn关闭。
        /// </summary>
        private Button btnClose;

        /// <summary>
        /// lbl标题。
        /// </summary>
        private Label lblTitle;

        /// <summary>
        /// txt日志输出。
        /// </summary>
        private RichTextBox txtLogOutput;

        /// <summary>
        /// btn调试。
        /// </summary>
        private Button btnDebug;

	#endregion

        /// <summary>
        /// 释放。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// 初始化ializeComponent。
        /// </summary>
        private void InitializeComponent()
        {
            components = new Container();
            panelHeader = new Panel();
            btnMinimize = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            txtLogOutput = new RichTextBox();
            btnDebug = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();
            panelHeader.BackColor = Color.FromArgb(45, 45, 48);
            panelHeader.Controls.Add(btnMinimize);
            panelHeader.Controls.Add(btnClose);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(600, 40);
            panelHeader.TabIndex = 0;
            panelHeader.MouseDown += panelHeader_MouseDown;
            panelHeader.MouseMove += panelHeader_MouseMove;
            panelHeader.MouseUp += panelHeader_MouseUp;
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.BackColor = Color.FromArgb(45, 45, 48);
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 64);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(520, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(40, 40);
            btnMinimize.TabIndex = 2;
            btnMinimize.Text = "─";
            btnMinimize.UseVisualStyleBackColor = false;
            btnMinimize.Click += btnMinimize_Click;
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(45, 45, 48);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(560, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 12f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(12, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(99, 22);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋 调试日志";
            txtLogOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLogOutput.BackColor = Color.FromArgb(30, 30, 30);
            txtLogOutput.BorderStyle = BorderStyle.None;
            txtLogOutput.Font = new Font("Consolas", 10f);
            txtLogOutput.ForeColor = Color.White;
            txtLogOutput.Location = new Point(12, 50);
            txtLogOutput.Name = "txtLogOutput";
            txtLogOutput.ReadOnly = true;
            txtLogOutput.Size = new Size(576, 310);
            txtLogOutput.TabIndex = 1;
            txtLogOutput.Text = "";
            btnDebug.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDebug.BackColor = Color.FromArgb(40, 167, 69);
            btnDebug.FlatAppearance.BorderSize = 0;
            btnDebug.FlatStyle = FlatStyle.Flat;
            btnDebug.Font = new Font("微软雅黑", 10f, FontStyle.Bold);
            btnDebug.ForeColor = Color.White;
            btnDebug.Location = new Point(498, 370);
            btnDebug.Name = "btnDebug";
            btnDebug.Size = new Size(90, 35);
            btnDebug.TabIndex = 2;
            btnDebug.Text = "🐛 调试";
            btnDebug.UseVisualStyleBackColor = false;
            btnDebug.Click += btnDebug_Click;
            AutoScaleDimensions = new SizeF(6f, 12f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(37, 37, 38);
            ClientSize = new Size(600, 420);
            Controls.Add(btnDebug);
            Controls.Add(txtLogOutput);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ErrorLogForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "调试日志";
            Load += ErrorLogForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }
}
