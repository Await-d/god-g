import api from './api';

export interface RouteData {
    id: string;
    name: string;
    path: string;
    httpMethod: string;
    description?: string;
    responseType: string;
    responseTemplate: string;
    isActive: boolean;
    createdAt: string;
    updatedAt?: string;
}

export interface RouteCreateData {
    name: string;
    path: string;
    httpMethod: string;
    description?: string;
    responseType: string;
    responseTemplate: string;
}

export interface RouteUpdateData {
    name?: string;
    path?: string;
    httpMethod?: string;
    description?: string;
    responseType?: string;
    responseTemplate?: string;
    isActive?: boolean;
}

export interface RouteRuleData {
    id: string;
    routeId: string;
    condition: string;
    responseOverride: string;
}

export interface RouteVersionData {
    id: string;
    routeId: string;
    versionNumber: number;
    path: string;
    httpMethod: string;
    responseType: string;
    responseTemplate: string;
    createdAt: string;
}

export interface RouteQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    method?: string;
    isActive?: boolean;
}

const routeService = {
    // 获取路由列表
    getRoutes: async (params?: RouteQueryParams) => {
        return api.get('/routes', { params });
    },

    // 获取单个路由详情
    getRoute: async (id: string) => {
        return api.get(`/routes/${id}`);
    },

    // 创建新路由
    createRoute: async (routeData: RouteCreateData) => {
        return api.post('/routes', routeData);
    },

    // 更新路由
    updateRoute: async (id: string, routeData: RouteUpdateData) => {
        return api.put(`/routes/${id}`, routeData);
    },

    // 删除路由
    deleteRoute: async (id: string) => {
        return api.delete(`/routes/${id}`);
    },

    // 激活路由
    activateRoute: async (id: string) => {
        return api.patch(`/routes/${id}/activate`);
    },

    // 禁用路由
    deactivateRoute: async (id: string) => {
        return api.patch(`/routes/${id}/deactivate`);
    },

    // 获取路由规则
    getRouteRules: async (routeId: string) => {
        return api.get(`/routes/${routeId}/rules`);
    },

    // 添加路由规则
    addRouteRule: async (routeId: string, condition: string, responseOverride: string) => {
        return api.post(`/routes/${routeId}/rules`, { condition, responseOverride });
    },

    // 删除路由规则
    deleteRouteRule: async (ruleId: string) => {
        return api.delete(`/rules/${ruleId}`);
    },

    // 获取路由版本历史
    getRouteVersions: async (routeId: string) => {
        return api.get(`/routes/${routeId}/versions`);
    },

    // 创建新版本
    createRouteVersion: async (routeId: string) => {
        return api.post(`/routes/${routeId}/versions`);
    },

    // 恢复到特定版本
    restoreRouteVersion: async (routeId: string, versionId: string) => {
        return api.post(`/routes/${routeId}/restore`, { versionId });
    }
};

export default routeService; 