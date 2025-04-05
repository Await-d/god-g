namespace GodApi.Infrastructure.Services
{
    /// <summary>
    /// 密码哈希服务接口
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// 生成密码哈希
        /// </summary>
        /// <param name="password">密码</param>
        /// <returns>密码哈希</returns>
        string HashPassword(string password);

        /// <summary>
        /// 验证密码
        /// </summary>
        /// <param name="password">密码</param>
        /// <param name="passwordHash">密码哈希</param>
        /// <returns>验证是否成功</returns>
        bool VerifyPassword(string password, string passwordHash);
    }
}