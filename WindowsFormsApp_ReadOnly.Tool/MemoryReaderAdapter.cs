using System;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// DRV 类的优化读取适配器
/// 将现有的 DRV 类与 OptimizedMemoryReader 集成
/// </summary>
public static class MemoryReaderAdapter
{
	/// <summary>
	/// 从 DRV 实例创建优化的内存读取器
	/// </summary>
	/// <param name="drv">DRV 实例</param>
	/// <returns>优化的内存读取器</returns>
	public static OptimizedMemoryReader CreateOptimizedReader(DRV drv)
	{
		if (drv == null)
		{
			throw new ArgumentNullException(nameof(drv));
		}

		// 包装现有的 ReadBytes 方法，转换为 nuint 地址，支持 useCache 参数
		return new OptimizedMemoryReader((address, size, useCache) =>
		{
			// 将 nuint 转换为 long（兼容现有接口）
			long longAddress = (long)address;
			return drv.ReadBytes(longAddress, (int)size, useCache);
		});
	}
}
