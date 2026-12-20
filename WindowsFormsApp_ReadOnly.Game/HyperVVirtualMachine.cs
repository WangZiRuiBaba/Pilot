// ============================================================================
// 来源: WeChat6.16/WeChat.exe  (混淆类型 _658FEC80)
// 语义化名称: HyperVVirtualMachine —— Hyper-V 虚拟机列表项
//
// 混淆名 → 语义名：
//     _658FEC80   -> HyperVVirtualMachine
//     B63D8B25    -> Index            （列表显示序号，从 1 开始）
//     _0A865C82   -> Name             （WMI ElementName，显示给用户的名字，空则"未知"）
//     D79AD41E    -> InternalName     （WMI Name，虚拟机内部名，与宿主同名即宿主自身）
//     D332231A    -> StatusText       （EnabledState 翻译后的中文状态："运行中"/"已关闭"...）
//
// 说明: HVMM/DMA 连接时用到的 id = Index - 1（见 DRV.ConnectHyperV）。
// ============================================================================
using System;

namespace WindowsFormsApp_ReadOnly.Game
{
	/// <summary>
	/// Hyper-V 虚拟机信息
	/// </summary>
	public class HyperVVirtualMachine
	{
		/// <summary>
		/// 列表显示序号（从 1 开始）
		/// </summary>
		public int Index { get; set; }

		/// <summary>
		/// 虚拟机显示名称（WMI ElementName）
		/// </summary>
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// 虚拟机内部名称（WMI Name）
		/// </summary>
		public string InternalName { get; set; } = string.Empty;

		/// <summary>
		/// 状态文本（运行中 / 已关闭 / 暂停 / 挂起 ...）
		/// </summary>
		public string StatusText { get; set; } = string.Empty;

		/// <summary>
		/// 调试输出用
		/// </summary>
		public override string ToString()
		{
			return $"{Index}:{Name}({InternalName},{StatusText})";
		}
	}
}
