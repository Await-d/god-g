using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Domain.Models.Analytics;

namespace GodApi.Domain.Repositories.Analytics
{
    /// <summary>
    /// 用户活动仓储接口
    /// </summary>
    public interface IUserActivityRepository
    {
        /// <summary>
        /// 添加用户活动
        /// </summary>
        /// <param name="activity">用户活动实体</param>
        /// <returns>任务</returns>
        Task AddAsync(UserActivity activity);

        /// <summary>
        /// 批量添加用户活动
        /// </summary>
        /// <param name="activities">用户活动列表</param>
        /// <returns>任务</returns>
        Task AddRangeAsync(IEnumerable<UserActivity> activities);

        /// <summary>
        /// 根据ID获取用户活动
        /// </summary>
        /// <param name="id">活动ID</param>
        /// <returns>用户活动实体</returns>
        Task<UserActivity> GetByIdAsync(Guid id);

        /// <summary>
        /// 获取用户的活动历史
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="activityType">活动类型（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <param name="skip">跳过记录数</param>
        /// <param name="take">获取记录数</param>
        /// <returns>用户活动列表</returns>
        Task<List<UserActivity>> GetUserActivitiesAsync(
            Guid userId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int skip = 0,
            int take = 50);

        /// <summary>
        /// 获取会话的活动历史
        /// </summary>
        /// <param name="sessionId">会话ID</param>
        /// <param name="activityType">活动类型（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <param name="skip">跳过记录数</param>
        /// <param name="take">获取记录数</param>
        /// <returns>会话活动列表</returns>
        Task<List<UserActivity>> GetSessionActivitiesAsync(
            string sessionId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int skip = 0,
            int take = 50);

        /// <summary>
        /// 获取资源的访问活动
        /// </summary>
        /// <param name="resourceId">资源ID</param>
        /// <param name="resourceType">资源类型（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <param name="skip">跳过记录数</param>
        /// <param name="take">获取记录数</param>
        /// <returns>资源访问活动列表</returns>
        Task<List<UserActivity>> GetResourceActivitiesAsync(
            Guid resourceId,
            string resourceType = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int skip = 0,
            int take = 50);

        /// <summary>
        /// 获取指定时间范围内的活动
        /// </summary>
        /// <param name="activityType">活动类型（可选）</param>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="skip">跳过记录数</param>
        /// <param name="take">获取记录数</param>
        /// <returns>活动列表</returns>
        Task<List<UserActivity>> GetActivitiesByDateRangeAsync(
            string activityType = null,
            DateTime startDate = default,
            DateTime? endDate = null,
            int skip = 0,
            int take = 100);

        /// <summary>
        /// 获取活动总数
        /// </summary>
        /// <param name="activityType">活动类型（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <returns>活动总数</returns>
        Task<int> GetActivitiesCountAsync(
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null);

        /// <summary>
        /// 获取用户活动总数
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="activityType">活动类型（可选）</param>
        /// <param name="startDate">开始日期（可选）</param>
        /// <param name="endDate">结束日期（可选）</param>
        /// <returns>用户活动总数</returns>
        Task<int> GetUserActivitiesCountAsync(
            Guid userId,
            string activityType = null,
            DateTime? startDate = null,
            DateTime? endDate = null);

        /// <summary>
        /// 按活动类型统计
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>活动类型及对应数量的字典</returns>
        Task<Dictionary<string, int>> GetActivityTypeStatisticsAsync(
            DateTime startDate,
            DateTime endDate);

        /// <summary>
        /// 清理过期活动数据
        /// </summary>
        /// <param name="retentionDays">保留天数</param>
        /// <returns>删除的记录数</returns>
        Task<int> CleanupOldActivitiesAsync(int retentionDays);

        /// <summary>
        /// 统计总访问量
        /// </summary>
        /// <returns>总访问量</returns>
        Task<int> CountTotalVisitsAsync();

        /// <summary>
        /// 统计指定日期范围内的访问量
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>访问量</returns>
        Task<int> CountVisitsByDateRangeAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 统计活跃用户数
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>活跃用户数</returns>
        Task<int> CountActiveUsersAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 获取平均响应时间
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>平均响应时间（毫秒）</returns>
        Task<double> GetAverageResponseTimeAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 统计指定日期范围内的请求总数
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>请求总数</returns>
        Task<int> CountRequestsByDateRangeAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 统计指定日期范围内的错误请求数
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>错误请求数</returns>
        Task<int> CountErrorRequestsAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 统计API总调用次数
        /// </summary>
        /// <returns>API总调用次数</returns>
        Task<int> CountTotalApiCallsAsync();

        /// <summary>
        /// 获取系统启动时间
        /// </summary>
        /// <returns>系统启动时间</returns>
        Task<DateTime?> GetSystemStartTimeAsync();

        /// <summary>
        /// 获取每日访问数据
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <returns>每日访问数据列表</returns>
        Task<List<DailyAccessData>> GetDailyAccessDataAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 获取热门路线数据
        /// </summary>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="limit">限制数量</param>
        /// <returns>热门路线数据列表</returns>
        Task<List<PopularRoute>> GetPopularRoutesAsync(DateTime startDate, DateTime endDate, int limit);

        /// <summary>
        /// 获取系统CPU使用率
        /// </summary>
        /// <returns>CPU使用率（百分比）</returns>
        Task<int> GetSystemCpuUsageAsync();

        /// <summary>
        /// 获取系统内存使用率
        /// </summary>
        /// <returns>内存使用率（百分比）</returns>
        Task<int> GetSystemMemoryUsageAsync();

        /// <summary>
        /// 获取系统磁盘使用率
        /// </summary>
        /// <returns>磁盘使用率（百分比）</returns>
        Task<int> GetSystemDiskUsageAsync();

        /// <summary>
        /// 获取活跃连接数
        /// </summary>
        /// <returns>活跃连接数</returns>
        Task<int> GetActiveConnectionsCountAsync();

        /// <summary>
        /// 获取排队请求数
        /// </summary>
        /// <returns>排队请求数</returns>
        Task<int> GetQueuedRequestsCountAsync();

        /// <summary>
        /// 获取最近错误记录
        /// </summary>
        /// <param name="count">数量</param>
        /// <returns>错误记录列表</returns>
        Task<List<SystemError>> GetRecentErrorsAsync(int count);

        /// <summary>
        /// 获取指定时间范围内的不同活跃用户数
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>不同活跃用户数</returns>
        Task<int> GetUniqueActiveUsersCountAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取指定时间范围内的活动数量
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>活动数量</returns>
        Task<int> GetActivityCountAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取指定时间范围内的错误数量
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>错误数量</returns>
        Task<int> GetErrorCountAsync(DateTime startTime, DateTime endTime);
    }
}