/*
 * @Author: Await
 * @Date: 2025-03-20 19:04:20
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 20:28:08
 * @Description: 请填写简介
 */
import { get, post, put, del, patch, PaginatedData } from './api';

export interface Route {
    id: string;
    name: string;
    path: string;
    method: string;
    responseType: string;
    responseTemplate?: string;
    description?: string;
    isActive: boolean;
    createdAt: string;
    updatedAt?: string;
}

export interface RouteVersion {
    id: string;
    routeId: string;
    version: number;
    responseTemplate: string;
    description?: string;
    createdAt: string;
    createdBy: string;
}

export interface RouteCreateData {
    name: string;
    path: string;
    method: string;
    responseType: string;
    responseTemplate: string;
    description?: string;
    isActive?: boolean;
}

export interface RouteUpdateData {
    name?: string;
    path?: string;
    method?: string;
    responseType?: string;
    responseTemplate?: string;
    description?: string;
    isActive?: boolean;
}

export interface RouteQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    method?: string;
    responseType?: string;
    isActive?: boolean;
}

// 自定义路由数据类型
export interface CustomRoute {
    id: string;
    userId: string;
    path: string;
    targetUrl: string;
    isActive: boolean;
    visitsCount: number;
    lastVisitedAt?: string;
    createdAt: string;
    updatedAt?: string;
}

// 创建/更新路由参数
export interface RouteParams {
    path: string;
    targetUrl: string;
    isActive: boolean;
}

export interface TestRouteRequest {
    headers?: Record<string, string>;
    params?: Record<string, string>;
    body?: any;
}

export interface TestRouteResponse {
    status: number;
    data: any;
    headers: Record<string, string>;
    time: number; // 响应时间(毫秒)
}

const routeService = {
    // 获取路由列表
    getRoutes: async (params?: RouteQueryParams): Promise<PaginatedData<Route> | null> => {
        return get<PaginatedData<Route>>('/api/routes', params);
    },

    // 获取单个路由详情
    getRoute: async (id: string): Promise<Route | null> => {
        return get<Route>(`/api/routes/${id}`);
    },

    // 创建新路由
    createRoute: async (routeData: RouteCreateData): Promise<Route | null> => {
        return post<Route>('/api/routes', routeData);
    },

    // 更新路由
    updateRoute: async (id: string, routeData: RouteUpdateData): Promise<Route | null> => {
        return put<Route>(`/api/routes/${id}`, routeData);
    },

    // 删除路由
    deleteRoute: async (id: string): Promise<boolean | null> => {
        return del<boolean>(`/api/routes/${id}`);
    },

    // 激活路由
    activateRoute: async (id: string): Promise<Route | null> => {
        return patch<Route>(`/api/routes/${id}/activate`);
    },

    // 禁用路由
    deactivateRoute: async (id: string): Promise<Route | null> => {
        return patch<Route>(`/api/routes/${id}/deactivate`);
    },

    // 获取路由版本历史
    getRouteVersions: async (id: string): Promise<RouteVersion[] | null> => {
        return get<RouteVersion[]>(`/api/routes/${id}/versions`);
    },

    // 获取特定版本的路由
    getRouteVersion: async (id: string, version: number): Promise<RouteVersion | null> => {
        return get<RouteVersion>(`/api/routes/${id}/versions/${version}`);
    },

    // 回滚到特定版本
    rollbackToVersion: async (id: string, version: number): Promise<Route | null> => {
        return post<Route>(`/api/routes/${id}/rollback`, { version });
    },

    // 复制路由
    duplicateRoute: async (id: string, newName?: string): Promise<Route | null> => {
        return post<Route>(`/api/routes/${id}/duplicate`, { newName });
    },

    // 测试路由
    testRoute: async (id: string, request: TestRouteRequest): Promise<TestRouteResponse | null> => {
        return post<TestRouteResponse>(`/api/routes/${id}/test`, request);
    },

    // 获取路由访问日志
    getRouteAccessLogs: async (id: string, page: number = 1, pageSize: number = 10): Promise<PaginatedData<any> | null> => {
        return get<PaginatedData<any>>(`/api/routes/${id}/logs`, { page, pageSize });
    },

    // 获取所有自定义路由
    getAllRoutes: async () => {
        return await get<CustomRoute[]>('/api/routes');
    },
};

export default routeService; 