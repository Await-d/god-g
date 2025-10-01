using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using GodApi.Domain.Services.License;
using GodApi.Domain.Models.License;
using System.Text.Json;

namespace GodApi.Infrastructure.Services;

/// <summary>
/// 激活码密码学服务实现
/// 提供激活码生成、签名、验证等密码学操作
/// </summary>
public class ActivationCodeCryptographyService : IActivationCodeCryptographyService
{
    private readonly ActivationCodeCryptographyOptions _options;
    private readonly ILogger<ActivationCodeCryptographyService> _logger;
    private readonly RandomNumberGenerator _randomNumberGenerator;

    public ActivationCodeCryptographyService(
        IOptions<ActivationCodeCryptographyOptions> options,
        ILogger<ActivationCodeCryptographyService> logger)
    {
        _options = options.Value;
        _logger = logger;
        _randomNumberGenerator = RandomNumberGenerator.Create();
    }

    /// <summary>
    /// 生成激活码字符串
    /// </summary>
    public string GenerateActivationCode(ActivationCodeType codeType, int length = 16, bool includeChecksum = true)
    {
        if (length < 8 || length > 64)
            throw new ArgumentException("激活码长度必须在8-64字符之间", nameof(length));

        try
        {
            // 生成主体部分
            var mainLength = includeChecksum ? length - 4 : length;
            var mainCode = GenerateRandomString(mainLength, GetCharacterSet(codeType));

            // 添加类型前缀
            var prefix = GetTypePrefix(codeType);
            if (!string.IsNullOrEmpty(prefix) && mainCode.Length > prefix.Length)
            {
                mainCode = prefix + mainCode.Substring(prefix.Length);
            }

            // 计算并添加校验位
            if (includeChecksum)
            {
                var checksum = CalculateChecksum(mainCode);
                return mainCode + checksum;
            }

            return mainCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成激活码失败，类型：{CodeType}，长度：{Length}", codeType, length);
            throw;
        }
    }

    /// <summary>
    /// 批量生成激活码
    /// </summary>
    public async Task<List<string>> BatchGenerateActivationCodesAsync(
        ActivationCodeType codeType,
        int count,
        int length = 16,
        bool includeChecksum = true)
    {
        if (count <= 0 || count > 10000)
            throw new ArgumentException("生成数量必须在1-10000之间", nameof(count));

        _logger.LogInformation("开始批量生成激活码，类型：{CodeType}，数量：{Count}", codeType, count);

        var codes = new List<string>();
        var attempts = 0;
        var maxAttempts = count * 10; // 防止无限循环

        await Task.Run(() =>
        {
            while (codes.Count < count && attempts < maxAttempts)
            {
                attempts++;
                var code = GenerateActivationCode(codeType, length, includeChecksum);

                // 确保唯一性
                if (!codes.Contains(code))
                {
                    codes.Add(code);
                }
            }
        });

        if (codes.Count < count)
        {
            _logger.LogWarning("批量生成激活码未达到目标数量，目标：{Target}，实际：{Actual}，尝试次数：{Attempts}",
                count, codes.Count, attempts);
        }

        return codes;
    }

    /// <summary>
    /// 生成激活码数字签名
    /// </summary>
    public async Task<string> GenerateSignatureAsync(
        string codeValue,
        string metadata = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            throw new ArgumentException("激活码值不能为空", nameof(codeValue));

        try
        {
            var data = codeValue;
            if (!string.IsNullOrEmpty(metadata))
            {
                data = $"{codeValue}|{metadata}";
            }

            return await Task.Run(() =>
            {
                using var rsa = RSA.Create(_options.RsaKeySize);
                rsa.ImportRSAPrivateKey(Convert.FromBase64String(_options.PrivateKey), out _);

                var dataBytes = Encoding.UTF8.GetBytes(data);
                var signatureBytes = rsa.SignData(dataBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                return Convert.ToBase64String(signatureBytes);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成激活码签名失败，激活码：{CodeValue}", codeValue);
            throw;
        }
    }

    /// <summary>
    /// 验证激活码数字签名
    /// </summary>
    public async Task<bool> VerifySignatureAsync(
        string codeValue,
        string signature,
        string metadata = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeValue) || string.IsNullOrWhiteSpace(signature))
            return false;

        try
        {
            var data = codeValue;
            if (!string.IsNullOrEmpty(metadata))
            {
                data = $"{codeValue}|{metadata}";
            }

            return await Task.Run(() =>
            {
                using var rsa = RSA.Create(_options.RsaKeySize);
                rsa.ImportRSAPublicKey(Convert.FromBase64String(_options.PublicKey), out _);

                var dataBytes = Encoding.UTF8.GetBytes(data);
                var signatureBytes = Convert.FromBase64String(signature);

                return rsa.VerifyData(dataBytes, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证激活码签名失败，激活码：{CodeValue}", codeValue);
            return false;
        }
    }

    /// <summary>
    /// 验证激活码格式有效性
    /// </summary>
    public bool ValidateCodeFormat(string codeValue)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            return false;

        // 长度检查
        if (codeValue.Length < 8 || codeValue.Length > 64)
            return false;

        // 字符集检查
        var validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return codeValue.All(c => validChars.Contains(c));
    }

    /// <summary>
    /// 验证激活码校验位
    /// </summary>
    public bool ValidateChecksum(string codeValue)
    {
        if (string.IsNullOrWhiteSpace(codeValue) || codeValue.Length < 8)
            return false;

        // 提取主体和校验位
        var mainCode = codeValue.Substring(0, codeValue.Length - 4);
        var providedChecksum = codeValue.Substring(codeValue.Length - 4);

        // 计算预期校验位
        var expectedChecksum = CalculateChecksum(mainCode);

        return string.Equals(providedChecksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 计算激活码校验位
    /// </summary>
    public string CalculateChecksum(string codeValue)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            return "0000";

        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(codeValue + _options.ChecksumSalt));

        // 取前4位转换为大写字母和数字
        var checksum = "";
        for (int i = 0; i < 4; i++)
        {
            var value = hash[i] % 36;
            checksum += value < 26 ? (char)('A' + value) : (char)('0' + value - 26);
        }

        return checksum;
    }

    /// <summary>
    /// 加密激活码元数据
    /// </summary>
    public async Task<string> EncryptMetadataAsync(string metadata, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(metadata))
            return null;

        try
        {
            return await Task.Run(() =>
            {
                using var aes = Aes.Create();
                aes.Key = Convert.FromBase64String(_options.EncryptionKey);
                aes.IV = new byte[16]; // 使用零IV，生产环境应使用随机IV

                using var encryptor = aes.CreateEncryptor();
                var dataBytes = Encoding.UTF8.GetBytes(metadata);
                var encryptedBytes = encryptor.TransformFinalBlock(dataBytes, 0, dataBytes.Length);

                return Convert.ToBase64String(encryptedBytes);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "加密元数据失败");
            throw;
        }
    }

    /// <summary>
    /// 解密激活码元数据
    /// </summary>
    public async Task<string> DecryptMetadataAsync(string encryptedMetadata, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(encryptedMetadata))
            return null;

        try
        {
            return await Task.Run(() =>
            {
                using var aes = Aes.Create();
                aes.Key = Convert.FromBase64String(_options.EncryptionKey);
                aes.IV = new byte[16]; // 使用零IV，生产环境应使用随机IV

                using var decryptor = aes.CreateDecryptor();
                var encryptedBytes = Convert.FromBase64String(encryptedMetadata);
                var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(decryptedBytes);
            }, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "解密元数据失败");
            return null;
        }
    }

    /// <summary>
    /// 生成设备指纹
    /// </summary>
    public string GenerateDeviceFingerprint(string userAgent, string ipAddress, string additionalData = null)
    {
        if (string.IsNullOrWhiteSpace(userAgent) || string.IsNullOrWhiteSpace(ipAddress))
            throw new ArgumentException("用户代理和IP地址不能为空");

        var data = $"{userAgent}|{ipAddress}";
        if (!string.IsNullOrEmpty(additionalData))
        {
            data = $"{data}|{additionalData}";
        }

        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash).Replace("+", "").Replace("/", "").Replace("=", "").Substring(0, 32);
    }

    /// <summary>
    /// 生成批次ID
    /// </summary>
    public string GenerateBatchId(ActivationCodeType codeType, Guid creatorId, DateTime? timestamp = null)
    {
        var time = timestamp ?? DateTime.UtcNow;
        var typePrefix = GetTypePrefix(codeType);
        var timeString = time.ToString("yyyyMMddHHmmss");
        var creatorHash = ComputeHash(creatorId.ToString(), "SHA256").Substring(0, 8);

        return $"{typePrefix}_{timeString}_{creatorHash}";
    }

    /// <summary>
    /// 生成安全随机数
    /// </summary>
    public string GenerateSecureRandom(int length = 32)
    {
        if (length <= 0 || length > 1024)
            throw new ArgumentException("随机数长度必须在1-1024字节之间", nameof(length));

        var bytes = new byte[length];
        _randomNumberGenerator.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// 计算字符串哈希值
    /// </summary>
    public string ComputeHash(string input, string algorithm = "SHA256")
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        HashAlgorithm hashAlgorithm = algorithm.ToUpper() switch
        {
            "SHA256" => SHA256.Create(),
            "SHA512" => SHA512.Create(),
            "MD5" => MD5.Create(),
            _ => throw new ArgumentException($"不支持的哈希算法：{algorithm}")
        };

        using (hashAlgorithm)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = hashAlgorithm.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }
    }

    /// <summary>
    /// 验证激活码唯一性校验
    /// </summary>
    public bool ValidateUniqueness(string codeValue, IEnumerable<string> existingCodes)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            return false;

        return existingCodes?.Contains(codeValue, StringComparer.OrdinalIgnoreCase) != true;
    }

    /// <summary>
    /// 生成离线验证令牌
    /// </summary>
    public async Task<string> GenerateOfflineTokenAsync(
        string codeValue,
        Guid userId,
        string deviceFingerprint,
        DateTime validUntil,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            throw new ArgumentException("激活码值不能为空", nameof(codeValue));
        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        if (string.IsNullOrWhiteSpace(deviceFingerprint))
            throw new ArgumentException("设备指纹不能为空", nameof(deviceFingerprint));

        try
        {
            var tokenData = new OfflineTokenData
            {
                CodeValue = codeValue,
                UserId = userId,
                DeviceFingerprint = deviceFingerprint,
                ValidUntil = validUntil,
                IssuedAt = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(tokenData);
            var signature = await GenerateSignatureAsync(json, null, cancellationToken);

            var token = new OfflineToken
            {
                Data = Convert.ToBase64String(Encoding.UTF8.GetBytes(json)),
                Signature = signature
            };

            var tokenJson = JsonSerializer.Serialize(token);
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(tokenJson));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成离线令牌失败，激活码：{CodeValue}，用户：{UserId}", codeValue, userId);
            throw;
        }
    }

    /// <summary>
    /// 验证离线令牌
    /// </summary>
    public async Task<OfflineTokenValidationResult> ValidateOfflineTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        var result = new OfflineTokenValidationResult();

        if (string.IsNullOrWhiteSpace(token))
        {
            result.ErrorMessage = "令牌不能为空";
            return result;
        }

        try
        {
            var tokenBytes = Convert.FromBase64String(token);
            var tokenJson = Encoding.UTF8.GetString(tokenBytes);
            var offlineToken = JsonSerializer.Deserialize<OfflineToken>(tokenJson);

            if (offlineToken == null)
            {
                result.ErrorMessage = "令牌格式无效";
                return result;
            }

            // 验证签名
            var dataJson = Encoding.UTF8.GetString(Convert.FromBase64String(offlineToken.Data));
            var isValidSignature = await VerifySignatureAsync(dataJson, offlineToken.Signature, null, cancellationToken);

            if (!isValidSignature)
            {
                result.ErrorMessage = "令牌签名无效";
                return result;
            }

            // 解析数据
            var tokenData = JsonSerializer.Deserialize<OfflineTokenData>(dataJson);
            if (tokenData == null)
            {
                result.ErrorMessage = "令牌数据无效";
                return result;
            }

            result.IsValid = true;
            result.CodeValue = tokenData.CodeValue;
            result.UserId = tokenData.UserId;
            result.DeviceFingerprint = tokenData.DeviceFingerprint;
            result.ValidUntil = tokenData.ValidUntil;

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证离线令牌失败");
            result.ErrorMessage = "令牌验证失败";
            return result;
        }
    }

    #region 私有辅助方法

    /// <summary>
    /// 获取激活码类型前缀
    /// </summary>
    private static string GetTypePrefix(ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Individual => "IN",
            ActivationCodeType.Enterprise => "EN",
            ActivationCodeType.Trial => "TR",
            ActivationCodeType.Bulk => "BU",
            ActivationCodeType.Temporary => "TM",
            ActivationCodeType.Upgrade => "UP",
            ActivationCodeType.Renewal => "RN",
            ActivationCodeType.Gift => "GI",
            ActivationCodeType.Promotional => "PR",
            ActivationCodeType.Development => "DV",
            _ => "GE"
        };
    }

    /// <summary>
    /// 获取字符集
    /// </summary>
    private static string GetCharacterSet(ActivationCodeType codeType)
    {
        return codeType switch
        {
            ActivationCodeType.Development => "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789",
            ActivationCodeType.Trial => "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            _ => "ABCDEFGHIJKLMNPQRSTUVWXYZ23456789" // 排除容易混淆的字符 O, 0, 1, I
        };
    }

    /// <summary>
    /// 生成随机字符串
    /// </summary>
    private string GenerateRandomString(int length, string characterSet)
    {
        if (length <= 0 || string.IsNullOrEmpty(characterSet))
            throw new ArgumentException("长度和字符集不能为空");

        var result = new StringBuilder();
        var bytes = new byte[length];
        _randomNumberGenerator.GetBytes(bytes);

        for (int i = 0; i < length; i++)
        {
            result.Append(characterSet[bytes[i] % characterSet.Length]);
        }

        return result.ToString();
    }

    #endregion
}

/// <summary>
/// 激活码密码学配置选项
/// </summary>
public class ActivationCodeCryptographyOptions
{
    /// <summary>
    /// RSA密钥长度
    /// </summary>
    public int RsaKeySize { get; set; } = 2048;

    /// <summary>
    /// RSA私钥（Base64编码）
    /// </summary>
    public string PrivateKey { get; set; }

    /// <summary>
    /// RSA公钥（Base64编码）
    /// </summary>
    public string PublicKey { get; set; }

    /// <summary>
    /// 校验位计算盐值
    /// </summary>
    public string ChecksumSalt { get; set; } = "GodApi_ActivationCode_Salt";

    /// <summary>
    /// AES加密密钥（Base64编码，32字节）
    /// </summary>
    public string EncryptionKey { get; set; }
}

/// <summary>
/// 离线令牌数据
/// </summary>
internal class OfflineTokenData
{
    public string CodeValue { get; set; }
    public Guid UserId { get; set; }
    public string DeviceFingerprint { get; set; }
    public DateTime ValidUntil { get; set; }
    public DateTime IssuedAt { get; set; }
}

/// <summary>
/// 离线令牌
/// </summary>
internal class OfflineToken
{
    public string Data { get; set; }
    public string Signature { get; set; }
}