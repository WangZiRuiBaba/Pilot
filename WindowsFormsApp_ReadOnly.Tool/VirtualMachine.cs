namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 虚拟机信息类
/// 存储虚拟机的相关信息，包括进程ID、名称、VNC端口、VMX路径等
/// </summary>
public class VirtualMachine
{
	/// <summary>
	/// 虚拟机进程ID
	/// </summary>
	public int PID { get; set; }

	/// <summary>
	/// 虚拟机名称
	/// </summary>
	public string VMName { get; set; }

	/// <summary>
	/// VNC端口号
	/// </summary>
	public int VNCPort { get; set; }

	/// <summary>
	/// VMX配置文件路径
	/// </summary>
	public string VMXPath { get; set; }

	/// <summary>
	/// 是否正在运行
	/// </summary>
	public bool IsRunning { get; set; }

	/// <summary>
	/// 是否使用命名文件
	/// </summary>
	public bool UseNamedFile { get; set; }

	/// <summary>vmx 中 monitor_control.restrict_backdoor = "TRUE" 时 Hook 常 WaitReady 失败</summary>
	public bool RestrictBackdoor { get; set; }

	/// <summary>VM 启用虚拟 TPM 时 LeechCore VMware 设备常无法 INIT</summary>
	public bool Tpm { get; set; }

	/// <summary>UEFI Secure Boot 启用时 LeechCore VMware 设备常无法 INIT</summary>
	public bool SecureBoot { get; set; }
}
