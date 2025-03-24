using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 查询不支持异常
/// </summary>
public class QueryNotSupportedException : ApplicationException
{
    /// <summary>
    /// 查询类型
    /// </summary>
    public Type QueryType { get; }
    
    /// <summary>
    /// 初始化查询不支持异常
    /// </summary>
    /// <param name="queryType">查询类型</param>
    public QueryNotSupportedException(Type queryType)
        : base($"查询类型 {queryType.Name} 不受支持或没有注册处理程序", "QUERY_NOT_SUPPORTED")
    {
        QueryType = queryType;
    }
} 