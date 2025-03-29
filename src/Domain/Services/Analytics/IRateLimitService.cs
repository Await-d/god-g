using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Services;

namespace GodApi.Domain.Services.Analytics;

/// <summary>
/// 请求频率限制服务接口
/// </summary>
public interface IRateLimitService : IDomainService
{
    /// <summary>
    /// 检查请求是否超出频率限制
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="userAgent">用户代理（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>请求是否被限制（true表示应该限制请求）</returns>
    Task<bool> ShouldRateLimitRequestAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        string userAgent = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 记录API请求
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="userAgent">用户代理（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功记录</returns>
    Task<bool> RecordRequestAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        string userAgent = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取特定客户端的当前请求计数
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户端当前的请求计数和限制信息</returns>
    Task<(int CurrentCount, int LimitCount, TimeSpan ResetTime)> GetClientRequestCountAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 创建新的频率限制规则
    /// </summary>
    /// <param name="name">规则名称</param>
    /// <param name="pathPattern">请求匹配模式</param>
    /// <param name="timeWindow">时间窗口值</param>
    /// <param name="timeWindowUnit">时间窗口单位</param>
    /// <param name="maxRequests">最大请求数量</param>
    /// <param name="policyType">限制策略类型</param>
    /// <param name="priority">优先级</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="description">规则描述</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的频率限制规则</returns>
    Task<RateLimitRule> CreateRuleAsync(
        string name,
        string pathPattern,
        int timeWindow,
        TimeWindowUnit timeWindowUnit,
        int maxRequests,
        RateLimitPolicyType policyType = RateLimitPolicyType.FixedWindow,
        int priority = 100,
        Guid? apiTokenId = null,
        string ipAddress = null,
        string httpMethod = null,
        string description = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="name">规则名称</param>
    /// <param name="pathPattern">请求匹配模式</param>
    /// <param name="timeWindow">时间窗口值</param>
    /// <param name="timeWindowUnit">时间窗口单位</param>
    /// <param name="maxRequests">最大请求数量</param>
    /// <param name="policyType">限制策略类型</param>
    /// <param name="priority">优先级</param>
    /// <param name="apiTokenId">API令牌ID</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="httpMethod">HTTP方法</param>
    /// <param name="description">规则描述</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新的频率限制规则</returns>
    Task<RateLimitRule> UpdateRuleAsync(
        Guid ruleId,
        string name,
        string pathPattern,
        int timeWindow,
        TimeWindowUnit timeWindowUnit,
        int maxRequests,
        RateLimitPolicyType policyType = RateLimitPolicyType.FixedWindow,
        int priority = 100,
        Guid? apiTokenId = null,
        string ipAddress = null,
        string httpMethod = null,
        string description = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功删除</returns>
    Task<bool> DeleteRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 启用频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功启用</returns>
    Task<bool> EnableRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 禁用频率限制规则
    /// </summary>
    /// <param name="ruleId">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功禁用</returns>
    Task<bool> DisableRuleAsync(Guid ruleId, CancellationToken cancellationToken = default);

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
    /// <param name="includeDisabled">是否包含已禁用的规则</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则列表</returns>
    Task<List<RateLimitRule>> GetAllRulesAsync(bool includeDisabled = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据路径获取适用的频率限制规则
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>适用的频率限制规则列表</returns>
    Task<List<RateLimitRule>> GetApplicableRulesAsync(
        string path,
        string method,
        string ipAddress,
        Guid? apiTokenId = null,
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
    /// 清除特定客户端的限制计数
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否成功清除</returns>
    Task<bool> ResetClientCountersAsync(
        string ipAddress,
        Guid? apiTokenId = null,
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
}