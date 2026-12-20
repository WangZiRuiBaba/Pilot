using System;
using System.Collections.Generic;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 圆桌房间状态快照。字段全部来自服务器广播，不在本地推导队长。
    /// </summary>
    internal sealed class RTState
    {
        /// <summary>房间名。</summary>
        internal string Room = "";

        /// <summary>当前队长名（服务器判定），空串表示未定。</summary>
        internal string Leader = "";

        /// <summary>成员名 → 状态文本。</summary>
        internal readonly Dictionary<string, string> Members = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>本轮是否已结束（收到 104，所有人无票）。</summary>
        internal bool RoundFinished;

        /// <summary>本轮分到的票数（-1 表示还没拿到）。</summary>
        internal int TicketCount = -1;

        /// <summary>圆桌模式编号。</summary>
        internal int Mode;

        /// <summary>成员数。</summary>
        internal int MemberCount
        {
            get { return Members.Count; }
        }

        /// <summary>生成一行可读摘要，用于日志。</summary>
        internal string Describe()
        {
            string leader = string.IsNullOrEmpty(Leader) ? "未定" : Leader;
            return "房间=" + (string.IsNullOrEmpty(Room) ? "-" : Room) +
                   " 成员=" + Members.Count +
                   "/" + Mode +
                   " 队长=" + leader +
                   (RoundFinished ? " 本轮已结束" : "");
        }
    }
}
