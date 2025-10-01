using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.License;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;

namespace GodApi.Domain.Repositories.License;

/// <summary>
/// 激活码仓储接口
/// 定义激活码数据访问契约，包含查询、验证、统计等方法
/// </summary>
public interface IActivationCodeRepository : IRepository<ActivationCode>
{
    /// <summary>
    /// 根据激活码值获取激活码
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码实体</returns>
    Task<ActivationCode> GetByCodeValueAsync(string codeValue, CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查激活码是否存在
    /// </summary>
    /// <param name="codeValue">激活码值</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    Task<bool> ExistsByCodeValueAsync(string codeValue, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户的激活码列表
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="includeExpired">是否包含过期的</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCode>> GetUserActivationCodesAsync(
        Guid userId,
        bool includeExpired = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据类型获取激活码列表
    /// </summary>
    /// <param name="codeType">激活码类型</param>
    /// <param name="onlyActive">仅获取激活状态的</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCode>> GetByTypeAsync(
        ActivationCodeType codeType,
        bool onlyActive = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据批次ID获取激活码列表
    /// </summary>
    /// <param name="batchId">批次ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCode>> GetByBatchIdAsync(string batchId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取即将过期的激活码列表
    /// </summary>
    /// <param name="days">提前天数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCode>> GetExpiringCodesAsync(int days = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取已过期但未处理的激活码列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码列表</returns>
    Task<List<ActivationCode>> GetExpiredActiveCodesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取激活码使用统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="codeType">激活码类型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>使用统计</returns>
    Task<ActivationCodeStatistics> GetUsageStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        ActivationCodeType? codeType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量创建激活码
    /// </summary>
    /// <param name="activationCodes">激活码列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建成功的数量</returns>
    Task<int> BulkCreateAsync(IEnumerable<ActivationCode> activationCodes, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量停用激活码
    /// </summary>
    /// <param name="codeIds">激活码ID列表</param>
    /// <param name="reason">停用原因</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>停用成功的数量</returns>
    Task<int> BulkDeactivateAsync(IEnumerable<Guid> codeIds, string reason = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 清理过期的激活码
    /// </summary>
    /// <param name="olderThanDays">超过多少天的过期记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理数量</returns>
    Task<int> CleanupExpiredCodesAsync(int olderThanDays = 90, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取激活码的详细信息（包含激活记录）
    /// </summary>
    /// <param name="codeId">激活码ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活码详情</returns>
    Task<ActivationCode> GetWithRecordsAsync(Guid codeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 搜索激活码
    /// </summary>
    /// <param name="searchCriteria">搜索条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    Task<(List<ActivationCode> Codes, int TotalCount)> SearchAsync(
        ActivationCodeSearchCriteria searchCriteria,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取用户设备的激活记录
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活记录列表</returns>
    Task<List<ActivationRecord>> GetUserDeviceActivationsAsync(
        Guid userId,
        string deviceFingerprint,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取可疑的激活记录
    /// </summary>
    /// <param name="days">最近天数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可疑激活记录</returns>
    Task<List<ActivationRecord>> GetSuspiciousActivationsAsync(
        int days = 7,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取热门激活码类型统计
    /// </summary>
    /// <param name="topCount">前N个</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>类型统计</returns>
    Task<List<(ActivationCodeType Type, int Count)>> GetTopCodeTypesAsync(
        int topCount = 10,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 激活码使用统计
/// </summary>
public class ActivationCodeStatistics
{
    /// <summary>
    /// 总激活码数量
    /// </summary>
    public int TotalCodes { get; set; }

    /// <summary>
    /// 已使用激活码数量
    /// </summary>
    public int UsedCodes { get; set; }

    /// <summary>
    /// 活跃激活码数量
    /// </summary>
    public int ActiveCodes { get; set; }

    /// <summary>
    /// 已过期激活码数量
    /// </summary>
    public int ExpiredCodes { get; set; }

    /// <summary>
    /// 总激活次数
    /// </summary>
    public int TotalActivations { get; set; }

    /// <summary>
    /// 独立用户数
    /// </summary>
    public int UniqueUsers { get; set; }

    /// <summary>
    /// 独立设备数
    /// </summary>
    public int UniqueDevices { get; set; }

    /// <summary>
    /// 平均使用率
    /// </summary>
    public decimal AverageUsageRate { get; set; }

    /// <summary>
    /// 按类型统计
    /// </summary>
    public Dictionary<ActivationCodeType, int> TypeStatistics { get; set; }

    /// <summary>
    /// 每日激活统计
    /// </summary>
    public List<DailyActivationStats> DailyStats { get; set; }

    public ActivationCodeStatistics()
    {
        TypeStatistics = new Dictionary<ActivationCodeType, int>();
        DailyStats = new List<DailyActivationStats>();
    }
}

/// <summary>
/// 每日激活统计
/// </summary>
public class DailyActivationStats
{
    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// 激活次数
    /// </summary>
    public int ActivationCount { get; set; }

    /// <summary>
    /// 新用户数
    /// </summary>
    public int NewUserCount { get; set; }

    /// <summary>
    /// 成功率
    /// </summary>
    public decimal SuccessRate { get; set; }
}

/// <summary>
/// 激活码搜索条件
/// </summary>
public class ActivationCodeSearchCriteria
{
    /// <summary>
    /// 激活码值（模糊搜索）
    /// </summary>
    public string CodeValue { get; set; }

    /// <summary>
    /// 激活码类型
    /// </summary>
    public ActivationCodeType? CodeType { get; set; }

    /// <summary>
    /// 是否激活
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// 批次ID
    /// </summary>
    public string BatchId { get; set; }

    /// <summary>
    /// VIP权益类型
    /// </summary>
    public VipBenefitType? BenefitType { get; set; }

    /// <summary>
    /// 创建时间范围 - 开始
    /// </summary>
    public DateTime? CreatedFrom { get; set; }

    /// <summary>
    /// 创建时间范围 - 结束
    /// </summary>
    public DateTime? CreatedTo { get; set; }

    /// <summary>
    /// 过期时间范围 - 开始
    /// </summary>
    public DateTime? ExpiresFrom { get; set; }

    /// <summary>
    /// 过期时间范围 - 结束
    /// </summary>
    public DateTime? ExpiresTo { get; set; }

    /// <summary>
    /// 页码
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// 页面大小
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// 排序字段
    /// </summary>
    public string SortBy { get; set; } = "CreatedAt";

    /// <summary>
    /// 是否降序
    /// </summary>
    public bool IsDescending { get; set; } = true;
}