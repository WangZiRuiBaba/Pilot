using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Properties;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 内存 DLL 加载器（静态类）
/// 提供从字节数组加载 DLL 到内存的功能，支持从资源文件加载
/// </summary>
public static class MemoryDllLoader
{
	/// <summary>
	/// DLL 字节数组
	/// </summary>
	private static byte[] _dllBytes = null;

	/// <summary>
	/// DLL 模块句柄
	/// </summary>
	private static IntPtr _dllHandle = IntPtr.Zero;

	/// <summary>
	/// 从文件加载 DLL 库
	/// </summary>
	/// <param name="lpFileName">DLL 文件路径</param>
	/// <returns>模块句柄</returns>
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr LoadLibrary(string lpFileName);

	/// <summary>
	/// 释放 DLL 库
	/// </summary>
	/// <param name="hModule">模块句柄</param>
	/// <returns>是否成功</returns>
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool FreeLibraryNative(IntPtr hModule);

	/// <summary>
	/// 获取函数地址
	/// </summary>
	/// <param name="hModule">模块句柄</param>
	/// <param name="lpProcName">函数名</param>
	/// <returns>函数地址</returns>
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	/// <summary>
	/// 从字节数组加载 DLL
	/// 将 DLL 字节数组写入临时文件，然后加载到内存
	/// </summary>
	/// <param name="dllBytes">DLL 字节数组</param>
	/// <returns>模块句柄</returns>
	/// <exception cref="ArgumentException">当 dllBytes 为空时抛出</exception>
	/// <exception cref="Exception">当 DLL 加载失败时抛出</exception>
	public static IntPtr LoadLibraryFromBytes(byte[] dllBytes)
	{
		if (dllBytes == null || dllBytes.Length == 0)
		{
			throw new ArgumentException("DLL字节数组不能为空");
		}
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".dll");
		File.WriteAllBytes(text, dllBytes);
		IntPtr intPtr = LoadLibrary(text);
		if (intPtr == IntPtr.Zero)
		{
			throw new Exception("DLL加载失败");
		}
		return intPtr;
	}

	/// <summary>
	/// 释放 DLL 库
	/// 从内存中卸载指定的 DLL 模块
	/// </summary>
	/// <param name="hModule">模块句柄</param>
	public static void FreeLibraryDLL(IntPtr hModule)
	{
		if (hModule != IntPtr.Zero)
		{
			FreeLibraryNative(hModule);
		}
	}

	/// <summary>
	/// 加载 DLL 库
	/// 从资源文件加载 QP DLL 并设置到 QPNative
	/// </summary>
	/// <returns>是否成功加载</returns>
	public static bool LoadLibraryDLL()
	{
		// 优先用程序目录里的 QPModX64.dll（换成新版本/换卡密方案时直接替换文件即可，不必重编译）；
		// 没有文件再回退到内嵌资源。
		byte[] qPModX64__ = null;
		string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QPModX64.dll");
		try
		{
			if (File.Exists(dllPath))
			{
				qPModX64__ = File.ReadAllBytes(dllPath);
				Diag.Log("QPModX64: 从文件加载 " + dllPath + " 字节=" + qPModX64__.Length);
			}
		}
		catch (Exception ex)
		{
			Diag.Log("QPModX64: 读文件失败 " + ex.GetType().Name + ": " + ex.Message);
		}

		if (qPModX64__ == null || qPModX64__.Length == 0)
		{
			try
			{
				qPModX64__ = Resources.QPModX64__618813623;
				Diag.Log("QPModX64: 从内嵌资源加载 字节=" + (qPModX64__ == null ? 0 : qPModX64__.Length));
			}
			catch (Exception ex)
			{
				// 内嵌资源为空或损坏时，以前这里直接抛 SerializationException 把整个启动流程打断
				Diag.Log("QPModX64: 内嵌资源不可用 " + ex.GetType().Name + ": " + ex.Message);
				qPModX64__ = null;
			}
		}

		if (qPModX64__ == null || qPModX64__.Length == 0)
		{
			Diag.Log("QPModX64: 既没有 " + dllPath + " 也没有可用内嵌资源");
			MessageBox.Show("找不到 QPModX64.dll（程序目录或内嵌资源）", "Error");
			return false;
		}
		IntPtr intPtr = LoadLibraryFromBytes(qPModX64__);
		if (intPtr == IntPtr.Zero)
		{
			MessageBox.Show("QpDLL加载失败", "Error");
			return false;
		}
		QPNative._dllHandle = intPtr;
		return true;
	}

	/// <summary>
	/// 获取函数地址
	/// 从已加载的 DLL 模块中获取指定函数的地址
	/// </summary>
	/// <param name="hModule">模块句柄</param>
	/// <param name="functionName">函数名</param>
	/// <returns>函数地址</returns>
	/// <exception cref="ArgumentException">当模块句柄无效或函数名为空时抛出</exception>
	/// <exception cref="Exception">当无法获取函数地址时抛出</exception>
	public static IntPtr GetFunctionAddress(IntPtr hModule, string functionName)
	{
		if (hModule == IntPtr.Zero)
		{
			throw new ArgumentException("无效的模块句柄");
		}
		if (string.IsNullOrEmpty(functionName))
		{
			throw new ArgumentException("函数名不能为空");
		}
		IntPtr procAddress = GetProcAddress(hModule, functionName);
		if (procAddress == IntPtr.Zero)
		{
			throw new Exception("无法获取函数 " + functionName + " 的地址");
		}
		return procAddress;
	}

	/// <summary>
	/// 加载动态库从Resource。
	/// </summary>
	public static bool LoadDllFromResource()
	{
		try
		{
			using (Stream stream = typeof(MemoryDllLoader).Assembly.GetManifestResourceStream("糯米.Resources.QPModX64_1285372650.dll"))
			{
				if (stream == null)
				{
					throw new Exception("无法找到DLL资源");
				}
				using MemoryStream memoryStream = new MemoryStream();
				stream.CopyTo(memoryStream);
				_dllBytes = memoryStream.ToArray();
			}
			return LoadDllFromMemory(_dllBytes);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// 加载动态库从内存。
	/// </summary>
	private static bool LoadDllFromMemory(byte[] dllBytes)
	{
		try
		{
			string tempFileName = Path.GetTempFileName();
			File.WriteAllBytes(tempFileName, dllBytes);
			_dllHandle = LoadLibraryFromFile(tempFileName);
			if (_dllHandle == IntPtr.Zero)
			{
				throw new Exception("DLL加载失败");
			}
			try
			{
				File.Delete(tempFileName);
			}
			catch
			{
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static T GetFunction<T>(string functionName) where T : Delegate
	{
		if (_dllHandle == IntPtr.Zero)
		{
			throw new Exception("DLL未加载");
		}
		IntPtr procAddressFromHandle = GetProcAddressFromHandle(_dllHandle, functionName);
		if (procAddressFromHandle == IntPtr.Zero)
		{
			throw new Exception("无法找到函数: " + functionName);
		}
		return Marshal.GetDelegateForFunctionPointer<T>(procAddressFromHandle);
	}

	/// <summary>
	/// Encrypt动态库字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	private static byte[] EncryptDllBytes(byte[] dllBytes, string key)
	{
		using Aes aes = Aes.Create();
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(key, new byte[8], 1000))
		{
			aes.Key = rfc2898DeriveBytes.GetBytes(32);
			aes.IV = rfc2898DeriveBytes.GetBytes(16);
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
		{
			cryptoStream.Write(dllBytes, 0, dllBytes.Length);
			cryptoStream.FlushFinalBlock();
		}
		return memoryStream.ToArray();
	}

	/// <summary>
	/// Decrypt动态库字节s。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	private static byte[] DecryptDllBytes(byte[] encryptedBytes, string key)
	{
		using Aes aes = Aes.Create();
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(key, new byte[8], 1000))
		{
			aes.Key = rfc2898DeriveBytes.GetBytes(32);
			aes.IV = rfc2898DeriveBytes.GetBytes(16);
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
		{
			cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
			cryptoStream.FlushFinalBlock();
		}
		return memoryStream.ToArray();
	}

	/// <summary>
	/// 加载Library从文件。
	/// </summary>
	private static IntPtr LoadLibraryFromFile(string filePath)
	{
		if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
		{
			throw new ArgumentException("无效的DLL文件路径");
		}
		return LoadLibrary(filePath);
	}

	/// <summary>
	/// 获取Proc基址从处理。
	/// </summary>
	private static IntPtr GetProcAddressFromHandle(IntPtr hModule, string functionName)
	{
		return GetFunctionAddress(hModule, functionName);
	}
}
