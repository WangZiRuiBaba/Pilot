using SunnyNetlibray.Internal;

namespace SunnyNetlibray;

/// <summary>
/// 证书管理器
/// 提供 SSL/TLS 证书的创建、加载、导出等功能
/// </summary>
public class CertManager
{
	/// <summary>
	/// 不需要客户端证书
	/// </summary>
	public const int NoClientCert = 0;

	/// <summary>
	/// 请求客户端证书（可选）
	/// </summary>
	public const int RequestClientCert = 1;

	/// <summary>
	/// 要求任意客户端证书
	/// </summary>
	public const int RequireAnyClientCert = 2;

	/// <summary>
	/// 如果提供了客户端证书则验证
	/// </summary>
	public const int VerifyClientCertIfGiven = 3;

	/// <summary>
	/// 要求并验证客户端证书
	/// </summary>
	public const int RequireAndVerifyClientCert = 4;

	/// <summary>
	/// context。
	/// </summary>
	private long _context;

	public CertManager()
	{
		_context = Bridge.CreateCertificate();
		SetInsecureSkipVerify();
	}

	~CertManager()
	{
		Bridge.RemoveCertificate(_context);
	}

	/// <summary>
	/// 加载P12Certificate。
	/// </summary>
	public bool LoadP12Certificate(string p12FilePath, string password)
	{
		return Bridge.LoadP12Certificate(_context, p12FilePath, password);
	}

	/// <summary>
	/// 加载横坐标509Certificate。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public bool LoadX509Certificate(string host, string ca, string key)
	{
		return Bridge.LoadX509Certificate(_context, host, ca, key);
	}

	/// <summary>
	/// 加载横坐标509Certificate。
	/// </summary>
	/// <param name="key">虚拟键或 WinForms 键。</param>
	public bool LoadX509Certificate(string ca, string key)
	{
		return LoadX509Certificate("", ca, key);
	}

	/// <summary>
	/// 加载横坐标509按键对。
	/// </summary>
	public bool LoadX509KeyPair(string caPath, string keyPath)
	{
		return Bridge.LoadX509KeyPair(_context, caPath, keyPath);
	}

	/// <summary>
	/// 设置在secure跳过Verify。
	/// </summary>
	public void SetInsecureSkipVerify(bool skip = true)
	{
		Bridge.SetInsecureSkipVerify(_context, skip);
	}

	/// <summary>
	/// 设置服务端名称。
	/// </summary>
	public bool SetServerName(string serverName)
	{
		return Bridge.SetServerName(_context, serverName);
	}

	/// <summary>
	/// 获取服务端名称。
	/// </summary>
	public string GetServerName()
	{
		return Bridge.GetServerName(_context);
	}

	/// <summary>
	/// 获取Common名称。
	/// </summary>
	public string GetCommonName()
	{
		return Bridge.GetCommonName(_context);
	}

	/// <summary>
	/// 添加CertPool路径。
	/// </summary>
	public bool AddCertPoolPath(string filePath)
	{
		return Bridge.AddCertPoolPath(_context, filePath);
	}

	/// <summary>
	/// 添加CertPool文本。
	/// </summary>
	public bool AddCertPoolText(string trustedCertContent)
	{
		return Bridge.AddCertPoolText(_context, trustedCertContent);
	}

	/// <summary>
	/// 设置CipherSuites。
	/// </summary>
	public bool SetCipherSuites(string suites)
	{
		return Bridge.SetCipherSuites(_context, suites);
	}

	/// <summary>
	/// 添加客户端Auth。
	/// </summary>
	public bool AddClientAuth(int authType)
	{
		return Bridge.AddClientAuth(_context, authType);
	}

	/// <summary>
	/// 重置。
	/// </summary>
	public void Reset()
	{
		Bridge.RemoveCertificate(_context);
		_context = Bridge.CreateCertificate();
		SetInsecureSkipVerify();
	}

	/// <summary>
	/// Context。
	/// </summary>
	public long Context()
	{
		return _context;
	}

	/// <summary>
	/// 创建Certificate。
	/// </summary>
	public bool CreateCertificate(string domainName, string country = "CN", string organization = "Sunny", string department = "Sunny", string province = "BeiJing", string city = "BeiJing", int expirationDays = 3650)
	{
		return Bridge.CreateCA(_context, country, organization, department, province, domainName, city, expirationDays);
	}

	/// <summary>
	/// Export公开按键。
	/// </summary>
	public string ExportPublicKey()
	{
		return Bridge.ExportPub(_context);
	}

	/// <summary>
	/// Export私有按键。
	/// </summary>
	public string ExportPrivateKey()
	{
		return Bridge.ExportKEY(_context);
	}

	/// <summary>
	/// ExportCA。
	/// </summary>
	public string ExportCA()
	{
		return Bridge.ExportCA(_context);
	}

	/// <summary>
	/// ExportP12。
	/// </summary>
	public bool ExportP12(string savePath, string p12Password)
	{
		return Bridge.ExportP12(_context, savePath, p12Password);
	}
}
