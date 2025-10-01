using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using GodApi.Application.License.Interfaces;
using GodApi.Domain.Services.License;
using GodApi.Application.License.DTOs;
using GodApi.Application.Responses;
using GodApi.Domain.Models.License;
using GodApi.Domain.Repositories.License;
using GodApi.Domain.Repositories;

namespace GodApi.Application.License.Services;

/// <summary>
/// 激活码应用服务实现
/// 处理激活码业务逻辑，包括生成、验证、管理等功能
/// </summary>
public class ActivationCodeService : IActivationCodeService
{
    private readonly IActivationCodeRepository _activationCodeRepository;
    private readonly IActivationCodeCryptographyService _cryptographyService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<ActivationCodeService> _logger;

    public ActivationCodeService(
        IActivationCodeRepository activationCodeRepository,
        IActivationCodeCryptographyService cryptographyService,
        IUserRepository userRepository,
        ILogger<ActivationCodeService> logger)
    {
        _activationCodeRepository = activationCodeRepository;
        _cryptographyService = cryptographyService;
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// 生成单个激活码
    /// </summary>
    public async Task<ActivationCodeDto> GenerateActivationCodeAsync(
        GenerateActivationCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("开始生成激活码，类型：{CodeType}，创建者：{CreatedBy}", request.CodeType, request.CreatedBy);

        try
        {
            // 生成激活码字符串
            var codeValue = _cryptographyService.GenerateActivationCode(
                request.CodeType, request.CodeLength, request.IncludeChecksum);

            // 检查唯一性
            var existingCode = await _activationCodeRepository.GetByCodeValueAsync(codeValue, cancellationToken);
            if (existingCode != null)
            {
                // 重新生成以避免重复
                codeValue = _cryptographyService.GenerateActivationCode(
                    request.CodeType, request.CodeLength + 2, request.IncludeChecksum);
            }

            // 生成数字签名
            string signature = null;
            if (request.GenerateSignature)
            {
                signature = await _cryptographyService.GenerateSignatureAsync(codeValue, request.Metadata, cancellationToken);
            }

            // 创建激活码实体
            var activationCode = new ActivationCode(
                codeValue: codeValue,
                codeType: request.CodeType,
                createdBy: request.CreatedBy,
                usageLimit: request.UsageLimit,
                expiresAt: request.ExpiresAt,
                benefitType: request.BenefitType,
                signature: signature,
                metadata: request.Metadata,
                notes: request.Notes);

            // 验证实体
            var validationResult = activationCode.Validate();
            if (validationResult.HasErrors)
            {
                _logger.LogWarning("激活码验证失败：{Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                throw new ArgumentException($"激活码创建失败：{validationResult.Errors.First().ErrorMessage}");
            }

            // 保存到数据库
            await _activationCodeRepository.AddAsync(activationCode, cancellationToken);

            _logger.LogInformation("激活码生成成功，ID：{Id}，值：{CodeValue}", activationCode.Id, codeValue);

            return await MapToActivationCodeDtoAsync(activationCode, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成激活码失败，创建者：{CreatedBy}", request.CreatedBy);
            throw;
        }
    }

    /// <summary>
    /// 批量生成激活码
    /// </summary>
    public async Task<BatchGenerationResult> BatchGenerateAsync(
        BatchGenerateActivationCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("开始批量生成激活码，数量：{Count}，类型：{CodeType}", request.Count, request.CodeType);

        var result = new BatchGenerationResult
        {
            BatchId = _cryptographyService.GenerateBatchId(request.CodeType, request.CreatedBy)
        };

        try
        {
            var generatedCodes = new List<ActivationCode>();
            var codeValues = await _cryptographyService.BatchGenerateActivationCodesAsync(
                request.CodeType, request.Count, request.CodeLength, request.IncludeChecksum);

            foreach (var codeValue in codeValues)
            {
                // 生成签名
                string signature = null;
                if (request.GenerateSignature)
                {
                    signature = await _cryptographyService.GenerateSignatureAsync(codeValue, request.Metadata, cancellationToken);
                }

                var activationCode = new ActivationCode(
                    codeValue: codeValue,
                    codeType: request.CodeType,
                    createdBy: request.CreatedBy,
                    usageLimit: request.UsageLimit,
                    expiresAt: request.ExpiresAt,
                    benefitType: request.BenefitType,
                    signature: signature,
                    metadata: request.Metadata,
                    batchId: result.BatchId,
                    notes: request.Notes);

                generatedCodes.Add(activationCode);
            }

            // 批量保存
            var createdCount = await _activationCodeRepository.BulkCreateAsync(generatedCodes, cancellationToken);

            result.Success = true;
            result.SuccessCount = createdCount;
            result.GeneratedCodes = new List<ActivationCodeDto>();

            foreach (var code in generatedCodes)
            {
                result.GeneratedCodes.Add(await MapToActivationCodeDtoAsync(code, cancellationToken));
            }

            _logger.LogInformation("批量生成激活码成功，批次：{BatchId}，成功数量：{Count}", result.BatchId, createdCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量生成激活码失败，批次：{BatchId}", result.BatchId);
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    /// <summary>
    /// 激活码激活操作
    /// </summary>
    public async Task<ActivationResult> ActivateAsync(
        ActivateCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("开始激活码激活，用户：{UserId}，激活码：{CodeValue}", request.UserId, request.CodeValue);

        var result = new ActivationResult();

        try
        {
            // 获取激活码
            var activationCode = await _activationCodeRepository.GetByCodeValueAsync(request.CodeValue, cancellationToken);
            if (activationCode == null)
            {
                result.Success = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            // 验证激活码签名
            if (request.VerifySignature && !string.IsNullOrEmpty(activationCode.Signature))
            {
                var signatureValid = await _cryptographyService.VerifySignatureAsync(
                    request.CodeValue, activationCode.Signature, activationCode.Metadata, cancellationToken);

                if (!signatureValid)
                {
                    result.Success = false;
                    result.Message = "激活码签名验证失败";
                    result.ErrorCode = "SIGNATURE_INVALID";
                    return result;
                }
            }

            // 检查激活码是否可用
            if (!activationCode.CanActivate())
            {
                var reason = !activationCode.IsActive ? "已停用" :
                            activationCode.ExpiresAt.HasValue && DateTime.UtcNow > activationCode.ExpiresAt.Value ? "已过期" :
                            activationCode.CurrentUsage >= activationCode.UsageLimit ? "已达到使用限制" : "不可用";

                result.Success = false;
                result.Message = $"激活码{reason}";
                result.ErrorCode = "CODE_UNAVAILABLE";
                return result;
            }

            // 执行激活
            var activationRecord = activationCode.Activate(
                request.UserId,
                request.DeviceFingerprint,
                request.IpAddress,
                request.UserAgent);

            // 保存更新
            await _activationCodeRepository.UpdateAsync(activationCode, cancellationToken);

            result.Success = true;
            result.Message = "激活成功";
            result.ActivationRecord = MapToActivationRecordDto(activationRecord);

            // 设置VIP权益信息
            if (activationCode.BenefitType.HasValue)
            {
                result.VipBenefit = new VipBenefitInfo
                {
                    BenefitType = activationCode.BenefitType.Value,
                    ValidUntil = activationCode.ExpiresAt,
                    Description = $"{activationCode.CodeType.GetDisplayName()} - {activationCode.BenefitType.Value}"
                };
            }

            _logger.LogInformation("激活码激活成功，用户：{UserId}，激活码：{CodeValue}，记录ID：{RecordId}",
                request.UserId, request.CodeValue, activationRecord.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "激活码激活失败，用户：{UserId}，激活码：{CodeValue}", request.UserId, request.CodeValue);
            result.Success = false;
            result.Message = "激活失败";
            result.ErrorCode = "ACTIVATION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 验证激活码有效性
    /// </summary>
    public async Task<ValidationResult> ValidateActivationCodeAsync(
        string codeValue,
        Guid? userId = null,
        string deviceFingerprint = null,
        CancellationToken cancellationToken = default)
    {
        var result = new ValidationResult();

        try
        {
            var activationCode = await _activationCodeRepository.GetByCodeValueAsync(codeValue, cancellationToken);
            if (activationCode == null)
            {
                result.IsValid = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            // 基本验证
            var canActivate = activationCode.CanActivate();
            result.IsValid = canActivate;
            result.RemainingUsage = activationCode.GetRemainingUsage();
            result.ExpiresAt = activationCode.ExpiresAt;

            if (!canActivate)
            {
                result.Message = !activationCode.IsActive ? "激活码已停用" :
                               activationCode.ExpiresAt.HasValue && DateTime.UtcNow > activationCode.ExpiresAt.Value ? "激活码已过期" :
                               activationCode.CurrentUsage >= activationCode.UsageLimit ? "激活码已达到使用限制" : "激活码不可用";
                return result;
            }

            // 用户特定验证
            if (userId.HasValue)
            {
                var isValidForUser = activationCode.IsValidFor(userId.Value);
                if (!isValidForUser)
                {
                    result.IsValid = false;
                    result.Message = "激活码对该用户无效";
                    result.ErrorCode = "USER_INVALID";
                    return result;
                }
            }

            result.Message = "激活码有效";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证激活码失败，激活码：{CodeValue}", codeValue);
            result.IsValid = false;
            result.Message = "验证失败";
            result.ErrorCode = "VALIDATION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 根据激活码值获取激活码信息
    /// </summary>
    public async Task<ActivationCodeDto> GetByCodeValueAsync(
        string codeValue,
        bool includeRecords = false,
        CancellationToken cancellationToken = default)
    {
        var activationCode = includeRecords
            ? await _activationCodeRepository.GetWithRecordsAsync(
                (await _activationCodeRepository.GetByCodeValueAsync(codeValue, cancellationToken))?.Id ?? Guid.Empty,
                cancellationToken)
            : await _activationCodeRepository.GetByCodeValueAsync(codeValue, cancellationToken);

        if (activationCode == null)
            return null;

        return await MapToActivationCodeDtoAsync(activationCode, cancellationToken);
    }

    /// <summary>
    /// 获取用户的激活码列表
    /// </summary>
    public async Task<List<ActivationCodeDto>> GetUserActivationCodesAsync(
        Guid userId,
        bool includeExpired = false,
        CancellationToken cancellationToken = default)
    {
        var activationCodes = await _activationCodeRepository.GetUserActivationCodesAsync(
            userId, includeExpired, cancellationToken);

        var dtos = new List<ActivationCodeDto>();
        foreach (var code in activationCodes)
        {
            dtos.Add(await MapToActivationCodeDtoAsync(code, cancellationToken));
        }

        return dtos;
    }

    /// <summary>
    /// 搜索激活码
    /// </summary>
    public async Task<PagedResult<ActivationCodeDto>> SearchActivationCodesAsync(
        SearchActivationCodesRequest searchRequest,
        CancellationToken cancellationToken = default)
    {
        var criteria = new ActivationCodeSearchCriteria
        {
            CodeValue = searchRequest.CodeValue,
            CodeType = searchRequest.CodeType,
            IsActive = searchRequest.IsActive,
            CreatedBy = searchRequest.CreatedBy,
            BatchId = searchRequest.BatchId,
            BenefitType = searchRequest.BenefitType,
            CreatedFrom = searchRequest.CreatedFrom,
            CreatedTo = searchRequest.CreatedTo,
            ExpiresFrom = searchRequest.ExpiresFrom,
            ExpiresTo = searchRequest.ExpiresTo,
            PageNumber = searchRequest.PageNumber,
            PageSize = searchRequest.PageSize,
            SortBy = searchRequest.SortBy,
            IsDescending = searchRequest.IsDescending
        };

        var (codes, totalCount) = await _activationCodeRepository.SearchAsync(criteria, cancellationToken);

        var dtos = new List<ActivationCodeDto>();
        foreach (var code in codes)
        {
            dtos.Add(await MapToActivationCodeDtoAsync(code, cancellationToken));
        }

        return PagedResult<ActivationCodeDto>.Create(dtos, totalCount, searchRequest.PageNumber, searchRequest.PageSize);
    }

    /// <summary>
    /// 停用激活码
    /// </summary>
    public async Task<OperationResult> DeactivateAsync(
        Guid codeId,
        string reason,
        Guid operatorId,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult();

        try
        {
            var activationCode = await _activationCodeRepository.GetByIdAsync(codeId, cancellationToken);
            if (activationCode == null)
            {
                result.Success = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            activationCode.Deactivate(reason);
            await _activationCodeRepository.UpdateAsync(activationCode, cancellationToken);

            result.Success = true;
            result.Message = "激活码已停用";

            _logger.LogInformation("激活码已停用，ID：{CodeId}，操作者：{OperatorId}，原因：{Reason}",
                codeId, operatorId, reason);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "停用激活码失败，ID：{CodeId}", codeId);
            result.Success = false;
            result.Message = "停用失败";
            result.ErrorCode = "DEACTIVATION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 重新激活激活码
    /// </summary>
    public async Task<OperationResult> ReactivateAsync(
        Guid codeId,
        Guid operatorId,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult();

        try
        {
            var activationCode = await _activationCodeRepository.GetByIdAsync(codeId, cancellationToken);
            if (activationCode == null)
            {
                result.Success = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            activationCode.Reactivate();
            await _activationCodeRepository.UpdateAsync(activationCode, cancellationToken);

            result.Success = true;
            result.Message = "激活码已重新激活";

            _logger.LogInformation("激活码已重新激活，ID：{CodeId}，操作者：{OperatorId}", codeId, operatorId);
        }
        catch (InvalidOperationException ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.ErrorCode = "REACTIVATION_NOT_ALLOWED";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重新激活激活码失败，ID：{CodeId}", codeId);
            result.Success = false;
            result.Message = "重新激活失败";
            result.ErrorCode = "REACTIVATION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 延长激活码有效期
    /// </summary>
    public async Task<OperationResult> ExtendExpirationAsync(
        Guid codeId,
        DateTime newExpiresAt,
        Guid operatorId,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult();

        try
        {
            var activationCode = await _activationCodeRepository.GetByIdAsync(codeId, cancellationToken);
            if (activationCode == null)
            {
                result.Success = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            activationCode.ExtendExpiration(newExpiresAt);
            await _activationCodeRepository.UpdateAsync(activationCode, cancellationToken);

            result.Success = true;
            result.Message = "有效期已延长";

            _logger.LogInformation("激活码有效期已延长，ID：{CodeId}，新过期时间：{ExpiresAt}，操作者：{OperatorId}",
                codeId, newExpiresAt, operatorId);
        }
        catch (ArgumentException ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.ErrorCode = "INVALID_EXPIRATION";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "延长激活码有效期失败，ID：{CodeId}", codeId);
            result.Success = false;
            result.Message = "延长有效期失败";
            result.ErrorCode = "EXTENSION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 更新激活码使用限制
    /// </summary>
    public async Task<OperationResult> UpdateUsageLimitAsync(
        Guid codeId,
        int newLimit,
        Guid operatorId,
        CancellationToken cancellationToken = default)
    {
        var result = new OperationResult();

        try
        {
            var activationCode = await _activationCodeRepository.GetByIdAsync(codeId, cancellationToken);
            if (activationCode == null)
            {
                result.Success = false;
                result.Message = "激活码不存在";
                result.ErrorCode = "CODE_NOT_FOUND";
                return result;
            }

            activationCode.UpdateUsageLimit(newLimit);
            await _activationCodeRepository.UpdateAsync(activationCode, cancellationToken);

            result.Success = true;
            result.Message = "使用限制已更新";

            _logger.LogInformation("激活码使用限制已更新，ID：{CodeId}，新限制：{Limit}，操作者：{OperatorId}",
                codeId, newLimit, operatorId);
        }
        catch (ArgumentException ex)
        {
            result.Success = false;
            result.Message = ex.Message;
            result.ErrorCode = "INVALID_LIMIT";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新激活码使用限制失败，ID：{CodeId}", codeId);
            result.Success = false;
            result.Message = "更新使用限制失败";
            result.ErrorCode = "UPDATE_LIMIT_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 批量停用激活码
    /// </summary>
    public async Task<BatchOperationResult> BatchDeactivateAsync(
        List<Guid> codeIds,
        string reason,
        Guid operatorId,
        CancellationToken cancellationToken = default)
    {
        var result = new BatchOperationResult();

        try
        {
            var successCount = await _activationCodeRepository.BulkDeactivateAsync(codeIds, reason, cancellationToken);

            result.Success = successCount > 0;
            result.SuccessCount = successCount;
            result.FailureCount = codeIds.Count - successCount;
            result.Message = $"批量停用完成，成功：{successCount}，失败：{result.FailureCount}";

            _logger.LogInformation("批量停用激活码完成，成功：{SuccessCount}，失败：{FailureCount}，操作者：{OperatorId}",
                successCount, result.FailureCount, operatorId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量停用激活码失败，操作者：{OperatorId}", operatorId);
            result.Success = false;
            result.Message = "批量停用失败";
            result.ErrorCode = "BATCH_DEACTIVATION_ERROR";
        }

        return result;
    }

    /// <summary>
    /// 获取激活码使用统计
    /// </summary>
    public async Task<ActivationCodeStatisticsDto> GetUsageStatisticsAsync(
        GetStatisticsRequest request,
        CancellationToken cancellationToken = default)
    {
        var statistics = await _activationCodeRepository.GetUsageStatisticsAsync(
            request.StartDate, request.EndDate, request.CodeType, cancellationToken);

        return MapToStatisticsDto(statistics, request.StartDate, request.EndDate);
    }

    /// <summary>
    /// 获取即将过期的激活码
    /// </summary>
    public async Task<PagedResult<ActivationCodeDto>> GetExpiringCodesAsync(
        int days = 30,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var codes = await _activationCodeRepository.GetExpiringCodesAsync(days, cancellationToken);

        var totalCount = codes.Count;
        var pagedCodes = codes.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        var dtos = new List<ActivationCodeDto>();
        foreach (var code in pagedCodes)
        {
            dtos.Add(await MapToActivationCodeDtoAsync(code, cancellationToken));
        }

        return PagedResult<ActivationCodeDto>.Create(dtos, totalCount, pageNumber, pageSize);
    }

    /// <summary>
    /// 清理过期的激活码
    /// </summary>
    public async Task<CleanupResult> CleanupExpiredCodesAsync(
        int olderThanDays = 90,
        Guid operatorId = default,
        CancellationToken cancellationToken = default)
    {
        var result = new CleanupResult();

        try
        {
            var cleanedCount = await _activationCodeRepository.CleanupExpiredCodesAsync(olderThanDays, cancellationToken);

            result.CleanedCodesCount = cleanedCount;
            result.Success = true;
            result.Message = $"清理完成，清理了 {cleanedCount} 个过期激活码";

            _logger.LogInformation("清理过期激活码完成，清理数量：{Count}，天数：{Days}，操作者：{OperatorId}",
                cleanedCount, olderThanDays, operatorId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期激活码失败，操作者：{OperatorId}", operatorId);
            result.Success = false;
            result.Message = "清理失败";
        }

        return result;
    }

    /// <summary>
    /// 获取可疑的激活记录
    /// </summary>
    public async Task<PagedResult<ActivationRecordDto>> GetSuspiciousActivationsAsync(
        int days = 7,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var records = await _activationCodeRepository.GetSuspiciousActivationsAsync(days, cancellationToken);

        var totalCount = records.Count;
        var pagedRecords = records.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

        var dtos = pagedRecords.Select(MapToActivationRecordDto).ToList();

        return PagedResult<ActivationRecordDto>.Create(dtos, totalCount, pageNumber, pageSize);
    }

    /// <summary>
    /// 获取用户设备的激活历史
    /// </summary>
    public async Task<List<ActivationRecordDto>> GetUserDeviceActivationHistoryAsync(
        Guid userId,
        string deviceFingerprint,
        CancellationToken cancellationToken = default)
    {
        var records = await _activationCodeRepository.GetUserDeviceActivationsAsync(
            userId, deviceFingerprint, cancellationToken);

        return records.Select(MapToActivationRecordDto).ToList();
    }

    /// <summary>
    /// 验证激活码签名
    /// </summary>
    public async Task<bool> VerifySignatureAsync(
        string codeValue,
        string signature,
        CancellationToken cancellationToken = default)
    {
        return await _cryptographyService.VerifySignatureAsync(codeValue, signature, null, cancellationToken);
    }

    /// <summary>
    /// 导出激活码数据
    /// </summary>
    public async Task<ExportResult> ExportActivationCodesAsync(
        ExportActivationCodesRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = new ExportResult();

        try
        {
            // 搜索符合条件的激活码
            var searchRequest = request.SearchCriteria ?? new SearchActivationCodesRequest
            {
                PageSize = int.MaxValue,
                PageNumber = 1
            };

            var searchResult = await SearchActivationCodesAsync(searchRequest, cancellationToken);
            var codes = searchResult.Items;

            // 根据格式生成导出内容
            switch (request.Format)
            {
                case ExportFormat.Csv:
                    result = await GenerateCsvExportAsync(codes, request.IncludeActivationRecords, request.IncludeSensitiveData);
                    break;
                case ExportFormat.Excel:
                    result = await GenerateExcelExportAsync(codes, request.IncludeActivationRecords, request.IncludeSensitiveData);
                    break;
                case ExportFormat.Json:
                    result = await GenerateJsonExportAsync(codes, request.IncludeActivationRecords, request.IncludeSensitiveData);
                    break;
                case ExportFormat.Xml:
                    result = await GenerateXmlExportAsync(codes, request.IncludeActivationRecords, request.IncludeSensitiveData);
                    break;
                default:
                    throw new ArgumentException("不支持的导出格式");
            }

            result.RecordCount = codes.Count;
            result.Success = true;

            _logger.LogInformation("导出激活码完成，格式：{Format}，记录数：{Count}，操作者：{OperatorId}",
                request.Format, codes.Count, request.OperatorId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "导出激活码失败，操作者：{OperatorId}", request.OperatorId);
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    #region 私有辅助方法

    /// <summary>
    /// 将实体映射为DTO
    /// </summary>
    private async Task<ActivationCodeDto> MapToActivationCodeDtoAsync(
        ActivationCode activationCode,
        CancellationToken cancellationToken = default)
    {
        var dto = new ActivationCodeDto
        {
            Id = activationCode.Id,
            CodeValue = activationCode.CodeValue,
            CodeType = activationCode.CodeType,
            CodeTypeName = activationCode.CodeType.GetDisplayName(),
            BenefitType = activationCode.BenefitType,
            BenefitTypeName = activationCode.BenefitType?.ToString(),
            UsageLimit = activationCode.UsageLimit,
            CurrentUsage = activationCode.CurrentUsage,
            RemainingUsage = activationCode.GetRemainingUsage(),
            UsagePercentage = activationCode.UsageLimit > 0 ? (decimal)activationCode.CurrentUsage / activationCode.UsageLimit * 100 : 0,
            ExpiresAt = activationCode.ExpiresAt,
            IsActive = activationCode.IsActive,
            IsExpired = activationCode.ExpiresAt.HasValue && DateTime.UtcNow > activationCode.ExpiresAt.Value,
            CanActivate = activationCode.CanActivate(),
            CreatedBy = activationCode.CreatedBy,
            CreatedAt = activationCode.CreatedAt,
            UpdatedAt = activationCode.UpdatedAt,
            Signature = activationCode.Signature,
            Metadata = activationCode.Metadata,
            BatchId = activationCode.BatchId,
            Notes = activationCode.Notes,
            ActivatedUserCount = activationCode.GetActivatedUsers().Count,
            StatusDescription = GetStatusDescription(activationCode),
            ValidityDescription = GetValidityDescription(activationCode)
        };

        // 映射激活记录
        foreach (var record in activationCode.ActivationRecords)
        {
            dto.ActivationRecords.Add(MapToActivationRecordDto(record));
        }

        // 获取创建者用户名
        try
        {
            var creator = await _userRepository.GetByIdAsync(activationCode.CreatedBy, cancellationToken);
            dto.CreatedByUserName = creator?.Username ?? "未知用户";
        }
        catch
        {
            dto.CreatedByUserName = "未知用户";
        }

        return dto;
    }

    /// <summary>
    /// 映射激活记录DTO
    /// </summary>
    private static ActivationRecordDto MapToActivationRecordDto(ActivationRecord record)
    {
        return new ActivationRecordDto
        {
            Id = record.Id,
            ActivationCodeId = record.ActivationCodeId,
            UserId = record.UserId,
            DeviceFingerprint = record.DeviceFingerprint,
            DeviceType = record.GetDeviceType(),
            IpAddress = record.IpAddress,
            GeoLocation = record.GeoLocation,
            UserAgent = record.UserAgent,
            BrowserType = record.GetBrowserType(),
            OperatingSystem = record.OperatingSystem,
            BrowserInfo = record.BrowserInfo,
            ActivatedAt = record.ActivatedAt,
            ExpiresAt = record.ExpiresAt,
            IsValid = record.IsValid,
            IsExpired = record.ExpiresAt.HasValue && DateTime.UtcNow > record.ExpiresAt.Value,
            ValidationErrors = record.ValidationErrors,
            LastValidatedAt = record.LastValidatedAt,
            IsSuspicious = record.IsSuspicious(),
            StatusDescription = record.IsValid ? "有效" : "无效"
        };
    }

    /// <summary>
    /// 映射统计数据DTO
    /// </summary>
    private static ActivationCodeStatisticsDto MapToStatisticsDto(
        ActivationCodeStatistics statistics,
        DateTime fromDate,
        DateTime toDate)
    {
        var dto = new ActivationCodeStatisticsDto
        {
            TotalCodes = statistics.TotalCodes,
            UsedCodes = statistics.UsedCodes,
            ActiveCodes = statistics.ActiveCodes,
            ExpiredCodes = statistics.ExpiredCodes,
            TotalActivations = statistics.TotalActivations,
            UniqueUsers = statistics.UniqueUsers,
            UniqueDevices = statistics.UniqueDevices,
            AverageUsageRate = statistics.AverageUsageRate,
            StatisticsFrom = fromDate,
            StatisticsTo = toDate
        };

        // 映射类型统计
        foreach (var (type, count) in statistics.TypeStatistics)
        {
            dto.TypeStatistics[type.GetDisplayName()] = count;
        }

        // 映射每日统计
        foreach (var dailyStat in statistics.DailyStats)
        {
            dto.DailyStats.Add(new DailyActivationStatsDto
            {
                Date = dailyStat.Date,
                DateString = dailyStat.Date.ToString("yyyy-MM-dd"),
                ActivationCount = dailyStat.ActivationCount,
                NewUserCount = dailyStat.NewUserCount,
                SuccessRate = dailyStat.SuccessRate
            });
        }

        return dto;
    }

    /// <summary>
    /// 获取状态描述
    /// </summary>
    private static string GetStatusDescription(ActivationCode activationCode)
    {
        if (!activationCode.IsActive)
            return "已停用";

        if (activationCode.ExpiresAt.HasValue && DateTime.UtcNow > activationCode.ExpiresAt.Value)
            return "已过期";

        if (activationCode.CurrentUsage >= activationCode.UsageLimit)
            return "已用完";

        return "正常";
    }

    /// <summary>
    /// 获取有效期描述
    /// </summary>
    private static string GetValidityDescription(ActivationCode activationCode)
    {
        if (!activationCode.ExpiresAt.HasValue)
            return "永久有效";

        var expiresAt = activationCode.ExpiresAt.Value;
        var now = DateTime.UtcNow;

        if (expiresAt <= now)
            return "已过期";

        var remainingDays = (int)(expiresAt - now).TotalDays;
        return remainingDays switch
        {
            0 => "今天过期",
            1 => "明天过期",
            <= 7 => $"{remainingDays}天后过期",
            <= 30 => $"{remainingDays}天后过期",
            _ => expiresAt.ToString("yyyy-MM-dd") + " 过期"
        };
    }

    /// <summary>
    /// 生成CSV导出
    /// </summary>
    private async Task<ExportResult> GenerateCsvExportAsync(
        List<ActivationCodeDto> codes,
        bool includeRecords,
        bool includeSensitiveData)
    {
        // TODO: 实现CSV导出逻辑
        await Task.Delay(1); // 占位符

        return new ExportResult
        {
            FileName = $"activation_codes_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            ContentType = "text/csv",
            FileContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("CSV export implementation needed"))
        };
    }

    /// <summary>
    /// 生成Excel导出
    /// </summary>
    private async Task<ExportResult> GenerateExcelExportAsync(
        List<ActivationCodeDto> codes,
        bool includeRecords,
        bool includeSensitiveData)
    {
        // TODO: 实现Excel导出逻辑
        await Task.Delay(1); // 占位符

        return new ExportResult
        {
            FileName = $"activation_codes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            FileContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("Excel export implementation needed"))
        };
    }

    /// <summary>
    /// 生成JSON导出
    /// </summary>
    private async Task<ExportResult> GenerateJsonExportAsync(
        List<ActivationCodeDto> codes,
        bool includeRecords,
        bool includeSensitiveData)
    {
        await Task.Delay(1); // 占位符

        var json = System.Text.Json.JsonSerializer.Serialize(codes, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        return new ExportResult
        {
            FileName = $"activation_codes_{DateTime.Now:yyyyMMdd_HHmmss}.json",
            ContentType = "application/json",
            FileContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(json))
        };
    }

    /// <summary>
    /// 生成XML导出
    /// </summary>
    private async Task<ExportResult> GenerateXmlExportAsync(
        List<ActivationCodeDto> codes,
        bool includeRecords,
        bool includeSensitiveData)
    {
        // TODO: 实现XML导出逻辑
        await Task.Delay(1); // 占位符

        return new ExportResult
        {
            FileName = $"activation_codes_{DateTime.Now:yyyyMMdd_HHmmss}.xml",
            ContentType = "application/xml",
            FileContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("XML export implementation needed"))
        };
    }

    #endregion

    #region 控制器需要的方法别名

    /// <summary>
    /// 生成激活码 (GenerateAsync别名)
    /// </summary>
    public async Task<ActivationCodeDto> GenerateAsync(CreateActivationCodeRequestDto request, CancellationToken cancellationToken = default)
    {
        var generateRequest = new GenerateActivationCodeRequest
        {
            CodeType = request.CodeType,
            CodeLength = request.CodeLength,
            UsageLimit = request.MaxUsageCount,
            ExpiresAt = request.ValidUntil,
            BenefitType = request.BenefitType,
            CreatedBy = Guid.NewGuid(), // TODO: Get from context
            Notes = request.Notes,
            Metadata = request.Metadata != null ? System.Text.Json.JsonSerializer.Serialize(request.Metadata) : null
        };

        return await GenerateActivationCodeAsync(generateRequest, cancellationToken);
    }

    /// <summary>
    /// 批量生成激活码
    /// </summary>
    public async Task<List<ActivationCodeDto>> BatchGenerateAsync(BatchCreateActivationCodesRequestDto request, CancellationToken cancellationToken = default)
    {
        var batchRequest = new BatchGenerateActivationCodeRequest
        {
            CodeType = request.CodeType,
            Count = request.Count,
            CodeLength = request.CodeLength,
            UsageLimit = request.MaxUsageCount,
            ExpiresAt = request.ValidUntil,
            BenefitType = request.BenefitType,
            CreatedBy = Guid.NewGuid(), // TODO: Get from context
            Notes = request.Notes,
            Metadata = request.Metadata != null ? System.Text.Json.JsonSerializer.Serialize(request.Metadata) : null
        };

        var result = await BatchGenerateAsync(batchRequest, cancellationToken);
        return result.GeneratedCodes;
    }

    /// <summary>
    /// 根据ID获取激活码
    /// </summary>
    public async Task<ActivationCodeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var activationCode = await _activationCodeRepository.GetByIdAsync(id, cancellationToken);
        return activationCode == null ? null : await MapToActivationCodeDtoAsync(activationCode, cancellationToken);
    }

    /// <summary>
    /// 删除激活码
    /// </summary>
    public async Task<OperationResult> DeleteAsync(Guid id, Guid operatorId, CancellationToken cancellationToken = default)
    {
        return await DeactivateAsync(id, "Deleted by admin", operatorId, cancellationToken);
    }

    /// <summary>
    /// 获取统计信息 (重载)
    /// </summary>
    public async Task<ActivationCodeStatisticsDto> GetUsageStatisticsAsync(DateTime startDate, DateTime endDate, Domain.Models.License.ActivationCodeType? codeType, CancellationToken cancellationToken = default)
    {
        var request = new GetStatisticsRequest
        {
            StartDate = startDate,
            EndDate = endDate,
            CodeType = codeType
        };
        return await GetUsageStatisticsAsync(request, cancellationToken);
    }

    /// <summary>
    /// 验证激活码 (ValidateActivationCodeRequestDto重载)
    /// </summary>
    public async Task<ActivationCodeValidationDto> ValidateActivationCodeAsync(ValidateActivationCodeRequestDto request, CancellationToken cancellationToken = default)
    {
        var result = await ValidateActivationCodeAsync(request.CodeValue, null, null, cancellationToken);

        return new ActivationCodeValidationDto
        {
            IsValid = result.IsValid,
            ErrorMessage = result.Message,
            CodeValue = request.CodeValue,
            IsExpired = result.ExpiresAt.HasValue && DateTime.UtcNow > result.ExpiresAt.Value
        };
    }

    /// <summary>
    /// 使用激活码
    /// </summary>
    public async Task<ActivationCodeUsageResultDto> UseActivationCodeAsync(UseActivationCodeRequestDto request, CancellationToken cancellationToken = default)
    {
        var activateRequest = new ActivateCodeRequest
        {
            CodeValue = request.CodeValue,
            UserId = request.UserId,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent
        };

        var result = await ActivateAsync(activateRequest, cancellationToken);

        return new ActivationCodeUsageResultDto
        {
            Success = result.Success,
            ErrorMessage = result.Message,
            CodeValue = request.CodeValue,
            UserId = request.UserId,
            UsedAt = DateTime.UtcNow,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
            AdditionalData = request.AdditionalData
        };
    }

    /// <summary>
    /// 获取用户激活记录
    /// </summary>
    public async Task<PagedResult<ActivationRecordDto>> GetUserActivationRecordsAsync(Guid userId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        // This would need to be implemented in the repository
        // For now, return empty result
        return PagedResult<ActivationRecordDto>.Create(new List<ActivationRecordDto>(), 0, pageNumber, pageSize);
    }

    /// <summary>
    /// 获取激活记录
    /// </summary>
    public async Task<PagedResult<ActivationRecordDto>> GetActivationRecordsAsync(Guid codeId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        // This would need to be implemented in the repository
        // For now, return empty result
        return PagedResult<ActivationRecordDto>.Create(new List<ActivationRecordDto>(), 0, pageNumber, pageSize);
    }

    /// <summary>
    /// 生成离线验证令牌
    /// </summary>
    public async Task<OfflineTokenResult> GenerateOfflineTokenAsync(GenerateOfflineTokenRequestDto request, CancellationToken cancellationToken = default)
    {
        // TODO: Implement offline token generation
        await Task.Delay(1, cancellationToken);

        return new OfflineTokenResult
        {
            Success = true,
            Token = $"offline_{request.CodeValue}_{DateTime.UtcNow.Ticks}",
            ValidUntil = DateTime.UtcNow.AddDays(request.ValidDays),
            DeviceFingerprint = $"device_{request.UserId}"
        };
    }

    /// <summary>
    /// 验证离线令牌
    /// </summary>
    public async Task<GodApi.Application.License.DTOs.OfflineTokenValidationResult> ValidateOfflineTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        // TODO: Implement offline token validation
        await Task.Delay(1, cancellationToken);

        return new GodApi.Application.License.DTOs.OfflineTokenValidationResult
        {
            IsValid = !string.IsNullOrEmpty(token),
            CodeValue = "SAMPLE_CODE",
            UserId = Guid.NewGuid(),
            ValidUntil = DateTime.UtcNow.AddDays(30)
        };
    }

    #endregion
}