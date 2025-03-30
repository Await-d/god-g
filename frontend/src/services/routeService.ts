/*
 * @Author: Await
 * @Date: 2025-03-20 19:04:20
 * @LastEditors: Await
 * @LastEditTime: 2025-03-30 12:42:17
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

const routeService = {
    // 获取路由列表
    getRoutes: async (params?: RouteQueryParams): Promise<PaginatedData<Route> | null> => {
        return get<PaginatedData<Route>>('/routes', params);
    },

    // 获取单个路由详情
    getRoute: async (id: string): Promise<Route | null> => {
        return get<Route>(`/routes/${id}`);
    },

    // 创建新路由
    createRoute: async (routeData: RouteCreateData): Promise<Route | null> => {
        return post<Route>('/routes', routeData);
    },

    // 更新路由
    updateRoute: async (id: string, routeData: RouteUpdateData): Promise<Route | null> => {
        return put<Route>(`/routes/${id}`, routeData);
    },

    // 删除路由
    deleteRoute: async (id: string): Promise<boolean | null> => {
        return del<boolean>(`/routes/${id}`);
    },

    // 激活路由
    activateRoute: async (id: string): Promise<Route | null> => {
        return patch<Route>(`/routes/${id}/activate`);
    },

    // 禁用路由
    deactivateRoute: async (id: string): Promise<Route | null> => {
        return patch<Route>(`/routes/${id}/deactivate`);
    },

    // 获取路由版本历史
    getRouteVersions: async (id: string): Promise<RouteVersion[] | null> => {
        return get<RouteVersion[]>(`/routes/${id}/versions`);
    },

    // 获取特定版本的路由
    getRouteVersion: async (id: string, version: number): Promise<RouteVersion | null> => {
        return get<RouteVersion>(`/routes/${id}/versions/${version}`);
    },

    // 回滚到特定版本
    rollbackToVersion: async (id: string, version: number): Promise<Route | null> => {
        return post<Route>(`/routes/${id}/rollback`, { version });
    },

    // 复制路由
    duplicateRoute: async (id: string, newName?: string): Promise<Route | null> => {
        return post<Route>(`/routes/${id}/duplicate`, { newName });
    }
};

export default routeService; 