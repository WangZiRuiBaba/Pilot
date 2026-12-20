using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 游戏内存地址表：静态 VA 槽位 + 结构体内偏移，运行时从 <c>AddressData.txt</c> 注入。
/// 字段按区域拆在 Address.Skill、Address.Window、Address.Town，加载和加解密留在本文件。
/// </summary>
/// <remarks>
/// <para><see cref="LoadAddressFromFile"/> → <see cref="UpdateAddress1"/> 填充字段；与仓库基址维护 / <c>update_vm</c> 产物同格式。</para>
/// <para>字段按 <c>#region</c> 分组；新增键须同时改 txt、本类字段与 <see cref="UpdateAddress1"/> 一行。</para>
/// <para>读链用法见 <see cref="Data"/> 与 <c>产物/自动化_人物技能背包仓库.md</c>。</para>
/// </remarks>
internal partial class Address
{

    /// <summary>
    /// 更新地址组1
    /// 从配置数据中解析并更新第一组内存地址
    /// </summary>
    /// <param name="resData">配置数据字符串（格式：名称,值,名称,值...）</param>
    public static void UpdateAddress1(string resData)
    {
        城镇首 = ConvertAddress(resData, "城镇首");
        城镇尾 = ConvertAddress(resData, "城镇尾");
        技能栏 = ConvertAddress(resData, "技能栏");
        菜单ID = ConvertAddress(resData, "菜单ID");
        动作ID = ConvertAddress(resData, "动作ID");
        方向ID = ConvertAddress(resData, "方向ID");
        商店ID = ConvertAddress(resData, "商店ID");
        仓库ID = ConvertAddress(resData, "仓库ID");
        对话ID = ConvertAddress(resData, "对话ID");
        装备推荐 = ConvertAddress(resData, "装备推荐");
        物品类型 = ConvertAddress(resData, "物品类型");
        玩家信息 = ConvertAddress(resData, "玩家信息");
        建筑穿透 = ConvertAddress(resData, "建筑穿透");
        地图穿透 = ConvertAddress(resData, "地图穿透");
        强化偏移 = ConvertAddress(resData, "强化偏移");
        金库总格 = ConvertAddress(resData, "金库总格");
        未央分页 = ConvertAddress(resData, "未央分页");
        未央入场确认_1 = ConvertAddress(resData, "未央入场确认_1");
        未央入场确认_2 = ConvertAddress(resData, "未央入场确认_2");
        选中金库分页 = ConvertAddress(resData, "选中金库分页");
        物品价格 = ConvertAddress(resData, "物品价格");
        窗口矩形 = ConvertAddress(resData, "窗口矩形");
        窗口位置X = ConvertAddress(resData, "窗口位置X");
        邮箱基址 = ConvertAddress(resData, "邮箱基址");
        页签选中项 = ConvertAddress(resData, "页签选中项");
        当前血量 = ConvertAddress(resData, "当前血量");
        满血偏移 = ConvertAddress(resData, "满血偏移");
        特效基址 = ConvertAddress(resData, "特效基址");
        评分基址 = ConvertAddress(resData, "评分基址");
        通关时间 = ConvertAddress(resData, "通关时间");
        武器偏移 = ConvertAddress(resData, "武器偏移");
        上衣偏移 = ConvertAddress(resData, "上衣偏移");
        头肩偏移 = ConvertAddress(resData, "头肩偏移");
        下装偏移 = ConvertAddress(resData, "下装偏移");
        鞋子偏移 = ConvertAddress(resData, "鞋子偏移");
        腰带偏移 = ConvertAddress(resData, "腰带偏移");
        项链偏移 = ConvertAddress(resData, "项链偏移");
        手镯偏移 = ConvertAddress(resData, "手镯偏移");
        组队基址 = ConvertAddress(resData, "组队基址");
        组队人数 = ConvertAddress(resData, "组队人数");
        组队状态偏移 = ConvertAddress(resData, "组队状态偏移");
        公会名称 = ConvertAddress(resData, "公会名称");
        公会名称偏移 = ConvertAddress(resData, "公会名称偏移");
        公会仓库 = ConvertAddress(resData, "公会仓库");
        副本三速 = ConvertAddress(resData, "副本三速");
        游戏状态 = ConvertAddress(resData, "游戏状态");
        人物基址 = ConvertAddress(resData, "人物基址");
        房间编号 = ConvertAddress(resData, "房间编号");
        角色类型 = ConvertAddress(resData, "角色类型");
        角色等级 = ConvertAddress(resData, "角色等级");
        当前疲劳 = ConvertAddress(resData, "当前疲劳");
        最大疲劳 = ConvertAddress(resData, "最大疲劳");
        区域基址 = ConvertAddress(resData, "区域基址");
        商店基址 = ConvertAddress(resData, "商店基址");
        背包基址 = ConvertAddress(resData, "背包基址");
        负重基址 = ConvertAddress(resData, "负重基址");
        副本名称 = ConvertAddress(resData, "副本名称");
        通关次数 = ConvertAddress(resData, "通关次数");
        副本编号 = ConvertAddress(resData, "副本编号");
        地图边距 = ConvertAddress(resData, "地图边距");
        角色基址 = ConvertAddress(resData, "角色基址");
        玩家基址 = ConvertAddress(resData, "玩家基址");
        技能Ctrl = ConvertAddress(resData, "技能Ctrl");
        装备红字 = ConvertAddress(resData, "装备红字");
        副职业基址 = ConvertAddress(resData, "副职业基址");
        副职业编号 = ConvertAddress(resData, "副职业编号");
        一键分解窗口 = ConvertAddress(resData, "一键分解窗口");
        装备品级 = ConvertAddress(resData, "装备品级");
        装备名望 = ConvertAddress(resData, "装备名望");
        商店开始 = ConvertAddress(resData, "商店开始");
        商店结束 = ConvertAddress(resData, "商店结束");
        技能名称 = ConvertAddress(resData, "技能名称");
        脚下物品_2 = ConvertAddress(resData, "脚下物品_2");
        篝火判断 = ConvertAddress(resData, "篝火判断");
        窗口开始 = ConvertAddress(resData, "窗口开始");
        人物方向 = ConvertAddress(resData, "人物方向");
        人物名望 = ConvertAddress(resData, "人物名望");
        选图窗口 = ConvertAddress(resData, "选图窗口");
        是否开门 = ConvertAddress(resData, "是否开门");
        背包指针 = ConvertAddress(resData, "背包指针");
        时间基址 = ConvertAddress(resData, "时间基址");
        窗口数量 = ConvertAddress(resData, "窗口数量");
        怪物血量 = ConvertAddress(resData, "怪物血量");
        地面物品 = ConvertAddress(resData, "地面物品");
        地形偏移 = ConvertAddress(resData, "地形偏移");
        物品代码 = ConvertAddress(resData, "物品代码");
        物品名称 = ConvertAddress(resData, "物品名称");
        名称偏移 = ConvertAddress(resData, "名称偏移");
        坐标顺图 = ConvertAddress(resData, "坐标顺图");
        地图高度 = ConvertAddress(resData, "地图高度");
        地形开始 = ConvertAddress(resData, "地形开始");
        地图宽度 = ConvertAddress(resData, "地图宽度");
        类型偏移 = ConvertAddress(resData, "类型偏移");
        阵营偏移 = ConvertAddress(resData, "阵营偏移");
        方向偏移 = ConvertAddress(resData, "方向偏移");
        地形结束 = ConvertAddress(resData, "地形结束");
        地图偏移 = ConvertAddress(resData, "地图偏移");
        房间偏移 = ConvertAddress(resData, "房间偏移");
        索引偏移 = ConvertAddress(resData, "索引偏移");
        宽高偏移 = ConvertAddress(resData, "宽高偏移");
        数组偏移 = ConvertAddress(resData, "数组偏移");
        顺图偏移 = ConvertAddress(resData, "顺图偏移");
        门型偏移 = ConvertAddress(resData, "门型偏移");
        数量偏移 = ConvertAddress(resData, "数量偏移");
        代码偏移 = ConvertAddress(resData, "代码偏移");
        炉子状态 = ConvertAddress(resData, "炉子状态");
        玉荣背包 = ConvertAddress(resData, "玉荣背包");
        司南背包 = ConvertAddress(resData, "司南背包");
        词条编号 = ConvertAddress(resData, "词条编号");
        共享金库 = ConvertAddress(resData, "共享金库");
        技能判断 = ConvertAddress(resData, "技能判断");
        技能等级 = ConvertAddress(resData, "技能等级");
        技能状态 = ConvertAddress(resData, "技能状态");
        技能禁用 = ConvertAddress(resData, "技能禁用");
        任务基址 = ConvertAddress(resData, "任务基址");
        区域参数 = ConvertAddress(resData, "区域参数");
        任务区域 = ConvertAddress(resData, "任务区域");
        区域偏移 = ConvertAddress(resData, "区域偏移");
        任务类型 = ConvertAddress(resData, "任务类型");
        任务大小 = ConvertAddress(resData, "任务大小");
        任务等级 = ConvertAddress(resData, "任务等级");
        任务条件 = ConvertAddress(resData, "任务条件");
        任务副本 = ConvertAddress(resData, "任务副本");
        锁定耐久 = ConvertAddress(resData, "锁定耐久");
        锁定无色 = ConvertAddress(resData, "锁定无色");
        HOOK城镇移速 = ConvertAddress(resData, "HOOK城镇移速");
        独家Hook聚物 = ConvertAddress(resData, "独家Hook聚物");
        玉荣颜色 = ConvertAddress(resData, "玉荣颜色");
        指引偏移1 = ConvertAddress(resData, "指引偏移1");
        指引偏移2 = ConvertAddress(resData, "指引偏移2");
        对话基址B = ConvertAddress(resData, "对话基址B");
        城镇对象X = ConvertAddress(resData, "城镇对象X");
        城镇对象Y = ConvertAddress(resData, "城镇对象Y");
        箭头指引X = ConvertAddress(resData, "箭头指引X");
        箭头指引Y = ConvertAddress(resData, "箭头指引Y");
        城镇坐标X = ConvertAddress(resData, "城镇坐标X");
        城镇坐标Y = ConvertAddress(resData, "城镇坐标Y");
        地图开始2 = ConvertAddress(resData, "地图开始2");
        地图结束2 = ConvertAddress(resData, "地图结束2");
        当前房间X = ConvertAddress(resData, "当前房间X");
        当前房间Y = ConvertAddress(resData, "当前房间Y");
        BOSS房间X = ConvertAddress(resData, "BOSS房间X");
        BOSS房间Y = ConvertAddress(resData, "BOSS房间Y");
        主动技能_1 = ConvertAddress(resData, "主动技能_1");
        主动技能_2 = ConvertAddress(resData, "主动技能_2");
        司南类型_1 = ConvertAddress(resData, "司南类型_1");
        司南类型_2 = ConvertAddress(resData, "司南类型_2");
        冷却参数_1 = ConvertAddress(resData, "冷却参数_1");
        冷却参数_2 = ConvertAddress(resData, "冷却参数_2");
        判断冷却_1 = ConvertAddress(resData, "判断冷却_1");
        房间状态_1 = ConvertAddress(resData, "房间状态_1");
        房间状态_2 = ConvertAddress(resData, "房间状态_2");
        选中地图ID = ConvertAddress(resData, "选中地图ID");
        技能栏偏移 = ConvertAddress(resData, "技能栏偏移");
        技能编号ID = ConvertAddress(resData, "技能编号ID");
        最低学习等级 = ConvertAddress(resData, "最低学习等级");
        技能精通 = ConvertAddress(resData, "技能精通");
        技能无色 = ConvertAddress(resData, "技能无色");
        技能上限等级 = ConvertAddress(resData, "技能上限等级");
        技能冷却 = ConvertAddress(resData, "技能冷却");
        技能冷却_2 = ConvertAddress(resData, "技能冷却_2");
        转职判断偏移 = ConvertAddress(resData, "转职判断偏移");
        技能属性 = ConvertAddress(resData, "技能属性");
        技能伤害偏移 = ConvertAddress(resData, "技能伤害偏移");
        技能ID指针偏移_2 = ConvertAddress(resData, "技能ID指针偏移_2");
        窗口标题 = ConvertAddress(resData, "窗口标题");
        物品栏偏移 = ConvertAddress(resData, "物品栏偏移");
        物品栏1 = ConvertAddress(resData, "物品栏1");
        城镇小区域 = ConvertAddress(resData, "城镇小区域");
        城镇大区域 = ConvertAddress(resData, "城镇大区域");
        玉荣力偏移 = ConvertAddress(resData, "玉荣力偏移");
        角色玉荣力 = ConvertAddress(resData, "角色玉荣力");
        司南魔化值 = ConvertAddress(resData, "司南魔化值");
        ESC对话基址 = ConvertAddress(resData, "ESC对话基址");
        物品交易类型 = ConvertAddress(resData, "物品交易类型");
        思南属性偏移 = ConvertAddress(resData, "思南属性偏移");
        打开未央偏移 = ConvertAddress(resData, "打开未央偏移");
        选中地图难度 = ConvertAddress(resData, "选中地图难度");
        翻牌判断偏移 = ConvertAddress(resData, "翻牌判断偏移");
        角色初始指针 = ConvertAddress(resData, "角色初始指针");
        角色总数偏移 = ConvertAddress(resData, "角色总数偏移");
        偏爱角色数量 = ConvertAddress(resData, "偏爱角色数量");
        偏爱角色位置 = ConvertAddress(resData, "偏爱角色位置");
        普通角色数量 = ConvertAddress(resData, "普通角色数量");
        普通角色位置 = ConvertAddress(resData, "普通角色位置");
        选中界面偏移 = ConvertAddress(resData, "选中界面偏移");
        城镇指针偏移 = ConvertAddress(resData, "城镇指针偏移");
        区域指针偏移 = ConvertAddress(resData, "区域指针偏移");
        城镇对象类型 = ConvertAddress(resData, "城镇对象类型");
        玩家名称偏移 = ConvertAddress(resData, "玩家名称偏移");
        已学技能栏ID = ConvertAddress(resData, "已学技能栏ID");
        角色指针基址 = ConvertAddress(resData, "角色指针");
        无限聚物基址 = ConvertAddress(resData, "无限聚物");
        技能无CD基址 = ConvertAddress(resData, "技能无CD");
        已接任务首地址 = ConvertAddress(resData, "已接任务首地址");
        已接任务尾地址 = ConvertAddress(resData, "已接任务尾地址");
        全部任务首地址 = ConvertAddress(resData, "全部任务首地址");
        全部任务尾地址 = ConvertAddress(resData, "全部任务尾地址");
        方框提示偏移_2 = ConvertAddress(resData, "方框提示偏移_2");
        商店出售窗口ID = ConvertAddress(resData, "商店出售窗口ID");
        商店分解窗口ID = ConvertAddress(resData, "商店分解窗口ID");
        技能学习窗口ID = ConvertAddress(resData, "技能学习窗口ID");
        // SP 阈值门（样本 SkillNameTable.cs:543-592 / GameStateReader.ReadChainSkillSp）：SP = ReadInt32(ReadInt64(技能点数) + 技能SP点)
        技能点数 = ConvertAddress(resData, "技能点数");
        技能SP点 = ConvertAddress(resData, "技能SP点");
        融合司南界面ID = ConvertAddress(resData, "融合司南界面ID");
        融合司南添加偏移_1 = ConvertAddress(resData, "融合司南添加偏移_1");
    }

    /// <summary>
    /// 更新地址组2
    /// 从配置数据中解析并更新第二组内存地址
    /// </summary>
    /// <param name="resData">配置数据字符串（格式：名称,值,名称,值...）</param>
    public static void UpdateAddress2(string resData)
    {
        邮箱ID = ConvertAddress(resData, "邮箱ID");
        冒险指南 = ConvertAddress(resData, "冒险指南ID");
        周本基址 = ConvertAddress(resData, "周本基址");
        周本偏移 = ConvertAddress(resData, "周本偏移");
        // 账号级周本奖励读链（样本 _0614AE3F）。随风表目前缺后三个键，
        // 读到 0 时 HandleBt.Weekly 会按「不拦、只记 warning」处理，表补齐即自动生效。
        账号奖励RCX = ConvertAddress(resData, "账号奖励RCX");
        账号奖励_1 = ConvertAddress(resData, "账号奖励_1");
        账号奖励_2 = ConvertAddress(resData, "账号奖励_2");
        周本账号绑定 = ConvertAddress(resData, "周本账号绑定");
        周本账号绑定偏移 = ConvertAddress(resData, "周本账号绑定偏移");
        零点窗口 = ConvertAddress(resData, "零点窗口");
        传送阵ID = ConvertAddress(resData, "传送阵ID");
        BOSS个数 = ConvertAddress(resData, "BOSS个数");
        畅玩窗口ID = ConvertAddress(resData, "畅玩窗口ID");
        虚弱确认窗口ID = ConvertAddress(resData, "虚弱确认窗口ID");
        畅玩地图RCX = ConvertAddress(resData, "畅玩地图RCX");
        动态地图目录 = ConvertAddress(resData, "动态地图目录");
        普通地图目录 = ConvertAddress(resData, "普通地图目录");
        畅玩绑定_1 = ConvertAddress(resData, "畅玩绑定_1");
        畅玩绑定_2 = ConvertAddress(resData, "畅玩绑定_2");
        任务窗口ID = ConvertAddress(resData, "任务窗口ID");
        上架拍卖ID = ConvertAddress(resData, "上架拍卖ID");
        拍卖窗口ID = ConvertAddress(resData, "拍卖窗口ID");
        世界地图_1 = ConvertAddress(resData, "世界地图_1");
        世界地图_2 = ConvertAddress(resData, "世界地图_2");
        世界地图_3 = ConvertAddress(resData, "世界地图_3");
        世界地图_4 = ConvertAddress(resData, "世界地图_4");
        世界地图_5 = ConvertAddress(resData, "世界地图_5");
        EnsureWorldMapOffsets(resData);
        司南背包ID = ConvertAddress(resData, "司南背包id");
        上架价格开始 = ConvertAddress(resData, "上架价格开始");
        创建队伍窗口 = ConvertAddress(resData, "创建队伍窗口");
        队伍名称窗口 = ConvertAddress(resData, "队伍名称窗口");
        剧情支线窗口 = ConvertAddress(resData, "剧情支线窗口");
        频道窗口 = ConvertAddress(resData, "频道窗口");
        组队申请窗口 = ConvertAddress(resData, "组队申请窗口");
        队伍信息窗口 = ConvertAddress(resData, "队伍信息窗口");
        未央创建队伍窗口 = ConvertAddress(resData, "未央创建队伍窗口");
        组队申请切换频道 = ConvertAddress(resData, "组队申请切换频道");
        单人司南窗口 = ConvertAddress(resData, "单人司南窗口");
        组队司南窗口 = ConvertAddress(resData, "组队司南窗口");
        上架选中偏移 = ConvertAddress(resData, "上架选中偏移");
        仓库数量偏移 = ConvertAddress(resData, "仓库数量偏移");
        选中仓库基址 = ConvertAddress(resData, "选中仓库基址");
        选中仓库偏移1 = ConvertAddress(resData, "选中仓库偏移1");
        选中仓库偏移2 = ConvertAddress(resData, "选中仓库偏移2");
        剧情分支窗口ID = ConvertAddress(resData, "剧情分支窗口ID");
        技能学习提示ID = ConvertAddress(resData, "技能学习提示ID");
        换票仓库提示框 = ConvertAddress(resData, "换票仓库提示框");
    }

    /// <summary>6.16 semantic 别名。</summary>
    public static void ParseAddressText(string resData) => UpdateAddress2(resData);

    /// <summary>
    /// 精简表常删掉「世界地图_*」键名，但保留「世界选中_* / 传送选择偏移*」；
    /// 收藏栏读链仍用同一套偏移，此处做别名与 6.16 默认偏移兜底（非 VA）。
    /// W31：默认表里旧「世界地图_1=0x33748」在 6.16 实读为 0 且键存在时不会被
    /// 下面的零值兜底覆盖，导致整条 世界选中 链失效；改为只要 世界选中_1/_2 存在
    /// 就优先采用（两者是同一链 WS1=第二跳、WS2=第三跳，活体已验证 0x33BF8 / 0x3B8），
    /// 缺键时才保留表内旧 世界地图_* 并随后套默认值。
    /// </summary>
    private static void EnsureWorldMapOffsets(string resData)
    {
        long selected1 = ConvertAddress(resData, "世界选中_1");
        if (selected1 == 0L)
        {
            selected1 = ConvertAddress(resData, "传送选择偏移");
        }
        if (selected1 > 0L)
        {
            世界地图_1 = selected1;
        }
        else if (世界地图_1 == 0L)
        {
            世界地图_1 = ConvertAddress(resData, "世界地图_1");
        }
        long selected2 = ConvertAddress(resData, "世界选中_2");
        if (selected2 == 0L)
        {
            selected2 = ConvertAddress(resData, "传送选择偏移2");
        }
        if (selected2 > 0L)
        {
            世界地图_2 = selected2;
        }
        else if (世界地图_2 == 0L)
        {
            世界地图_2 = ConvertAddress(resData, "世界地图_2");
        }
        if (世界地图_3 == 0L)
        {
            世界地图_3 = 0xA88L;
        }
        if (世界地图_4 == 0L)
        {
            世界地图_4 = 0x1C8L;
        }
        if (世界地图_5 == 0L)
        {
            世界地图_5 = 0x20L;
        }
    }

    static string _parseSource;
    static Dictionary<string, long> _parseMap;

    /// <summary>
    /// 从基址表文本里按键名取出数值。解析交给 <c>Dxf.AddressTable</c>，同一段文本只解析一次。
    /// </summary>
    private static long ConvertAddress(string resData, string Name)
    {
        if (string.IsNullOrEmpty(resData) || string.IsNullOrEmpty(Name))
        {
            return 0L;
        }
        if (!object.ReferenceEquals(_parseSource, resData))
        {
            _parseSource = resData;
            _parseMap = Dxf.AddressTable.AddressTable.ToDictionary(Dxf.AddressTable.AddressTable.Parse(resData));
        }
        long value;
        if (_parseMap != null && _parseMap.TryGetValue(Name, out value))
        {
            return value;
        }
        return 0L;
    }
    /// <summary>
    /// 转换地址
    /// 从配置数据中查找指定名称的地址值并转换为长整数
    /// 支持十六进制（0X/0x开头）和十进制格式
    /// </summary>
    /// <param name="resData">配置数据字符串（格式：名称,值,名称,值...）</param>
    /// <param name="Name">要查找的地址名称</param>
    /// <returns>地址值（长整数），如果未找到或转换失败则返回0</returns>
    //   private static long ConvertAddress(string resData, string Name)
    //{
    //	if (string.IsNullOrEmpty(resData) || string.IsNullOrEmpty(Name))
    //	{
    //		return 0L;
    //	}

    //	// 按逗号、换行符分割配置数据
    //	string[] array = resData.Split(new char[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
    //	for (int i = 0; i < array.Length - 1; i++)
    //	{
    //		string currentName = array[i].Trim();
    //		string nextValue = array[i + 1].Trim();

    //		// 查找匹配的名称（忽略大小写）
    //		if (currentName.Equals(Name, StringComparison.OrdinalIgnoreCase))
    //		{
    //			// 支持十六进制格式 (0X... 或 0x...)
    //			if (nextValue.StartsWith("0X", StringComparison.OrdinalIgnoreCase) || 
    //			    nextValue.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
    //			{
    //				if (long.TryParse(nextValue.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out var hexResult))
    //				{
    //					return hexResult;
    //				}
    //			}
    //			// 支持十进制格式
    //			else if (long.TryParse(nextValue, out var decResult))
    //			{
    //				return decResult;
    //			}
    //		}
    //	}
    //	return 0L;
    //}

    /// <summary>
    /// 从文件加载基址数据并更新
    /// </summary>
    /// <param name="filePath">文件路径，如果为空则使用默认路径</param>
    /// <returns>是否成功加载</returns>
    public static bool LoadAddressFromFile(string filePath = null)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath))
            {
                string suifeng = SuifengTablePath.ResolveOptionalTablePath();
                filePath = !string.IsNullOrEmpty(suifeng) && File.Exists(suifeng)
                    ? suifeng
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AddressData.txt");
            }

            if (!File.Exists(filePath))
            {
                Diag.Log("AddressData: 文件不存在 " + filePath);
                return false;
            }

            string content = File.ReadAllText(filePath, Encoding.UTF8);
            if (string.IsNullOrEmpty(content))
            {
                Diag.Log("AddressData: 文件为空 " + filePath);
                return false;
            }

            // 更新所有基址
            UpdateAddress1(content);
            UpdateAddress2(content);

            // 关键锚点写日志：以后换版本时，一眼能看出读到的是新表还是旧表
            Diag.Log("AddressData: 载入 " + filePath
                + " 长度=" + content.Length
                + " 人物基址=0X" + 人物基址.ToString("X")
                + " 城镇首=0X" + 城镇首.ToString("X")
                + " 名称偏移=0X" + 名称偏移.ToString("X")
                + " 满血偏移=0X" + 满血偏移.ToString("X")
                + " 地图偏移=0X" + 地图偏移.ToString("X"));

            // 安全闸门：2026-10-25 出过一次整表解析成 0 的事故——自动化拿着全 0 的地址
            // 去读内存/发按键，游戏直接被顶得不能动。这里宁可停下来报错，也不带着空表跑脚本。
            if (人物基址 == 0L || 城镇首 == 0L || 名称偏移 == 0L)
            {
                string msg = "基址表解析异常：关键锚点为 0（人物基址=0X" + 人物基址.ToString("X")
                    + " 城镇首=0X" + 城镇首.ToString("X")
                    + " 名称偏移=0X" + 名称偏移.ToString("X")
                    + "），请勿运行脚本。\r\n表文件：" + filePath
                    + "\r\n长度=" + content.Length + " 字符。\r\n"
                    + "常见原因：编码不是 UTF-8、换行/分隔符格式变了、表被旧版本覆盖。\r\n"
                    + "自检命令：Pilot.exe --checktable";
                Diag.Log("AddressData: !! 锚点为 0，判定表无效 !!");
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TABLE_ERROR.txt"), msg, Encoding.UTF8);
                }
                catch
                {
                }
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            Diag.Log("AddressData: 解析异常 " + ex.GetType().Name + ": " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 保存加密的地址数据
    /// 将地址数据加密后保存到文件
    /// </summary>
    /// <param name="resData">要保存的地址数据</param>
    public static void SaveEncryptedAddressData(string resData)
    {
        try
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Int64");
            string contents = EncryptData(resData);
            File.WriteAllText(path, contents, Encoding.UTF8);
        }
        catch (Exception)
        {
        }
    }

    /// <summary>
    /// 加载并解密地址数据
    /// 从文件加载加密的地址数据并解密
    /// </summary>
    /// <returns>解密后的地址数据，如果文件不存在或解密失败则返回空字符串</returns>
    public static string LoadDecryptedAddressData()
    {
        try
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Int64");
            if (!File.Exists(path))
            {
                return string.Empty;
            }
            return DecryptData(File.ReadAllText(path, Encoding.UTF8));
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// 加密数据
    /// 使用XOR加密算法对数据进行加密，然后转换为Base64字符串
    /// </summary>
    /// <param name="data">要加密的数据</param>
    /// <returns>加密后的Base64字符串，失败返回空字符串</returns>
    private static string EncryptData(string data)
    {
        try
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] array = GenerateKey();
            byte[] array2 = new byte[bytes.Length];
            // XOR加密
            for (int i = 0; i < bytes.Length; i++)
            {
                array2[i] = (byte)(bytes[i] ^ array[i % array.Length]);
            }
            return Convert.ToBase64String(array2);
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// 解密数据
    /// 从Base64字符串解密数据（XOR加密是可逆的）
    /// </summary>
    /// <param name="encryptedData">加密的Base64字符串</param>
    /// <returns>解密后的数据，失败返回空字符串</returns>
    private static string DecryptData(string encryptedData)
    {
        try
        {
            byte[] array = Convert.FromBase64String(encryptedData);
            byte[] array2 = GenerateKey();
            byte[] array3 = new byte[array.Length];
            // XOR解密（与加密过程相同）
            for (int i = 0; i < array.Length; i++)
            {
                array3[i] = (byte)(array[i] ^ array2[i % array2.Length]);
            }
            return Encoding.UTF8.GetString(array3);
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// 生成加密密钥
    /// 基于应用程序基目录路径生成SHA256哈希作为加密密钥
    /// </summary>
    /// <returns>加密密钥字节数组</returns>
    private static byte[] GenerateKey()
    {
        try
        {
            string s = AppDomain.CurrentDomain.BaseDirectory + "WindowsFormsApp_ReadOnly_Address_Key";
            using SHA256 sHA = SHA256.Create();
            return sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
        }
        catch
        {
            // 如果生成失败，使用备用密钥
            return Encoding.UTF8.GetBytes("BackupKey_Address_2024");
        }
    }

    /// <summary>
    /// 加载并更新地址（从加密文件）
    /// 从加密文件加载地址数据并更新所有地址
    /// </summary>
    /// <returns>是否成功加载和更新</returns>
    public static bool LoadAndUpdateAddressFromFile()
    {
        try
        {
            string text = LoadDecryptedAddressData();
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            // 更新地址组2的所有地址
            邮箱ID = ConvertAddress(text, "邮箱ID");
            冒险指南 = ConvertAddress(text, "冒险指南ID");
            周本基址 = ConvertAddress(text, "周本基址");
            周本偏移 = ConvertAddress(text, "周本偏移");
            零点窗口 = ConvertAddress(text, "零点广告ID");
            传送阵ID = ConvertAddress(text, "传送阵ID");
            BOSS个数 = ConvertAddress(text, "BOSS个数");
            畅玩窗口ID = ConvertAddress(text, "畅玩窗口ID");
            虚弱确认窗口ID = ConvertAddress(text, "虚弱确认窗口ID");
            畅玩地图RCX = ConvertAddress(text, "畅玩地图RCX");
            动态地图目录 = ConvertAddress(text, "动态地图目录");
            普通地图目录 = ConvertAddress(text, "普通地图目录");
            畅玩绑定_1 = ConvertAddress(text, "畅玩绑定_1");
            畅玩绑定_2 = ConvertAddress(text, "畅玩绑定_2");
            任务窗口ID = ConvertAddress(text, "任务窗口ID");
            上架拍卖ID = ConvertAddress(text, "上架拍卖ID");
            拍卖窗口ID = ConvertAddress(text, "拍卖窗口ID");
            世界地图_1 = ConvertAddress(text, "世界地图_1");
            世界地图_2 = ConvertAddress(text, "世界地图_2");
            世界地图_3 = ConvertAddress(text, "世界地图_3");
            世界地图_4 = ConvertAddress(text, "世界地图_4");
            世界地图_5 = ConvertAddress(text, "世界地图_5");
            EnsureWorldMapOffsets(text);
            司南背包ID = ConvertAddress(text, "司南背包id");
            上架价格开始 = ConvertAddress(text, "上架价格开始");
            创建队伍窗口 = ConvertAddress(text, "创建队伍窗口");
            队伍名称窗口 = ConvertAddress(text, "队伍名称窗口");
            剧情支线窗口 = ConvertAddress(text, "剧情支线窗口");
            频道窗口 = ConvertAddress(text, "频道窗口");
            组队申请窗口 = ConvertAddress(text, "组队申请窗口");
            队伍信息窗口 = ConvertAddress(text, "队伍信息窗口");
            未央创建队伍窗口 = ConvertAddress(text, "未央创建队伍窗口");
            组队申请切换频道 = ConvertAddress(text, "组队申请切换频道");
            单人司南窗口 = ConvertAddress(text, "单人司南窗口");
            组队司南窗口 = ConvertAddress(text, "组队司南窗口");
            上架选中偏移 = ConvertAddress(text, "上架选中偏移");
            仓库数量偏移 = ConvertAddress(text, "仓库数量偏移");
            选中仓库基址 = ConvertAddress(text, "选中仓库基址");
            选中仓库偏移1 = ConvertAddress(text, "选中仓库偏移1");
            选中仓库偏移2 = ConvertAddress(text, "选中仓库偏移2");
            剧情分支窗口ID = ConvertAddress(text, "剧情分支窗口ID");
            技能学习提示ID = ConvertAddress(text, "技能学习提示ID");
            换票仓库提示框 = ConvertAddress(text, "换票仓库提示框");
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

}
