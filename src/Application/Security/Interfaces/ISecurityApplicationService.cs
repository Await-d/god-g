using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Security.DTOs;
using GodApi.Application.Responses;

namespace GodApi.Application.Security.Interfaces;

/// <summary>
/// 安全应用服务接口 - 统一管理系统安全功能
/// </summary>
public interface ISecurityApplicationService
{
    #region IP访问控制管理

    /// <summary>
    /// 创建IP访问控制规则
    /// </summary>
    /// <param name="dto">IP访问控制创建DTO</param>
    /// <param name="createdById">创建者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的访问控制规则</returns>
    Task<IpAccessControlDto> CreateIpAccessControlAsync(
        CreateIpAccessControlDto dto,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新IP访问控制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="dto">更新DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的访问控制规则</returns>
    Task<IpAccessControlDto> UpdateIpAccessControlAsync(
        Guid id,
        UpdateIpAccessControlDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除IP访问控制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<bool> DeleteIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP访问控制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问控制规则</returns>
    Task<IpAccessControlDto> GetIpAccessControlAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有IP访问控制规则
    /// </summary>
    /// <param name="controlType">控制类型（可选）</param>
    /// <param name="isEnabled">是否启用（可选）</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页的访问控制规则列表</returns>
    Task<PagedResult<IpAccessControlDto>> GetIpAccessControlsAsync(
        int? controlType = null,
        bool? isEnabled = null,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 检查IP访问权限
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问检查结果</returns>
    Task<IpAccessCheckResultDto> CheckIpAccessAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    #endregion

    #region CIDR范围管理

    /// <summary>
    /// 创建CIDR范围
    /// </summary>
    /// <param name="dto">CIDR范围创建DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的CIDR范围</returns>
    Task<IpCidrRangeDto> CreateIpCidrRangeAsync(
        CreateIpCidrRangeDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新CIDR范围
    /// </summary>
    /// <param name="id">范围ID</param>
    /// <param name="dto">更新DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的CIDR范围</returns>
    Task<IpCidrRangeDto> UpdateIpCidrRangeAsync(
        Guid id,
        UpdateIpCidrRangeDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除CIDR范围
    /// </summary>
    /// <param name="id">范围ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<bool> DeleteIpCidrRangeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取指定访问控制的所有CIDR范围
    /// </summary>
    /// <param name="ipAccessControlId">访问控制ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>CIDR范围列表</returns>
    Task<List<IpCidrRangeDto>> GetIpCidrRangesByAccessControlAsync(
        Guid ipAccessControlId,
        CancellationToken cancellationToken = default);

    #endregion

    #region 频率限制规则管理

    /// <summary>
    /// 创建频率限制规则
    /// </summary>
    /// <param name="dto">频率限制规则创建DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的频率限制规则</returns>
    Task<RateLimitRuleDto> CreateRateLimitRuleAsync(
        CreateRateLimitRuleDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新频率限制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="dto">更新DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的频率限制规则</returns>
    Task<RateLimitRuleDto> UpdateRateLimitRuleAsync(
        Guid id,
        UpdateRateLimitRuleDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 删除频率限制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    Task<bool> DeleteRateLimitRuleAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取频率限制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制规则</returns>
    Task<RateLimitRuleDto> GetRateLimitRuleAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取所有频率限制规则
    /// </summary>
    /// <param name="isEnabled">是否启用（可选）</param>
    /// <param name="pathPattern">路径模式（可选）</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页的频率限制规则列表</returns>
    Task<PagedResult<RateLimitRuleDto>> GetRateLimitRulesAsync(
        bool? isEnabled = null,
        string pathPattern = null,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取适用于指定请求的频率限制规则
    /// </summary>
    /// <param name="path">请求路径</param>
    /// <param name="method">HTTP方法</param>
    /// <param name="ipAddress">IP地址（可选）</param>
    /// <param name="apiTokenId">API令牌ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>匹配的频率限制规则列表</returns>
    Task<List<RateLimitRuleDto>> GetMatchingRateLimitRulesAsync(
        string path,
        string method,
        string ipAddress = null,
        Guid? apiTokenId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 启用/禁用频率限制规则
    /// </summary>
    /// <param name="id">规则ID</param>
    /// <param name="enabled">启用状态</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>操作结果</returns>
    Task<bool> ToggleRateLimitRuleAsync(
        Guid id,
        bool enabled,
        CancellationToken cancellationToken = default);

    #endregion

    #region 频率限制违规记录管理

    /// <summary>
    /// 记录频率限制违规
    /// </summary>
    /// <param name="dto">违规记录创建DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的违规记录</returns>
    Task<RateLimitViolationDto> LogRateLimitViolationAsync(
        CreateRateLimitViolationDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取频率限制违规记录
    /// </summary>
    /// <param name="startDate">开始日期（可选）</param>
    /// <param name="endDate">结束日期（可选）</param>
    /// <param name="ipAddress">IP地址（可选）</param>
    /// <param name="ruleId">规则ID（可选）</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">页大小</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页的违规记录列表</returns>
    Task<PagedResult<RateLimitViolationDto>> GetRateLimitViolationsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string ipAddress = null,
        Guid? ruleId = null,
        int pageIndex = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP的当前封禁状态
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>封禁检查结果</returns>
    Task<IpBlockStatusDto> GetIpBlockStatusAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 手动解除IP封禁
    /// </summary>
    /// <param name="ipAddress">IP地址</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>解封结果</returns>
    Task<bool> UnblockIpAsync(
        string ipAddress,
        CancellationToken cancellationToken = default);

    #endregion

    #region 安全统计和报告

    /// <summary>
    /// 获取安全统计概览
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安全统计概览</returns>
    Task<SecurityOverviewDto> GetSecurityOverviewAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取频率限制统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>频率限制统计</returns>
    Task<RateLimitStatisticsDto> GetRateLimitStatisticsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取IP访问统计
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>IP访问统计</returns>
    Task<IpAccessStatisticsDto> GetIpAccessStatisticsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取最活跃的违规IP列表
    /// </summary>
    /// <param name="startDate">开始日期</param>
    /// <param name="endDate">结束日期</param>
    /// <param name="topCount">返回条数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>违规IP统计列表</returns>
    Task<List<IpViolationStatsDto>> GetTopViolationIpsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        int topCount = 10,
        CancellationToken cancellationToken = default);

    #endregion

    #region 安全配置管理

    /// <summary>
    /// 获取全局安全配置
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安全配置</returns>
    Task<SecurityConfigDto> GetSecurityConfigAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新全局安全配置
    /// </summary>
    /// <param name="dto">安全配置更新DTO</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的安全配置</returns>
    Task<SecurityConfigDto> UpdateSecurityConfigAsync(
        UpdateSecurityConfigDto dto,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 重置安全配置为默认值
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>重置后的安全配置</returns>
    Task<SecurityConfigDto> ResetSecurityConfigAsync(
        CancellationToken cancellationToken = default);

    #endregion

    #region 批量操作

    /// <summary>
    /// 批量创建IP访问控制规则
    /// </summary>
    /// <param name="dtos">IP访问控制创建DTO列表</param>
    /// <param name="createdById">创建者ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量操作结果</returns>
    Task<BatchOperationResultDto<IpAccessControlDto>> BatchCreateIpAccessControlsAsync(
        List<CreateIpAccessControlDto> dtos,
        Guid? createdById = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量删除IP访问控制规则
    /// </summary>
    /// <param name="ids">规则ID列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量删除结果</returns>
    Task<BatchOperationResultDto<Guid>> BatchDeleteIpAccessControlsAsync(
        List<Guid> ids,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量启用/禁用频率限制规则
    /// </summary>
    /// <param name="ids">规则ID列表</param>
    /// <param name="enabled">启用状态</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量操作结果</returns>
    Task<BatchOperationResultDto<Guid>> BatchToggleRateLimitRulesAsync(
        List<Guid> ids,
        bool enabled,
        CancellationToken cancellationToken = default);

    #endregion
}