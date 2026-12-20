using System;
using System.Runtime.InteropServices;

namespace SunnyNetlibray.Internal;

/// <summary>
/// api。
/// </summary>
internal class api
{
	/// <summary>
	/// api_创建SunnyNet。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateSunnyNet();

	/// <summary>
	/// api_释放按键SunnyNet。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_ReleaseSunnyNet(IntPtr SunnyContext);

	/// <summary>
	/// api_SunnyNet开始。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetStart(IntPtr SunnyContext);

	/// <summary>
	/// api_SunnyNet设置端口。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetSetPort(IntPtr SunnyContext, IntPtr Port);

	/// <summary>
	/// api_SunnyNet关闭。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetClose(IntPtr SunnyContext);

	/// <summary>
	/// api_SunnyNet设置Cert。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetSetCert(IntPtr SunnyContext, IntPtr CertificateManagerId);

	/// <summary>
	/// api_SunnyNet安装Cert。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SunnyNetInstallCert(IntPtr SunnyContext);

	/// <summary>
	/// api_SunnyNet设置回调。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetSetCallback(IntPtr SunnyContext, IntPtr httpCallback, IntPtr tcpCallback, IntPtr wsCallback, IntPtr udpCallback);

	/// <summary>
	/// api_SunnyNetSocket5添加用户。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetSocket5AddUser(IntPtr SunnyContext, IntPtr User, IntPtr Pass);

	/// <summary>
	/// api_SunnyNetVerify用户。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetVerifyUser(IntPtr SunnyContext, bool open);

	/// <summary>
	/// api_SunnyNetSocket5Del用户。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SunnyNetSocket5DelUser(IntPtr SunnyContext, IntPtr User);

	/// <summary>
	/// api_SunnyNetMust传输。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SunnyNetMustTcp(IntPtr SunnyContext, bool open);

	/// <summary>
	/// api_HTTP设置CertManager。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_HTTPSetCertManager(IntPtr Context, IntPtr CertManagerContext);

	/// <summary>
	/// api_CompileProxyRegexp。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_CompileProxyRegexp(IntPtr SunnyContext, IntPtr Regexp);

	/// <summary>
	/// api_设置Must传输Regexp。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetMustTcpRegexp(IntPtr SunnyContext, IntPtr Regexp, bool RulesAllow);

	/// <summary>
	/// api_SunnyNet错误。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SunnyNetError(IntPtr SunnyContext);

	/// <summary>
	/// api_设置Request输出时间。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetRequestOutTime(IntPtr Context, IntPtr times);

	/// <summary>
	/// api_设置全局Proxy。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetGlobalProxy(IntPtr SunnyContext, IntPtr ProxyAddress, IntPtr outTime);

	/// <summary>
	/// api_ExportCert。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ExportCert(IntPtr SunnyContext);

	/// <summary>
	/// api_设置IeProxy。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetIeProxy(IntPtr SunnyContext);

	/// <summary>
	/// api_取消IEProxy。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_CancelIEProxy(IntPtr SunnyContext);

	/// <summary>
	/// api_设置RequestCookie。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetRequestCookie(IntPtr MessageId, IntPtr name, IntPtr val);

	/// <summary>
	/// api_设置Request全部Cookie。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetRequestAllCookie(IntPtr MessageId, IntPtr val);

	/// <summary>
	/// api_获取RequestCookie。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestCookie(IntPtr MessageId, IntPtr name);

	/// <summary>
	/// api_获取RequestALLCookie。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestALLCookie(IntPtr MessageId);

	/// <summary>
	/// api_DelResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_DelResponseHeader(IntPtr MessageId, IntPtr name);

	/// <summary>
	/// api_DelRequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_DelRequestHeader(IntPtr MessageId, IntPtr name);

	/// <summary>
	/// api_RawRequest数据到文件。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RawRequestDataToFile(IntPtr MessageId, IntPtr name, IntPtr nameLen);

	/// <summary>
	/// api_是否RequestRawBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_IsRequestRawBody(IntPtr MessageId);

	/// <summary>
	/// api_设置RequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetRequestHeader(IntPtr MessageId, IntPtr name, IntPtr val);

	/// <summary>
	/// api_设置ResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetResponseHeader(IntPtr MessageId, IntPtr name, IntPtr val);

	/// <summary>
	/// api_获取RequestHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestHeader(IntPtr MessageId, IntPtr name);

	/// <summary>
	/// api_获取ResponseHeader。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseHeader(IntPtr MessageId, IntPtr name);

	/// <summary>
	/// api_设置Response全部Header。
	/// </summary>
	/// <param name="value">要写入的值。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetResponseAllHeader(IntPtr MessageId, IntPtr value);

	/// <summary>
	/// api_获取ResponseProto。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseProto(IntPtr MessageId);

	/// <summary>
	/// api_获取Response全部Header。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseAllHeader(IntPtr MessageId);

	/// <summary>
	/// api_获取Request全部Header。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestAllHeader(IntPtr MessageId);

	/// <summary>
	/// api_获取RequestProto。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestProto(IntPtr MessageId);

	/// <summary>
	/// api_设置RequestProxy。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetRequestProxy(IntPtr MessageId, IntPtr ProxyUrl, IntPtr outTime);

	/// <summary>
	/// api_RandomRequestCipherSuites。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RandomRequestCipherSuites(IntPtr MessageId);

	/// <summary>
	/// api_设置RequestALLHeader。
	/// </summary>
	/// <param name="value">要写入的值。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetRequestALLHeader(IntPtr MessageId, IntPtr value);

	/// <summary>
	/// api_设置RequestHTTP2配置。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetRequestHTTP2Config(IntPtr MessageId, IntPtr config);

	/// <summary>
	/// api_获取Response状态代码。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseStatusCode(IntPtr MessageId);

	/// <summary>
	/// api_获取Request客户端地址。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestClientIp(IntPtr MessageId);

	/// <summary>
	/// api_获取Response状态。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseStatus(IntPtr MessageId);

	/// <summary>
	/// api_获取Response服务端基址。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseServerAddress(IntPtr MessageId);

	/// <summary>
	/// api_设置Response状态。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetResponseStatus(IntPtr MessageId, IntPtr code);

	/// <summary>
	/// api_设置Request链接。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetRequestUrl(IntPtr MessageId, IntPtr URI);

	/// <summary>
	/// api_获取RequestBodyLen。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestBodyLen(IntPtr MessageId);

	/// <summary>
	/// api_获取ResponseBodyLen。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseBodyLen(IntPtr MessageId);

	/// <summary>
	/// api_设置Response数据。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetResponseData(IntPtr MessageId, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_设置Request数据。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetRequestData(IntPtr MessageId, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_获取RequestBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetRequestBody(IntPtr MessageId);

	/// <summary>
	/// api_获取ResponseBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetResponseBody(IntPtr MessageId);

	/// <summary>
	/// api_获取WebsocketBodyLen。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetWebsocketBodyLen(IntPtr MessageId);

	/// <summary>
	/// api_获取WebsocketBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetWebsocketBody(IntPtr MessageId);

	/// <summary>
	/// api_设置WebsocketBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetWebsocketBody(IntPtr MessageId, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_发送WebsocketBody。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SendWebsocketBody(IntPtr TheologyID, IntPtr MessageType, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_发送Websocket客户端Body。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SendWebsocketClientBody(IntPtr TheologyID, IntPtr MessageType, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_关闭Websocket。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_CloseWebsocket(IntPtr theology);

	/// <summary>
	/// api_设置传输Body。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetTcpBody(IntPtr MessageId, IntPtr MsgType, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_设置传输Agent。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetTcpAgent(IntPtr MessageId, IntPtr ProxyUrl, IntPtr outTime);

	/// <summary>
	/// api_传输关闭客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_TcpCloseClient(IntPtr theology);

	/// <summary>
	/// api_设置传输连接IP。
	/// </summary>
	/// <param name="address">内存地址。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetTcpConnectionIP(IntPtr MessageId, IntPtr address);

	/// <summary>
	/// api_传输发送消息。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_TcpSendMsg(IntPtr theology, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_传输发送消息客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_TcpSendMsgClient(IntPtr theology, IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_字节s到整数。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_BytesToInt(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_GzipUnCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GzipUnCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_ZSTDDecompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ZSTDDecompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_ZSTDCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ZSTDCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_BrUnCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_BrUnCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_BrCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_BrCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_BrotliCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_BrotliCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_GzipCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GzipCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_ZlibCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ZlibCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_ZlibUnCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ZlibUnCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_DeflateUnCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_DeflateUnCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_DeflateCompress。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_DeflateCompress(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_Webp到Jpeg字节s。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_WebpToJpegBytes(IntPtr data, IntPtr dataLen, IntPtr SaveQuality);

	/// <summary>
	/// api_Webp到Png字节s。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_WebpToPngBytes(IntPtr data, IntPtr dataLen);

	/// <summary>
	/// api_Webp到Jpeg。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_WebpToJpeg(IntPtr webpPath, IntPtr savePath, IntPtr SaveQuality);

	/// <summary>
	/// api_Webp到Png。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_WebpToPng(IntPtr webpPath, IntPtr savePath);

	/// <summary>
	/// api_打开Drive。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_OpenDrive(IntPtr SunnyContext, bool isNFAPI);

	/// <summary>
	/// api_UnDrive。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_UnDrive(IntPtr SunnyContext);

	/// <summary>
	/// api_进程添加名称。
	/// </summary>
	/// <param name="Name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessAddName(IntPtr SunnyContext, IntPtr Name);

	/// <summary>
	/// api_进程Del名称。
	/// </summary>
	/// <param name="Name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessDelName(IntPtr SunnyContext, IntPtr Name);

	/// <summary>
	/// api_进程添加进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessAddPid(IntPtr SunnyContext, IntPtr pid);

	/// <summary>
	/// api_进程Del进程号。
	/// </summary>
	/// <param name="pid">目标进程号。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessDelPid(IntPtr SunnyContext, IntPtr pid);

	/// <summary>
	/// api_进程取消全部。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessCancelAll(IntPtr SunnyContext);

	/// <summary>
	/// api_进程ALL名称。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_ProcessALLName(IntPtr SunnyContext, bool open, bool StopNet);

	/// <summary>
	/// api_获取Common名称。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetCommonName(IntPtr Context);

	/// <summary>
	/// api_ExportP12。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_ExportP12(IntPtr Context, IntPtr path, IntPtr pass);

	/// <summary>
	/// api_ExportPub。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ExportPub(IntPtr Context);

	/// <summary>
	/// api_ExportKE纵坐标。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ExportKEY(IntPtr Context);

	/// <summary>
	/// api_ExportCA。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_ExportCA(IntPtr Context);

	/// <summary>
	/// api_创建CA。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_CreateCA(IntPtr Context, IntPtr Country, IntPtr Organization, IntPtr OrganizationalUnit, IntPtr Province, IntPtr CommonName, IntPtr Locality, IntPtr bits, IntPtr NotAfter);

	/// <summary>
	/// api_添加客户端Auth。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_AddClientAuth(IntPtr Context, IntPtr val);

	/// <summary>
	/// api_添加CertPool文本。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_AddCertPoolText(IntPtr Context, IntPtr cer);

	/// <summary>
	/// api_添加CertPool路径。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_AddCertPoolPath(IntPtr Context, IntPtr cer);

	/// <summary>
	/// api_获取服务端名称。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetServerName(IntPtr Context);

	/// <summary>
	/// api_设置服务端名称。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetServerName(IntPtr Context, IntPtr name);

	/// <summary>
	/// api_设置在secure跳过Verify。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetInsecureSkipVerify(IntPtr Context, bool b);

	/// <summary>
	/// api_加载横坐标509Certificate。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_LoadX509Certificate(IntPtr Context, IntPtr Host, IntPtr CA, IntPtr KEY);

	/// <summary>
	/// api_加载横坐标509按键对。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_LoadX509KeyPair(IntPtr Context, IntPtr CaPath, IntPtr KeyPath);

	/// <summary>
	/// api_加载P12Certificate。
	/// </summary>
	/// <param name="Name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_LoadP12Certificate(IntPtr Context, IntPtr Name, IntPtr Password);

	/// <summary>
	/// api_移除Certificate。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveCertificate(IntPtr Context);

	/// <summary>
	/// api_创建Certificate。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateCertificate();

	/// <summary>
	/// api_按键写入Str。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysWriteStr(IntPtr KeysHandle, IntPtr name, IntPtr val, IntPtr len);

	/// <summary>
	/// api_按键获取Json。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_KeysGetJson(IntPtr KeysHandle);

	/// <summary>
	/// api_按键获取数量。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_KeysGetCount(IntPtr KeysHandle);

	/// <summary>
	/// api_按键Empty。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysEmpty(IntPtr KeysHandle);

	/// <summary>
	/// api_按键读取整数。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_KeysReadInt(IntPtr KeysHandle, IntPtr name);

	/// <summary>
	/// api_按键写入整数。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysWriteInt(IntPtr KeysHandle, IntPtr name, IntPtr val);

	/// <summary>
	/// api_按键读取长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate long api_KeysReadLong(IntPtr KeysHandle, IntPtr name);

	/// <summary>
	/// api_按键写入长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysWriteLong(IntPtr KeysHandle, IntPtr name, long val);

	/// <summary>
	/// api_按键读取Float。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate double api_KeysReadFloat(IntPtr KeysHandle, IntPtr name);

	/// <summary>
	/// api_按键写入Float。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysWriteFloat(IntPtr KeysHandle, IntPtr name, double val);

	/// <summary>
	/// api_按键写入。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="length">最多读取的字符数。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysWrite(IntPtr KeysHandle, IntPtr name, IntPtr val, IntPtr length);

	/// <summary>
	/// api_按键读取。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_KeysRead(IntPtr KeysHandle, IntPtr name);

	/// <summary>
	/// api_按键Delete。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_KeysDelete(IntPtr KeysHandle, IntPtr name);

	/// <summary>
	/// api_移除按键。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveKeys(IntPtr KeysHandle);

	/// <summary>
	/// api_创建按键。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateKeys();

	/// <summary>
	/// api_HTTP设置Redirect。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_HTTPSetRedirect(IntPtr Context, bool Redirect);

	/// <summary>
	/// api_HTTP获取代码。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_HTTPGetCode(IntPtr Context);

	/// <summary>
	/// api_HTTP获取Body。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_HTTPGetBody(IntPtr Context);

	/// <summary>
	/// api_HTTP获取Heads。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_HTTPGetHeads(IntPtr Context);

	/// <summary>
	/// api_HTTP获取BodyLen。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_HTTPGetBodyLen(IntPtr Context);

	/// <summary>
	/// api_HTTP发送Bin。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPSendBin(IntPtr Context, IntPtr body, IntPtr bodyLength);

	/// <summary>
	/// api_HTTP设置超时s。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPSetTimeouts(IntPtr Context, IntPtr t1);

	/// <summary>
	/// api_HTTP设置ProxyIP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPSetProxyIP(IntPtr Context, IntPtr ProxyURL);

	/// <summary>
	/// api_HTTP设置Header。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPSetHeader(IntPtr Context, IntPtr name, IntPtr value);

	/// <summary>
	/// api_HTTP设置服务端IP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPSetServerIP(IntPtr Context, IntPtr ip);

	/// <summary>
	/// api_HTTP打开。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_HTTPOpen(IntPtr Context, IntPtr Method, IntPtr URL);

	/// <summary>
	/// api_移除HTTP客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveHTTPClient(IntPtr Context);

	/// <summary>
	/// api_创建HTTP客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateHTTPClient();

	/// <summary>
	/// api_Json到PB。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_JsonToPB(IntPtr bin, IntPtr binLen);

	/// <summary>
	/// api_Pb到Json。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_PbToJson(IntPtr bin, IntPtr binLen);

	/// <summary>
	/// api_队列Pull。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_QueuePull(IntPtr name);

	/// <summary>
	/// api_队列Push。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_QueuePush(IntPtr name, IntPtr val, IntPtr valLen);

	/// <summary>
	/// api_队列Length。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_QueueLength(IntPtr name);

	/// <summary>
	/// api_队列释放按键。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_QueueRelease(IntPtr name);

	/// <summary>
	/// api_队列是否Empty。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_QueueIsEmpty(IntPtr name);

	/// <summary>
	/// api_创建队列。
	/// </summary>
	/// <param name="name">名称。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_CreateQueue(IntPtr name);

	/// <summary>
	/// api_Socket客户端写入。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SocketClientWrite(IntPtr Context, IntPtr OutTimes, IntPtr val, IntPtr valLen);

	/// <summary>
	/// api_Socket客户端关闭。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SocketClientClose(IntPtr Context);

	/// <summary>
	/// api_Socket客户端Receive。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SocketClientReceive(IntPtr Context, IntPtr OutTimes);

	/// <summary>
	/// api_Socket客户端Dial。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SocketClientDial(IntPtr Context, IntPtr addr, IntPtr call, bool isTls, bool synchronous, IntPtr ProxyUrl, IntPtr CertificateConText, IntPtr timeOut, IntPtr RouterIP);

	/// <summary>
	/// api_Socket客户端设置缓冲Size。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SocketClientSetBufferSize(IntPtr Context, IntPtr BufferSize);

	/// <summary>
	/// api_Socket客户端获取Err。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SocketClientGetErr(IntPtr Context);

	/// <summary>
	/// api_移除Socket客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveSocketClient(IntPtr Context);

	/// <summary>
	/// api_创建Socket客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateSocketClient();

	/// <summary>
	/// api_Websocket客户端Receive。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_WebsocketClientReceive(IntPtr Context, IntPtr OutTimes);

	/// <summary>
	/// api_Websocket读取写入。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_WebsocketReadWrite(IntPtr Context, IntPtr val, IntPtr valLen, IntPtr messageType);

	/// <summary>
	/// api_Websocket关闭。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_WebsocketClose(IntPtr Context);

	/// <summary>
	/// api_WebsocketDial。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_WebsocketDial(IntPtr Context, IntPtr URL, IntPtr Heads, IntPtr call, bool synchronous, IntPtr ProxyUrl, IntPtr CertificateConText, IntPtr outTime, IntPtr RouterIP);

	/// <summary>
	/// api_WebsocketHeartbeat。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_WebsocketHeartbeat(IntPtr Context, IntPtr HeartbeatTime, IntPtr call);

	/// <summary>
	/// api_Websocket获取Err。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_WebsocketGetErr(IntPtr Context);

	/// <summary>
	/// api_移除Websocket。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveWebsocket(IntPtr Context);

	/// <summary>
	/// api_创建Websocket。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateWebsocket();

	/// <summary>
	/// api_添加网络Certificate。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_AddHttpCertificate(IntPtr host, IntPtr CertManagerId, IntPtr Rules);

	/// <summary>
	/// api_Del网络Certificate。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_DelHttpCertificate(IntPtr host);

	/// <summary>
	/// api_RedisSubscribe。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisSubscribe(IntPtr Context, IntPtr scribe, IntPtr call, bool nc);

	/// <summary>
	/// api_RedisDelete。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisDelete(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_RedisFlushDB。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RedisFlushDB(IntPtr Context);

	/// <summary>
	/// api_RedisFlush全部。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RedisFlushAll(IntPtr Context);

	/// <summary>
	/// api_Redis关闭。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RedisClose(IntPtr Context);

	/// <summary>
	/// api_Redis获取整数。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate long api_RedisGetInt(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_Redis获取按键。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_RedisGetKeys(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_RedisDo。
	/// </summary>
	/// <param name="args">连接参数。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_RedisDo(IntPtr Context, IntPtr args, IntPtr error);

	/// <summary>
	/// api_Redis获取Str。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_RedisGetStr(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_Redis获取字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_RedisGetBytes(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_RedisExists。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisExists(IntPtr Context, IntPtr key);

	/// <summary>
	/// api_Redis设置Nx。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisSetNx(IntPtr Context, IntPtr key, IntPtr val, IntPtr expr);

	/// <summary>
	/// api_Redis设置。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisSet(IntPtr Context, IntPtr key, IntPtr val, IntPtr expr);

	/// <summary>
	/// api_Redis设置字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisSetBytes(IntPtr Context, IntPtr key, IntPtr val, IntPtr valLen, IntPtr expr);

	/// <summary>
	/// api_RedisDial。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RedisDial(IntPtr Context, IntPtr host, IntPtr pass, IntPtr db, IntPtr PoolSize, IntPtr MinIdleCons, IntPtr DialTimeout, IntPtr ReadTimeout, IntPtr WriteTimeout, IntPtr PoolTimeout, IntPtr IdleCheckFrequency, IntPtr IdleTimeout, IntPtr error);

	/// <summary>
	/// api_移除Redis。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_RemoveRedis(IntPtr Context);

	/// <summary>
	/// api_创建Redis。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_CreateRedis();

	/// <summary>
	/// api_获取报文数据。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetUdpData(IntPtr MessageId);

	/// <summary>
	/// api_设置报文数据。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetUdpData(IntPtr MessageId, IntPtr val, IntPtr valLen);

	/// <summary>
	/// api_报文发送到客户端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_UdpSendToClient(IntPtr MessageId, IntPtr val, IntPtr valLen);

	/// <summary>
	/// api_报文发送到服务端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_UdpSendToServer(IntPtr MessageId, IntPtr val, IntPtr valLen);

	/// <summary>
	/// api_空闲。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_Free(IntPtr Ptr);

	/// <summary>
	/// api_获取Sunny版本。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_GetSunnyVersion();

	/// <summary>
	/// api_SunnyNet获取Socket5用户。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SunnyNetGetSocket5User(IntPtr WeiYiId);

	/// <summary>
	/// api_设置CipherSuites。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetCipherSuites(IntPtr Context, IntPtr val);

	/// <summary>
	/// api_HTTP设置RandomTLS。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_HTTPSetRandomTLS(IntPtr Context, bool RandomTLS);

	/// <summary>
	/// api_HTTP获取RequestHeader。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_HTTPGetRequestHeader(IntPtr Context);

	/// <summary>
	/// api_HTTP设置H2配置。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_HTTPSetH2Config(IntPtr Context, IntPtr config);

	/// <summary>
	/// api_设置Dns服务端。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetDnsServer(IntPtr dns);

	/// <summary>
	/// api_设置RandomTLS。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetRandomTLS(IntPtr Context, bool RandomTLS);

	/// <summary>
	/// api_禁用UDP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_DisableUDP(IntPtr Context, bool Disable);

	/// <summary>
	/// api_禁用TCP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_DisableTCP(IntPtr Context, bool Disable);

	/// <summary>
	/// api_设置Script页。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SetScriptPage(IntPtr Context, IntPtr config);

	/// <summary>
	/// api_设置Script代码。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate IntPtr api_SetScriptCode(IntPtr Context, IntPtr config);

	/// <summary>
	/// api_设置HTTPRequest最大更新Length。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetHTTPRequestMaxUpdateLength(IntPtr Context, long MaxLength);

	/// <summary>
	/// api_设置ScriptCall。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void api_SetScriptCall(IntPtr Context, IntPtr ScriptlogCallback, IntPtr ScriptsaveCallback);

	/// <summary>
	/// api_设置输出RouterIP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_SetOutRouterIP(IntPtr Context, IntPtr ip);

	/// <summary>
	/// api_Request设置输出RouterIP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_RequestSetOutRouterIP(IntPtr MessageId, IntPtr ip);

	/// <summary>
	/// api_HTTP设置输出RouterIP。
	/// </summary>
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate bool api_HTTPSetOutRouterIP(IntPtr Context, IntPtr ip);

	/// <summary>
	/// Library名称。
	/// </summary>
	private static string LibraryName = (Environment.Is64BitProcess ? "SunnyNet64.dll" : "SunnyNet.dll");

	/// <summary>
	/// 处理。
	/// </summary>
	private static IntPtr Handle = LoadLibrary(LibraryName);

	/// <summary>
	/// Sunny_创建SunnyNet。
	/// </summary>
	public static api_CreateSunnyNet Sunny_CreateSunnyNet = Marshal.GetDelegateForFunctionPointer<api_CreateSunnyNet>(GetFunction("CreateSunnyNet"));

	/// <summary>
	/// Sunny_释放按键SunnyNet。
	/// </summary>
	public static api_ReleaseSunnyNet Sunny_ReleaseSunnyNet = Marshal.GetDelegateForFunctionPointer<api_ReleaseSunnyNet>(GetFunction("ReleaseSunnyNet"));

	/// <summary>
	/// Sunny_SunnyNet开始。
	/// </summary>
	public static api_SunnyNetStart Sunny_SunnyNetStart = Marshal.GetDelegateForFunctionPointer<api_SunnyNetStart>(GetFunction("SunnyNetStart"));

	/// <summary>
	/// Sunny_SunnyNet设置端口。
	/// </summary>
	public static api_SunnyNetSetPort Sunny_SunnyNetSetPort = Marshal.GetDelegateForFunctionPointer<api_SunnyNetSetPort>(GetFunction("SunnyNetSetPort"));

	/// <summary>
	/// Sunny_SunnyNet关闭。
	/// </summary>
	public static api_SunnyNetClose Sunny_SunnyNetClose = Marshal.GetDelegateForFunctionPointer<api_SunnyNetClose>(GetFunction("SunnyNetClose"));

	/// <summary>
	/// Sunny_SunnyNet设置Cert。
	/// </summary>
	public static api_SunnyNetSetCert Sunny_SunnyNetSetCert = Marshal.GetDelegateForFunctionPointer<api_SunnyNetSetCert>(GetFunction("SunnyNetSetCert"));

	/// <summary>
	/// Sunny_SunnyNet安装Cert。
	/// </summary>
	public static api_SunnyNetInstallCert Sunny_SunnyNetInstallCert = Marshal.GetDelegateForFunctionPointer<api_SunnyNetInstallCert>(GetFunction("SunnyNetInstallCert"));

	/// <summary>
	/// Sunny_SunnyNet设置回调。
	/// </summary>
	public static api_SunnyNetSetCallback Sunny_SunnyNetSetCallback = Marshal.GetDelegateForFunctionPointer<api_SunnyNetSetCallback>(GetFunction("SunnyNetSetCallback"));

	/// <summary>
	/// Sunny_SunnyNetSocket5添加用户。
	/// </summary>
	public static api_SunnyNetSocket5AddUser Sunny_SunnyNetSocket5AddUser = Marshal.GetDelegateForFunctionPointer<api_SunnyNetSocket5AddUser>(GetFunction("SunnyNetSocket5AddUser"));

	/// <summary>
	/// Sunny_SunnyNetVerify用户。
	/// </summary>
	public static api_SunnyNetVerifyUser Sunny_SunnyNetVerifyUser = Marshal.GetDelegateForFunctionPointer<api_SunnyNetVerifyUser>(GetFunction("SunnyNetVerifyUser"));

	/// <summary>
	/// Sunny_SunnyNetSocket5Del用户。
	/// </summary>
	public static api_SunnyNetSocket5DelUser Sunny_SunnyNetSocket5DelUser = Marshal.GetDelegateForFunctionPointer<api_SunnyNetSocket5DelUser>(GetFunction("SunnyNetSocket5DelUser"));

	/// <summary>
	/// Sunny_SunnyNetMust传输。
	/// </summary>
	public static api_SunnyNetMustTcp Sunny_SunnyNetMustTcp = Marshal.GetDelegateForFunctionPointer<api_SunnyNetMustTcp>(GetFunction("SunnyNetMustTcp"));

	/// <summary>
	/// Sunny_HTTP设置CertManager。
	/// </summary>
	public static api_HTTPSetCertManager Sunny_HTTPSetCertManager = Marshal.GetDelegateForFunctionPointer<api_HTTPSetCertManager>(GetFunction("HTTPSetCertManager"));

	/// <summary>
	/// Sunny_CompileProxyRegexp。
	/// </summary>
	public static api_CompileProxyRegexp Sunny_CompileProxyRegexp = Marshal.GetDelegateForFunctionPointer<api_CompileProxyRegexp>(GetFunction("CompileProxyRegexp"));

	/// <summary>
	/// Sunny_设置Must传输Regexp。
	/// </summary>
	public static api_SetMustTcpRegexp Sunny_SetMustTcpRegexp = Marshal.GetDelegateForFunctionPointer<api_SetMustTcpRegexp>(GetFunction("SetMustTcpRegexp"));

	/// <summary>
	/// Sunny_SunnyNet错误。
	/// </summary>
	public static api_SunnyNetError Sunny_SunnyNetError = Marshal.GetDelegateForFunctionPointer<api_SunnyNetError>(GetFunction("SunnyNetError"));

	/// <summary>
	/// Sunny_设置Request输出时间。
	/// </summary>
	public static api_SetRequestOutTime Sunny_SetRequestOutTime = Marshal.GetDelegateForFunctionPointer<api_SetRequestOutTime>(GetFunction("SetRequestOutTime"));

	/// <summary>
	/// Sunny_设置全局Proxy。
	/// </summary>
	public static api_SetGlobalProxy Sunny_SetGlobalProxy = Marshal.GetDelegateForFunctionPointer<api_SetGlobalProxy>(GetFunction("SetGlobalProxy"));

	/// <summary>
	/// Sunny_ExportCert。
	/// </summary>
	public static api_ExportCert Sunny_ExportCert = Marshal.GetDelegateForFunctionPointer<api_ExportCert>(GetFunction("ExportCert"));

	/// <summary>
	/// Sunny_设置IeProxy。
	/// </summary>
	public static api_SetIeProxy Sunny_SetIeProxy = Marshal.GetDelegateForFunctionPointer<api_SetIeProxy>(GetFunction("SetIeProxy"));

	/// <summary>
	/// Sunny_取消IEProxy。
	/// </summary>
	public static api_CancelIEProxy Sunny_CancelIEProxy = Marshal.GetDelegateForFunctionPointer<api_CancelIEProxy>(GetFunction("CancelIEProxy"));

	/// <summary>
	/// Sunny_设置RequestCookie。
	/// </summary>
	public static api_SetRequestCookie Sunny_SetRequestCookie = Marshal.GetDelegateForFunctionPointer<api_SetRequestCookie>(GetFunction("SetRequestCookie"));

	/// <summary>
	/// Sunny_设置Request全部Cookie。
	/// </summary>
	public static api_SetRequestAllCookie Sunny_SetRequestAllCookie = Marshal.GetDelegateForFunctionPointer<api_SetRequestAllCookie>(GetFunction("SetRequestAllCookie"));

	/// <summary>
	/// Sunny_获取RequestCookie。
	/// </summary>
	public static api_GetRequestCookie Sunny_GetRequestCookie = Marshal.GetDelegateForFunctionPointer<api_GetRequestCookie>(GetFunction("GetRequestCookie"));

	/// <summary>
	/// Sunny_获取RequestALLCookie。
	/// </summary>
	public static api_GetRequestALLCookie Sunny_GetRequestALLCookie = Marshal.GetDelegateForFunctionPointer<api_GetRequestALLCookie>(GetFunction("GetRequestALLCookie"));

	/// <summary>
	/// Sunny_DelResponseHeader。
	/// </summary>
	public static api_DelResponseHeader Sunny_DelResponseHeader = Marshal.GetDelegateForFunctionPointer<api_DelResponseHeader>(GetFunction("DelResponseHeader"));

	/// <summary>
	/// Sunny_DelRequestHeader。
	/// </summary>
	public static api_DelRequestHeader Sunny_DelRequestHeader = Marshal.GetDelegateForFunctionPointer<api_DelRequestHeader>(GetFunction("DelRequestHeader"));

	/// <summary>
	/// Sunny_RawRequest数据到文件。
	/// </summary>
	public static api_RawRequestDataToFile Sunny_RawRequestDataToFile = Marshal.GetDelegateForFunctionPointer<api_RawRequestDataToFile>(GetFunction("RawRequestDataToFile"));

	/// <summary>
	/// Sunny_是否RequestRawBody。
	/// </summary>
	public static api_IsRequestRawBody Sunny_IsRequestRawBody = Marshal.GetDelegateForFunctionPointer<api_IsRequestRawBody>(GetFunction("IsRequestRawBody"));

	/// <summary>
	/// Sunny_设置RequestHeader。
	/// </summary>
	public static api_SetRequestHeader Sunny_SetRequestHeader = Marshal.GetDelegateForFunctionPointer<api_SetRequestHeader>(GetFunction("SetRequestHeader"));

	/// <summary>
	/// Sunny_设置ResponseHeader。
	/// </summary>
	public static api_SetResponseHeader Sunny_SetResponseHeader = Marshal.GetDelegateForFunctionPointer<api_SetResponseHeader>(GetFunction("SetResponseHeader"));

	/// <summary>
	/// Sunny_获取RequestHeader。
	/// </summary>
	public static api_GetRequestHeader Sunny_GetRequestHeader = Marshal.GetDelegateForFunctionPointer<api_GetRequestHeader>(GetFunction("GetRequestHeader"));

	/// <summary>
	/// Sunny_获取ResponseHeader。
	/// </summary>
	public static api_GetResponseHeader Sunny_GetResponseHeader = Marshal.GetDelegateForFunctionPointer<api_GetResponseHeader>(GetFunction("GetResponseHeader"));

	/// <summary>
	/// Sunny_设置Response全部Header。
	/// </summary>
	public static api_SetResponseAllHeader Sunny_SetResponseAllHeader = Marshal.GetDelegateForFunctionPointer<api_SetResponseAllHeader>(GetFunction("SetResponseAllHeader"));

	/// <summary>
	/// Sunny_获取ResponseProto。
	/// </summary>
	public static api_GetResponseProto Sunny_GetResponseProto = Marshal.GetDelegateForFunctionPointer<api_GetResponseProto>(GetFunction("GetResponseProto"));

	/// <summary>
	/// Sunny_获取Response全部Header。
	/// </summary>
	public static api_GetResponseAllHeader Sunny_GetResponseAllHeader = Marshal.GetDelegateForFunctionPointer<api_GetResponseAllHeader>(GetFunction("GetResponseAllHeader"));

	/// <summary>
	/// Sunny_获取Request全部Header。
	/// </summary>
	public static api_GetRequestAllHeader Sunny_GetRequestAllHeader = Marshal.GetDelegateForFunctionPointer<api_GetRequestAllHeader>(GetFunction("GetRequestAllHeader"));

	/// <summary>
	/// Sunny_获取RequestProto。
	/// </summary>
	public static api_GetRequestProto Sunny_GetRequestProto = Marshal.GetDelegateForFunctionPointer<api_GetRequestProto>(GetFunction("GetRequestProto"));

	/// <summary>
	/// Sunny_设置RequestProxy。
	/// </summary>
	public static api_SetRequestProxy Sunny_SetRequestProxy = Marshal.GetDelegateForFunctionPointer<api_SetRequestProxy>(GetFunction("SetRequestProxy"));

	/// <summary>
	/// Sunny_RandomRequestCipherSuites。
	/// </summary>
	public static api_RandomRequestCipherSuites Sunny_RandomRequestCipherSuites = Marshal.GetDelegateForFunctionPointer<api_RandomRequestCipherSuites>(GetFunction("RandomRequestCipherSuites"));

	/// <summary>
	/// Sunny_设置RequestALLHeader。
	/// </summary>
	public static api_SetRequestALLHeader Sunny_SetRequestALLHeader = Marshal.GetDelegateForFunctionPointer<api_SetRequestALLHeader>(GetFunction("SetRequestALLHeader"));

	/// <summary>
	/// Sunny_设置RequestHTTP2配置。
	/// </summary>
	public static api_SetRequestHTTP2Config Sunny_SetRequestHTTP2Config = Marshal.GetDelegateForFunctionPointer<api_SetRequestHTTP2Config>(GetFunction("SetRequestHTTP2Config"));

	/// <summary>
	/// Sunny_获取Response状态代码。
	/// </summary>
	public static api_GetResponseStatusCode Sunny_GetResponseStatusCode = Marshal.GetDelegateForFunctionPointer<api_GetResponseStatusCode>(GetFunction("GetResponseStatusCode"));

	/// <summary>
	/// Sunny_获取Request客户端地址。
	/// </summary>
	public static api_GetRequestClientIp Sunny_GetRequestClientIp = Marshal.GetDelegateForFunctionPointer<api_GetRequestClientIp>(GetFunction("GetRequestClientIp"));

	/// <summary>
	/// Sunny_获取Response状态。
	/// </summary>
	public static api_GetResponseStatus Sunny_GetResponseStatus = Marshal.GetDelegateForFunctionPointer<api_GetResponseStatus>(GetFunction("GetResponseStatus"));

	/// <summary>
	/// Sunny_获取Response服务端基址。
	/// </summary>
	public static api_GetResponseServerAddress Sunny_GetResponseServerAddress = Marshal.GetDelegateForFunctionPointer<api_GetResponseServerAddress>(GetFunction("GetResponseServerAddress"));

	/// <summary>
	/// Sunny_设置Response状态。
	/// </summary>
	public static api_SetResponseStatus Sunny_SetResponseStatus = Marshal.GetDelegateForFunctionPointer<api_SetResponseStatus>(GetFunction("SetResponseStatus"));

	/// <summary>
	/// Sunny_设置Request链接。
	/// </summary>
	public static api_SetRequestUrl Sunny_SetRequestUrl = Marshal.GetDelegateForFunctionPointer<api_SetRequestUrl>(GetFunction("SetRequestUrl"));

	/// <summary>
	/// Sunny_获取RequestBodyLen。
	/// </summary>
	public static api_GetRequestBodyLen Sunny_GetRequestBodyLen = Marshal.GetDelegateForFunctionPointer<api_GetRequestBodyLen>(GetFunction("GetRequestBodyLen"));

	/// <summary>
	/// Sunny_获取ResponseBodyLen。
	/// </summary>
	public static api_GetResponseBodyLen Sunny_GetResponseBodyLen = Marshal.GetDelegateForFunctionPointer<api_GetResponseBodyLen>(GetFunction("GetResponseBodyLen"));

	/// <summary>
	/// Sunny_设置Response数据。
	/// </summary>
	public static api_SetResponseData Sunny_SetResponseData = Marshal.GetDelegateForFunctionPointer<api_SetResponseData>(GetFunction("SetResponseData"));

	/// <summary>
	/// Sunny_设置Request数据。
	/// </summary>
	public static api_SetRequestData Sunny_SetRequestData = Marshal.GetDelegateForFunctionPointer<api_SetRequestData>(GetFunction("SetRequestData"));

	/// <summary>
	/// Sunny_获取RequestBody。
	/// </summary>
	public static api_GetRequestBody Sunny_GetRequestBody = Marshal.GetDelegateForFunctionPointer<api_GetRequestBody>(GetFunction("GetRequestBody"));

	/// <summary>
	/// Sunny_获取ResponseBody。
	/// </summary>
	public static api_GetResponseBody Sunny_GetResponseBody = Marshal.GetDelegateForFunctionPointer<api_GetResponseBody>(GetFunction("GetResponseBody"));

	/// <summary>
	/// Sunny_获取WebsocketBodyLen。
	/// </summary>
	public static api_GetWebsocketBodyLen Sunny_GetWebsocketBodyLen = Marshal.GetDelegateForFunctionPointer<api_GetWebsocketBodyLen>(GetFunction("GetWebsocketBodyLen"));

	/// <summary>
	/// Sunny_获取WebsocketBody。
	/// </summary>
	public static api_GetWebsocketBody Sunny_GetWebsocketBody = Marshal.GetDelegateForFunctionPointer<api_GetWebsocketBody>(GetFunction("GetWebsocketBody"));

	/// <summary>
	/// Sunny_设置WebsocketBody。
	/// </summary>
	public static api_SetWebsocketBody Sunny_SetWebsocketBody = Marshal.GetDelegateForFunctionPointer<api_SetWebsocketBody>(GetFunction("SetWebsocketBody"));

	/// <summary>
	/// Sunny_发送WebsocketBody。
	/// </summary>
	public static api_SendWebsocketBody Sunny_SendWebsocketBody = Marshal.GetDelegateForFunctionPointer<api_SendWebsocketBody>(GetFunction("SendWebsocketBody"));

	/// <summary>
	/// Sunny_发送Websocket客户端Body。
	/// </summary>
	public static api_SendWebsocketClientBody Sunny_SendWebsocketClientBody = Marshal.GetDelegateForFunctionPointer<api_SendWebsocketClientBody>(GetFunction("SendWebsocketClientBody"));

	/// <summary>
	/// Sunny_关闭Websocket。
	/// </summary>
	public static api_CloseWebsocket Sunny_CloseWebsocket = Marshal.GetDelegateForFunctionPointer<api_CloseWebsocket>(GetFunction("CloseWebsocket"));

	/// <summary>
	/// Sunny_设置传输Body。
	/// </summary>
	public static api_SetTcpBody Sunny_SetTcpBody = Marshal.GetDelegateForFunctionPointer<api_SetTcpBody>(GetFunction("SetTcpBody"));

	/// <summary>
	/// Sunny_设置传输Agent。
	/// </summary>
	public static api_SetTcpAgent Sunny_SetTcpAgent = Marshal.GetDelegateForFunctionPointer<api_SetTcpAgent>(GetFunction("SetTcpAgent"));

	/// <summary>
	/// Sunny_传输关闭客户端。
	/// </summary>
	public static api_TcpCloseClient Sunny_TcpCloseClient = Marshal.GetDelegateForFunctionPointer<api_TcpCloseClient>(GetFunction("TcpCloseClient"));

	/// <summary>
	/// Sunny_设置传输连接IP。
	/// </summary>
	public static api_SetTcpConnectionIP Sunny_SetTcpConnectionIP = Marshal.GetDelegateForFunctionPointer<api_SetTcpConnectionIP>(GetFunction("SetTcpConnectionIP"));

	/// <summary>
	/// Sunny_传输发送消息。
	/// </summary>
	public static api_TcpSendMsg Sunny_TcpSendMsg = Marshal.GetDelegateForFunctionPointer<api_TcpSendMsg>(GetFunction("TcpSendMsg"));

	/// <summary>
	/// Sunny_传输发送消息客户端。
	/// </summary>
	public static api_TcpSendMsgClient Sunny_TcpSendMsgClient = Marshal.GetDelegateForFunctionPointer<api_TcpSendMsgClient>(GetFunction("TcpSendMsgClient"));

	/// <summary>
	/// Sunny_字节s到整数。
	/// </summary>
	public static api_BytesToInt Sunny_BytesToInt = Marshal.GetDelegateForFunctionPointer<api_BytesToInt>(GetFunction("BytesToInt"));

	/// <summary>
	/// Sunny_GzipUnCompress。
	/// </summary>
	public static api_GzipUnCompress Sunny_GzipUnCompress = Marshal.GetDelegateForFunctionPointer<api_GzipUnCompress>(GetFunction("GzipUnCompress"));

	/// <summary>
	/// Sunny_ZSTDDecompress。
	/// </summary>
	public static api_ZSTDDecompress Sunny_ZSTDDecompress = Marshal.GetDelegateForFunctionPointer<api_ZSTDDecompress>(GetFunction("ZSTDDecompress"));

	/// <summary>
	/// Sunny_ZSTDCompress。
	/// </summary>
	public static api_ZSTDCompress Sunny_ZSTDCompress = Marshal.GetDelegateForFunctionPointer<api_ZSTDCompress>(GetFunction("ZSTDCompress"));

	/// <summary>
	/// Sunny_BrUnCompress。
	/// </summary>
	public static api_BrUnCompress Sunny_BrUnCompress = Marshal.GetDelegateForFunctionPointer<api_BrUnCompress>(GetFunction("BrUnCompress"));

	/// <summary>
	/// Sunny_BrCompress。
	/// </summary>
	public static api_BrCompress Sunny_BrCompress = Marshal.GetDelegateForFunctionPointer<api_BrCompress>(GetFunction("BrCompress"));

	/// <summary>
	/// Sunny_BrotliCompress。
	/// </summary>
	public static api_BrotliCompress Sunny_BrotliCompress = Marshal.GetDelegateForFunctionPointer<api_BrotliCompress>(GetFunction("BrotliCompress"));

	/// <summary>
	/// Sunny_GzipCompress。
	/// </summary>
	public static api_GzipCompress Sunny_GzipCompress = Marshal.GetDelegateForFunctionPointer<api_GzipCompress>(GetFunction("GzipCompress"));

	/// <summary>
	/// Sunny_ZlibCompress。
	/// </summary>
	public static api_ZlibCompress Sunny_ZlibCompress = Marshal.GetDelegateForFunctionPointer<api_ZlibCompress>(GetFunction("ZlibCompress"));

	/// <summary>
	/// Sunny_ZlibUnCompress。
	/// </summary>
	public static api_ZlibUnCompress Sunny_ZlibUnCompress = Marshal.GetDelegateForFunctionPointer<api_ZlibUnCompress>(GetFunction("ZlibUnCompress"));

	/// <summary>
	/// Sunny_DeflateUnCompress。
	/// </summary>
	public static api_DeflateUnCompress Sunny_DeflateUnCompress = Marshal.GetDelegateForFunctionPointer<api_DeflateUnCompress>(GetFunction("DeflateUnCompress"));

	/// <summary>
	/// Sunny_DeflateCompress。
	/// </summary>
	public static api_DeflateCompress Sunny_DeflateCompress = Marshal.GetDelegateForFunctionPointer<api_DeflateCompress>(GetFunction("DeflateCompress"));

	/// <summary>
	/// Sunny_Webp到Jpeg字节s。
	/// </summary>
	public static api_WebpToJpegBytes Sunny_WebpToJpegBytes = Marshal.GetDelegateForFunctionPointer<api_WebpToJpegBytes>(GetFunction("WebpToJpegBytes"));

	/// <summary>
	/// Sunny_Webp到Png字节s。
	/// </summary>
	public static api_WebpToPngBytes Sunny_WebpToPngBytes = Marshal.GetDelegateForFunctionPointer<api_WebpToPngBytes>(GetFunction("WebpToPngBytes"));

	/// <summary>
	/// Sunny_Webp到Jpeg。
	/// </summary>
	public static api_WebpToJpeg Sunny_WebpToJpeg = Marshal.GetDelegateForFunctionPointer<api_WebpToJpeg>(GetFunction("WebpToJpeg"));

	/// <summary>
	/// Sunny_Webp到Png。
	/// </summary>
	public static api_WebpToPng Sunny_WebpToPng = Marshal.GetDelegateForFunctionPointer<api_WebpToPng>(GetFunction("WebpToPng"));

	/// <summary>
	/// Sunny_打开Drive。
	/// </summary>
	public static api_OpenDrive Sunny_OpenDrive = Marshal.GetDelegateForFunctionPointer<api_OpenDrive>(GetFunction("OpenDrive"));

	/// <summary>
	/// Sunny_UnDrive。
	/// </summary>
	public static api_UnDrive Sunny_UnDrive = Marshal.GetDelegateForFunctionPointer<api_UnDrive>(GetFunction("UnDrive"));

	/// <summary>
	/// Sunny_进程添加名称。
	/// </summary>
	public static api_ProcessAddName Sunny_ProcessAddName = Marshal.GetDelegateForFunctionPointer<api_ProcessAddName>(GetFunction("ProcessAddName"));

	/// <summary>
	/// Sunny_进程Del名称。
	/// </summary>
	public static api_ProcessDelName Sunny_ProcessDelName = Marshal.GetDelegateForFunctionPointer<api_ProcessDelName>(GetFunction("ProcessDelName"));

	/// <summary>
	/// Sunny_进程添加进程号。
	/// </summary>
	public static api_ProcessAddPid Sunny_ProcessAddPid = Marshal.GetDelegateForFunctionPointer<api_ProcessAddPid>(GetFunction("ProcessAddPid"));

	/// <summary>
	/// Sunny_进程Del进程号。
	/// </summary>
	public static api_ProcessDelPid Sunny_ProcessDelPid = Marshal.GetDelegateForFunctionPointer<api_ProcessDelPid>(GetFunction("ProcessDelPid"));

	/// <summary>
	/// Sunny_进程取消全部。
	/// </summary>
	public static api_ProcessCancelAll Sunny_ProcessCancelAll = Marshal.GetDelegateForFunctionPointer<api_ProcessCancelAll>(GetFunction("ProcessCancelAll"));

	/// <summary>
	/// Sunny_进程ALL名称。
	/// </summary>
	public static api_ProcessALLName Sunny_ProcessALLName = Marshal.GetDelegateForFunctionPointer<api_ProcessALLName>(GetFunction("ProcessALLName"));

	/// <summary>
	/// Sunny_获取Common名称。
	/// </summary>
	public static api_GetCommonName Sunny_GetCommonName = Marshal.GetDelegateForFunctionPointer<api_GetCommonName>(GetFunction("GetCommonName"));

	/// <summary>
	/// Sunny_ExportP12。
	/// </summary>
	public static api_ExportP12 Sunny_ExportP12 = Marshal.GetDelegateForFunctionPointer<api_ExportP12>(GetFunction("ExportP12"));

	/// <summary>
	/// Sunny_ExportPub。
	/// </summary>
	public static api_ExportPub Sunny_ExportPub = Marshal.GetDelegateForFunctionPointer<api_ExportPub>(GetFunction("ExportPub"));

	/// <summary>
	/// Sunny_ExportKE纵坐标。
	/// </summary>
	public static api_ExportKEY Sunny_ExportKEY = Marshal.GetDelegateForFunctionPointer<api_ExportKEY>(GetFunction("ExportKEY"));

	/// <summary>
	/// Sunny_ExportCA。
	/// </summary>
	public static api_ExportCA Sunny_ExportCA = Marshal.GetDelegateForFunctionPointer<api_ExportCA>(GetFunction("ExportCA"));

	/// <summary>
	/// Sunny_创建CA。
	/// </summary>
	public static api_CreateCA Sunny_CreateCA = Marshal.GetDelegateForFunctionPointer<api_CreateCA>(GetFunction("CreateCA"));

	/// <summary>
	/// Sunny_添加客户端Auth。
	/// </summary>
	public static api_AddClientAuth Sunny_AddClientAuth = Marshal.GetDelegateForFunctionPointer<api_AddClientAuth>(GetFunction("AddClientAuth"));

	/// <summary>
	/// Sunny_添加CertPool文本。
	/// </summary>
	public static api_AddCertPoolText Sunny_AddCertPoolText = Marshal.GetDelegateForFunctionPointer<api_AddCertPoolText>(GetFunction("AddCertPoolText"));

	/// <summary>
	/// Sunny_添加CertPool路径。
	/// </summary>
	public static api_AddCertPoolPath Sunny_AddCertPoolPath = Marshal.GetDelegateForFunctionPointer<api_AddCertPoolPath>(GetFunction("AddCertPoolPath"));

	/// <summary>
	/// Sunny_获取服务端名称。
	/// </summary>
	public static api_GetServerName Sunny_GetServerName = Marshal.GetDelegateForFunctionPointer<api_GetServerName>(GetFunction("GetServerName"));

	/// <summary>
	/// Sunny_设置服务端名称。
	/// </summary>
	public static api_SetServerName Sunny_SetServerName = Marshal.GetDelegateForFunctionPointer<api_SetServerName>(GetFunction("SetServerName"));

	/// <summary>
	/// Sunny_设置在secure跳过Verify。
	/// </summary>
	public static api_SetInsecureSkipVerify Sunny_SetInsecureSkipVerify = Marshal.GetDelegateForFunctionPointer<api_SetInsecureSkipVerify>(GetFunction("SetInsecureSkipVerify"));

	/// <summary>
	/// Sunny_加载横坐标509Certificate。
	/// </summary>
	public static api_LoadX509Certificate Sunny_LoadX509Certificate = Marshal.GetDelegateForFunctionPointer<api_LoadX509Certificate>(GetFunction("LoadX509Certificate"));

	/// <summary>
	/// Sunny_加载横坐标509按键对。
	/// </summary>
	public static api_LoadX509KeyPair Sunny_LoadX509KeyPair = Marshal.GetDelegateForFunctionPointer<api_LoadX509KeyPair>(GetFunction("LoadX509KeyPair"));

	/// <summary>
	/// Sunny_加载P12Certificate。
	/// </summary>
	public static api_LoadP12Certificate Sunny_LoadP12Certificate = Marshal.GetDelegateForFunctionPointer<api_LoadP12Certificate>(GetFunction("LoadP12Certificate"));

	/// <summary>
	/// Sunny_移除Certificate。
	/// </summary>
	public static api_RemoveCertificate Sunny_RemoveCertificate = Marshal.GetDelegateForFunctionPointer<api_RemoveCertificate>(GetFunction("RemoveCertificate"));

	/// <summary>
	/// Sunny_创建Certificate。
	/// </summary>
	public static api_CreateCertificate Sunny_CreateCertificate = Marshal.GetDelegateForFunctionPointer<api_CreateCertificate>(GetFunction("CreateCertificate"));

	/// <summary>
	/// Sunny_按键写入Str。
	/// </summary>
	public static api_KeysWriteStr Sunny_KeysWriteStr = Marshal.GetDelegateForFunctionPointer<api_KeysWriteStr>(GetFunction("KeysWriteStr"));

	/// <summary>
	/// Sunny_按键获取Json。
	/// </summary>
	public static api_KeysGetJson Sunny_KeysGetJson = Marshal.GetDelegateForFunctionPointer<api_KeysGetJson>(GetFunction("KeysGetJson"));

	/// <summary>
	/// Sunny_按键获取数量。
	/// </summary>
	public static api_KeysGetCount Sunny_KeysGetCount = Marshal.GetDelegateForFunctionPointer<api_KeysGetCount>(GetFunction("KeysGetCount"));

	/// <summary>
	/// Sunny_按键Empty。
	/// </summary>
	public static api_KeysEmpty Sunny_KeysEmpty = Marshal.GetDelegateForFunctionPointer<api_KeysEmpty>(GetFunction("KeysEmpty"));

	/// <summary>
	/// Sunny_按键读取整数。
	/// </summary>
	public static api_KeysReadInt Sunny_KeysReadInt = Marshal.GetDelegateForFunctionPointer<api_KeysReadInt>(GetFunction("KeysReadInt"));

	/// <summary>
	/// Sunny_按键写入整数。
	/// </summary>
	public static api_KeysWriteInt Sunny_KeysWriteInt = Marshal.GetDelegateForFunctionPointer<api_KeysWriteInt>(GetFunction("KeysWriteInt"));

	/// <summary>
	/// Sunny_按键读取长整数。
	/// </summary>
	public static api_KeysReadLong Sunny_KeysReadLong = Marshal.GetDelegateForFunctionPointer<api_KeysReadLong>(GetFunction("KeysReadLong"));

	/// <summary>
	/// Sunny_按键写入长整数。
	/// </summary>
	public static api_KeysWriteLong Sunny_KeysWriteLong = Marshal.GetDelegateForFunctionPointer<api_KeysWriteLong>(GetFunction("KeysWriteLong"));

	/// <summary>
	/// Sunny_按键读取Float。
	/// </summary>
	public static api_KeysReadFloat Sunny_KeysReadFloat = Marshal.GetDelegateForFunctionPointer<api_KeysReadFloat>(GetFunction("KeysReadFloat"));

	/// <summary>
	/// Sunny_按键写入Float。
	/// </summary>
	public static api_KeysWriteFloat Sunny_KeysWriteFloat = Marshal.GetDelegateForFunctionPointer<api_KeysWriteFloat>(GetFunction("KeysWriteFloat"));

	/// <summary>
	/// Sunny_按键写入。
	/// </summary>
	public static api_KeysWrite Sunny_KeysWrite = Marshal.GetDelegateForFunctionPointer<api_KeysWrite>(GetFunction("KeysWrite"));

	/// <summary>
	/// Sunny_按键读取。
	/// </summary>
	public static api_KeysRead Sunny_KeysRead = Marshal.GetDelegateForFunctionPointer<api_KeysRead>(GetFunction("KeysRead"));

	/// <summary>
	/// Sunny_按键Delete。
	/// </summary>
	public static api_KeysDelete Sunny_KeysDelete = Marshal.GetDelegateForFunctionPointer<api_KeysDelete>(GetFunction("KeysDelete"));

	/// <summary>
	/// Sunny_移除按键。
	/// </summary>
	public static api_RemoveKeys Sunny_RemoveKeys = Marshal.GetDelegateForFunctionPointer<api_RemoveKeys>(GetFunction("RemoveKeys"));

	/// <summary>
	/// Sunny_创建按键。
	/// </summary>
	public static api_CreateKeys Sunny_CreateKeys = Marshal.GetDelegateForFunctionPointer<api_CreateKeys>(GetFunction("CreateKeys"));

	/// <summary>
	/// Sunny_HTTP设置Redirect。
	/// </summary>
	public static api_HTTPSetRedirect Sunny_HTTPSetRedirect = Marshal.GetDelegateForFunctionPointer<api_HTTPSetRedirect>(GetFunction("HTTPSetRedirect"));

	/// <summary>
	/// Sunny_HTTP获取代码。
	/// </summary>
	public static api_HTTPGetCode Sunny_HTTPGetCode = Marshal.GetDelegateForFunctionPointer<api_HTTPGetCode>(GetFunction("HTTPGetCode"));

	/// <summary>
	/// Sunny_HTTP获取Body。
	/// </summary>
	public static api_HTTPGetBody Sunny_HTTPGetBody = Marshal.GetDelegateForFunctionPointer<api_HTTPGetBody>(GetFunction("HTTPGetBody"));

	/// <summary>
	/// Sunny_HTTP获取Heads。
	/// </summary>
	public static api_HTTPGetHeads Sunny_HTTPGetHeads = Marshal.GetDelegateForFunctionPointer<api_HTTPGetHeads>(GetFunction("HTTPGetHeads"));

	/// <summary>
	/// Sunny_HTTP获取BodyLen。
	/// </summary>
	public static api_HTTPGetBodyLen Sunny_HTTPGetBodyLen = Marshal.GetDelegateForFunctionPointer<api_HTTPGetBodyLen>(GetFunction("HTTPGetBodyLen"));

	/// <summary>
	/// Sunny_HTTP发送Bin。
	/// </summary>
	public static api_HTTPSendBin Sunny_HTTPSendBin = Marshal.GetDelegateForFunctionPointer<api_HTTPSendBin>(GetFunction("HTTPSendBin"));

	/// <summary>
	/// Sunny_HTTP设置超时s。
	/// </summary>
	public static api_HTTPSetTimeouts Sunny_HTTPSetTimeouts = Marshal.GetDelegateForFunctionPointer<api_HTTPSetTimeouts>(GetFunction("HTTPSetTimeouts"));

	/// <summary>
	/// Sunny_HTTP设置ProxyIP。
	/// </summary>
	public static api_HTTPSetProxyIP Sunny_HTTPSetProxyIP = Marshal.GetDelegateForFunctionPointer<api_HTTPSetProxyIP>(GetFunction("HTTPSetProxyIP"));

	/// <summary>
	/// Sunny_HTTP设置Header。
	/// </summary>
	public static api_HTTPSetHeader Sunny_HTTPSetHeader = Marshal.GetDelegateForFunctionPointer<api_HTTPSetHeader>(GetFunction("HTTPSetHeader"));

	/// <summary>
	/// Sunny_HTTP设置服务端IP。
	/// </summary>
	public static api_HTTPSetServerIP Sunny_HTTPSetServerIP = Marshal.GetDelegateForFunctionPointer<api_HTTPSetServerIP>(GetFunction("HTTPSetServerIP"));

	/// <summary>
	/// Sunny_HTTP打开。
	/// </summary>
	public static api_HTTPOpen Sunny_HTTPOpen = Marshal.GetDelegateForFunctionPointer<api_HTTPOpen>(GetFunction("HTTPOpen"));

	/// <summary>
	/// Sunny_移除HTTP客户端。
	/// </summary>
	public static api_RemoveHTTPClient Sunny_RemoveHTTPClient = Marshal.GetDelegateForFunctionPointer<api_RemoveHTTPClient>(GetFunction("RemoveHTTPClient"));

	/// <summary>
	/// Sunny_创建HTTP客户端。
	/// </summary>
	public static api_CreateHTTPClient Sunny_CreateHTTPClient = Marshal.GetDelegateForFunctionPointer<api_CreateHTTPClient>(GetFunction("CreateHTTPClient"));

	/// <summary>
	/// Sunny_Json到PB。
	/// </summary>
	public static api_JsonToPB Sunny_JsonToPB = Marshal.GetDelegateForFunctionPointer<api_JsonToPB>(GetFunction("JsonToPB"));

	/// <summary>
	/// Sunny_Pb到Json。
	/// </summary>
	public static api_PbToJson Sunny_PbToJson = Marshal.GetDelegateForFunctionPointer<api_PbToJson>(GetFunction("PbToJson"));

	/// <summary>
	/// Sunny_队列Pull。
	/// </summary>
	public static api_QueuePull Sunny_QueuePull = Marshal.GetDelegateForFunctionPointer<api_QueuePull>(GetFunction("QueuePull"));

	/// <summary>
	/// Sunny_队列Push。
	/// </summary>
	public static api_QueuePush Sunny_QueuePush = Marshal.GetDelegateForFunctionPointer<api_QueuePush>(GetFunction("QueuePush"));

	/// <summary>
	/// Sunny_队列Length。
	/// </summary>
	public static api_QueueLength Sunny_QueueLength = Marshal.GetDelegateForFunctionPointer<api_QueueLength>(GetFunction("QueueLength"));

	/// <summary>
	/// Sunny_队列释放按键。
	/// </summary>
	public static api_QueueRelease Sunny_QueueRelease = Marshal.GetDelegateForFunctionPointer<api_QueueRelease>(GetFunction("QueueRelease"));

	/// <summary>
	/// Sunny_队列是否Empty。
	/// </summary>
	public static api_QueueIsEmpty Sunny_QueueIsEmpty = Marshal.GetDelegateForFunctionPointer<api_QueueIsEmpty>(GetFunction("QueueIsEmpty"));

	/// <summary>
	/// Sunny_创建队列。
	/// </summary>
	public static api_CreateQueue Sunny_CreateQueue = Marshal.GetDelegateForFunctionPointer<api_CreateQueue>(GetFunction("CreateQueue"));

	/// <summary>
	/// Sunny_Socket客户端写入。
	/// </summary>
	public static api_SocketClientWrite Sunny_SocketClientWrite = Marshal.GetDelegateForFunctionPointer<api_SocketClientWrite>(GetFunction("SocketClientWrite"));

	/// <summary>
	/// Sunny_Socket客户端关闭。
	/// </summary>
	public static api_SocketClientClose Sunny_SocketClientClose = Marshal.GetDelegateForFunctionPointer<api_SocketClientClose>(GetFunction("SocketClientClose"));

	/// <summary>
	/// Sunny_Socket客户端Receive。
	/// </summary>
	public static api_SocketClientReceive Sunny_SocketClientReceive = Marshal.GetDelegateForFunctionPointer<api_SocketClientReceive>(GetFunction("SocketClientReceive"));

	/// <summary>
	/// Sunny_Socket客户端Dial。
	/// </summary>
	public static api_SocketClientDial Sunny_SocketClientDial = Marshal.GetDelegateForFunctionPointer<api_SocketClientDial>(GetFunction("SocketClientDial"));

	/// <summary>
	/// Sunny_Socket客户端设置缓冲Size。
	/// </summary>
	public static api_SocketClientSetBufferSize Sunny_SocketClientSetBufferSize = Marshal.GetDelegateForFunctionPointer<api_SocketClientSetBufferSize>(GetFunction("SocketClientSetBufferSize"));

	/// <summary>
	/// Sunny_Socket客户端获取Err。
	/// </summary>
	public static api_SocketClientGetErr Sunny_SocketClientGetErr = Marshal.GetDelegateForFunctionPointer<api_SocketClientGetErr>(GetFunction("SocketClientGetErr"));

	/// <summary>
	/// Sunny_移除Socket客户端。
	/// </summary>
	public static api_RemoveSocketClient Sunny_RemoveSocketClient = Marshal.GetDelegateForFunctionPointer<api_RemoveSocketClient>(GetFunction("RemoveSocketClient"));

	/// <summary>
	/// Sunny_创建Socket客户端。
	/// </summary>
	public static api_CreateSocketClient Sunny_CreateSocketClient = Marshal.GetDelegateForFunctionPointer<api_CreateSocketClient>(GetFunction("CreateSocketClient"));

	/// <summary>
	/// Sunny_Websocket客户端Receive。
	/// </summary>
	public static api_WebsocketClientReceive Sunny_WebsocketClientReceive = Marshal.GetDelegateForFunctionPointer<api_WebsocketClientReceive>(GetFunction("WebsocketClientReceive"));

	/// <summary>
	/// Sunny_Websocket读取写入。
	/// </summary>
	public static api_WebsocketReadWrite Sunny_WebsocketReadWrite = Marshal.GetDelegateForFunctionPointer<api_WebsocketReadWrite>(GetFunction("WebsocketReadWrite"));

	/// <summary>
	/// Sunny_Websocket关闭。
	/// </summary>
	public static api_WebsocketClose Sunny_WebsocketClose = Marshal.GetDelegateForFunctionPointer<api_WebsocketClose>(GetFunction("WebsocketClose"));

	/// <summary>
	/// Sunny_WebsocketDial。
	/// </summary>
	public static api_WebsocketDial Sunny_WebsocketDial = Marshal.GetDelegateForFunctionPointer<api_WebsocketDial>(GetFunction("WebsocketDial"));

	/// <summary>
	/// Sunny_WebsocketHeartbeat。
	/// </summary>
	public static api_WebsocketHeartbeat Sunny_WebsocketHeartbeat = Marshal.GetDelegateForFunctionPointer<api_WebsocketHeartbeat>(GetFunction("WebsocketHeartbeat"));

	/// <summary>
	/// Sunny_Websocket获取Err。
	/// </summary>
	public static api_WebsocketGetErr Sunny_WebsocketGetErr = Marshal.GetDelegateForFunctionPointer<api_WebsocketGetErr>(GetFunction("WebsocketGetErr"));

	/// <summary>
	/// Sunny_移除Websocket。
	/// </summary>
	public static api_RemoveWebsocket Sunny_RemoveWebsocket = Marshal.GetDelegateForFunctionPointer<api_RemoveWebsocket>(GetFunction("RemoveWebsocket"));

	/// <summary>
	/// Sunny_创建Websocket。
	/// </summary>
	public static api_CreateWebsocket Sunny_CreateWebsocket = Marshal.GetDelegateForFunctionPointer<api_CreateWebsocket>(GetFunction("CreateWebsocket"));

	/// <summary>
	/// Sunny_添加网络Certificate。
	/// </summary>
	public static api_AddHttpCertificate Sunny_AddHttpCertificate = Marshal.GetDelegateForFunctionPointer<api_AddHttpCertificate>(GetFunction("AddHttpCertificate"));

	/// <summary>
	/// Sunny_Del网络Certificate。
	/// </summary>
	public static api_DelHttpCertificate Sunny_DelHttpCertificate = Marshal.GetDelegateForFunctionPointer<api_DelHttpCertificate>(GetFunction("DelHttpCertificate"));

	/// <summary>
	/// Sunny_RedisSubscribe。
	/// </summary>
	public static api_RedisSubscribe Sunny_RedisSubscribe = Marshal.GetDelegateForFunctionPointer<api_RedisSubscribe>(GetFunction("RedisSubscribe"));

	/// <summary>
	/// Sunny_RedisDelete。
	/// </summary>
	public static api_RedisDelete Sunny_RedisDelete = Marshal.GetDelegateForFunctionPointer<api_RedisDelete>(GetFunction("RedisDelete"));

	/// <summary>
	/// Sunny_RedisFlushDB。
	/// </summary>
	public static api_RedisFlushDB Sunny_RedisFlushDB = Marshal.GetDelegateForFunctionPointer<api_RedisFlushDB>(GetFunction("RedisFlushDB"));

	/// <summary>
	/// Sunny_RedisFlush全部。
	/// </summary>
	public static api_RedisFlushAll Sunny_RedisFlushAll = Marshal.GetDelegateForFunctionPointer<api_RedisFlushAll>(GetFunction("RedisFlushAll"));

	/// <summary>
	/// Sunny_Redis关闭。
	/// </summary>
	public static api_RedisClose Sunny_RedisClose = Marshal.GetDelegateForFunctionPointer<api_RedisClose>(GetFunction("RedisClose"));

	/// <summary>
	/// Sunny_Redis获取整数。
	/// </summary>
	public static api_RedisGetInt Sunny_RedisGetInt = Marshal.GetDelegateForFunctionPointer<api_RedisGetInt>(GetFunction("RedisGetInt"));

	/// <summary>
	/// Sunny_Redis获取按键。
	/// </summary>
	public static api_RedisGetKeys Sunny_RedisGetKeys = Marshal.GetDelegateForFunctionPointer<api_RedisGetKeys>(GetFunction("RedisGetKeys"));

	/// <summary>
	/// Sunny_RedisDo。
	/// </summary>
	public static api_RedisDo Sunny_RedisDo = Marshal.GetDelegateForFunctionPointer<api_RedisDo>(GetFunction("RedisDo"));

	/// <summary>
	/// Sunny_Redis获取Str。
	/// </summary>
	public static api_RedisGetStr Sunny_RedisGetStr = Marshal.GetDelegateForFunctionPointer<api_RedisGetStr>(GetFunction("RedisGetStr"));

	/// <summary>
	/// Sunny_Redis获取字节s。
	/// </summary>
	public static api_RedisGetBytes Sunny_RedisGetBytes = Marshal.GetDelegateForFunctionPointer<api_RedisGetBytes>(GetFunction("RedisGetBytes"));

	/// <summary>
	/// Sunny_RedisExists。
	/// </summary>
	public static api_RedisExists Sunny_RedisExists = Marshal.GetDelegateForFunctionPointer<api_RedisExists>(GetFunction("RedisExists"));

	/// <summary>
	/// Sunny_Redis设置Nx。
	/// </summary>
	public static api_RedisSetNx Sunny_RedisSetNx = Marshal.GetDelegateForFunctionPointer<api_RedisSetNx>(GetFunction("RedisSetNx"));

	/// <summary>
	/// Sunny_Redis设置。
	/// </summary>
	public static api_RedisSet Sunny_RedisSet = Marshal.GetDelegateForFunctionPointer<api_RedisSet>(GetFunction("RedisSet"));

	/// <summary>
	/// Sunny_Redis设置字节s。
	/// </summary>
	public static api_RedisSetBytes Sunny_RedisSetBytes = Marshal.GetDelegateForFunctionPointer<api_RedisSetBytes>(GetFunction("RedisSetBytes"));

	/// <summary>
	/// Sunny_RedisDial。
	/// </summary>
	public static api_RedisDial Sunny_RedisDial = Marshal.GetDelegateForFunctionPointer<api_RedisDial>(GetFunction("RedisDial"));

	/// <summary>
	/// Sunny_移除Redis。
	/// </summary>
	public static api_RemoveRedis Sunny_RemoveRedis = Marshal.GetDelegateForFunctionPointer<api_RemoveRedis>(GetFunction("RemoveRedis"));

	/// <summary>
	/// Sunny_创建Redis。
	/// </summary>
	public static api_CreateRedis Sunny_CreateRedis = Marshal.GetDelegateForFunctionPointer<api_CreateRedis>(GetFunction("CreateRedis"));

	/// <summary>
	/// Sunny_获取报文数据。
	/// </summary>
	public static api_GetUdpData Sunny_GetUdpData = Marshal.GetDelegateForFunctionPointer<api_GetUdpData>(GetFunction("GetUdpData"));

	/// <summary>
	/// Sunny_设置报文数据。
	/// </summary>
	public static api_SetUdpData Sunny_SetUdpData = Marshal.GetDelegateForFunctionPointer<api_SetUdpData>(GetFunction("SetUdpData"));

	/// <summary>
	/// Sunny_报文发送到客户端。
	/// </summary>
	public static api_UdpSendToClient Sunny_UdpSendToClient = Marshal.GetDelegateForFunctionPointer<api_UdpSendToClient>(GetFunction("UdpSendToClient"));

	/// <summary>
	/// Sunny_报文发送到服务端。
	/// </summary>
	public static api_UdpSendToServer Sunny_UdpSendToServer = Marshal.GetDelegateForFunctionPointer<api_UdpSendToServer>(GetFunction("UdpSendToServer"));

	/// <summary>
	/// Sunny_空闲。
	/// </summary>
	public static api_Free Sunny_Free = Marshal.GetDelegateForFunctionPointer<api_Free>(GetFunction("Free"));

	/// <summary>
	/// Sunny_获取Sunny版本。
	/// </summary>
	public static api_GetSunnyVersion Sunny_GetSunnyVersion = Marshal.GetDelegateForFunctionPointer<api_GetSunnyVersion>(GetFunction("GetSunnyVersion"));

	/// <summary>
	/// Sunny_SunnyNet获取Socket5用户。
	/// </summary>
	public static api_SunnyNetGetSocket5User Sunny_SunnyNetGetSocket5User = Marshal.GetDelegateForFunctionPointer<api_SunnyNetGetSocket5User>(GetFunction("SunnyNetGetSocket5User"));

	/// <summary>
	/// Sunny_设置CipherSuites。
	/// </summary>
	public static api_SetCipherSuites Sunny_SetCipherSuites = Marshal.GetDelegateForFunctionPointer<api_SetCipherSuites>(GetFunction("SetCipherSuites"));

	/// <summary>
	/// Sunny_HTTP设置RandomTLS。
	/// </summary>
	public static api_HTTPSetRandomTLS Sunny_HTTPSetRandomTLS = Marshal.GetDelegateForFunctionPointer<api_HTTPSetRandomTLS>(GetFunction("HTTPSetRandomTLS"));

	/// <summary>
	/// Sunny_HTTP获取RequestHeader。
	/// </summary>
	public static api_HTTPGetRequestHeader Sunny_HTTPGetRequestHeader = Marshal.GetDelegateForFunctionPointer<api_HTTPGetRequestHeader>(GetFunction("HTTPGetRequestHeader"));

	/// <summary>
	/// Sunny_HTTP设置H2配置。
	/// </summary>
	public static api_HTTPSetH2Config Sunny_HTTPSetH2Config = Marshal.GetDelegateForFunctionPointer<api_HTTPSetH2Config>(GetFunction("HTTPSetH2Config"));

	/// <summary>
	/// Sunny_设置Dns服务端。
	/// </summary>
	public static api_SetDnsServer Sunny_SetDnsServer = Marshal.GetDelegateForFunctionPointer<api_SetDnsServer>(GetFunction("SetDnsServer"));

	/// <summary>
	/// Sunny_设置RandomTLS。
	/// </summary>
	public static api_SetRandomTLS Sunny_SetRandomTLS = Marshal.GetDelegateForFunctionPointer<api_SetRandomTLS>(GetFunction("SetRandomTLS"));

	/// <summary>
	/// Sunny_禁用UDP。
	/// </summary>
	public static api_DisableUDP Sunny_DisableUDP = Marshal.GetDelegateForFunctionPointer<api_DisableUDP>(GetFunction("DisableUDP"));

	/// <summary>
	/// Sunny_禁用TCP。
	/// </summary>
	public static api_DisableTCP Sunny_DisableTCP = Marshal.GetDelegateForFunctionPointer<api_DisableTCP>(GetFunction("DisableTCP"));

	/// <summary>
	/// Sunny_设置Script页。
	/// </summary>
	public static api_SetScriptPage Sunny_SetScriptPage = Marshal.GetDelegateForFunctionPointer<api_SetScriptPage>(GetFunction("SetScriptPage"));

	/// <summary>
	/// Sunny_设置Script代码。
	/// </summary>
	public static api_SetScriptCode Sunny_SetScriptCode = Marshal.GetDelegateForFunctionPointer<api_SetScriptCode>(GetFunction("SetScriptCode"));

	/// <summary>
	/// Sunny_设置HTTPRequest最大更新Length。
	/// </summary>
	public static api_SetHTTPRequestMaxUpdateLength Sunny_SetHTTPRequestMaxUpdateLength = Marshal.GetDelegateForFunctionPointer<api_SetHTTPRequestMaxUpdateLength>(GetFunction("SetHTTPRequestMaxUpdateLength"));

	/// <summary>
	/// Sunny_设置ScriptCall。
	/// </summary>
	public static api_SetScriptCall Sunny_SetScriptCall = Marshal.GetDelegateForFunctionPointer<api_SetScriptCall>(GetFunction("SetScriptCall"));

	/// <summary>
	/// Sunny_设置输出RouterIP。
	/// </summary>
	public static api_SetOutRouterIP Sunny_SetOutRouterIP = Marshal.GetDelegateForFunctionPointer<api_SetOutRouterIP>(GetFunction("SetOutRouterIP"));

	/// <summary>
	/// Sunny_Request设置输出RouterIP。
	/// </summary>
	public static api_RequestSetOutRouterIP Sunny_RequestSetOutRouterIP = Marshal.GetDelegateForFunctionPointer<api_RequestSetOutRouterIP>(GetFunction("RequestSetOutRouterIP"));

	/// <summary>
	/// Sunny_HTTP设置输出RouterIP。
	/// </summary>
	public static api_HTTPSetOutRouterIP Sunny_HTTPSetOutRouterIP = Marshal.GetDelegateForFunctionPointer<api_HTTPSetOutRouterIP>(GetFunction("HTTPSetOutRouterIP"));

	/// <summary>
	/// 加载Library。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr LoadLibrary(string lpFileName);

	/// <summary>
	/// 获取Proc基址。
	/// </summary>
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	/// <summary>
	/// 获取函数。
	/// </summary>
	private static IntPtr GetFunction(string func)
	{
		if (Handle == IntPtr.Zero)
		{
			throw new Exception("载入 SunnyNet Library 失败");
		}
		IntPtr procAddress = GetProcAddress(Handle, func);
		if (procAddress == IntPtr.Zero)
		{
			throw new Exception("无法从 SunnyNet Library 找到方法函数 " + func);
		}
		return procAddress;
	}
}
