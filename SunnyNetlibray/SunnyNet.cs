using System;
using System.Runtime.InteropServices;
using SunnyNetlibray.Event;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// SunnyNet 网络库核心类
/// 提供网络数据包捕获、代理、HTTP/TCP/UDP/WebSocket 事件处理等功能
/// </summary>
public class SunnyNet
{
	/// <summary>
	/// HTTP 回调委托
	/// </summary>
	private delegate void NetHttpCallback(IntPtr sunnyContext, IntPtr uniqueId, IntPtr messageId, IntPtr eventType, IntPtr method, IntPtr url, IntPtr error, IntPtr pid);

	/// <summary>
	/// TCP 回调委托
	/// </summary>
	private delegate void NetTcpCallback(IntPtr sunnyContext, IntPtr localAddr, IntPtr remoteAddr, IntPtr eventType, IntPtr messageId, IntPtr data, IntPtr dataLen, IntPtr theologyId, IntPtr pid);

	/// <summary>
	/// UDP 回调委托
	/// </summary>
	private delegate void NetUDPCallback(IntPtr sunnyContext, IntPtr localAddr, IntPtr remoteAddr, IntPtr eventType, IntPtr messageId, IntPtr theologyId, IntPtr pid);

	/// <summary>
	/// WebSocket 回调委托
	/// </summary>
	private delegate void NetWebsockCallback(IntPtr sunnyContext, IntPtr uniqueId, IntPtr messageId, IntPtr eventType, IntPtr method, IntPtr url, IntPtr pid, IntPtr wsMessageType);

	/// <summary>
	/// 脚本保存回调委托
	/// </summary>
	private delegate void NetScriptSaveCallback(IntPtr sunnyContext, IntPtr ScriptCode, IntPtr ScriptLen);

	/// <summary>
	/// 脚本日志回调委托
	/// </summary>
	private delegate void NetScriptLogCallback(IntPtr sunnyContext, IntPtr Log);

	/// <summary>
	/// 内部回调接口实例
	/// </summary>
	private SunnyNetlibray.Internal.SunnyNet _callback;

	/// <summary>
	/// HTTP 回调委托实例
	/// </summary>
	private NetHttpCallback _httpCallback;

	/// <summary>
	/// TCP 回调委托实例
	/// </summary>
	private NetTcpCallback _tcpCallback;

	/// <summary>
	/// UDP 回调委托实例
	/// </summary>
	private NetUDPCallback _udpCallback;

	/// <summary>
	/// WebSocket 回调委托实例
	/// </summary>
	private NetWebsockCallback _websocketCallback;

	/// <summary>
	/// 脚本保存回调委托实例
	/// </summary>
	private NetScriptSaveCallback _scriptSaveCallback;

	/// <summary>
	/// 脚本日志回调委托实例
	/// </summary>
	private NetScriptLogCallback _scriptLogCallback;

	/// <summary>
	/// SunnyNet 上下文句柄
	/// </summary>
	private long _sunnyNetContext;

	/// <summary>
	/// 获取 SunnyNet 版本号
	/// </summary>
	/// <returns>版本号字符串</returns>
	public static string Version()
	{
		return Bridge.GetSunnyVersion();
	}

	/// <summary>
	/// 默认 TCP 回调处理
	/// 将原生回调参数转换为 TCPEvent 对象并调用用户回调
	/// </summary>
	private void DefaultNetTcpCallback(IntPtr sunnyContext, IntPtr localAddr, IntPtr remoteAddr, IntPtr eventType, IntPtr messageId, IntPtr data, IntPtr dataLen, IntPtr theologyId, IntPtr pid)
	{
		if (_callback != null)
		{
			TCPEvent conn = new TCPEvent(sunnyContext, Tool.PtrToString(localAddr), Tool.PtrToString(remoteAddr), eventType, messageId, Tool.PtrToBytes(data, (int)dataLen.ToInt64()), theologyId, pid);
			_callback.OnTcpCallback(conn);
		}
	}

	/// <summary>
	/// 默认 UDP 回调处理
	/// 将原生回调参数转换为 UDPEvent 对象并调用用户回调
	/// </summary>
	private void DefaultNetUDPCallback(IntPtr sunnyContext, IntPtr localAddr, IntPtr remoteAddr, IntPtr eventType, IntPtr messageId, IntPtr theologyId, IntPtr pid)
	{
		if (_callback != null)
		{
			UDPEvent conn = new UDPEvent(sunnyContext, Tool.PtrToString(localAddr), Tool.PtrToString(remoteAddr), eventType, messageId, theologyId, pid);
			_callback.OnUdpCallback(conn);
		}
	}

	/// <summary>
	/// 默认 WebSocket 回调处理
	/// 将原生回调参数转换为 WebSocketEvent 对象并调用用户回调
	/// </summary>
	private void DefaultNetWebsocketCallback(IntPtr sunnyContext, IntPtr theologyId, IntPtr messageId, IntPtr eventType, IntPtr method, IntPtr url, IntPtr pid, IntPtr wsMessageType)
	{
		if (_callback != null)
		{
			WebSocketEvent conn = new WebSocketEvent(sunnyContext, theologyId, messageId, eventType, Tool.PtrToString(method), Tool.PtrToString(url), pid, wsMessageType);
			_callback.OnWebSocketCallback(conn);
		}
	}

	/// <summary>
	/// 默认 HTTP 回调处理
	/// 将原生回调参数转换为 HTTPEvent 对象并调用用户回调
	/// </summary>
	private void DefaultNetHttpCallback(IntPtr sunnyContext, IntPtr theologyId, IntPtr messageId, IntPtr eventType, IntPtr method, IntPtr url, IntPtr error, IntPtr pid)
	{
		if (_callback != null)
		{
			HTTPEvent conn = new HTTPEvent(sunnyContext, theologyId, messageId, eventType, Tool.PtrToString(method), Tool.PtrToString(url), Tool.PtrToString(error), pid);
			_callback.OnHttpCallback(conn);
		}
	}

	/// <summary>
	/// 默认脚本日志回调处理
	/// 将原生日志数据转换为 EventValue 对象并调用用户回调
	/// </summary>
	private void DefaultNetScriptLogCallback(IntPtr sunnyContext, IntPtr Log)
	{
		if (_callback != null)
		{
			EventValue logInfo = new EventValue(Tool.PtrToBytes(Log, -1L));
			_callback.OnScriptLogCallback(sunnyContext.ToInt64(), logInfo);
		}
	}

	/// <summary>
	/// 默认脚本保存回调处理
	/// 将原生脚本代码转换为 EventValue 对象并调用用户回调
	/// </summary>
	private void DefaultNetScriptSaveCallback(IntPtr sunnyContext, IntPtr ScriptCode, IntPtr ScriptLen)
	{
		if (_callback != null)
		{
			EventValue scriptCode = new EventValue(Tool.PtrToBytes(ScriptCode, ScriptLen.ToInt64()));
			_callback.OnScriptCodeSaveCallback(sunnyContext.ToInt64(), scriptCode);
		}
	}

	/// <summary>
	/// 构造函数
	/// 创建 SunnyNet 实例并初始化上下文
	/// </summary>
	public SunnyNet()
	{
		_sunnyNetContext = Bridge.CreateSunnyNet();
	}

	/// <summary>
	/// 析构函数
	/// 释放 SunnyNet 上下文资源
	/// </summary>
	~SunnyNet()
	{
		Bridge.ReleaseSunnyNet(_sunnyNetContext);
	}

	/// <summary>
	/// 导出证书
	/// </summary>
	/// <returns>证书字符串</returns>
	public string ExportCertificate()
	{
		return Bridge.ExportCert(_sunnyNetContext);
	}

	/// <summary>
	/// 设置是否强制使用 TCP
	/// </summary>
	/// <param name="open">是否强制使用 TCP</param>
	public void MustTcp(bool open)
	{
		Bridge.SunnyNetMustTcp(_sunnyNetContext, open);
	}

	/// <summary>
	/// 设置出口路由 IP
	/// </summary>
	/// <param name="ip">IP 地址</param>
	public void SetOutRouterIP(string ip)
	{
		Bridge.SetOutRouterIP(_sunnyNetContext, ip);
	}

	/// <summary>
	/// 启用认证模式（Socks5 用户验证）
	/// </summary>
	/// <param name="open">是否启用</param>
	public void EnableAuthenticationMode(bool open)
	{
		Bridge.SunnyNetVerifyUser(_sunnyNetContext, open);
	}

	/// <summary>
	/// 添加认证用户
	/// </summary>
	/// <param name="user">用户名</param>
	/// <param name="pass">密码</param>
	/// <returns>是否成功</returns>
	public bool AddUserToAuthenticationMode(string user, string pass)
	{
		return Bridge.SunnyNetSocket5AddUser(_sunnyNetContext, user, pass);
	}

	/// <summary>
	/// 移除认证用户
	/// </summary>
	/// <param name="user">用户名</param>
	/// <returns>是否成功</returns>
	public bool RemoveUserFromAuthenticationMode(string user)
	{
		return Bridge.SunnyNetSocket5DelUser(_sunnyNetContext, user);
	}

	/// <summary>
	/// 绑定回调接口
	/// 注册各种网络事件（HTTP、TCP、UDP、WebSocket、脚本）的回调处理
	/// </summary>
	/// <param name="callback">回调接口实例，如果为 null 则使用默认回调</param>
	/// <returns>是否绑定成功</returns>
	public bool BindCallback(SunnyNetlibray.Internal.SunnyNet callback = null)
	{
		// 初始化默认回调委托
		_httpCallback = DefaultNetHttpCallback;
		_tcpCallback = DefaultNetTcpCallback;
		_websocketCallback = DefaultNetWebsocketCallback;
		_udpCallback = DefaultNetUDPCallback;
		_scriptLogCallback = DefaultNetScriptLogCallback;
		_scriptSaveCallback = DefaultNetScriptSaveCallback;
		// 将委托转换为函数指针（用于 P/Invoke）
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(_tcpCallback);
		IntPtr functionPointerForDelegate2 = Marshal.GetFunctionPointerForDelegate(_httpCallback);
		IntPtr functionPointerForDelegate3 = Marshal.GetFunctionPointerForDelegate(_websocketCallback);
		IntPtr functionPointerForDelegate4 = Marshal.GetFunctionPointerForDelegate(_udpCallback);
		IntPtr functionPointerForDelegate5 = Marshal.GetFunctionPointerForDelegate(_scriptLogCallback);
		IntPtr functionPointerForDelegate6 = Marshal.GetFunctionPointerForDelegate(_scriptSaveCallback);
		_callback = callback;
		// 设置所有回调函数指针
		return Bridge.SunnyNetSetCallback(_sunnyNetContext, functionPointerForDelegate2, functionPointerForDelegate, functionPointerForDelegate3, functionPointerForDelegate4, functionPointerForDelegate5, functionPointerForDelegate6);
	}

	/// <summary>
	/// 绑定监听端口
	/// </summary>
	/// <param name="port">端口号</param>
	/// <returns>是否绑定成功</returns>
	public bool BindPort(int port)
	{
		return Bridge.SunnyNetSetPort(_sunnyNetContext, port);
	}

	/// <summary>
	/// 禁用 TCP 请求（未实现）
	/// </summary>
	/// <param name="disable">是否禁用</param>
	/// <returns>抛出 NotImplementedException</returns>
	public bool DisableTcpRequests(bool disable)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// 启用随机 TLS 指纹（未实现）
	/// </summary>
	/// <param name="open">是否启用</param>
	/// <returns>抛出 NotImplementedException</returns>
	public bool EnableRandomTLSFingerprinting(bool open)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// 获取 SunnyNet 上下文句柄
	/// </summary>
	/// <returns>上下文句柄</returns>
	public long GetSunnyNetContext()
	{
		return _sunnyNetContext;
	}

	/// <summary>
	/// 启动 SunnyNet
	/// </summary>
	/// <returns>是否启动成功</returns>
	public bool Start()
	{
		return Bridge.SunnyNetStart(_sunnyNetContext);
	}

	/// <summary>
	/// 取消 IE 代理设置
	/// </summary>
	/// <returns>是否成功</returns>
	public bool CancelIEProxy()
	{
		return Bridge.CancelIEProxy(_sunnyNetContext);
	}

	/// <summary>
	/// 设置 IE 代理
	/// </summary>
	/// <returns>是否成功</returns>
	public bool SetIEProxy()
	{
		return Bridge.SetIeProxy(_sunnyNetContext);
	}

	/// <summary>
	/// 停止 SunnyNet
	/// 取消 IE 代理并关闭网络捕获
	/// </summary>
	/// <returns>是否停止成功</returns>
	public bool Stop()
	{
		CancelIEProxy();
		return Bridge.SunnyNetClose(_sunnyNetContext);
	}

	/// <summary>
	/// 设置自定义 CA 证书
	/// </summary>
	/// <param name="cert">证书管理器实例</param>
	/// <returns>是否设置成功</returns>
	public bool SetCustomCACertificate(CertManager cert)
	{
		return Bridge.SunnyNetSetCert(_sunnyNetContext, cert);
	}

	/// <summary>
	/// 安装证书到系统存储
	/// </summary>
	/// <returns>是否安装成功（已存在也返回 true）</returns>
	public bool InstallCertificate()
	{
		string text = Bridge.SunnyNetInstallCert(_sunnyNetContext);
		// 检查安装结果：成功添加到存储或已经在存储中
		if (!text.Contains("添加到存储"))
		{
			return text.Contains("已经在存储中");
		}
		return true;
	}

	/// <summary>
	/// 获取错误信息
	/// </summary>
	/// <returns>错误信息字符串</returns>
	public string GetError()
	{
		return Bridge.SunnyNetError(_sunnyNetContext);
	}

	/// <summary>
	/// 设置全局代理
	/// </summary>
	/// <param name="proxyAddress">代理地址（格式：IP:Port）</param>
	/// <param name="outTime">超时时间（毫秒），默认 30000</param>
	/// <returns>是否设置成功</returns>
	public bool SetGlobalProxy(string proxyAddress, int outTime = 30000)
	{
		return Bridge.SetGlobalProxy(_sunnyNetContext, proxyAddress, outTime);
	}

	/// <summary>
	/// 取消全局代理
	/// 通过设置空代理地址来取消
	/// </summary>
	public void CancelGlobalProxy()
	{
		SetGlobalProxy("");
	}

	/// <summary>
	/// 设置全局代理使用规则（正则表达式）
	/// </summary>
	/// <param name="regexp">正则表达式规则</param>
	/// <returns>是否设置成功</returns>
	public bool SetGlobalProxyUsageRule(string regexp)
	{
		return Bridge.CompileProxyRegexp(_sunnyNetContext, regexp);
	}

	/// <summary>
	/// 设置 DNS 服务器
	/// </summary>
	/// <param name="regexp">DNS 服务器地址或规则</param>
	public void SetDnsServer(string regexp)
	{
		Bridge.SetDnsServer(regexp);
	}

	/// <summary>
	/// 设置随机 JA3 指纹
	/// </summary>
	/// <param name="random">是否随机</param>
	/// <returns>是否设置成功</returns>
	public bool RandomJa3(bool random)
	{
		return Bridge.SetRandomTLS(_sunnyNetContext, random);
	}

	/// <summary>
	/// 禁用 UDP 协议
	/// </summary>
	/// <param name="disable">是否禁用</param>
	/// <returns>是否设置成功</returns>
	public bool DisableUDP(bool disable)
	{
		return Bridge.DisableUDP(_sunnyNetContext, disable);
	}

	/// <summary>
	/// 禁用 TCP 协议
	/// </summary>
	/// <param name="disable">是否禁用</param>
	/// <returns>是否设置成功</returns>
	public bool DisableTCP(bool disable)
	{
		return Bridge.DisableTCP(_sunnyNetContext, disable);
	}

	/// <summary>
	/// 检查是否支持脚本代码
	/// </summary>
	/// <returns>是否支持</returns>
	public bool IsScriptCodeSupported()
	{
		return !SetScriptPage("").Equals("no", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>
	/// 设置脚本页面路径
	/// </summary>
	/// <param name="pagePath">脚本页面文件路径</param>
	/// <returns>设置结果</returns>
	public string SetScriptPage(string pagePath)
	{
		return Bridge.SetScriptPage(_sunnyNetContext, pagePath);
	}

	/// <summary>
	/// 设置脚本代码
	/// </summary>
	/// <param name="code">脚本代码内容</param>
	/// <param name="encoding">编码格式，默认 UTF-8</param>
	/// <returns>设置结果</returns>
	public string SetScriptCode(string code, string encoding = "UTF-8")
	{
		return Bridge.SetScriptCode(_sunnyNetContext, code, encoding);
	}

	/// <summary>
	/// 设置 HTTP 请求最大更新长度（静态方法）
	/// </summary>
	/// <param name="sunnyContext">SunnyNet 上下文句柄</param>
	/// <param name="maxLength">最大长度</param>
	/// <returns>是否设置成功</returns>
	public static bool SetHTTPRequestMaxUpdateLength(long sunnyContext, long maxLength)
	{
		return Bridge.SetHTTPRequestMaxUpdateLength(sunnyContext, maxLength);
	}

	/// <summary>
	/// 添加 HTTP 证书（静态方法）
	/// </summary>
	/// <param name="host">主机名</param>
	/// <param name="cert">证书管理器实例</param>
	/// <param name="rules">规则</param>
	/// <returns>是否添加成功</returns>
	public static bool AddHttpCertificate(string host, CertManager cert, int rules)
	{
		return Bridge.AddHttpCertificate(host, cert, rules);
	}

	/// <summary>
	/// 删除 HTTP 证书（静态方法）
	/// </summary>
	/// <param name="host">主机名</param>
	public static void DelHttpCertificate(string host)
	{
		Bridge.DelHttpCertificate(host);
	}

	/// <summary>
	/// 设置强制 TCP 规则（正则表达式）
	/// </summary>
	/// <param name="rule">正则表达式规则</param>
	/// <param name="rulesAllow">是否允许规则，默认 false</param>
	/// <returns>是否设置成功</returns>
	public bool SetMustTcpRule(string rule, bool rulesAllow = false)
	{
		return Bridge.SetMustTcpRegexp(_sunnyNetContext, rule, rulesAllow);
	}

	/// <summary>
	/// 加载驱动
	/// </summary>
	/// <param name="isNFAPI">是否使用 NFAPI（NetFilter API）</param>
	/// <returns>是否加载成功</returns>
	public bool LoadDriver(bool isNFAPI)
	{
		return Bridge.OpenDrive(_sunnyNetContext, isNFAPI);
	}

	/// <summary>
	/// 卸载驱动
	/// </summary>
	public void UnDriver()
	{
		Bridge.UnDrive(_sunnyNetContext);
	}

	/// <summary>
	/// 添加进程名称到监控列表
	/// </summary>
	/// <param name="processName">进程名称</param>
	public void AddProcessName(string processName)
	{
		Bridge.ProcessAddName(_sunnyNetContext, processName);
	}

	/// <summary>
	/// 添加进程 ID 到监控列表
	/// </summary>
	/// <param name="processPid">进程 ID</param>
	public void AddProcessPid(int processPid)
	{
		Bridge.ProcessAddPid(_sunnyNetContext, processPid);
	}

	/// <summary>
	/// 从监控列表移除进程 ID
	/// </summary>
	/// <param name="processPid">进程 ID</param>
	public void RemoveProcessPid(int processPid)
	{
		Bridge.ProcessDelPid(_sunnyNetContext, processPid);
	}

	/// <summary>
	/// 设置是否捕获所有进程
	/// </summary>
	/// <param name="enable">是否启用</param>
	/// <param name="stopNet">是否停止网络</param>
	public void SetCaptureAnyProcess(bool enable, bool stopNet)
	{
		Bridge.ProcessALLName(_sunnyNetContext, enable, stopNet);
	}

	/// <summary>
	/// 从监控列表移除进程名称
	/// </summary>
	/// <param name="processName">进程名称</param>
	public void RemoveProcessName(string processName)
	{
		Bridge.ProcessDelName(_sunnyNetContext, processName);
	}

	/// <summary>
	/// 移除所有监控的进程
	/// </summary>
	public void RemoveAllProcesses()
	{
		Bridge.ProcessCancelAll(_sunnyNetContext);
	}
}
