using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 游戏数据读取层：通过 <see cref="DRV"/> 读虚拟机内存，对外暴露静态查询 API。
/// </summary>
/// <remarks>
/// <para>依赖 <see cref="Address"/> 中由 <c>AddressData.txt</c> 加载的槽位与结构体偏移。</para>
/// <para>读链约定见仓库 <c>产物/自动化_人物技能背包仓库.md</c>；版更后优先跑 <c>脚本/update_vm.ps1</c> 而非改硬编码偏移。</para>
/// <para>实现按 <c>#region</c> 拆在同目录 <c>Data.*.cs</c> partial 中：窗口、角色、地图、房间、快照、背包、畅玩与战斗、技能、调试。</para>
/// </remarks>
internal partial class Data
{
    /// <summary>DMA 单例，全局唯一读端。</summary>
    private static readonly DRV drv = DRV.Instance;

    /// <summary><see cref="IsSpecifiedAction"/> 等用的合法动作 ID 白名单片段。</summary>
    private static int[] roleSteta = new int[2] { 0, 14 };

    /// <summary>实体/技能/调试表一次最多扫这么多项；跨度非法或更大视为空表。</summary>
    private const int MaxSpanScan = 512;

    /// <summary>把 [start, end) 按 <paramref name="stride"/> 折成元素个数。非法或超过 <see cref="MaxSpanScan"/> 返回 0。</summary>
    private static int SpanCountOrZero(long start, long end, int stride)
    {
        if (start <= 0L || end <= start || stride <= 0)
            {
                return 0;
            }
        long count = (end - start) / stride;
        if (count <= 0L || count > MaxSpanScan)
            {
                return 0;
            }
        return (int)count;
    }

}
