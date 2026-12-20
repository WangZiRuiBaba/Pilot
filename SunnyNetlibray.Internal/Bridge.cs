using System;
using System.Collections.Generic;

namespace SunnyNetlibray.Internal;

/// <summary>
/// Bridge。
/// </summary>
internal class Bridge
{
	/// <summary>
	/// 空闲。
	/// </summary>
	private static bool Free(IntPtr Ptr)
	{
		return api.Sunny_Free(Ptr);
	}

	/// <summary>
	/// 创建SunnyNet。
	/// </summary>
	public static long CreateSunnyNet()
	{
		return api.Sunny_CreateSunnyNet().ToInt64();
	}

	/// <summary>
	/// 释放按键SunnyNet。
	/// </summary>
	public static bool ReleaseSunnyNet(long SunnyContext)
	{
		return api.Sunny_ReleaseSunnyNet(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// SunnyNet开始。
	/// </summary>
	public static bool SunnyNetStart(long SunnyContext)
	{
		return api.Sunny_SunnyNetStart(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// SunnyNet设置端口。
	/// </summary>
	public static bool SunnyNetSetPort(long SunnyContext, int Port)
	{
		return api.Sunny_SunnyNetSetPort(new IntPtr(SunnyContext), new IntPtr(Port));
	}

	/// <summary>
	/// SunnyNet关闭。
	/// </summary>
	public static bool SunnyNetClose(long SunnyContext)
	{
		return api.Sunny_SunnyNetClose(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// 设置Request输出时间。
	/// </summary>
	public static void SetRequestOutTime(long SunnyContext, long times)
	{
		api.Sunny_SetRequestOutTime(new IntPtr(SunnyContext), new IntPtr(times));
	}

	/// <summary>
	/// SunnyNet设置Cert。
	/// </summary>
	public static bool SunnyNetSetCert(long SunnyContext, CertManager CertificateManagerId)
	{
		IntPtr certificateManagerId = IntPtr.Zero;
		if (CertificateManagerId != null)
		{
			certificateManagerId = new IntPtr(CertificateManagerId.Context());
		}
		return api.Sunny_SunnyNetSetCert(new IntPtr(SunnyContext), certificateManagerId);
	}

	/// <summary>
	/// SunnyNet安装Cert。
	/// </summary>
	public static string SunnyNetInstallCert(long SunnyContext)
	{
		IntPtr intPtr = api.Sunny_SunnyNetInstallCert(new IntPtr(SunnyContext));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// SunnyNet设置回调。
	/// </summary>
	public static bool SunnyNetSetCallback(long SunnyContext, IntPtr httpCallback, IntPtr tcpCallback, IntPtr wsCallback, IntPtr udpCallback, IntPtr ScriptlogCallback, IntPtr ScriptsaveCallback)
	{
		api.Sunny_SetScriptCall(new IntPtr(SunnyContext), ScriptlogCallback, ScriptsaveCallback);
		return api.Sunny_SunnyNetSetCallback(new IntPtr(SunnyContext), httpCallback, tcpCallback, wsCallback, udpCallback);
	}

	/// <summary>
	/// SunnyNetSocket5添加用户。
	/// </summary>
	public static bool SunnyNetSocket5AddUser(long SunnyContext, string User, string Pass)
	{
		IntPtr intPtr = Tool.StringToIntptr(User);
		IntPtr intPtr2 = Tool.StringToIntptr(Pass);
		bool result = api.Sunny_SunnyNetSocket5AddUser(new IntPtr(SunnyContext), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// SunnyNetVerify用户。
	/// </summary>
	public static bool SunnyNetVerifyUser(long SunnyContext, bool open)
	{
		return api.Sunny_SunnyNetVerifyUser(new IntPtr(SunnyContext), open);
	}

	/// <summary>
	/// SunnyNetSocket5Del用户。
	/// </summary>
	public static bool SunnyNetSocket5DelUser(long SunnyContext, string User)
	{
		IntPtr intPtr = Tool.StringToIntptr(User);
		bool result = api.Sunny_SunnyNetSocket5DelUser(new IntPtr(SunnyContext), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// SunnyNet获取Socket5用户。
	/// </summary>
	public static string SunnyNetGetSocket5User(long TheologyID)
	{
		IntPtr intPtr = api.Sunny_SunnyNetGetSocket5User(new IntPtr(TheologyID));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// SunnyNetMust传输。
	/// </summary>
	public static void SunnyNetMustTcp(long SunnyContext, bool open)
	{
		api.Sunny_SunnyNetMustTcp(new IntPtr(SunnyContext), open);
	}

	/// <summary>
	/// 设置RandomTLS。
	/// </summary>
	public static bool SetRandomTLS(long SunnyContext, bool open)
	{
		return api.Sunny_SetRandomTLS(new IntPtr(SunnyContext), open);
	}

	/// <summary>
	/// 禁用UDP。
	/// </summary>
	public static bool DisableUDP(long SunnyContext, bool Disable)
	{
		return api.Sunny_DisableUDP(new IntPtr(SunnyContext), Disable);
	}

	/// <summary>
	/// 禁用TCP。
	/// </summary>
	public static bool DisableTCP(long SunnyContext, bool Disable)
	{
		return api.Sunny_DisableTCP(new IntPtr(SunnyContext), Disable);
	}

	/// <summary>
	/// 设置Script页。
	/// </summary>
	public static string SetScriptPage(long SunnyContext, string PagePath)
	{
		IntPtr intPtr = Tool.StringToIntptr(PagePath);
		IntPtr intPtr2 = api.Sunny_SetScriptPage(new IntPtr(SunnyContext), intPtr);
		string text = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		Tool.PtrFree(intPtr);
		if (text == "no")
		{
			return "当前SDK是Mini版本不支持脚本编辑";
		}
		return text;
	}

	/// <summary>
	/// 设置Script代码。
	/// </summary>
	public static string SetScriptCode(long SunnyContext, string Code, string Encoding = "UTF-8")
	{
		IntPtr intPtr = Tool.StringToIntptr(Code, Encoding);
		IntPtr intPtr2 = api.Sunny_SetScriptCode(new IntPtr(SunnyContext), intPtr);
		string text = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		Tool.PtrFree(intPtr);
		if (text == "no")
		{
			return "当前SDK是Mini版本不支持脚本编辑";
		}
		return text;
	}

	/// <summary>
	/// 设置HTTPRequest最大更新Length。
	/// </summary>
	public static bool SetHTTPRequestMaxUpdateLength(long SunnyContext, long MaxLength)
	{
		return api.Sunny_SetHTTPRequestMaxUpdateLength(new IntPtr(SunnyContext), MaxLength);
	}

	/// <summary>
	/// CompileProxyRegexp。
	/// </summary>
	public static bool CompileProxyRegexp(long SunnyContext, string Regexp)
	{
		IntPtr intPtr = Tool.StringToIntptr(Regexp);
		bool result = api.Sunny_CompileProxyRegexp(new IntPtr(SunnyContext), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置Dns服务端。
	/// </summary>
	public static void SetDnsServer(string DnsServerName)
	{
		IntPtr intPtr = Tool.StringToIntptr(DnsServerName);
		api.Sunny_SetDnsServer(intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 设置Must传输Regexp。
	/// </summary>
	public static bool SetMustTcpRegexp(long SunnyContext, string Regexp, bool RulesAllow)
	{
		IntPtr intPtr = Tool.StringToIntptr(Regexp);
		bool result = api.Sunny_SetMustTcpRegexp(new IntPtr(SunnyContext), intPtr, RulesAllow);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// SunnyNet错误。
	/// </summary>
	public static string SunnyNetError(long SunnyContext)
	{
		IntPtr intPtr = api.Sunny_SunnyNetError(new IntPtr(SunnyContext));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置全局Proxy。
	/// </summary>
	public static bool SetGlobalProxy(long SunnyContext, string ProxyAddress, int outTime = 30000)
	{
		IntPtr intPtr = Tool.StringToIntptr(ProxyAddress);
		bool result = api.Sunny_SetGlobalProxy(new IntPtr(SunnyContext), intPtr, new IntPtr(outTime));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// ExportCert。
	/// </summary>
	public static string ExportCert(long SunnyContext)
	{
		IntPtr intPtr = api.Sunny_ExportCert(new IntPtr(SunnyContext));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置IeProxy。
	/// </summary>
	public static bool SetIeProxy(long SunnyContext)
	{
		return api.Sunny_SetIeProxy(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// 取消IEProxy。
	/// </summary>
	public static bool CancelIEProxy(long SunnyContext)
	{
		return api.Sunny_CancelIEProxy(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// 设置输出RouterIP。
	/// </summary>
	public static bool SetOutRouterIP(long SunnyContext, string IP)
	{
		IntPtr intPtr = Tool.StringToIntptr(IP);
		bool result = api.Sunny_SetOutRouterIP(new IntPtr(SunnyContext), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Request设置输出RouterIP。
	/// </summary>
	public static bool RequestSetOutRouterIP(long MessageId, string IP)
	{
		IntPtr intPtr = Tool.StringToIntptr(IP);
		bool result = api.Sunny_RequestSetOutRouterIP(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// HTTP设置输出RouterIP。
	/// </summary>
	public static bool HTTPSetOutRouterIP(long Context, string IP)
	{
		IntPtr intPtr = Tool.StringToIntptr(IP);
		bool result = api.Sunny_HTTPSetOutRouterIP(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置RequestCookie。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public static void SetRequestCookie(long MessageId, string key, string value)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = Tool.StringToIntptr(value);
		api.Sunny_SetRequestCookie(new IntPtr(MessageId), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 设置Request全部Cookie。
	/// </summary>
	public static void SetRequestAllCookie(long MessageId, string cookie)
	{
		IntPtr intPtr = Tool.StringToIntptr(cookie);
		api.Sunny_SetRequestAllCookie(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 获取RequestCookie。
	/// </summary>
	/// <param name="name">名称。</param>
	public static string GetRequestCookie(long MessageId, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = api.Sunny_GetRequestCookie(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		string result = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 获取RequestALLCookie。
	/// </summary>
	public static string GetRequestALLCookie(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetRequestALLCookie(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// DelResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void DelResponseHeader(long MessageId, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_DelResponseHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// DelRequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void DelRequestHeader(long MessageId, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_DelRequestHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// RawRequest数据到文件。
	/// </summary>
	public static void RawRequestDataToFile(long MessageId, string SavePath)
	{
		byte[] array = Tool.StrToBytes(SavePath);
		IntPtr intPtr = Tool.BytesToIntptr(array);
		api.Sunny_RawRequestDataToFile(new IntPtr(MessageId), intPtr, new IntPtr(array.Length));
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 是否RequestRawBody。
	/// </summary>
	public static bool IsRequestRawBody(long MessageId)
	{
		return api.Sunny_IsRequestRawBody(new IntPtr(MessageId));
	}

	/// <summary>
	/// 设置RequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void SetRequestHeader(long MessageId, string name, string val)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = Tool.StringToIntptr(val);
		api.Sunny_SetRequestHeader(new IntPtr(MessageId), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 设置ResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void SetResponseHeader(long MessageId, string name, string val)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = Tool.StringToIntptr(val);
		api.Sunny_SetResponseHeader(new IntPtr(MessageId), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 获取RequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static string GetRequestHeader(long MessageId, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = api.Sunny_GetRequestHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		string result = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 获取ResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	public static string GetResponseHeader(long MessageId, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = api.Sunny_GetResponseHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		string result = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 获取ResponseProto。
	/// </summary>
	public static string GetResponseProto(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetResponseProto(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置Response全部Header。
	/// </summary>
	/// <param name="value">要写入的值。</param>
	public static void SetResponseAllHeader(long MessageId, string value)
	{
		IntPtr intPtr = Tool.StringToIntptr(value);
		api.Sunny_SetResponseAllHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 获取Response全部Header。
	/// </summary>
	public static string GetResponseAllHeader(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetResponseAllHeader(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取Request全部Header。
	/// </summary>
	public static string GetRequestAllHeader(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetRequestAllHeader(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取RequestProto。
	/// </summary>
	public static string GetRequestProto(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetRequestProto(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置RequestProxy。
	/// </summary>
	public static bool SetRequestProxy(long MessageId, string ProxyUrl, int outTime)
	{
		IntPtr intPtr = Tool.StringToIntptr(ProxyUrl);
		bool result = api.Sunny_SetRequestProxy(new IntPtr(MessageId), intPtr, new IntPtr(outTime));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置RequestALLHeader。
	/// </summary>
	public static void SetRequestALLHeader(long MessageId, string Headers)
	{
		IntPtr intPtr = Tool.StringToIntptr(Headers);
		api.Sunny_SetRequestALLHeader(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// RandomRequestCipherSuites。
	/// </summary>
	public static bool RandomRequestCipherSuites(long MessageId)
	{
		return api.Sunny_RandomRequestCipherSuites(new IntPtr(MessageId));
	}

	/// <summary>
	/// 设置RequestHTTP2配置。
	/// </summary>
	public static bool SetRequestHTTP2Config(long MessageId, string config)
	{
		IntPtr intPtr = Tool.StringToIntptr(config);
		bool result = api.Sunny_SetRequestHTTP2Config(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 获取Response状态代码。
	/// </summary>
	public static int GetResponseStatusCode(long MessageId)
	{
		return (int)api.Sunny_GetResponseStatusCode(new IntPtr(MessageId));
	}

	/// <summary>
	/// 获取Request客户端地址。
	/// </summary>
	public static string GetRequestClientIp(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetRequestClientIp(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取Response状态。
	/// </summary>
	public static string GetResponseStatus(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetResponseStatus(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取Response服务端基址。
	/// </summary>
	public static string GetResponseServerAddress(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetResponseServerAddress(new IntPtr(MessageId));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置Response状态。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	public static void SetResponseStatus(long MessageId, int code)
	{
		api.Sunny_SetResponseStatus(new IntPtr(MessageId), new IntPtr(code));
	}

	/// <summary>
	/// 设置Request链接。
	/// </summary>
	public static bool SetRequestUrl(long MessageId, string URI)
	{
		IntPtr intPtr = Tool.StringToIntptr(URI);
		bool result = api.Sunny_SetRequestUrl(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 获取RequestBodyLen。
	/// </summary>
	public static int GetRequestBodyLen(long MessageId)
	{
		return (int)api.Sunny_GetRequestBodyLen(new IntPtr(MessageId)).ToInt64();
	}

	/// <summary>
	/// 获取ResponseBodyLen。
	/// </summary>
	public static int GetResponseBodyLen(long MessageId)
	{
		return (int)api.Sunny_GetResponseBodyLen(new IntPtr(MessageId)).ToInt64();
	}

	/// <summary>
	/// 设置Response数据。
	/// </summary>
	public static bool SetResponseData(long MessageId, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SetResponseData(new IntPtr(MessageId), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置Request数据。
	/// </summary>
	public static bool SetRequestData(long MessageId, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SetRequestData(new IntPtr(MessageId), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 获取RequestBody。
	/// </summary>
	public static byte[] GetRequestBody(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetRequestBody(new IntPtr(MessageId));
		byte[] result = Tool.PtrToBytes(intPtr, GetRequestBodyLen(MessageId));
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取ResponseBody。
	/// </summary>
	public static byte[] GetResponseBody(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetResponseBody(new IntPtr(MessageId));
		byte[] result = Tool.PtrToBytes(intPtr, GetResponseBodyLen(MessageId));
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 获取WebsocketBodyLen。
	/// </summary>
	public static int GetWebsocketBodyLen(long MessageId)
	{
		return (int)api.Sunny_GetWebsocketBodyLen(new IntPtr(MessageId)).ToInt64();
	}

	/// <summary>
	/// 获取WebsocketBody。
	/// </summary>
	public static byte[] GetWebsocketBody(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetWebsocketBody(new IntPtr(MessageId));
		byte[] result = Tool.PtrToBytes(intPtr, GetWebsocketBodyLen(MessageId));
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置WebsocketBody。
	/// </summary>
	public static bool SetWebsocketBody(long MessageId, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SetWebsocketBody(new IntPtr(MessageId), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 发送WebsocketBody。
	/// </summary>
	public static bool SendWebsocketBody(long TheologyID, long MessageType, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SendWebsocketBody(new IntPtr(TheologyID), new IntPtr(MessageType), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 发送Websocket客户端Body。
	/// </summary>
	public static bool SendWebsocketClientBody(long TheologyID, long MessageType, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SendWebsocketClientBody(new IntPtr(TheologyID), new IntPtr(MessageType), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 关闭Websocket。
	/// </summary>
	public static bool CloseWebsocket(long TheologyID)
	{
		return api.Sunny_CloseWebsocket(new IntPtr(TheologyID));
	}

	/// <summary>
	/// 设置传输Body。
	/// </summary>
	public static bool SetTcpBody(long MessageId, int MsgType, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_SetTcpBody(new IntPtr(MessageId), new IntPtr(MsgType), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置传输Agent。
	/// </summary>
	public static bool SetTcpAgent(long MessageId, string ProxyUrl, int outTime = 30000)
	{
		IntPtr intPtr = Tool.StringToIntptr(ProxyUrl);
		bool result = api.Sunny_SetTcpAgent(new IntPtr(MessageId), intPtr, (IntPtr)outTime);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 传输关闭客户端。
	/// </summary>
	public static bool TcpCloseClient(long theology)
	{
		return api.Sunny_TcpCloseClient(new IntPtr(theology));
	}

	/// <summary>
	/// 设置传输连接IP。
	/// </summary>
	/// <param name="address">内存地址。</param>
	public static bool SetTcpConnectionIP(long MessageId, string address)
	{
		IntPtr intPtr = Tool.StringToIntptr(address);
		bool result = api.Sunny_SetTcpConnectionIP(new IntPtr(MessageId), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 传输发送消息。
	/// </summary>
	public static bool TcpSendMsg(long theology, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		int num = (int)api.Sunny_TcpSendMsg(new IntPtr(theology), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return num != 0;
	}

	/// <summary>
	/// 传输发送消息客户端。
	/// </summary>
	public static bool TcpSendMsgClient(long theology, byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		int num = (int)api.Sunny_TcpSendMsgClient(new IntPtr(theology), intPtr, new IntPtr(data.Length));
		Tool.PtrFree(intPtr);
		return num != 0;
	}

	/// <summary>
	/// 字节s到整数。
	/// </summary>
	private static int BytesToInt(IntPtr data, int dataLen)
	{
		return (int)api.Sunny_BytesToInt(data, new IntPtr(dataLen));
	}

	/// <summary>
	/// 指针自动到字节s。
	/// </summary>
	private static byte[] PtrAutoToBytes(IntPtr data)
	{
		byte[] result = new byte[0];
		if (data.ToInt64() != 0L)
		{
			long num = BytesToInt(data, 8);
			return Tool.PtrToBytes(data, (int)num, 8);
		}
		return result;
	}

	/// <summary>
	/// GzipUnCompress。
	/// </summary>
	public static byte[] GzipUnCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_GzipUnCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// ZSTDUnCompress。
	/// </summary>
	public static byte[] ZSTDUnCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_ZSTDDecompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// ZSTDCompress。
	/// </summary>
	public static byte[] ZSTDCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_ZSTDCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// BrUnCompress。
	/// </summary>
	public static byte[] BrUnCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_BrUnCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// BrCompress。
	/// </summary>
	public static byte[] BrCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_BrCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// GzipCompress。
	/// </summary>
	public static byte[] GzipCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_GzipCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// ZlibCompress。
	/// </summary>
	public static byte[] ZlibCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_ZlibCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// ZlibUnCompress。
	/// </summary>
	public static byte[] ZlibUnCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_ZlibUnCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// DeflateUnCompress。
	/// </summary>
	public static byte[] DeflateUnCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_DeflateUnCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// DeflateCompress。
	/// </summary>
	public static byte[] DeflateCompress(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_DeflateCompress(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// Webp到Jpeg字节s。
	/// </summary>
	public static byte[] WebpToJpegBytes(byte[] data, int SaveQuality)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_WebpToJpegBytes(intPtr, new IntPtr(data.Length), new IntPtr(SaveQuality));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// Webp到Png字节s。
	/// </summary>
	public static byte[] WebpToPngBytes(byte[] data)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		IntPtr intPtr2 = api.Sunny_WebpToPngBytes(intPtr, new IntPtr(data.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// Webp到Jpeg。
	/// </summary>
	public static bool WebpToJpeg(string webpPath, string savePath, int SaveQuality)
	{
		IntPtr intPtr = Tool.StringToIntptr(webpPath);
		IntPtr intPtr2 = Tool.StringToIntptr(savePath);
		bool result = api.Sunny_WebpToJpeg(intPtr, intPtr2, new IntPtr(SaveQuality));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// Webp到Png。
	/// </summary>
	public static bool WebpToPng(string webpPath, string savePath)
	{
		IntPtr intPtr = Tool.StringToIntptr(webpPath);
		IntPtr intPtr2 = Tool.StringToIntptr(savePath);
		bool result = api.Sunny_WebpToPng(intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// 打开Drive。
	/// </summary>
	public static bool OpenDrive(long SunnyContext, bool isNfapi)
	{
		return api.Sunny_OpenDrive(new IntPtr(SunnyContext), isNfapi);
	}

	/// <summary>
	/// UnDrive。
	/// </summary>
	public static void UnDrive(long SunnyContext)
	{
		api.Sunny_UnDrive(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// 进程添加名称。
	/// </summary>
	/// <param name="Name">名称。</param>
	public static void ProcessAddName(long SunnyContext, string Name)
	{
		IntPtr intPtr = Tool.StringToIntptr(Name);
		api.Sunny_ProcessAddName(new IntPtr(SunnyContext), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 进程Del名称。
	/// </summary>
	/// <param name="Name">名称。</param>
	public static void ProcessDelName(long SunnyContext, string Name)
	{
		IntPtr intPtr = Tool.StringToIntptr(Name);
		api.Sunny_ProcessDelName(new IntPtr(SunnyContext), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 进程添加进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public static void ProcessAddPid(long SunnyContext, int pid)
	{
		api.Sunny_ProcessAddPid(new IntPtr(SunnyContext), new IntPtr(pid));
	}

	/// <summary>
	/// 进程Del进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	public static void ProcessDelPid(long SunnyContext, int pid)
	{
		api.Sunny_ProcessDelPid(new IntPtr(SunnyContext), new IntPtr(pid));
	}

	/// <summary>
	/// 进程取消全部。
	/// </summary>
	public static void ProcessCancelAll(long SunnyContext)
	{
		api.Sunny_ProcessCancelAll(new IntPtr(SunnyContext));
	}

	/// <summary>
	/// 进程ALL名称。
	/// </summary>
	public static void ProcessALLName(long SunnyContext, bool open, bool StopNet)
	{
		api.Sunny_ProcessALLName(new IntPtr(SunnyContext), open, StopNet);
	}

	/// <summary>
	/// 获取Common名称。
	/// </summary>
	public static string GetCommonName(long Context)
	{
		IntPtr intPtr = api.Sunny_GetCommonName(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// ExportP12。
	/// </summary>
	public static bool ExportP12(long Context, string path, string pass)
	{
		IntPtr intPtr = Tool.StringToIntptr(path);
		IntPtr intPtr2 = Tool.StringToIntptr(pass);
		bool result = api.Sunny_ExportP12(new IntPtr(Context), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// ExportPub。
	/// </summary>
	public static string ExportPub(long Context)
	{
		IntPtr intPtr = api.Sunny_ExportPub(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// ExportKE纵坐标。
	/// </summary>
	public static string ExportKEY(long Context)
	{
		IntPtr intPtr = api.Sunny_ExportKEY(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// ExportCA。
	/// </summary>
	public static string ExportCA(long Context)
	{
		IntPtr intPtr = api.Sunny_ExportCA(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 编译器生成的状态机方法，不要手改。
	/// </summary>
	public static bool CreateCA(long Context, string Country, string Organization, string OrganizationalUnit, string Province, string CommonName, string Locality, int NotAfter)
	{
		IntPtr intPtr = Tool.StringToIntptr(Country);
		IntPtr intPtr2 = Tool.StringToIntptr(Organization);
		IntPtr intPtr3 = Tool.StringToIntptr(OrganizationalUnit);
		IntPtr intPtr4 = Tool.StringToIntptr(Province);
		IntPtr intPtr5 = Tool.StringToIntptr(CommonName);
		IntPtr intPtr6 = Tool.StringToIntptr(Locality);
		bool result = api.Sunny_CreateCA(new IntPtr(Context), intPtr, intPtr2, intPtr3, intPtr4, intPtr5, intPtr6, new IntPtr(2048), new IntPtr(NotAfter));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		Tool.PtrFree(intPtr3);
		Tool.PtrFree(intPtr4);
		Tool.PtrFree(intPtr5);
		Tool.PtrFree(intPtr6);
		return result;
	}

	/// <summary>
	/// 添加客户端Auth。
	/// </summary>
	public static bool AddClientAuth(long Context, int val)
	{
		return api.Sunny_AddClientAuth(new IntPtr(Context), new IntPtr(val));
	}

	/// <summary>
	/// 添加CertPool文本。
	/// </summary>
	public static bool AddCertPoolText(long Context, string cer)
	{
		IntPtr intPtr = Tool.StringToIntptr(cer);
		bool result = api.Sunny_AddCertPoolText(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置CipherSuites。
	/// </summary>
	public static bool SetCipherSuites(long Context, string cer)
	{
		IntPtr intPtr = Tool.StringToIntptr(cer);
		bool result = api.Sunny_SetCipherSuites(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 添加CertPool路径。
	/// </summary>
	public static bool AddCertPoolPath(long Context, string cer)
	{
		IntPtr intPtr = Tool.StringToIntptr(cer);
		bool result = api.Sunny_AddCertPoolPath(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 获取服务端名称。
	/// </summary>
	public static string GetServerName(long Context)
	{
		IntPtr intPtr = api.Sunny_GetServerName(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置服务端名称。
	/// </summary>
	/// <param name="name">名称。</param>
	public static bool SetServerName(long Context, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		bool result = api.Sunny_SetServerName(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 设置在secure跳过Verify。
	/// </summary>
	public static bool SetInsecureSkipVerify(long Context, bool b)
	{
		return api.Sunny_SetInsecureSkipVerify(new IntPtr(Context), b);
	}

	/// <summary>
	/// 加载横坐标509Certificate。
	/// </summary>
	public static bool LoadX509Certificate(long Context, string Host, string CA, string KEY)
	{
		IntPtr intPtr = Tool.StringToIntptr(Host);
		IntPtr intPtr2 = Tool.StringToIntptr(CA);
		IntPtr intPtr3 = Tool.StringToIntptr(KEY);
		bool result = api.Sunny_LoadX509Certificate(new IntPtr(Context), intPtr, intPtr2, intPtr3);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		Tool.PtrFree(intPtr3);
		return result;
	}

	/// <summary>
	/// 加载横坐标509按键对。
	/// </summary>
	public static bool LoadX509KeyPair(long Context, string CaPath, string KeyPath)
	{
		IntPtr intPtr = Tool.StringToIntptr(CaPath);
		IntPtr intPtr2 = Tool.StringToIntptr(KeyPath);
		bool result = api.Sunny_LoadX509KeyPair(new IntPtr(Context), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// 加载P12Certificate。
	/// </summary>
	/// <param name="Name">名称。</param>
	public static bool LoadP12Certificate(long Context, string Name, string Password)
	{
		IntPtr intPtr = Tool.StringToIntptr(Name);
		IntPtr intPtr2 = Tool.StringToIntptr(Password);
		bool result = api.Sunny_LoadP12Certificate(new IntPtr(Context), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// 移除Certificate。
	/// </summary>
	public static void RemoveCertificate(long Context)
	{
		api.Sunny_RemoveCertificate(new IntPtr(Context));
	}

	/// <summary>
	/// 创建Certificate。
	/// </summary>
	public static long CreateCertificate()
	{
		return api.Sunny_CreateCertificate().ToInt64();
	}

	/// <summary>
	/// 按键写入Str。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysWriteStr(long KeysHandle, string name, string val)
	{
		byte[] array = Tool.StrToBytes(val);
		IntPtr intPtr = Tool.BytesToIntptr(array);
		IntPtr intPtr2 = Tool.StringToIntptr(name);
		api.Sunny_KeysWriteStr(new IntPtr(KeysHandle), intPtr2, intPtr, new IntPtr(array.Length));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 按键获取Json。
	/// </summary>
	public static string KeysGetJson(long KeysHandle)
	{
		IntPtr intPtr = api.Sunny_KeysGetJson(new IntPtr(KeysHandle));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 按键获取数量。
	/// </summary>
	public static int KeysGetCount(long KeysHandle)
	{
		return (int)api.Sunny_KeysGetCount(new IntPtr(KeysHandle));
	}

	/// <summary>
	/// 按键Empty。
	/// </summary>
	public static void KeysEmpty(long KeysHandle)
	{
		api.Sunny_KeysEmpty(new IntPtr(KeysHandle));
	}

	/// <summary>
	/// 按键读取整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public static int KeysReadInt(long KeysHandle, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		int result = (int)api.Sunny_KeysReadInt(new IntPtr(KeysHandle), intPtr).ToInt64();
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 按键写入整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysWriteInt(long KeysHandle, string name, int val)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_KeysWriteInt(new IntPtr(KeysHandle), intPtr, new IntPtr(val));
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 按键读取长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public static long KeysReadLong(long KeysHandle, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		long result = api.Sunny_KeysReadLong(new IntPtr(KeysHandle), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 按键写入长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysWriteLong(long KeysHandle, string name, long val)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_KeysWriteLong(new IntPtr(KeysHandle), intPtr, val);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 按键读取Float。
	/// </summary>
	/// <param name="name">名称。</param>
	public static double KeysReadFloat(long KeysHandle, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		double result = api.Sunny_KeysReadFloat(new IntPtr(KeysHandle), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 按键写入Float。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysWriteFloat(long KeysHandle, string name, double val)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_KeysWriteFloat(new IntPtr(KeysHandle), intPtr, val);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 按键写入。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysWrite(long KeysHandle, string name, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		IntPtr intPtr2 = Tool.StringToIntptr(name);
		api.Sunny_KeysWrite(new IntPtr(KeysHandle), intPtr2, intPtr, new IntPtr(val.Length));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 按键读取。
	/// </summary>
	/// <param name="name">名称。</param>
	public static byte[] KeysRead(long KeysHandle, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = api.Sunny_KeysRead(new IntPtr(KeysHandle), intPtr);
		Tool.PtrFree(intPtr);
		byte[] result = PtrAutoToBytes(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 按键Delete。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void KeysDelete(long KeysHandle, string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_KeysDelete(new IntPtr(KeysHandle), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 移除按键。
	/// </summary>
	public static void RemoveKeys(long KeysHandle)
	{
		api.Sunny_RemoveKeys(new IntPtr(KeysHandle));
	}

	/// <summary>
	/// 创建按键。
	/// </summary>
	public static long CreateKeys()
	{
		return api.Sunny_CreateKeys().ToInt64();
	}

	/// <summary>
	/// HTTP设置Redirect。
	/// </summary>
	public static bool HTTPSetRedirect(long Context, bool Redirect)
	{
		return api.Sunny_HTTPSetRedirect(new IntPtr(Context), Redirect);
	}

	/// <summary>
	/// HTTP获取代码。
	/// </summary>
	public static int HTTPGetCode(long Context)
	{
		return (int)api.Sunny_HTTPGetCode(new IntPtr(Context));
	}

	/// <summary>
	/// HTTP获取Body。
	/// </summary>
	public static byte[] HTTPGetBody(long Context)
	{
		int num = HTTPGetBodyLen(Context);
		IntPtr intPtr = api.Sunny_HTTPGetBody(new IntPtr(Context));
		byte[] result = Tool.PtrToBytes(intPtr, num);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// HTTP设置RandomTLS。
	/// </summary>
	public static bool HTTPSetRandomTLS(long Context, bool Random)
	{
		return api.Sunny_HTTPSetRandomTLS(new IntPtr(Context), Random);
	}

	/// <summary>
	/// HTTP设置H2配置。
	/// </summary>
	public static bool HTTPSetH2Config(long Context, string config)
	{
		IntPtr intPtr = Tool.StringToIntptr(config);
		bool result = api.Sunny_HTTPSetH2Config(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// HTTP获取RequestHeader。
	/// </summary>
	public static string HTTPGetRequestHeader(long Context)
	{
		IntPtr intPtr = api.Sunny_HTTPGetRequestHeader(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// HTTP获取Heads。
	/// </summary>
	public static string HTTPGetHeads(long Context)
	{
		IntPtr intPtr = api.Sunny_HTTPGetHeads(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// HTTP获取BodyLen。
	/// </summary>
	public static int HTTPGetBodyLen(long Context)
	{
		return (int)api.Sunny_HTTPGetBodyLen(new IntPtr(Context));
	}

	/// <summary>
	/// HTTP发送Bin。
	/// </summary>
	public static void HTTPSendBin(long Context, byte[] body)
	{
		IntPtr intPtr = Tool.BytesToIntptr(body);
		api.Sunny_HTTPSendBin(new IntPtr(Context), intPtr, new IntPtr(body.Length));
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// HTTP设置超时s。
	/// </summary>
	public static void HTTPSetTimeouts(long Context, int timeOut)
	{
		api.Sunny_HTTPSetTimeouts(new IntPtr(Context), new IntPtr(timeOut));
	}

	/// <summary>
	/// HTTP设置ProxyIP。
	/// </summary>
	public static void HTTPSetProxyIP(long Context, string ProxyURL)
	{
		IntPtr intPtr = Tool.StringToIntptr(ProxyURL);
		api.Sunny_HTTPSetProxyIP(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// HTTP设置Header。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public static void HTTPSetHeader(long Context, string name, string value)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = Tool.StringToIntptr(value);
		api.Sunny_HTTPSetHeader(new IntPtr(Context), intPtr, intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// HTTP设置服务端IP。
	/// </summary>
	public static void HTTPSetServerIP(long Context, string ip)
	{
		IntPtr intPtr = Tool.StringToIntptr(ip);
		api.Sunny_HTTPSetServerIP(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// HTTP设置CertManager。
	/// </summary>
	public static bool HTTPSetCertManager(long Context, CertManager Cert)
	{
		IntPtr certManagerContext = IntPtr.Zero;
		if (Cert != null)
		{
			certManagerContext = new IntPtr(Cert.Context());
		}
		return api.Sunny_HTTPSetCertManager(new IntPtr(Context), certManagerContext);
	}

	/// <summary>
	/// HTTP打开。
	/// </summary>
	public static void HTTPOpen(long Context, string Method, string URL)
	{
		IntPtr method = Tool.StringToIntptr(Method);
		IntPtr uRL = Tool.StringToIntptr(URL);
		api.Sunny_HTTPOpen(new IntPtr(Context), method, uRL);
	}

	/// <summary>
	/// 移除HTTP客户端。
	/// </summary>
	public static void RemoveHTTPClient(long Context)
	{
		api.Sunny_RemoveHTTPClient(new IntPtr(Context));
	}

	/// <summary>
	/// 创建HTTP客户端。
	/// </summary>
	public static long CreateHTTPClient()
	{
		return api.Sunny_CreateHTTPClient().ToInt64();
	}

	/// <summary>
	/// Json到PB。
	/// </summary>
	public static byte[] JsonToPB(string Json)
	{
		byte[] array = Tool.StrToBytes(Json);
		IntPtr intPtr = Tool.BytesToIntptr(array);
		IntPtr intPtr2 = api.Sunny_JsonToPB(intPtr, new IntPtr(array.Length));
		byte[] result = PtrAutoToBytes(intPtr2);
		Free(intPtr2);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Pb到Json。
	/// </summary>
	public static string PbToJson(byte[] bin)
	{
		IntPtr intPtr = Tool.BytesToIntptr(bin);
		IntPtr intPtr2 = api.Sunny_PbToJson(intPtr, new IntPtr(bin.Length));
		string result = Tool.PtrToString(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 队列Pull。
	/// </summary>
	/// <param name="name">名称。</param>
	public static byte[] QueuePull(string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		IntPtr intPtr2 = api.Sunny_QueuePull(intPtr);
		byte[] result = PtrAutoToBytes(intPtr2);
		Tool.PtrFree(intPtr);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// 队列Push。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void QueuePush(string name, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		IntPtr intPtr2 = Tool.StringToIntptr(name);
		api.Sunny_QueuePush(intPtr2, intPtr, new IntPtr(val.Length));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
	}

	/// <summary>
	/// 队列Length。
	/// </summary>
	/// <param name="name">名称。</param>
	public static int QueueLength(string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		int result = (int)api.Sunny_QueueLength(intPtr).ToInt64();
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 队列释放按键。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void QueueRelease(string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_QueueRelease(intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// 队列是否Empty。
	/// </summary>
	/// <param name="name">名称。</param>
	public static bool QueueIsEmpty(string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		bool result = api.Sunny_QueueIsEmpty(intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 创建队列。
	/// </summary>
	/// <param name="name">名称。</param>
	public static void CreateQueue(string name)
	{
		IntPtr intPtr = Tool.StringToIntptr(name);
		api.Sunny_CreateQueue(intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// Socket客户端写入。
	/// </summary>
	public static int SocketClientWrite(long Context, int OutTimes, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		int result = (int)api.Sunny_SocketClientWrite(new IntPtr(Context), new IntPtr(OutTimes), intPtr, new IntPtr(val.Length)).ToInt64();
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Socket客户端关闭。
	/// </summary>
	public static void SocketClientClose(long Context)
	{
		api.Sunny_SocketClientClose(new IntPtr(Context));
	}

	/// <summary>
	/// Socket客户端Receive。
	/// </summary>
	public static byte[] SocketClientReceive(long Context, int OutTimes)
	{
		IntPtr intPtr = api.Sunny_SocketClientReceive(new IntPtr(Context), new IntPtr(OutTimes));
		byte[] result = PtrAutoToBytes(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// Socket客户端Dial。
	/// </summary>
	public static bool SocketClientDial(long Context, string addr, IntPtr call, bool isTls, bool synchronous, string ProxyUrl, CertManager Cert, int timeOut, string RouterIP)
	{
		IntPtr intPtr = Tool.StringToIntptr(addr);
		IntPtr intPtr2 = Tool.StringToIntptr(RouterIP);
		IntPtr intPtr3 = Tool.StringToIntptr(ProxyUrl);
		IntPtr certificateConText = IntPtr.Zero;
		if (Cert != null)
		{
			certificateConText = new IntPtr(Cert.Context());
		}
		bool result = api.Sunny_SocketClientDial(new IntPtr(Context), intPtr, call, isTls, synchronous, intPtr3, certificateConText, new IntPtr(timeOut), intPtr2);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr3);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// Socket客户端设置缓冲Size。
	/// </summary>
	public static bool SocketClientSetBufferSize(long Context, int BufferSize)
	{
		return api.Sunny_SocketClientSetBufferSize(new IntPtr(Context), new IntPtr(BufferSize));
	}

	/// <summary>
	/// Socket客户端获取Err。
	/// </summary>
	public static string SocketClientGetErr(long Context)
	{
		IntPtr intPtr = api.Sunny_SocketClientGetErr(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 移除Socket客户端。
	/// </summary>
	public static void RemoveSocketClient(long Context)
	{
		api.Sunny_RemoveSocketClient(new IntPtr(Context));
	}

	/// <summary>
	/// 创建Socket客户端。
	/// </summary>
	public static long CreateSocketClient()
	{
		return api.Sunny_CreateSocketClient().ToInt64();
	}

	/// <summary>
	/// Websocket客户端Receive。
	/// </summary>
	public static byte[] WebsocketClientReceive(out int wsType, long Context, int OutTimes)
	{
		wsType = -1;
		IntPtr intPtr = api.Sunny_WebsocketClientReceive(new IntPtr(Context), new IntPtr(OutTimes));
		if (intPtr.ToInt64() < 1)
		{
			return new byte[0];
		}
		long num = BytesToInt(intPtr, 8);
		IntPtr intPtr2 = Tool.BytesToIntptr(Tool.PtrToBytes(intPtr, 8L, 8));
		int num2 = BytesToInt(intPtr2, 8);
		Tool.PtrFree(intPtr2);
		wsType = num2;
		byte[] result = Tool.PtrToBytes(intPtr, (int)num, 16);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// Websocket读取写入。
	/// </summary>
	public static bool WebsocketReadWrite(long Context, byte[] data, int messageType)
	{
		IntPtr intPtr = Tool.BytesToIntptr(data);
		bool result = api.Sunny_WebsocketReadWrite(new IntPtr(Context), intPtr, new IntPtr(data.Length), new IntPtr(messageType));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Websocket关闭。
	/// </summary>
	public static void WebsocketClose(long Context)
	{
		api.Sunny_WebsocketClose(new IntPtr(Context));
	}

	/// <summary>
	/// WebsocketDial。
	/// </summary>
	public static bool WebsocketDial(long Context, string URL, string Heads, IntPtr call, bool synchronous, string ProxyUrl, CertManager Cert, int outTime, string RouterIP)
	{
		IntPtr intPtr = Tool.StringToIntptr(URL);
		IntPtr intPtr2 = Tool.StringToIntptr(Heads);
		IntPtr intPtr3 = Tool.StringToIntptr(RouterIP);
		IntPtr intPtr4 = Tool.StringToIntptr(ProxyUrl);
		IntPtr certificateConText = IntPtr.Zero;
		if (Cert != null)
		{
			certificateConText = new IntPtr(Cert.Context());
		}
		bool result = api.Sunny_WebsocketDial(new IntPtr(Context), intPtr, intPtr2, call, synchronous, intPtr4, certificateConText, new IntPtr(outTime), intPtr3);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		Tool.PtrFree(intPtr3);
		Tool.PtrFree(intPtr4);
		return result;
	}

	/// <summary>
	/// WebsocketHeartbeat。
	/// </summary>
	public static void WebsocketHeartbeat(long Context, long HeartbeatTime, IntPtr call)
	{
		api.Sunny_WebsocketHeartbeat(new IntPtr(Context), new IntPtr(HeartbeatTime), call);
	}

	/// <summary>
	/// Websocket获取Err。
	/// </summary>
	public static string WebsocketGetErr(long Context)
	{
		IntPtr intPtr = api.Sunny_WebsocketGetErr(new IntPtr(Context));
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 移除Websocket。
	/// </summary>
	public static void RemoveWebsocket(long Context)
	{
		api.Sunny_RemoveWebsocket(new IntPtr(Context));
	}

	/// <summary>
	/// 创建Websocket。
	/// </summary>
	public static long CreateWebsocket()
	{
		return api.Sunny_CreateWebsocket().ToInt64();
	}

	/// <summary>
	/// 添加网络Certificate。
	/// </summary>
	public static bool AddHttpCertificate(string host, CertManager Cert, int Rules)
	{
		IntPtr certManagerId = IntPtr.Zero;
		if (Cert != null)
		{
			certManagerId = new IntPtr(Cert.Context());
		}
		IntPtr intPtr = Tool.StringToIntptr(host);
		bool result = api.Sunny_AddHttpCertificate(intPtr, certManagerId, new IntPtr(Rules));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Del网络Certificate。
	/// </summary>
	public static void DelHttpCertificate(string host)
	{
		IntPtr intPtr = Tool.StringToIntptr(host);
		api.Sunny_DelHttpCertificate(intPtr);
		Tool.PtrFree(intPtr);
	}

	/// <summary>
	/// RedisSubscribe。
	/// </summary>
	public static bool RedisSubscribe(long Context, string scribe, IntPtr call, bool nc)
	{
		IntPtr intPtr = Tool.StringToIntptr(scribe);
		bool result = api.Sunny_RedisSubscribe(new IntPtr(Context), intPtr, call, nc);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// RedisDelete。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static bool RedisDelete(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		bool result = api.Sunny_RedisDelete(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// RedisFlushDB。
	/// </summary>
	public static void RedisFlushDB(long Context)
	{
		api.Sunny_RedisFlushDB(new IntPtr(Context));
	}

	/// <summary>
	/// RedisFlush全部。
	/// </summary>
	public static void RedisFlushAll(long Context)
	{
		api.Sunny_RedisFlushAll(new IntPtr(Context));
	}

	/// <summary>
	/// Redis关闭。
	/// </summary>
	public static void RedisClose(long Context)
	{
		api.Sunny_RedisClose(new IntPtr(Context));
	}

	/// <summary>
	/// Redis获取整数。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static long RedisGetInt(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		long result = api.Sunny_RedisGetInt(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Redis获取按键。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static string[] RedisGetKeys(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr data = api.Sunny_RedisGetKeys(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return SplitByZero(PtrAutoToBytes(data));
	}

	/// <summary>
	/// Split按Zero。
	/// </summary>
	private static string[] SplitByZero(byte[] data)
	{
		List<string> list = new List<string>();
		List<byte> list2 = new List<byte>();
		foreach (byte b in data)
		{
			if (b == 0)
			{
				if (list2.Count > 0)
				{
					byte[] byteArray = list2.ToArray();
					list.Add(Tool.BytesToStr(byteArray));
					list2.Clear();
				}
			}
			else
			{
				list2.Add(b);
			}
		}
		if (list2.Count > 0)
		{
			byte[] byteArray2 = list2.ToArray();
			list.Add(Tool.BytesToStr(byteArray2));
			list2.Clear();
		}
		return list.ToArray();
	}

	/// <summary>
	/// RedisDo。
	/// </summary>
	/// <param name="args">连接参数。</param>
	public static string RedisDo(long Context, string args, IntPtr error)
	{
		IntPtr intPtr = Tool.StringToIntptr(args);
		IntPtr intPtr2 = api.Sunny_RedisDo(new IntPtr(Context), intPtr, error);
		Tool.PtrFree(intPtr);
		string result = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// Redis获取Str。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static string RedisGetStr(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = api.Sunny_RedisGetStr(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		string result = Tool.PtrToString(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// Redis获取字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static byte[] RedisGetBytes(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = api.Sunny_RedisGetBytes(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		byte[] result = PtrAutoToBytes(intPtr2);
		Free(intPtr2);
		return result;
	}

	/// <summary>
	/// RedisExists。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static bool RedisExists(long Context, string key)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		bool result = api.Sunny_RedisExists(new IntPtr(Context), intPtr);
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// Redis设置Nx。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static bool RedisSetNx(long Context, string key, string val, int expr)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = Tool.StringToIntptr(val);
		bool result = api.Sunny_RedisSetNx(new IntPtr(Context), intPtr, intPtr2, new IntPtr(expr));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// Redis设置。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static bool RedisSet(long Context, string key, string val, int expr)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = Tool.StringToIntptr(val);
		bool result = api.Sunny_RedisSet(new IntPtr(Context), intPtr, intPtr2, new IntPtr(expr));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// Redis设置字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public static bool RedisSetBytes(long Context, string key, byte[] val, int expr)
	{
		IntPtr intPtr = Tool.StringToIntptr(key);
		IntPtr intPtr2 = Tool.BytesToIntptr(val);
		bool result = api.Sunny_RedisSetBytes(new IntPtr(Context), intPtr, intPtr2, new IntPtr(val.Length), new IntPtr(expr));
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// RedisDial。
	/// </summary>
	public static bool RedisDial(long Context, string host, string pass, int db, int PoolSize, int MinIdleCons, int DialTimeout, int ReadTimeout, int WriteTimeout, int PoolTimeout, int IdleCheckFrequency, int IdleTimeout, IntPtr error)
	{
		IntPtr intPtr = Tool.StringToIntptr(host);
		IntPtr intPtr2 = Tool.StringToIntptr(pass);
		bool result = api.Sunny_RedisDial(new IntPtr(Context), intPtr, intPtr2, new IntPtr(db), new IntPtr(PoolSize), new IntPtr(MinIdleCons), new IntPtr(DialTimeout), new IntPtr(ReadTimeout), new IntPtr(WriteTimeout), new IntPtr(PoolTimeout), new IntPtr(IdleCheckFrequency), new IntPtr(IdleTimeout), error);
		Tool.PtrFree(intPtr);
		Tool.PtrFree(intPtr2);
		return result;
	}

	/// <summary>
	/// 移除Redis。
	/// </summary>
	public static void RemoveRedis(long Context)
	{
		api.Sunny_RemoveRedis(new IntPtr(Context));
	}

	/// <summary>
	/// 创建Redis。
	/// </summary>
	public static long CreateRedis()
	{
		return api.Sunny_CreateRedis().ToInt64();
	}

	/// <summary>
	/// 获取报文数据。
	/// </summary>
	public static byte[] GetUdpData(long MessageId)
	{
		IntPtr intPtr = api.Sunny_GetUdpData(new IntPtr(MessageId));
		byte[] result = PtrAutoToBytes(intPtr);
		Free(intPtr);
		return result;
	}

	/// <summary>
	/// 设置报文数据。
	/// </summary>
	public static bool SetUdpData(long MessageId, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		bool result = api.Sunny_SetUdpData(new IntPtr(MessageId), intPtr, new IntPtr(val.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 报文发送到服务端。
	/// </summary>
	public static bool UdpSendToServer(long MessageId, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		bool result = api.Sunny_UdpSendToServer(new IntPtr(MessageId), intPtr, new IntPtr(val.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 报文发送到客户端。
	/// </summary>
	public static bool UdpSendToClient(long MessageId, byte[] val)
	{
		IntPtr intPtr = Tool.BytesToIntptr(val);
		bool result = api.Sunny_UdpSendToClient(new IntPtr(MessageId), intPtr, new IntPtr(val.Length));
		Tool.PtrFree(intPtr);
		return result;
	}

	/// <summary>
	/// 获取Sunny版本。
	/// </summary>
	public static string GetSunnyVersion()
	{
		IntPtr intPtr = api.Sunny_GetSunnyVersion();
		string result = Tool.PtrToString(intPtr);
		Free(intPtr);
		return result;
	}
}
