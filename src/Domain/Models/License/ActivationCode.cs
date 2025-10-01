using System;
using System.Collections.Generic;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;
using GodApi.Domain.Models.Access;

namespace GodApi.Domain.Models.License;

/// <summary>
/// 激活码聚合根
/// 管理激活码的生命周期，包括生成、验证、激活状态管理等核心业务逻辑
/// </summary>
public class ActivationCode : ValidationEntity
{
    private readonly List<ActivationRecord> _activationRecords;

    /// <summary>
    /// 激活码字符串值
    /// </summary>
    public string CodeValue { get; private set; }

    /// <summary>
    /// 激活码类型
    /// </summary>
    public ActivationCodeType CodeType { get; private set; }

    /// <summary>
    /// 关联的VIP权益类型（可选）
    /// </summary>
    public VipBenefitType? BenefitType { get; private set; }

    /// <summary>
    /// 最大使用次数限制
    /// </summary>
    public int UsageLimit { get; private set; }

    /// <summary>
    /// 当前已使用次数
    /// </summary>
    public int CurrentUsage { get; private set; }

    /// <summary>
    /// 过期时间（可选）
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// 是否启用状态
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// 创建者用户ID
    /// </summary>
    public Guid CreatedBy { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// 加密签名
    /// </summary>
    public string Signature { get; private set; }

    /// <summary>
    /// 扩展元数据（JSON格式）
    /// </summary>
    public string Metadata { get; private set; }

    /// <summary>
    /// 激活记录列表（只读）
    /// </summary>
    public IReadOnlyList<ActivationRecord> ActivationRecords => _activationRecords.AsReadOnly();

    /// <summary>
    /// 批次ID（用于批量管理）
    /// </summary>
    public string BatchId { get; private set; }

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Notes { get; private set; }

    /// <summary>
    /// EF构造函数
    /// </summary>
    protected ActivationCode()
    {
        _activationRecords = new List<ActivationRecord>();
    }

    /// <summary>
    /// 创建新的激活码
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="codeType">激活码类型</param>
    /// <param name="createdBy">创建者ID</param>
    /// <param name="usageLimit">使用次数限制</param>
    /// <param name="expiresAt">过期时间</param>
    /// <param name="benefitType">VIP权益类型</param>
    /// <param name="signature">加密签名</param>
    /// <param name="metadata">元数据</param>
    /// <param name="batchId">批次ID</param>
    /// <param name="notes">备注</param>
    public ActivationCode(
        string codeValue,
        ActivationCodeType codeType,
        Guid createdBy,
        int usageLimit = 1,
        DateTime? expiresAt = null,
        VipBenefitType? benefitType = null,
        string signature = null,
        string metadata = null,
        string batchId = null,
        string notes = null)
    {
        if (string.IsNullOrWhiteSpace(codeValue))
            throw new ArgumentException("激活码值不能为空", nameof(codeValue));
        if (createdBy == Guid.Empty)
            throw new ArgumentException("创建者ID不能为空", nameof(createdBy));
        if (usageLimit <= 0)
            throw new ArgumentException("使用次数限制必须大于0", nameof(usageLimit));

        CodeValue = codeValue.Trim();
        CodeType = codeType;
        CreatedBy = createdBy;
        UsageLimit = usageLimit;
        CurrentUsage = 0;
        ExpiresAt = expiresAt;
        BenefitType = benefitType;
        Signature = signature?.Trim();
        Metadata = metadata?.Trim();
        BatchId = batchId?.Trim();
        Notes = notes?.Trim();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        _activationRecords = new List<ActivationRecord>();
    }

    /// <summary>
    /// 执行激活操作
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="userAgent">用户代理</param>
    /// <returns>激活记录</returns>
    public ActivationRecord Activate(Guid userId, string deviceFingerprint, string ipAddress, string userAgent = null)
    {
        if (!CanActivate())
            throw new InvalidOperationException("激活码当前无法使用");

        if (userId == Guid.Empty)
            throw new ArgumentException("用户ID不能为空", nameof(userId));

        // 检查设备绑定（如果已有激活记录）
        if (CodeType == ActivationCodeType.Individual && _activationRecords.Count > 0)
        {
            var existingRecord = _activationRecords.Find(r => r.IsValid);
            if (existingRecord != null && existingRecord.DeviceFingerprint != deviceFingerprint)
            {
                throw new InvalidOperationException("个人激活码只能在同一设备上使用");
            }
        }

        var activationRecord = new ActivationRecord(
            Id, userId, deviceFingerprint, ipAddress, userAgent);

        _activationRecords.Add(activationRecord);
        CurrentUsage++;
        UpdatedAt = DateTime.UtcNow;

        // 如果达到使用限制，自动停用
        if (CurrentUsage >= UsageLimit)
        {
            IsActive = false;
        }

        return activationRecord;
    }

    /// <summary>
    /// 检查激活码是否可以激活
    /// </summary>
    /// <returns>是否可以激活</returns>
    public bool CanActivate()
    {
        if (!IsActive)
            return false;

        if (ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value)
            return false;

        if (CurrentUsage >= UsageLimit)
            return false;

        return true;
    }

    /// <summary>
    /// 检查激活码对特定用户是否有效
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="checkTime">检查时间</param>
    /// <returns>是否有效</returns>
    public bool IsValidFor(Guid userId, DateTime? checkTime = null)
    {
        var time = checkTime ?? DateTime.UtcNow;

        if (!IsActive)
            return false;

        if (ExpiresAt.HasValue && time > ExpiresAt.Value)
            return false;

        // 检查是否有该用户的有效激活记录
        return _activationRecords.Exists(r => r.UserId == userId && r.IsValidAt(time));
    }

    /// <summary>
    /// 停用激活码
    /// </summary>
    /// <param name="reason">停用原因</param>
    public void Deactivate(string reason = null)
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(reason))
        {
            Notes = string.IsNullOrWhiteSpace(Notes)
                ? $"停用原因: {reason}"
                : $"{Notes}; 停用原因: {reason}";
        }
    }

    /// <summary>
    /// 重新激活激活码
    /// </summary>
    public void Reactivate()
    {
        if (ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value)
            throw new InvalidOperationException("已过期的激活码无法重新激活");

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 延长过期时间
    /// </summary>
    /// <param name="newExpiresAt">新的过期时间</param>
    public void ExtendExpiration(DateTime newExpiresAt)
    {
        if (newExpiresAt <= DateTime.UtcNow)
            throw new ArgumentException("过期时间必须晚于当前时间");

        ExpiresAt = newExpiresAt;
        UpdatedAt = DateTime.UtcNow;

        // 如果因过期而停用，重新激活
        if (!IsActive && CurrentUsage < UsageLimit)
        {
            IsActive = true;
        }
    }

    /// <summary>
    /// 更新使用限制
    /// </summary>
    /// <param name="newLimit">新的使用限制</param>
    public void UpdateUsageLimit(int newLimit)
    {
        if (newLimit <= 0)
            throw new ArgumentException("使用限制必须大于0");
        if (newLimit < CurrentUsage)
            throw new ArgumentException("新的使用限制不能小于当前使用次数");

        UsageLimit = newLimit;
        UpdatedAt = DateTime.UtcNow;

        // 如果因使用次数而停用，重新激活
        if (!IsActive && CanActivate())
        {
            IsActive = true;
        }
    }

    /// <summary>
    /// 更新元数据
    /// </summary>
    /// <param name="metadata">新的元数据</param>
    public void UpdateMetadata(string metadata)
    {
        Metadata = metadata?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新备注
    /// </summary>
    /// <param name="notes">新的备注</param>
    public void UpdateNotes(string notes)
    {
        Notes = notes?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 设置签名
    /// </summary>
    /// <param name="signature">加密签名</param>
    public void SetSignature(string signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
            throw new ArgumentException("签名不能为空", nameof(signature));

        Signature = signature.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 获取剩余使用次数
    /// </summary>
    /// <returns>剩余次数</returns>
    public int GetRemainingUsage()
    {
        return Math.Max(0, UsageLimit - CurrentUsage);
    }

    /// <summary>
    /// 获取激活用户列表
    /// </summary>
    /// <returns>用户ID列表</returns>
    public List<Guid> GetActivatedUsers()
    {
        var users = new List<Guid>();
        foreach (var record in _activationRecords)
        {
            if (record.IsValid && !users.Contains(record.UserId))
            {
                users.Add(record.UserId);
            }
        }
        return users;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (string.IsNullOrWhiteSpace(CodeValue))
            result.AddError(nameof(CodeValue), "激活码值不能为空");

        if (CodeValue?.Length < 6 || CodeValue?.Length > 100)
            result.AddError(nameof(CodeValue), "激活码长度必须在6-100个字符之间");

        if (!Enum.IsDefined(typeof(ActivationCodeType), CodeType))
            result.AddError(nameof(CodeType), "无效的激活码类型");

        if (CreatedBy == Guid.Empty)
            result.AddError(nameof(CreatedBy), "创建者ID不能为空");

        if (UsageLimit <= 0)
            result.AddError(nameof(UsageLimit), "使用限制必须大于0");

        if (CurrentUsage < 0)
            result.AddError(nameof(CurrentUsage), "当前使用次数不能为负数");

        if (CurrentUsage > UsageLimit)
            result.AddError(nameof(CurrentUsage), "当前使用次数不能超过限制");

        if (ExpiresAt.HasValue && ExpiresAt.Value <= CreatedAt)
            result.AddError(nameof(ExpiresAt), "过期时间必须晚于创建时间");

        if (BenefitType.HasValue && !Enum.IsDefined(typeof(VipBenefitType), BenefitType.Value))
            result.AddError(nameof(BenefitType), "无效的VIP权益类型");

        if (Metadata?.Length > 2000)
            result.AddError(nameof(Metadata), "元数据长度不能超过2000个字符");

        if (Notes?.Length > 500)
            result.AddError(nameof(Notes), "备注长度不能超过500个字符");

        if (BatchId?.Length > 50)
            result.AddError(nameof(BatchId), "批次ID长度不能超过50个字符");

        // 验证元数据JSON格式
        if (!string.IsNullOrWhiteSpace(Metadata))
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(Metadata);
            }
            catch
            {
                result.AddError(nameof(Metadata), "元数据必须是有效的JSON格式");
            }
        }

        return result;
    }
}