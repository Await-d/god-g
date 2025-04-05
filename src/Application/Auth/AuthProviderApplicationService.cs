using GodApi.Application.Auth.Dtos;
using GodApi.Application.Auth.DTOs;
using GodApi.Domain.Models.Auth;
using GodApi.Domain.Repositories;
using GodApi.Domain.Repositories.Auth;

namespace GodApi.Application.Auth
{
    /// <summary>
    /// 第三方认证提供商应用服务实现
    /// </summary>
    public class AuthProviderApplicationService : IAuthProviderApplicationService
    {
        private readonly IAuthProviderRepository _authProviderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthProviderApplicationService(
            IAuthProviderRepository authProviderRepository,
            IUnitOfWork unitOfWork)
        {
            _authProviderRepository = authProviderRepository;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 获取所有认证提供程序
        /// </summary>
        /// <returns>认证提供程序列表DTO</returns>
        public async Task<AuthProviderListDto> GetAuthProvidersAsync()
        {
            var providers = await _authProviderRepository.GetAllAsync();
            return new AuthProviderListDto
            {
                Items = providers.Select(MapToDto).ToList()
            };
        }

        /// <summary>
        /// 获取所有启用的认证提供程序
        /// </summary>
        /// <returns>启用的认证提供程序列表DTO</returns>
        public async Task<AuthProviderListDto> GetEnabledAuthProvidersAsync()
        {
            var providers = await _authProviderRepository.GetEnabledAsync();
            return new AuthProviderListDto
            {
                Items = providers.Select(MapToDto).ToList()
            };
        }

        /// <summary>
        /// 获取认证提供程序详情
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>认证提供程序详情DTO</returns>
        public async Task<AuthProviderDto> GetAuthProviderAsync(string type)
        {
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            return provider != null ? MapToDto(provider) : null;
        }

        /// <summary>
        /// 创建认证提供程序
        /// </summary>
        /// <param name="dto">创建认证提供程序请求</param>
        /// <returns>创建的认证提供程序</returns>
        public async Task<AuthProviderDto> CreateAuthProviderAsync(CreateAuthProviderDto dto)
        {
            // 检查类型是否存在
            if (await _authProviderRepository.ExistsByTypeAsync(dto.Type))
            {
                throw new ArgumentException($"类型为 {dto.Type} 的认证提供程序已存在");
            }

            // 创建实体
            var provider = new AuthProvider(
                dto.Type,
                dto.Name,
                dto.Enabled,
                dto.ClientId,
                dto.ClientSecret,
                dto.RedirectUri,
                dto.Scope,
                dto.IconUrl,
                dto.Color,
                dto.Order,
                dto.AutoRegister,
                dto.DefaultRole,
                dto.Config);

            // 添加到仓储
            await _authProviderRepository.AddAsync(provider);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(provider);
        }

        /// <summary>
        /// 更新认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <param name="dto">更新认证提供程序请求</param>
        /// <returns>更新的认证提供程序</returns>
        public async Task<AuthProviderDto> UpdateAuthProviderAsync(string type, UpdateAuthProviderDto dto)
        {
            // 获取实体
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            if (provider == null)
            {
                return null;
            }

            // 更新实体
            provider.Update(
                dto.Name,
                dto.Enabled,
                dto.ClientId,
                dto.ClientSecret,
                dto.RedirectUri,
                dto.Scope,
                dto.IconUrl,
                dto.Color,
                dto.Order,
                dto.AutoRegister,
                dto.DefaultRole,
                dto.Config);

            // 更新仓储
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(provider);
        }

        /// <summary>
        /// 启用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否启用成功</returns>
        public async Task<bool> EnableAuthProviderAsync(string type)
        {
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            if (provider == null)
            {
                return false;
            }

            provider.Enable();
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 禁用认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否禁用成功</returns>
        public async Task<bool> DisableAuthProviderAsync(string type)
        {
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            if (provider == null)
            {
                return false;
            }

            provider.Disable();
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 删除认证提供程序
        /// </summary>
        /// <param name="type">提供程序类型</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> DeleteAuthProviderAsync(string type)
        {
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            if (provider == null)
            {
                return false;
            }

            _authProviderRepository.Remove(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 获取所有认证提供商
        /// </summary>
        /// <returns>认证提供商DTO列表</returns>
        public async Task<List<AuthProviderDto>> GetAllAsync()
        {
            var providers = await _authProviderRepository.GetAllAsync();
            return providers.Select(MapToDto).ToList();
        }

        /// <summary>
        /// 获取所有启用的认证提供商
        /// </summary>
        /// <returns>启用的认证提供商DTO列表</returns>
        public async Task<List<AuthProviderDto>> GetEnabledAsync()
        {
            var providers = await _authProviderRepository.GetEnabledAsync();
            return providers.Select(MapToDto).ToList();
        }

        /// <summary>
        /// 通过ID获取认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>认证提供商DTO</returns>
        public async Task<AuthProviderDto> GetByIdAsync(Guid id)
        {
            var provider = await _authProviderRepository.GetByIdAsync(id);
            return provider != null ? MapToDto(provider) : null;
        }

        /// <summary>
        /// 通过类型获取认证提供商
        /// </summary>
        /// <param name="type">认证类型</param>
        /// <returns>认证提供商DTO</returns>
        public async Task<AuthProviderDto> GetByTypeAsync(string type)
        {
            var provider = await _authProviderRepository.GetByTypeAsync(type);
            return provider != null ? MapToDto(provider) : null;
        }

        /// <summary>
        /// 创建认证提供商
        /// </summary>
        /// <returns>创建的认证提供商ID</returns>
        public async Task<Guid> CreateAsync(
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
            Dictionary<string, object> config = null)
        {
            // 检查类型是否存在
            if (await _authProviderRepository.ExistsByTypeAsync(type))
            {
                throw new InvalidOperationException($"类型为 {type} 的认证提供商已存在");
            }

            // 创建实体
            var provider = new AuthProvider(
                type,
                name,
                enabled,
                clientId,
                clientSecret,
                redirectUri,
                scope,
                iconUrl,
                color,
                order,
                autoRegister,
                defaultRole,
                config);

            // 添加到仓储
            await _authProviderRepository.AddAsync(provider);
            await _unitOfWork.SaveChangesAsync();

            return provider.Id;
        }

        /// <summary>
        /// 更新认证提供商
        /// </summary>
        /// <returns>是否更新成功</returns>
        public async Task<bool> UpdateAsync(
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
            Dictionary<string, object> config = null)
        {
            // 获取实体
            var provider = await _authProviderRepository.GetByIdAsync(id);
            if (provider == null)
            {
                return false;
            }

            // 更新实体
            provider.Update(
                name,
                enabled,
                clientId,
                clientSecret,
                redirectUri,
                scope,
                iconUrl,
                color,
                order,
                autoRegister,
                defaultRole,
                config);

            // 更新仓储
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 启用认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否启用成功</returns>
        public async Task<bool> EnableAsync(Guid id)
        {
            var provider = await _authProviderRepository.GetByIdAsync(id);
            if (provider == null)
            {
                return false;
            }

            provider.Enable();
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 禁用认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否禁用成功</returns>
        public async Task<bool> DisableAsync(Guid id)
        {
            var provider = await _authProviderRepository.GetByIdAsync(id);
            if (provider == null)
            {
                return false;
            }

            provider.Disable();
            _authProviderRepository.Update(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 删除认证提供商
        /// </summary>
        /// <param name="id">提供商ID</param>
        /// <returns>是否删除成功</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var provider = await _authProviderRepository.GetByIdAsync(id);
            if (provider == null)
            {
                return false;
            }

            _authProviderRepository.Remove(provider);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 映射实体到DTO
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns>DTO对象</returns>
        private AuthProviderDto MapToDto(AuthProvider entity)
        {
            return new AuthProviderDto
            {
                Id = entity.Id.ToString(),
                Type = entity.Type,
                Name = entity.Name,
                Enabled = entity.Enabled,
                ClientId = entity.ClientId,
                ClientSecret = entity.ClientSecret,
                RedirectUri = entity.RedirectUri,
                Scope = entity.Scope,
                IconUrl = entity.IconUrl,
                Color = entity.Color,
                Order = entity.Order,
                AutoRegister = entity.AutoRegister,
                DefaultRole = entity.DefaultRole,
                Config = entity.Config,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}