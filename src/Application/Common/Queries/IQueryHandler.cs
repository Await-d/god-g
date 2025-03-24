using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Application.Common.Queries;

/// <summary>
/// 查询处理器接口
/// </summary>
/// <typeparam name="TQuery">查询类型</typeparam>
/// <typeparam name="TResult">返回值类型</typeparam>
public interface IQueryHandler<in TQuery, TResult> 
    where TQuery : IQuery<TResult>
{
    /// <summary>
    /// 处理查询
    /// </summary>
    /// <param name="query">查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询结果</returns>
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
} 