using System;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Services.License;

/// <summary>
/// 通用密码学服务接口
/// 提供RSA签名、AES加密、设备指纹生成等密码学操作
/// </summary>
public interface ICryptographicService
{
    #region RSA 签名和验证

    /// <summary>
    /// 使用RSA私钥生成数字签名
    /// </summary>
    /// <param name="data">要签名的数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Base64编码的数字签名</returns>
    Task<string> SignDataAsync(string data, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用RSA私钥生成数字签名（字节数组）
    /// </summary>
    /// <param name="data">要签名的数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Base64编码的数字签名</returns>
    Task<string> SignDataAsync(byte[] data, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用RSA公钥验证数字签名
    /// </summary>
    /// <param name="data">原始数据</param>
    /// <param name="signature">Base64编码的数字签名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> VerifySignatureAsync(string data, string signature, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用RSA公钥验证数字签名（字节数组）
    /// </summary>
    /// <param name="data">原始数据</param>
    /// <param name="signature">Base64编码的数字签名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> VerifySignatureAsync(byte[] data, string signature, CancellationToken cancellationToken = default);

    #endregion

    #region AES 加密和解密

    /// <summary>
    /// 使用AES-256-GCM加密数据
    /// </summary>
    /// <param name="plainText">明文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>加密结果，包含密文、随机数和认证标签</returns>
    Task<EncryptionResult> EncryptAsync(string plainText, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用AES-256-GCM加密数据（字节数组）
    /// </summary>
    /// <param name="plainBytes">明文字节数组</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>加密结果，包含密文、随机数和认证标签</returns>
    Task<EncryptionResult> EncryptAsync(byte[] plainBytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用AES-256-GCM解密数据
    /// </summary>
    /// <param name="encryptionResult">加密结果</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解密后的明文</returns>
    Task<string> DecryptAsync(EncryptionResult encryptionResult, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用AES-256-GCM解密数据返回字节数组
    /// </summary>
    /// <param name="encryptionResult">加密结果</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解密后的字节数组</returns>
    Task<byte[]> DecryptToBytesAsync(EncryptionResult encryptionResult, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从Base64字符串解密数据（兼容方法）
    /// </summary>
    /// <param name="encryptedData">Base64编码的加密数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解密后的明文</returns>
    Task<string> DecryptFromBase64Async(string encryptedData, CancellationToken cancellationToken = default);

    #endregion

    #region 校验码生成和验证

    /// <summary>
    /// 生成CRC32校验码
    /// </summary>
    /// <param name="data">输入数据</param>
    /// <returns>十六进制格式的CRC32校验码</returns>
    string GenerateCrc32Checksum(string data);

    /// <summary>
    /// 验证CRC32校验码
    /// </summary>
    /// <param name="data">原始数据</param>
    /// <param name="checksum">校验码</param>
    /// <returns>验证结果</returns>
    bool VerifyCrc32Checksum(string data, string checksum);

    /// <summary>
    /// 生成Luhn算法校验位
    /// </summary>
    /// <param name="digits">数字序列</param>
    /// <returns>校验位</returns>
    int GenerateLuhnCheckDigit(string digits);

    /// <summary>
    /// 验证Luhn算法校验位
    /// </summary>
    /// <param name="digits">包含校验位的完整数字序列</param>
    /// <returns>验证结果</returns>
    bool VerifyLuhnCheckDigit(string digits);

    /// <summary>
    /// 生成自定义校验码
    /// </summary>
    /// <param name="data">输入数据</param>
    /// <param name="salt">盐值</param>
    /// <param name="length">校验码长度</param>
    /// <returns>校验码</returns>
    string GenerateCustomChecksum(string data, string salt = null, int length = 4);

    /// <summary>
    /// 验证自定义校验码
    /// </summary>
    /// <param name="data">原始数据</param>
    /// <param name="checksum">校验码</param>
    /// <param name="salt">盐值</param>
    /// <returns>验证结果</returns>
    bool VerifyCustomChecksum(string data, string checksum, string salt = null);

    #endregion

    #region 设备指纹生成

    /// <summary>
    /// 生成基础设备指纹
    /// </summary>
    /// <param name="userAgent">用户代理字符串</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>设备指纹</returns>
    string GenerateDeviceFingerprint(string userAgent, string ipAddress);

    /// <summary>
    /// 生成扩展设备指纹
    /// </summary>
    /// <param name="userAgent">用户代理字符串</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="screenResolution">屏幕分辨率</param>
    /// <param name="timeZone">时区</param>
    /// <param name="language">语言</param>
    /// <param name="additionalData">其他数据</param>
    /// <returns>设备指纹</returns>
    string GenerateDeviceFingerprint(
        string userAgent,
        string ipAddress,
        string screenResolution = null,
        string timeZone = null,
        string language = null,
        string additionalData = null);

    /// <summary>
    /// 生成硬件设备指纹
    /// </summary>
    /// <param name="hardwareInfo">硬件信息</param>
    /// <returns>硬件设备指纹</returns>
    string GenerateHardwareFingerprint(HardwareInfo hardwareInfo);

    #endregion

    #region 安全随机数和哈希

    /// <summary>
    /// 生成密码学安全的随机字节数组
    /// </summary>
    /// <param name="length">字节长度</param>
    /// <returns>随机字节数组</returns>
    byte[] GenerateSecureRandomBytes(int length);

    /// <summary>
    /// 生成密码学安全的随机字符串（Base64编码）
    /// </summary>
    /// <param name="length">字节长度</param>
    /// <returns>Base64编码的随机字符串</returns>
    string GenerateSecureRandomString(int length = 32);

    /// <summary>
    /// 生成自定义字符集的随机字符串
    /// </summary>
    /// <param name="length">字符长度</param>
    /// <param name="characterSet">字符集</param>
    /// <returns>随机字符串</returns>
    string GenerateRandomString(int length, string characterSet);

    /// <summary>
    /// 计算SHA256哈希
    /// </summary>
    /// <param name="data">输入数据</param>
    /// <returns>十六进制格式的哈希值</returns>
    string ComputeSha256Hash(string data);

    /// <summary>
    /// 计算SHA512哈希
    /// </summary>
    /// <param name="data">输入数据</param>
    /// <returns>十六进制格式的哈希值</returns>
    string ComputeSha512Hash(string data);

    /// <summary>
    /// 计算HMAC-SHA256
    /// </summary>
    /// <param name="data">输入数据</param>
    /// <param name="key">密钥</param>
    /// <returns>十六进制格式的HMAC值</returns>
    string ComputeHmacSha256(string data, string key);

    /// <summary>
    /// 使用PBKDF2派生密钥
    /// </summary>
    /// <param name="password">密码</param>
    /// <param name="salt">盐值</param>
    /// <param name="iterations">迭代次数</param>
    /// <param name="keyLength">密钥长度（字节）</param>
    /// <returns>派生的密钥</returns>
    byte[] DeriveKeyPbkdf2(string password, byte[] salt, int iterations = 100000, int keyLength = 32);

    #endregion

    #region 密钥管理

    /// <summary>
    /// 生成RSA密钥对
    /// </summary>
    /// <param name="keySize">密钥长度（位）</param>
    /// <returns>密钥对信息</returns>
    Task<KeyPairInfo> GenerateRsaKeyPairAsync(int keySize = 2048);

    /// <summary>
    /// 生成AES密钥
    /// </summary>
    /// <param name="keySize">密钥长度（位）</param>
    /// <returns>Base64编码的AES密钥</returns>
    string GenerateAesKey(int keySize = 256);

    /// <summary>
    /// 验证密钥格式
    /// </summary>
    /// <param name="key">密钥</param>
    /// <param name="keyType">密钥类型</param>
    /// <returns>验证结果</returns>
    bool ValidateKeyFormat(string key, KeyType keyType);

    /// <summary>
    /// 安全清除敏感数据
    /// </summary>
    /// <param name="data">敏感数据数组</param>
    void SecureClear(byte[] data);

    #endregion
}

/// <summary>
/// 加密结果
/// </summary>
public class EncryptionResult
{
    /// <summary>
    /// 加密后的数据（Base64编码）
    /// </summary>
    public string EncryptedData { get; set; } = string.Empty;

    /// <summary>
    /// 初始化向量/随机数（Base64编码）
    /// </summary>
    public string Nonce { get; set; } = string.Empty;

    /// <summary>
    /// 认证标签（Base64编码，仅GCM模式）
    /// </summary>
    public string Tag { get; set; } = string.Empty;

    /// <summary>
    /// 序列化为JSON字符串
    /// </summary>
    /// <returns>JSON字符串</returns>
    public string ToJson()
    {
        return System.Text.Json.JsonSerializer.Serialize(this);
    }

    /// <summary>
    /// 从JSON字符串反序列化
    /// </summary>
    /// <param name="json">JSON字符串</param>
    /// <returns>加密结果对象</returns>
    public static EncryptionResult? FromJson(string json)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<EncryptionResult>(json);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 序列化为Base64字符串（兼容格式）
    /// </summary>
    /// <returns>Base64编码的序列化数据</returns>
    public string ToBase64()
    {
        var json = ToJson();
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json));
    }

    /// <summary>
    /// 从Base64字符串反序列化
    /// </summary>
    /// <param name="base64">Base64编码的序列化数据</param>
    /// <returns>加密结果对象</returns>
    public static EncryptionResult? FromBase64(string base64)
    {
        try
        {
            var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            return FromJson(json);
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// 密钥对信息
/// </summary>
public class KeyPairInfo
{
    /// <summary>
    /// 私钥（PEM格式）
    /// </summary>
    public string PrivateKey { get; set; } = string.Empty;

    /// <summary>
    /// 公钥（PEM格式）
    /// </summary>
    public string PublicKey { get; set; } = string.Empty;

    /// <summary>
    /// 密钥长度（位）
    /// </summary>
    public int KeySize { get; set; }

    /// <summary>
    /// 密钥指纹（SHA256哈希）
    /// </summary>
    public string Fingerprint { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 硬件信息
/// </summary>
public class HardwareInfo
{
    /// <summary>
    /// CPU信息
    /// </summary>
    public string CpuInfo { get; set; } = string.Empty;

    /// <summary>
    /// 内存信息
    /// </summary>
    public string MemoryInfo { get; set; } = string.Empty;

    /// <summary>
    /// 磁盘序列号
    /// </summary>
    public string DiskSerial { get; set; } = string.Empty;

    /// <summary>
    /// 主板序列号
    /// </summary>
    public string MotherboardSerial { get; set; } = string.Empty;

    /// <summary>
    /// MAC地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;

    /// <summary>
    /// BIOS序列号
    /// </summary>
    public string BiosSerial { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统信息
    /// </summary>
    public string OsInfo { get; set; } = string.Empty;

    /// <summary>
    /// 其他硬件信息
    /// </summary>
    public string AdditionalInfo { get; set; } = string.Empty;
}

/// <summary>
/// 密钥类型
/// </summary>
public enum KeyType
{
    /// <summary>
    /// RSA私钥
    /// </summary>
    RsaPrivate,

    /// <summary>
    /// RSA公钥
    /// </summary>
    RsaPublic,

    /// <summary>
    /// AES密钥
    /// </summary>
    Aes,

    /// <summary>
    /// HMAC密钥
    /// </summary>
    Hmac
}