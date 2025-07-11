namespace GodApi.Application.Auth.Dtos
{
    /// <summary>
    /// 重置密码响应数据
    /// </summary>
    public class ResetPasswordResponseDto
    {
        /// <summary>
        /// 临时密码
        /// </summary>
        public string Password { get; set; }
    }
}