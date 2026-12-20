using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 技能栏和技能成长的读取。
/// </summary>
internal partial class Data
{

    #region 技能成长与技能表

    /// <summary>已学且当前可用的技能名称列表（冷却为 0）。</summary>
    public static List<string> TraversalSkill()
    {
        List<string> list = new List<string>();
        long num = drv.ReadInt64(GetRolePointer() + Address.技能栏);
        long num2 = drv.ReadInt(GetRolePointer() + Address.技能判断);
        long num3 = drv.ReadInt64(num + num2 * 40 + Address.技能栏偏移);
        int num4 = SpanCountOrZero(num3, drv.ReadInt64(num + num2 * 40 + Address.技能栏偏移 + 8), 24);
        for (int i = 0; i < num4; i++)
        {
            long num5 = num3 + i * 24;
            if (num5 != 0L)
            {
                num = drv.ReadInt64(num5 + 16) - 16;
                if (num > 0 && IsSpecifiedToOK(num))
                {
                    string item = drv.ReadString(num + Address.技能名称, 56);
                    list.Add(item);
                }
            }
        }
        return list;
    }

    /// <summary>
    /// 按技能 ID 定位技能结构体（返回结构体头部地址，已回退 16 字节）。
    /// 12.10 实测（dump 0x1456a4d50 + 活体）：技能表基址 = 角色 + 技能ID指针偏移_2
    /// （12.10 = 0x9408）；槽位 = 基址 + skillId*24 + 技能判断*0x3000，skillId 0..0x1FF。
    /// 槽 +8 非 0 表示技能存在；技能结构体 = [槽 + 0x10] - 16。
    /// 结构体字段：技能编号ID +0xD8、技能等级 +0x1770、技能属性 +0xE38。
    /// 说明：12.03 旧读法（+24 / ×4096 / 解引用+32）在 12.10 不存在等价单偏移，已按新链改写。
    /// </summary>
    /// <param name="rolePointer">角色指针</param>
    /// <param name="skillId">技能 ID（0..511）</param>
    /// <returns>技能结构体地址；为 0 表示未找到</returns>
    public static long GetSkillStructPointer(long rolePointer, int skillId)
    {
        if (skillId < 0 || skillId > 0x1FF)
        {
            return 0L;
        }
        int skillKind = drv.ReadInt(rolePointer + Address.技能判断);
        if (skillKind < 0 || skillKind > 1)
        {
            return 0L;
        }
        long slot = rolePointer + Address.技能ID指针偏移_2 + skillId * 24 + skillKind * 0x3000;
        if (drv.ReadInt64(slot + 8) == 0L)
        {
            return 0L;
        }
        long pointer = drv.ReadInt64(slot + 0x10);
        return pointer == 0L ? 0L : pointer - 16;
    }

    /// <summary>
    /// 取技能第 index 项成长属性的指针。
    /// 对应 6.16 <c>Data._95B42A06</c>：先在技能属性树里按 index 查找节点，
    /// 再取节点 +40 处的数组基址，加 技能等级 × 4 - 4 得到该项地址。
    /// </summary>
    /// <param name="skillPointer">技能结构体地址</param>
    /// <param name="index">成长属性序号</param>
    /// <param name="skillLevel">该技能当前等级</param>
    /// <returns>成长属性项地址；为 0 表示未找到</returns>
    public static long GetSkillGrowthItemPointer(long skillPointer, int index, int skillLevel)
    {
        long treeRoot = drv.ReadInt64(skillPointer + Address.技能属性);
        long node = drv.FindTreeNode(treeRoot, index, 25, 32);
        if (node == 0L)
        {
            return 0L;
        }
        return drv.ReadInt64(node + 40) + skillLevel * 4 - 4;
    }

    /// <summary>
    /// 读取某技能的成长属性值列表（只保留取整后大于 0 的项）。
    /// 对应 6.16 <c>Data.F237D99E</c>。
    /// </summary>
    /// <param name="skillId">技能 ID</param>
    /// <returns>成长属性值列表</returns>
    public static List<float> GetSkillGrowthValues(int skillId)
    {
        List<float> result = new List<float>();
        long skillPointer = GetSkillStructPointer(GetRolePointer(), skillId);
        int count = drv.ReadInt(skillPointer + Address.技能属性 + 8);
        int skillLevel = drv.ReadInt(skillPointer + Address.技能等级);
        for (int i = 0; i < count; i++)
        {
            long item = GetSkillGrowthItemPointer(skillPointer, i, skillLevel);
            if (item != 0L)
            {
                float value = BitConverter.ToSingle(BitConverter.GetBytes(drv.ReadInt(item)), 0);
                if ((int)value > 0)
                {
                    result.Add(value);
                }
            }
        }
        return result;
    }

    /// <summary>
    /// 读取某技能全部成长属性项的指针列表。
    /// 对应 6.16 <c>Data._79AAB00B</c>。
    /// </summary>
    /// <param name="skillId">技能 ID</param>
    /// <returns>成长属性指针列表</returns>
    public static List<long> GetSkillGrowthPointers(int skillId)
    {
        List<long> result = new List<long>();
        long skillPointer = GetSkillStructPointer(GetRolePointer(), skillId);
        int count = drv.ReadInt(skillPointer + Address.技能属性 + 8);
        int skillLevel = drv.ReadInt(skillPointer + Address.技能等级);
        for (int i = 0; i < count; i++)
        {
            long item = GetSkillGrowthItemPointer(skillPointer, i, skillLevel);
            if (item != 0L)
            {
                result.Add(item);
            }
        }
        return result;
    }

    /// <summary>
    /// 读取角色已学技能全表。每行 15 列：
    /// [0]名称 [1]技能编号ID [2]等级 [3]上限等级 [4]冷却毫秒 [5]成长属性数 [6]技能结构体指针
    /// [7]无色标志 [8][9][10]保留空串 [11]最低学习等级 [12]技能精通 [13]保留空串 [14]伤害(float)。
    /// 名称含 "?" 或为空的条目会被过滤（多为隐藏/占位技能）。
    /// 对应 6.16 <c>Data.A5A7CA96</c>。
    /// </summary>
    /// <returns>技能表</returns>
    public static List<List<object>> GetSkillTable()
    {
        List<List<object>> table = new List<List<object>>();
        long rolePointer = GetRolePointer();
        long skillBar = drv.ReadInt64(rolePointer + Address.技能栏);
        int skillKind = drv.ReadInt(rolePointer + Address.技能判断);
        long listStart = drv.ReadInt64(skillBar + skillKind * 40 + Address.技能栏偏移);
        int count = SpanCountOrZero(listStart, drv.ReadInt64(skillBar + skillKind * 40 + Address.技能栏偏移 + 8), 24);
        for (int i = 0; i < count; i++)
        {
            long skillPointer = drv.ReadInt64(drv.ReadInt64(listStart + i * 24) + 16) - 16;
            if (skillPointer <= 0)
            {
                continue;
            }
            string name = drv.ReadString(skillPointer + Address.技能名称, 100);
            int skillId = drv.ReadInt(skillPointer + Address.技能编号ID);
            int minLevel = drv.ReadInt(skillPointer + Address.最低学习等级);
            int mastery = drv.ReadInt(skillPointer + Address.技能精通);
            int colorless = ((drv.ReadInt64(skillPointer + Address.技能无色) != 0L) ? drv.ReadInt(drv.ReadInt64(skillPointer + Address.技能无色) + 8) : 0);
            long structPointer = GetSkillStructPointer(rolePointer, skillId);
            int level = drv.ReadInt(skillPointer + Address.技能等级);
            int maxLevel = drv.ReadInt(skillPointer + Address.技能上限等级);
            int cooldown = drv.ReadInt(drv.ReadInt64(skillPointer + Address.技能冷却 + drv.ReadInt(Address.转职判断偏移) * 24) + level * 4 - 4);
            int growthCount = drv.ReadInt(structPointer + Address.技能属性 + 8);
            float damage = drv.ReadFloat(structPointer + Address.技能伤害偏移);
            if (name.Contains("?") || string.IsNullOrEmpty(name))
            {
                continue;
            }
            table.Add(new List<object>
            {
                name, skillId, level, maxLevel, cooldown, growthCount, structPointer, colorless,
                "", "", "", minLevel, mastery, "", damage
            });
        }
        return table;
    }

    /// <summary>共享金库按名称精确匹配；<paramref name="type"/> 同 <see cref="TraversalBackpack"/>。</summary>
    public static int TraversalCoffers(string name, int type = 2)
    {
        long num = drv.ReadInt64(drv.ReadInt64(Address.共享金库) + Address.物品栏偏移);
        for (int i = 0; i < 484; i++)
        {
            long num2 = drv.ReadInt64(drv.ReadInt64(num + i * 8) - 64);
            if (num2 > 0 && drv.ReadString(num2 + Address.物品名称, 56) == name)
            {
                switch (type)
                {
                    case 1:
                        return drv.ReadInt(num2 + Address.物品代码);
                    case 2:
                        return drv.ReadInt(num2 + Address.数量偏移);
                    case 3:
                        return i;
                }
            }
        }
        return -1;
    }

    #endregion

}
