using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 按键按下、抬起和释放。
/// </summary>
internal partial class RoleRunning
{

	/// <summary>
	/// 按下按键（按下后立即释放）
	/// </summary>
	/// <param name="key">要按下的按键</param>
	public static void Press(Keys key)
	{
		if (key != Keys.ShiftKey && conutNum > 10)
		{
			SimulatedKeyMouse.KeyDown(Keys.ShiftKey);
			Thread.Sleep(10);
			SimulatedKeyMouse.KeyUp(Keys.ShiftKey);
			conutNum = 0;
		}
		Down(key);
		Thread.Sleep(15);
		Up(key);
		Thread.Sleep(5);
		conutNum++;
	}

	/// <summary>
	/// 按下按键（保持按下状态）
	/// </summary>
	/// <param name="key">要按下的按键</param>
	public static void Down(Keys key)
	{
		switch (key)
		{
		case Keys.Up:
			if (!Global.g_KeyUp)
			{
				SimulatedKeyMouse.KeyDown(key);
				Global.g_KeyUp = true;
			}
			break;
		case Keys.Down:
			if (!Global.g_KeyDown)
			{
				SimulatedKeyMouse.KeyDown(key);
				Global.g_KeyDown = true;
			}
			break;
		case Keys.Left:
			if (!Global.g_KeyLeft)
			{
				SimulatedKeyMouse.KeyDown(key);
				Global.g_KeyLeft = true;
			}
			break;
		case Keys.Right:
			if (!Global.g_KeyRight)
			{
				SimulatedKeyMouse.KeyDown(key);
				Global.g_KeyRight = true;
			}
			break;
		}
	}

	/// <summary>
	/// 释放按键（抬起按键）
	/// </summary>
	/// <param name="key">要释放的按键</param>
	public static void Up(Keys key)
	{
		switch (key)
		{
		case Keys.Up:
			if (Global.g_KeyUp)
			{
				SimulatedKeyMouse.KeyUp(key);
				Global.g_KeyUp = false;
			}
			break;
		case Keys.Down:
			if (Global.g_KeyDown)
			{
				SimulatedKeyMouse.KeyUp(key);
				Global.g_KeyDown = false;
			}
			break;
		case Keys.Left:
			if (Global.g_KeyLeft)
			{
				SimulatedKeyMouse.KeyUp(key);
				Global.g_KeyLeft = false;
			}
			break;
		case Keys.Right:
			if (Global.g_KeyRight)
			{
				SimulatedKeyMouse.KeyUp(key);
				Global.g_KeyRight = false;
			}
			break;
		}
	}

	/// <summary>
	/// 释放所有按键
	/// 抬起所有当前按下的方向键
	/// </summary>
	public static void Release()
	{
		Up(Keys.Up);
		Up(Keys.Down);
		Up(Keys.Left);
		Up(Keys.Right);
		SimulatedKeyMouse.ReleaseAllKeys();
	}
}
