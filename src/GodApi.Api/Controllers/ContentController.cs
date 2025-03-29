using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Api.Models.Requests.Content;
using GodApi.Api.Models.Responses;
using GodApi.Application.Content;
using GodApi.Application.Content.Commands.CreateContent;
using GodApi.Application.Content.Commands.UpdateContent;
using GodApi.Application.Content.Queries.GetContent;
using GodApi.Application.Content.Queries.GetContent.Models;
using GodApi.Application.Content.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading;
using System.Linq;

namespace GodApi.Api.Controllers;

/// <summary>
/// 内容管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ContentController : ControllerBase
{
    private readonly IContentApplicationService _contentService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="contentService">内容应用服务</param>
    public ContentController(IContentApplicationService contentService)
    {
        _contentService = contentService;
    }

    /// <summary>
    /// 获取内容列表
    /// </summary>
    /// <param name="authorId">作者ID</param>
    /// <param name="tags">标签列表</param>
    /// <param name="publishedOnly">是否只获取已发布内容</param>
    /// <param name="pageIndex">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <returns>内容列表</returns>
    [HttpGet]
    public async Task<ApiResult<List<ContentDto>>> GetContentList(
        [FromQuery] Guid? authorId = null,
        [FromQuery] List<string> tags = null,
        [FromQuery] bool publishedOnly = false,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 10)
    {
        var result = await _contentService.GetContentListAsync(authorId, tags, publishedOnly, pageIndex, pageSize);
        return ApiResult<List<ContentDto>>.CreateSuccess(result);
    }

    /// <summary>
    /// 获取内容详情
    /// </summary>
    /// <param name="id">内容ID</param>
    /// <returns>内容详情</returns>
    [HttpGet("{id}")]
    public async Task<ApiResult<ContentDto>> GetContent(Guid id)
    {
        var result = await _contentService.GetContentAsync(id);
        return ApiResult<ContentDto>.CreateSuccess(result);
    }

    /// <summary>
    /// 创建内容
    /// </summary>
    /// <param name="request">创建内容请求</param>
    /// <returns>创建结果</returns>
    [HttpPost]
    public async Task<ApiResult<Guid>> CreateContent([FromBody] CreateContentRequestVo request)
    {
        var result = await _contentService.CreateContentAsync(
            request.Title,
            request.Content,
            request.AuthorId,
            request.Tags);

        return ApiResult<Guid>.CreateSuccess(result, "内容创建成功");
    }

    /// <summary>
    /// 更新内容
    /// </summary>
    /// <param name="id">内容ID</param>
    /// <param name="request">更新内容请求</param>
    /// <returns>更新结果</returns>
    [HttpPut("{id}")]
    public async Task<ApiResult> UpdateContent(Guid id, [FromBody] UpdateContentRequestVo request)
    {
        await _contentService.UpdateContentAsync(
            id,
            request.Title,
            request.Content,
            request.Tags);

        return ApiResult.CreateSuccess("内容更新成功");
    }

    /// <summary>
    /// 发布内容
    /// </summary>
    /// <param name="id">内容ID</param>
    /// <param name="publishDate">发布日期（可选）</param>
    /// <returns>发布结果</returns>
    [HttpPost("{id}/publish")]
    public async Task<ApiResult> PublishContent(Guid id, [FromQuery] DateTime? publishDate = null)
    {
        await _contentService.PublishContentAsync(id, publishDate);
        return ApiResult.CreateSuccess("内容发布成功");
    }

    /// <summary>
    /// 撤回内容
    /// </summary>
    /// <param name="id">内容ID</param>
    /// <param name="request">撤回请求</param>
    /// <returns>撤回结果</returns>
    [HttpPost("{id}/withdraw")]
    public async Task<ApiResult> WithdrawContent(Guid id, [FromBody] WithdrawContentRequestVo request)
    {
        await _contentService.WithdrawContentAsync(id, request.Reason);
        return ApiResult.CreateSuccess("内容已撤回");
    }

    /// <summary>
    /// 随机获取一个内容
    /// </summary>
    /// <param name="request">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容</returns>
    [HttpPost("random")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContentDto>> GetRandomContentAsync(
        [FromBody] RandomContentRequestVo request,
        CancellationToken cancellationToken)
    {
        var filter = request.Filter?.ToDto();
        var content = await _contentService.GetRandomContentAsync(
            filter, request.ExcludedIds, cancellationToken);

        if (content == null)
        {
            return NotFound("没有找到符合条件的内容");
        }

        return Ok(content);
    }

    /// <summary>
    /// 加权随机获取一个内容
    /// </summary>
    /// <param name="request">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容</returns>
    [HttpPost("random/weighted")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContentDto>> GetWeightedRandomContentAsync(
        [FromBody] WeightedRandomContentRequestVo request,
        CancellationToken cancellationToken)
    {
        var filter = request.Filter?.ToDto();
        var content = await _contentService.GetWeightedRandomContentAsync(
            request.WeightStrategy, filter, request.ExcludedIds, cancellationToken);

        if (content == null)
        {
            return NotFound("没有找到符合条件的内容");
        }

        return Ok(content);
    }

    /// <summary>
    /// 随机获取多个内容
    /// </summary>
    /// <param name="request">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    [HttpPost("random/multiple")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ContentDto>>> GetRandomContentsAsync(
        [FromBody] MultipleRandomContentRequestVo request,
        CancellationToken cancellationToken)
    {
        var filter = request.Filter?.ToDto();
        var contents = await _contentService.GetRandomContentsAsync(
            request.Count, filter, request.ExcludedIds, request.EnsureDistinct, cancellationToken);

        return Ok(contents);
    }

    /// <summary>
    /// 加权随机获取多个内容
    /// </summary>
    /// <param name="request">请求参数</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>随机内容列表</returns>
    [HttpPost("random/multiple/weighted")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ContentDto>>> GetWeightedRandomContentsAsync(
        [FromBody] MultipleWeightedRandomContentRequestVo request,
        CancellationToken cancellationToken)
    {
        var filter = request.Filter?.ToDto();
        var contents = await _contentService.GetWeightedRandomContentsAsync(
            request.Count, request.WeightStrategy, filter, request.ExcludedIds, request.EnsureDistinct, cancellationToken);

        return Ok(contents);
    }
}

/// <summary>
/// 删除内容请求
/// </summary>
public class DeleteContentRequest
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; set; }
}

/// <summary>
/// 发布内容请求
/// </summary>
public class PublishContentRequest
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; set; }
}

/// <summary>
/// 取消发布内容请求
/// </summary>
public class UnpublishContentRequest
{
    /// <summary>
    /// 内容ID
    /// </summary>
    public Guid ContentId { get; set; }
}
