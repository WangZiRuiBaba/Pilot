using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// Redis客户端。
/// </summary>
internal class RedisClient
{
	/// <summary>
	/// Redis默认回调。
	/// </summary>
	public delegate void RedisDefaultCallback(IntPtr dataPointer);

	/// <summary>
	/// context。
	/// </summary>
	private long _context;

	/// <summary>
	/// db。
	/// </summary>
	private int _db;

	/// <summary>
	/// error指针。
	/// </summary>
	private IntPtr _errorPtr = Tool.mallocIntptr(256);

	/// <summary>
	/// callbacks。
	/// </summary>
	private List<RedisDefaultCallback> _callbacks = new List<RedisDefaultCallback>();

	public RedisClient()
	{
		_context = Bridge.CreateRedis();
	}

	~RedisClient()
	{
		Bridge.RedisClose(_context);
		_callbacks.Clear();
		Bridge.RemoveRedis(_context);
		Tool.PtrFree(_errorPtr);
		GC.SuppressFinalize(this);
	}

	/// <summary>
	/// RedisSubscribe。
	/// </summary>
	public void RedisSubscribe(string scribe, SunnyNetlibray.Internal.RedisClient call)
	{
		if (call != null)
		{
			RedisDefaultCallback redisDefaultCallback = delegate(IntPtr dataPointer)
			{
				call.OnCallback(_context, Tool.PtrToString(dataPointer));
			};
			_callbacks.Add(redisDefaultCallback);
			Bridge.RedisSubscribe(_context, scribe, Marshal.GetFunctionPointerForDelegate(redisDefaultCallback), nc: true);
		}
	}

	/// <summary>
	/// Subscribe到期d消息。
	/// </summary>
	public void SubscribeExpiredMessage(SunnyNetlibray.Internal.RedisClient call)
	{
		RedisSubscribe("__keyevent@" + _db + "__:expired", call);
	}

	/// <summary>
	/// 获取错误。
	/// </summary>
	public string GetError()
	{
		return Tool.PtrToString(_errorPtr);
	}

	/// <summary>
	/// 连接。
	/// </summary>
	public bool Connect(string host, string password = "", int database = 0, int poolSize = 15, int minConnections = 10, int connectionTimeout = 5, int readTimeout = 5, int writeTimeout = 5, int poolTimeout = 5, int idleCheckPeriod = 60, int idleTimeout = 5)
	{
		_db = database;
		return Bridge.RedisDial(_context, host, password, _db, poolSize, minConnections, connectionTimeout, readTimeout, writeTimeout, poolTimeout, idleCheckPeriod, idleTimeout, _errorPtr);
	}

	/// <summary>
	/// 获取字符串值。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public string GetStringValue(string key)
	{
		return Bridge.RedisGetStr(_context, key);
	}

	/// <summary>
	/// 获取字节Array。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public byte[] GetByteArray(string key)
	{
		return Bridge.RedisGetBytes(_context, key);
	}

	/// <summary>
	/// 按键Exists。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public bool KeyExists(string key)
	{
		return Bridge.RedisExists(_context, key);
	}

	/// <summary>
	/// 设置If非Exists。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public bool SetIfNotExists(string key, string value, int expiry = 0)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return Bridge.RedisSetNx(_context, key, value, expiry);
	}

	/// <summary>
	/// 设置。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public bool Set(string key, string value, int expiry = 0)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return Bridge.RedisSet(_context, key, value, expiry);
	}

	/// <summary>
	/// 设置字节Array。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	/// <param name="value">要写入的值。</param>
	public bool SetByteArray(string key, byte[] value, int expiry)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		return Bridge.RedisSetBytes(_context, key, value, expiry);
	}

	/// <summary>
	/// Do。
	/// </summary>
	public string Do(string command)
	{
		return Bridge.RedisDo(_context, command, _errorPtr);
	}

	/// <summary>
	/// 启用事件s非ification。
	/// </summary>
	public bool EnableEventsNotification()
	{
		Do("config set notify-keyspace-events KEA");
		return Tool.PtrToString(_errorPtr) == "";
	}

	/// <summary>
	/// 获取按键按Pattern。
	/// </summary>
	public string[] GetKeysByPattern(string pattern)
	{
		return Bridge.RedisGetKeys(_context, pattern);
	}

	/// <summary>
	/// 获取整数eger值。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public long GetIntegerValue(string key)
	{
		return Bridge.RedisGetInt(_context, key);
	}

	/// <summary>
	/// 关闭。
	/// </summary>
	public void Close()
	{
		Bridge.RedisClose(_context);
		_callbacks.Clear();
		Bridge.RemoveRedis(_context);
		Tool.PtrFree(_errorPtr);
		_errorPtr = Tool.mallocIntptr(256);
		_context = Bridge.CreateRedis();
		GC.SuppressFinalize(this);
	}

	/// <summary>
	/// Flush全部。
	/// </summary>
	public void FlushAll()
	{
		Bridge.RedisFlushAll(_context);
	}

	/// <summary>
	/// Flush数据base。
	/// </summary>
	public void FlushDatabase()
	{
		Bridge.RedisFlushDB(_context);
	}

	/// <summary>
	/// Delete。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public bool Delete(string key)
	{
		return Bridge.RedisDelete(_context, key);
	}

	/// <summary>
	/// 获取全部按键。
	/// </summary>
	public string[] GetAllKeys()
	{
		return GetKeysByPattern("*");
	}
}
