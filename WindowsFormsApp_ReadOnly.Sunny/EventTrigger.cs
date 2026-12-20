#nullable enable annotations

namespace WindowsFormsApp_ReadOnly.Sunny;

/// <summary>
/// 事件触发器。
/// </summary>
public class EventTrigger
{
	/// <summary>
	/// cd清空封包数据。
	/// </summary>
	public static readonly byte[] _cdClearPacketData = new byte[32]
	{
		1, 62, 7, 32, 0, 0, 0, 38, 205, 31,
		149, 38, 205, 31, 149, 0, 80, 125, 191, 229,
		183, 20, 224, 92, 179, 35, 33, 108, 41, 200,
		84, 140
	};

	/// <summary>
	/// is抓取活动。
	/// </summary>
	public static bool _isCaptureActive = false;

	/// <summary>
	/// capturePattern。
	/// </summary>
	public static byte[]? _capturePattern = null;

	/// <summary>
	/// captured封包数量。
	/// </summary>
	public static int _capturedPacketCount = 0;

	/// <summary>
	/// capture增益是否启用。
	/// </summary>
	public static bool _captureBuffEnabled = false;

	/// <summary>
	/// capture地图是否启用。
	/// </summary>
	public static bool _captureMapEnabled = false;

	/// <summary>
	/// buffPattern。
	/// </summary>
	public static readonly byte[] _buffPattern = new byte[4] { 0, 137, 8, 40 };

	/// <summary>
	/// mapPattern。
	/// </summary>
	public static readonly byte[] _mapPattern = new byte[4] { 0, 137, 8, 104 };

	/// <summary>
	/// dungeonPattern。
	/// </summary>
	public static readonly byte[] _dungeonPattern = new byte[5] { 0, 79, 4, 32, 0 };

	/// <summary>
	/// dungeonDetection是否启用。
	/// </summary>
	public static bool _dungeonDetectionEnabled = true;

	/// <summary>
	/// enter副本Pattern。
	/// </summary>
	public static readonly byte[] _enterDungeonPattern = new byte[7] { 0, 48, 6, 32, 0, 0, 0 };

	/// <summary>
	/// clear副本Pattern。
	/// </summary>
	public static readonly byte[] _clearDungeonPattern = new byte[7] { 1, 69, 0, 24, 0, 0, 0 };

	/// <summary>
	/// exit副本Pattern。
	/// </summary>
	public static readonly byte[] _exitDungeonPattern = new byte[7] { 0, 57, 5, 56, 0, 0, 0 };

	/// <summary>
	/// bossDeathPattern。
	/// </summary>
	public static readonly byte[] _bossDeathPattern = new byte[7] { 0, 23, 1, 32, 0, 0, 0 };

	/// <summary>
	/// clear卡密Pattern。
	/// </summary>
	public static readonly byte[] _clearCardPattern = new byte[7] { 1, 70, 0, 48, 0, 0, 0 };

	/// <summary>
	/// cardFlipPattern。
	/// </summary>
	public static readonly byte[] _cardFlipPattern = new byte[7] { 1, 71, 0, 56, 0, 0, 0 };

	/// <summary>
	/// retryChallengePattern。
	/// </summary>
	public static readonly byte[] _retryChallengePattern = new byte[7] { 1, 72, 0, 32, 0, 0, 0 };

	/// <summary>
	/// enter副本Detection是否启用。
	/// </summary>
	public static bool _enterDungeonDetectionEnabled = true;

	/// <summary>
	/// channelPattern。
	/// </summary>
	public static readonly byte[] _channelPattern = new byte[4] { 0, 217, 1, 40 };

	/// <summary>
	/// current频道Feature。
	/// </summary>
	public static string _currentChannelFeature = "";

	/// <summary>
	/// current频道端口。
	/// </summary>
	public static string _currentChannelPort = "";

	/// <summary>
	/// current频道编号。
	/// </summary>
	public static string _currentChannelId = "";

	/// <summary>
	/// target频道Feature。
	/// </summary>
	public static string _targetChannelFeature = "";

	/// <summary>
	/// channelDetection是否启用。
	/// </summary>
	public static bool _channelDetectionEnabled = true;

	/// <summary>
	/// service端口Pattern。
	/// </summary>
	public static readonly byte[] _servicePortPattern = new byte[7] { 1, 18, 6, 29, 0, 0, 0 };

	/// <summary>
	/// durabilityPattern。
	/// </summary>
	public static readonly byte[] _durabilityPattern = new byte[7] { 1, 48, 0, 21, 0, 0, 0 };

	/// <summary>
	/// durability数量。
	/// </summary>
	public static int _durabilityCount = 0;

	/// <summary>
	/// service端口。
	/// </summary>
	public static string _servicePort = "";

	/// <summary>
	/// is在副本。
	/// </summary>
	public static bool _isInDungeon = false;
}
