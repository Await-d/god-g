using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common;
using GodApi.Application.Common.Exceptions;
using GodApi.Application.Common.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace GodApi.Infrastructure.CQRS;

/// <summary>
/// 查询分发器实现
/// </summary>
public class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    
    /// <summary>
    /// 初始化查询分发器
    /// </summary>
    /// <param name="serviceProvider">服务提供程序</param>
    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    /// <summary>
    /// 分发查询
    /// </summary>
    public async Task<TResult> DispatchAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        var queryType = query.GetType();
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));
        
        var handler = _serviceProvider.GetService(handlerType);
        if (handler == null)
        {
            throw new QueryNotSupportedException(queryType);
        }
        
        try
        {
            return await (Task<TResult>)handlerType.GetMethod("HandleAsync")
                .Invoke(handler, new object[] { query, cancellationToken });
        }
        catch (Exception ex) when (ex.InnerException != null)
        {
            // 处理通过反射调用时的异常包装
            throw ex.InnerException;
        }
    }
} 