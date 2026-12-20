using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;
using WindowsFormsApp_ReadOnly.Window;

namespace WindowsFormsApp_ReadOnly;

/// <summary>
/// 程序入口。
/// 命令行检表、键鼠测试和内存探测分在 Program.Cli、Program.Input、Program.Probe。
/// </summary>
internal static partial class Program
{
	/// <summary>
	/// message。
	/// </summary>
	private static string message = ">>>免责声明\n1. 免责范围\n本软件按“现状”提供，开发者/公司不对其适用性、可靠性、准确性或完整性作任何明示或暗示的保证。\n用户须自行承担使用本软件的所有风险及后果，包括但不限于数据丢失、系统故障或其他直接或间接损失。\n2. 责任限制\n在任何情况下，开发者/公司均不对因使用或无法使用本软件导致的任何索赔、损害（包括利润损失、业务中断、信息丢失等）承担法律责任，即使已被告知可能发生此类损害。\n3. 用户责任\n用户应确保使用本软件符合当地法律法规，并自行负责因不当使用（如违反第三方权利、传播恶意内容等）所产生的一切责任。\n4. 第三方服务\n若软件集成或链接至第三方服务（如API、网站等），开发者/公司不控制且不承担其内容、隐私政策或故障责任。用户应自行审查第三方条款。\n5. 功能变更与终止\n开发者/公司保留随时修改、暂停或终止软件部分或全部功能的权力，无需提前通知，且不因此对用户或第三方承担责任。\n\n\n点击‘是’视为已阅读以上内容并接受！";

	/// <summary>
	/// single单例。
	/// </summary>
	private static Mutex _singleInstance;

	/// <summary>
	/// 日志。
	/// </summary>
	private static void Log(string step)
	{
		Diag.Log(step);
	}

	/// <summary>
	/// 确保已提权。
	/// </summary>
	private static bool EnsureElevated()
	{
		if (AdminUtil.IsElevated())
		{
			Log("elevated=True");
			return true;
		}
		Log("elevated=False -> relaunch with runas");
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = Application.ExecutablePath,
				UseShellExecute = true,
				Verb = "runas",
				WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
			};
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs.Length > 1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 1; i < commandLineArgs.Length; i++)
				{
					stringBuilder.Append('"').Append(commandLineArgs[i]).Append("\" ");
				}
				processStartInfo.Arguments = stringBuilder.ToString();
			}
			Process.Start(processStartInfo);
			Log("runas started ok -> this instance exits");
		}
		catch (Exception ex)
		{
			Log("runas FAIL: " + ex.Message);
			MessageBox.Show("Pilot 需要以管理员身份运行（要读取 VMware 虚拟机内存）。\r\n请右键程序 → 以管理员身份运行。", "需要管理员权限", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		return false;
	}

	/// <summary>
	/// 快速表检查与治疗。
	/// </summary>
	private static bool QuickTableCheckAndHeal()
	{
		try
		{
			if (!DRV.Instance.EnsureGameProcess("DNF.exe"))
			{
				// 允许「先连 hook、后开游戏」：这里不打断，只记一条日志；
				// AotuThread 主循环会每 5 秒静默补绑 DNF.exe。
				Log("QuickTableCheck skipped: DNF.exe not attached yet (guest game not started; auto-attach armed)");
				WindowsFormsApp_ReadOnly.Tool.Log.ToMainWarning("⚠️ 访客内还没有 DNF.exe：跳过基址快检，游戏启动后会自动补绑");
				return true;
			}
			long role = Data.GetRolePtr();
			string name = Data.GetObjectName(role, isGoods: false);
			int maxHp = Data.GetRoleMaxBlood();
			int hp = Data.GetRoleBlood();
			bool ok = role != 0 && !string.IsNullOrWhiteSpace(name) && maxHp > 0 && hp > 0 && hp <= maxHp;
			Log("QuickTableCheck role=0x" + role.ToString("X") + " name='" + name + "' hp=" + hp + "/" + maxHp + " ok=" + ok);
			if (ok)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			Log("QuickTableCheck EX: " + ex.Message);
		}
		DialogResult dialogResult = MessageBox.Show("检测到基址表与当前游戏版本可能不匹配（角色链/血量链读不出）。\n是否执行一键版更自愈 relocate_auto.ps1？\n完成后需重启本程序加载新表。", "基址表快检失败", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
		Log("QuickTableCheck heal dialog=" + dialogResult.ToString());
		if (dialogResult != DialogResult.Yes)
		{
			Log("QuickTableCheck user continue with possibly-stale table");
			return true;
		}
		try
		{
			string root = "E:\\WorkflowGame\\DXF";
			ProcessStartInfo startInfo = new ProcessStartInfo("pwsh.exe", "-NoProfile -ExecutionPolicy Bypass -File " + root + "\\脚本\\relocate_auto.ps1")
			{
				WorkingDirectory = root,
				UseShellExecute = false
			};
			Process process = Process.Start(startInfo);
			if (process != null)
			{
				process.WaitForExit();
				Log("relocate_auto exit=" + process.ExitCode);
				MessageBox.Show("版更自愈执行完成（exit=" + process.ExitCode + "）。\n请重启本程序加载新基址表。", "自愈完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
				process.Dispose();
			}
		}
		catch (Exception ex2)
		{
			Log("relocate_auto EX: " + ex2.Message);
			MessageBox.Show("自愈执行失败：" + ex2.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		return false;
	}

	/// <summary>
	/// 主。
	/// </summary>
	[STAThread]
	private static void Main()
	{
		Log("== Main entry ==  pid=" + Process.GetCurrentProcess().Id);
		ActionLog.Init();
		ActionLog.Step("程序", "启动", "参数=" + string.Join(" ", Environment.GetCommandLineArgs()));
		if (!EnsureElevated())
		{
			return;
		}
		AdminUtil.TryEnableDebugPrivilege();
		DmaNativeBootstrap.Ensure();
		if (TryRunWyDiag() || TryRunReleaseAll() || TryRunDmaProbe() || TryRunCheckTable() || TryRunDumpAll() || TryRunMap() || TryRunScanWindows() || TryRunTeamState() || TryRunShot() || TryRunInputTest() || TryRunEntPos() || TryRunRoomLoop() || TryRunEntDump() || TryRunGoto() || TryRunCoordScan() || TryRunMoveScan() || TryRunProbe() || TryRunWalkTest())
		{
			return;
		}
		_singleInstance = new Mutex(initiallyOwned: true, "Global\\Pilot领航_SingleInstance", out var createdNew);
		if (!createdNew)
		{
			ActionLog.Step("程序", "退出", "已有实例在运行");
			Log("already running -> exit (another instance holds the mutex)");
			return;
		}
		try
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			Log("visual styles ok");
		}
		catch (Exception ex)
		{
			Log("visual styles FAIL: " + ex.Message);
		}
		Log("showing disclaimer");
		DialogResult dialogResult = DialogResult.No;
		try
		{
			dialogResult = (DisclaimerForm.Confirm(message) ? DialogResult.Yes : DialogResult.No);
		}
		catch (Exception ex2)
		{
			Log("disclaimer form FAIL: " + ex2.Message + " -> fallback MessageBox");
			dialogResult = MessageBox.Show(message, "免责声明！", MessageBoxButtons.YesNo);
		}
		Log("disclaimer result=" + dialogResult);
		try
		{
			if (dialogResult != DialogResult.Yes)
			{
				ActionLog.Step("程序", "退出", "用户拒绝免责声明");
				Log("user declined disclaimer -> exit");
				return;
			}
			bool flag = true;
			if (Login.UseQpCard)
			{
				Log("loading native dll (MemoryDllLoader)");
				bool flag2 = MemoryDllLoader.LoadLibraryDLL();
				Log("MemoryDllLoader => " + flag2);
				if (!flag2)
				{
					Log("native dll load failed -> exit");
					return;
				}
				Log("showing LoginForm");
				using LoginForm loginForm = new LoginForm();
				DialogResult dialogResult2 = loginForm.ShowDialog();
				Log("LoginForm result=" + dialogResult2.ToString() + " success=" + loginForm.LoginSuccess);
				flag = dialogResult2 == DialogResult.OK && loginForm.LoginSuccess;
			}
			else
			{
				Log("本地模式：跳过 QP 模块与卡密登录，基址来自 AddressData.txt");
			}
			if (flag)
			{
				Log("showing ConnectionSelectorForm");
				using ConnectionSelectorForm connectionSelectorForm = new ConnectionSelectorForm();
				DialogResult dialogResult3 = connectionSelectorForm.ShowDialog();
				Log("ConnectionSelectorForm result=" + dialogResult3.ToString() + " connected=" + connectionSelectorForm.Connected + " mode=" + connectionSelectorForm.Mode.ToString() + " host=" + connectionSelectorForm.HostName);
				if (dialogResult3 == DialogResult.OK && connectionSelectorForm.Connected)
				{
					if (!QuickTableCheckAndHeal())
					{
						Log("QuickTableCheck requested heal -> exit (restart to reload table)");
						return;
					}
					Log("Application.Run(MainForm) host=" + connectionSelectorForm.HostName);
					MainForm mainForm = new MainForm(connectionSelectorForm.HostName, connectionSelectorForm.CompatIndex);
					mainForm.SetMonitorFeatureEnabled(connectionSelectorForm.Mode == ConnectionMode.LocalNetwork || !string.IsNullOrEmpty(connectionSelectorForm.HostName));
					Application.Run(mainForm);
					Log("MainForm closed");
				}
			}
			Log("flow finished -> exit");
		}
		catch (Exception ex3)
		{
			Log("EXCEPTION: " + ex3);
			MessageBox.Show("程序发生错误：" + ex3.Message);
			Environment.Exit(1);
		}
	}
}







