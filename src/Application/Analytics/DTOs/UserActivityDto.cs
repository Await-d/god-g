using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GodApi.Application.Analytics.DTOs
{
    /// <summary>
    /// 用户活动数据传输对象
    /// </summary>
    public class UserActivityDto
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 用户ID（如果已登录）
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// 用户名（如果已登录）
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }

        /// <summary>
        /// 活动描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 活动发生时间
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// 用户代理
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// 页面URL
        /// </summary>
        public string PageUrl { get; set; }

        /// <summary>
        /// 页面标题
        /// </summary>
        public string PageTitle { get; set; }

        /// <summary>
        /// 引荐URL
        /// </summary>
        public string ReferrerUrl { get; set; }

        /// <summary>
        /// 资源ID（如适用）
        /// </summary>
        public Guid? ResourceId { get; set; }

        /// <summary>
        /// 资源类型（如适用）
        /// </summary>
        public string ResourceType { get; set; }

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
        /// 地理位置
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 持续时间（秒）
        /// </summary>
        public int? Duration { get; set; }

        /// <summary>
        /// 事件数据（JSON格式）
        /// </summary>
        public string EventData { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool? IsSuccessful { get; set; }

        /// <summary>
        /// 错误消息（如果有）
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}