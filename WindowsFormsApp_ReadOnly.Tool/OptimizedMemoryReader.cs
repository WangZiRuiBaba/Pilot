#nullable enable annotations
using System;
using System.Runtime.InteropServices;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 优化的内存读取器，使用现代 C# 技术避免 GC 压力
/// </summary>
public class OptimizedMemoryReader
{
	/// <summary>
	/// read字节sFunc。
	/// </summary>
	private readonly Func<nuint, uint, bool, byte[]> _readBytesFunc;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="readBytesFunc">底层读取函数，接受地址、大小和 useCache 参数，返回字节数组</param>
	public OptimizedMemoryReader(Func<nuint, uint, bool, byte[]> readBytesFunc)
	{
		_readBytesFunc = readBytesFunc ?? throw new ArgumentNullException(nameof(readBytesFunc));
	}

	#region TryRead 风格 API - 推荐使用

	/// <summary>
	/// 尝试读取 Int32 值
	/// </summary>
	/// <remarks>
	/// 使用 stackalloc 在栈上分配 4 字节缓冲区，避免 GC 压力。
	/// 适用于频繁调用的场景，性能优于堆分配。
	/// </remarks>
	/// <param name="address">内存地址（使用 nuint 语义正确，兼容 64 位大地址空间）</param>
	/// <param name="value">读取到的值</param>
	/// <param name="useCache">是否使用缓存（传递给底层函数）</param>
	/// <returns>是否成功读取（true=成功，false=失败，不会用 0 掩盖失败）</returns>
	public bool TryReadInt32(nuint address, out int value, bool useCache = false)
	{
		value = 0;
		Span<byte> buffer = stackalloc byte[4];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<int>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取 Int64 值
	/// </summary>
	/// <remarks>
	/// 使用 stackalloc 在栈上分配 8 字节缓冲区，零 GC 分配。
	/// 使用 MemoryMarshal.Read 进行零拷贝类型转换，保证小端序正确解析。
	/// </remarks>
	/// <param name="address">内存地址</param>
	/// <param name="value">读取到的值</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>是否成功读取</returns>
	public bool TryReadInt64(nuint address, out long value, bool useCache = false)
	{
		value = 0;
		Span<byte> buffer = stackalloc byte[8];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<long>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取 Single (float) 值
	/// </summary>
	public bool TryReadSingle(nuint address, out float value, bool useCache = false)
	{
		value = 0f;
		Span<byte> buffer = stackalloc byte[4];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<float>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取 Double 值
	/// </summary>
	public bool TryReadDouble(nuint address, out double value, bool useCache = false)
	{
		value = 0.0;
		Span<byte> buffer = stackalloc byte[8];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<double>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取指针值（nuint）
	/// </summary>
	public bool TryReadPointer(nuint address, out nuint value, bool useCache = false)
	{
		value = 0;
		// nuint 的大小与 IntPtr 相同（32 位系统为 4 字节，64 位系统为 8 字节）
		Span<byte> buffer = stackalloc byte[IntPtr.Size];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<nuint>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取 Byte 值
	/// </summary>
	public bool TryReadByte(nuint address, out byte value, bool useCache = false)
	{
		value = 0;
		Span<byte> buffer = stackalloc byte[1];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = buffer[0];
		return true;
	}

	/// <summary>
	/// 尝试读取结构体
	/// </summary>
	/// <typeparam name="T">结构体类型（必须是 unmanaged 类型）</typeparam>
	/// <param name="address">内存地址</param>
	/// <param name="value">读取到的结构体</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>是否成功读取</returns>
	public bool TryReadStruct<T>(nuint address, out T value, bool useCache = false) where T : unmanaged
	{
		value = default;
		int size = Marshal.SizeOf<T>();
		Span<byte> buffer = stackalloc byte[size];
		
		if (!TryReadBytes(address, buffer, useCache))
		{
			return false;
		}

		value = MemoryMarshal.Read<T>(buffer);
		return true;
	}

	/// <summary>
	/// 尝试读取字节数组到 Span
	/// </summary>
	/// <param name="address">内存地址</param>
	/// <param name="buffer">目标缓冲区</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>是否成功读取</returns>
	public bool TryReadBytes(nuint address, Span<byte> buffer, bool useCache = false)
	{
		if (buffer.IsEmpty)
		{
			return false;
		}
		long statsStart = System.Diagnostics.Stopwatch.GetTimestamp();
		try
		{
			byte[]? array = _readBytesFunc(address, (uint)buffer.Length, useCache);
			
			if (array == null || array.Length < buffer.Length)
			{
				return false;
			}

			array.AsSpan(0, buffer.Length).CopyTo(buffer);
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			ReadStats.Record(statsStart);
		}
	}

	#endregion

	#region 兼容性 API - 保持向后兼容（不推荐，但保留）

	/// <summary>
	/// 读取 Int32 值（兼容旧代码，不推荐使用）
	/// </summary>
	/// <remarks>
	/// 此方法使用 0 作为失败返回值，可能掩盖读取失败。
	/// 推荐使用 TryReadInt32 方法。
	/// </remarks>
	[Obsolete("推荐使用 TryReadInt32 方法以避免用 0 掩盖读取失败", false)]
	public int ReadInt(nuint address, bool useCache = false)
	{
		return TryReadInt32(address, out int value, useCache) ? value : 0;
	}

	/// <summary>
	/// 读取 Int64 值（兼容旧代码，不推荐使用）
	/// </summary>
	[Obsolete("推荐使用 TryReadInt64 方法以避免用 0 掩盖读取失败", false)]
	public long ReadInt64(nuint address, bool useCache = false)
	{
		return TryReadInt64(address, out long value, useCache) ? value : 0L;
	}

	/// <summary>
	/// 读取 Single 值（兼容旧代码，不推荐使用）
	/// </summary>
	[Obsolete("推荐使用 TryReadSingle 方法以避免用 0 掩盖读取失败", false)]
	public float ReadFloat(nuint address, bool useCache = false)
	{
		return TryReadSingle(address, out float value, useCache) ? value : 0f;
	}

	/// <summary>
	/// 读取 Double 值（兼容旧代码，不推荐使用）
	/// </summary>
	[Obsolete("推荐使用 TryReadDouble 方法以避免用 0 掩盖读取失败", false)]
	public double ReadDouble(nuint address, bool useCache = false)
	{
		return TryReadDouble(address, out double value, useCache) ? value : 0.0;
	}

	/// <summary>
	/// 读取 Byte 值（兼容旧代码，不推荐使用）
	/// </summary>
	[Obsolete("推荐使用 TryReadByte 方法以避免用 0 掩盖读取失败", false)]
	public byte ReadByte(nuint address, bool useCache = false)
	{
		return TryReadByte(address, out byte value, useCache) ? value : (byte)0;
	}

	#endregion

	#region 批量读取优化

	/// <summary>
	/// 批量读取多个 Int32 值
	/// </summary>
	/// <param name="baseAddress">基地址</param>
	/// <param name="offsets">偏移数组</param>
	/// <param name="results">结果数组（输出）</param>
	/// <param name="useCache">是否使用缓存</param>
	/// <returns>成功读取的数量</returns>
	public int ReadInt32Array(nuint baseAddress, ReadOnlySpan<long> offsets, Span<int> results, bool useCache = false)
	{
		if (offsets.Length != results.Length)
		{
			throw new ArgumentException("偏移数组和结果数组长度必须相同");
		}

		int successCount = 0;
		for (int i = 0; i < offsets.Length; i++)
		{
			nuint address = baseAddress + (nuint)offsets[i];
			if (TryReadInt32(address, out results[i], useCache))
			{
				successCount++;
			}
		}

		return successCount;
	}

	/// <summary>
	/// 批量读取多个 Int64 值
	/// </summary>
	public int ReadInt64Array(nuint baseAddress, ReadOnlySpan<long> offsets, Span<long> results, bool useCache = false)
	{
		if (offsets.Length != results.Length)
		{
			throw new ArgumentException("偏移数组和结果数组长度必须相同");
		}

		int successCount = 0;
		for (int i = 0; i < offsets.Length; i++)
		{
			nuint address = baseAddress + (nuint)offsets[i];
			if (TryReadInt64(address, out results[i], useCache))
			{
				successCount++;
			}
		}

		return successCount;
	}

	#endregion
}
