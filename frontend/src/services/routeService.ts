import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';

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

export interface CreateResponseData {
    id: string;
}

export interface EmptyResponseData {
    success: boolean;
}

const routeService = {
    // 获取路由列表
    getRoutes: async (params?: RouteQueryParams): Promise<PaginatedData<RouteData> | null> => {
        return get<PaginatedData<RouteData>>('/routes', { params });
    },

    // 获取单个路由详情
    getRoute: async (id: string): Promise<RouteData | null> => {
        return get<RouteData>(`/routes/${id}`);
    },

    // 创建新路由
    createRoute: async (routeData: RouteCreateData): Promise<CreateResponseData | null> => {
        return post<CreateResponseData>('/routes', routeData);
    },

    // 更新路由
    updateRoute: async (id: string, routeData: RouteUpdateData): Promise<RouteData | null> => {
        return put<RouteData>(`/routes/${id}`, routeData);
    },

    // 删除路由
    deleteRoute: async (id: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/routes/${id}`);
    },

    // 激活路由
    activateRoute: async (id: string): Promise<RouteData | null> => {
        return patch<RouteData>(`/routes/${id}/activate`);
    },

    // 禁用路由
    deactivateRoute: async (id: string): Promise<RouteData | null> => {
        return patch<RouteData>(`/routes/${id}/deactivate`);
    },

    // 获取路由规则
    getRouteRules: async (routeId: string): Promise<RouteRuleData[] | null> => {
        return get<RouteRuleData[]>(`/routes/${routeId}/rules`);
    },

    // 添加路由规则
    addRouteRule: async (routeId: string, condition: string, responseOverride: string): Promise<RouteRuleData | null> => {
        return post<RouteRuleData>(`/routes/${routeId}/rules`, { condition, responseOverride });
    },

    // 删除路由规则
    deleteRouteRule: async (ruleId: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/rules/${ruleId}`);
    },

    // 获取路由版本历史
    getRouteVersions: async (routeId: string): Promise<RouteVersionData[] | null> => {
        return get<RouteVersionData[]>(`/routes/${routeId}/versions`);
    },

    // 创建新版本
    createRouteVersion: async (routeId: string): Promise<RouteVersionData | null> => {
        return post<RouteVersionData>(`/routes/${routeId}/versions`);
    },

    // 恢复到特定版本
    restoreRouteVersion: async (routeId: string, versionId: string): Promise<RouteData | null> => {
        return post<RouteData>(`/routes/${routeId}/restore`, { versionId });
    }
};

export default routeService; 