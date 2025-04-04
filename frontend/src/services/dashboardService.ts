import { get } from './api';

export interface DashboardStats {
    routeCount: number;
    mediaCount: number;
    activeTokenCount: number;
    weeklyApiCalls: number;
}

export interface PopularRoute {
    id: string;
    name: string;
    path: string;
    method: string;
    hits: number;
}

export interface ApiUsageStats {
    date: string;
    count: number;
}

export interface SystemOverview {
    totalRoutes: number;
    activeRoutes: number;
    totalMediaFiles: number;
    totalRequests: number;
    requestsToday: number;
    errorRatesToday: number;
    storageUsed: number;
    storageLimit: number;
}

export interface RequestTrend {
    date: string;
    value: number;
    category: string;
}

export interface TopRoute {
    id: string;
    path: string;
    method: string;
    requests: number;
    errorRate: number;
}

export interface ResourceUsage {
    date: string;
    cpu: number;
    memory: number;
    storage: number;
}

const dashboardService = {
    // 获取仪表盘统计数据
    getStats: async (): Promise<DashboardStats | null> => {
        return get<DashboardStats>('/api/dashboard/stats');
    },

    // 获取热门路由
    getPopularRoutes: async (limit: number = 5): Promise<PopularRoute[] | null> => {
        return get<PopularRoute[]>('/api/dashboard/popular-routes', { limit });
    },

    // 获取API使用统计
    getApiUsage: async (days: number = 7): Promise<ApiUsageStats[] | null> => {
        return get<ApiUsageStats[]>('/api/dashboard/api-usage', { days });
    },

    // 获取系统概览数据
    getSystemOverview: async (): Promise<SystemOverview | null> => {
        return get<SystemOverview>('/api/dashboard/overview');
    },

    // 获取请求趋势数据
    getRequestTrends: async (timeRange: string = 'week'): Promise<RequestTrend[] | null> => {
        return get<RequestTrend[]>('/api/dashboard/request-trends', { timeRange });
    },

    // 获取热门路由数据
    getTopRoutes: async (limit: number = 5): Promise<TopRoute[] | null> => {
        return get<TopRoute[]>('/api/dashboard/top-routes', { limit });
    },

    // 获取资源使用数据
    getResourceUsage: async (timeRange: string = 'day'): Promise<ResourceUsage[] | null> => {
        return get<ResourceUsage[]>('/api/dashboard/resource-usage', { timeRange });
    },

    // 获取最近错误数据
    getRecentErrors: async (limit: number = 10): Promise<any[] | null> => {
        return get<any[]>('/api/dashboard/recent-errors', { limit });
    }
};

export default dashboardService; 