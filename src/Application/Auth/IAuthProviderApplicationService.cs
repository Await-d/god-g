using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GodApi.Application.Auth.Dtos;
using GodApi.Application.Auth.DTOs;

namespace GodApi.Application.Auth
{
    /// <summary>
    /// 第三方认证提供程序应用服务接口
    /// </summary>
    public interface IAuthProviderApplicationService
    {
        /// <summary>
        /// 获取所有认证提供程序
        /// </summary>
        /// <returns>认证提供程序列表</returns>
        Task<AuthProviderListDto> GetAuthProvidersAsync();

        /// <summary>
        /// 获取所有启用的认证提供程序
        /// </summary>
        /// <returns>启用的认证提供程序列表</returns>
        Task<AuthProviderListDto> GetEnabledAuthProvidersAsync();

        /// <summary>
        /// 获取认证提供程序详情
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>认证提供程序详情</returns>
        Task<AuthProviderDto> GetAuthProviderAsync(string type);

        /// <summary>
        /// 创建认证提供程序
        /// </summary>
        /// <param name="dto">创建认证提供程序请求</param>
        /// <returns>创建的认证提供程序</returns>
        Task<AuthProviderDto> CreateAuthProviderAsync(CreateAuthProviderDto dto);

        /// <summary>
        /// 更新认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <param name="dto">更新认证提供程序请求</param>
        /// <returns>更新的认证提供程序</returns>
        Task<AuthProviderDto> UpdateAuthProviderAsync(string type, UpdateAuthProviderDto dto);

        /// <summary>
        /// 启用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否启用成功</returns>
        Task<bool> EnableAuthProviderAsync(string type);

        /// <summary>
        /// 禁用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否禁用成功</returns>
        Task<bool> DisableAuthProviderAsync(string type);

        /// <summary>
        /// 删除认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteAuthProviderAsync(string type);

        /// <summary>
        /// 获取所有认证提供商
        /// </summary>
        /// <returns>认证提供商DTO列表</returns>
        Task<List<AuthProviderDto>> GetAllAsync();

        /// <summary>
        /// 获取所有启用的认证提供商
        /// </summary>
        /// <returns>启用的认证提供商DTO列表</returns>
        Task<List<AuthProviderDto>> GetEnabledAsync();

        /// <summary>
        /// 通过ID获取认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>认证提供商DTO</returns>
        Task<AuthProviderDto> GetByIdAsync(Guid id);

        /// <summary>
        /// 通过类型获取认证提供商
        /// </summary>
        /// <param name="type">认证类型</param>
        /// <returns>认证提供商DTO</returns>
        Task<AuthProviderDto> GetByTypeAsync(string type);

        /// <summary>
        /// 创建认证提供商
        /// </summary>
        /// <param name="type">认证类型</param>
        /// <param name="name">提供商名称</param>
        /// <param name="enabled">是否启用</param>
        /// <param name="clientId">客户端ID</param>
        /// <param name="clientSecret">客户端密钥</param>
        /// <param name="redirectUri">回调URI</param>
        /// <param name="scope">授权范围</param>
        /// <param name="iconUrl">图标URL</param>
        /// <param name="color">品牌颜色</param>
        /// <param name="order">显示顺序</param>
        /// <param name="autoRegister">是否自动注册</param>
        /// <param name="defaultRole">默认角色</param>
        /// <param name="config">额外配置项</param>
        /// <returns>创建的认证提供商ID</returns>
        Task<Guid> CreateAsync(
            string type,
            string name,
            bool enabled,
            string clientId,
            string clientSecret,
            string redirectUri,
            List<string> scope,
            string iconUrl = null,
            string color = null,
            int order = 0,
            bool autoRegister = true,
            string defaultRole = "user",
            Dictionary<string, object> config = null);

        /// <summary>
        /// 更新认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <param name="name">提供商名称</param>
        /// <param name="enabled">是否启用</param>
        /// <param name="clientId">客户端ID</param>
        /// <param name="clientSecret">客户端密钥</param>
        /// <param name="redirectUri">回调URI</param>
        /// <param name="scope">授权范围</param>
        /// <param name="iconUrl">图标URL</param>
        /// <param name="color">品牌颜色</param>
        /// <param name="order">显示顺序</param>
        /// <param name="autoRegister">是否自动注册</param>
        /// <param name="defaultRole">默认角色</param>
        /// <param name="config">额外配置项</param>
        /// <returns>是否更新成功</returns>
        Task<bool> UpdateAsync(
            Guid id,
            string name,
            bool enabled,
            string clientId,
            string clientSecret,
            string redirectUri,
            List<string> scope,
            string iconUrl = null,
            string color = null,
            int order = 0,
            bool autoRegister = true,
            string defaultRole = "user",
            Dictionary<string, object> config = null);

        /// <summary>
        /// 启用认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否启用成功</returns>
        Task<bool> EnableAsync(Guid id);

        /// <summary>
        /// 禁用认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否禁用成功</returns>
        Task<bool> DisableAsync(Guid id);

        /// <summary>
        /// 删除认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否删除成功</returns>
        Task<bool> DeleteAsync(Guid id);
    }
}