using System;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Game
{
	/// <summary>
	/// 城镇/副本变速执行端。
	/// <para>
	/// 语义来源：WeChat6.16 混淆类型 <c>_0D2D02A0</c>（<c>internal static class</c>）。
	/// 混淆名 → 语义名对照：
	/// <list type="bullet">
	/// <item><c>_3D19100F</c> → <see cref="Apply"/></item>
	/// <item><c>_219B363E</c> → <see cref="Tick"/></item>
	/// <item><c>_6E29D58E</c> → <see cref="Restore"/></item>
	/// <item><c>D91A3E17</c> → <see cref="IsInGame"/></item>
	/// <item><c>_63325EA5</c> → <see cref="SetSpeed"/></item>
	/// <item><c>_7B2ECE0C</c> → <see cref="RestoreInternal"/></item>
	/// <item><c>_8ABCC13D</c> → <see cref="SpeedAddress"/></item>
	/// <item><c>DA387B10</c> → <see cref="NormalValue"/></item>
	/// <item><c>_2188E5A7</c> → <see cref="savedBytes"/></item>
	/// <item><c>_50BBCA08</c> → <see cref="active"/></item>
	/// <item><c>_3A19751F</c> → <see cref="gate"/></item>
	/// </list>
	/// </para>
	/// <para>
	/// 原理：DNF 的移速倍率以 <c>float</c> 常量存在代码段 <see cref="SpeedAddress"/>（0x140000FF0），
	/// 原值 <see cref="NormalValue"/>（0.001）。写入 <c>倍率 × 0.001 + 0.001</c> 即可改变移速；
	/// 同时在 <c>Address.HOOK城镇移速 + 4</c> 处写入 <see cref="BuildOffset"/> 标记（int），
	/// 用于下次还原时判断"这段代码确实是本程序改过的"。
	/// 备份原始 int 以支持精确还原。
	/// </para>
	/// </summary>
	internal static class SpeedHack
	{
		/// <summary>移速倍率常量在游戏代码段的绝对地址（0x140000FF0）。</summary>
		internal const long SpeedAddress = 5368713200L;

		/// <summary>移速倍率原始值（1.0 倍 = 0.001）。</summary>
		internal const float NormalValue = 0.001f;

		/// <summary>被改动前的原始 4 字节，用于还原。</summary>
		internal static byte[] savedBytes;

		/// <summary>当前是否处于"已加速"状态，供定时器判断是否需要续写。</summary>
		internal static volatile bool active;

		/// <summary>读改写保护锁。</summary>
		internal static readonly object gate = new object();

		/// <summary>
		/// 按当前配置应用变速。未开启或（配置了"仅副本"且不在游戏内）则还原。
		/// </summary>
		public static void Apply()
		{
			lock (gate)
			{
				if (!Config.g_Speed || (Config.g_SpeedTown && !IsInGame()))
				{
					RestoreInternal();
					return;
				}
				active = false;
				SetSpeed(Config.g_SpeedMultiplier);
			}
		}

		/// <summary>续写最小间隔（毫秒）。样本在坐标等待循环里每轮调一次，Pilot 循环 30ms 一轮，必须节流。</summary>
		internal const int TickIntervalMs = 200;

		/// <summary>上次续写时刻（<see cref="Environment.TickCount"/>）。</summary>
		private static int _lastTickAt = Environment.TickCount;

		/// <summary>
		/// 状态机循环里调用：处于已加速状态时续写（防止游戏自身回写覆盖）。
		/// 语义对应样本 <c>_219B363E</c>，调用点已按 <see cref="TickIntervalMs"/> 节流。
		/// </summary>
		public static void Tick()
		{
			if (!active)
			{
				return;
			}
			int now = Environment.TickCount;
			if (unchecked(now - _lastTickAt) < TickIntervalMs)
			{
				return;
			}
			_lastTickAt = now;
			Apply();
		}

		/// <summary>
		/// 强制还原原始倍率。
		/// </summary>
		public static void Restore()
		{
			lock (gate)
			{
				RestoreInternal();
			}
		}

		/// <summary>
		/// 是否处于游戏内（副本 3 或 19 状态）。
		/// </summary>
		internal static bool IsInGame()
		{
			int status = Data.GetGameStatus();
			if (status != 3)
			{
				return status == 19;
			}
			return true;
		}

		/// <summary>
		/// 倍率标记值：代码地址与 HOOK 基址之间的间距（int）。
		/// </summary>
		internal static int BuildOffset()
		{
			return (int)(SpeedAddress - Address.HOOK城镇移速 - 8);
		}

		/// <summary>
		/// 写入指定倍率。
		/// </summary>
		internal static void SetSpeed(int multiplier)
		{
			if (multiplier <= 0 || Address.HOOK城镇移速 <= 0)
			{
				return;
			}
			long flagAddress = Address.HOOK城镇移速 + 4;
			int offset = BuildOffset();
			float target = (float)((double)multiplier * 0.001 + 0.001);
			int currentFlag = DRV.Instance.ReadInt(flagAddress);
			float currentValue = DRV.Instance.ReadFloat(SpeedAddress);
			if (currentFlag == 0 || (currentFlag == offset && currentValue == target))
			{
				return;
			}
			if (currentValue != target)
			{
				DRV.Instance.WriteFloat(SpeedAddress, target);
				byte[] verify = DRV.Instance.ReadBytes(SpeedAddress, 1);
				if (verify.Length == 0 || verify[0] == 0)
				{
					return;
				}
			}
			if (currentFlag != offset)
			{
				if (savedBytes == null)
				{
					savedBytes = BitConverter.GetBytes(currentFlag);
				}
				DRV.Instance.WriteBytes(flagAddress, BitConverter.GetBytes(offset));
			}
		}

		/// <summary>
		/// 还原原始倍率与标记。
		/// </summary>
		internal static void RestoreInternal()
		{
			if (Address.HOOK城镇移速 <= 0)
			{
				return;
			}
			long flagAddress = Address.HOOK城镇移速 + 4;
			int offset = BuildOffset();
			int currentFlag = DRV.Instance.ReadInt(flagAddress);
			bool restored;
			if (currentFlag == 0)
			{
				if (savedBytes == null && !Config.g_Speed)
				{
					return;
				}
				restored = false;
			}
			else if (currentFlag != offset)
			{
				restored = true;
			}
			else
			{
				if (DRV.Instance.ReadFloat(SpeedAddress) != NormalValue)
				{
					DRV.Instance.WriteFloat(SpeedAddress, NormalValue);
				}
				if (savedBytes != null)
				{
					DRV.Instance.WriteBytes(flagAddress, savedBytes);
				}
				restored = DRV.Instance.ReadFloat(SpeedAddress) == NormalValue
					|| (savedBytes != null && DRV.Instance.ReadInt(flagAddress) == BitConverter.ToInt32(savedBytes, 0));
			}
			active = !restored;
		}
	}
}
