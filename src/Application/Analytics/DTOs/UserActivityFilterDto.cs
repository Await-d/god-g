using System;
using System.Collections.Generic;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 用户活动筛选DTO
    /// </summary>
    public class UserActivityFilterDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public Guid? SessionId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// 活动类型列表
        /// </summary>
        public List<string> ActivityTypes { get; set; }

        /// <summary>
        /// 活动类别
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// 活动类别列表
        /// </summary>
        public List<string> Categories { get; set; }

        /// <summary>
        /// 活动动作
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// 活动动作列表
        /// </summary>
        public List<string> Actions { get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        public string ResourceType { get; set; }

        /// <summary>
        /// 资源ID
        /// </summary>
        public string ResourceId { get; set; }

        /// <summary>
        /// URL包含
        /// </summary>
        public string UrlContains { get; set; }

        /// <summary>
        /// 路径包含
        /// </summary>
        public string PathContains { get; set; }

        /// <summary>
        /// HTTP方法
        /// </summary>
        public string HttpMethod { get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        public int? StatusCode { get; set; }

        /// <summary>
        /// 最小持续时间
        /// </summary>
        public double? MinDuration { get; set; }

        /// <summary>
        /// 最大持续时间
        /// </summary>
        public double? MaxDuration { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 用户代理包含
        /// </summary>
        public string UserAgentContains { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        public string DeviceType { get; set; }

        /// <summary>
        /// 浏览器
        /// </summary>
        public string Browser { get; set; }

        /// <summary>
        /// 操作系统
        /// </summary>
        public string OperatingSystem { get; set; }

        /// <summary>
        /// 国家
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 引荐来源包含
        /// </summary>
        public string ReferrerContains { get; set; }

        /// <summary>
        /// 是否只查询成功的活动
        /// </summary>
        public bool? OnlySuccessful { get; set; }

        /// <summary>
        /// 是否只查询失败的活动
        /// </summary>
        public bool? OnlyFailed { get; set; }

        /// <summary>
        /// 关键词搜索 (搜索描述和额外数据)
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 页码，从1开始
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortBy { get; set; } = "Timestamp";

        /// <summary>
        /// 是否升序
        /// </summary>
        public bool SortAscending { get; set; } = false;
    }
}