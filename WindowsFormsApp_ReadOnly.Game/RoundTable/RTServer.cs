using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 圆桌中继服务（Pilot 自己当服务器）。
    /// </summary>
    /// <remarks>
    /// 样本的队长身份、成员表、本轮结束全部来自服务器广播（<c>TcpServerClient.cs:1110</c>、
    /// <c>v3281</c>），本地内存读不到。原版把服务器地址硬编码在样本里；这里用同一套线协议
    /// （<see cref="RTFrame"/>）实现一个能自己跑的中继：
    /// 谁先建房谁是队长，队长掉线顺位接管，队长发 104 就是「本轮所有人无票」。
    /// 协议字段与 <see cref="RTClient"/> 的解析严格对齐（<c>CreateRoomResult</c> 读 Ok/Room/Reason，
    /// <c>MemberEvent</c> 读 Action/Name/State，<c>RoomState</c> 读 Leader/Mode/Ticket/Members）。
    /// </remarks>
    internal sealed class RTServer : IDisposable
    {
        /// <summary>单房间最大成员数，防止误配置把服务打死。</summary>
        private const int MaxMemberCount = 16;

        private readonly object _gate = new object();
        private readonly Dictionary<string, RTRoom> _rooms = new Dictionary<string, RTRoom>(StringComparer.Ordinal);
        private readonly List<Session> _sessions = new List<Session>();

        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;

        /// <summary>实际监听端口（传 0 时由系统分配，用于回环自测）。</summary>
        internal int Port { get; private set; }

        /// <summary>是否在监听。</summary>
        internal bool IsRunning
        {
            get { return _running; }
        }

        /// <summary>启动监听。port 传 0 表示随机端口。</summary>
        internal bool Start(int port, out string error)
        {
            error = "";
            if (_running)
            {
                return true;
            }

            try
            {
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            }
            catch (Exception ex)
            {
                error = "圆桌中继启动失败：" + ex.Message;
                _listener = null;
                return false;
            }

            _running = true;
            _acceptThread = new Thread(AcceptLoop)
            {
                IsBackground = true,
                Name = "圆桌中继"
            };
            _acceptThread.Start();
            ActionLog.Step("圆桌", "中继已启动", "端口=" + Port.ToString(CultureInfo.InvariantCulture));
            return true;
        }

        /// <summary>停止监听并断开所有连接。</summary>
        public void Dispose()
        {
            if (!_running)
            {
                return;
            }

            _running = false;
            try
            {
                if (_listener != null)
                {
                    _listener.Stop();
                }
            }
            catch
            {
            }

            List<Session> snapshot;
            lock (_gate)
            {
                snapshot = new List<Session>(_sessions);
                _sessions.Clear();
                _rooms.Clear();
            }

            foreach (Session session in snapshot)
            {
                session.Close();
            }

            _listener = null;
            ActionLog.Step("圆桌", "中继已停止", "");
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                TcpClient client;
                try
                {
                    client = _listener.AcceptTcpClient();
                }
                catch
                {
                    break;
                }

                Session session = new Session(this, client);
                lock (_gate)
                {
                    _sessions.Add(session);
                }

                Thread thread = new Thread(session.Run)
                {
                    IsBackground = true,
                    Name = "圆桌中继连接"
                };
                thread.Start();
            }
        }

        // ── 协议处理 ────────────────────────────────────────────────

        private void OnFrame(Session session, RTType type, string data)
        {
            Dictionary<string, string> fields = RTFrame.ParseFields(data);
            switch (type)
            {
                case RTType.Hello:
                    session.AppName = Get(fields, "App");
                    break;

                case RTType.CreateRoom:
                    HandleCreateRoom(session, fields);
                    break;

                case RTType.LeaveRoom:
                    HandleLeaveRoom(session);
                    break;

                case RTType.SetMemberCount:
                case RTType.SetLeaderPicks:
                case RTType.SetMode:
                case RTType.SetTicketFilter:
                    HandleRoomSetting(session, type, fields, data);
                    break;

                case RTType.RoundFinished:
                    HandleRoundFinished(session);
                    break;

                case RTType.TicketPool:
                    HandleTicketPool(session, fields);
                    break;

                case RTType.TicketRequest:
                    HandleTicketRequest(session);
                    break;

                case RTType.Heartbeat:
                    session.Send(RTType.Heartbeat, null);
                    break;

                case RTType.RoomState:
                    lock (_gate)
                    {
                        RTRoom room = session.Room;
                        if (room != null)
                        {
                            session.Send(RTType.RoomState, BuildRoomState(room));
                        }
                    }

                    break;
            }
        }

        private void HandleCreateRoom(Session session, Dictionary<string, string> fields)
        {
            string roomName = Get(fields, "Room");
            string pass = Get(fields, "Pass");
            int mode;
            int.TryParse(Get(fields, "Mode"), NumberStyles.Integer, CultureInfo.InvariantCulture, out mode);
            if (string.IsNullOrEmpty(roomName))
            {
                roomName = "默认";
            }

            RTRoom room;
            lock (_gate)
            {
                if (session.Room != null)
                {
                    session.Send(RTType.CreateRoomResult, Result(false, roomName, "该连接已在房间里"));
                    return;
                }

                if (!_rooms.TryGetValue(roomName, out room))
                {
                    room = new RTRoom
                    {
                        Name = roomName,
                        Pass = pass,
                        Mode = mode
                    };
                    _rooms[roomName] = room;
                }
                else if (!string.Equals(room.Pass, pass, StringComparison.Ordinal))
                {
                    session.Send(RTType.CreateRoomResult, Result(false, roomName, "房间密码不匹配"));
                    return;
                }

                if (room.Members.Count >= MaxMemberCount)
                {
                    session.Send(RTType.CreateRoomResult, Result(false, roomName, "房间已满"));
                    return;
                }

                session.Room = room;
                session.Name = BuildMemberName(session);
                room.Members.Add(session);
                if (room.Leader == null)
                {
                    room.Leader = session;
                }
            }

            session.Send(RTType.CreateRoomResult, Result(true, roomName, null));
            BroadcastRoomState(room);
            BroadcastMemberEvent(room, "join", session);
            ActionLog.Step("圆桌中继", "成员加入", roomName + " ← " + session.Name +
                " 成员=" + room.Members.Count.ToString(CultureInfo.InvariantCulture) +
                " 队长=" + (room.Leader != null ? room.Leader.Name : "-"));
        }

        private void HandleLeaveRoom(Session session)
        {
            RTRoom room;
            bool becameEmpty = false;
            bool leaderChanged = false;
            string leaderName = "";
            lock (_gate)
            {
                room = session.Room;
                if (room == null)
                {
                    return;
                }

                room.Members.Remove(session);
                session.Room = null;
                if (room.Leader == session)
                {
                    room.Leader = room.Members.Count > 0 ? room.Members[0] : null;
                    leaderChanged = room.Leader != null;
                }

                leaderName = room.Leader != null ? room.Leader.Name : "";

                if (room.Members.Count == 0)
                {
                    _rooms.Remove(room.Name);
                    becameEmpty = true;
                }
            }

            if (becameEmpty)
            {
                ActionLog.Step("圆桌中继", "房间释放", room.Name);
                return;
            }

            BroadcastMemberEvent(room, "leave", session);
            if (leaderChanged)
            {
                BroadcastLeaderEvent(room);
            }

            BroadcastRoomState(room);
            ActionLog.Step("圆桌", "成员离开", session.Name + " 队长=" + (leaderName.Length > 0 ? leaderName : "-"));
        }

        private void HandleRoomSetting(Session session, RTType type, Dictionary<string, string> fields, string rawData)
        {
            RTRoom room;
            lock (_gate)
            {
                room = session.Room;
                if (room == null)
                {
                    return;
                }

                switch (type)
                {
                    case RTType.SetMemberCount:
                        int count;
                        if (int.TryParse(Get(fields, "Count"), NumberStyles.Integer, CultureInfo.InvariantCulture, out count) && count > 0)
                        {
                            room.ExpectMemberCount = count;
                        }

                        break;

                    case RTType.SetLeaderPicks:
                        room.LeaderPicks = string.Equals(Get(fields, "LeaderPicks"), "true", StringComparison.OrdinalIgnoreCase);
                        break;

                    case RTType.SetMode:
                        if (room.Leader != session)
                        {
                            return;
                        }

                        int mode;
                        if (int.TryParse(Get(fields, "Mode"), NumberStyles.Integer, CultureInfo.InvariantCulture, out mode))
                        {
                            room.Mode = mode;
                        }

                        break;

                    case RTType.SetTicketFilter:
                        // 司南阈值只在队长侧有意义，存原文回放给新加入的成员即可。
                        room.TicketFilter = rawData ?? "";
                        break;
                }
            }

            BroadcastRoomState(room);
        }

        /// <summary>队长上报本轮可用票池，票数按「每张票的怪物数」或「1」记均可，按上报顺序发。</summary>
        private void HandleTicketPool(Session session, Dictionary<string, string> fields)
        {
            RTRoom room;
            int total = 0;
            lock (_gate)
            {
                room = session.Room;
                if (room == null || room.Leader != session)
                {
                    return;
                }

                room.TicketPool.Clear();
                room.Granted.Clear();
                string counts = Get(fields, "Counts");
                if (!string.IsNullOrEmpty(counts))
                {
                    string[] parts = counts.Split(new[] { ',', '|' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string part in parts)
                    {
                        int value;
                        if (int.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value > 0)
                        {
                            room.TicketPool.Add(value);
                        }
                    }
                }

                total = room.TicketPool.Count;
            }

            ActionLog.Step("圆桌中继", "票池已更新", room.Name + " 票数=" + total.ToString(CultureInfo.InvariantCulture));
            BroadcastRoomState(room);
        }

        /// <summary>成员要票：有票就按顺序发一张，没票就广播「本轮结束」。</summary>
        private void HandleTicketRequest(Session session)
        {
            RTRoom room;
            int granted;
            int remaining;
            lock (_gate)
            {
                room = session.Room;
                if (room == null)
                {
                    return;
                }

                if (room.TicketPool.Count <= 0)
                {
                    granted = 0;
                    remaining = 0;
                }
                else
                {
                    granted = room.TicketPool[0];
                    room.TicketPool.RemoveAt(0);
                    remaining = room.TicketPool.Count;
                    int previous;
                    room.Granted.TryGetValue(session.Name, out previous);
                    room.Granted[session.Name] = previous + granted;
                }
            }

            string data = "{"
                + RTFrame.QuoteJson("Ticket") + ":" + RTFrame.QuoteJson(granted.ToString(CultureInfo.InvariantCulture)) + ","
                + RTFrame.QuoteJson("Remaining") + ":" + RTFrame.QuoteJson(remaining.ToString(CultureInfo.InvariantCulture))
                + "}";
            session.Send(RTType.TicketGrant, data);

            if (granted > 0)
            {
                ActionLog.Step("圆桌中继", "发票", session.Name + " 分到=" + granted.ToString(CultureInfo.InvariantCulture) +
                    " 剩余=" + remaining.ToString(CultureInfo.InvariantCulture));
                BroadcastRoomState(room);
                return;
            }

            ActionLog.Step("圆桌中继", "票池已空", "广播本轮结束");
            BroadcastToRoom(room, RTType.RoundFinished, null, null);
        }

        private void HandleRoundFinished(Session session)
        {
            RTRoom room;
            lock (_gate)
            {
                room = session.Room;
                if (room == null || room.Leader != session)
                {
                    return;
                }

                room.RoundFinished = true;
            }

            ActionLog.Step("圆桌", "本轮结束下发", room.Name);
            BroadcastToRoom(room, RTType.RoundFinished, null, null);
            lock (_gate)
            {
                room.RoundFinished = false;
            }
        }

        // ── 广播工具 ────────────────────────────────────────────────

        private void BroadcastRoomState(RTRoom room)
        {
            string state = BuildRoomState(room);
            BroadcastToRoom(room, RTType.RoomState, state, null);
        }

        private void BroadcastMemberEvent(RTRoom room, string action, Session subject)
        {
            string data = "{"
                + RTFrame.QuoteJson("Action") + ":" + RTFrame.QuoteJson(action) + ","
                + RTFrame.QuoteJson("Name") + ":" + RTFrame.QuoteJson(subject.Name) + ","
                + RTFrame.QuoteJson("State") + ":" + RTFrame.QuoteJson(subject.Room == null ? "left" : "online")
                + "}";
            BroadcastToRoom(room, RTType.MemberEvent, data, null);

            if (string.Equals(action, "join", StringComparison.Ordinal))
            {
                BroadcastLeaderEvent(room);
            }
        }

        /// <summary>把当前队长广播给全房；成员离开导致队长顺位接管时也要发。</summary>
        private void BroadcastLeaderEvent(RTRoom room)
        {
            Session leader;
            lock (_gate)
            {
                leader = room.Leader;
            }

            if (leader == null)
            {
                return;
            }

            string data = "{"
                + RTFrame.QuoteJson("Action") + ":" + RTFrame.QuoteJson("leader") + ","
                + RTFrame.QuoteJson("Name") + ":" + RTFrame.QuoteJson(leader.Name)
                + "}";
            BroadcastToRoom(room, RTType.MemberEvent, data, null);
        }

        private void BroadcastToRoom(RTRoom room, RTType type, string data, Session except)
        {
            List<Session> members;
            lock (_gate)
            {
                members = new List<Session>(room.Members);
            }

            foreach (Session member in members)
            {
                if (except != null && ReferenceEquals(member, except))
                {
                    continue;
                }

                member.Send(type, data);
            }
        }

        private string BuildRoomState(RTRoom room)
        {
            StringBuilder builder = new StringBuilder(128);
            builder.Append('{');
            builder.Append(RTFrame.QuoteJson("Leader")).Append(':')
                .Append(RTFrame.QuoteJson(room.Leader != null ? room.Leader.Name : ""));
            builder.Append(',').Append(RTFrame.QuoteJson("Mode")).Append(':')
                .Append(RTFrame.QuoteJson(room.Mode.ToString(CultureInfo.InvariantCulture)));
            builder.Append(',').Append(RTFrame.QuoteJson("Expect")).Append(':')
                .Append(RTFrame.QuoteJson(room.ExpectMemberCount.ToString(CultureInfo.InvariantCulture)));
            builder.Append(',').Append(RTFrame.QuoteJson("LeaderPicks")).Append(':')
                .Append(RTFrame.QuoteJson(room.LeaderPicks ? "true" : "false"));
            builder.Append(',').Append(RTFrame.QuoteJson("Members")).Append(':')
                .Append(RTFrame.QuoteJson(BuildMemberList(room)));
            builder.Append(',').Append(RTFrame.QuoteJson("Pool")).Append(':')
                .Append(RTFrame.QuoteJson(room.TicketPool.Count.ToString(CultureInfo.InvariantCulture)));
            builder.Append(',').Append(RTFrame.QuoteJson("Tickets")).Append(':')
                .Append(RTFrame.QuoteJson(BuildGrantedList(room)));
            builder.Append('}');
            return builder.ToString();
        }

        private static string BuildGrantedList(RTRoom room)
        {
            StringBuilder builder = new StringBuilder(room.Granted.Count * 24);
            bool first = true;
            foreach (KeyValuePair<string, int> pair in room.Granted)
            {
                if (!first)
                {
                    builder.Append('|');
                }

                first = false;
                builder.Append(pair.Key).Append('=').Append(pair.Value.ToString(CultureInfo.InvariantCulture));
            }

            return builder.ToString();
        }

        private static string BuildMemberList(RTRoom room)
        {
            StringBuilder builder = new StringBuilder(room.Members.Count * 24);
            for (int i = 0; i < room.Members.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append('|');
                }

                builder.Append(room.Members[i].Name).Append('=').Append("online");
            }

            return builder.ToString();
        }

        private string BuildMemberName(Session session)
        {
            IPEndPoint remote = session.RemoteEndPoint;
            if (remote == null)
            {
                return "成员" + (_sessions.Count).ToString(CultureInfo.InvariantCulture);
            }

            string address = remote.Address.ToString();
            int dot = address.LastIndexOf('.');
            string tail = dot >= 0 && dot < address.Length - 1 ? address.Substring(dot + 1) : address;
            return tail + ":" + remote.Port.ToString(CultureInfo.InvariantCulture);
        }

        private static string Result(bool ok, string room, string reason)
        {
            StringBuilder builder = new StringBuilder(96);
            builder.Append('{');
            builder.Append(RTFrame.QuoteJson("Ok")).Append(':').Append(RTFrame.QuoteJson(ok ? "true" : "false"));
            builder.Append(',').Append(RTFrame.QuoteJson("Room")).Append(':').Append(RTFrame.QuoteJson(room ?? ""));
            if (!string.IsNullOrEmpty(reason))
            {
                builder.Append(',').Append(RTFrame.QuoteJson("Reason")).Append(':').Append(RTFrame.QuoteJson(reason));
            }

            builder.Append('}');
            return builder.ToString();
        }

        private static string Get(Dictionary<string, string> fields, string key)
        {
            string value;
            return fields.TryGetValue(key, out value) ? value : "";
        }

        // ── 内部类型 ────────────────────────────────────────────────

        private sealed class RTRoom
        {
            internal string Name = "";
            internal string Pass = "";
            internal int Mode;
            internal int ExpectMemberCount = 1;
            internal bool LeaderPicks = true;
            internal bool RoundFinished;
            internal string TicketFilter = "";
            internal readonly List<int> TicketPool = new List<int>();
            internal readonly Dictionary<string, int> Granted = new Dictionary<string, int>(StringComparer.Ordinal);
            internal readonly List<Session> Members = new List<Session>();
            internal Session Leader;
        }

        private sealed class Session
        {
            private readonly RTServer _server;
            private readonly TcpClient _client;
            private readonly NetworkStream _stream;
            private readonly object _sendLock = new object();

            internal Session(RTServer server, TcpClient client)
            {
                _server = server;
                _client = client;
                _client.NoDelay = true;
                _stream = client.GetStream();
            }

            internal string Name = "";
            internal string AppName = "";
            internal RTRoom Room;

            internal IPEndPoint RemoteEndPoint
            {
                get
                {
                    try
                    {
                        return _client.Client.RemoteEndPoint as IPEndPoint;
                    }
                    catch
                    {
                        return null;
                    }
                }
            }

            internal void Run()
            {
                try
                {
                    while (_server._running)
                    {
                        RTType type;
                        string data;
                        byte[] body = RTFrame.ReadFrame(_stream, out type, out data);
                        if (body == null)
                        {
                            break;
                        }

                        _server.OnFrame(this, type, data);
                    }
                }
                catch (Exception ex)
                {
                    if (_server._running)
                    {
                        ActionLog.Fail("圆桌中继", "连接异常", ex.Message);
                    }
                }
                finally
                {
                    _server.HandleLeaveRoom(this);
                    Close();
                }
            }

            internal void Send(RTType type, string data)
            {
                try
                {
                    lock (_sendLock)
                    {
                        RTFrame.WriteFrame(_stream, type, data);
                    }
                }
                catch
                {
                    Close();
                }
            }

            internal void Close()
            {
                lock (_server._gate)
                {
                    _server._sessions.Remove(this);
                }

                try
                {
                    _client.Close();
                }
                catch
                {
                }
            }
        }
    }
}
