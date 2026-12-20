using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 过图技能和搓技能。
/// </summary>
internal partial class RoleRunning
{

	/// <summary>
	/// 技能通过地图。
	/// </summary>
	public static void SkillPassMap(CoordinateType objectcoor)
	{
		if (ABS(objectcoor.X, Global.g_RoleCoor.X, 350) && !ABS(objectcoor.X, Global.g_RoleCoor.X, 150) && ABS(objectcoor.Y, Global.g_RoleCoor.Y, 50))
		{
			if ((Global.g_RoleCoor.X > objectcoor.X && Data.RoleDirectionIsLeft(1)) || (Global.g_RoleCoor.X < objectcoor.X && Data.RoleDirectionIsLeft()))
			{
				SimulatedKeyMouse.KeyDown(Keys.Down);
				SimulatedKeyMouse.KeyPress(Keys.C);
				SimulatedKeyMouse.KeyUp(Keys.Down);
			}
		}
		else if (!ABS(objectcoor.X, Global.g_RoleCoor.X, 350) && ABS(objectcoor.Y, Global.g_RoleCoor.Y, 40))
		{
			RubbingSkills_B(objectcoor);
		}
	}

	/// <summary>
	/// Rubbing技能s_A。
	/// </summary>
	public static void RubbingSkills_A(CoordinateType objectcoor)
	{
		Keys roleDirection = GetRoleDirection(objectcoor);
		string type = Global.g_roleInfo.Type1;
		List<string> list = Data.TraversalSkill();
		switch (type)
		{
		case "男鬼剑士":
			if (list.Contains("三段刃"))
			{
				Down(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
			}
			break;
		case "男神枪手":
		case "女神枪手":
		case "男圣职者":
			while (!Data.IsSpecifiedAction())
			{
				Press(roleDirection);
				Down(roleDirection);
				Thread.Sleep(5);
			}
			Thread.Sleep(80);
			SimulatedKeyMouse.KeyPress(Keys.X);
			break;
		case "女鬼剑士":
			if (list.Contains("连环斩"))
			{
				Down(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
			}
			break;
		}
	}

	/// <summary>
	/// Rubbing技能s_B。
	/// </summary>
	public static void RubbingSkills_B(CoordinateType objectcoor)
	{
		Keys roleDirection = GetRoleDirection(objectcoor);
		string type = Global.g_roleInfo.Type1;
		string type2 = Global.g_roleInfo.Type2;
		List<string> list = Data.TraversalSkill();
		switch (type)
		{
		case "男鬼剑士":
			if (list.Contains("三段刃"))
			{
				Down(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
			}
			else if (type2 == "剑魂" && list.Contains("猛龙断空斩"))
			{
				for (int i = 0; i < 2; i++)
				{
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
			}
			else
			{
				if (!(type2 == "剑影"))
				{
					break;
				}
				if (list.Contains("裂魂乱舞"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
				else if (list.Contains("鬼步"))
				{
					for (int j = 0; j < 2; j++)
					{
						SimulatedKeyMouse.KeyPress(roleDirection);
						SimulatedKeyMouse.KeyPress(roleDirection);
						SimulatedKeyMouse.KeyPress(Keys.Space);
					}
				}
				else if (list.Contains("幻鬼 : 一闪"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					Thread.Sleep(300);
					SimulatedKeyMouse.KeyPress(Keys.Space);
				}
			}
			break;
		case "女格斗家":
			if (!Data.IsSpecifiedAction())
			{
				SimulatedKeyMouse.KeyDown(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.X);
				SimulatedKeyMouse.KeyPress(Keys.X);
				SimulatedKeyMouse.KeyUp(roleDirection);
			}
			else if (type2 == "散打" && list.Contains("崩拳"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			break;
		case "男神枪手":
		case "女神枪手":
		case "男圣职者":
			if (!Data.IsSpecifiedAction())
			{
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyDown(roleDirection);
			}
			Thread.Sleep(80);
			if (Data.IsSpecifiedAction())
			{
				SimulatedKeyMouse.KeyPress(Keys.X);
			}
			SimulatedKeyMouse.KeyUp(roleDirection);
			break;
		case "暗夜使者":
			if (type2 == "刺客")
			{
				if (list.Contains("弧光闪"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
				if (list.Contains("绝境瞬狱袭"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (type2 == "忍者" && list.Contains("忍法 : 原木分身术"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
			break;
		case "男魔法师":
			if (type2 == "逐风者")
			{
				if (list.Contains("狂风冲刺"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
				else if (list.Contains("瞬移"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Space);
				}
			}
			else if (type2 == "血法师" && list.Contains("血翼突击"))
			{
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Down);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else
			{
				if (!(type2 == "冰结师"))
				{
					break;
				}
				if (list.Contains("旋冰穿刺"))
				{
					Keys key8 = Keys.Left;
					if (roleDirection == Keys.Left)
					{
						key8 = Keys.Right;
					}
					SimulatedKeyMouse.KeyPress(key8);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
				else if (list.Contains("寒冰连枪"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
				else if (list.Contains("瞬移"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Space);
				}
				else if (list.Contains("极冰绽放"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
				}
			}
			break;
		case "女鬼剑士":
			if (list.Contains("连环斩"))
			{
				SimulatedKeyMouse.KeyDown(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyUp(roleDirection);
				break;
			}
			if (type2 == "驭剑士" && list.Contains("疾影斩"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
				break;
			}
			if (type2 == "流浪武士")
			{
				if (list.Contains("一花渡江"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
				if (list.Contains("花舞千魂"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (!(type2 == "刃影"))
			{
				break;
			}
			if (list.Contains("白牙落斩"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (list.Contains("冲刺斩"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (list.Contains("封喉丝"))
			{
				Keys key = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			break;
		case "守护者":
			if (type2 == "精灵骑士" && list.Contains("愤怒冲撞"))
			{
				Keys key5 = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key5 = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key5);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
				break;
			}
			if (type2 == "帕拉丁")
			{
				if (list.Contains("圣盾突击"))
				{
					Keys key6 = Keys.Left;
					if (roleDirection == Keys.Left)
					{
						key6 = Keys.Right;
					}
					SimulatedKeyMouse.KeyPress(key6);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
				if (list.Contains("神光之跃"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Down);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (!(type2 == "龙骑士"))
			{
				break;
			}
			if (list.Contains("龙翼穿刺"))
			{
				Keys key7 = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key7 = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key7);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (list.Contains("龙翼"))
			{
				if (Data.IsSpecifiedAction())
				{
					SimulatedKeyMouse.KeyUp(roleDirection);
				}
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
			break;
		case "魔枪士":
			if (list.Contains("连环枪"))
			{
				SimulatedKeyMouse.KeyDown(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyPress(Keys.Z, 150);
				SimulatedKeyMouse.KeyUp(roleDirection);
			}
			else if (type2 == "征战者" && list.Contains("破军突击"))
			{
				Keys key2 = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key2 = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key2);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (type2 == "决战者" && list.Contains("无畏波动枪"))
			{
				Keys key3 = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key3 = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key3);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (type2 == "狩猎者" && list.Contains("蛮横冲撞"))
			{
				Keys key4 = Keys.Left;
				if (roleDirection == Keys.Left)
				{
					key4 = Keys.Right;
				}
				SimulatedKeyMouse.KeyPress(key4);
				SimulatedKeyMouse.KeyDown(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
				SimulatedKeyMouse.KeyUp(roleDirection);
			}
			break;
		case "女圣职者":
			if (list.Contains("冲刺斩"))
			{
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (type2 == "诱魔者" && list.Contains("愤怒之袭"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			break;
		case "枪剑士":
			if (type2 == "暗刃")
			{
				if (list.Contains("捷影步"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Space);
					break;
				}
				if (list.Contains("潜行射击"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (type2 == "特工")
			{
				if (list.Contains("迅步突袭"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Space);
					break;
				}
				if (list.Contains("月光挥斩"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (type2 == "战线佣兵" && list.Contains("矫健翻滚"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			else if (type2 == "源能专家" && list.Contains("迅步突袭"))
			{
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
			break;
		case "弓箭手":
			if (type2 == "缪斯" && list.Contains("闪亮首秀"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Space);
				break;
			}
			if (type2 == "旅人")
			{
				if (list.Contains("翻月翔击"))
				{
					SimulatedKeyMouse.KeyPress(roleDirection);
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
				if (list.Contains("绝技突袭"))
				{
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Up);
					SimulatedKeyMouse.KeyPress(Keys.Z);
					break;
				}
			}
			if (type2 == "猎人" && list.Contains("推进装置"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Space);
			}
			else if (type2 == "妖护使" && list.Contains("苦痛送行"))
			{
				SimulatedKeyMouse.KeyPress(Keys.Up);
				SimulatedKeyMouse.KeyPress(roleDirection);
				SimulatedKeyMouse.KeyPress(Keys.Z);
			}
			break;
		}
	}
}
