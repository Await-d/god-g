using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common.Queries;

namespace GodApi.Application.Common;

/// <summary>
/// 查询分发器接口
/// </summary>
public interface IQueryDispatcher
{
    /// <summary>
    /// 分发查询
    /// </summary>
    /// <typeparam name="TResult">返回值类型</typeparam>
    /// <param name="query">查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询结果</returns>
    Task<TResult> DispatchAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
} 