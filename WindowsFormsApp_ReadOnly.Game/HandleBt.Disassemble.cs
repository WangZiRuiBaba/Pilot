using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Game;

/// <summary>
/// 副职业分解机（图内/城镇装备分解）。
/// <para>
/// 语义来源：样本 <c>DailyTaskThread.cs:1416-1475</c>。有「分解师」副职业（编号 3）时，
/// 用 J 键开副职业分解机，扫背包 56 格，只点<b>非红字</b>装备，再 Space 两次确认，
/// 比系统分解（<c>]</c> 一键分解）更省耐久、收益更高。
/// </para>
/// <para>
/// 与系统分解的区别：系统分解走 <see cref="HandleBt.EquipmentHandle"/> 里 <c>OemCloseBrackets</c> 那段，
/// 本条是额外一次「分解师专业分解」。
/// </para>
/// </summary>
internal static partial class HandleBt
{
	/// <summary>分解师副职业编号（样本 <c>GetSubJobIndex() == 3</c>）。</summary>
	private const int SubJobDisassembler = 3;

	/// <summary>背包扫描格数（样本 56 格，与出售分支一致）。</summary>
	private const int KnapsackScanSlots = 56;

	/// <summary>
	/// 分解机界面里两次鼠标悬停的坐标，样本 <c>v855.v926</c> / <c>v855.A20BD931</c>。
	/// 样本 <c>DailyTaskThread.cs:1428/1431</c> 在 J 与两次 Space 之间各插一次
	/// <c>MouseMoveTo</c>，用来把鼠标移到分解面板的两个按钮上（纯悬停，不点击）。
	/// </summary>
	private static readonly CoordinateType DisassembleHoverPanel = new CoordinateType(607, 323);

	/// <inheritdoc cref="DisassembleHoverPanel"/>
	private static readonly CoordinateType DisassembleHoverConfirm = new CoordinateType(534, 321);

	/// <summary>
	/// 总开关。**默认开启**：样本 <c>DailyTaskThread.cs:1428/1431</c> 的两次 <c>MouseMoveTo</c>
	/// 坐标已从 <c>v855.cs</c> 取到实测值（<see cref="DisassembleHoverPanel"/>=(607,323)、
	/// <see cref="DisassembleHoverConfirm"/>=(534,321)），不再是空位。
	/// 运行时仍有两道自我保护：副职业编号不是 3 直接跳过；连按五次 J 开不出窗口也跳过。
	/// 若某个版本分解机面板改版导致误点，把它改回 false 即可整段停用。
	/// </summary>
	internal static bool EnableSubJobDisassemble = true;

	/// <summary>
	/// 读副职业编号。读链与样本 <c>GameStateReader.GetSubJobIndex</c> 一致：先取角色副职业指针，再按偏移取编号。
	/// </summary>
	/// <returns>副职业编号；指针为空返回 -1。</returns>
	internal static int GetSubJobIndex()
	{
		DRV drv = DRV.Instance;
		long pointer = drv.ReadInt64(Address.副职业基址);
		if (pointer == 0L)
		{
			return -1;
		}
		return drv.ReadInt(pointer + Address.副职业编号);
	}

	/// <summary>
	/// 只探测不操作：把副职业编号与分解窗口状态写进日志，用于在真机上确认本条能不能开。
	/// </summary>
	internal static void ProbeSubJob()
	{
		int subJob = GetSubJobIndex();
		ActionLog.Step("装备处理", "副职业探测",
			"编号=" + subJob + "（3=分解师）| 分解窗口=" + Data.IsOpenWindows(Address.一键分解窗口)
			+ "| 开关=" + EnableSubJobDisassemble);
	}

	/// <summary>
	/// 副职业分解机分解。非分解师直接返回；连按 J 最多五次开窗口，失败即放弃。
	/// </summary>
	/// <param name="token">取消令牌。</param>
	internal static void SubJobDisassemble(CancellationToken token)
	{
		if (!EnableSubJobDisassemble)
		{
			return;
		}
		int subJob = GetSubJobIndex();
		if (subJob != SubJobDisassembler)
		{
			ActionLog.Step("装备处理", "副职业分解机跳过", "副职业编号=" + subJob + "（非分解师）");
			return;
		}
		bool opened = false;
		for (int i = 0; i < 5; i++)
		{
			if (token.IsCancellationRequested)
			{
				return;
			}
			ActionLog.Step("装备处理", "开副职业分解机", "第" + (i + 1) + "次");
			// 顺序 1:1 对齐样本 DailyTaskThread.cs:1427-1431：
			//   J → 悬停 v926 → Space → Space → 悬停 A20BD931 → 查窗口
			SimulatedKeyMouse.KeyPress(Keys.J, 300);
			SimulatedKeyMouse.MouseMove(DisassembleHoverPanel);
			Thread.Sleep(300);
			SimulatedKeyMouse.KeyPress(Keys.Space, 300);
			SimulatedKeyMouse.KeyPress(Keys.Space, 300);
			SimulatedKeyMouse.MouseMove(DisassembleHoverConfirm);
			Thread.Sleep(300);
			if (Data.IsOpenWindows(Address.一键分解窗口))
			{
				opened = true;
				break;
			}
		}
		if (!opened)
		{
			Log.ToMainError("❌ 尝试五次打开副职业分解机失败，跳过！");
			return;
		}
		DRV drv = DRV.Instance;
		long first = drv.ReadInt64(drv.ReadInt64(Address.背包基址) + Address.物品栏偏移) + 72;
		int count = 0;
		for (int j = 0; j < KnapsackScanSlots; j++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			long item = drv.ReadInt64(drv.ReadInt64(first + j * 8) - 64);
			if (item == 0L)
			{
				continue;
			}
			// 红字 = 不可分解/不可交易的锁定装备，必须跳过，否则整次分解确认会被拦下。
			if (drv.ReadInt(item + Address.装备红字) != 0)
			{
				continue;
			}
			SimulatedKeyMouse.MouseClick(new CoordinateType(
				Global.g_roleInfo.Knapsack.X + j % 8 * 30,
				Global.g_roleInfo.Knapsack.Y + j / 8 * 30));
			count++;
		}
		if (count > 0)
		{
			SimulatedKeyMouse.KeyPress(Keys.Space, 300);
			SimulatedKeyMouse.KeyPress(Keys.Space, 3000);
			Log.ToMainSuccess("👤 副职业分解机:分解 " + count + " 件完成!");
		}
		else
		{
			Log.ToMainSuccess("👤 副职业分解机:没有可分解的装备!");
		}
		// 关窗改成重试模板（D4）：样本 DailyTaskThread.cs:1471 只按一次 Esc，
		// 窗口卡在关闭动画里会残留在屏幕上，挡住后续领奖/过图。
		WindowFlow.CloseByKey(() => Data.IsOpenWindows(Address.一键分解窗口), Keys.Escape, "副职业分解机窗口");
	}
}
