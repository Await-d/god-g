using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using GodApi.Domain.Services.License;

namespace GodApi.Infrastructure.Security;

/// <summary>
/// 密码学服务实现
/// 提供RSA签名、AES加密、设备指纹生成等密码学操作
/// </summary>
public class CryptographicService : ICryptographicService, IDisposable
{
    private readonly CryptographicServiceOptions _options;
    private readonly ILogger<CryptographicService> _logger;
    private readonly RandomNumberGenerator _randomNumberGenerator;
    private RSA? _rsaPrivate;
    private RSA? _rsaPublic;
    private bool _disposed;

    public CryptographicService(
        IOptions<CryptographicServiceOptions> options,
        ILogger<CryptographicService> logger)
    {
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _randomNumberGenerator = RandomNumberGenerator.Create();

        InitializeRsaKeys();
    }

    #region RSA 签名和验证

    /// <summary>
    /// 使用RSA私钥生成数字签名
    /// </summary>
    public async Task<string> SignDataAsync(string data, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(data))
            throw new ArgumentException("数据不能为空", nameof(data));

        var dataBytes = Encoding.UTF8.GetBytes(data);
        return await SignDataAsync(dataBytes, cancellationToken);
    }

    /// <summary>
    /// 使用RSA私钥生成数字签名（字节数组）
    /// </summary>
    public async Task<string> SignDataAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        if (data == null || data.Length == 0)
            throw new ArgumentException("数据不能为空", nameof(data));

        ThrowIfDisposed();
        EnsureRsaPrivateKey();

        try
        {
            return await Task.Run(() =>
            {
                var signature = _rsaPrivate!.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return Convert.ToBase64String(signature);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RSA签名生成失败，数据长度：{DataLength}", data.Length);
            throw new CryptographicException("签名生成失败", ex);
        }
    }

    /// <summary>
    /// 使用RSA公钥验证数字签名
    /// </summary>
    public async Task<bool> VerifySignatureAsync(string data, string signature, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(signature))
            return false;

        var dataBytes = Encoding.UTF8.GetBytes(data);
        return await VerifySignatureAsync(dataBytes, signature, cancellationToken);
    }

    /// <summary>
    /// 使用RSA公钥验证数字签名（字节数组）
    /// </summary>
    public async Task<bool> VerifySignatureAsync(byte[] data, string signature, CancellationToken cancellationToken = default)
    {
        if (data == null || data.Length == 0 || string.IsNullOrEmpty(signature))
            return false;

        ThrowIfDisposed();
        EnsureRsaPublicKey();

        try
        {
            return await Task.Run(() =>
            {
                var signatureBytes = Convert.FromBase64String(signature);
                return _rsaPublic!.VerifyData(data, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RSA签名验证失败，数据长度：{DataLength}", data.Length);
            return false;
        }
    }

    #endregion

    #region AES 加密和解密

    /// <summary>
    /// 使用AES-256-GCM加密数据
    /// </summary>
    public async Task<EncryptionResult> EncryptAsync(string plainText, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new ArgumentException("明文不能为空", nameof(plainText));

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        return await EncryptAsync(plainBytes, cancellationToken);
    }

    /// <summary>
    /// 使用AES-256-GCM加密数据（字节数组）
    /// </summary>
    public async Task<EncryptionResult> EncryptAsync(byte[] plainBytes, CancellationToken cancellationToken = default)
    {
        if (plainBytes == null || plainBytes.Length == 0)
            throw new ArgumentException("明文字节数组不能为空", nameof(plainBytes));

        ThrowIfDisposed();
        EnsureAesKey();

        try
        {
            return await Task.Run(() =>
            {
                using var aesGcm = new AesGcm(Convert.FromBase64String(_options.AesKey), AesGcm.TagByteSizes.MaxSize);

                var nonce = GenerateSecureRandomBytes(AesGcm.NonceByteSizes.MaxSize);
                var ciphertext = new byte[plainBytes.Length];
                var tag = new byte[AesGcm.TagByteSizes.MaxSize];

                aesGcm.Encrypt(nonce, plainBytes, ciphertext, tag);

                return new EncryptionResult
                {
                    EncryptedData = Convert.ToBase64String(ciphertext),
                    Nonce = Convert.ToBase64String(nonce),
                    Tag = Convert.ToBase64String(tag)
                };
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AES-GCM加密失败，数据长度：{DataLength}", plainBytes.Length);
            throw new CryptographicException("加密失败", ex);
        }
    }

    /// <summary>
    /// 使用AES-256-GCM解密数据
    /// </summary>
    public async Task<string> DecryptAsync(EncryptionResult encryptionResult, CancellationToken cancellationToken = default)
    {
        var decryptedBytes = await DecryptToBytesAsync(encryptionResult, cancellationToken);
        return Encoding.UTF8.GetString(decryptedBytes);
    }

    /// <summary>
    /// 使用AES-256-GCM解密数据返回字节数组
    /// </summary>
    public async Task<byte[]> DecryptToBytesAsync(EncryptionResult encryptionResult, CancellationToken cancellationToken = default)
    {
        if (encryptionResult == null)
            throw new ArgumentNullException(nameof(encryptionResult));

        if (string.IsNullOrEmpty(encryptionResult.EncryptedData) ||
            string.IsNullOrEmpty(encryptionResult.Nonce) ||
            string.IsNullOrEmpty(encryptionResult.Tag))
            throw new ArgumentException("加密结果不完整", nameof(encryptionResult));

        ThrowIfDisposed();
        EnsureAesKey();

        try
        {
            return await Task.Run(() =>
            {
                using var aesGcm = new AesGcm(Convert.FromBase64String(_options.AesKey), AesGcm.TagByteSizes.MaxSize);

                var nonce = Convert.FromBase64String(encryptionResult.Nonce);
                var ciphertext = Convert.FromBase64String(encryptionResult.EncryptedData);
                var tag = Convert.FromBase64String(encryptionResult.Tag);
                var plaintext = new byte[ciphertext.Length];

                aesGcm.Decrypt(nonce, ciphertext, tag, plaintext);

                return plaintext;
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AES-GCM解密失败");
            throw new CryptographicException("解密失败", ex);
        }
    }

    /// <summary>
    /// 从Base64字符串解密数据（兼容方法）
    /// </summary>
    public async Task<string> DecryptFromBase64Async(string encryptedData, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(encryptedData))
            throw new ArgumentException("加密数据不能为空", nameof(encryptedData));

        var encryptionResult = EncryptionResult.FromBase64(encryptedData);
        if (encryptionResult == null)
            throw new ArgumentException("无效的加密数据格式", nameof(encryptedData));

        return await DecryptAsync(encryptionResult, cancellationToken);
    }

    #endregion

    #region 校验码生成和验证

    /// <summary>
    /// 生成CRC32校验码
    /// </summary>
    public string GenerateCrc32Checksum(string data)
    {
        if (string.IsNullOrEmpty(data))
            return "00000000";

        var bytes = Encoding.UTF8.GetBytes(data);
        var crc32 = ComputeCrc32(bytes);
        return crc32.ToString("X8").ToLower();
    }

    /// <summary>
    /// 验证CRC32校验码
    /// </summary>
    public bool VerifyCrc32Checksum(string data, string checksum)
    {
        if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(checksum))
            return false;

        var expectedChecksum = GenerateCrc32Checksum(data);
        return string.Equals(checksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 生成Luhn算法校验位
    /// </summary>
    public int GenerateLuhnCheckDigit(string digits)
    {
        if (string.IsNullOrEmpty(digits) || !digits.All(char.IsDigit))
            throw new ArgumentException("输入必须是数字字符串", nameof(digits));

        var sum = 0;
        var alternate = false;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            var digit = int.Parse(digits[i].ToString());

            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                    digit = (digit % 10) + 1;
            }

            sum += digit;
            alternate = !alternate;
        }

        return (10 - (sum % 10)) % 10;
    }

    /// <summary>
    /// 验证Luhn算法校验位
    /// </summary>
    public bool VerifyLuhnCheckDigit(string digits)
    {
        if (string.IsNullOrEmpty(digits) || !digits.All(char.IsDigit) || digits.Length < 2)
            return false;

        var mainDigits = digits.Substring(0, digits.Length - 1);
        var providedCheckDigit = int.Parse(digits[^1].ToString());
        var expectedCheckDigit = GenerateLuhnCheckDigit(mainDigits);

        return providedCheckDigit == expectedCheckDigit;
    }

    /// <summary>
    /// 生成自定义校验码
    /// </summary>
    public string GenerateCustomChecksum(string data, string salt = null, int length = 4)
    {
        if (string.IsNullOrEmpty(data))
            return new string('0', length);

        if (length < 1 || length > 64)
            throw new ArgumentException("校验码长度必须在1-64之间", nameof(length));

        var input = data + (salt ?? _options.DefaultSalt);
        var hash = ComputeSha256Hash(input);

        // 从哈希值中提取指定长度的字符，转换为大写字母和数字
        var checksum = "";
        for (int i = 0; i < length; i++)
        {
            var hashIndex = (i * 2) % hash.Length;
            var value = Convert.ToInt32(hash.Substring(hashIndex, Math.Min(2, hash.Length - hashIndex)), 16) % 36;
            checksum += value < 26 ? (char)('A' + value) : (char)('0' + value - 26);
        }

        return checksum;
    }

    /// <summary>
    /// 验证自定义校验码
    /// </summary>
    public bool VerifyCustomChecksum(string data, string checksum, string salt = null)
    {
        if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(checksum))
            return false;

        var expectedChecksum = GenerateCustomChecksum(data, salt, checksum.Length);
        return string.Equals(checksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);
    }

    #endregion

    #region 设备指纹生成

    /// <summary>
    /// 生成基础设备指纹
    /// </summary>
    public string GenerateDeviceFingerprint(string userAgent, string ipAddress)
    {
        return GenerateDeviceFingerprint(userAgent, ipAddress, null, null, null, null);
    }

    /// <summary>
    /// 生成扩展设备指纹
    /// </summary>
    public string GenerateDeviceFingerprint(
        string userAgent,
        string ipAddress,
        string screenResolution = null,
        string timeZone = null,
        string language = null,
        string additionalData = null)
    {
        if (string.IsNullOrEmpty(userAgent) || string.IsNullOrEmpty(ipAddress))
            throw new ArgumentException("用户代理和IP地址不能为空");

        var components = new[]
        {
            userAgent,
            ipAddress,
            screenResolution ?? "",
            timeZone ?? "",
            language ?? "",
            additionalData ?? ""
        };

        var data = string.Join("|", components);
        var hash = ComputeSha256Hash(data);

        // 返回前32个字符作为指纹，移除特殊字符
        return hash.Replace("-", "").Substring(0, 32).ToUpper();
    }

    /// <summary>
    /// 生成硬件设备指纹
    /// </summary>
    public string GenerateHardwareFingerprint(HardwareInfo hardwareInfo)
    {
        if (hardwareInfo == null)
            throw new ArgumentNullException(nameof(hardwareInfo));

        var components = new[]
        {
            hardwareInfo.CpuInfo ?? "",
            hardwareInfo.MemoryInfo ?? "",
            hardwareInfo.DiskSerial ?? "",
            hardwareInfo.MotherboardSerial ?? "",
            hardwareInfo.MacAddress ?? "",
            hardwareInfo.BiosSerial ?? "",
            hardwareInfo.OsInfo ?? "",
            hardwareInfo.AdditionalInfo ?? ""
        };

        var data = string.Join("|", components);
        var hash = ComputeSha512Hash(data);

        // 返回前40个字符作为硬件指纹
        return hash.Replace("-", "").Substring(0, 40).ToUpper();
    }

    #endregion

    #region 安全随机数和哈希

    /// <summary>
    /// 生成密码学安全的随机字节数组
    /// </summary>
    public byte[] GenerateSecureRandomBytes(int length)
    {
        if (length <= 0 || length > 1024 * 1024) // 限制最大1MB
            throw new ArgumentException("长度必须在1字节到1MB之间", nameof(length));

        ThrowIfDisposed();

        var bytes = new byte[length];
        _randomNumberGenerator.GetBytes(bytes);
        return bytes;
    }

    /// <summary>
    /// 生成密码学安全的随机字符串（Base64编码）
    /// </summary>
    public string GenerateSecureRandomString(int length = 32)
    {
        var bytes = GenerateSecureRandomBytes(length);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// 生成自定义字符集的随机字符串
    /// </summary>
    public string GenerateRandomString(int length, string characterSet)
    {
        if (length <= 0 || length > 1024)
            throw new ArgumentException("长度必须在1-1024字符之间", nameof(length));
        if (string.IsNullOrEmpty(characterSet))
            throw new ArgumentException("字符集不能为空", nameof(characterSet));

        ThrowIfDisposed();

        var result = new StringBuilder(length);
        var bytes = GenerateSecureRandomBytes(length);

        for (int i = 0; i < length; i++)
        {
            result.Append(characterSet[bytes[i] % characterSet.Length]);
        }

        // 安全清除随机字节
        SecureClear(bytes);

        return result.ToString();
    }

    /// <summary>
    /// 计算SHA256哈希
    /// </summary>
    public string ComputeSha256Hash(string data)
    {
        if (string.IsNullOrEmpty(data))
            return string.Empty;

        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// 计算SHA512哈希
    /// </summary>
    public string ComputeSha512Hash(string data)
    {
        if (string.IsNullOrEmpty(data))
            return string.Empty;

        using var sha512 = SHA512.Create();
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = sha512.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// 计算HMAC-SHA256
    /// </summary>
    public string ComputeHmacSha256(string data, string key)
    {
        if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(key))
            return string.Empty;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = hmac.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// 使用PBKDF2派生密钥
    /// </summary>
    public byte[] DeriveKeyPbkdf2(string password, byte[] salt, int iterations = 100000, int keyLength = 32)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("密码不能为空", nameof(password));
        if (salt == null || salt.Length == 0)
            throw new ArgumentException("盐值不能为空", nameof(salt));
        if (iterations < 1000)
            throw new ArgumentException("迭代次数不能少于1000", nameof(iterations));
        if (keyLength < 1 || keyLength > 128)
            throw new ArgumentException("密钥长度必须在1-128字节之间", nameof(keyLength));

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(keyLength);
    }

    #endregion

    #region 密钥管理

    /// <summary>
    /// 生成RSA密钥对
    /// </summary>
    public async Task<KeyPairInfo> GenerateRsaKeyPairAsync(int keySize = 2048)
    {
        if (keySize < 1024 || keySize > 4096)
            throw new ArgumentException("RSA密钥长度必须在1024-4096位之间", nameof(keySize));

        try
        {
            return await Task.Run(() =>
            {
                using var rsa = RSA.Create(keySize);

                var privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());
                var publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
                var fingerprint = ComputeSha256Hash(publicKey);

                return new KeyPairInfo
                {
                    PrivateKey = privateKey,
                    PublicKey = publicKey,
                    KeySize = keySize,
                    Fingerprint = fingerprint,
                    CreatedAt = DateTime.UtcNow
                };
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成RSA密钥对失败，密钥长度：{KeySize}", keySize);
            throw new CryptographicException("RSA密钥对生成失败", ex);
        }
    }

    /// <summary>
    /// 生成AES密钥
    /// </summary>
    public string GenerateAesKey(int keySize = 256)
    {
        if (keySize != 128 && keySize != 192 && keySize != 256)
            throw new ArgumentException("AES密钥长度必须是128、192或256位", nameof(keySize));

        var keyBytes = GenerateSecureRandomBytes(keySize / 8);
        var key = Convert.ToBase64String(keyBytes);

        // 安全清除密钥字节
        SecureClear(keyBytes);

        return key;
    }

    /// <summary>
    /// 验证密钥格式
    /// </summary>
    public bool ValidateKeyFormat(string key, KeyType keyType)
    {
        if (string.IsNullOrEmpty(key))
            return false;

        try
        {
            switch (keyType)
            {
                case KeyType.RsaPrivate:
                    using (var rsa = RSA.Create())
                    {
                        rsa.ImportRSAPrivateKey(Convert.FromBase64String(key), out _);
                        return true;
                    }

                case KeyType.RsaPublic:
                    using (var rsa = RSA.Create())
                    {
                        rsa.ImportRSAPublicKey(Convert.FromBase64String(key), out _);
                        return true;
                    }

                case KeyType.Aes:
                    var aesBytes = Convert.FromBase64String(key);
                    return aesBytes.Length == 16 || aesBytes.Length == 24 || aesBytes.Length == 32;

                case KeyType.Hmac:
                    Convert.FromBase64String(key);
                    return true;

                default:
                    return false;
            }
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 安全清除敏感数据
    /// </summary>
    public void SecureClear(byte[] data)
    {
        if (data != null)
        {
            CryptographicOperations.ZeroMemory(data);
        }
    }

    #endregion

    #region 私有辅助方法

    /// <summary>
    /// 初始化RSA密钥
    /// </summary>
    private void InitializeRsaKeys()
    {
        try
        {
            if (!string.IsNullOrEmpty(_options.RsaPrivateKey))
            {
                _rsaPrivate = RSA.Create(_options.RsaKeySize);
                _rsaPrivate.ImportRSAPrivateKey(Convert.FromBase64String(_options.RsaPrivateKey), out _);
            }

            if (!string.IsNullOrEmpty(_options.RsaPublicKey))
            {
                _rsaPublic = RSA.Create(_options.RsaKeySize);
                _rsaPublic.ImportRSAPublicKey(Convert.FromBase64String(_options.RsaPublicKey), out _);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "初始化RSA密钥失败");
            throw new CryptographicException("RSA密钥初始化失败", ex);
        }
    }

    /// <summary>
    /// 确保RSA私钥可用
    /// </summary>
    private void EnsureRsaPrivateKey()
    {
        if (_rsaPrivate == null)
            throw new InvalidOperationException("RSA私钥未配置或初始化失败");
    }

    /// <summary>
    /// 确保RSA公钥可用
    /// </summary>
    private void EnsureRsaPublicKey()
    {
        if (_rsaPublic == null)
            throw new InvalidOperationException("RSA公钥未配置或初始化失败");
    }

    /// <summary>
    /// 确保AES密钥可用
    /// </summary>
    private void EnsureAesKey()
    {
        if (string.IsNullOrEmpty(_options.AesKey))
            throw new InvalidOperationException("AES密钥未配置");
    }

    /// <summary>
    /// 计算CRC32校验和
    /// </summary>
    private static uint ComputeCrc32(byte[] bytes)
    {
        const uint polynomial = 0xEDB88320;
        var table = new uint[256];

        // 初始化CRC32表
        for (uint i = 0; i < 256; i++)
        {
            var crc = i;
            for (var j = 0; j < 8; j++)
            {
                crc = (crc & 1) == 1 ? (crc >> 1) ^ polynomial : crc >> 1;
            }
            table[i] = crc;
        }

        // 计算CRC32值
        uint result = 0xFFFFFFFF;
        foreach (var b in bytes)
        {
            result = table[(result ^ b) & 0xFF] ^ (result >> 8);
        }

        return result ^ 0xFFFFFFFF;
    }

    /// <summary>
    /// 检查是否已释放
    /// </summary>
    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CryptographicService));
    }

    #endregion

    #region IDisposable

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _rsaPrivate?.Dispose();
            _rsaPublic?.Dispose();
            _randomNumberGenerator?.Dispose();
            _disposed = true;
        }
    }

    #endregion
}

/// <summary>
/// 密码学服务配置选项
/// </summary>
public class CryptographicServiceOptions
{
    /// <summary>
    /// RSA密钥长度（默认2048位）
    /// </summary>
    public int RsaKeySize { get; set; } = 2048;

    /// <summary>
    /// RSA私钥（Base64编码）
    /// </summary>
    public string RsaPrivateKey { get; set; } = string.Empty;

    /// <summary>
    /// RSA公钥（Base64编码）
    /// </summary>
    public string RsaPublicKey { get; set; } = string.Empty;

    /// <summary>
    /// AES-256密钥（Base64编码，32字节）
    /// </summary>
    public string AesKey { get; set; } = string.Empty;

    /// <summary>
    /// 默认盐值
    /// </summary>
    public string DefaultSalt { get; set; } = "GodApi_CryptographicService_DefaultSalt_2025";

    /// <summary>
    /// 是否启用性能监控
    /// </summary>
    public bool EnablePerformanceMonitoring { get; set; } = false;

    /// <summary>
    /// 密钥轮换时间间隔（小时）
    /// </summary>
    public int KeyRotationIntervalHours { get; set; } = 24 * 30; // 30天

    /// <summary>
    /// 验证配置有效性
    /// </summary>
    public void Validate()
    {
        if (RsaKeySize < 1024 || RsaKeySize > 4096)
            throw new ArgumentException("RSA密钥长度必须在1024-4096位之间");

        if (!string.IsNullOrEmpty(AesKey))
        {
            try
            {
                var aesBytes = Convert.FromBase64String(AesKey);
                if (aesBytes.Length != 16 && aesBytes.Length != 24 && aesBytes.Length != 32)
                    throw new ArgumentException("AES密钥长度必须是16、24或32字节");
            }
            catch (FormatException)
            {
                throw new ArgumentException("AES密钥必须是有效的Base64格式");
            }
        }

        if (string.IsNullOrEmpty(DefaultSalt) || DefaultSalt.Length < 8)
            throw new ArgumentException("默认盐值不能为空且长度不能少于8个字符");
    }
}