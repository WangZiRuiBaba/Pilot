using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>LeechCore VMware 设备需要 High 完整性，且常需 SeDebugPrivilege。</summary>
internal static class AdminUtil
{
	const uint TOKEN_ADJUST_PRIVILEGES = 0x0020;
	const uint TOKEN_QUERY = 0x0008;
	const int SE_PRIVILEGE_ENABLED = 0x00000002;

	[StructLayout(LayoutKind.Sequential)]
	struct LUID
	{
		/// <summary>
		/// LowPart。
		/// </summary>
		public uint LowPart;
		/// <summary>
		/// HighPart。
		/// </summary>
		public int HighPart;
	}

	[StructLayout(LayoutKind.Sequential)]
	struct TOKEN_PRIVILEGES
	{
		/// <summary>
		/// Privilege数量。
		/// </summary>
		public uint PrivilegeCount;
		/// <summary>
		/// Luid。
		/// </summary>
		public LUID Luid;
		/// <summary>
		/// Attributes。
		/// </summary>
		public uint Attributes;
	}

	[DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
	static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out LUID lpLuid);

	[DllImport("advapi32.dll", SetLastError = true)]
	static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges,
		ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

	[DllImport("advapi32.dll", SetLastError = true)]
	static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

	[DllImport("kernel32.dll")]
	static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool CloseHandle(IntPtr hObject);

	/// <summary>
	/// 是否已提权。
	/// </summary>
	public static bool IsElevated()
	{
		try
		{
			using WindowsIdentity id = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 尝试启用调试Privilege。
	/// </summary>
	public static bool TryEnableDebugPrivilege(Action<string> log = null)
	{
		try
		{
			if (!LookupPrivilegeValue(null, "SeDebugPrivilege", out LUID luid))
			{
				log?.Invoke("SeDebugPrivilege Lookup 失败 err=" + Marshal.GetLastWin32Error());
				return false;
			}
			if (!OpenProcessToken(GetCurrentProcess(), TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, out IntPtr tok))
			{
				log?.Invoke("SeDebugPrivilege OpenProcessToken 失败 err=" + Marshal.GetLastWin32Error());
				return false;
			}
			try
			{
				TOKEN_PRIVILEGES tp = new TOKEN_PRIVILEGES
				{
					PrivilegeCount = 1,
					Luid = luid,
					Attributes = SE_PRIVILEGE_ENABLED
				};
				AdjustTokenPrivileges(tok, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
				int err = Marshal.GetLastWin32Error();
				if (err == 0 || err == 1300)
				{
					ActionLog.Step("内存", "DMA权限", "SeDebugPrivilege=已启用");
					return true;
				}
				ActionLog.Fail("内存", "DMA权限", "SeDebugPrivilege err=" + err);
				return false;
			}
			finally
			{
				CloseHandle(tok);
			}
		}
		catch (Exception ex)
		{
			ActionLog.Fail("内存", "DMA权限", ex.Message);
			return false;
		}
	}
}