using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// ConnectionSelectorForm 设计器代码
/// </summary>
public partial class ConnectionSelectorForm
{
	#region 控件字段声明

	/// <summary>
	/// components。
	/// </summary>
	private IContainer components;

	/// <summary>
	/// panel主。
	/// </summary>
	private Panel panelMain;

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
	/// btn虚拟机器。
	/// </summary>
	private Button btnVirtualMachine;

	/// <summary>
	/// btn虚拟化V。
	/// </summary>
	private Button btnHyperV;

	/// <summary>
	/// btn钩子。
	/// </summary>
	private Button btnHook;

	/// <summary>
	/// btn本地Network。
	/// </summary>
	private Button btnLocalNetwork;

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
		panelMain = new Panel();
		btnLocalNetwork = new Button();
		btnHook = new Button();
		btnHyperV = new Button();
		btnVirtualMachine = new Button();
		panelHeader = new Panel();
		btnMinimize = new Button();
		btnClose = new Button();
		lblTitle = new Label();
		panelMain.SuspendLayout();
		panelHeader.SuspendLayout();
		SuspendLayout();
		panelMain.BackColor = Color.FromArgb(28, 28, 32);
		panelMain.Controls.Add(btnLocalNetwork);
		panelMain.Controls.Add(btnHook);
		panelMain.Controls.Add(btnHyperV);
		panelMain.Controls.Add(btnVirtualMachine);
		panelMain.Controls.Add(panelHeader);
		panelMain.Dock = DockStyle.Fill;
		panelMain.Location = new Point(0, 0);
		panelMain.Name = "panelMain";
		panelMain.Size = new Size(296, 342);
		panelMain.TabIndex = 0;
		btnLocalNetwork.BackColor = Color.FromArgb(0, 122, 255);
		btnLocalNetwork.FlatAppearance.BorderSize = 0;
		btnLocalNetwork.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 210);
		btnLocalNetwork.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 255);
		btnLocalNetwork.FlatStyle = FlatStyle.Flat;
		btnLocalNetwork.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnLocalNetwork.ForeColor = Color.White;
		btnHook.BackColor = Color.FromArgb(255, 140, 0);
		btnHook.FlatAppearance.BorderSize = 0;
		btnHook.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 110, 0);
		btnHook.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 165, 40);
		btnHook.FlatStyle = FlatStyle.Flat;
		btnHook.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnHook.ForeColor = Color.White;
		btnHook.Location = new Point(69, 203);
		btnHook.Name = "btnHook";
		btnHook.Size = new Size(155, 45);
		btnHook.TabIndex = 4;
		btnHook.Text = "Hook";
		btnHook.UseVisualStyleBackColor = false;
		btnHook.Click += btnHook_Click;
		btnLocalNetwork.Location = new Point(69, 268);
		btnLocalNetwork.Name = "btnLocalNetwork";
		btnLocalNetwork.Size = new Size(155, 45);
		btnLocalNetwork.TabIndex = 1;
		btnLocalNetwork.Text = "局域网";
		btnLocalNetwork.UseVisualStyleBackColor = false;
		btnLocalNetwork.Click += btnLocalNetwork_Click;
		btnHyperV.BackColor = Color.FromArgb(0, 120, 212);
		btnHyperV.FlatAppearance.BorderSize = 0;
		btnHyperV.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 100, 180);
		btnHyperV.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 140, 230);
		btnHyperV.FlatStyle = FlatStyle.Flat;
		btnHyperV.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnHyperV.ForeColor = Color.White;
		btnHyperV.Location = new Point(69, 138);
		btnHyperV.Name = "btnHyperV";
		btnHyperV.Size = new Size(155, 45);
		btnHyperV.TabIndex = 3;
		btnHyperV.Text = "Hyper-V";
		btnHyperV.UseVisualStyleBackColor = false;
		btnHyperV.Click += btnHyperV_Click;
		btnVirtualMachine.BackColor = Color.FromArgb(108, 117, 125);
		btnVirtualMachine.FlatAppearance.BorderSize = 0;
		btnVirtualMachine.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 87, 95);
		btnVirtualMachine.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 137, 145);
		btnVirtualMachine.FlatStyle = FlatStyle.Flat;
		btnVirtualMachine.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold, GraphicsUnit.Point, 134);
		btnVirtualMachine.ForeColor = Color.White;
		btnVirtualMachine.Location = new Point(69, 73);
		btnVirtualMachine.Name = "btnVirtualMachine";
		btnVirtualMachine.Size = new Size(155, 45);
		btnVirtualMachine.TabIndex = 2;
		btnVirtualMachine.Text = "VMware";
		btnVirtualMachine.UseVisualStyleBackColor = false;
		btnVirtualMachine.Click += btnVirtualMachine_Click;
		panelHeader.BackColor = Color.FromArgb(16, 16, 20);
		panelHeader.Controls.Add(btnMinimize);
		panelHeader.Controls.Add(btnClose);
		panelHeader.Controls.Add(lblTitle);
		panelHeader.Dock = DockStyle.Top;
		panelHeader.Location = new Point(0, 0);
		panelHeader.Name = "panelHeader";
		panelHeader.Size = new Size(296, 50);
		panelHeader.TabIndex = 1;
		panelHeader.MouseDown += panelHeader_MouseDown;
		panelHeader.MouseMove += panelHeader_MouseMove;
		panelHeader.MouseUp += panelHeader_MouseUp;
		btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnMinimize.BackColor = Color.Transparent;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 65);
		btnMinimize.FlatStyle = FlatStyle.Flat;
		btnMinimize.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = Color.White;
		btnMinimize.Location = new Point(226, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new Size(35, 25);
		btnMinimize.TabIndex = 3;
		btnMinimize.Text = "─";
		btnMinimize.UseVisualStyleBackColor = false;
		btnMinimize.Click += btnMinimize_Click;
		btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btnClose.BackColor = Color.Transparent;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
		btnClose.FlatStyle = FlatStyle.Flat;
		btnClose.Font = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnClose.ForeColor = Color.White;
		btnClose.Location = new Point(261, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new Size(35, 25);
		btnClose.TabIndex = 4;
		btnClose.Text = "×";
		btnClose.UseVisualStyleBackColor = false;
		btnClose.Click += btnClose_Click;
		lblTitle.AutoSize = true;
		lblTitle.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold, GraphicsUnit.Point, 134);
		lblTitle.ForeColor = Color.White;
		lblTitle.Location = new Point(15, 15);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new Size(119, 19);
		lblTitle.TabIndex = 0;
		lblTitle.Text = "🔗 连接方式选择";
		base.AutoScaleDimensions = new SizeF(6f, 12f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.ClientSize = new Size(296, 342);
		base.Controls.Add(panelMain);
		base.FormBorderStyle = FormBorderStyle.None;
		base.KeyPreview = true;
		base.Name = "ConnectionSelectorForm";
		base.StartPosition = FormStartPosition.CenterScreen;
		Text = "连接方式选择";
		base.Load += ConnectionSelectorForm_Load;
		panelMain.ResumeLayout(performLayout: false);
		panelHeader.ResumeLayout(performLayout: false);
		panelHeader.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
