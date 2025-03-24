using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests.Content;

/// <summary>
/// 撤回内容请求VO
/// </summary>
public class WithdrawContentRequestVo
{
    /// <summary>
    /// 撤回原因
    /// </summary>
    [Required(ErrorMessage = "撤回原因不能为空")]
    [StringLength(200, ErrorMessage = "撤回原因长度不能超过200个字符")]
    public string Reason { get; set; } = string.Empty;
} 