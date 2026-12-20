using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// --movescan：静止基线 + 按住移动 双段采样，把「计时器/计数器」和「真坐标」分开。
/// <para>
/// --coordscan 只做了「按一下 → 读一次」的单次差分，分不清两类字段：
/// 计时器（不管有没有移动都在匀速涨，例如 role+0xEF4/+0xEF8 实测每次涨 3700~4200ms）
/// 和坐标（只在该轴真的位移时才变）。本扫描先采静止基线，再按住方向键采移动段：
/// 基线在漂 = 计时器；基线不动而移动段连续单向变 = 坐标。
/// </para>
/// <para>
/// 同时向下解引用 role 内的候选指针（+0x20/+0x24 就是 GetObjectCoordinate 用的 (X,Y)），
/// 因为角色坐标很可能挂在 role 里某个指针块上，而不是内联在 role 结构里。
/// </para>
/// <para>
/// 用法（管理员，先关掉正在搬砖的 Pilot 主程序）：
/// <code>
/// Pilot.exe --movescan --pid 25320 --vk 39
/// Pilot.exe --movescan --pid 25320 --vk 40 --len 0x8000 --base 4 --frames 10
/// Pilot.exe --movescan --pid 25320 --manual        (5 秒后自己按住方向键走)
/// </code>
/// 结果写 bin\Debug\net48\movescan.txt。
/// </para>
/// </summary>
internal static partial class Program
{
	/// <summary>静止基线帧数。少于 3 帧分不清"原本就在漂"和"偶发写入"。</summary>
	private const int MoveScanBaseFrames = 3;

	/// <summary>移动段帧数。太少看不出单调性。</summary>
	private const int MoveScanMoveFrames = 8;

	/// <summary>采样间隔（毫秒）。250ms 对 DNF 的走路速度够用。</summary>
	private const int MoveScanIntervalMs = 250;

	/// <summary>内联字段判定为坐标的最小位移；1 以内是计数器噪声。</summary>
	private const int MoveScanMinDelta = 2;

	/// <summary>指针层最多解引用多少个候选，避免一次扫太久。</summary>
	private const int MoveScanMaxPointers = 400;

	/// <summary>指针块读取长度：够到 +0x24 就行，读多一点留余量。</summary>
	private const int MoveScanPtrBlockLen = 0x40;

	private static bool TryRunMoveScan()
	{
		string[] args = Environment.GetCommandLineArgs();
		bool hit = false, manual = false;
		int vmPid = 0, vk = 39, len = 0x5000;
		for (int i = 1; i < args.Length; i++)
		{
			if (string.Equals(args[i], "--movescan", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(args[i], "--manual", StringComparison.OrdinalIgnoreCase))
			{
				manual = true;
			}
			else if (string.Equals(args[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int.TryParse(args[++i], out vmPid);
			}
			else if (string.Equals(args[i], "--vk", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int.TryParse(args[++i], out vk);
			}
			else if (string.Equals(args[i], "--len", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
			{
				int tmp;
				if (int.TryParse(args[++i], out tmp))
				{
					len = tmp;
				}
			}
		}

		if (!hit)
		{
			return false;
		}

		if (len < CoordScanMinLen) len = CoordScanMinLen;
		if (len > CoordScanMaxLen) len = CoordScanMaxLen;
		len &= ~3;

		StringBuilder sb = new StringBuilder();
		Action<string> add = s => sb.AppendLine(s);
		DRV drv = DRV.Instance;
		try
		{
			add("table ok=" + Address.LoadAddressFromFile());
			if (vmPid <= 0)
			{
				System.Diagnostics.Process[] vms = System.Diagnostics.Process.GetProcessesByName("vmware-vmx");
				if (vms.Length > 0)
				{
					vmPid = vms[0].Id;
				}
			}

			add($"vmPid={vmPid} len=0X{len:X} vk={vk} manual={manual} base={MoveScanBaseFrames} frames={MoveScanMoveFrames} interval={MoveScanIntervalMs}ms");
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
				RunMoveScanBody(drv, vmPid, add, len, manual, vk);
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
			string outp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "movescan.txt");
			File.WriteAllText(outp, text, Encoding.UTF8);
			Log("movescan -> " + outp);
		}
		catch (Exception ex2)
		{
			Log("movescan 写文件失败: " + ex2.Message);
		}

		return true;
	}

	private static void RunMoveScanBody(DRV drv, int vmPid, Action<string> add, int len, bool manual, int vk)
	{
		long anchor = drv.ReadInt64(Address.人物基址);
		long role = anchor > 0x10000L ? anchor - 0x30 : 0;
		add("== M0. 角色 ==");
		add($"  锚点=0X{anchor:X} role=0X{role:X} 名望={(role > 0 ? drv.ReadInt(role + Address.人物名望) : 0)}");
		if (role <= 0x10000L)
		{
			add("  role 无效 → 后面的扫描没有意义，先修指针链");
			return;
		}

		int words = len / 4;
		List<int[]> baseFrames = new List<int[]>();
		List<int[]> moveFrames = new List<int[]>();

		// ---- M1. 静止基线 ----
		add("== M1. 静止基线（不按键）==");
		for (int f = 0; f < MoveScanBaseFrames; f++)
		{
			int[] snap = ReadWords(drv, role, words);
			if (snap == null)
			{
				add($"  !! 基线第 {f} 帧读块失败");
				return;
			}

			baseFrames.Add(snap);
			add($"  frame{f} ok  EF4={snap[0xEF4 / 4]} EF8={snap[0xEF8 / 4]}");
			if (f + 1 < MoveScanBaseFrames)
			{
				Thread.Sleep(MoveScanIntervalMs);
			}
		}

		// ---- M1b. 候选指针：必须在移动前把基线块读下来，否则移动后两次读同一个块必然相等 ----
		List<KeyValuePair<int, long>> ptrCandidates = new List<KeyValuePair<int, long>>();
		Dictionary<long, byte[]> ptrBaseline = new Dictionary<long, byte[]>();
		for (int off = 0; off + 8 <= len && ptrCandidates.Count < MoveScanMaxPointers; off += 8)
		{
			long lo = (uint)baseFrames[0][off / 4];
			long hi = (uint)baseFrames[0][off / 4 + 1];
			long p = lo | (hi << 32);
			if (p <= 0x10000L || p >= 0x7FFFFFFFFFFFL)
			{
				continue;
			}

			if ((p & 3) != 0)
			{
				continue;
			}

			byte[] blk = drv.ReadBytes(p, MoveScanPtrBlockLen);
			if (blk == null || blk.Length < MoveScanPtrBlockLen)
			{
				continue;
			}

			int bx = BitConverter.ToInt32(blk, 0x20);
			int by = BitConverter.ToInt32(blk, 0x24);
			if (bx == 0 && by == 0)
			{
				// +0x20/+0x24 全 0 的块不可能是 GetObjectCoordinate 那套坐标，跳过
				continue;
			}

			ptrCandidates.Add(new KeyValuePair<int, long>(off, p));
			ptrBaseline[p] = blk;
		}

		add($"== M1b. 候选指针（基线 +0x20/+0x24 非 0，共 {ptrCandidates.Count} 个，上限 {MoveScanMaxPointers}）==");

		// ---- M1c. 实体表基线：角色很可能也在表里，坐标从同一条 0x170 链读 ----
		long map = drv.ReadInt64(role + Address.地图偏移);
		long entStart = map > 0 ? drv.ReadInt64(map + Address.地图开始2) : 0;
		long entEnd = map > 0 ? drv.ReadInt64(map + Address.地图结束2) : 0;
		int entCount = (entStart > 0 && entEnd > entStart) ? (int)((entEnd - entStart) / 24) : 0;
		if (entCount > 512)
		{
			entCount = 512;
		}

		add($"== M1c. 实体表基线（map=0X{map:X} start=0X{entStart:X} end=0X{entEnd:X} count={entCount}）==");
		List<EntSnap> entBase = ReadEntityTable(drv, entStart, entCount, add);
		foreach (EntSnap e in entBase)
		{
			add($"  ENT obj=0X{e.Obj:X} type=0x{e.Type:X4} ptr=0X{e.Ptr:X} coord=({e.X},{e.Y}) ef4={e.Ef4} name=[{e.Name}]");
		}

		// ---- M2. 移动段 ----
		add("== M2. 移动段 ==");
		CoordinateType posBefore = Data.GetRoleCoordinate();
		if (manual)
		{
			add("  --manual：5 秒后开始采样，请现在切到游戏并按住方向键走，别松手");
			for (int s = 5; s > 0; s--)
			{
				Console.Write($"\r  {s} ...");
				Thread.Sleep(1000);
			}

			Console.Write("\r  GO          \n");
		}
		else
		{
			ReleaseAllKeys(new int[] { 37, 38, 39, 40, 88 });
			Thread.Sleep(200);
			KeyPipeOpen(vmPid);
			SendFrameP(vk, 0);
			add($"  已按住 vk={vk}（flag=0=按下）");
		}

		bool held = !manual;
		try
		{
			for (int f = 0; f < MoveScanMoveFrames; f++)
			{
				int[] snap = ReadWords(drv, role, words);
				if (snap == null)
				{
					add($"  !! 移动段第 {f} 帧读块失败");
					break;
				}

				moveFrames.Add(snap);
				add($"  frame{f} ok  EF4={snap[0xEF4 / 4]} EF8={snap[0xEF8 / 4]}");
				if (f + 1 < MoveScanMoveFrames)
				{
					Thread.Sleep(MoveScanIntervalMs);
				}
			}
		}
		finally
		{
			if (held)
			{
				try
				{
					SendFrameP(vk, 1);
					Thread.Sleep(60);
					SendFrameP(vk, 1);
				}
				catch
				{
				}

				KeyPipeClose();
			}

			if (manual)
			{
				add("  采样结束，可以松手了");
			}
		}
		CoordinateType posAfter = Data.GetRoleCoordinate();
		int posDx = posAfter.X - posBefore.X;
		int posDy = posAfter.Y - posBefore.Y;
		add($"  角色坐标: 前=({posBefore.X},{posBefore.Y}) 后=({posAfter.X},{posAfter.Y}) Δ=({posDx},{posDy}) {(posDx != 0 || posDy != 0 ? "已位移" : "未位移")}");

		if (moveFrames.Count < 3)
		{
			add("  移动段帧数不足，无法分析");
			return;
		}

		// ---- M3. 内联字段分析 ----
		add("== M3. 内联字段：静止不漂 + 移动连续单向变（真坐标候选）==");
		List<string> inlineHits = new List<string>();
		List<string> inlineTicks = new List<string>();
		List<string> inlineOneshot = new List<string>();
		for (int w = 0; w < words; w++)
		{
			int b0 = baseFrames[0][w];
			int bN = baseFrames[baseFrames.Count - 1][w];
			if (b0 != bN)
			{
				// 基线就在漂 → 计时器族，记下来但不当坐标
				if (inlineTicks.Count < 40)
				{
					inlineTicks.Add($"  TICK +0x{w * 4:X4} base {b0} -> {bN} (d={bN - b0}) move {moveFrames[0][w]} -> {moveFrames[moveFrames.Count - 1][w]}");
				}

				continue;
			}

			int m0 = moveFrames[0][w];
			int mN = moveFrames[moveFrames.Count - 1][w];
			int delta = mN - m0;
			if (delta == 0)
			{
				continue;
			}

			int changed = 0;
			bool rising = true, falling = true;
			for (int f = 1; f < moveFrames.Count; f++)
			{
				int prev = moveFrames[f - 1][w];
				int cur = moveFrames[f][w];
				if (cur != prev)
				{
					changed++;
				}

				if (cur < prev) rising = false;
				if (cur > prev) falling = false;
			}

			if (changed < 2)
			{
				if (inlineOneshot.Count < 40)
				{
					inlineOneshot.Add($"  ONESHOT +0x{w * 4:X4} {m0} -> {mN} (d={delta}) changedFrames={changed}");
				}

				continue;
			}

			if (!rising && !falling)
			{
				continue;
			}

			if (Math.Abs(delta) < MoveScanMinDelta)
			{
				continue;
			}

			inlineHits.Add($"  MOV +0x{w * 4:X4} {m0} -> {mN} (d={delta}) changedFrames={changed} {(rising ? "rising" : "falling")} {(InRangeValue(m0) && InRangeValue(mN) ? "ROOM_RANGE" : "odd_range")}");
		}

		if (inlineHits.Count == 0)
		{
			add("  （无）→ 角色坐标不在 role 内联字段里");
		}
		else
		{
			foreach (string line in inlineHits)
			{
				add(line);
			}
		}

		add($"== M4. 基线在漂的字段（计时器族，共 {inlineTicks.Count}{(inlineTicks.Count >= 40 ? "+" : "")}）==");
		foreach (string line in inlineTicks)
		{
			add(line);
		}

		add($"== M5. 只变一帧的字段（计数器/输入缓冲，共 {inlineOneshot.Count}{(inlineOneshot.Count >= 40 ? "+" : "")}）==");
		foreach (string line in inlineOneshot)
		{
			add(line);
		}

		// ---- M6. 指针层：对比基线块和移动后的块 +0x20/+0x24 ----
		add("== M6. 指针层（role 内候选指针的块 +0x20/+0x24，基线 vs 移动后）==");
		List<string> ptrHits = new List<string>();
		foreach (KeyValuePair<int, long> item in ptrCandidates)
		{
			long p = item.Value;
			byte[] blkBase;
			if (!ptrBaseline.TryGetValue(p, out blkBase))
			{
				continue;
			}

			byte[] blkMove = drv.ReadBytes(p, MoveScanPtrBlockLen);
			if (blkMove == null || blkMove.Length < MoveScanPtrBlockLen)
			{
				continue;
			}

			int bx = BitConverter.ToInt32(blkBase, 0x20);
			int by = BitConverter.ToInt32(blkBase, 0x24);
			int ax = BitConverter.ToInt32(blkMove, 0x20);
			int ay = BitConverter.ToInt32(blkMove, 0x24);
			if (ax == bx && ay == by)
			{
				continue;
			}

			ptrHits.Add($"  PTR role+0x{item.Key:X4} -> 0X{p:X} before=({bx},{by}) after=({ax},{ay}) d=({ax - bx},{ay - by}) {(InRangeValue(bx) && InRangeValue(by) && InRangeValue(ax) && InRangeValue(ay) ? "ROOM_RANGE" : "odd_range")}");
		}

		if (ptrHits.Count == 0)
		{
			add("  （无指针块的 +0x20/+0x24 随移动变化）");
		}
		else
		{
			foreach (string line in ptrHits)
			{
				add(line);
			}
		}

		// ---- M8. 实体表差分：角色实体应该落在表里，坐标跟着动 ----
		add("== M8. 实体表差分（移动后重读）==");
		List<EntSnap> entMove = ReadEntityTable(drv, entStart, entCount, null);
		Dictionary<long, EntSnap> entMoveMap = new Dictionary<long, EntSnap>();
		foreach (EntSnap e in entMove)
		{
			entMoveMap[e.Obj] = e;
		}

		List<string> entHits = new List<string>();
		foreach (EntSnap b in entBase)
		{
			EntSnap a;
			if (!entMoveMap.TryGetValue(b.Obj, out a))
			{
				continue;
			}

			if (a.X == b.X && a.Y == b.Y)
			{
				continue;
			}

			entHits.Add($"  ENT-MOV obj=0X{b.Obj:X} type=0x{b.Type:X4} name=[{b.Name}] ({b.X},{b.Y}) -> ({a.X},{a.Y}) d=({a.X - b.X},{a.Y - b.Y}) ef4 {b.Ef4} -> {a.Ef4}");
		}

		if (entHits.Count == 0)
		{
			add("  （实体表里没有任何实体的坐标随移动变化）");
			add("  → 若本次是 --manual 且你确实按住了方向键，说明角色没动（游戏侧限制）；若是自动按键，说明输入没到游戏。");
		}
		else
		{
			foreach (string line in entHits)
			{
				add(line);
			}
		}

		// 房间对象上的当前房间坐标也顺手读一下（role+0x18D8 读 0，但房间对象上可能是真的）
		try
		{
			long room = Data.GetRoomDatPointer();
			add($"  ROOM ptr=0X{room:X} 当前房间=({drv.ReadInt(room + Address.当前房间X)},{drv.ReadInt(room + Address.当前房间Y)})");
		}
		catch (Exception ex)
		{
			add("  ROOM 读取异常: " + ex.Message);
		}

		// ---- M7. 结论 ----
		add("== M7. 结论 ==");
		if (inlineHits.Count > 0)
		{
			add("  内联字段里找到静止不漂、移动连续单向变的候选 → 那就是坐标（或它的线性映射）。");
			add("  下一条：把第一条 MOV 的偏移写进 ReadRoleCoordinate 的探测路。");
		}
		else if (ptrHits.Count > 0)
		{
			add("  内联没有，但指针块里找到了随移动变化的 (X,Y) → 坐标挂在 role 的指针上，照 PTR 那条改 GetObjectCoordinate。");
		}
		else if (entHits.Count > 0)
		{
			add("  角色自身结构没有坐标，但实体表里有实体在移动 → 坐标该从实体表按同样 0x170 链读。");
			add("  下一条：把 ENT-MOV 那条的 obj 识别方式（类型/名字）做成 GetRoleCoordinate 的新路径。");
		}
		else if (posDx != 0 || posDy != 0)
		{
			add($"  role 内联、role 指针块、实体表三层都没变化，但角色坐标已位移 Δ=({posDx},{posDy}) → 按键已到达游戏，当前坐标来自城镇全局槽/对象路径。");
		}
		else
		{
			add("  role 内联、role 指针块、实体表 三层都没变化。");
			add("  这不再是「偏移找错」的形态，而是「角色根本没动」。下一步必须做两件事之一：");
			add("  1) --movescan --manual：倒计时后你手动按住方向键走，排除自动按键没注入到游戏；");
			add("  2) 直接看游戏画面：角色是否被对话框/门槛/BOSS房封锁卡住，先让它能走再谈坐标。");
		}
	}

	/// <summary>读 role 块并按 int32 展开；失败返回 null。</summary>
	private static int[] ReadWords(DRV drv, long role, int words)
	{
		byte[] raw = drv.ReadBytes(role, words * 4);
		if (raw == null || raw.Length < words * 4)
		{
			return null;
		}

		int[] result = new int[words];
		for (int i = 0; i < words; i++)
		{
			result[i] = BitConverter.ToInt32(raw, i * 4);
		}

		return result;
	}

	/// <summary>值是否落在副本坐标量级内。</summary>
	private static bool InRangeValue(int v)
	{
		return v >= CoordScanRoomMin && v <= CoordScanRoomMax;
	}

	/// <summary>实体表一个条目的快照：对象指针、0x170 链上的坐标、类型、名字、EF4 计时器。</summary>
	private sealed class EntSnap
	{
		public long Obj;
		public long Ptr;
		public int X;
		public int Y;
		public int Type;
		public string Name;
		public int Ef4;
	}

	/// <summary>遍历实体表（每条 24 字节，第 16 字节是对象指针，减 0x30 得到对象起点）。</summary>
	private static List<EntSnap> ReadEntityTable(DRV drv, long start, int count, Action<string> add)
	{
		List<EntSnap> list = new List<EntSnap>();
		if (start <= 0L || count <= 0)
		{
			if (add != null)
			{
				add("  !! 实体表无效（地图指针或 start/end 读失败）");
			}

			return list;
		}

		for (int i = 0; i < count; i++)
		{
			long raw = drv.ReadInt64(start + i * 24 + 16);
			long obj = raw - 0x30;
			if (obj <= 0x10000L)
			{
				continue;
			}

			long p = drv.ReadInt64(obj + Address.方向偏移);
			int x = 0, y = 0;
			if (p > 0x10000L && p < 0x7FFFFFFFFFFFL)
			{
				x = drv.ReadInt(p + 32);
				y = drv.ReadInt(p + 36);
			}

			EntSnap ent = new EntSnap
			{
				Obj = obj,
				Ptr = p,
				X = x,
				Y = y,
				Type = drv.ReadInt(obj + Address.类型偏移),
				Name = drv.ReadString(obj + Address.名称偏移, 56) ?? "",
				Ef4 = drv.ReadInt(obj + 0xEF4)
			};
			list.Add(ent);
		}

		return list;
	}
}
