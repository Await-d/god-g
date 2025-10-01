using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.License.DTOs;
using GodApi.Application.Responses;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;

namespace GodApi.Application.License.Interfaces;

/// <summary>
/// 激活码应用服务接口
/// 定义激活码业务逻辑契约，包括激活码管理、验证、统计等核心业务功能
/// </summary>
public interface IActivationCodeService
{
    /// <summary>
    /// 生成单个激活码
    /// </summary>
    /// <param name="request">激活码生成请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的激活码DTO</returns>
    Task<ActivationCodeDto> GenerateActivationCodeAsync(
        GenerateActivationCodeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量生成激活码
    /// </summary>
    /// <param name="request">批量生成请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成结果</returns>
    Task<BatchGenerationResult> BatchGenerateAsync(
        BatchGenerateActivationCodeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 激活码激活操作
    /// </summary>
    /// <param name="request">激活请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活结果</returns>
    Task<ActivationResult> ActivateAsync(
        ActivateCodeRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证激活码有效性
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="userId">用户ID（可选）</param>
    /// <param name="deviceFingerprint">设备指纹（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<ValidationResult> ValidateActivationCodeAsync(
        string codeValue,
        Guid? userId = null,
        string deviceFingerprint = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据激活码值获取激活码信息
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="includeRecords">是否包含激活记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码DTO</returns>
    Task<ActivationCodeDto> GetByCodeValueAsync(
        string codeValue,
        bool includeRecords = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的激活码列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="includeExpired">是否包含过期的</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCodeDto>> GetUserActivationCodesAsync(
        Guid userId,
        bool includeExpired = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 搜索激活码
    /// </summary>
    /// <param name="searchRequest">搜索请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    Task<PagedResult<ActivationCodeDto>> SearchActivationCodesAsync(
        SearchActivationCodesRequest searchRequest,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 停用激活码
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="reason">停用原因</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<OperationResult> DeactivateAsync(
        Guid codeId,
        string reason,
        Guid operatorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 重新激活激活码
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<OperationResult> ReactivateAsync(
        Guid codeId,
        Guid operatorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 延长激活码有效期
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="newExpiresAt">新的过期时间</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<OperationResult> ExtendExpirationAsync(
        Guid codeId,
        DateTime newExpiresAt,
        Guid operatorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新激活码使用限制
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="newLimit">新的使用限制</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<OperationResult> UpdateUsageLimitAsync(
        Guid codeId,
        int newLimit,
        Guid operatorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量停用激活码
    /// </summary>
    /// <param name="codeIds">激活码ID列表</param>
    /// <param name="reason">停用原因</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<BatchOperationResult> BatchDeactivateAsync(
        List<Guid> codeIds,
        string reason,
        Guid operatorId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取激活码使用统计
    /// </summary>
    /// <param name="request">统计请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计结果</returns>
    Task<ActivationCodeStatisticsDto> GetUsageStatisticsAsync(
        GetStatisticsRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取即将过期的激活码
    /// </summary>
    /// <param name="days">提前天数</param>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">页面大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<PagedResult<ActivationCodeDto>> GetExpiringCodesAsync(
        int days = 30,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理过期的激活码
    /// </summary>
    /// <param name="olderThanDays">超过多少天的过期记录</param>
    /// <param name="operatorId">操作者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理结果</returns>
    Task<CleanupResult> CleanupExpiredCodesAsync(
        int olderThanDays = 90,
        Guid operatorId = default,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取可疑的激活记录
    /// </summary>
    /// <param name="days">最近天数</param>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">页面大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可疑激活记录列表</returns>
    Task<PagedResult<ActivationRecordDto>> GetSuspiciousActivationsAsync(
        int days = 7,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户设备的激活历史
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活记录列表</returns>
    Task<List<ActivationRecordDto>> GetUserDeviceActivationHistoryAsync(
        Guid userId,
        string deviceFingerprint,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证激活码签名
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="signature">签名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<bool> VerifySignatureAsync(
        string codeValue,
        string signature,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 导出激活码数据
    /// </summary>
    /// <param name="request">导出请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出结果</returns>
    Task<ExportResult> ExportActivationCodesAsync(
        ExportActivationCodesRequest request,
        CancellationToken cancellationToken = default);

    // 控制器需要的额外方法别名
    /// <summary>
    /// 生成激活码 (GenerateAsync别名)
    /// </summary>
    Task<ActivationCodeDto> GenerateAsync(CreateActivationCodeRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量生成激活码 (BatchGenerateAsync别名)
    /// </summary>
    Task<List<ActivationCodeDto>> BatchGenerateAsync(BatchCreateActivationCodesRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据ID获取激活码
    /// </summary>
    Task<ActivationCodeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除激活码
    /// </summary>
    Task<OperationResult> DeleteAsync(Guid id, Guid operatorId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取统计信息 (重载)
    /// </summary>
    Task<ActivationCodeStatisticsDto> GetUsageStatisticsAsync(DateTime startDate, DateTime endDate, Domain.Models.License.ActivationCodeType? codeType, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证激活码 (ValidateActivationCodeRequestDto重载)
    /// </summary>
    Task<ActivationCodeValidationDto> ValidateActivationCodeAsync(ValidateActivationCodeRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 使用激活码
    /// </summary>
    Task<ActivationCodeUsageResultDto> UseActivationCodeAsync(UseActivationCodeRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户激活记录
    /// </summary>
    Task<PagedResult<ActivationRecordDto>> GetUserActivationRecordsAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取激活记录
    /// </summary>
    Task<PagedResult<ActivationRecordDto>> GetActivationRecordsAsync(Guid codeId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成离线验证令牌
    /// </summary>
    Task<OfflineTokenResult> GenerateOfflineTokenAsync(GenerateOfflineTokenRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 验证离线令牌
    /// </summary>
    Task<OfflineTokenValidationResult> ValidateOfflineTokenAsync(string token, CancellationToken cancellationToken = default);
}

/// <summary>
/// 激活结果
/// </summary>
public class ActivationResult
{
    /// <summary>
    /// 是否激活成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 结果消息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 激活记录
    /// </summary>
    public ActivationRecordDto ActivationRecord { get; set; }

    /// <summary>
    /// VIP权益信息
    /// </summary>
    public VipBenefitInfo VipBenefit { get; set; }

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; }
}

/// <summary>
/// 验证结果
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// 是否有效
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// 验证消息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 剩余使用次数
    /// </summary>
    public int RemainingUsage { get; set; }

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; }
}

/// <summary>
/// 操作结果
/// </summary>
public class OperationResult
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 结果消息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; }
}

/// <summary>
/// 批量操作结果
/// </summary>
public class BatchOperationResult : OperationResult
{
    /// <summary>
    /// 成功处理的数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 失败的数量
    /// </summary>
    public int FailureCount { get; set; }

    /// <summary>
    /// 失败详情
    /// </summary>
    public List<BatchOperationFailure> Failures { get; set; } = new();
}

/// <summary>
/// 批量操作失败详情
/// </summary>
public class BatchOperationFailure
{
    /// <summary>
    /// 激活码ID
    /// </summary>
    public Guid CodeId { get; set; }

    /// <summary>
    /// 失败原因
    /// </summary>
    public string Reason { get; set; }

    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; set; }
}

/// <summary>
/// 批量生成结果
/// </summary>
public class BatchGenerationResult
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 生成的激活码列表
    /// </summary>
    public List<ActivationCodeDto> GeneratedCodes { get; set; } = new();

    /// <summary>
    /// 批次ID
    /// </summary>
    public string BatchId { get; set; }

    /// <summary>
    /// 成功生成数量
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; set; }
}

/// <summary>
/// 清理结果
/// </summary>
public class CleanupResult
{
    /// <summary>
    /// 清理的激活码数量
    /// </summary>
    public int CleanedCodesCount { get; set; }

    /// <summary>
    /// 清理的激活记录数量
    /// </summary>
    public int CleanedRecordsCount { get; set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 结果消息
    /// </summary>
    public string Message { get; set; }
}

/// <summary>
/// 导出结果
/// </summary>
public class ExportResult
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 导出的文件路径或内容
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// 文件内容（Base64编码）
    /// </summary>
    public string FileContent { get; set; }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string ContentType { get; set; }

    /// <summary>
    /// 导出记录数量
    /// </summary>
    public int RecordCount { get; set; }

    /// <summary>
    /// 错误消息
    /// </summary>
    public string ErrorMessage { get; set; }
}

/// <summary>
/// VIP权益信息
/// </summary>
public class VipBenefitInfo
{
    /// <summary>
    /// 权益类型
    /// </summary>
    public VipBenefitType BenefitType { get; set; }

    /// <summary>
    /// 权益值
    /// </summary>
    public decimal BenefitValue { get; set; }

    /// <summary>
    /// 权益单位
    /// </summary>
    public string BenefitUnit { get; set; }

    /// <summary>
    /// 有效期至
    /// </summary>
    public DateTime? ValidUntil { get; set; }

    /// <summary>
    /// 权益描述
    /// </summary>
    public string Description { get; set; }
}