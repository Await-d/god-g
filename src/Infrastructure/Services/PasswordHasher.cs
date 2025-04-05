using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace GodApi.Infrastructure.Services
{
    /// <summary>
    /// 密码哈希服务实现
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// 生成密码哈希
        /// </summary>
        /// <param name="password">密码</param>
        /// <returns>密码哈希</returns>
        public string HashPassword(string password)
        {
            // 生成随机盐值
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // 派生密钥
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            // 格式：算法=PBKDF2 + 迭代次数 + 盐值 + 哈希密码
            return $"PBKDF2:10000:{Convert.ToBase64String(salt)}:{hashed}";
        }

        /// <summary>
        /// 验证密码
        /// </summary>
        /// <param name="password">密码</param>
        /// <param name="passwordHash">密码哈希</param>
        /// <returns>验证是否成功</returns>
        public bool VerifyPassword(string password, string passwordHash)
        {
            // 分解哈希字符串
            var parts = passwordHash.Split(':');
            if (parts.Length != 4 || parts[0] != "PBKDF2")
            {
                return false; // 无效的哈希格式
            }

            // 提取参数
            var iterationCount = int.Parse(parts[1]);
            var saltBytes = Convert.FromBase64String(parts[2]);
            var originalHashedBytes = Convert.FromBase64String(parts[3]);

            // 计算哈希
            var hashBytes = KeyDerivation.Pbkdf2(
                password: password,
                salt: saltBytes,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: iterationCount,
                numBytesRequested: 256 / 8);

            // 比较哈希
            return Convert.ToBase64String(hashBytes) == parts[3];
        }
    }
}