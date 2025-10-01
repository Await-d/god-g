using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.License;

namespace GodApi.Domain.Services.License;

/// <summary>
/// 激活码加密服务接口
/// 负责激活码的生成、签名、验证等密码学操作
/// </summary>
public interface IActivationCodeCryptographyService
{
    /// <summary>
    /// 生成激活码字符串
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <param name="length">激活码长度（默认16位）</param>
    /// <param name="includeChecksum">是否包含校验位</param>
    /// <returns>生成的激活码字符串</returns>
    string GenerateActivationCode(ActivationCodeType codeType, int length = 16, bool includeChecksum = true);

    /// <summary>
    /// 批量生成激活码
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <param name="count">生成数量</param>
    /// <param name="length">激活码长度</param>
    /// <param name="includeChecksum">是否包含校验位</param>
    /// <returns>激活码列表</returns>
    Task<List<string>> BatchGenerateActivationCodesAsync(
        ActivationCodeType codeType,
        int count,
        int length = 16,
        bool includeChecksum = true);

    /// <summary>
    /// 生成激活码数字签名
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="metadata">元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>数字签名</returns>
    Task<string> GenerateSignatureAsync(
        string codeValue,
        string metadata = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证激活码数字签名
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="signature">数字签名</param>
    /// <param name="metadata">元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> VerifySignatureAsync(
        string codeValue,
        string signature,
        string metadata = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证激活码格式有效性
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <returns>是否格式有效</returns>
    bool ValidateCodeFormat(string codeValue);

    /// <summary>
    /// 验证激活码校验位
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <returns>校验是否通过</returns>
    bool ValidateChecksum(string codeValue);

    /// <summary>
    /// 计算激活码校验位
    /// </summary>
    /// <param name="codeValue">激活码主体（不含校验位）</param>
    /// <returns>校验位</returns>
    string CalculateChecksum(string codeValue);

    /// <summary>
    /// 加密激活码元数据
    /// </summary>
    /// <param name="metadata">原始元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>加密后的元数据</returns>
    Task<string> EncryptMetadataAsync(string metadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// 解密激活码元数据
    /// </summary>
    /// <param name="encryptedMetadata">加密的元数据</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解密后的元数据</returns>
    Task<string> DecryptMetadataAsync(string encryptedMetadata, CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成设备指纹
    /// </summary>
    /// <param name="userAgent">用户代理</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="additionalData">附加数据</param>
    /// <returns>设备指纹</returns>
    string GenerateDeviceFingerprint(string userAgent, string ipAddress, string additionalData = null);

    /// <summary>
    /// 生成批次ID
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <param name="creatorId">创建者ID</param>
    /// <param name="timestamp">时间戳</param>
    /// <returns>批次ID</returns>
    string GenerateBatchId(ActivationCodeType codeType, Guid creatorId, DateTime? timestamp = null);

    /// <summary>
    /// 生成安全随机数
    /// </summary>
    /// <param name="length">随机数长度（字节）</param>
    /// <returns>Base64编码的随机数</returns>
    string GenerateSecureRandom(int length = 32);

    /// <summary>
    /// 计算字符串哈希值
    /// </summary>
    /// <param name="input">输入字符串</param>
    /// <param name="algorithm">哈希算法（SHA256、SHA512等）</param>
    /// <returns>哈希值（十六进制）</returns>
    string ComputeHash(string input, string algorithm = "SHA256");

    /// <summary>
    /// 验证激活码唯一性校验
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="existingCodes">现有激活码列表（用于避免重复）</param>
    /// <returns>是否唯一</returns>
    bool ValidateUniqueness(string codeValue, IEnumerable<string> existingCodes);

    /// <summary>
    /// 生成离线验证令牌
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="validUntil">有效期至</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>离线验证令牌</returns>
    Task<string> GenerateOfflineTokenAsync(
        string codeValue,
        Guid userId,
        string deviceFingerprint,
        DateTime validUntil,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证离线令牌
    /// </summary>
    /// <param name="token">离线令牌</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>令牌验证结果</returns>
    Task<OfflineTokenValidationResult> ValidateOfflineTokenAsync(
        string token,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 离线令牌验证结果
/// </summary>
public class OfflineTokenValidationResult
{
    /// <summary>
    /// 是否有效
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 激活码值
    /// </summary>
    public string CodeValue { get; set; }

    /// <summary>
    /// 用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 设备指纹
    /// </summary>
    public string DeviceFingerprint { get; set; }

    /// <summary>
    /// 令牌过期时间
    /// </summary>
    public DateTime ValidUntil { get; set; }

    /// <summary>
    /// 验证错误信息
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired => DateTime.UtcNow > ValidUntil;
}