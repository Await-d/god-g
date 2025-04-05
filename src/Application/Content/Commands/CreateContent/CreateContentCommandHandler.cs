using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Services.Content;
using GodApi.Infrastructure.Common.Commands;
using GodApi.Infrastructure.Common.Exceptions;

namespace GodApi.Application.Content.Commands.CreateContent;

/// <summary>
/// 创建内容命令处理程序
/// </summary>
public class CreateContentCommandHandler : ICommandHandler<CreateContentCommand, Guid>
{
    private readonly IContentService _contentService;
    
    /// <summary>
    /// 初始化创建内容命令处理程序
    /// </summary>
    /// <param name="contentService">内容服务</param>
    public CreateContentCommandHandler(IContentService contentService)
    {
        _contentService = contentService;
    }
    
    /// <summary>
    /// 处理命令
    /// </summary>
    public async Task<Guid> HandleAsync(CreateContentCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            // 验证命令
            ValidateCommand(command);
            
            // 调用领域服务创建内容
            var contentId = await _contentService.CreateContentAsync(
                command.Title,
                command.Body,
                command.AuthorId,
                command.Tags,
                cancellationToken);
                
            return contentId;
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
    private void ValidateCommand(CreateContentCommand command)
    {
        var errors = new List<ValidationError>();
        
        if (string.IsNullOrEmpty(command.Title))
        {
            errors.Add(new ValidationError(nameof(command.Title), "标题不能为空"));
        }
        
        if (string.IsNullOrEmpty(command.Body))
        {
            errors.Add(new ValidationError(nameof(command.Body), "内容主体不能为空"));
        }
        
        if (command.AuthorId == Guid.Empty)
        {
            errors.Add(new ValidationError(nameof(command.AuthorId), "作者ID不能为空"));
        }
        
        if (errors.Count > 0)
        {
            throw new CommandValidationException(errors);
        }
    }
} 