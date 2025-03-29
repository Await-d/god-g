using System;
using GodApi.Domain.Models.Technical;
using GodApi.Domain.Models.Technical.Validation;

namespace GodApi.Domain.Models.Route;

/// <summary>
/// 路由审核状态
/// </summary>
public enum RouteReviewStatus
{
    /// <summary>
    /// 待审核
    /// </summary>
    Pending = 0,

    /// <summary>
    /// 已批准
    /// </summary>
    Approved = 1,

    /// <summary>
    /// 已拒绝
    /// </summary>
    Rejected = 2
}

/// <summary>
/// 路由审核实体
/// </summary>
public class RouteReview : ValidationEntity
{
    /// <summary>
    /// 路由ID
    /// </summary>
    public Guid RouteId { get; private set; }

    /// <summary>
    /// 申请用户ID
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 审核员ID
    /// </summary>
    public Guid? ReviewerId { get; private set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public RouteReviewStatus Status { get; private set; }

    /// <summary>
    /// 申请说明
    /// </summary>
    public string RequestNote { get; private set; }

    /// <summary>
    /// 审核意见
    /// </summary>
    public string ReviewComment { get; private set; }

    /// <summary>
    /// 申请时间
    /// </summary>
    public DateTime RequestedAt { get; private set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <summary>
    /// 供ORM使用的私有构造函数
    /// </summary>
    private RouteReview() { }

    /// <summary>
    /// 创建路由审核
    /// </summary>
    /// <param name="routeId">路由ID</param>
    /// <param name="userId">用户ID</param>
    /// <param name="requestNote">申请说明</param>
    public RouteReview(Guid routeId, Guid userId, string requestNote)
    {
        if (routeId == Guid.Empty)
        {
            throw new ArgumentException("路由ID不能为空", nameof(routeId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("用户ID不能为空", nameof(userId));
        }

        RouteId = routeId;
        UserId = userId;
        RequestNote = requestNote ?? "";
        Status = RouteReviewStatus.Pending;
        RequestedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 批准审核
    /// </summary>
    /// <param name="reviewerId">审核员ID</param>
    /// <param name="comment">审核意见</param>
    public void Approve(Guid reviewerId, string comment = null)
    {
        if (Status != RouteReviewStatus.Pending)
        {
            throw new InvalidOperationException("只能审核待审核状态的请求");
        }

        if (reviewerId == Guid.Empty)
        {
            throw new ArgumentException("审核员ID不能为空", nameof(reviewerId));
        }

        ReviewerId = reviewerId;
        Status = RouteReviewStatus.Approved;
        ReviewComment = comment;
        ReviewedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 拒绝审核
    /// </summary>
    /// <param name="reviewerId">审核员ID</param>
    /// <param name="comment">审核意见</param>
    public void Reject(Guid reviewerId, string comment)
    {
        if (Status != RouteReviewStatus.Pending)
        {
            throw new InvalidOperationException("只能审核待审核状态的请求");
        }

        if (reviewerId == Guid.Empty)
        {
            throw new ArgumentException("审核员ID不能为空", nameof(reviewerId));
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ArgumentException("拒绝时必须提供审核意见", nameof(comment));
        }

        ReviewerId = reviewerId;
        Status = RouteReviewStatus.Rejected;
        ReviewComment = comment;
        ReviewedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 验证实体
    /// </summary>
    public override ValidationResult Validate()
    {
        var result = ValidationResult.Success();

        if (RouteId == Guid.Empty)
        {
            result.AddError(nameof(RouteId), "路由ID不能为空");
        }

        if (UserId == Guid.Empty)
        {
            result.AddError(nameof(UserId), "用户ID不能为空");
        }

        if (Status == RouteReviewStatus.Rejected && string.IsNullOrWhiteSpace(ReviewComment))
        {
            result.AddError(nameof(ReviewComment), "拒绝时必须提供审核意见");
        }

        if (ReviewedAt.HasValue && ReviewerId == Guid.Empty)
        {
            result.AddError(nameof(ReviewerId), "已审核时审核员ID不能为空");
        }

        return result;
    }
}