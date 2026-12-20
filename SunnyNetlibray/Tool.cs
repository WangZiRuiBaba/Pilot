using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace SunnyNetlibray;

/// <summary>
/// 工具。
/// </summary>
public class Tool
{
	/// <summary>
	/// 字符串到整数ptr。
	/// </summary>
	public static IntPtr StringToIntptr(string strData, string Encoding = "UTF-8")
	{
		return BytesToIntptr(System.Text.Encoding.GetEncoding(Encoding).GetBytes(strData));
	}

	/// <summary>
	/// 字节s到Str。
	/// </summary>
	public static string BytesToStr(byte[] byteArray, string Encoding = "UTF-8")
	{
		if (byteArray == null || byteArray.Length == 0)
		{
			return "";
		}
		return System.Text.Encoding.GetEncoding(Encoding).GetString(byteArray);
	}

	/// <summary>
	/// Str到字节s。
	/// </summary>
	public static byte[] StrToBytes(string str, string Encoding = "UTF-8")
	{
		return System.Text.Encoding.GetEncoding(Encoding).GetBytes(str);
	}

	/// <summary>
	/// 指针到字节s。
	/// </summary>
	public static byte[] PtrToBytes(IntPtr data, long n = -1L, int sikp = 0)
	{
		if (data.ToInt64() != 0L)
		{
			if (n == -1)
			{
				List<byte> list = new List<byte>();
				int num = sikp;
				while (true)
				{
					byte b = Marshal.ReadByte(data, num);
					if (b == 0)
					{
						break;
					}
					num++;
					list.Add(b);
				}
				return list.ToArray();
			}
			byte[] array = new byte[(n < 0) ? 1024 : n];
			for (int i = 0; i < n; i++)
			{
				array[i] = Marshal.ReadByte(data, i + sikp);
			}
			return array;
		}
		return Array.Empty<byte>();
	}

	/// <summary>
	/// 指针到字符串。
	/// </summary>
	public static string PtrToString(IntPtr data, string Encoding = "UTF-8")
	{
		byte[] array = new byte[0];
		if (data.ToInt64() != 0L)
		{
			byte[] array2 = new byte[1];
			int num = 0;
			while (true)
			{
				byte b = Marshal.ReadByte(data, num);
				if (b == 0)
				{
					break;
				}
				array2[0] = b;
				array = array.Concat(array2).ToArray();
				num++;
			}
		}
		return System.Text.Encoding.GetEncoding(Encoding).GetString(array);
	}

	/// <summary>
	/// 指针到long。
	/// </summary>
	public static long PtrTolong(IntPtr p)
	{
		return Marshal.ReadInt64(p, 0);
	}

	/// <summary>
	/// 指针空闲。
	/// </summary>
	public static void PtrFree(IntPtr p)
	{
		Marshal.FreeHGlobal(p);
	}

	/// <summary>
	/// 字节s到整数ptr。
	/// </summary>
	public static IntPtr BytesToIntptr(byte[] btData)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(btData.Length + 1);
		byte[] array = new byte[btData.Length + 1];
		Marshal.Copy(array, 0, intPtr, array.Length);
		Marshal.Copy(btData, 0, intPtr, btData.Length);
		return intPtr;
	}

	/// <summary>
	/// malloc整数ptr。
	/// </summary>
	/// <param name="length">最多读取的字符数。</param>
	public static IntPtr mallocIntptr(int length)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(length + 1);
		byte[] array = new byte[length + 1];
		Marshal.Copy(array, 0, intPtr, array.Length);
		Marshal.Copy(array, 0, intPtr, length);
		return intPtr;
	}

	/// <summary>
	/// ANSI2utf8。
	/// </summary>
	public static byte[] ANSI2utf8(string data)
	{
		Encoding encoding = Encoding.GetEncoding(1252);
		return Encoding.Convert(bytes: encoding.GetBytes(data), srcEncoding: encoding, dstEncoding: Encoding.UTF8);
	}

	/// <summary>
	/// 获取SubstringBetweenTwo字符串s。
	/// </summary>
	public string GetSubstringBetweenTwoStrings(string source, string left, string right)
	{
		int num = source.IndexOf(left);
		if (num == -1)
		{
			return null;
		}
		num += left.Length;
		int num2 = source.IndexOf(right, num);
		if (num2 == -1)
		{
			return null;
		}
		return source.Substring(num, num2 - num);
	}
}
