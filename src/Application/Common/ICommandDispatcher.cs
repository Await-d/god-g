using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common.Commands;

namespace GodApi.Application.Common;

/// <summary>
/// 命令分发器接口
/// </summary>
public interface ICommandDispatcher
{
    /// <summary>
    /// 分发命令
    /// </summary>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task DispatchAsync(ICommand command, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 分发带返回值的命令
    /// </summary>
    /// <typeparam name="TResult">返回值类型</typeparam>
    /// <param name="command">命令</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>命令结果</returns>
    Task<TResult> DispatchAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
} 