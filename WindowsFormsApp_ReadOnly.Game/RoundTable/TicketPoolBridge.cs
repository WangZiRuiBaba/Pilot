using System;
using System.Collections.Generic;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 票池与搬砖流程之间的桥。只在中继真实连上时才动作，没配 txtRtHost 时全部是 no-op。
    /// </summary>
    internal static class TicketPoolBridge
    {
        private static string _lastPublished;

        /// <summary>上一次从服务器领到的票面，0 表示没领到。</summary>
        internal static int LastGrantedTicket { get; private set; }

        /// <summary>
        /// 队长把背包里符合条件的票上报成票池。票面没变化时不重复发，避免每秒刷一次。
        /// </summary>
        internal static void PublishPoolIfLeader()
        {
            if (!Config.g_RoundTableEnabled || !Config.g_IsCaptain || !RoundTableService.IsConnected)
            {
                return;
            }

            List<int> levels = HandleWy.TicketLevels();
            string signature = string.Join(",", levels.ConvertAll(delegate (int level) { return level.ToString(); }).ToArray());
            if (string.Equals(signature, _lastPublished, StringComparison.Ordinal))
            {
                return;
            }

            if (levels.Count == 0)
            {
                return;
            }

            _lastPublished = signature;
            RoundTableService.ReportTicketPool(levels);
            ActionLog.Step("圆桌", "上报票池", levels.Count.ToString() + " 张：" + signature);
        }

        /// <summary>
        /// 选票时该用的票面：只有「圆桌开启 + 自己是队员 + 确实分到票」才返回 >0，其余一律 0（走原逻辑）。
        /// </summary>
        internal static int GrantedTicketForPick()
        {
            if (!Config.g_RoundTableEnabled || Config.g_IsCaptain)
            {
                return 0;
            }

            return LastGrantedTicket > 0 ? LastGrantedTicket : 0;
        }

        /// <summary>票池变化后允许重新上报（进图、换角色后调用）。</summary>
        internal static void ResetPublishCache()
        {
            _lastPublished = null;
        }

        /// <summary>队员向中继要一张票；拿到就记下来并打日志。</summary>
        internal static bool TryReserveForMember(int timeoutMs)
        {
            if (!Config.g_RoundTableEnabled || Config.g_IsCaptain || !RoundTableService.IsConnected)
            {
                return false;
            }

            int ticket;
            if (!RoundTableService.TryTakeTicket(timeoutMs, out ticket))
            {
                LastGrantedTicket = 0;
                ActionLog.Step("圆桌", "没领到票", "票池为空或超时");
                return false;
            }

            LastGrantedTicket = ticket;
            ActionLog.Step("圆桌", "领到票", "票面=" + ticket.ToString());
            return true;
        }
    }
}
