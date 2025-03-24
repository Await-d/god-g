using System;

namespace GodApi.Application.Common.Exceptions;

/// <summary>
/// 命令不支持异常
/// </summary>
public class CommandNotSupportedException : ApplicationException
{
    /// <summary>
    /// 命令类型
    /// </summary>
    public Type CommandType { get; }
    
    /// <summary>
    /// 初始化命令不支持异常
    /// </summary>
    /// <param name="commandType">命令类型</param>
    public CommandNotSupportedException(Type commandType)
        : base($"命令类型 {commandType.Name} 不受支持或没有注册处理程序", "COMMAND_NOT_SUPPORTED")
    {
        CommandType = commandType;
    }
} 