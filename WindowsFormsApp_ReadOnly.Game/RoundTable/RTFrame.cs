using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace WindowsFormsApp_ReadOnly.Game.RoundTable
{
    /// <summary>
    /// 圆桌协议的消息类型（对齐样本 v332 枚举的数值口径）。
    /// 只保留 Pilot 侧实际会用到的部分，其余数值留给服务端扩展。
    /// </summary>
    internal enum RTType
    {
        /// <summary>客户端登记（出站）。</summary>
        Hello = 0,
        /// <summary>创建房间结果（入站）。</summary>
        CreateRoomResult = 11,
        /// <summary>创建房间（出站）。</summary>
        CreateRoom = 12,
        /// <summary>成员进出 / 队长变更（入站）。</summary>
        MemberEvent = 13,
        /// <summary>退出房间（出站）。</summary>
        LeaveRoom = 14,
        /// <summary>设置期望人数（出站）。</summary>
        SetMemberCount = 20,
        /// <summary>设置队长统一选票（出站）。</summary>
        SetLeaderPicks = 21,
        /// <summary>设置圆桌模式（出站）。</summary>
        SetMode = 22,
        /// <summary>上报司南筛选阈值（出站）。</summary>
        SetTicketFilter = 23,
        /// <summary>心跳（出站）。</summary>
        Heartbeat = 30,
        /// <summary>房间状态同步（入站，100-105 共用解析）。</summary>
        RoomState = 100,
        /// <summary>本轮结束：所有人无票（入站）。</summary>
        RoundFinished = 104,
        /// <summary>服务器主动断开（入站，数值未确证）。</summary>
        ServerClose = 255,

        // 以下是 Pilot 扩展（样本把票池分配放在服务端实现里，客户端只发「要票」，
        // 还原产物里没有分配语义，所以这里自定义三个 200 段的消息，避开样本占用的数值）。

        /// <summary>队长上报本轮可用票池（出站，Pilot 扩展）。</summary>
        TicketPool = 200,
        /// <summary>成员请求取一张票（出站，Pilot 扩展）。</summary>
        TicketRequest = 201,
        /// <summary>服务器下发一张票（入站，Pilot 扩展）。</summary>
        TicketGrant = 202
    }

    /// <summary>
    /// 圆桌协议信封：{"Type":N,"Data":"&lt;内层 JSON 字符串&gt;"}。
    /// 样本的 Data 不是嵌套对象而是字符串，所以这里保持同样的口径，服务端才能互通。
    /// 本类型不依赖任何 Pilot 其它类型，方便单独编译做回环自测。
    /// </summary>
    internal static class RTFrame
    {
        /// <summary>单帧正文上限，和样本一致（1MB）。</summary>
        internal const int MaxPayloadBytes = 1048576;

        /// <summary>把一条消息编成可以上网的字节（含 4 字节小端长度头）。</summary>
        /// <param name="type">消息类型。</param>
        /// <param name="data">内层 JSON 字符串，可为 null。</param>
        internal static byte[] Encode(RTType type, string data)
        {
            string json = BuildEnvelope(type, data);
            byte[] body = Encoding.UTF8.GetBytes(json);
            if (body.Length <= 0 || body.Length > MaxPayloadBytes)
            {
                throw new InvalidOperationException("圆桌帧超长：" + body.Length);
            }

            byte[] frame = new byte[4 + body.Length];
            Buffer.BlockCopy(BitConverter.GetBytes(body.Length), 0, frame, 0, 4);
            Buffer.BlockCopy(body, 0, frame, 4, body.Length);
            return frame;
        }

        /// <summary>拼信封文本，Data 用 JSON 字符串转义。</summary>
        internal static string BuildEnvelope(RTType type, string data)
        {
            int code = (int)type;
            if (string.IsNullOrEmpty(data))
            {
                return "{\"Type\":" + code.ToString(CultureInfo.InvariantCulture) + "}";
            }

            return "{\"Type\":" + code.ToString(CultureInfo.InvariantCulture) +
                   ",\"Data\":" + QuoteJson(data) + "}";
        }

        /// <summary>解析信封文本，成功返回 true；Data 缺省时 data 为空串。</summary>
        internal static bool TryParse(string json, out RTType type, out string data)
        {
            type = RTType.Hello;
            data = "";
            if (string.IsNullOrEmpty(json))
            {
                return false;
            }

            string typeText;
            if (!TryReadTopLevel(json, "Type", out typeText))
            {
                return false;
            }

            int code;
            if (!int.TryParse(typeText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out code))
            {
                return false;
            }

            type = (RTType)code;

            string dataText;
            if (!TryReadTopLevel(json, "Data", out dataText))
            {
                return true;
            }

            dataText = dataText.Trim();
            if (dataText.Length >= 2 && dataText[0] == '"' && dataText[dataText.Length - 1] == '"')
            {
                data = UnquoteJson(dataText);
                return true;
            }

            data = dataText;
            return true;
        }

        /// <summary>
        /// 从连接上读一帧。返回 null 表示对端关闭或帧非法（调用方据此断开）。
        /// </summary>
        internal static byte[] ReadFrame(Stream stream, out RTType type, out string data)
        {
            type = RTType.Hello;
            data = "";
            byte[] header = ReadExactly(stream, 4);
            if (header == null)
            {
                return null;
            }

            int length = BitConverter.ToInt32(header, 0);
            if (length <= 0 || length > MaxPayloadBytes)
            {
                return null;
            }

            byte[] body = ReadExactly(stream, length);
            if (body == null)
            {
                return null;
            }

            string json = Encoding.UTF8.GetString(body);
            if (!TryParse(json, out type, out data))
            {
                return null;
            }

            return body;
        }

        /// <summary>写一帧并 flush。</summary>
        internal static void WriteFrame(Stream stream, RTType type, string data)
        {
            byte[] frame = Encode(type, data);
            stream.Write(frame, 0, frame.Length);
            stream.Flush();
        }

        /// <summary>读满 count 字节；对端提前关闭返回 null。</summary>
        private static byte[] ReadExactly(Stream stream, int count)
        {
            byte[] buffer = new byte[count];
            int offset = 0;
            while (offset < count)
            {
                int read = stream.Read(buffer, offset, count - offset);
                if (read <= 0)
                {
                    return null;
                }

                offset += read;
            }

            return buffer;
        }

        /// <summary>顶层扁平 JSON 里取一个字段的原文（样本那套也不是标准嵌套 JSON）。</summary>
        private static bool TryReadTopLevel(string json, string key, out string value)
        {
            value = null;
            string needle = "\"" + key + "\"";
            int index = json.IndexOf(needle, StringComparison.Ordinal);
            if (index < 0)
            {
                return false;
            }

            int colon = json.IndexOf(':', index + needle.Length);
            if (colon < 0)
            {
                return false;
            }

            int start = colon + 1;
            while (start < json.Length && char.IsWhiteSpace(json[start]))
            {
                start++;
            }

            if (start >= json.Length)
            {
                return false;
            }

            if (json[start] == '"')
            {
                int end = FindStringEnd(json, start);
                if (end < 0)
                {
                    return false;
                }

                value = json.Substring(start, end - start + 1);
                return true;
            }

            if (json[start] == '{' || json[start] == '[')
            {
                int end = FindBlockEnd(json, start);
                if (end < 0)
                {
                    return false;
                }

                value = json.Substring(start, end - start + 1);
                return true;
            }

            int stop = start;
            while (stop < json.Length && json[stop] != ',' && json[stop] != '}')
            {
                stop++;
            }

            value = json.Substring(start, stop - start);
            return value.Length > 0;
        }

        /// <summary>找到字符串字面量的收尾引号。</summary>
        private static int FindStringEnd(string json, int start)
        {
            for (int i = start + 1; i < json.Length; i++)
            {
                if (json[i] == '\\')
                {
                    i++;
                    continue;
                }

                if (json[i] == '"')
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>找到对象/数组的收尾符号，跳过字符串里的括号。</summary>
        private static int FindBlockEnd(string json, int start)
        {
            int depth = 0;
            for (int i = start; i < json.Length; i++)
            {
                char c = json[i];
                if (c == '"')
                {
                    int end = FindStringEnd(json, i);
                    if (end < 0)
                    {
                        return -1;
                    }

                    i = end;
                    continue;
                }

                if (c == '{' || c == '[')
                {
                    depth++;
                    continue;
                }

                if (c == '}' || c == ']')
                {
                    depth--;
                    if (depth == 0)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        /// <summary>按 JSON 规则转义成带引号的字符串。</summary>
        internal static string QuoteJson(string text)
        {
            StringBuilder builder = new StringBuilder(text.Length + 8);
            builder.Append('"');
            foreach (char c in text)
            {
                switch (c)
                {
                    case '"': builder.Append("\\\""); break;
                    case '\\': builder.Append("\\\\"); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\t': builder.Append("\\t"); break;
                    default:
                        if (c < ' ')
                        {
                            builder.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            builder.Append(c);
                        }

                        break;
                }
            }

            builder.Append('"');
            return builder.ToString();
        }

        /// <summary>反转义带引号的 JSON 字符串（输入含两端引号）。</summary>
        internal static string UnquoteJson(string quoted)
        {
            if (quoted == null || quoted.Length < 2)
            {
                return "";
            }

            StringBuilder builder = new StringBuilder(quoted.Length);
            for (int i = 1; i < quoted.Length - 1; i++)
            {
                char c = quoted[i];
                if (c != '\\' || i + 1 >= quoted.Length - 1)
                {
                    builder.Append(c);
                    continue;
                }

                char next = quoted[++i];
                switch (next)
                {
                    case '"': builder.Append('"'); break;
                    case '\\': builder.Append('\\'); break;
                    case '/': builder.Append('/'); break;
                    case 'b': builder.Append('\b'); break;
                    case 'f': builder.Append('\f'); break;
                    case 'n': builder.Append('\n'); break;
                    case 'r': builder.Append('\r'); break;
                    case 't': builder.Append('\t'); break;
                    case 'u':
                        if (i + 4 < quoted.Length - 1)
                        {
                            int code;
                            if (int.TryParse(quoted.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                            {
                                builder.Append((char)code);
                                i += 4;
                                break;
                            }
                        }

                        builder.Append('u');
                        break;
                    default:
                        builder.Append(next);
                        break;
                }
            }

            return builder.ToString();
        }

        /// <summary>把内层字段平铺成 key/value（够用即可，不做嵌套）。</summary>
        internal static Dictionary<string, string> ParseFields(string data)
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(data))
            {
                return result;
            }

            int index = 0;
            while (index < data.Length)
            {
                int keyStart = data.IndexOf('"', index);
                if (keyStart < 0)
                {
                    break;
                }

                int keyEnd = FindStringEnd(data, keyStart);
                if (keyEnd < 0)
                {
                    break;
                }

                string key = UnquoteJson(data.Substring(keyStart, keyEnd - keyStart + 1));
                int colon = data.IndexOf(':', keyEnd);
                if (colon < 0)
                {
                    break;
                }

                int valueStart = colon + 1;
                while (valueStart < data.Length && char.IsWhiteSpace(data[valueStart]))
                {
                    valueStart++;
                }

                string value;
                int next;
                if (valueStart < data.Length && data[valueStart] == '"')
                {
                    int valueEnd = FindStringEnd(data, valueStart);
                    if (valueEnd < 0)
                    {
                        break;
                    }

                    value = UnquoteJson(data.Substring(valueStart, valueEnd - valueStart + 1));
                    next = valueEnd + 1;
                }
                else if (valueStart < data.Length && (data[valueStart] == '{' || data[valueStart] == '['))
                {
                    int valueEnd = FindBlockEnd(data, valueStart);
                    if (valueEnd < 0)
                    {
                        break;
                    }

                    value = data.Substring(valueStart, valueEnd - valueStart + 1);
                    next = valueEnd + 1;
                }
                else
                {
                    int stop = valueStart;
                    while (stop < data.Length && data[stop] != ',' && data[stop] != '}')
                    {
                        stop++;
                    }

                    value = data.Substring(valueStart, stop - valueStart).Trim();
                    next = stop;
                }

                if (!string.IsNullOrEmpty(key) && !result.ContainsKey(key))
                {
                    result.Add(key, value);
                }

                index = next;
            }

            return result;
        }
    }
}
