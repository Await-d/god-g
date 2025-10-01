using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories.Analytics;

/// <summary>
/// 频率限制仓储接口
/// </summary>
public interface IRateLimitRepository : IRepository<RateLimitRule>, IRepository<RateLimitViolation>
{
    /// <summary>
    /// 获取频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则</returns>
    Task<RateLimitRule> GetRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有频率限制规则
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则列表</returns>
    Task<List<RateLimitRule>> GetAllRulesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加频率限制规则
    /// </summary>
    /// <param name="rule">规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的规则</returns>
    Task<RateLimitRule> AddRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    /// <param name="rule">规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的规则</returns>
    Task<RateLimitRule> UpdateRuleAsync(RateLimitRule rule, CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 增加请求计数器
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="expirySeconds">过期秒数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>当前计数值</returns>
    Task<int> IncrementRequestCounterAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        int expirySeconds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取请求计数器
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>当前计数值</returns>
    Task<int> GetRequestCounterAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取计数器重置时间
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="requestPath">请求路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>重置剩余时间</returns>
    Task<TimeSpan> GetCounterResetTimeAsync(
        Guid ruleId,
        string ipAddress,
        Guid? apiTokenId,
        string requestPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置客户端计数器
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功重置</returns>
    Task<bool> ResetClientCountersAsync(
        string ipAddress,
        Guid? apiTokenId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 添加频率限制违规记录
    /// </summary>
    /// <param name="violation">违规记录</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>添加的违规记录</returns>
    Task<RateLimitViolation> AddViolationAsync(
        RateLimitViolation violation,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取频率限制违规记录
    /// </summary>
    /// <param name="startTime">开始时间</param>
    /// <param name="endTime">结束时间</param>
    /// <param name="ipAddress">IP地址筛选（可选）</param>
    /// <param name="apiTokenId">API令牌ID筛选（可选）</param>
    /// <param name="pathPattern">路径模式筛选（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规记录列表</returns>
    Task<List<RateLimitViolation>> GetViolationsAsync(
        DateTime startTime,
        DateTime endTime,
        string ipAddress = null,
        Guid? apiTokenId = null,
        string pathPattern = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP地址是否在黑名单中
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否在黑名单中</returns>
    Task<bool> IsIpBlacklistedAsync(string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 将IP地址添加到黑名单
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="reason">原因（可选）</param>
    /// <param name="expirationTime">过期时间（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功添加</returns>
    Task<bool> BlacklistIpAsync(
        string ipAddress,
        string reason = null,
        DateTime? expirationTime = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 从黑名单中移除IP地址
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功移除</returns>
    Task<bool> RemoveIpFromBlacklistAsync(string ipAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取违规统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规统计列表</returns>
    Task<List<ViolationStatDto>> GetViolationStatsByTimeRangeAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取违规计数
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="ipAddress">IP地址（可选）</param>
    /// <param name="ruleId">规则ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规计数</returns>
    Task<int> GetViolationCountAsync(
        DateTime startDate,
        DateTime endDate,
        string ipAddress = null,
        Guid? ruleId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按时间范围获取违规记录
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="ipAddress">IP地址（可选）</param>
    /// <param name="ruleId">规则ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规记录列表</returns>
    Task<List<RateLimitViolation>> GetViolationsByTimeRangeAsync(
        DateTime startDate,
        DateTime endDate,
        string ipAddress = null,
        Guid? ruleId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取最高违规IP列表
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="count">返回数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规IP统计列表</returns>
    Task<List<IpViolationStatDto>> GetTopViolationIpsAsync(
        DateTime startDate,
        DateTime endDate,
        int count,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 违规统计DTO
/// </summary>
public class ViolationStatDto
{
    /// <summary>
    /// 违规类型
    /// </summary>
    public string ViolationType { get; set; } = string.Empty;

    /// <summary>
    /// 违规计数
    /// </summary>
    public int ViolationCount { get; set; }
}

/// <summary>
/// IP违规统计DTO
/// </summary>
public class IpViolationStatDto
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// 违规次数
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// 最后违规时间
    /// </summary>
    public DateTime LastViolation { get; set; }
}