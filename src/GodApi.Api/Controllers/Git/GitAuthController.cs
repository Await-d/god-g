using System;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Infrastructure.Services.Git;
using GodApi.Domain.Services.Git;
using GodApi.Api.Models.Requests.Git;
using GodApi.Api.Models.Responses.Git;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace GodApi.Api.Controllers.Git;

/// <summary>
/// Git认证控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GitAuthController : ControllerBase
{
    private readonly GitAuthApplicationService _gitAuthService;
    private readonly ILogger<GitAuthController> _logger;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="gitAuthService">Git认证应用服务</param>
    /// <param name="logger">日志记录器</param>
    public GitAuthController(
        GitAuthApplicationService gitAuthService,
        ILogger<GitAuthController> logger)
    {
        _gitAuthService = gitAuthService ?? throw new ArgumentNullException(nameof(gitAuthService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Git操作认证
    /// </summary>
    /// <param name="request">认证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>认证结果</returns>
    [HttpPost("authenticate")]
    public async Task<ActionResult<GitAuthResultResponseVo>> AuthenticateAsync(
        [FromBody] GitAuthRequestVo request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var result = await _gitAuthService.AuthenticateAsync(
                userId,
                request.RepositoryUrl,
                request.Operation,
                request.PreferredAuthType,
                cancellationToken);

            var response = new GitAuthResultResponseVo
            {
                IsSuccess = result.IsSuccess,
                ErrorMessage = result.ErrorMessage,
                UserIdentifier = result.AuthContext?.UserIdentifier,
                AuthType = result.AuthContext?.AuthType,
                Scope = result.AuthContext?.Scope,
                ExpiresAt = result.ExpiresAt,
                RequiresRefresh = result.RequiresRefresh
            };

            if (result.IsSuccess)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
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
    public async Task<ActionResult<GitPermissionResultResponseVo>> TestRepositoryAccessAsync(
        [FromBody] GitPermissionTestRequestVo request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            var result = await _gitAuthService.TestRepositoryAccessAsync(
                userId,
                request.RepositoryUrl,
                request.RequiredPermissions,
                request.AuthType,
                cancellationToken);

            var response = new GitPermissionResultResponseVo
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
    public async Task<ActionResult<GitAuthResultResponseVo>> ValidateCredentialAsync(
        [FromRoute] Guid credentialId,
        [FromQuery] string? repositoryUrl = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _gitAuthService.ValidateCredentialAsync(
                credentialId, repositoryUrl, cancellationToken);

            var response = new GitAuthResultResponseVo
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
            var result = await _gitAuthService.RefreshCredentialTokenAsync(credentialId, cancellationToken);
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
    public async Task<ActionResult<GitCredentialStatisticsResponseVo>> GetCredentialStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = GetCurrentUserId();
            var statistics = await _gitAuthService.GetCredentialStatisticsAsync(userId, cancellationToken);

            var response = new GitCredentialStatisticsResponseVo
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
    /// 清理过期凭据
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
            var cleanedCount = await _gitAuthService.CleanupExpiredCredentialsAsync(cancellationToken);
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

