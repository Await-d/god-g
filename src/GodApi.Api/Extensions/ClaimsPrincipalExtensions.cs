using System;
using System.Linq;
using System.Security.Claims;

namespace GodApi.Api.Extensions
{
    /// <summary>
    /// ClaimsPrincipal扩展方法
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>
        /// 获取当前用户ID
        /// </summary>
        /// <param name="principal">ClaimsPrincipal对象</param>
        /// <returns>用户ID</returns>
        public static Guid GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null)
            {
                return Guid.Empty;
            }

            var claim = principal.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || string.IsNullOrEmpty(claim.Value))
            {
                return Guid.Empty;
            }

            if (Guid.TryParse(claim.Value, out Guid userId))
            {
                return userId;
            }

            return Guid.Empty;
        }
    }
}