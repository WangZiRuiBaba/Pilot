namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 连接方式（WeChat6.16 新增）。
/// 来源：混淆枚举 <c>_773FC41E</c>，值对照：
///   <c>E12BE807</c>  -> <see cref="None"/>            未选择
///   <c>EC325637</c>  -> <see cref="VirtualMachine"/>   VMware 虚拟机
///   <c>_03B80506</c> -> <see cref="HyperV"/>           Hyper-V 虚拟机
///   <c>_818EA4A4</c> -> <see cref="LocalNetwork"/>     局域网互联
/// </summary>
public enum ConnectionMode
{
	/// <summary>未选择连接方式。</summary>
	None = 0,

	/// <summary>VMware 虚拟机（对应 <c>VirtualMachineForm</c>）。</summary>
	VirtualMachine = 1,

	/// <summary>Hyper-V 虚拟机（对应 <c>HyperVForm</c>）。</summary>
	HyperV = 2,

	/// <summary>局域网互联（对应 <c>LocalNetworkForm</c>）。</summary>
	LocalNetwork = 3,

	/// <summary>VMware + DMA + 仅 Hook 键鼠（不配置 VNC/Box，对应 <c>HookConnectionForm</c>）。</summary>
	Hook = 4,
}
