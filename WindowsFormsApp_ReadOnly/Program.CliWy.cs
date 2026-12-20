using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using map;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// 未央过门只读诊断：<c>Pilot.exe --wydiag [--pid N] [--force]</c>。
/// 只读内存、不按键、不改游戏，结果写 wydiag.txt。
/// 连接方式与界面一致（天猫单串），避免 ConnectDMA 多路 -waitinitialize 长时间挂住。
/// </summary>
internal static partial class Program
{

	private static bool TryRunWyDiag()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		bool hit = false;
		bool force = false;
		int vmPid = 0;
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--wydiag", StringComparison.OrdinalIgnoreCase))
			{
				hit = true;
			}
			else if (string.Equals(commandLineArgs[i], "--force", StringComparison.OrdinalIgnoreCase))
			{
				force = true;
			}
			else if (string.Equals(commandLineArgs[i], "--pid", StringComparison.OrdinalIgnoreCase) && i + 1 < commandLineArgs.Length)
			{
				int.TryParse(commandLineArgs[++i], out vmPid);
			}
		}
		if (!hit)
		{
			return false;
		}

		StringBuilder sb = new StringBuilder();
		Action<string> w = delegate(string t)
		{
			sb.AppendLine(t);
			try
			{
				Console.WriteLine(t);
			}
			catch
			{
			}
		};

		if (!force && IsAnotherPilotRunning())
		{
			w("还有 Pilot 界面在跑：先把界面关掉再跑 --wydiag，否则两边抢同一个 DMA 会话（真要用加 --force）。");
			WriteWyDiag(sb);
			return true;
		}

		if (vmPid <= 0)
		{
			Process[] vmware = Process.GetProcessesByName("vmware-vmx");
			if (vmware.Length != 0)
			{
				vmPid = vmware[0].Id;
			}
		}

		w("=== 未央过门诊断 ===");
		w("时间=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		w("vmPid=" + vmPid);
		try
		{
			bool tableOk = Address.LoadAddressFromFile();
			w("地址表=" + tableOk + " 房间编号槽=0X" + Address.房间编号.ToString("X") + " 地图偏移=0X" + Address.地图偏移.ToString("X"));
			DRV instance = DRV.Instance;
			if (!instance.ConnectDmaTmall(vmPid, 0))
			{
				w("ConnectDmaTmall 失败：" + DRV.LastDmaError);
			}
			else if (!instance.SetProcess("DNF.exe"))
			{
				w("SetProcess 失败（来宾里 DNF 没开？）");
			}
			else
			{
				DumpWyDiag(instance, w);
			}
		}
		catch (Exception ex)
		{
			w("EX: " + ex);
		}
		WriteWyDiag(sb);
		return true;
	}

	private static void WriteWyDiag(StringBuilder sb)
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wydiag.txt");
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			Log("wydiag -> " + path);
		}
		catch (Exception ex)
		{
			Log("wydiag 写文件失败: " + ex.Message);
		}
	}

	private static bool IsAnotherPilotRunning()
	{
		try
		{
			using (Mutex mutex = Mutex.OpenExisting("Global\\Pilot领航_SingleInstance"))
			{
				return !mutex.WaitOne(0);
			}
		}
		catch (WaitHandleCannotBeOpenedException)
		{
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static void DumpWyDiag(DRV instance, Action<string> w)
	{
		int status = Data.GetGameStatus();
		w("游戏状态=" + status + " 房间状态=" + Data.GetRoomStatus() + " 门开=" + Data.IsOpenDoor());
		w("地图码=" + Data.GetMapCode() + " 地图名=" + Data.GetMapName());
		CoordinateType room = Data.GetCurrentRoomCoordinate();
		CoordinateType boss = Data.GetBossCoordinate();
		CoordinateType role = Data.GetRoleCoordinate();
		w("房间网格=(" + room.X + "," + room.Y + ") BOSS房=(" + boss.X + "," + boss.Y + ") 角色=(" + role.X + "," + role.Y + ") 坐标可信=" + Data.IsPlausibleRoleCoordinate(role));
		w("IsBOSSRoom=" + Data.IsBOSSRoom() + " IsPassGame=" + Data.IsPassGame() + " IsTown=" + Data.IsTown());

		long rolePtr = Data.GetRolePointer();
		long roleBase = Data.GetRolePtr();
		long roomDat = Data.GetRoomDatPointer();
		w("rolePtr=0X" + rolePtr.ToString("X") + " rolePtr2=0X" + roleBase.ToString("X") + " roomDat=0X" + roomDat.ToString("X"));

		// 换房判据稳定性：连读 8 次
		StringBuilder keys = new StringBuilder();
		for (int i = 0; i < 8; i++)
		{
			if (i > 0)
			{
				Thread.Sleep(60);
			}
			keys.Append("0X").Append(Data.GetRoomKey().ToString("X")).Append(" ");
		}
		w("GetRoomKey x8 = " + keys.ToString().Trim());

		// 小地图宽高（6.16 起常读成 1x1 之类的垃圾）
		try
		{
			int index = instance.ReadInt(roomDat + Address.索引偏移);
			long wh = instance.ReadInt64(roomDat + Address.宽高偏移);
			int width = instance.ReadInt(wh + index * 8);
			int height = instance.ReadInt(wh + index * 8 + 4);
			w("SmallMap 索引=" + index + " 宽=" + width + " 高=" + height + " 格子数=" + (width * (long)height));
			Stopwatch swMap = Stopwatch.StartNew();
			int dir = new SmallMap().GetDirection();
			swMap.Stop();
			w("SmallMap.GetDirection=" + dir + " 耗时=" + swMap.ElapsedMilliseconds + "ms");
		}
		catch (Exception ex)
		{
			w("SmallMap 读取异常: " + ex.Message);
		}

		for (int id = 0; id < 4; id++)
		{
			CoordinateType d = Data.GetDoorCoordinate(id);
			w("GetDoorCoordinate(" + id + ")=(" + d.X + "," + d.Y + ")");
		}

		CoordinateType near = Data.GetNearestPassDoorCoordinate();
		CoordinateType fwd = Data.GetForwardPassDoorCoordinate();
		List<CoordinateType> all = Data.GetAllPassDoorCoordinates();
		w("GetNearestPassDoorCoordinate=(" + near.X + "," + near.Y + ")");
		w("GetForwardPassDoorCoordinate=(" + fwd.X + "," + fwd.Y + ")");
		w("GetAllPassDoorCoordinates 共 " + all.Count + " 扇：" + JoinDoors(all));

		// FindingWayRoom 关闭路线表分支的复刻（g_RoundTableEnabled=false 时就是这条路）
		CoordinateType fw;
		if (near.X != 0 || near.Y != 0)
		{
			fw = near;
			w("FindingWayRoom 复刻：走实体门 → (" + fw.X + "," + fw.Y + ") dir=-1");
		}
		else
		{
			int dir = new SmallMap().GetDirection();
			CoordinateType rect = dir > -1 ? Data.GetDoorCoordinate(dir) : default;
			if (dir > -1 && (rect.X != 0 || rect.Y != 0))
			{
				fw = rect;
				w("FindingWayRoom 复刻：无实体门 → SmallMap dir=" + dir + " → 顺图矩形 (" + fw.X + "," + fw.Y + ")");
			}
			else
			{
				fw = role;
				w("FindingWayRoom 复刻：无实体门、无顺图矩形 → 退回角色当前坐标 (" + fw.X + "," + fw.Y + ") ※这就是「不动」的根");
			}
		}
		CoordinateType pick = Data.PickPassMoveTarget(fw);
		w("PickPassMoveTarget((" + fw.X + "," + fw.Y + ")) = (" + pick.X + "," + pick.Y + ") 可信门=" + Data.IsPlausiblePassDoor(fw, role));
		if (pick.X == role.X && pick.Y == role.Y)
		{
			w("!! 过门目标等于角色当前坐标 → MoveTo 会立刻返回 true、一个键都不按");
		}
		else if (pick.X <= 0 && pick.Y <= 0)
		{
			w("!! 过门目标无效 (0,0) → PassRoom 直接 return");
		}

		w("活怪=" + Data.CountLiveMonsters() + " 怪物指针=0X" + HandleBt.GetMonsterPointer().ToString("X"));

		// 实体表：把所有 type&0x1000 的对象和被过滤掉的原因列出来
		long mapPtr = rolePtr > 0x10000L ? instance.ReadInt64(rolePtr + Address.地图偏移) : 0L;
		long start = mapPtr > 0L ? instance.ReadInt64(mapPtr + Address.地图开始2) : 0L;
		long end = mapPtr > 0L ? instance.ReadInt64(mapPtr + Address.地图结束2) : 0L;
		w("map=0X" + mapPtr.ToString("X") + " start=0X" + start.ToString("X") + " end=0X" + end.ToString("X"));
		if (start <= 0L || end <= start)
		{
			w("实体表为空或指针无效 → 任何门都取不到");
			return;
		}
		int count = (int)((end - start) / 24);
		w("实体数=" + count);
		int doorLike = 0;
		int shown = 0;
		for (int i = 0; i < count && i < 512; i++)
		{
			long slot = start + i * 24;
			long obj = instance.ReadInt64(slot + 16) - 48;
			if (obj <= 0x10000L)
			{
				continue;
			}
			int type = 0;
			string name = "";
			try
			{
				type = instance.ReadInt(obj + Address.类型偏移);
				name = instance.ReadString(obj + Address.名称偏移, 40);
			}
			catch
			{
				continue;
			}
			bool isDoorLike = (type & 0x1000) != 0;
			if (isDoorLike)
			{
				doorLike++;
			}
			if (!isDoorLike && shown >= 12)
			{
				continue;
			}
			CoordinateType coor = Data.GetObjectCoordinate(obj);
			bool plausible = Data.IsPlausiblePassDoor(coor, role);
			string why = plausible ? "可用" : RejectReason(coor, role);
			w("  [" + i + "] obj=0X" + obj.ToString("X") + " 类型=0X" + type.ToString("X") + (isDoorLike ? " 门位" : "") + " 名称=" + name + " 坐标=(" + coor.X + "," + coor.Y + ") " + why);
			shown++;
		}
		w("type&0x1000 的对象共 " + doorLike + " 个（上面未过滤地列了前若干个）");
	}

	private static string JoinDoors(List<CoordinateType> doors)
	{
		if (doors == null || doors.Count == 0)
		{
			return "(无)";
		}
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < doors.Count; i++)
		{
			if (i > 0)
			{
				sb.Append(" ");
			}
			sb.Append("(").Append(doors[i].X).Append(",").Append(doors[i].Y).Append(")");
		}
		return sb.ToString();
	}

	/// <summary>复刻 <c>Data.IsPlausiblePassDoor</c> 的分支，指出具体被哪一条拦下。</summary>
	private static string RejectReason(CoordinateType door, CoordinateType me)
	{
		if (door.X == 0 && door.Y == 0)
		{
			return "拒:(0,0)";
		}
		if (!Data.IsPlausibleRoleCoordinate(me))
		{
			return "拒:角色坐标不可信(" + me.X + "," + me.Y + ")";
		}
		if (door.X < -500 || door.X > 8000)
		{
			return "拒:X越界(" + door.X + ")";
		}
		if (door.Y < -80 || door.Y > 1200)
		{
			return "拒:Y越界(" + door.Y + ")";
		}
		if (Math.Abs(door.Y - me.Y) > 320)
		{
			return "拒:与角色Y差>320(" + (door.Y - me.Y) + ")";
		}
		if (Data.IsPassDoorBehind(door, me))
		{
			return "拒:判在身后 dx=" + (door.X - me.X) + " dy=" + (door.Y - me.Y);
		}
		int dx = door.X - me.X;
		int dy = door.Y - me.Y;
		if (Math.Abs(dx) >= Math.Abs(dy) && me.X > 350 && dx < 100)
		{
			return "拒:水平图门在近处(me.X=" + me.X + " dx=" + dx + ")";
		}
		return "拒:其它";
	}
}
