using System;

namespace GodApi.Api.Models.Responses.Routes;

/// <summary>
/// 路由审核请求响应模型
/// </summary>
public class RouteReviewResponseVo
{
    /// <summary>
    /// 审核请求ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// 提交用户ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 审核说明
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// 审核反馈
    /// </summary>
    public string Feedback { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime LastModifiedDate { get; set; }
}