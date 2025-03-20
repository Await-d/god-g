import api from './api';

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

const authService = {
    // 获取API令牌列表
    getTokens: async (params?: TokenQueryParams) => {
        return api.get('/tokens', { params });
    },

    // 获取单个API令牌详情
    getToken: async (id: string) => {
        return api.get(`/tokens/${id}`);
    },

    // 创建新API令牌
    createToken: async (tokenData: TokenCreateData) => {
        return api.post('/tokens', tokenData);
    },

    // 更新API令牌
    updateToken: async (id: string, tokenData: TokenUpdateData) => {
        return api.put(`/tokens/${id}`, tokenData);
    },

    // 删除API令牌
    deleteToken: async (id: string) => {
        return api.delete(`/tokens/${id}`);
    },

    // 激活API令牌
    activateToken: async (id: string) => {
        return api.patch(`/tokens/${id}/activate`);
    },

    // 禁用API令牌
    deactivateToken: async (id: string) => {
        return api.patch(`/tokens/${id}/deactivate`);
    },

    // 重置API令牌
    resetToken: async (id: string) => {
        return api.post(`/tokens/${id}/reset`);
    },

    // 添加路由权限
    addPermission: async (id: string, routePath: string, httpMethod: string) => {
        return api.post(`/tokens/${id}/permissions`, { routePath, httpMethod });
    },

    // 移除路由权限
    removePermission: async (id: string, permissionId: string) => {
        return api.delete(`/tokens/${id}/permissions/${permissionId}`);
    },

    // 获取令牌使用记录
    getTokenUsage: async (id: string, startDate?: string, endDate?: string) => {
        return api.get(`/tokens/${id}/usage`, { params: { startDate, endDate } });
    }
};

export default authService; 