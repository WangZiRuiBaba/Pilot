using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// SkillForm 设计器代码
/// </summary>
public partial class SkillForm
{
	#region 控件字段声明

		/// <summary>
		/// components。
		/// </summary>
		private IContainer components = null;

		/// <summary>
		/// panelHeader。
		/// </summary>
		internal Panel panelHeader;

		/// <summary>
		/// btn关闭。
		/// </summary>
		internal Button btnClose;

		/// <summary>
		/// btn最小imize。
		/// </summary>
		internal Button btnMinimize;

		/// <summary>
		/// lbl标题。
		/// </summary>
		internal Label lblTitle;

		/// <summary>
		/// panel主。
		/// </summary>
		internal Panel panelMain;

		/// <summary>
		/// treeView技能s。
		/// </summary>
		internal TreeView treeViewSkills;

		/// <summary>
		/// btn保存。
		/// </summary>
		internal Button btnSave;

		/// <summary>
		/// btn加载。
		/// </summary>
		internal Button btnLoad;

		/// <summary>
		/// btn应用。
		/// </summary>
		internal Button btnApply;

		/// <summary>
		/// btn刷新。
		/// </summary>
		internal Button btnRefresh;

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
			panelHeader = new Panel();
			btnClose = new Button();
			btnMinimize = new Button();
			lblTitle = new Label();
			panelMain = new Panel();
			btnRefresh = new Button();
			btnApply = new Button();
			btnLoad = new Button();
			btnSave = new Button();
			treeViewSkills = new TreeView();
			panelHeader.SuspendLayout();
			panelMain.SuspendLayout();
			SuspendLayout();
			// panelHeader
			panelHeader.BackColor = Color.FromArgb(16, 16, 20);
			panelHeader.Controls.Add(btnClose);
			panelHeader.Controls.Add(btnMinimize);
			panelHeader.Controls.Add(lblTitle);
			panelHeader.Dock = DockStyle.Top;
			panelHeader.Location = new Point(0, 0);
			panelHeader.Name = "panelHeader";
			panelHeader.Size = new Size(455, 40);
			panelHeader.TabIndex = 0;
			panelHeader.MouseDown += panelHeader_MouseDown;
			panelHeader.MouseMove += panelHeader_MouseMove;
			panelHeader.MouseUp += panelHeader_MouseUp;
			// btnClose
			btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnClose.BackColor = Color.Transparent;
			btnClose.FlatAppearance.BorderSize = 0;
			btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 15, 30);
			btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
			btnClose.FlatStyle = FlatStyle.Flat;
			btnClose.Font = new Font("Segoe UI Symbol", 9f, FontStyle.Bold);
			btnClose.ForeColor = Color.White;
			btnClose.Location = new Point(417, 0);
			btnClose.Name = "btnClose";
			btnClose.Size = new Size(35, 25);
			btnClose.TabIndex = 2;
			btnClose.Text = "×";
			btnClose.UseVisualStyleBackColor = false;
			btnClose.Click += btnClose_Click;
			// btnMinimize
			btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnMinimize.BackColor = Color.Transparent;
			btnMinimize.FlatAppearance.BorderSize = 0;
			btnMinimize.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 50);
			btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 75);
			btnMinimize.FlatStyle = FlatStyle.Flat;
			btnMinimize.Font = new Font("Segoe UI Symbol", 10f, FontStyle.Bold);
			btnMinimize.ForeColor = Color.White;
			btnMinimize.Location = new Point(379, 0);
			btnMinimize.Name = "btnMinimize";
			btnMinimize.Size = new Size(35, 25);
			btnMinimize.TabIndex = 1;
			btnMinimize.Text = "─";
			btnMinimize.UseVisualStyleBackColor = false;
			btnMinimize.Click += btnMinimize_Click;
			// lblTitle
			lblTitle.AutoSize = true;
			lblTitle.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
			lblTitle.ForeColor = Color.White;
			lblTitle.Location = new Point(15, 10);
			lblTitle.Name = "lblTitle";
			lblTitle.Size = new Size(89, 19);
			lblTitle.TabIndex = 0;
			lblTitle.Text = "⚔️ 超级技能";
			lblTitle.MouseDown += panelHeader_MouseDown;
			lblTitle.MouseMove += panelHeader_MouseMove;
			lblTitle.MouseUp += panelHeader_MouseUp;
			// panelMain
			panelMain.BackColor = Color.FromArgb(32, 32, 36);
			panelMain.Controls.Add(btnRefresh);
			panelMain.Controls.Add(btnApply);
			panelMain.Controls.Add(btnLoad);
			panelMain.Controls.Add(btnSave);
			panelMain.Controls.Add(treeViewSkills);
			panelMain.Dock = DockStyle.Fill;
			panelMain.Location = new Point(0, 40);
			panelMain.Name = "panelMain";
			panelMain.Padding = new Padding(15);
			panelMain.Size = new Size(455, 696);
			panelMain.TabIndex = 1;
			// btnRefresh
			btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
			btnRefresh.FlatAppearance.BorderSize = 0;
			btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 100, 110);
			btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 130, 140);
			btnRefresh.FlatStyle = FlatStyle.Flat;
			btnRefresh.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
			btnRefresh.ForeColor = Color.White;
			btnRefresh.Location = new Point(125, 649);
			btnRefresh.Name = "btnRefresh";
			btnRefresh.Size = new Size(100, 35);
			btnRefresh.TabIndex = 4;
			btnRefresh.Text = "🔄 刷新";
			btnRefresh.UseVisualStyleBackColor = false;
			btnRefresh.Click += btnRefresh_Click;
			// btnApply
			btnApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnApply.BackColor = Color.FromArgb(255, 193, 7);
			btnApply.FlatAppearance.BorderSize = 0;
			btnApply.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 165, 0);
			btnApply.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 205, 40);
			btnApply.FlatStyle = FlatStyle.Flat;
			btnApply.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
			btnApply.ForeColor = Color.Black;
			btnApply.Location = new Point(19, 649);
			btnApply.Name = "btnApply";
			btnApply.Size = new Size(100, 35);
			btnApply.TabIndex = 3;
			btnApply.Text = "✅ 生效";
			btnApply.UseVisualStyleBackColor = false;
			btnApply.Click += btnApply_Click;
			// btnLoad
			btnLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnLoad.BackColor = Color.FromArgb(0, 122, 255);
			btnLoad.FlatAppearance.BorderSize = 0;
			btnLoad.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 210);
			btnLoad.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 255);
			btnLoad.FlatStyle = FlatStyle.Flat;
			btnLoad.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
			btnLoad.ForeColor = Color.White;
			btnLoad.Location = new Point(231, 649);
			btnLoad.Name = "btnLoad";
			btnLoad.Size = new Size(100, 35);
			btnLoad.TabIndex = 2;
			btnLoad.Text = "📂 载入";
			btnLoad.UseVisualStyleBackColor = false;
			btnLoad.Click += btnLoad_Click;
			// btnSave
			btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			btnSave.BackColor = Color.FromArgb(40, 167, 69);
			btnSave.FlatAppearance.BorderSize = 0;
			btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 140, 55);
			btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 180, 75);
			btnSave.FlatStyle = FlatStyle.Flat;
			btnSave.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
			btnSave.ForeColor = Color.White;
			btnSave.Location = new Point(337, 649);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(100, 35);
			btnSave.TabIndex = 1;
			btnSave.Text = "💾 保存";
			btnSave.UseVisualStyleBackColor = false;
			btnSave.Click += btnSave_Click;
			// treeViewSkills
			treeViewSkills.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			treeViewSkills.BackColor = Color.FromArgb(25, 25, 28);
			treeViewSkills.BorderStyle = BorderStyle.FixedSingle;
			treeViewSkills.Font = new Font("Microsoft YaHei UI", 9.5f);
			treeViewSkills.ForeColor = Color.White;
			treeViewSkills.ItemHeight = 22;
			treeViewSkills.Location = new Point(18, 18);
			treeViewSkills.Name = "treeViewSkills";
			treeViewSkills.Size = new Size(419, 622);
			treeViewSkills.TabIndex = 0;
			// SkillForm
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(32, 32, 36);
			base.ClientSize = new Size(455, 736);
			base.Controls.Add(panelMain);
			base.Controls.Add(panelHeader);
			base.FormBorderStyle = FormBorderStyle.None;
			base.Name = "SkillForm";
			base.StartPosition = FormStartPosition.CenterScreen;
			Text = "超级技能";
			base.Load += SkillForm_Load;
			panelHeader.ResumeLayout(false);
			panelHeader.PerformLayout();
			panelMain.ResumeLayout(false);
			ResumeLayout(false);
		}
}
