using System;
using System.Text.Json;
using GodApi.Domain.Models.Technical;

namespace GodApi.Domain.Models.Analytics;

/// <summary>
/// 性能日志实体，用于追踪系统性能指标
/// </summary>
public class PerformanceLog : Entity
{
    /// <summary>
    /// 组件名称
    /// </summary>
    public string ComponentName { get; private set; }

    /// <summary>
    /// 操作名称
    /// </summary>
    public string OperationName { get; private set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartTime { get; private set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndTime { get; private set; }

    /// <summary>
    /// 持续时间（毫秒）
    /// </summary>
    public long DurationMs { get; private set; }

    /// <summary>
    /// 成功标志
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMessage { get; private set; }

    /// <summary>
    /// 请求路径
    /// </summary>
    public string RequestPath { get; private set; }

    /// <summary>
    /// 请求方法
    /// </summary>
    public string RequestMethod { get; private set; }

    /// <summary>
    /// 客户端IP
    /// </summary>
    public string ClientIp { get; private set; }

    /// <summary>
    /// 实例ID
    /// </summary>
    public string InstanceId { get; private set; }

    /// <summary>
    /// 环境名称（开发、测试、生产）
    /// </summary>
    public string Environment { get; private set; }

    /// <summary>
    /// 附加数据（JSON格式）
    /// </summary>
    public string AdditionalData { get; private set; }

    /// <summary>
    /// 堆栈跟踪（如果有错误）
    /// </summary>
    public string StackTrace { get; private set; }

    /// <summary>
    /// 用户ID（如果有）
    /// </summary>
    public Guid? UserId { get; private set; }

    /// <summary>
    /// 关联追踪ID
    /// </summary>
    public string CorrelationId { get; private set; }

    /// <summary>
    /// 内存使用（MB）
    /// </summary>
    public double? MemoryUsageMb { get; private set; }

    /// <summary>
    /// CPU使用率（百分比）
    /// </summary>
    public double? CpuUsagePercent { get; private set; }

    protected PerformanceLog() { }

    public PerformanceLog(
        string componentName,
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string requestPath = null,
        string requestMethod = null,
        string clientIp = null,
        string instanceId = null,
        string environment = null,
        string errorMessage = null,
        string additionalData = null,
        string stackTrace = null,
        Guid? userId = null,
        string correlationId = null,
        double? memoryUsageMb = null,
        double? cpuUsagePercent = null)
    {
        if (string.IsNullOrEmpty(componentName))
            throw new ArgumentException("组件名称不能为空", nameof(componentName));

        if (string.IsNullOrEmpty(operationName))
            throw new ArgumentException("操作名称不能为空", nameof(operationName));

        if (endTime < startTime)
            throw new ArgumentException("结束时间不能早于开始时间", nameof(endTime));

        ComponentName = componentName;
        OperationName = operationName;
        StartTime = startTime;
        EndTime = endTime;
        DurationMs = (long)(endTime - startTime).TotalMilliseconds;
        IsSuccess = isSuccess;
        RequestPath = requestPath;
        RequestMethod = requestMethod;
        ClientIp = clientIp;
        InstanceId = instanceId;
        Environment = environment;
        ErrorMessage = errorMessage;
        AdditionalData = additionalData ?? "{}";
        StackTrace = stackTrace;
        UserId = userId;
        CorrelationId = correlationId;
        MemoryUsageMb = memoryUsageMb;
        CpuUsagePercent = cpuUsagePercent;
    }

    /// <summary>
    /// 创建API性能日志
    /// </summary>
    public static PerformanceLog CreateApiPerformanceLog(
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string requestPath,
        string requestMethod,
        string clientIp,
        string instanceId,
        string environment,
        Guid? userId = null,
        string correlationId = null,
        string errorMessage = null,
        string stackTrace = null)
    {
        return new PerformanceLog(
            "API",
            operationName,
            startTime,
            endTime,
            isSuccess,
            requestPath,
            requestMethod,
            clientIp,
            instanceId,
            environment,
            errorMessage,
            null,
            stackTrace,
            userId,
            correlationId
        );
    }

    /// <summary>
    /// 创建数据库性能日志
    /// </summary>
    public static PerformanceLog CreateDatabasePerformanceLog(
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string instanceId,
        string environment,
        string correlationId = null,
        string errorMessage = null,
        string stackTrace = null)
    {
        return new PerformanceLog(
            "Database",
            operationName,
            startTime,
            endTime,
            isSuccess,
            null,
            null,
            null,
            instanceId,
            environment,
            errorMessage,
            null,
            stackTrace,
            null,
            correlationId
        );
    }

    /// <summary>
    /// 创建外部服务调用性能日志
    /// </summary>
    public static PerformanceLog CreateExternalServicePerformanceLog(
        string serviceName,
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string instanceId,
        string environment,
        string requestPath = null,
        string requestMethod = null,
        string correlationId = null,
        string errorMessage = null,
        string stackTrace = null)
    {
        return new PerformanceLog(
            $"ExternalService.{serviceName}",
            operationName,
            startTime,
            endTime,
            isSuccess,
            requestPath,
            requestMethod,
            null,
            instanceId,
            environment,
            errorMessage,
            null,
            stackTrace,
            null,
            correlationId
        );
    }

    /// <summary>
    /// 创建缓存性能日志
    /// </summary>
    public static PerformanceLog CreateCachePerformanceLog(
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string instanceId,
        string environment,
        string correlationId = null,
        string errorMessage = null)
    {
        return new PerformanceLog(
            "Cache",
            operationName,
            startTime,
            endTime,
            isSuccess,
            null,
            null,
            null,
            instanceId,
            environment,
            errorMessage,
            null,
            null,
            null,
            correlationId
        );
    }

    /// <summary>
    /// 创建业务逻辑性能日志
    /// </summary>
    public static PerformanceLog CreateBusinessLogicPerformanceLog(
        string operationName,
        DateTime startTime,
        DateTime endTime,
        bool isSuccess,
        string instanceId,
        string environment,
        Guid? userId = null,
        string correlationId = null,
        string errorMessage = null,
        string stackTrace = null)
    {
        return new PerformanceLog(
            "BusinessLogic",
            operationName,
            startTime,
            endTime,
            isSuccess,
            null,
            null,
            null,
            instanceId,
            environment,
            errorMessage,
            null,
            stackTrace,
            userId,
            correlationId
        );
    }

    /// <summary>
    /// 添加额外性能数据
    /// </summary>
    /// <param name="key">数据键</param>
    /// <param name="value">数据值</param>
    public void AddAdditionalData(string key, object value)
    {
        if (string.IsNullOrEmpty(key)) return;

        try
        {
            var data = string.IsNullOrEmpty(AdditionalData) || AdditionalData == "{}"
                ? new System.Collections.Generic.Dictionary<string, object>()
                : JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<string, object>>(AdditionalData);

            data[key] = value;
            AdditionalData = JsonSerializer.Serialize(data);
        }
        catch
        {
            // 如果解析失败，则创建新的额外数据
            AdditionalData = $"{{\"{key}\":{JsonSerializer.Serialize(value)}}}";
        }
    }

    /// <summary>
    /// 设置系统资源使用情况
    /// </summary>
    /// <param name="memoryUsageMb">内存使用（MB）</param>
    /// <param name="cpuUsagePercent">CPU使用率（百分比）</param>
    public void SetResourceUsage(double memoryUsageMb, double cpuUsagePercent)
    {
        MemoryUsageMb = memoryUsageMb;
        CpuUsagePercent = cpuUsagePercent;
    }

    /// <summary>
    /// 设置错误信息
    /// </summary>
    /// <param name="errorMessage">错误信息</param>
    /// <param name="stackTrace">堆栈跟踪</param>
    public void SetError(string errorMessage, string stackTrace = null)
    {
        IsSuccess = false;
        ErrorMessage = errorMessage;
        StackTrace = stackTrace;
    }
}