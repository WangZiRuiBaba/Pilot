using System;
using System.Runtime.InteropServices;
using System.Text;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// QP Native 接口封装类（静态类）
/// 封装 QP 原生 DLL 的所有函数调用，提供类型安全的委托封装
/// </summary>
public static class QPNative
{
	/// <summary>
	/// 从资源加载 DLL 的委托
	/// </summary>
	/// <param name="pDllData">DLL 数据指针</param>
	/// <param name="dwDllSize">DLL 大小</param>
	/// <returns>是否成功</returns>
	public delegate bool FnLoadDllFromRes(ref IntPtr pDllData, ref uint dwDllSize);

    #region QP 函数委托定义


    /// <summary>
    /// QP 初始化委托
    /// </summary>
    /// <param name="ip">服务器IP地址</param>
    /// <param name="port">服务器端口</param>
    /// <param name="soft">软件名称</param>
    /// <param name="version">版本号</param>
    /// <param name="commKey">通信密钥</param>
    /// <returns>是否成功</returns>
    private delegate bool QPInitDelegate(string ip, ushort port, string soft, string version, int commKey);

	/// <summary>
	/// QP获取BulletinDelegate。
	/// </summary>
	private delegate bool QPGetBulletinDelegate(out IntPtr ppbuf);

	/// <summary>
	/// QP空闲Delegate。
	/// </summary>
	private delegate void QPFreeDelegate(IntPtr p);

	/// <summary>
	/// QP设置机器FeatureDelegate。
	/// </summary>
	private delegate void QPSetMachineFeatureDelegate(string pFeature, int len);

	/// <summary>
	/// QP获取上次错误字符串Delegate。
	/// </summary>
	private delegate IntPtr QPGetLastErrorStringDelegate();

	/// <summary>
	/// QP获取上次错误代码Delegate。
	/// </summary>
	private delegate int QPGetLastErrorCodeDelegate();

	/// <summary>
	/// QP按键登录Delegate。
	/// </summary>
	private delegate bool QPKeyLoginDelegate(string pKey);

	/// <summary>
	/// QP获取版本Delegate。
	/// </summary>
	private delegate bool QPGetVersionDelegate(out IntPtr ppVersion, out IntPtr ppUpdateAddress, out IntPtr ppUpdateContent, out bool pbForceUpdating, out bool pbSoftStop);

	/// <summary>
	/// QP获取登录数据Delegate。
	/// </summary>
	/// <param name="code">对象或注入返回码。</param>
	private delegate IntPtr QPGetLoginDataDelegate(int code);

	/// <summary>
	/// QP获取HearBeat配置Delegate。
	/// </summary>
	private delegate bool QPGetHearBeatConfigDelegate(out bool pbStart, out bool pbAutoExit, out int pHearMs);

	/// <summary>
	/// Q疲劳ocalExpVerifyDelegate。
	/// </summary>
	private delegate void QPLocalExpVerifyDelegate();

	/// <summary>
	/// QP发送HearBeatDelegate。
	/// </summary>
	private delegate bool QPSendHearBeatDelegate();

	/// <summary>
	/// QP到整数Delegate。
	/// </summary>
	private delegate int QPToIntDelegate(string p);

	/// <summary>
	/// QPUn绑定Delegate。
	/// </summary>
	private delegate bool QPUnBindDelegate(string userorkey, bool unbindMode, out int unbindSubTime, out int surplusUnbindNumber, out IntPtr oldExpTime, out IntPtr newExpTime, out IntPtr oldSurplusTime, out IntPtr newSurplusTime);

	/// <summary>
	/// QP查询按键信息Delegate。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	private delegate bool QPQueryKeyInfoDelegate(string key, out int statuscode, out IntPtr exptime, out IntPtr surplusTime, out int keyTime, out int timeType);

	/// <summary>
	/// QP获取服务端时间Delegate。
	/// </summary>
	private delegate IntPtr QPGetServerTimeDelegate();

	/// <summary>
	/// QP用户登录Delegate。
	/// </summary>
	private delegate bool QPUserLoginDelegate(string user, string pass);

	/// <summary>
	/// QP用户注册Delegate。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	private delegate bool QPUserRegisterDelegate(string user, string pass, string key, string em, string superPass, string bindInfo, out IntPtr surplusTime);

	/// <summary>
	/// QP用户设置通过Delegate。
	/// </summary>
	private delegate bool QPUserSetPassDelegate(string user, string superPass, string newPass);

	/// <summary>
	/// QP用户PayDelegate。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	private delegate bool QPUserPayDelegate(string user, string key);

	/// <summary>
	/// QP用户查询信息Delegate。
	/// </summary>
	private delegate bool QPUserQueryInfoDelegate(string user, out int statusCode, out IntPtr expTime, out IntPtr surplusTime);

	/// <summary>
	/// QP获取虚拟地址rsDelegate。
	/// </summary>
	/// <param name="name">名称。</param>
	private delegate bool QPGetVarsDelegate(string name, out IntPtr val);

	/// <summary>
	/// QP获取点NumberDelegate。
	/// </summary>
	private delegate bool QPGetPointNumberDelegate(out int surplusPoints);

	/// <summary>
	/// QPDeduct点sDelegate。
	/// </summary>
	private delegate int QPDeductPointsDelegate(int deductPoints, out int surplusPoints);

	/// <summary>
	/// Q疲劳eave登录Delegate。
	/// </summary>
	private delegate bool QPLeaveLoginDelegate();

	/// <summary>
	/// QPCall远程JSDelegate。
	/// </summary>
	private delegate IntPtr QPCallRemoteJSDelegate(string jsCmd);

	/// <summary>
	/// QPCloudCalcDelegate。
	/// </summary>
	private delegate bool QPCloudCalcDelegate(string cmd_string, string cmd_bytes, int cmd_bytes_len, int sign, int cloudMode, out IntPtr result_string, out IntPtr result_bytes, out int result_bytes_len);

	/// <summary>
	/// QPCalcVMProtectSerialDelegate。
	/// </summary>
	private delegate bool QPCalcVMProtectSerialDelegate(string product, string machineId, out IntPtr serial);

	/// <summary>
	/// QPRef远程文件Delegate。
	/// </summary>
	private delegate bool QPRefRemoteFileDelegate();

	/// <summary>
	/// QP按下远程文件Delegate。
	/// </summary>
	private delegate bool QPDownRemoteFileDelegate(string fname, out IntPtr fdata, out int len);

	/// <summary>
	/// QP获取虚拟地址rDelegate。
	/// </summary>
	private delegate bool QPGetVarDelegate(out IntPtr val);

	/// <summary>
	/// QP获取状态冷却elegate。
	/// </summary>
	private delegate IntPtr QPGetStatusCDelegate(int nIdx);

	/// <summary>
	/// QP获取时间冷却elegate。
	/// </summary>
	private delegate IntPtr QPGetTimeCDelegate(int nIdx);

	/// <summary>
	/// Sec到DayDelegate。
	/// </summary>
	private delegate IntPtr SecToDayDelegate(double s);

	/// <summary>
	/// Cmp时间Delegate。
	/// </summary>
	private delegate bool CmpTimeDelegate(string t1, string t2);

	/// <summary>
	/// Sec到Day用于时间整数er用于SecDelegate。
	/// </summary>
	private delegate IntPtr SecToDayForTimeInterForSecDelegate(string t1, string t2);

	/// <summary>
	/// DLL 模块句柄
	/// </summary>
	public static IntPtr _dllHandle = IntPtr.Zero;

	/// <summary>
	/// 是否已初始化
	/// </summary>
	private static bool _isInitialized = false;

	/// <summary>
	/// QP初始化。
	/// </summary>
	private static QPInitDelegate _QPInit;

	/// <summary>
	/// QP获取Bulletin。
	/// </summary>
	private static QPGetBulletinDelegate _QPGetBulletin;

	/// <summary>
	/// QP空闲。
	/// </summary>
	private static QPFreeDelegate _QPFree;

	/// <summary>
	/// QP设置机器Feature。
	/// </summary>
	private static QPSetMachineFeatureDelegate _QPSetMachineFeature;

	/// <summary>
	/// QP获取上次错误字符串。
	/// </summary>
	private static QPGetLastErrorStringDelegate _QPGetLastErrorString;

	/// <summary>
	/// QP获取上次错误代码。
	/// </summary>
	private static QPGetLastErrorCodeDelegate _QPGetLastErrorCode;

	/// <summary>
	/// QP按键登录。
	/// </summary>
	private static QPKeyLoginDelegate _QPKeyLogin;

	/// <summary>
	/// QP获取版本。
	/// </summary>
	private static QPGetVersionDelegate _QPGetVersion;

	/// <summary>
	/// QP获取登录数据。
	/// </summary>
	private static QPGetLoginDataDelegate _QPGetLoginData;

	/// <summary>
	/// QP获取HearBeat配置。
	/// </summary>
	private static QPGetHearBeatConfigDelegate _QPGetHearBeatConfig;

	/// <summary>
	/// Q疲劳ocalExpVerify。
	/// </summary>
	private static QPLocalExpVerifyDelegate _QPLocalExpVerify;

	/// <summary>
	/// QP发送HearBeat。
	/// </summary>
	private static QPSendHearBeatDelegate _QPSendHearBeat;

	/// <summary>
	/// QP到整数。
	/// </summary>
	private static QPToIntDelegate _QPToInt;

	/// <summary>
	/// QPUn绑定。
	/// </summary>
	private static QPUnBindDelegate _QPUnBind;

	/// <summary>
	/// QP查询按键信息。
	/// </summary>
	private static QPQueryKeyInfoDelegate _QPQueryKeyInfo;

	/// <summary>
	/// QP获取服务端时间。
	/// </summary>
	private static QPGetServerTimeDelegate _QPGetServerTime;

	/// <summary>
	/// QP用户登录。
	/// </summary>
	private static QPUserLoginDelegate _QPUserLogin;

	/// <summary>
	/// QP用户注册。
	/// </summary>
	private static QPUserRegisterDelegate _QPUserRegister;

	/// <summary>
	/// QP用户设置通过。
	/// </summary>
	private static QPUserSetPassDelegate _QPUserSetPass;

	/// <summary>
	/// QP用户Pay。
	/// </summary>
	private static QPUserPayDelegate _QPUserPay;

	/// <summary>
	/// QP用户查询信息。
	/// </summary>
	private static QPUserQueryInfoDelegate _QPUserQueryInfo;

	/// <summary>
	/// QP获取虚拟地址rs。
	/// </summary>
	private static QPGetVarsDelegate _QPGetVars;

	/// <summary>
	/// QP获取点Number。
	/// </summary>
	private static QPGetPointNumberDelegate _QPGetPointNumber;

	/// <summary>
	/// QPDeduct点s。
	/// </summary>
	private static QPDeductPointsDelegate _QPDeductPoints;

	/// <summary>
	/// Q疲劳eave登录。
	/// </summary>
	private static QPLeaveLoginDelegate _QPLeaveLogin;

	/// <summary>
	/// QPCall远程JS。
	/// </summary>
	private static QPCallRemoteJSDelegate _QPCallRemoteJS;

	/// <summary>
	/// QPCloudCalc。
	/// </summary>
	private static QPCloudCalcDelegate _QPCloudCalc;

	/// <summary>
	/// QPCalcVMProtectSerial。
	/// </summary>
	private static QPCalcVMProtectSerialDelegate _QPCalcVMProtectSerial;

	/// <summary>
	/// QPRef远程文件。
	/// </summary>
	private static QPRefRemoteFileDelegate _QPRefRemoteFile;

	/// <summary>
	/// QP按下远程文件。
	/// </summary>
	private static QPDownRemoteFileDelegate _QPDownRemoteFile;

	/// <summary>
	/// QP获取虚拟地址r。
	/// </summary>
	private static QPGetVarDelegate _QPGetVar;

	/// <summary>
	/// QP获取状态C。
	/// </summary>
	private static QPGetStatusCDelegate _QPGetStatusC;

	/// <summary>
	/// QP获取时间C。
	/// </summary>
	private static QPGetTimeCDelegate _QPGetTimeC;

	/// <summary>
	/// Sec到Day。
	/// </summary>
	private static SecToDayDelegate _SecToDay;

	/// <summary>
	/// Cmp时间。
	/// </summary>
	private static CmpTimeDelegate _CmpTime;

	/// <summary>
	/// Sec到Day用于时间整数er用于Sec。
	/// </summary>
	private static SecToDayForTimeInterForSecDelegate _SecToDayForTimeInterForSec;

	/// <summary>
	/// 初始化 QP 模块
	/// 从 DLL 中获取所有函数地址并创建委托，必须在调用其他 QP 函数之前调用
	/// </summary>
	/// <returns>初始化是否成功</returns>
	/// <exception cref="Exception">当初始化失败时抛出异常</exception>
	public static bool Initialize()
	{
		if (_isInitialized)
		{
			return true;
		}
		try
		{
			// 从 DLL 中获取所有函数地址并创建委托
			_QPInit = GetDelegate<QPInitDelegate>("QPInit");
			_QPGetBulletin = GetDelegate<QPGetBulletinDelegate>("QPGetBulletin");
			_QPFree = GetDelegate<QPFreeDelegate>("QPFree");
			_QPSetMachineFeature = GetDelegate<QPSetMachineFeatureDelegate>("QPSetMachineFeature");
			_QPGetLastErrorString = GetDelegate<QPGetLastErrorStringDelegate>("QPGetLastErrorString");
			_QPGetLastErrorCode = GetDelegate<QPGetLastErrorCodeDelegate>("QPGetLastErrorCode");
			_QPKeyLogin = GetDelegate<QPKeyLoginDelegate>("QPKeyLogin");
			_QPGetVersion = GetDelegate<QPGetVersionDelegate>("QPGetVersion");
			_QPGetLoginData = GetDelegate<QPGetLoginDataDelegate>("QPGetLoginData");
			_QPGetHearBeatConfig = GetDelegate<QPGetHearBeatConfigDelegate>("QPGetHearBeatConfig");
			_QPLocalExpVerify = GetDelegate<QPLocalExpVerifyDelegate>("QPLocalExpVerify");
			_QPSendHearBeat = GetDelegate<QPSendHearBeatDelegate>("QPSendHearBeat");
			_QPToInt = GetDelegate<QPToIntDelegate>("QPToInt");
			_QPUnBind = GetDelegate<QPUnBindDelegate>("QPUnBind");
			_QPQueryKeyInfo = GetDelegate<QPQueryKeyInfoDelegate>("QPQueryKeyInfo");
			_QPGetServerTime = GetDelegate<QPGetServerTimeDelegate>("QPGetServerTime");
			_QPUserLogin = GetDelegate<QPUserLoginDelegate>("QPUserLogin");
			_QPUserRegister = GetDelegate<QPUserRegisterDelegate>("QPUserRegister");
			_QPUserSetPass = GetDelegate<QPUserSetPassDelegate>("QPUserSetPass");
			_QPUserPay = GetDelegate<QPUserPayDelegate>("QPUserPay");
			_QPUserQueryInfo = GetDelegate<QPUserQueryInfoDelegate>("QPUserQueryInfo");
			_QPGetVars = GetDelegate<QPGetVarsDelegate>("QPGetVars");
			_QPGetPointNumber = GetDelegate<QPGetPointNumberDelegate>("QPGetPointNumber");
			_QPDeductPoints = GetDelegate<QPDeductPointsDelegate>("QPDeductPoints");
			_QPLeaveLogin = GetDelegate<QPLeaveLoginDelegate>("QPLeaveLogin");
			_QPCallRemoteJS = GetDelegate<QPCallRemoteJSDelegate>("QPCallRemoteJS");
			_QPCloudCalc = GetDelegate<QPCloudCalcDelegate>("QPCloudCalc");
			_QPCalcVMProtectSerial = GetDelegate<QPCalcVMProtectSerialDelegate>("QPCalcVMProtectSerial");
			_QPRefRemoteFile = GetDelegate<QPRefRemoteFileDelegate>("QPRefRemoteFile");
			_QPDownRemoteFile = GetDelegate<QPDownRemoteFileDelegate>("QPDownRemoteFile");
			_QPGetVar = GetDelegate<QPGetVarDelegate>("QPGetVar");
			_QPGetStatusC = GetDelegate<QPGetStatusCDelegate>("QPGetStatusC");
			_QPGetTimeC = GetDelegate<QPGetTimeCDelegate>("QPGetTimeC");
			_SecToDay = GetDelegate<SecToDayDelegate>("SecToDay");
			_CmpTime = GetDelegate<CmpTimeDelegate>("CmpTime");
			_SecToDayForTimeInterForSec = GetDelegate<SecToDayForTimeInterForSecDelegate>("SecToDayForTimeInterForSec");
			_isInitialized = true;
			return true;
		}
		catch (Exception ex)
		{
			Cleanup();
			throw new Exception("初始化QP模块失败: " + ex.Message);
		}
	}

	/// <summary>
	/// 清理 QP 模块
	/// 释放 DLL 句柄并重置初始化状态
	/// </summary>
	public static void Cleanup()
	{
		if (_dllHandle != IntPtr.Zero)
		{
			MemoryDllLoader.FreeLibraryDLL(_dllHandle);
			_dllHandle = IntPtr.Zero;
		}
		_isInitialized = false;
	}

	/// <summary>
	/// 获取函数委托
	/// 从 DLL 中获取指定函数的地址并创建类型安全的委托
	/// </summary>
	/// <typeparam name="T">委托类型</typeparam>
	/// <param name="functionName">函数名</param>
	/// <returns>函数委托</returns>
	/// <exception cref="Exception">当无法获取函数地址时抛出异常</exception>
	private static T GetDelegate<T>(string functionName) where T : Delegate
	{
		IntPtr functionAddress = MemoryDllLoader.GetFunctionAddress(_dllHandle, functionName);
		if (functionAddress == IntPtr.Zero)
		{
			throw new Exception("无法获取函数 " + functionName + " 的地址");
		}
		return Marshal.GetDelegateForFunctionPointer<T>(functionAddress);
	}

	/// <summary>
	/// 登录。
	/// </summary>
	public static bool Login(string username, string password)
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			return _QPUserLogin(username, password);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 检查登录。
	/// </summary>
	public static bool CheckLogin()
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			return _QPUserLogin(string.Empty, string.Empty);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 获取上次错误。
	/// </summary>
	public static string GetLastError()
	{
		try
		{
			if (!_isInitialized)
			{
				return "QP模块未初始化";
			}
			IntPtr intPtr = _QPGetLastErrorString();
			return (intPtr != IntPtr.Zero) ? Marshal.PtrToStringAnsi(intPtr) : null;
		}
		catch (Exception ex)
		{
			return "获取错误信息失败: " + ex.Message;
		}
	}

	/// <summary>
	/// Fetch服务端虚拟地址r。
	/// </summary>
	/// <param name="name">名称。</param>
	public static string FetchServerVar(string name = "BaseAddress_0")
	{
		return GetVars(name) ?? string.Empty;
	}

	/// <summary>
	/// 获取虚拟地址rs。
	/// </summary>
	/// <param name="name">名称。</param>
	public static string GetVars(string name)
	{
		try
		{
			if (!_isInitialized)
			{
				return "QP模块未初始化";
			}
			IntPtr val;
			return _QPGetVars(name, out val) ? Marshal.PtrToStringAnsi(val) : null;
		}
		catch (Exception ex)
		{
			return "获取错误信息失败: " + ex.Message;
		}
	}

	/// <summary>
	/// Calculate。
	/// </summary>
	public static (string resultString, byte[] resultBytes) Calculate(string cmdString, string cmdBytes, int sign, int cloudMode)
	{
		if (!_isInitialized)
		{
			return (resultString: "QP模块未初始化", resultBytes: null);
		}
		IntPtr result_string = IntPtr.Zero;
		IntPtr result_bytes = IntPtr.Zero;
		int result_bytes_len = 0;
		try
		{
			if (!_QPCloudCalc(cmdString, cmdBytes, cmdBytes?.Length ?? 0, sign, cloudMode, out result_string, out result_bytes, out result_bytes_len))
			{
				return (resultString: null, resultBytes: null);
			}
			string item = Marshal.PtrToStringAnsi(result_string);
			byte[] array = null;
			if (result_bytes != IntPtr.Zero && result_bytes_len > 0)
			{
				array = new byte[result_bytes_len];
				Marshal.Copy(result_bytes, array, 0, result_bytes_len);
			}
			return (resultString: item, resultBytes: array);
		}
		catch (Exception ex)
		{
			return (resultString: "获取错误信息失败: " + ex.Message, resultBytes: null);
		}
	}

	/// <summary>
	/// 获取服务端时间。
	/// </summary>
	public static string GetServerTime()
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			IntPtr intPtr = _QPGetServerTime();
			return (intPtr != IntPtr.Zero) ? Marshal.PtrToStringAnsi(intPtr) : null;
		}
		catch (Exception ex)
		{
			return "获取服务器时间失败: " + ex.Message;
		}
	}

	/// <summary>
	/// 获取HearBeat配置。
	/// </summary>
	public static bool GetHearBeatConfig(out bool start, out bool autoExit, out int hearMs)
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			return _QPGetHearBeatConfig(out start, out autoExit, out hearMs);
		}
		catch (Exception)
		{
			start = false;
			autoExit = false;
			hearMs = 0;
			return false;
		}
	}

	/// <summary>
	/// 发送HearBeat。
	/// </summary>
	public static bool SendHearBeat()
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			return _QPSendHearBeat();
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// Leave登录。
	/// </summary>
	public static bool LeaveLogin()
	{
		try
		{
			if (!_isInitialized)
			{
				throw new Exception("QP模块未初始化");
			}
			return _QPLeaveLogin();
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// QP获取Bulletin。
	/// </summary>
	public static bool QPGetBulletin(out IntPtr ppbuf)
	{
		if (!_isInitialized)
		{
			ppbuf = IntPtr.Zero;
			return false;
		}
		return _QPGetBulletin(out ppbuf);
	}

	/// <summary>
	/// 获取最后错误字符串
	/// 获取 QP 操作的最后错误信息（ANSI 字符串指针）
	/// </summary>
	/// <returns>错误字符串指针，如果未初始化则返回 IntPtr.Zero（需要调用 QPFree 释放）</returns>
	public static IntPtr QPGetLastErrorString()
	{
		if (!_isInitialized)
		{
			return IntPtr.Zero;
		}
		return _QPGetLastErrorString();
	}

	/// <summary>
	/// QP空闲。
	/// </summary>
	public static void QPFree(IntPtr p)
	{
		if (p != IntPtr.Zero)
		{
			_QPFree(p);
		}
	}

	/// <summary>
	/// 初始化 QP 连接
	/// 连接到 QP 服务器并初始化通信
	/// </summary>
	/// <param name="ip">服务器IP地址</param>
	/// <param name="port">服务器端口</param>
	/// <param name="soft">软件名称</param>
	/// <param name="version">版本号</param>
	/// <param name="commKey">通信密钥</param>
	/// <returns>初始化是否成功</returns>
	public static bool QPInit(string ip, ushort port, string soft, string version, int commKey)
	{
		if (!_isInitialized)
		{
			return false;
		}
		return _QPInit(ip, port, soft, version, commKey);
	}

	/// <summary>
	/// 查询卡密信息
	/// 查询指定卡密的详细信息，包括状态、过期时间、剩余时间等
	/// </summary>
	/// <param name="key">卡密</param>
	/// <param name="statuscode">状态码（输出）</param>
	/// <param name="exptime">过期时间指针（输出，需要调用 QPFree 释放）</param>
	/// <param name="surplusTime">剩余时间指针（输出，需要调用 QPFree 释放）</param>
	/// <param name="keyTime">卡密时间（输出）</param>
	/// <param name="timeType">时间类型（输出）</param>
	/// <returns>查询是否成功</returns>
	public static bool QPQueryKeyInfo(string key, out int statuscode, out IntPtr exptime, out IntPtr surplusTime, out int keyTime, out int timeType)
	{
		if (!_isInitialized)
		{
			statuscode = 0;
			exptime = IntPtr.Zero;
			surplusTime = IntPtr.Zero;
			keyTime = 0;
			timeType = 0;
			return false;
		}
		return _QPQueryKeyInfo(key, out statuscode, out exptime, out surplusTime, out keyTime, out timeType);
	}

	/// <summary>
	/// QP获取状态C。
	/// </summary>
	public static IntPtr QPGetStatusC(int nIdx)
	{
		if (!_isInitialized)
		{
			return IntPtr.Zero;
		}
		return _QPGetStatusC(nIdx);
	}

	/// <summary>
	/// QP获取服务端时间。
	/// </summary>
	public static IntPtr QPGetServerTime()
	{
		if (!_isInitialized)
		{
			return IntPtr.Zero;
		}
		return _QPGetServerTime();
	}

	/// <summary>
	/// Cmp时间。
	/// </summary>
	public static bool CmpTime(string t1, string t2)
	{
		if (!_isInitialized)
		{
			return false;
		}
		return _CmpTime(t1, t2);
	}

	/// <summary>
	/// Sec到Day用于时间整数er用于Sec。
	/// </summary>
	public static IntPtr SecToDayForTimeInterForSec(string t1, string t2)
	{
		if (!_isInitialized)
		{
			return IntPtr.Zero;
		}
		return _SecToDayForTimeInterForSec(t1, t2);
	}

	/// <summary>
	/// QP获取时间C。
	/// </summary>
	public static IntPtr QPGetTimeC(int nIdx)
	{
		if (!_isInitialized)
		{
			return IntPtr.Zero;
		}
		return _QPGetTimeC(nIdx);
	}

	/// <summary>
	/// 卡密登录
	/// 使用卡密进行登录验证
	/// </summary>
	/// <param name="key">卡密</param>
	/// <returns>登录是否成功</returns>
	public static bool QPKeyLogin(string key)
	{
		if (!_isInitialized)
		{
			return false;
		}
		return _QPKeyLogin(key);
	}

	/// <summary>
	/// 本地过期验证
	/// 验证本地时间是否被篡改
	/// </summary>
	public static void QPLocalExpVerify()
	{
		if (_isInitialized)
		{
			_QPLocalExpVerify();
		}
	}

	/// <summary>
	/// 发送心跳
	/// 向服务器发送心跳包，保持连接活跃
	/// </summary>
	/// <returns>心跳是否成功</returns>
	public static bool QPSendHearBeat()
	{
		if (!_isInitialized)
		{
			return false;
		}
		return _QPSendHearBeat();
	}

	/// <summary>
	/// QP获取HearBeat配置。
	/// </summary>
	public static bool QPGetHearBeatConfig(out bool pbStart, out bool pbAutoExit, out int pHearMs)
	{
		if (!_isInitialized)
		{
			pbStart = false;
			pbAutoExit = false;
			pHearMs = 1000;
			return false;
		}
		return _QPGetHearBeatConfig(out pbStart, out pbAutoExit, out pHearMs);
	}

	/// <summary>
	/// QPUn绑定。
	/// </summary>
	public static bool QPUnBind(string userOrKey, bool unbindMode, out int unbindSubTime, out int surplusUnbindNumber, out IntPtr oldExpTime, out IntPtr newExpTime, out IntPtr oldSurplusTime, out IntPtr newSurplusTime)
	{
		if (!_isInitialized)
		{
			unbindSubTime = 0;
			surplusUnbindNumber = 0;
			oldExpTime = IntPtr.Zero;
			newExpTime = IntPtr.Zero;
			oldSurplusTime = IntPtr.Zero;
			newSurplusTime = IntPtr.Zero;
			return false;
		}
		return _QPUnBind(userOrKey, unbindMode, out unbindSubTime, out surplusUnbindNumber, out oldExpTime, out newExpTime, out oldSurplusTime, out newSurplusTime);
	}

	/// <summary>
	/// 解除绑定当前卡密。
	/// </summary>
	public static bool UnbindCurrentCard(string cardKey)
	{
		try
		{
			if (!_isInitialized)
			{
				return false;
			}
			int unbindSubTime;
			int surplusUnbindNumber;
			IntPtr oldExpTime;
			IntPtr newExpTime;
			IntPtr oldSurplusTime;
			IntPtr newSurplusTime;
			bool result = QPUnBind(cardKey, unbindMode: false, out unbindSubTime, out surplusUnbindNumber, out oldExpTime, out newExpTime, out oldSurplusTime, out newSurplusTime);
			if (oldExpTime != IntPtr.Zero)
			{
				QPFree(oldExpTime);
			}
			if (newExpTime != IntPtr.Zero)
			{
				QPFree(newExpTime);
			}
			if (oldSurplusTime != IntPtr.Zero)
			{
				QPFree(oldSurplusTime);
			}
			if (newSurplusTime != IntPtr.Zero)
			{
				QPFree(newSurplusTime);
			}
			return result;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 解除绑定当前卡密带信息。
	/// </summary>
	public static bool UnbindCurrentCardWithInfo(string cardKey, out string unbindInfo)
	{
		unbindInfo = "";
		try
		{
			if (!_isInitialized)
			{
				unbindInfo = "QP模块未初始化";
				return false;
			}
			int unbindSubTime;
			int surplusUnbindNumber;
			IntPtr oldExpTime;
			IntPtr newExpTime;
			IntPtr oldSurplusTime;
			IntPtr newSurplusTime;
			bool num = QPUnBind(cardKey, unbindMode: false, out unbindSubTime, out surplusUnbindNumber, out oldExpTime, out newExpTime, out oldSurplusTime, out newSurplusTime);
			if (num)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("📊 解绑详细信息：");
				stringBuilder.AppendLine($"⏰ 解绑扣除时间：{unbindSubTime} 秒");
				stringBuilder.AppendLine($"🔢 剩余解绑次数：{surplusUnbindNumber} 次");
				if (oldExpTime != IntPtr.Zero)
				{
					string text = Marshal.PtrToStringAnsi(oldExpTime) ?? "未知";
					stringBuilder.AppendLine("📅 原到期时间：" + text);
				}
				if (newExpTime != IntPtr.Zero)
				{
					string text2 = Marshal.PtrToStringAnsi(newExpTime) ?? "未知";
					stringBuilder.AppendLine("📅 新到期时间：" + text2);
				}
				if (oldSurplusTime != IntPtr.Zero)
				{
					string text3 = Marshal.PtrToStringAnsi(oldSurplusTime) ?? "未知";
					stringBuilder.AppendLine("⏱️ 原剩余时间：" + text3);
				}
				if (newSurplusTime != IntPtr.Zero)
				{
					string text4 = Marshal.PtrToStringAnsi(newSurplusTime) ?? "未知";
					stringBuilder.AppendLine("⏱️ 新剩余时间：" + text4);
				}
				unbindInfo = stringBuilder.ToString();
			}
			if (oldExpTime != IntPtr.Zero)
			{
				QPFree(oldExpTime);
			}
			if (newExpTime != IntPtr.Zero)
			{
				QPFree(newExpTime);
			}
			if (oldSurplusTime != IntPtr.Zero)
			{
				QPFree(oldSurplusTime);
			}
			if (newSurplusTime != IntPtr.Zero)
			{
				QPFree(newSurplusTime);
			}
			return num;
		}
		catch (Exception ex)
		{
			unbindInfo = "解绑异常：" + ex.Message;
			return false;
		}
	}

    #endregion
}
