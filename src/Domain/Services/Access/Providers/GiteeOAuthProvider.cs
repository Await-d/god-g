using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// Gitee OAuth提供商
    /// </summary>
    public class GiteeOAuthProvider : IOAuthProvider
    {
        private readonly OAuthProviderSettings _settings;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings">配置</param>
        public GiteeOAuthProvider(OAuthProviderSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            if (!_settings.Enabled)
            {
                throw new InvalidOperationException("Gitee OAuth未启用");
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

            query["client_id"] = _settings.ClientId;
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
            var requestData = new Dictionary<string, string>
            {
                ["client_id"] = _settings.ClientId,
                ["client_secret"] = _settings.ClientSecret,
                ["code"] = code,
                ["grant_type"] = "authorization_code",
                ["redirect_uri"] = "postmessage" // 默认值，实际使用中应传入正确的回调URL
            };

            var content = new FormUrlEncodedContent(requestData);

            // Gitee要求接受application/json
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await _httpClient.PostAsync(_settings.TokenEndpoint, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenData = JsonSerializer.Deserialize<JsonElement>(responseContent);

            // 检查是否有错误
            if (tokenData.TryGetProperty("error", out _))
            {
                var errorDescription = GetJsonProperty(tokenData, "error_description");
                throw new InvalidOperationException($"Gitee获取访问令牌失败: {errorDescription}");
            }

            return new OAuthTokenResponse
            {
                AccessToken = GetJsonProperty(tokenData, "access_token"),
                RefreshToken = GetJsonProperty(tokenData, "refresh_token"),
                TokenType = GetJsonProperty(tokenData, "token_type", "bearer"),
                ExpiresIn = GetJsonPropertyInt(tokenData, "expires_in", 86400), // Gitee默认为24小时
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
            var userInfoUrl = $"{_settings.UserInfoEndpoint}?access_token={accessToken}";

            var response = await _httpClient.GetAsync(userInfoUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var userData = JsonSerializer.Deserialize<JsonElement>(responseContent);

            return new OAuthUserInfo
            {
                ProviderId = GetJsonProperty(userData, "id"),
                Name = GetJsonProperty(userData, "login") ?? GetJsonProperty(userData, "name"),
                Email = GetJsonProperty(userData, "email"),
                AvatarUrl = GetJsonProperty(userData, "avatar_url"),
                RawData = responseContent
            };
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