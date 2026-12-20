namespace SunnyNetlibray.Internal;

/// <summary>
/// 事件值。
/// </summary>
public class EventValue
{
	/// <summary>
	/// 字节s。
	/// </summary>
	public byte[] Bytes;

	/// <summary>
	/// Length。
	/// </summary>
	public int Length => Bytes.Length;

	public byte this[int index]
	{
		get
		{
			return Bytes[index];
		}
		set
		{
			Bytes[index] = value;
		}
	}

	public EventValue(byte[] data)
	{
		Bytes = data;
	}

	/// <summary>
	/// 字符串。
	/// </summary>
	public string String(string Encoding = "UTF-8")
	{
		return Tool.BytesToStr(Bytes, Encoding);
	}

	/// <summary>
	/// 到字符串。
	/// </summary>
	public override string ToString()
	{
		return String();
	}
}
