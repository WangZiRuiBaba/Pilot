using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 地图名、副本名和通关时间的读取。
/// </summary>
internal partial class Data
{

    #region 拍卖、地图名与坐标

    /// <summary>拍卖列表第 0 行最低价（<see cref="GetLowestPrice(long, int)"/> 快捷入口）。</summary>
    public static int GetLowestPrice(long ptr)
    {
        return GetLowestPrice(ptr, 0);
    }

    /// <summary>
    /// 取拍卖最低价（作者 E386590F(win, row)）：列表第 row 行，行距 4 字节。
    /// row=0 等价于旧行为。
    /// </summary>
    public static int GetLowestPrice(long ptr, int row)
    {
        try
        {
            if (row < 0)
            {
                row = 0;
            }
            long list = drv.ReadInt64(ptr + Address.上架价格开始);
            if (list <= 0L)
            {
                return 0;
            }
            return drv.ReadInt(list + row * 4);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>拍卖窗口系统推荐上架价。</summary>
    public static int GetRecommendedPrice(long ptr)
    {
        return drv.ReadInt(ptr + Address.上架推荐价格);
    }

    /// <summary>白云谷房间 BOSS 数量；<see cref="Address.BOSS个数"/> 未配置或房间无效时返回 0。</summary>
    public static int BaiyunBoosNumber()
    {
        // 6.16 服务端不再下发“BOSS个数”这一项（WeChat 自身改从本地 Int64 缓存读），
        // 值为 0 时直接放弃，避免 +0 读到房间对象头部的脏数据。
        if (Address.BOSS个数 == 0L)
        {
            return 0;
        }
        long room = drv.ReadInt64(GetRolePtr() + Address.房间偏移);
        if (room == 0L)
        {
            return 0;
        }
        return drv.ReadInt(room + Address.BOSS个数);
    }

    /// <summary>当前副本名称字符串。</summary>
    public static string GetMapName()
    {
        return drv.ReadString(Address.副本名称);
    }

    /// <summary>实体或地面掉落物名称；<paramref name="isGoods"/> 为 true 时走地面物品名称链。</summary>
    public static string GetObjectName(long objPtr, bool isGoods = false)
    {
        if (isGoods)
        {
            return drv.ReadString(drv.ReadInt64(objPtr + Address.地面物品) + Address.物品名称, 66, goods: true);
        }
        return drv.ReadString(objPtr + Address.名称偏移, 56);
    }

    /// <summary>评分界面通关用时，格式化为「分/秒/厘秒」中文显示串。</summary>
    public static string GetPassGameTime()
    {
        int num = drv.ReadInt(drv.ReadInt64(Address.评分基址) + Address.通关时间);
        TimeSpan timeSpan = TimeSpan.FromMilliseconds(num);
        int num2 = timeSpan.Milliseconds / 10;
        if (num < 1000)
        {
            return $"0秒{num2:00}";
        }
        if (num < 60000)
        {
            return $"{(int)timeSpan.TotalSeconds}秒{num2:00}";
        }
        return $"{(int)timeSpan.TotalMinutes}分{timeSpan.Seconds}秒{num2:00}";
    }

    /// <summary>世界地图第 <paramref name="index"/> 项显示名称。</summary>
    public static string GetWorldMapName(int index)
    {
        // W31：改走 Data.Role 的统一收藏槽读取（带链校验；名称指针在槽 +0x28，旧代码 +0x30 读错 8 字节）。
        return GetWorldMapFavoriteName(index);
    }

    /// <summary>城镇任务指引箭头方向（弧度/浮点，读指引偏移链 +4）。</summary>
    public static float GetArrowDirection()
    {
        long num = drv.ReadInt64(Address.区域参数);
        long num2 = drv.ReadInt64(num + Address.指引偏移1);
        long num3 = drv.ReadInt64(num2 + Address.指引偏移2);
        return drv.ReadFloat(num3 + 4);
    }

    /// <summary>地图实体对象代码（<see cref="Address.代码偏移"/>）。</summary>
    public static long GetObjectCode(long objPtr)
    {
        return drv.ReadInt64(objPtr + Address.代码偏移);
    }

    #endregion

}
