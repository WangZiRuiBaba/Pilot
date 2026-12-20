using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// --coordscan：角色坐标链一次跑完的体检 + role 结构盲扫 + 移动差分。
/// <para>
/// 目的：坐标读成 (0,0) 时，用一次运行区分三种断点，而不是靠猜：
/// 1) 角色指针本身无效（GetRolePointer 返回 0，名望校验没过）→ 坐标无从谈起；
/// 2) 角色指针有效，但 +0xEF4/+0xEF8 与 +0x170 块都不变 → EF4 不是坐标，看盲扫候选；
/// 3) 角色动了但没有任何字段变化 → 按键没到达游戏，与坐标无关。
/// </para>
/// <para>
/// 用法（管理员 PowerShell，先关掉正在搬砖的 Pilot 主程序，DMA 同一时间只能一个进程连）：
/// <code>
/// Pilot.exe --coordscan --pid 25320
/// Pilot.exe --coordscan --pid 25320 --noinput
/// Pilot.exe --coordscan --pid 25320 --vk 39 --hold 600 --press 2
/// </code>
/// 结果同时写 bin\Debug\net48\coordscan.txt。
/// </para>
/// </summary>
internal static partial class Program
{
	/// <summary>盲扫窗口下限（覆盖 +0xEF4/+0xEF8）。</summary>
	private const int CoordScanMinLen = 0x400;

	/// <summary>盲扫窗口上限。</summary>
	private const int CoordScanMaxLen = 0x10000;

	/// <summary>副本坐标量级下限（与 Data.Room.RoleCoordinateMin 对齐）。</summary>
	private const int CoordScanRoomMin = -500;

	/// <summary>副本坐标量级上限（与 Data.Room.RoleCoordinateMax 对齐）。</summary>
	private const int CoordScanRoomMax = 6000;

	/// <summary>绝对坐标量级下限。旧版漂移垃圾在这档，用来识别"读到了计数器"。</summary>
	private const int CoordScanAbsMin = 1000;

	/// <summary>绝对坐标量级上限。</summary>
	private const int CoordScanAbsMax = 2000000;

	/// <summary>
	/// 表内已知的坐标类偏移，直读做交叉验证。
	/// 注释里的名字来自 AddressData.txt，改表时这里要跟着改。
	/// </summary>
	private static readonly int[] CoordScanOffsets =
	{
		0xEF4, 0xEF8,          // 历史上确认过的玩家坐标拷贝
		0x170,                 // 方向偏移：指向方向/坐标块
		0x45,                  // 人物坐标_2
		0x88,                  // 对象坐标偏移
		0x270,                 // 对象坐标偏移一
		0x140, 0x144,          // 疑相对房间原点
		0x760,                 // 存入坐标偏移
		0x19A0, 0x19A4,        // BOSS房间X/Y
		0x1A28, 0x1A2C,        // 当前房间_X/_Y
		0x18D8, 0x18DC,        // 当前房间X/Y
	};

	/// <summary>
	/// 尝试运行角色坐标体检。
	/// </summary>
	/// <returns>命令行带 --coordscan 时返回 true（此时程序不再进 UI）。</returns>
	private static bool TryRunCoordScan()
	{
		string[] args = Environment.GetCommandLineArgs();
		bool hit = false, noInput = false;
		int vmPid = 0, vk = 39, hold = 600, press = 2, len = 0x5000;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--coordscan", StringComparison.OrdinalIgnoreCase)) hit = true;
			else if (string.Equals(args[i], "--noinput", StringComparison.OrdinalIgnoreCase)) noInput = true;
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vmPid);
			else if (string.Equals(args[i], "--vk", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out vk);
			else if (string.Equals(args[i], "--hold", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out hold);
			else if (string.Equals(args[i], "--press", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) int.TryParse(args[++i], out press);
			else if (string.Equals(args[i], "--len", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int tmp;
				if (int.TryParse(args[++i], out tmp)) len = tmp;
			}
		}
		if (!hit)
		{
			return false;
		}

		if (len < CoordScanMinLen) len = CoordScanMinLen;
		if (len > CoordScanMaxLen) len = CoordScanMaxLen;
		len &= ~3;
		if (hold < 100) hold = 100;
		if (hold > 3000) hold = 3000;
		if (press < 1) press = 1;
		if (press > 6) press = 6;

		StringBuilder sb = new StringBuilder();
		Action<string> add = s => sb.AppendLine(s);
		DRV drv = DRV.Instance;
		try
		{
			add("table ok=" + Address.LoadAddressFromFile());
			if (vmPid <= 0)
			{
				System.Diagnostics.Process[] vms = System.Diagnostics.Process.GetProcessesByName("vmware-vmx");
				if (vms.Length > 0) vmPid = vms[0].Id;
			}
			add($"vmPid={vmPid} len=0X{len:X} noInput={noInput} vk={vk} hold={hold} press={press}");
			if (!drv.ConnectDMA(vmPid, 0))
			{
				add("ConnectDMA 失败 → 需要管理员权限，或 DMA 已被另一个进程占用");
			}
			else if (!drv.SetProcess("DNF.exe"))
			{
				add("SetProcess(DNF.exe) 失败 → 虚拟机里游戏没开");
			}
			else
			{
				RunCoordScanBody(drv, vmPid, add, len, noInput, vk, hold, press);
			}
			drv.ReleaseDMA();
		}
		catch (Exception ex)
		{
			add("异常: " + ex);
		}

		string text = sb.ToString();
		Console.Write(text);
		try
		{
			string outp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "coordscan.txt");
			File.WriteAllText(outp, text, Encoding.UTF8);
			Log("coordscan -> " + outp);
		}
		catch (Exception ex2)
		{
			Log("coordscan 写文件失败: " + ex2.Message);
		}
		return true;
	}

	/// <summary>
	/// 体检主体：A 锚点、B 候选直读、C 移动差分、D 结论。
	/// </summary>
	private static void RunCoordScanBody(DRV drv, int vmPid, Action<string> add, int len, bool noInput, int vk, int hold, int press)
	{
		// ---- A. 角色指针：锚点、名望、名称、两种取法对比 ----
		long anchor = drv.ReadInt64(Address.人物基址);
		long roleRaw = anchor > 0x10000L ? anchor - 0x30 : 0;
		int fame = roleRaw > 0 ? drv.ReadInt(roleRaw + Address.人物名望) : 0;
		string name = roleRaw > 0 ? drv.ReadString(roleRaw + Address.名称偏移, 32) : "";
		long roleChecked = 0;
		try { roleChecked = Data.GetRolePointer(); }
		catch (Exception ex) { add("GetRolePointer 抛异常: " + ex.Message); }

		add("== A. 角色指针 ==");
		add($"  人物基址槽=0X{Address.人物基址:X} [槽]=0X{anchor:X}");
		add($"  anchor-0x30=0X{roleRaw:X}");
		add($"  role+名望(0X{Address.人物名望:X})= {fame}   (>0 才会被 GetRolePointer 认)");
		add($"  role+名称(0X{Address.名称偏移:X})= [{name}]");
		add($"  Data.GetRolePointer() 当场=0X{roleChecked:X}   Global.g_RolePointer=0X{Global.g_RolePointer:X}");
		add($"  游戏状态={SafeInt(() => Data.GetGameStatus())} 地图码={SafeInt(() => Data.GetMapCode())}");

		bool roleOk = roleRaw > 0x10000L;
		bool roleUsable = roleOk || roleChecked > 0x10000L;
		long role = roleOk ? roleRaw : roleChecked;
		if (!roleUsable)
		{
			add("  !! role 无效：坐标链上游就断了，先修角色指针（名望/基址），坐标无从谈起");
			return;
		}
		if (roleChecked == 0 && roleOk)
		{
			add("  !! 名望校验失败但锚点本身可读：GetRolePointer 返回 0 会把下面所有读全跳过（这是 (0,0) 的典型成因）");
		}

		// ---- B. 已知偏移直读 + 两层指针链 ----
		add("== B. 已知坐标类偏移直读（raw int32 / float 双视图）==");
		foreach (int off in CoordScanOffsets)
		{
			int raw = drv.ReadInt(role + off);
			add($"  L1 role+0x{off:X4} raw={raw,12} f={FloatView(raw),12} {RangeTag(raw)}");
		}
		long dirPtr = drv.ReadInt64(role + Address.方向偏移);
		add($"  role+方向偏移(0X{Address.方向偏移:X})指针=0X{dirPtr:X}");
		if (dirPtr > 0x10000L)
		{
			add($"  L2 块+32 f={drv.ReadFloat(dirPtr + 32),12} 块+36 f={drv.ReadFloat(dirPtr + 36),12}   ← GetObjectCoordinate 走的就是这里");
			foreach (int off in CoordScanOffsets)
			{
				int raw = drv.ReadInt(dirPtr + off);
				if (raw == 0) continue;
				add($"  L2 块+0x{off:X4} raw={raw,12} f={FloatView(raw),12} {RangeTag(raw)}");
			}
		}
		else
		{
			add("  !! 方向/坐标块指针为 0 → GetObjectCoordinate 必返回 (0,0)");
		}

		// ---- C. 移动差分 ----
		add($"== C. 移动差分（窗口 role+0x0..0x{len:X}）==");
		byte[] before = drv.ReadBytes(role, len);
		if (before == null || before.Length < len)
		{
			add($"  !! 首帧读块失败 len={(before == null ? 0 : before.Length)}");
			return;
		}
		CoordinateType posBefore = Data.GetRoleCoordinate();
		if (noInput)
		{
			add("  --noinput：未按键，只做静态快照，跳过差分");
		}
		else
		{
			ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
			Thread.Sleep(250);
			KeyPipeOpen(vmPid);
			for (int p = 0; p < press; p++)
			{
				SendKeyP(vk, hold);
				Thread.Sleep(300);
			}
			Thread.Sleep(900);
			ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
			KeyPipeClose();
			add($"  已发送 vk={vk} x{press} 每次 {hold}ms");
		}
		CoordinateType posAfter = Data.GetRoleCoordinate();
		int posDx = posAfter.X - posBefore.X;
		int posDy = posAfter.Y - posBefore.Y;
		add($"  角色坐标: 前=({posBefore.X},{posBefore.Y}) 后=({posAfter.X},{posAfter.Y}) Δ=({posDx},{posDy}) {(posDx != 0 || posDy != 0 ? "已位移" : "未位移")}");
		byte[] after = drv.ReadBytes(role, len);
		if (after == null || after.Length < len)
		{
			add($"  !! 次帧读块失败 len={(after == null ? 0 : after.Length)}");
			return;
		}

		int words = Math.Min(before.Length, after.Length) / 4;
		List<int> chgOffsets = new List<int>();
		StringBuilder chgSb = new StringBuilder();
		for (int w = 0; w < words; w++)
		{
			int b = BitConverter.ToInt32(before, w * 4);
			int a = BitConverter.ToInt32(after, w * 4);
			if (b == a) continue;
			chgOffsets.Add(w * 4);
			if (chgOffsets.Count <= 80)
			{
				chgSb.AppendLine($"  CHG +0x{w * 4:X4} {b} -> {a} (d={a - b}) f {FloatView(b)} -> {FloatView(a)}");
			}
		}
		add($"  变化字段 {chgOffsets.Count} 个（最多列 80 个）");
		if (chgSb.Length > 0) add(chgSb.ToString().TrimEnd());

		// EF4/EF8 是否在变化集合里 —— 这一条决定「坐标到底在不在 EF4」
		int ef4 = BitConverter.ToInt32(after, 0xEF4);
		int ef8 = BitConverter.ToInt32(after, 0xEF8);
		int ef4b = BitConverter.ToInt32(before, 0xEF4);
		int ef8b = BitConverter.ToInt32(before, 0xEF8);
		bool efMoved = ef4 != ef4b || ef8 != ef8b;
		add($"  +0xEF4/+0xEF8: ({ef4b},{ef8b}) -> ({ef4},{ef8}) d=({ef4 - ef4b},{ef8 - ef8b}) {(efMoved ? "已变化" : "未变化")}");

		// 成对候选：两个相邻 word 都在同一量级且都发生位移
		List<string> pairLines = new List<string>();
		List<int> pairScores = new List<int>();
		for (int w = 0; w + 1 < words; w++)
		{
			int b0 = BitConverter.ToInt32(before, w * 4);
			int b1 = BitConverter.ToInt32(before, (w + 1) * 4);
			int a0 = BitConverter.ToInt32(after, w * 4);
			int a1 = BitConverter.ToInt32(after, (w + 1) * 4);
			int d0 = a0 - b0, d1 = a1 - b1;
			if (d0 == 0 && d1 == 0) continue;
			bool room = InRange(b0, b1, CoordScanRoomMin, CoordScanRoomMax);
			bool abs = InRange(b0, b1, CoordScanAbsMin, CoordScanAbsMax);
			if (!room && !abs) continue;
			if (Math.Abs(d0) > 3000 || Math.Abs(d1) > 3000) continue;
			int score = 0;
			if (room) score += 3;
			if (abs && !room) score += 1;
			if (d0 != 0 && d1 != 0) score += 2;
			if (d0 != d1) score += 1;
			if (b0 != 0 || b1 != 0) score += 1;
			if (score < 4) continue;
			pairScores.Add(score);
			pairLines.Add($"  PAIR +0x{w * 4:X4} score={score} {RangeTag(b0)} before=({b0},{b1}) after=({a0},{a1}) d=({d0},{d1}) f before=({FloatView(b0)},{FloatView(b1)})");
		}
		add($"== 成对候选（score>=4，共 {pairLines.Count} 条）==");
		foreach (string line in pairLines) add(line);

		// ---- D. 结论 ----
		add("== D. 结论 ==");
		if (chgOffsets.Count == 0)
		{
			if (posDx != 0 || posDy != 0)
			{
				add($"  role 窗口无变化，但角色坐标已位移 Δ=({posDx},{posDy}) → 按键已到达游戏，当前坐标来自城镇全局槽/对象路径。");
			}
			else
			{
				add("  没有任何字段变化 → 按键没到达游戏，或角色被墙/边界挡住。先验证键鼠通路，别动坐标代码。");
			}
		}
		else if (efMoved)
		{
			add($"  +0xEF4/+0xEF8 随移动变化（d=({ef4 - ef4b},{ef8 - ef8b})）→ 坐标确实在这条偏移上。");
			add("  ReadRoleCoordinate 的第二路是对的；(0,0) 的成因在上游：GetRolePointer 返回 0 时整段被跳过。");
		}
		else if (pairLines.Count > 0)
		{
			add("  EF4/EF8 不动但存在成对候选 → 真坐标在候选偏移上，把 PAIR 第一条加进 ReadRoleCoordinate。");
		}
		else
		{
			add("  有字段变化但没有 EF4/EF8 也没有成对候选 → 坐标可能不在 role 结构里，改扫房间指针。");
		}
	}

	/// <summary>安全读一个 int 指标，异常时返回 -1。</summary>
	private static int SafeInt(Func<int> read)
	{
		try { return read(); }
		catch { return -1; }
	}

	/// <summary>同一个 4 字节按 float 解释。</summary>
	private static string FloatView(int raw)
	{
		float f = BitConverter.ToSingle(BitConverter.GetBytes(raw), 0);
		if (float.IsNaN(f) || float.IsInfinity(f)) return "NaN";
		if (Math.Abs(f) > 1e7f) return "big";
		return f.ToString("0.##");
	}

	/// <summary>值域标签：ROOM=副本量级，ABS=绝对量级，- = 都不像坐标。</summary>
	private static string RangeTag(int v)
	{
		if (v >= CoordScanRoomMin && v <= CoordScanRoomMax) return "ROOM";
		if (v >= CoordScanAbsMin && v <= CoordScanAbsMax) return "ABS";
		return "-";
	}

	/// <summary>两个值是否同时落在同一量级区间。</summary>
	private static bool InRange(int a, int b, int min, int max)
	{
		return a >= min && a <= max && b >= min && b <= max;
	}
}
