using GodApi.Api.Models.Responses;
using GodApi.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using GodApi.Application.Responses;

namespace GodApi.Api.Controllers
{
    /// <summary>
    /// 文件上传控制器
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IAuthApplicationService _authApplicationService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authApplicationService">用户应用服务</param>
        public UploadController(IAuthApplicationService authApplicationService)
        {
            _authApplicationService = authApplicationService;
        }

        /// <summary>
        /// 上传用户头像
        /// </summary>
        /// <param name="file">头像文件</param>
        /// <returns>上传结果</returns>
        [HttpPost("avatar")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResult<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResult.CreateFail("请选择要上传的文件"));
            }

            // 检查文件类型
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
            if (!Array.Exists(allowedExtensions, ext => ext == extension))
            {
                return BadRequest(ApiResult.CreateFail("仅支持jpg、jpeg、png、gif格式"));
            }

            // 检查文件大小 (2MB限制)
            if (file.Length > 2 * 1024 * 1024)
            {
                return BadRequest(ApiResult.CreateFail("文件大小不能超过2MB"));
            }

            try
            {
                // 生成文件名
                var fileName = $"{Guid.NewGuid()}{extension}";

                // 文件保存路径 (相对路径, 实际路径由配置决定)
                var relativePath = Path.Combine("uploads", "avatars", fileName);
                var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

                // 确保目录存在
                Directory.CreateDirectory(Path.GetDirectoryName(absolutePath));

                // 保存文件
                using (var stream = new FileStream(absolutePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 获取请求的基础URL
                var baseUrl = $"{Request.Scheme}://{Request.Host}";

                // 构建完整的文件访问URL
                var avatarUrl = $"{baseUrl}/uploads/avatars/{fileName}";

                // 更新用户头像
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                try
                {
                    await _authApplicationService.UpdateUserProfileAsync(
                        userId,
                        null,
                        null,
                        avatarUrl);

                    return Ok(ApiResult<string>.CreateSuccess(avatarUrl));
                }
                catch (Exception ex)
                {
                    return BadRequest(ApiResult.CreateFail($"头像上传失败: {ex.Message}"));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResult.CreateFail($"头像上传失败: {ex.Message}"));
            }
        }
    }
}