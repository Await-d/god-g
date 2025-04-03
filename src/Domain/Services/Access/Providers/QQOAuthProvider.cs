using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace GodApi.Domain.Services.Access
{
    /// <summary>
    /// QQ OAuth提供商
    /// </summary>
    public class QQOAuthProvider : IOAuthProvider
    {
        private readonly OAuthProviderSettings _settings;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings">配置</param>
        public QQOAuthProvider(OAuthProviderSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            if (!_settings.Enabled)
            {
                throw new InvalidOperationException("QQ OAuth未启用");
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
            var url = $"{_settings.TokenEndpoint}?client_id={_settings.ClientId}&client_secret={_settings.ClientSecret}&code={code}&grant_type=authorization_code&redirect_uri=http://localhost";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            // QQ返回的是类似于 "access_token=xxx&expires_in=7776000&refresh_token=xxx" 的格式
            var accessToken = ExtractParameter(responseContent, "access_token");
            var refreshToken = ExtractParameter(responseContent, "refresh_token");
            var expiresIn = ExtractParameter(responseContent, "expires_in");

            if (string.IsNullOrEmpty(accessToken))
            {
                throw new InvalidOperationException("QQ获取访问令牌失败");
            }

            return new OAuthTokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                TokenType = "Bearer",
                ExpiresIn = int.TryParse(expiresIn, out var expiresInInt) ? expiresInInt : 7776000,
                Scope = _settings.Scope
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
            var openId = await GetOpenIdAsync(accessToken, cancellationToken);
            if (string.IsNullOrEmpty(openId))
            {
                throw new InvalidOperationException("QQ获取OpenID失败");
            }

            // 获取用户信息
            var userInfoUrl = $"{_settings.UserInfoEndpoint}?access_token={accessToken}&oauth_consumer_key={_settings.ClientId}&openid={openId}";

            var response = await _httpClient.GetAsync(userInfoUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var userData = JsonSerializer.Deserialize<JsonElement>(responseContent);

            // 检查是否有错误
            if (userData.TryGetProperty("ret", out var ret) && ret.GetInt32() != 0)
            {
                var msg = userData.GetProperty("msg").GetString();
                throw new InvalidOperationException($"QQ获取用户信息失败: {msg}");
            }

            return new OAuthUserInfo
            {
                ProviderId = openId,
                Name = GetJsonProperty(userData, "nickname"),
                Email = string.Empty, // QQ不提供邮箱
                AvatarUrl = GetJsonProperty(userData, "figureurl_qq_2") ?? GetJsonProperty(userData, "figureurl_qq_1"),
                RawData = responseContent
            };
        }

        /// <summary>
        /// 获取OpenID
        /// </summary>
        /// <param name="accessToken">访问令牌</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>OpenID</returns>
        private async Task<string> GetOpenIdAsync(string accessToken, CancellationToken cancellationToken)
        {
            var url = $"https://graph.qq.com/oauth2.0/me?access_token={accessToken}";

            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            // 响应格式为 "callback( {\"client_id\":\"xx\",\"openid\":\"xx\"} );"
            var match = Regex.Match(responseContent, @"callback\(\s*({.*})\s*\)");
            if (match.Success && match.Groups.Count > 1)
            {
                var json = match.Groups[1].Value;
                var data = JsonSerializer.Deserialize<JsonElement>(json);

                if (data.TryGetProperty("openid", out var openId))
                {
                    return openId.GetString();
                }
            }

            return null;
        }

        /// <summary>
        /// 从字符串中提取参数值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <param name="paramName">参数名</param>
        /// <returns>参数值</returns>
        private string ExtractParameter(string input, string paramName)
        {
            var match = Regex.Match(input, $"{paramName}=([^&]+)");
            return match.Success && match.Groups.Count > 1 ? match.Groups[1].Value : null;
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
    }
}