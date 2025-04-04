import { get, post, put, del, patch, PaginatedData } from './api';

export interface ApiToken {
    id: string;
    name: string;
    token: string;
    description?: string;
    expiresAt: string;
    maxRequestsPerDay: number;
    currentRequestsToday: number;
    isActive: boolean;
    lastUsedAt?: string;
    createdAt: string;
    updatedAt?: string;
}

export interface TokenUsage {
    date: string;
    requests: number;
}

export interface TokenPermission {
    id: string;
    routeId: string;
    routePath: string;
    httpMethod: string;
    routeName?: string;
}

export interface CreateTokenData {
    name: string;
    description?: string;
    expiresAt: string;
    maxRequestsPerDay: number;
    routePermissions: string[];  // 路由ID列表
}

export interface UpdateTokenData {
    name?: string;
    description?: string;
    expiresAt?: string;
    maxRequestsPerDay?: number;
    isActive?: boolean;
}

export interface TokenQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    isActive?: boolean;
}

const accessControlService = {
    // 获取API令牌列表
    getTokens: async (params?: TokenQueryParams): Promise<PaginatedData<ApiToken> | null> => {
        return get<PaginatedData<ApiToken>>('/api/tokens', params);
    },

    // 获取单个API令牌详情
    getToken: async (id: string): Promise<ApiToken | null> => {
        return get<ApiToken>(`/api/tokens/${id}`);
    },

    // 创建新API令牌
    createToken: async (tokenData: CreateTokenData): Promise<ApiToken | null> => {
        return post<ApiToken>('/api/tokens', tokenData);
    },

    // 更新API令牌
    updateToken: async (id: string, tokenData: UpdateTokenData): Promise<ApiToken | null> => {
        return put<ApiToken>(`/api/tokens/${id}`, tokenData);
    },

    // 删除API令牌
    deleteToken: async (id: string): Promise<boolean | null> => {
        return del<boolean>(`/api/tokens/${id}`);
    },

    // 激活API令牌
    activateToken: async (id: string): Promise<ApiToken | null> => {
        return patch<ApiToken>(`/api/tokens/${id}/activate`);
    },

    // 禁用API令牌
    deactivateToken: async (id: string): Promise<ApiToken | null> => {
        return patch<ApiToken>(`/api/tokens/${id}/deactivate`);
    },

    // 获取API令牌使用记录
    getTokenUsage: async (id: string, startDate?: string, endDate?: string): Promise<TokenUsage[] | null> => {
        return get<TokenUsage[]>(`/api/tokens/${id}/usage`, { startDate, endDate });
    },

    // 获取API令牌的权限列表
    getTokenPermissions: async (id: string): Promise<TokenPermission[] | null> => {
        return get<TokenPermission[]>(`/api/tokens/${id}/permissions`);
    },

    // 添加API令牌权限
    addTokenPermission: async (id: string, routeId: string): Promise<TokenPermission | null> => {
        return post<TokenPermission>(`/api/tokens/${id}/permissions`, { routeId });
    },

    // 删除API令牌权限
    removeTokenPermission: async (id: string, permissionId: string): Promise<boolean | null> => {
        return del<boolean>(`/api/tokens/${id}/permissions/${permissionId}`);
    },

    // 获取所有可用路由列表(用于分配权限)
    getAvailableRoutes: async (): Promise<{ id: string, name: string, path: string, method: string }[] | null> => {
        return get<{ id: string, name: string, path: string, method: string }[]>('/api/routes/available');
    },

    // 更新令牌的多个权限(批量操作)
    updateTokenPermissions: async (id: string, routeIds: string[]): Promise<boolean | null> => {
        return put<boolean>(`/api/tokens/${id}/permissions`, { routeIds });
    }
};

export default accessControlService; 