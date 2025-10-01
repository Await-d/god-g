using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Infrastructure.Services.Git;
using GodApi.Domain.Services.Git;
using GodApi.Domain.Models.Git;
using GodApi.Api.Models.Git;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers.Git;

/// <summary>
/// Git凭据管理控制器
/// </summary>
[ApiController]
[Route("api/git")]
[Authorize]
public class GitCredentialsController : ControllerBase
{
    private readonly IGitAuthService _gitAuthService;
    private readonly GitAuthApplicationService _gitAuthApplicationService;
    private readonly ILogger<GitCredentialsController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="gitAuthService">Git认证服务</param>
    /// <param name="gitAuthApplicationService">Git认证应用服务</param>
    /// <param name="logger">日志记录器</param>
    public GitCredentialsController(
        IGitAuthService gitAuthService,
        GitAuthApplicationService gitAuthApplicationService,
        ILogger<GitCredentialsController> logger)
    {
        _gitAuthService = gitAuthService ?? throw new ArgumentNullException(nameof(gitAuthService));
        _gitAuthApplicationService = gitAuthApplicationService ?? throw new ArgumentNullException(nameof(gitAuthApplicationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 获取用户的Git凭据列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>凭据列表</returns>
    [HttpGet("credentials")]
    [Authorize(Policy = "GIT_VIEW")]
    public async Task<ActionResult<IEnumerable<GitCredentialDto>>> GetCredentialsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = GetCurrentUserId();
            var credentials = await _gitAuthService.GetUserCredentialsAsync(userId, cancellationToken);

            var credentialDtos = credentials.Select(c => new GitCredentialDto
            {
                Id = c.Id.ToString(),
                RepositoryUrl = c.RepositoryUrl,
                AuthType = c.AuthType,
                Description = c.Description,
                ExpiresAt = c.ExpiresAt?.ToString("O"),
                IsActive = c.IsActive,
                LastUsedAt = c.LastUsedAt?.ToString("O"),
                CreatedAt = c.CreatedAt.ToString("O"),
                UsageCount = c.UsageCount,
                Scope = c.Scope,
                IsExpiringSoon = c.ExpiresAt.HasValue && c.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7),
                RemainingDays = c.ExpiresAt.HasValue ? (int)(c.ExpiresAt.Value - DateTime.UtcNow).TotalDays : null
            });

            return Ok(credentialDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户凭据列表时发生异常");
            return StatusCode(500, new { Error = "获取凭据列表失败" });
        }
    }

    /// <summary>
    /// 创建新的Git凭据
    /// </summary>
    /// <param name="request">创建凭据请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>创建的凭据</returns>
    [HttpPost("credentials")]
    [Authorize(Policy = "GIT_CREATE")]
    public async Task<ActionResult<GitCredentialDto>> CreateCredentialAsync(
        [FromBody] CreateGitCredentialRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var expiresAt = string.IsNullOrEmpty(request.ExpiresAt) ? (DateTime?)null : DateTime.Parse(request.ExpiresAt);

            var credential = await _gitAuthService.CreateCredentialAsync(
                userId,
                request.AuthType,
                request.CredentialData,
                request.Description,
                request.RepositoryUrl,
                expiresAt,
                request.Scope,
                cancellationToken);

            var credentialDto = new GitCredentialDto
            {
                Id = credential.Id.ToString(),
                RepositoryUrl = credential.RepositoryUrl,
                AuthType = credential.AuthType,
                Description = credential.Description,
                ExpiresAt = credential.ExpiresAt?.ToString("O"),
                IsActive = credential.IsActive,
                LastUsedAt = credential.LastUsedAt?.ToString("O"),
                CreatedAt = credential.CreatedAt.ToString("O"),
                UsageCount = credential.UsageCount,
                Scope = credential.Scope,
                IsExpiringSoon = credential.ExpiresAt.HasValue && credential.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7),
                RemainingDays = credential.ExpiresAt.HasValue ? (int)(credential.ExpiresAt.Value - DateTime.UtcNow).TotalDays : null
            };

            return Ok(credentialDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建Git凭据时发生异常");
            return StatusCode(500, new { Error = "创建凭据失败" });
        }
    }

    /// <summary>
    /// 更新Git凭据
    /// </summary>
    /// <param name="id">凭据ID</param>
    /// <param name="request">更新凭据请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新后的凭据</returns>
    [HttpPut("credentials/{id:guid}")]
    [Authorize(Policy = "GIT_EDIT")]
    public async Task<ActionResult<GitCredentialDto>> UpdateCredentialAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateGitCredentialRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 解析过期时间
            DateTime? expiresAt = null;
            if (!string.IsNullOrEmpty(request.ExpiresAt))
            {
                expiresAt = DateTime.Parse(request.ExpiresAt);
            }

            // 调用服务更新凭据
            var success = await _gitAuthService.UpdateCredentialAsync(
                id,
                request.CredentialData,
                request.Description,
                expiresAt,
                request.Scope,
                cancellationToken);

            if (!success)
                return NotFound(new { Error = "凭据不存在或更新失败" });

            // 获取更新后的凭据
            var credential = await _gitAuthService.GetCredentialByIdAsync(id, cancellationToken);
            if (credential == null)
                return NotFound(new { Error = "凭据不存在" });

            var credentialDto = new GitCredentialDto
            {
                Id = credential.Id.ToString(),
                RepositoryUrl = credential.RepositoryUrl,
                AuthType = credential.AuthType,
                Description = credential.Description,
                ExpiresAt = credential.ExpiresAt?.ToString("O"),
                IsActive = credential.IsActive,
                LastUsedAt = credential.LastUsedAt?.ToString("O"),
                CreatedAt = credential.CreatedAt.ToString("O"),
                UsageCount = credential.UsageCount,
                Scope = credential.Scope,
                IsExpiringSoon = credential.ExpiresAt.HasValue && credential.ExpiresAt.Value <= DateTime.UtcNow.AddDays(7),
                RemainingDays = credential.ExpiresAt.HasValue ? (int)(credential.ExpiresAt.Value - DateTime.UtcNow).TotalDays : null
            };

            return Ok(credentialDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新Git凭据时发生异常");
            return StatusCode(500, new { Error = "更新凭据失败" });
        }
    }

    /// <summary>
    /// 删除Git凭据
    /// </summary>
    /// <param name="id">凭据ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>删除结果</returns>
    [HttpDelete("credentials/{id:guid}")]
    [Authorize(Policy = "GIT_DELETE")]
    public async Task<ActionResult> DeleteCredentialAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _gitAuthService.DeleteCredentialAsync(id, cancellationToken);
            if (!success)
                return NotFound(new { Error = "凭据不存在" });

            return Ok(new { Message = "凭据删除成功" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除Git凭据时发生异常");
            return StatusCode(500, new { Error = "删除凭据失败" });
        }
    }

    /// <summary>
    /// 测试Git凭据
    /// </summary>
    /// <param name="id">凭据ID</param>
    /// <param name="request">测试请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>测试结果</returns>
    [HttpPost("credentials/{id:guid}/test")]
    [Authorize(Policy = "GIT_TEST")]
    public async Task<ActionResult<GitAuthResultDto>> TestCredentialAsync(
        [FromRoute] Guid id,
        [FromBody] TestCredentialRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _gitAuthApplicationService.ValidateCredentialAsync(
                id, request.RepositoryUrl, cancellationToken);

            var response = new GitAuthResultDto
            {
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage,
                UserIdentifier = result.AuthContext?.UserIdentifier,
                AuthType = result.AuthContext?.AuthType,
                Scope = result.AuthContext?.Scope,
                ExpiresAt = result.ExpiresAt,
                RequiresRefresh = result.RequiresRefresh
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "测试Git凭据时发生异常");
            return StatusCode(500, new { Error = "测试凭据失败" });
        }
    }

    /// <summary>
    /// Git操作认证
    /// </summary>
    /// <param name="request">认证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证结果</returns>
    [HttpPost("authenticate")]
    public async Task<ActionResult<GitAuthResultDto>> AuthenticateAsync(
        [FromBody] GitAuthRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var result = await _gitAuthApplicationService.AuthenticateAsync(
                userId,
                request.RepositoryUrl,
                request.Operation,
                request.PreferredAuthType,
                cancellationToken);

            var response = new GitAuthResultDto
            {
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage,
                UserIdentifier = result.AuthContext?.UserIdentifier,
                AuthType = result.AuthContext?.AuthType,
                Scope = result.AuthContext?.Scope,
                ExpiresAt = result.ExpiresAt,
                RequiresRefresh = result.RequiresRefresh
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Git认证时发生异常");
            return StatusCode(500, new { Error = "认证服务异常" });
        }
    }

    /// <summary>
    /// 测试仓库访问权限
    /// </summary>
    /// <param name="request">权限测试请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>权限测试结果</returns>
    [HttpPost("test-access")]
    public async Task<ActionResult<GitPermissionResultDto>> TestRepositoryAccessAsync(
        [FromBody] GitPermissionTestRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var result = await _gitAuthApplicationService.TestRepositoryAccessAsync(
                userId,
                request.RepositoryUrl,
                request.RequiredPermissions,
                request.AuthType,
                cancellationToken);

            var response = new GitPermissionResultDto
            {
                HasPermission = result.HasPermission,
                ActualPermissions = result.ActualPermissions,
                ErrorMessage = result.ErrorMessage
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "测试仓库访问权限时发生异常");
            return StatusCode(500, new { Error = "权限测试服务异常" });
        }
    }

    /// <summary>
    /// 验证凭据
    /// </summary>
    /// <param name="credentialId">凭据ID</param>
    /// <param name="repositoryUrl">仓库URL（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    [HttpPost("validate/{credentialId:guid}")]
    public async Task<ActionResult<GitAuthResultDto>> ValidateCredentialAsync(
        [FromRoute] Guid credentialId,
        [FromQuery] string? repositoryUrl = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _gitAuthApplicationService.ValidateCredentialAsync(
                credentialId, repositoryUrl, cancellationToken);

            var response = new GitAuthResultDto
            {
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage,
                UserIdentifier = result.AuthContext?.UserIdentifier,
                AuthType = result.AuthContext?.AuthType,
                Scope = result.AuthContext?.Scope,
                ExpiresAt = result.ExpiresAt,
                RequiresRefresh = result.RequiresRefresh
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证凭据时发生异常");
            return StatusCode(500, new { Error = "凭据验证服务异常" });
        }
    }

    /// <summary>
    /// 刷新凭据令牌
    /// </summary>
    /// <param name="credentialId">凭据ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>刷新结果</returns>
    [HttpPost("refresh/{credentialId:guid}")]
    public async Task<ActionResult<bool>> RefreshCredentialTokenAsync(
        [FromRoute] Guid credentialId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _gitAuthApplicationService.RefreshCredentialTokenAsync(credentialId, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新凭据令牌时发生异常");
            return StatusCode(500, new { Error = "令牌刷新服务异常" });
        }
    }

    /// <summary>
    /// 获取凭据统计信息
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计信息</returns>
    [HttpGet("statistics")]
    public async Task<ActionResult<GitCredentialStatisticsDto>> GetCredentialStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = GetCurrentUserId();
            var statistics = await _gitAuthApplicationService.GetCredentialStatisticsAsync(userId, cancellationToken);

            var response = new GitCredentialStatisticsDto
            {
                TotalCount = statistics.TotalCount,
                ActiveCount = statistics.ActiveCount,
                ExpiredCount = statistics.ExpiredCount,
                ExpiringSoonCount = statistics.ExpiringSoonCount,
                LastUsedAt = statistics.LastUsedAt,
                TotalUsageCount = statistics.TotalUsageCount,
                MostUsedAuthType = statistics.MostUsedAuthType
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取凭据统计信息时发生异常");
            return StatusCode(500, new { Error = "统计信息服务异常" });
        }
    }

    /// <summary>
    /// 清理过期凭据（管理员功能）
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>清理结果</returns>
    [HttpPost("cleanup-expired")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> CleanupExpiredCredentialsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cleanedCount = await _gitAuthApplicationService.CleanupExpiredCredentialsAsync(cancellationToken);
            return Ok(cleanedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "清理过期凭据时发生异常");
            return StatusCode(500, new { Error = "清理服务异常" });
        }
    }

    /// <summary>
    /// 获取当前用户ID
    /// </summary>
    /// <returns>用户ID</returns>
    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("user_id");
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }

        throw new UnauthorizedAccessException("无法获取用户身份信息");
    }
}

