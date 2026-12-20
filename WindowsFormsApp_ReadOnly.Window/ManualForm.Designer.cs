using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// ManualForm 设计器代码
/// </summary>
public partial class ManualForm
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
        /// btn关闭。
        /// </summary>
        private Button btnClose;

        /// <summary>
        /// btn最小imize。
        /// </summary>
        private Button btnMinimize;

        /// <summary>
        /// lbl标题。
        /// </summary>
        private Label lblTitle;

        /// <summary>
        /// panelNav。
        /// </summary>
        private Panel panelNav;

        /// <summary>
        /// content面板。
        /// </summary>
        private Panel contentPanel;

        /// <summary>
        /// content文本框。
        /// </summary>
        private RichTextBox contentTextBox;

        /// <summary>
        /// panelSplitter。
        /// </summary>
        private Panel panelSplitter;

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
            btnClose = new Button();
            btnMinimize = new Button();
            lblTitle = new Label();
            panelNav = new Panel();
            panelSplitter = new Panel();
            contentPanel = new Panel();
            contentTextBox = new RichTextBox();
            panelHeader.SuspendLayout();
            contentPanel.SuspendLayout();
            SuspendLayout();
            panelHeader.BackColor = Color.FromArgb(16, 16, 20);
            panelHeader.Controls.Add(btnClose);
            panelHeader.Controls.Add(btnMinimize);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(900, 50);
            panelHeader.TabIndex = 0;
            panelHeader.MouseDown += panelHeader_MouseDown;
            panelHeader.MouseMove += panelHeader_MouseMove;
            panelHeader.MouseUp += panelHeader_MouseUp;
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(865, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(35, 25);
            btnClose.TabIndex = 2;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 65);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(827, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(35, 25);
            btnMinimize.TabIndex = 1;
            btnMinimize.Text = "─";
            btnMinimize.UseVisualStyleBackColor = false;
            btnMinimize.Click += btnMinimize_Click;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(102, 22);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📖 使用手册";
            lblTitle.MouseDown += panelHeader_MouseDown;
            lblTitle.MouseMove += panelHeader_MouseMove;
            lblTitle.MouseUp += panelHeader_MouseUp;
            panelNav.BackColor = Color.FromArgb(25, 25, 28);
            panelNav.Dock = DockStyle.Left;
            panelNav.Location = new Point(0, 50);
            panelNav.Name = "panelNav";
            panelNav.Padding = new Padding(10);
            panelNav.Size = new Size(150, 550);
            panelNav.TabIndex = 1;
            panelSplitter.BackColor = Color.FromArgb(60, 60, 65);
            panelSplitter.Dock = DockStyle.Left;
            panelSplitter.Location = new Point(150, 50);
            panelSplitter.Name = "panelSplitter";
            panelSplitter.Size = new Size(2, 550);
            panelSplitter.TabIndex = 2;
            contentPanel.BackColor = Color.FromArgb(32, 32, 36);
            contentPanel.Controls.Add(contentTextBox);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(152, 50);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(20);
            contentPanel.Size = new Size(748, 550);
            contentPanel.TabIndex = 3;
            contentTextBox.BackColor = Color.FromArgb(25, 25, 28);
            contentTextBox.BorderStyle = BorderStyle.None;
            contentTextBox.Dock = DockStyle.Fill;
            contentTextBox.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular, GraphicsUnit.Point, 134);
            contentTextBox.ForeColor = Color.White;
            contentTextBox.Location = new Point(20, 20);
            contentTextBox.Name = "contentTextBox";
            contentTextBox.ReadOnly = true;
            contentTextBox.Size = new Size(708, 510);
            contentTextBox.TabIndex = 0;
            contentTextBox.Text = "";
            AutoScaleDimensions = new SizeF(6f, 12f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 36);
            ClientSize = new Size(900, 600);
            Controls.Add(contentPanel);
            Controls.Add(panelSplitter);
            Controls.Add(panelNav);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManualForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "使用手册";
            panelHeader.ResumeLayout(performLayout: false);
            panelHeader.PerformLayout();
            contentPanel.ResumeLayout(performLayout: false);
            ResumeLayout(performLayout: false);
        }
}
