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

const dashboardService = {
    // 获取仪表盘统计数据
    getStats: async (): Promise<DashboardStats | null> => {
        return get<DashboardStats>('/dashboard/stats');
    },

    // 获取热门路由
    getPopularRoutes: async (limit: number = 5): Promise<PopularRoute[] | null> => {
        return get<PopularRoute[]>('/dashboard/popular-routes', { limit });
    },

    // 获取API使用统计
    getApiUsage: async (days: number = 7): Promise<ApiUsageStats[] | null> => {
        return get<ApiUsageStats[]>('/dashboard/api-usage', { days });
    }
};

export default dashboardService; 