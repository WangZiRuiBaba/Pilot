using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// 按键表。
/// </summary>
public class KeyTable
{
	/// <summary>
	/// context。
	/// </summary>
	private long _context;

	public KeyTable()
	{
		_context = Bridge.CreateKeys();
	}

	~KeyTable()
	{
		Bridge.RemoveKeys(_context);
	}

	/// <summary>
	/// 重置。
	/// </summary>
	public void Reset()
	{
		Bridge.RemoveKeys(_context);
		_context = Bridge.CreateKeys();
	}

	/// <summary>
	/// 写入字符串。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public void WriteString(string name, string value)
	{
		Bridge.KeysWriteStr(_context, name, value);
	}

	/// <summary>
	/// 写入字节s。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public void WriteBytes(string name, byte[] value)
	{
		Bridge.KeysWrite(_context, name, value);
	}

	/// <summary>
	/// 写入双。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public void WriteDouble(string name, double value)
	{
		Bridge.KeysWriteFloat(_context, name, value);
	}

	/// <summary>
	/// 写入长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public void WriteLong(string name, long value)
	{
		Bridge.KeysWriteLong(_context, name, value);
	}

	/// <summary>
	/// 写入整数。
	/// </summary>
	/// <param name="name">名称。</param>
	/// <param name="value">要写入的值。</param>
	public void WriteInt(string name, int value)
	{
		Bridge.KeysWriteInt(_context, name, value);
	}

	/// <summary>
	/// 读取整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public int ReadInt(string name)
	{
		return Bridge.KeysReadInt(_context, name);
	}

	/// <summary>
	/// 读取长整数。
	/// </summary>
	/// <param name="name">名称。</param>
	public long ReadLong(string name)
	{
		return Bridge.KeysReadLong(_context, name);
	}

	/// <summary>
	/// 读取双。
	/// </summary>
	/// <param name="name">名称。</param>
	public double ReadDouble(string name)
	{
		return Bridge.KeysReadFloat(_context, name);
	}

	/// <summary>
	/// 读取字符串。
	/// </summary>
	/// <param name="name">名称。</param>
	public string ReadString(string name)
	{
		return Tool.BytesToStr(ReadBytes(name));
	}

	/// <summary>
	/// 读取字节s。
	/// </summary>
	/// <param name="name">名称。</param>
	public byte[] ReadBytes(string name)
	{
		return Bridge.KeysRead(_context, name);
	}

	/// <summary>
	/// 清空。
	/// </summary>
	public void Clear()
	{
		Bridge.KeysEmpty(_context);
	}

	/// <summary>
	/// Delete。
	/// </summary>
	/// <param name="name">名称。</param>
	public void Delete(string name)
	{
		Bridge.KeysDelete(_context, name);
	}

	/// <summary>
	/// 到Json。
	/// </summary>
	public string ToJson()
	{
		return Bridge.KeysGetJson(_context);
	}

	/// <summary>
	/// 获取数量。
	/// </summary>
	public int GetCount()
	{
		return Bridge.KeysGetCount(_context);
	}
}
