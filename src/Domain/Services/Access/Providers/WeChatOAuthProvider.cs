using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// 微信OAuth提供商
    /// </summary>
    public class WeChatOAuthProvider : IOAuthProvider
    {
        private readonly OAuthProviderSettings _settings;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings">配置</param>
        public WeChatOAuthProvider(OAuthProviderSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            if (!_settings.Enabled)
            {
                throw new InvalidOperationException("微信OAuth未启用");
            }

            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 获取授权URL
        /// </summary>
        /// <param name="redirectUrl">重定向URL</param>
        /// <param name="state">状态参数</param>
        /// <returns>授权URL</returns>
        public Task<string> GetAuthorizationUrlAsync(string redirectUrl, string state = null)
        {
            var uriBuilder = new UriBuilder(_settings.AuthorizationEndpoint);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            query["appid"] = _settings.ClientId;
            query["redirect_uri"] = redirectUrl;
            query["scope"] = _settings.Scope;
            query["response_type"] = "code";

            if (!string.IsNullOrEmpty(state))
            {
                query["state"] = state;
            }

            uriBuilder.Query = query.ToString();
            return Task.FromResult(uriBuilder.ToString());
        }

        /// <summary>
        /// 获取访问令牌
        /// </summary>
        /// <param name="code">授权码</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>令牌响应</returns>
        public async Task<OAuthTokenResponse> GetAccessTokenAsync(string code, CancellationToken cancellationToken = default)
        {
            var url = $"{_settings.TokenEndpoint}?appid={_settings.ClientId}&secret={_settings.ClientSecret}&code={code}&grant_type=authorization_code";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenData = JsonSerializer.Deserialize<JsonElement>(responseContent);

            // 检查是否有错误
            if (tokenData.TryGetProperty("errcode", out var errCode) && errCode.GetInt32() != 0)
            {
                var errMsg = tokenData.GetProperty("errmsg").GetString();
                throw new InvalidOperationException($"微信获取访问令牌失败: {errMsg}");
            }

            return new OAuthTokenResponse
            {
                AccessToken = GetJsonProperty(tokenData, "access_token"),
                RefreshToken = GetJsonProperty(tokenData, "refresh_token"),
                TokenType = "Bearer",
                ExpiresIn = GetJsonPropertyInt(tokenData, "expires_in", 7200),
                Scope = GetJsonProperty(tokenData, "scope")
            };
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="accessToken">访问令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>用户信息</returns>
        public async Task<OAuthUserInfo> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken = default)
        {
            // 先获取OpenID
            var openIdUrl = $"https://api.weixin.qq.com/sns/oauth2/userinfo?access_token={accessToken}&openid={GetOpenId(accessToken)}";

            var response = await _httpClient.GetAsync(openIdUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var userData = JsonSerializer.Deserialize<JsonElement>(responseContent);

            // 检查是否有错误
            if (userData.TryGetProperty("errcode", out var errCode) && errCode.GetInt32() != 0)
            {
                var errMsg = userData.GetProperty("errmsg").GetString();
                throw new InvalidOperationException($"微信获取用户信息失败: {errMsg}");
            }

            return new OAuthUserInfo
            {
                ProviderId = GetJsonProperty(userData, "openid"),
                Name = GetJsonProperty(userData, "nickname"),
                Email = string.Empty, // 微信不提供邮箱
                AvatarUrl = GetJsonProperty(userData, "headimgurl"),
                RawData = responseContent
            };
        }

        /// <summary>
        /// 获取OpenID
        /// </summary>
        /// <param name="accessToken">访问令牌</param>
        /// <returns>OpenID</returns>
        private string GetOpenId(string accessToken)
        {
            // 从令牌解析OpenID，实际应用中可能需要额外调用接口
            return "wechat_open_id"; // 示例值，实际应该从令牌中解析或通过调用微信接口获取
        }

        /// <summary>
        /// 获取JSON属性
        /// </summary>
        /// <param name="element">JSON元素</param>
        /// <param name="propertyName">属性名</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>属性值</returns>
        private string GetJsonProperty(JsonElement element, string propertyName, string defaultValue = null)
        {
            if (element.TryGetProperty(propertyName, out var property))
            {
                return property.ValueKind == JsonValueKind.String ? property.GetString() : property.ToString();
            }

            return defaultValue;
        }

        /// <summary>
        /// 获取JSON整数属性
        /// </summary>
        /// <param name="element">JSON元素</param>
        /// <param name="propertyName">属性名</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>属性值</returns>
        private int GetJsonPropertyInt(JsonElement element, string propertyName, int defaultValue = 0)
        {
            if (element.TryGetProperty(propertyName, out var property) && property.TryGetInt32(out var value))
            {
                return value;
            }

            return defaultValue;
        }
    }
}