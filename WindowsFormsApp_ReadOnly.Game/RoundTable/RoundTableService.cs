using System;
using System.Globalization;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 圆桌客户端的全局入口。AppConfig 里 txtRtHost 为空时整个能力关闭，
    /// 所以加上这套代码不会改变现有单机行为。
    /// </summary>
    internal static class RoundTableService
    {
        private static RTClient _client;
        private static RTServer _server;
        private static readonly object _lock = new object();
        private static bool _started;

        /// <summary>当前客户端，未启动时为 null。</summary>
        internal static RTClient Client
        {
            get { return _client; }
        }

        /// <summary>是否已连接中继。</summary>
        internal static bool IsConnected
        {
            get
            {
                RTClient client = _client;
                return client != null && client.IsConnected;
            }
        }

        /// <summary>按配置自动启动；配置不全时静默返回 false。</summary>
        internal static bool AutoStart()
        {
            lock (_lock)
            {
                if (_started)
                {
                    return IsConnected;
                }

                int serverPort;
                string serverPortText = AppConfig.Instance.ReadValue("txtRtServerPort", "");
                bool hostServer = int.TryParse(serverPortText, NumberStyles.Integer, CultureInfo.InvariantCulture, out serverPort) && serverPort > 0;
                if (hostServer)
                {
                    string serverError;
                    RTServer server = new RTServer();
                    if (!server.Start(serverPort, out serverError))
                    {
                        ActionLog.Fail("圆桌", "中继启动失败", serverError);
                        hostServer = false;
                    }
                    else
                    {
                        _server = server;
                    }
                }

                string host = AppConfig.Instance.ReadValue("txtRtHost", "");
                if (string.IsNullOrWhiteSpace(host))
                {
                    if (!hostServer)
                    {
                        return false;
                    }

                    // 本机当中继时，客户端直接连回环地址。
                    host = "127.0.0.1";
                }

                int port;
                string portText = AppConfig.Instance.ReadValue("txtRtPort", "");
                if (!int.TryParse(portText, NumberStyles.Integer, CultureInfo.InvariantCulture, out port) || port <= 0)
                {
                    port = 9527;
                }

                _started = true;
                RTClient client = new RTClient
                {
                    RoomName = AppConfig.Instance.ReadValue("txtRtRoom", ""),
                    RoomPass = AppConfig.Instance.ReadValue("txtRtPass", ""),
                    ExpectMemberCount = AppConfig.Instance.ReadValue("txtRtMemberCount", 1)
                };

                string error;
                if (!client.Start(host, port, out error))
                {
                    ActionLog.Fail("圆桌", "启动失败", error);
                    _started = false;
                    return false;
                }

                _client = client;
                // 圆桌连上了就把当前队伍人数说出来：这是唯一能验证「组队基址/组队人数」两个键是否还准的现场信号。
                string team = TeamProbe.Describe();
                Log.ToMainInfo("圆桌已启用，当前队伍：" + team + "。");
                if (team.StartsWith("1人", StringComparison.Ordinal))
                {
                    Log.ToMainWarning("圆桌开着但只有自己在队里：分票会照走，但单人进图拿不到队员票，先确认队伍。");
                }
                return true;
            }
        }

        /// <summary>队长上报本轮可用票池（票面数量列表，按顺序发）。</summary>
        internal static void ReportTicketPool(System.Collections.Generic.IEnumerable<int> counts)
        {
            RTClient client = _client;
            if (client == null || !client.IsConnected)
            {
                return;
            }

            client.ReportTicketPool(counts);
        }

        /// <summary>向中继要一张票；没有中继时返回 false 且不阻塞。</summary>
        internal static bool TryTakeTicket(int timeoutMs, out int ticket)
        {
            ticket = 0;
            RTClient client = _client;
            if (client == null || !client.IsConnected)
            {
                return false;
            }

            return client.RequestTicket(timeoutMs, System.Threading.CancellationToken.None, out ticket);
        }

        /// <summary>停止并复位，便于重新连接。</summary>
        internal static void Shutdown()
        {
            lock (_lock)
            {
                if (_server != null)
                {
                    _server.Dispose();
                    _server = null;
                }

                if (_client != null)
                {
                    _client.Stop();
                    _client.Dispose();
                    _client = null;
                }

                _started = false;
            }
        }
    }
}
