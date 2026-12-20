using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// AuxiliaryForm 设计器代码
/// </summary>
public partial class AuxiliaryForm
{
	#region 控件字段声明

		/// <summary>
		/// components。
		/// </summary>
		internal IContainer components;

		/// <summary>
		/// panelHeader。
		/// </summary>
		internal Panel panelHeader;

		/// <summary>
		/// btn最小imize。
		/// </summary>
		internal Button btnMinimize;

		/// <summary>
		/// btn关闭。
		/// </summary>
		internal Button btnClose;

		/// <summary>
		/// lbl标题。
		/// </summary>
		internal Label lblTitle;

		/// <summary>
		/// panelContent。
		/// </summary>
		internal Panel panelContent;

		/// <summary>
		/// chk锁材料。
		/// </summary>
		internal CheckBox chkLockMaterial;

		/// <summary>
		/// chk锁Loss。
		/// </summary>
		internal CheckBox chkLockLoss;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal Label label38;

		/// <summary>
		/// chk穿透。
		/// </summary>
		internal CheckBox chkPenetrate;

		/// <summary>
		/// txtMultiple。
		/// </summary>
		internal TextBox txtMultiple;

		/// <summary>
		/// chk攻击。
		/// </summary>
		internal CheckBox chkAttack;

		/// <summary>
		/// chk龙袍披风。
		/// </summary>
		internal CheckBox chkDragonRobe;

		/// <summary>
		/// chk速度。
		/// </summary>
		internal CheckBox chkSpeed;

		/// <summary>
		/// txt速度。
		/// </summary>
		internal TextBox txtSpeed;

		/// <summary>
		/// chkGather。
		/// </summary>
		internal CheckBox chkGather;

		/// <summary>
		/// chkNo在jury。
		/// </summary>
		internal CheckBox chkNoInjury;

		/// <summary>
		/// chk速度城镇。
		/// </summary>
		internal CheckBox chkSpeedTown;

		/// <summary>
		/// chkDreamDress。
		/// </summary>
		internal CheckBox chkDreamDress;

		/// <summary>
		/// cmbDreamDress设置。
		/// </summary>
		internal ComboBox cmbDreamDressSet;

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
			btnMinimize = new Button();
			btnClose = new Button();
			lblTitle = new Label();
			panelContent = new Panel();
			chkSpeedTown = new CheckBox();
			chkNoInjury = new CheckBox();
			chkGather = new CheckBox();
			txtSpeed = new TextBox();
			chkSpeed = new CheckBox();
			chkLockMaterial = new CheckBox();
			chkLockLoss = new CheckBox();
			label38 = new Label();
			chkPenetrate = new CheckBox();
			txtMultiple = new TextBox();
			chkAttack = new CheckBox();
			chkDragonRobe = new CheckBox();
			chkDreamDress = new CheckBox();
			cmbDreamDressSet = new ComboBox();
			panelHeader.SuspendLayout();
			panelContent.SuspendLayout();
			SuspendLayout();
			panelHeader.BackColor = Color.FromArgb(45, 45, 48);
			panelHeader.Controls.Add(btnMinimize);
			panelHeader.Controls.Add(btnClose);
			panelHeader.Controls.Add(lblTitle);
			panelHeader.Dock = DockStyle.Top;
			panelHeader.Location = new Point(0, 0);
			panelHeader.Name = "panelHeader";
			panelHeader.Size = new Size(382, 40);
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
			btnMinimize.Location = new Point(302, 0);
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
			btnClose.Location = new Point(342, 0);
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
			lblTitle.Size = new Size(102, 22);
			lblTitle.TabIndex = 0;
			lblTitle.Text = "🛠️ 辅助功能";
			panelContent.BackColor = Color.FromArgb(25, 25, 28);
			panelContent.Controls.Add(cmbDreamDressSet);
			panelContent.Controls.Add(chkDreamDress);
			panelContent.Controls.Add(chkSpeedTown);
			panelContent.Controls.Add(chkNoInjury);
			panelContent.Controls.Add(chkGather);
			panelContent.Controls.Add(txtSpeed);
			panelContent.Controls.Add(chkSpeed);
			panelContent.Controls.Add(chkLockMaterial);
			panelContent.Controls.Add(chkLockLoss);
			panelContent.Controls.Add(label38);
			panelContent.Controls.Add(chkPenetrate);
			panelContent.Controls.Add(txtMultiple);
			panelContent.Controls.Add(chkAttack);
			panelContent.Controls.Add(chkDragonRobe);
			panelContent.Dock = DockStyle.Fill;
			panelContent.Location = new Point(0, 40);
			panelContent.Name = "panelContent";
			panelContent.Padding = new Padding(12);
			panelContent.Size = new Size(382, 147);
			panelContent.TabIndex = 1;
			chkSpeedTown.AutoSize = true;
			chkSpeedTown.Font = new Font("Microsoft YaHei UI", 9f);
			chkSpeedTown.ForeColor = Color.White;
			chkSpeedTown.Location = new Point(30, 116);
			chkSpeedTown.Name = "chkSpeedTown";
			chkSpeedTown.Size = new Size(87, 21);
			chkSpeedTown.TabIndex = 12;
			chkSpeedTown.Text = "城镇不变速";
			chkSpeedTown.UseVisualStyleBackColor = true;
			chkSpeedTown.CheckedChanged += chkSpeedTown_CheckedChanged;
			chkDreamDress.AutoSize = true;
			chkDreamDress.Font = new Font("Microsoft YaHei UI", 9f);
			chkDreamDress.ForeColor = Color.White;
			chkDreamDress.Location = new Point(144, 116);
			chkDreamDress.Name = "chkDreamDress";
			chkDreamDress.Size = new Size(75, 21);
			chkDreamDress.TabIndex = 13;
			chkDreamDress.Text = "梦幻换装";
			chkDreamDress.UseVisualStyleBackColor = true;
			chkDreamDress.Click += chkDreamDress_Click;
			cmbDreamDressSet.BackColor = Color.FromArgb(40, 40, 44);
			cmbDreamDressSet.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbDreamDressSet.FlatStyle = FlatStyle.Flat;
			cmbDreamDressSet.Font = new Font("Microsoft YaHei UI", 9f);
			cmbDreamDressSet.ForeColor = Color.White;
			cmbDreamDressSet.FormattingEnabled = true;
			cmbDreamDressSet.Items.AddRange(new object[2] { "精灵套", "领域套" });
			cmbDreamDressSet.Location = new Point(225, 113);
			cmbDreamDressSet.Name = "cmbDreamDressSet";
			cmbDreamDressSet.Size = new Size(90, 25);
			cmbDreamDressSet.TabIndex = 14;
			cmbDreamDressSet.SelectionChangeCommitted += cmbDreamDressSet_SelectionChangeCommitted;
			chkNoInjury.AutoSize = true;
			chkNoInjury.Font = new Font("Microsoft YaHei UI", 9f);
			chkNoInjury.ForeColor = Color.White;
			chkNoInjury.Location = new Point(302, 80);
			chkNoInjury.Name = "chkNoInjury";
			chkNoInjury.Size = new Size(51, 21);
			chkNoInjury.TabIndex = 11;
			chkNoInjury.Text = "无敌";
			chkNoInjury.UseVisualStyleBackColor = true;
			chkNoInjury.CheckedChanged += chkNoInjury_CheckedChanged;
			chkGather.AutoSize = true;
			chkGather.Font = new Font("Microsoft YaHei UI", 9f);
			chkGather.ForeColor = Color.White;
			chkGather.Location = new Point(225, 80);
			chkGather.Name = "chkGather";
			chkGather.Size = new Size(51, 21);
			chkGather.TabIndex = 10;
			chkGather.Text = "聚物";
			chkGather.UseVisualStyleBackColor = true;
			chkGather.Click += chkGather_Click;
			txtSpeed.BackColor = Color.FromArgb(40, 40, 44);
			txtSpeed.BorderStyle = BorderStyle.FixedSingle;
			txtSpeed.Font = new Font("Microsoft YaHei UI", 9f);
			txtSpeed.ForeColor = Color.White;
			txtSpeed.Location = new Point(75, 80);
			txtSpeed.Name = "txtSpeed";
			txtSpeed.Size = new Size(42, 23);
			txtSpeed.TabIndex = 9;
			txtSpeed.Text = "1";
			txtSpeed.TextAlign = HorizontalAlignment.Center;
			chkSpeed.AutoSize = true;
			chkSpeed.Font = new Font("Microsoft YaHei UI", 9f);
			chkSpeed.ForeColor = Color.White;
			chkSpeed.Location = new Point(30, 82);
			chkSpeed.Name = "chkSpeed";
			chkSpeed.Size = new Size(51, 21);
			chkSpeed.TabIndex = 8;
			chkSpeed.Text = "变速";
			chkSpeed.UseVisualStyleBackColor = true;
			chkSpeed.Click += chkSpeed_Click;
			chkLockMaterial.AutoSize = true;
			chkLockMaterial.Font = new Font("Microsoft YaHei UI", 9f);
			chkLockMaterial.ForeColor = Color.White;
			chkLockMaterial.Location = new Point(303, 48);
			chkLockMaterial.Name = "chkLockMaterial";
			chkLockMaterial.Size = new Size(51, 21);
			chkLockMaterial.TabIndex = 7;
			chkLockMaterial.Text = "无色";
			chkLockMaterial.UseVisualStyleBackColor = true;
			chkLockMaterial.Click += chkLockMaterial_Click;
			chkLockLoss.AutoSize = true;
			chkLockLoss.Font = new Font("Microsoft YaHei UI", 9f);
			chkLockLoss.ForeColor = Color.White;
			chkLockLoss.Location = new Point(225, 48);
			chkLockLoss.Name = "chkLockLoss";
			chkLockLoss.Size = new Size(51, 21);
			chkLockLoss.TabIndex = 6;
			chkLockLoss.Text = "耐久";
			chkLockLoss.UseVisualStyleBackColor = true;
			chkLockLoss.Click += chkLockLoss_Click;
			label38.AutoSize = true;
			label38.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
			label38.ForeColor = Color.Red;
			label38.Location = new Point(57, 12);
			label38.Name = "label38";
			label38.Size = new Size(266, 22);
			label38.TabIndex = 5;
			label38.Text = "高危功能，低调使用，存在制裁风险";
			chkPenetrate.AutoSize = true;
			chkPenetrate.Font = new Font("Microsoft YaHei UI", 9f);
			chkPenetrate.ForeColor = Color.White;
			chkPenetrate.Location = new Point(144, 48);
			chkPenetrate.Name = "chkPenetrate";
			chkPenetrate.Size = new Size(51, 21);
			chkPenetrate.TabIndex = 4;
			chkPenetrate.Text = "穿透";
			chkPenetrate.UseVisualStyleBackColor = true;
			chkPenetrate.Click += chkPenetrate_Click;
			txtMultiple.BackColor = Color.FromArgb(40, 40, 44);
			txtMultiple.BorderStyle = BorderStyle.FixedSingle;
			txtMultiple.Font = new Font("Microsoft YaHei UI", 9f);
			txtMultiple.ForeColor = Color.White;
			txtMultiple.Location = new Point(75, 46);
			txtMultiple.Name = "txtMultiple";
			txtMultiple.Size = new Size(42, 23);
			txtMultiple.TabIndex = 2;
			txtMultiple.Text = "1";
			txtMultiple.TextAlign = HorizontalAlignment.Center;
			chkAttack.AutoSize = true;
			chkAttack.Font = new Font("Microsoft YaHei UI", 9f);
			chkAttack.ForeColor = Color.White;
			chkAttack.Location = new Point(30, 47);
			chkAttack.Name = "chkAttack";
			chkAttack.Size = new Size(51, 21);
			chkAttack.TabIndex = 1;
			chkAttack.Text = "倍攻";
			chkAttack.UseVisualStyleBackColor = true;
			chkAttack.Click += chkAttack_Click;
			chkDragonRobe.AutoSize = true;
			chkDragonRobe.Font = new Font("Microsoft YaHei UI", 9f);
			chkDragonRobe.ForeColor = Color.White;
			chkDragonRobe.Location = new Point(144, 80);
			chkDragonRobe.Name = "chkDragonRobe";
			chkDragonRobe.Size = new Size(51, 21);
			chkDragonRobe.TabIndex = 0;
			chkDragonRobe.Text = "龙袍";
			chkDragonRobe.UseVisualStyleBackColor = true;
			chkDragonRobe.Click += chkDragonRobe_Click;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(37, 37, 38);
			base.ClientSize = new Size(382, 187);
			base.Controls.Add(panelContent);
			base.Controls.Add(panelHeader);
			base.FormBorderStyle = FormBorderStyle.None;
			base.Name = "AuxiliaryForm";
			base.StartPosition = FormStartPosition.CenterScreen;
			Text = "辅助功能";
			base.Load += AuxiliaryForm_Load;
			panelHeader.ResumeLayout(performLayout: false);
			panelHeader.PerformLayout();
			panelContent.ResumeLayout(performLayout: false);
			panelContent.PerformLayout();
			ResumeLayout(performLayout: false);
		}
}
