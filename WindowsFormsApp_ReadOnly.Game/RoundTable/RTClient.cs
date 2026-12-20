using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 圆桌中继客户端。线格式对齐样本（4 字节长度 + {"Type":N,"Data":"…"}），
    /// 但 Data 内层字段名由我们自定义（样本还原版没保留字段名），所以只能连自建中继。
    /// 默认不启动：AppConfig 里 txtRtHost 为空就整体 no-op。
    /// </summary>
    internal sealed class RTClient : IDisposable
    {
        private const int HeartbeatIntervalMs = 30000;
        private const int ReconnectDelayMs = 5000;

        private readonly object _sendLock = new object();
        private readonly RTState _state = new RTState();

        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private Thread _heartbeatThread;
        private volatile bool _running;
        private volatile bool _sessionUp;
        private volatile bool _loopsStarted;
        private string _host;
        private int _port;
        private int _reconnects;
        private int _ticketFilterSent;
        private int _lastGranted = int.MinValue;

        /// <summary>状态变化通知（可能在接收线程上触发）。</summary>
        internal event Action<RTState> StateChanged;

        /// <summary>收到「本轮结束」时触发。</summary>
        internal event Action RoundFinished;

        /// <summary>收到服务器发票时触发，参数为票面数量（0 表示无票）。</summary>
        internal event Action<int> TicketGranted;

        /// <summary>是否处于连接状态。</summary>
        internal bool IsConnected
        {
            get { return _running && _sessionUp; }
        }

        /// <summary>当前状态快照。</summary>
        internal RTState State
        {
            get { return _state; }
        }

        /// <summary>连上之后自动建房的房间参数。</summary>
        internal string RoomName = "";
        internal string RoomPass = "";
        internal int Mode;
        internal int ExpectMemberCount = 1;
        internal bool LeaderPicks = true;

        /// <summary>
        /// 连服务器并建房。首次失败不算致命：后台每 5 秒重试一次，连上后自动补发 Hello/CreateRoom。
        /// </summary>
        internal bool Start(string host, int port, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(host))
            {
                error = "未配置圆桌服务器地址";
                return false;
            }

            _host = host;
            _port = port;
            _running = true;

            bool first = OpenSession(out error);
            if (!_loopsStarted)
            {
                _loopsStarted = true;

                _heartbeatThread = new Thread(HeartbeatLoop)
                {
                    IsBackground = true,
                    Name = "圆桌心跳"
                };
                _heartbeatThread.Start();

                Thread supervisor = new Thread(SuperviseLoop)
                {
                    IsBackground = true,
                    Name = "圆桌重连"
                };
                supervisor.Start();
            }

            if (!first)
            {
                error = error + "（已转入后台重试）";
                ActionLog.Fail("圆桌", "首次连接失败", error);
            }

            return first;
        }

        /// <summary>
        /// 重建一个会话：TCP 连接 + 接收线程 + Hello/建房。失败时把原因写进 error。
        /// </summary>
        private bool OpenSession(out string error)
        {
            error = "";
            Dispose();

            try
            {
                TcpClient client = new TcpClient();
                client.NoDelay = true;
                client.Connect(_host, _port);
                _client = client;
                _stream = client.GetStream();
                _sessionUp = true;
            }
            catch (Exception ex)
            {
                error = "连接圆桌服务器失败：" + ex.Message;
                _sessionUp = false;
                Dispose();
                return false;
            }

            // 会话内状态归零：断线重连后要重新上报
            Interlocked.Exchange(ref _ticketFilterSent, 0);

            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true,
                Name = "圆桌接收"
            };
            _receiveThread.Start();

            if (_reconnects == 0)
            {
                ActionLog.Step("圆桌", "已连接", _host + ":" + _port.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                ActionLog.Step("圆桌", "已重连", _host + ":" + _port.ToString(CultureInfo.InvariantCulture) +
                    " 第 " + _reconnects.ToString(CultureInfo.InvariantCulture) + " 次");
            }

            SendHello();
            SendCreateRoom();
            ReportMemberCount(ExpectMemberCount);
            ReportLeaderPicks(LeaderPicks);
            return true;
        }

        /// <summary>后台守护：掉线后按 ReconnectDelayMs 重连，直到 Stop。</summary>
        private void SuperviseLoop()
        {
            while (_running)
            {
                if (_sessionUp)
                {
                    Thread.Sleep(500);
                    continue;
                }

                Thread.Sleep(ReconnectDelayMs);
                if (!_running)
                {
                    break;
                }

                _reconnects++;
                string error;
                if (!OpenSession(out error))
                {
                    ActionLog.Fail("圆桌", "重连失败", error);
                }
            }
        }

        /// <summary>断开连接（幂等）。</summary>
        internal void Stop()
        {
            if (!_running)
            {
                return;
            }

            try
            {
                if (_stream != null)
                {
                    Send(RTType.LeaveRoom, null);
                }
            }
            catch
            {
            }

            _running = false;
            CloseSession();
            ActionLog.Step("圆桌", "已断开", _state.Describe());
        }

        /// <summary>发送一条消息；未连接时静默丢弃。</summary>
        internal void Send(RTType type, Dictionary<string, string> fields)
        {
            if (!IsConnected || _stream == null)
            {
                return;
            }

            try
            {
                string data = fields == null ? null : BuildFlatJson(fields);
                lock (_sendLock)
                {
                    RTFrame.WriteFrame(_stream, type, data);
                }
            }
            catch (Exception ex)
            {
                ActionLog.Fail("圆桌", "发送失败", ex.Message);
                CloseSession();
            }
        }

        /// <summary>上报期望人数。</summary>
        internal void ReportMemberCount(int count)
        {
            ExpectMemberCount = count;
            Send(RTType.SetMemberCount, new Dictionary<string, string>
            {
                { "Count", count.ToString(CultureInfo.InvariantCulture) }
            });
        }

        /// <summary>上报是否由队长统一选票。</summary>
        internal void ReportLeaderPicks(bool leaderPicks)
        {
            LeaderPicks = leaderPicks;
            Send(RTType.SetLeaderPicks, new Dictionary<string, string>
            {
                { "LeaderPicks", leaderPicks ? "true" : "false" }
            });
        }

        /// <summary>上报司南筛选阈值（只报一次，避免刷屏）。</summary>
        internal void ReportTicketFilter(int minMob, int maxMob, int minFame, int maxFame)
        {
            if (Interlocked.Exchange(ref _ticketFilterSent, 1) == 1)
            {
                return;
            }

            Send(RTType.SetTicketFilter, new Dictionary<string, string>
            {
                { "MinMob", minMob.ToString(CultureInfo.InvariantCulture) },
                { "MaxMob", maxMob.ToString(CultureInfo.InvariantCulture) },
                { "MinFame", minFame.ToString(CultureInfo.InvariantCulture) },
                { "MaxFame", maxFame.ToString(CultureInfo.InvariantCulture) }
            });
        }

        /// <summary>队长上报本轮可用票池：按上报顺序发，元素是每张票的「怪物数」或 1。</summary>
        internal void ReportTicketPool(IEnumerable<int> counts)
        {
            if (counts == null)
            {
                return;
            }

            StringBuilder builder = new StringBuilder(64);
            bool first = true;
            foreach (int count in counts)
            {
                if (count <= 0)
                {
                    continue;
                }

                if (!first)
                {
                    builder.Append(',');
                }

                first = false;
                builder.Append(count.ToString(CultureInfo.InvariantCulture));
            }

            Send(RTType.TicketPool, new Dictionary<string, string>
            {
                { "Counts", builder.ToString() }
            });
        }

        /// <summary>
        /// 向中继要一张票。返回 true 表示拿到了（<paramref name="ticket"/> 为票面），
        /// false 表示超时或票池已空（此时 <paramref name="ticket"/> 为 0）。
        /// </summary>
        internal bool RequestTicket(int timeoutMs, CancellationToken token, out int ticket)
        {
            ticket = 0;
            _lastGranted = int.MinValue;
            Send(RTType.TicketRequest, null);

            int waited = 0;
            while (waited < timeoutMs)
            {
                if (token.IsCancellationRequested)
                {
                    return false;
                }

                if (_lastGranted != int.MinValue)
                {
                    ticket = _lastGranted;
                    return ticket > 0;
                }

                Thread.Sleep(50);
                waited += 50;
            }

            return false;
        }

        /// <summary>是否本轮已经结束（所有人无票）。</summary>
        internal bool IsRoundFinished
        {
            get { return _state.RoundFinished; }
        }

        /// <summary>等待本轮结束信号，超时返回 false。</summary>
        internal bool WaitRoundFinished(int timeoutMs, CancellationToken token)
        {
            int waited = 0;
            while (!_state.RoundFinished && waited < timeoutMs)
            {
                if (token.IsCancellationRequested)
                {
                    return false;
                }

                Thread.Sleep(200);
                waited += 200;
            }

            return _state.RoundFinished;
        }

        /// <summary>释放连接资源。</summary>
        public void Dispose()
        {
            try
            {
                if (_stream != null)
                {
                    _stream.Dispose();
                }
            }
            catch
            {
            }

            try
            {
                if (_client != null)
                {
                    _client.Close();
                }
            }
            catch
            {
            }

            _sessionUp = false;
            _stream = null;
            _client = null;
        }

        /// <summary>只关掉当前会话，不改变「要连着」的意图，交给守护线程重连。</summary>
        private void CloseSession()
        {
            Dispose();
        }

        private void SendHello()
        {
            Send(RTType.Hello, new Dictionary<string, string>
            {
                { "App", "Pilot" },
                { "Ver", "1" }
            });
        }

        private void SendCreateRoom()
        {
            Send(RTType.CreateRoom, new Dictionary<string, string>
            {
                { "Room", RoomName },
                { "Pass", RoomPass },
                { "Mode", Mode.ToString(CultureInfo.InvariantCulture) }
            });
        }

        private void HeartbeatLoop()
        {
            while (_running)
            {
                Thread.Sleep(HeartbeatIntervalMs);
                if (!_running)
                {
                    break;
                }

                if (!_sessionUp)
                {
                    continue;
                }

                Send(RTType.Heartbeat, null);
            }
        }

        private void ReceiveLoop()
        {
            while (_running)
            {
                RTType type;
                string data;
                byte[] body;
                try
                {
                    body = RTFrame.ReadFrame(_stream, out type, out data);
                }
                catch (Exception ex)
                {
                    if (_running)
                    {
                        ActionLog.Fail("圆桌", "接收异常", ex.Message);
                    }

                    break;
                }

                if (body == null)
                {
                    break;
                }

                Handle(type, data);
            }

            bool wasUp = _sessionUp;
            CloseSession();
            if (_running && wasUp)
            {
                ActionLog.Fail("圆桌", "连接断开", "服务器或网络中断，5 秒后重连");
            }
        }

        private void Handle(RTType type, string data)
        {
            Dictionary<string, string> fields = RTFrame.ParseFields(data);
            switch (type)
            {
                case RTType.CreateRoomResult:
                    _state.Room = fields.ContainsKey("Room") ? fields["Room"] : RoomName;
                    bool ok = !fields.ContainsKey("Ok") || string.Equals(fields["Ok"], "true", StringComparison.OrdinalIgnoreCase);
                    if (ok)
                    {
                        ActionLog.Step("圆桌", "建房成功", _state.Room);
                        ReportMemberCount(ExpectMemberCount);
                        ReportLeaderPicks(LeaderPicks);
                    }
                    else
                    {
                        ActionLog.Fail("圆桌", "建房失败", fields.ContainsKey("Reason") ? fields["Reason"] : "未给原因");
                    }

                    break;

                case RTType.MemberEvent:
                    ApplyMemberEvent(fields);
                    break;

                case RTType.RoomState:
                    ApplyRoomState(fields);
                    break;

                case RTType.RoundFinished:
                    _state.RoundFinished = true;
                    ActionLog.Step("圆桌", "本轮结束", "所有人无票");
                    Action<RTState> changed = StateChanged;
                    if (changed != null)
                    {
                        changed(_state);
                    }

                    Action finished = RoundFinished;
                    if (finished != null)
                    {
                        finished();
                    }

                    return;

                case RTType.TicketGrant:
                    int ticket;
                    if (int.TryParse(Get(fields, "Ticket"), NumberStyles.Integer, CultureInfo.InvariantCulture, out ticket))
                    {
                        _lastGranted = ticket;
                        if (ticket > 0)
                        {
                            _state.TicketCount = ticket;
                            ActionLog.Step("圆桌", "分到票", "票面=" + ticket.ToString(CultureInfo.InvariantCulture) +
                                " 剩余=" + Get(fields, "Remaining"));
                        }
                        else
                        {
                            ActionLog.Step("圆桌", "无票", "票池已空");
                        }

                        Action<int> grantedHandler = TicketGranted;
                        if (grantedHandler != null)
                        {
                            grantedHandler(ticket);
                        }
                    }

                    return;

                case RTType.ServerClose:
                    ActionLog.Fail("圆桌", "服务器关闭连接", data ?? "");
                    _running = false;
                    Dispose();
                    return;
            }

            Action<RTState> notifier = StateChanged;
            if (notifier != null)
            {
                notifier(_state);
            }
        }

        private void ApplyMemberEvent(Dictionary<string, string> fields)
        {
            string action = Get(fields, "Action");
            string name = Get(fields, "Name");
            if (string.Equals(action, "join", StringComparison.OrdinalIgnoreCase))
            {
                _state.Members[name] = Get(fields, "State");
                ActionLog.Step("圆桌", "成员加入", name);
            }
            else if (string.Equals(action, "leave", StringComparison.OrdinalIgnoreCase))
            {
                _state.Members.Remove(name);
                ActionLog.Step("圆桌", "成员离开", name);
            }
            else if (string.Equals(action, "leader", StringComparison.OrdinalIgnoreCase))
            {
                _state.Leader = name;
                ActionLog.Step("圆桌", "队长变更", name);
            }
        }

        private void ApplyRoomState(Dictionary<string, string> fields)
        {
            string leader = Get(fields, "Leader");
            if (!string.IsNullOrEmpty(leader))
            {
                _state.Leader = leader;
            }

            string ticket = Get(fields, "Ticket");
            int parsed;
            if (int.TryParse(ticket, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
            {
                _state.TicketCount = parsed;
            }

            string mode = Get(fields, "Mode");
            if (int.TryParse(mode, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
            {
                _state.Mode = parsed;
            }

            string members = Get(fields, "Members");
            if (!string.IsNullOrEmpty(members))
            {
                _state.Members.Clear();
                foreach (string pair in members.Split('|'))
                {
                    int sep = pair.IndexOf('=');
                    if (sep <= 0)
                    {
                        continue;
                    }

                    _state.Members[pair.Substring(0, sep)] = pair.Substring(sep + 1);
                }
            }
        }

        private static string Get(Dictionary<string, string> fields, string key)
        {
            string value;
            return fields.TryGetValue(key, out value) ? value : "";
        }

        private static string BuildFlatJson(Dictionary<string, string> fields)
        {
            StringBuilder builder = new StringBuilder(fields.Count * 24 + 2);
            builder.Append('{');
            bool first = true;
            foreach (KeyValuePair<string, string> pair in fields)
            {
                if (!first)
                {
                    builder.Append(',');
                }

                first = false;
                builder.Append(RTFrame.QuoteJson(pair.Key)).Append(':').Append(RTFrame.QuoteJson(pair.Value));
            }

            builder.Append('}');
            return builder.ToString();
        }
    }
}
