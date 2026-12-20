#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Vmmsharp;
using WindowsFormsApp_ReadOnly.Game;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 内存读写、树节点、字符串和模块基址。
/// </summary>
public partial class DRV
{

	/// <summary>
	/// 读取字节数组
	/// 从指定内存地址读取指定长度的字节数据
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="size">要读取的字节数</param>
	/// <param name="useCache">是否使用缓存（当前未使用，保留用于兼容性）</param>
	/// <returns>读取到的字节数组，失败返回空数组</returns>
	public byte[] ReadBytes(long MemoryAddress, int size, bool useCache = false)
	{
		try
		{
			if (_VmmProcess == null)
			{
				return Array.Empty<byte>();
			}
			// 3u 表示 VMM 内存读取标志（VMM_FLAG_NOCACHE | VMM_FLAG_NOPAGING | VMM_FLAG_NOCACHEPUT）
			byte[] array = _VmmProcess.MemRead((ulong)MemoryAddress, (uint)size, 3u);
			if (ActionLog.LogMemory)
			{
				ActionLog.Mem("内存", "读字节", MemoryAddress, $"长度={size} 实读={array.Length}", write: false, useCache ? "缓存" : null);
			}
			return (array.Length == 0) ? new byte[0] : array;
		}
		catch
		{
			return new byte[0];
		}
	}

	/// <summary>
	/// 写入字节数组
	/// 向指定内存地址写入字节数据
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="code">要写入的字节数组</param>
	/// <returns>是否写入成功</returns>
	public bool WriteBytes(long MemoryAddress, byte[] code)
	{
		bool flag = _VmmProcess.MemWrite((ulong)MemoryAddress, code);
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "写字节", MemoryAddress, $"长度={(code == null ? 0 : code.Length)}", write: true, flag ? "成功" : "失败");
		}
		return flag;
	}

	/// <summary>
	/// 读取 Int32 值
	/// 从指定内存地址读取 4 字节的整数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="useCache">是否使用缓存（当前未使用，保留用于兼容性）</param>
	/// <returns>读取到的整数值，失败返回0</returns>
    public int ReadInt(long MemoryAddress, bool useCache = false)
    {
        // 原有实现方式（已优化，保留注释供参考）：
        // byte[] array = ReadBytes(MemoryAddress, 4, useCache);
        // if (array.Length >= 4)
        // {
        //     return BitConverter.ToInt32(array, 0);
        // }
        // return 0;

        // 优化实现：使用 OptimizedMemoryReader，避免 byte[] 分配，使用 stackalloc 实现零 GC 分配
        nuint address = (nuint)MemoryAddress; // 将 long 类型地址转换为 nuint（无符号本机整数）类型
        int num = OptimizedReader.TryReadInt32(address, out int value, useCache) ? value : 0;
        if (ActionLog.LogMemory)
        {
            ActionLog.Mem("内存", "读Int32", MemoryAddress, num, write: false, useCache ? "缓存" : null);
        }
        return num;
    }

	/// <summary>
	/// 写入 Int32 值
	/// 向指定内存地址写入 4 字节的整数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="value">要写入的整数值</param>
	/// <returns>是否写入成功</returns>
    public bool WriteInt(long MemoryAddress, int value)
	{
		bool flag = WriteBytes(MemoryAddress, BitConverter.GetBytes(value));
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "写Int32", MemoryAddress, value, write: true, flag ? "成功" : "失败");
		}
		return flag;
	}

	/// <summary>
	/// 读取 Int64 值
	/// 从指定内存地址读取 8 字节的长整数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="useCache">是否使用缓存（当前未使用，保留用于兼容性）</param>
	/// <returns>读取到的长整数值，失败返回0</returns>
    public long ReadInt64(long MemoryAddress, bool useCache = false)
    {
        // 原有实现方式（已优化，保留注释供参考）：
        // byte[] array = ReadBytes(MemoryAddress, 8, useCache);
        // if (array.Length >= 8)
        // {
        //     return BitConverter.ToInt64(array, 0);
        // }
        // return 0L;

        // 优化实现：使用 OptimizedMemoryReader，避免 byte[] 分配，使用 stackalloc 实现零 GC 分配
        nuint address = (nuint)MemoryAddress; // 将 long 类型地址转换为 nuint（无符号本机整数）类型
        long num = OptimizedReader.TryReadInt64(address, out long value, useCache) ? value : 0L;
        if (ActionLog.LogMemory)
        {
            ActionLog.Mem("内存", "读Int64", MemoryAddress, num, write: false, useCache ? "缓存" : null);
        }
        return num;
    }

	/// <summary>
	/// 写入 Int64 值
	/// 向指定内存地址写入 8 字节的长整数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="value">要写入的长整数值</param>
	/// <returns>是否写入成功</returns>
    public bool WriteInt64(long MemoryAddress, long value)
	{
		bool flag = WriteBytes(MemoryAddress, BitConverter.GetBytes(value));
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "写Int64", MemoryAddress, value, write: true, flag ? "成功" : "失败");
		}
		return flag;
	}

	/// <summary>
	/// 读取 Byte 值
	/// 从指定内存地址读取 1 字节
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>读取到的字节值，失败返回0</returns>
	public byte ReadFByte(long MemoryAddress, bool useCache = false)
	{
		byte[] array = ReadBytes(MemoryAddress, 1, useCache);
		if (array.Length != 1)
		{
			return 0;
		}
		return array[0];
	}

	/// <summary>
	/// 写入 Byte 值
	/// 向指定内存地址写入 1 字节
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="value">要写入的字节值</param>
	/// <returns>是否写入成功</returns>
	public bool WriteFByte(long MemoryAddress, byte value)
	{
		return WriteBytes(MemoryAddress, new byte[1] { value });
	}

	/// <summary>
	/// 读取 Single (float) 值
	/// 从指定内存地址读取 4 字节的单精度浮点数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>读取到的浮点数值，失败返回0</returns>
	public float ReadFloat(long MemoryAddress, bool useCache = false)
	{
		byte[] array = ReadBytes(MemoryAddress, 4, useCache);
		float num = ((array.Length >= 4) ? BitConverter.ToSingle(array, 0) : 0f);
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "读Float", MemoryAddress, num, write: false, useCache ? "缓存" : null);
		}
		return num;
	}

	/// <summary>
	/// 写入 Single (float) 值
	/// 向指定内存地址写入 4 字节的单精度浮点数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="value">要写入的浮点数值</param>
	/// <returns>是否写入成功</returns>
	public bool WriteFloat(long MemoryAddress, float value)
	{
		bool flag = WriteBytes(MemoryAddress, BitConverter.GetBytes(value));
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "写Float", MemoryAddress, value, write: true, flag ? "成功" : "失败");
		}
		return flag;
	}

	/// <summary>
	/// 读取 Double 值
	/// 从指定内存地址读取 8 字节的双精度浮点数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>读取到的双精度浮点数值，失败返回0</returns>
	public double ReadDouble(long MemoryAddress, bool useCache = false)
	{
		byte[] array = ReadBytes(MemoryAddress, 8, useCache);
		if (array.Length >= 8)
		{
			return BitConverter.ToDouble(array, 0);
		}
		return 0.0;
	}

	/// <summary>
	/// 写入 Double 值
	/// 向指定内存地址写入 8 字节的双精度浮点数
	/// </summary>
	/// <param name="MemoryAddress">内存地址</param>
	/// <param name="value">要写入的双精度浮点数值</param>
	/// <returns>是否写入成功</returns>
	public bool WriteDouble(long MemoryAddress, double value)
	{
		return WriteBytes(MemoryAddress, BitConverter.GetBytes(value));
	}

	/// <summary>
	/// 在游戏内的二叉树（红黑树）容器中按 key 查找节点。
	/// 对应 6.16 <c>_6B9749A3._272FA088</c>：从根出发逐层比较节点 key，
	/// 节点 key 小于等于目标值时走右子树（+16），否则走左子树（+0），
	/// 遇到终止标记（<paramref name="nilFlagOffset"/> 处为 0）停止。
	/// </summary>
	/// <param name="rootAddress">容器根地址（内部先解引用 +8 得到头节点）</param>
	/// <param name="key">要查找的键</param>
	/// <param name="nilFlagOffset">节点内"空标记"字节的偏移</param>
	/// <param name="keyOffset">节点内 key 字段的偏移</param>
	/// <returns>命中的节点地址；未命中返回 0</returns>
	public long FindTreeNode(long rootAddress, int key, int nilFlagOffset, int keyOffset)
	{
		try
		{
			long node = ReadInt64(rootAddress + 8);
			for (int step = 0; step < 256 && ReadFByte(node + nilFlagOffset) == 0; step++)
			{
				int nodeKey = ReadInt(node + keyOffset);
				if (nodeKey == key)
				{
					return node;
				}
				node = ReadInt64((nodeKey <= key) ? (node + 16) : node);
			}
		}
		catch
		{
		}
		return 0L;
	}

	/// <summary>
	/// 读取字符串
	/// 从指定内存地址读取 Unicode 编码的字符串
	/// </summary>
	/// <param name="MemoryAddress">内存地址（指向字符串指针的地址）</param>
	/// <param name="length">最大读取长度</param>
	/// <param name="goods">是否为物品名称（影响读取方式）</param>
	/// <returns>读取到的字符串</returns>
	public string ReadString(long MemoryAddress, int length = 66, bool goods = false)
	{
		if (_VmmProcess == null)
		{
			return string.Empty;
		}
		try
		{
		// 1u 表示 VMM 字符串读取标志（VMM_FLAG_NOCACHE）
		// 先读取指针地址的值（ReadInt64），然后从该地址读取 Unicode 字符串
		// terminateOnNullChar: false 表示不遇到空字符就停止，读取完整长度
		// Split(default(char))[0] 用于截取到第一个空字符之前的内容
		long stringPointer = ReadInt64(MemoryAddress);
		if (stringPointer <= 0x10000L)
		{
			return string.Empty;
		}
		string text = _VmmProcess.MemReadString(Encoding.Unicode, (ulong)stringPointer, (uint)length, 1u, terminateOnNullChar: false).Split(default(char))[0];
		if (ActionLog.LogMemory)
		{
			ActionLog.Mem("内存", "读字符串", MemoryAddress, "\"" + text + "\"", write: false, "指针=0X" + stringPointer.ToString("X"));
		}
		return text;
		}
		catch
		{
			return string.Empty;
		}
	}

	/// <summary>
	/// 写入字符串
	/// 向指定内存地址写入 Unicode 编码的字符串
	/// </summary>
	/// <param name="MemoryAddress">内存地址（指向字符串指针的地址）</param>
	/// <param name="text">要写入的字符串</param>
	/// <returns>是否写入成功</returns>
	public bool WriteString(long MemoryAddress, string text)
	{
		try
		{
			// 先读取指针地址的值，获取实际字符串存储地址
			long num = ReadInt64(MemoryAddress);
			if (ActionLog.LogMemory)
			{
				ActionLog.Mem("内存", "写字符串", MemoryAddress, "\"" + text + "\"", write: true, "指针=0X" + num.ToString("X"));
			}
			if (num == 0L)
			{
				return false; // 指针为空，无法写入
			}
			// 将字符串转换为 Unicode 字节数组，并添加空字符终止符
			byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
			return WriteBytes(num, bytes);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 获取模块基址
	/// 获取指定进程模块的基址（内存地址）
	/// </summary>
	/// <param name="ProcessName">进程名称</param>
	/// <returns>模块基址，失败返回0</returns>
	public long GetModuleBaseAddress(string ProcessName)
	{
		return (long)_VmmProcess.GetModuleBase(ProcessName);
	}

	/// <summary>
	/// 合并字节数组
	/// 将多个字节数组合并成一个字节数组
	/// </summary>
	/// <param name="code">基础字节数组</param>
	/// <param name="array">要合并的字节数组（可变参数）</param>
	/// <returns>合并后的字节数组</returns>
	public static byte[] AddBytes(byte[] code, params byte[][] array)
	{
		// 将基础字节数组转换为列表
		List<byte> list = code.ToList();
		// 遍历所有要合并的字节数组，逐个添加到列表中
		foreach (byte[] array2 in array)
		{
			for (int j = 0; j < array2.Length; j++)
			{
				list.Add(array2[j]);
			}
		}
		return list.ToArray();
	}

	/// <summary>
	/// 合并长整数数组
	/// 将多个长整数数组合并成一个长整数数组
	/// </summary>
	/// <param name="code">基础长整数数组</param>
	/// <param name="array">要合并的长整数数组（可变参数）</param>
	/// <returns>合并后的长整数数组</returns>
	public static long[] AddBytes(long[] code, params long[][] array)
	{
		// 将基础长整数数组转换为列表
		List<long> list = code.ToList();
		// 遍历所有要合并的长整数数组，逐个添加到列表中
		foreach (long[] array2 in array)
		{
			for (int j = 0; j < array2.Length; j++)
			{
				list.Add(array2[j]);
			}
		}
		return list.ToArray();
	}

	/// <summary>
	/// 开启龙袍入包功能
	/// 通过修改装备偏移值来实现龙袍装备入包的功能
	/// </summary>
	public void DragonRobe()
	{
		// 4828L 是龙袍装备的特殊偏移值，用于标识龙袍装备类型
		long num = 4828L;
		long rolePointer = Data.GetRolePointer();
		// 修改所有装备部位的偏移值（武器、上衣、头肩、下装、鞋子、腰带、项链、手镯）
		// 在每个装备指针地址 + 4828 的位置写入值 4，表示装备类型为龙袍
		if (WriteInt(ReadInt64(rolePointer + Address.武器偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.上衣偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.头肩偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.下装偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.鞋子偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.腰带偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.项链偏移) + num, 4) && WriteInt(ReadInt64(rolePointer + Address.手镯偏移) + num, 4))
		{
			Log.ToMainError("龙袍入包开启成功！");
		}
		else
		{
			Log.ToMainError("龙袍入包开启失败！");
		}
	}

	/// <summary>
	/// 开启穿透功能（无视建筑）
	/// 通过修改建筑穿透和地图穿透的值来实现无视建筑的功能
	/// </summary>
	public void Penetrate()
	{
		// 将建筑穿透和地图穿透的值设置为 0，表示可以穿透所有建筑和地图障碍
		long rolePointer = Data.GetRolePointer();
		if (WriteInt(rolePointer + Address.建筑穿透, 0) && WriteInt(rolePointer + Address.地图穿透, 0))
		{
			Log.ToMainError("开启无视建筑成功！");
		}
		else
		{
			Log.ToMainError("开启无视建筑失败！");
		}
	}

	/// <summary>
	/// Unicode 转 ANSI（私有方法）
	/// 将 Unicode 编码的字节数组转换为 ANSI 字符串
	/// </summary>
	/// <param name="arr">Unicode 字节数组</param>
	/// <returns>转换后的 ANSI 字符串</returns>
	private string UnicodeToAnsi(byte[]? arr)
	{
		// 将 Unicode 字节数组转换为字符串，然后按空字符分割，取第一部分
		// default(char) 即 '\0'，用于分割字符串到第一个空字符为止
		return Encoding.Unicode.GetString(arr).Split(default(char))[0];
	}

	/// <summary>
	/// Unicode 转 ANSI（私有方法，另一种实现）
	/// 将 Unicode 编码的字节数组转换为 ANSI 字符串，使用 "\0" 作为分隔符
	/// </summary>
	/// <param name="data">Unicode 字节数组</param>
	/// <returns>转换后的 ANSI 字符串</returns>
	private string UniCodeToAnsi(byte[]? data)
	{
		if (data == null || data.Length < 1)
		{
			return string.Empty;
		}
		// 将 Unicode 字节数组转换为字符串，然后按 "\0" 分割，取第一部分
		// StringSplitOptions.None 表示保留空字符串（虽然这里不会产生空字符串）
		return Encoding.Unicode.GetString(data).Split(new string[1] { "\0" }, StringSplitOptions.None)[0];
	}
}
