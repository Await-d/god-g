using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Content;
using GodApi.Infrastructure.Common.Commands;
using GodApi.Infrastructure.Common.Exceptions;

namespace GodApi.Application.Content.Commands.UpdateContent;

/// <summary>
/// 更新内容命令处理程序
/// </summary>
public class UpdateContentCommandHandler : ICommandHandler<UpdateContentCommand>
{
    private readonly IContentService _contentService;
    
    /// <summary>
    /// 初始化更新内容命令处理程序
    /// </summary>
    /// <param name="contentService">内容服务</param>
    public UpdateContentCommandHandler(IContentService contentService)
    {
        _contentService = contentService;
    }
    
    /// <summary>
    /// 处理命令
    /// </summary>
    public async Task HandleAsync(UpdateContentCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            // 验证命令
            ValidateCommand(command);
            
            // 调用领域服务更新内容
            await _contentService.UpdateContentAsync(
                command.ContentId,
                command.Title,
                command.Body,
                command.Tags,
                cancellationToken);
        }
        catch (GodApi.Domain.Models.Technical.Exceptions.EntityNotFoundException ex)
        {
            // 将领域实体未找到异常转换为应用层异常
            throw ResourceNotFoundException.FromEntityNotFoundException(ex);
        }
        catch (GodApi.Domain.Models.Technical.Validation.DomainValidationException ex)
        {
            // 将领域验证异常转换为应用层异常
            throw CommandValidationException.FromDomainValidationException(ex);
        }
        catch (GodApi.Domain.Models.Technical.Exceptions.BusinessRuleViolationException ex)
        {
            // 将领域业务规则违反异常转换为应用层异常
            throw BusinessRuleBreakedException.FromDomainException(ex);
        }
    }
    
    /// <summary>
    /// 验证命令
    /// </summary>
    private void ValidateCommand(UpdateContentCommand command)
    {
        var errors = new List<ValidationError>();
        
        if (command.ContentId == Guid.Empty)
        {
            errors.Add(new ValidationError(nameof(command.ContentId), "内容ID不能为空"));
        }
        
        if (string.IsNullOrEmpty(command.Title))
        {
            errors.Add(new ValidationError(nameof(command.Title), "标题不能为空"));
        }
        
        if (string.IsNullOrEmpty(command.Body))
        {
            errors.Add(new ValidationError(nameof(command.Body), "内容主体不能为空"));
        }
        
        if (errors.Count > 0)
        {
            throw new CommandValidationException(errors);
        }
    }
} 