using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Application.Common;
using GodApi.Application.Common.Commands;
using GodApi.Application.Common.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace GodApi.Infrastructure.CQRS;

/// <summary>
/// 命令分发器实现
/// </summary>
public class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    
    /// <summary>
    /// 初始化命令分发器
    /// </summary>
    /// <param name="serviceProvider">服务提供程序</param>
    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    /// <summary>
    /// 分发命令
    /// </summary>
    public async Task DispatchAsync(ICommand command, CancellationToken cancellationToken = default)
    {
        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(commandType);
        
        var handler = _serviceProvider.GetService(handlerType);
        if (handler == null)
        {
            throw new CommandNotSupportedException(commandType);
        }
        
        try
        {
            await (Task)handlerType.GetMethod("HandleAsync")
                .Invoke(handler, new object[] { command, cancellationToken });
        }
        catch (Exception ex) when (ex.InnerException != null)
        {
            // 处理通过反射调用时的异常包装
            throw ex.InnerException;
        }
    }
    
    /// <summary>
    /// 分发带返回值的命令
    /// </summary>
    public async Task<TResult> DispatchAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TResult));
        
        var handler = _serviceProvider.GetService(handlerType);
        if (handler == null)
        {
            throw new CommandNotSupportedException(commandType);
        }
        
        try
        {
            return await (Task<TResult>)handlerType.GetMethod("HandleAsync")
                .Invoke(handler, new object[] { command, cancellationToken });
        }
        catch (Exception ex) when (ex.InnerException != null)
        {
            // 处理通过反射调用时的异常包装
            throw ex.InnerException;
        }
    }
} 