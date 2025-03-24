import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';

export interface TokenData {
    id: string;
    name: string;
    token: string;
    description?: string;
    expiresAt: string;
    maxRequestsPerDay: number;
    currentDailyRequests: number;
    lastRequestAt?: string;
    isActive: boolean;
    permissions: TokenPermission[];
    createdAt: string;
    updatedAt?: string;
}

export interface TokenPermission {
    id: string;
    routePath: string;
    httpMethod: string;
}

export interface TokenCreateData {
    name: string;
    description?: string;
    expiresAt: Date;
    maxRequestsPerDay: number;
    routePermissions: { routePath: string; httpMethod: string }[];
}

export interface TokenUpdateData {
    name?: string;
    description?: string;
    expiresAt?: Date;
    maxRequestsPerDay?: number;
    isActive?: boolean;
}

export interface TokenQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    isActive?: boolean;
}

export interface TokenCreateResponseData {
    id: string;
    token: string;
}

export interface TokenUsageData {
    date: string;
    requests: number;
}

export interface EmptyResponseData {
    success: boolean;
}

const authService = {
    // 获取API令牌列表
    getTokens: async (params?: TokenQueryParams): Promise<PaginatedData<TokenData> | null> => {
        return get<PaginatedData<TokenData>>('/tokens', { params });
    },

    // 获取单个API令牌详情
    getToken: async (id: string): Promise<TokenData | null> => {
        return get<TokenData>(`/tokens/${id}`);
    },

    // 创建新API令牌
    createToken: async (tokenData: TokenCreateData): Promise<TokenCreateResponseData | null> => {
        return post<TokenCreateResponseData>('/tokens', tokenData);
    },

    // 更新API令牌
    updateToken: async (id: string, tokenData: TokenUpdateData): Promise<TokenData | null> => {
        return put<TokenData>(`/tokens/${id}`, tokenData);
    },

    // 删除API令牌
    deleteToken: async (id: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/tokens/${id}`);
    },

    // 激活API令牌
    activateToken: async (id: string): Promise<TokenData | null> => {
        return patch<TokenData>(`/tokens/${id}/activate`);
    },

    // 禁用API令牌
    deactivateToken: async (id: string): Promise<TokenData | null> => {
        return patch<TokenData>(`/tokens/${id}/deactivate`);
    },

    // 重置API令牌
    resetToken: async (id: string): Promise<TokenCreateResponseData | null> => {
        return post<TokenCreateResponseData>(`/tokens/${id}/reset`);
    },

    // 添加路由权限
    addPermission: async (id: string, routePath: string, httpMethod: string): Promise<TokenPermission | null> => {
        return post<TokenPermission>(`/tokens/${id}/permissions`, { routePath, httpMethod });
    },

    // 移除路由权限
    removePermission: async (id: string, permissionId: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/tokens/${id}/permissions/${permissionId}`);
    },

    // 获取令牌使用记录
    getTokenUsage: async (id: string, startDate?: string, endDate?: string): Promise<TokenUsageData[] | null> => {
        return get<TokenUsageData[]>(`/tokens/${id}/usage`, { params: { startDate, endDate } });
    }
};

export default authService; 