import { get } from './api';

export interface DashboardStats {
    totalRoutes: number;
    activeRoutes: number;
    totalAccess: number;
    avgResponseTime: number;
    newUsers: number;
    totalUsers: number;
    cpuUsage: number;
    memoryUsage: number;
    systemStatus: string;
    lastUpdateTime: string;
}

export interface PopularRoute {
    id: string;
    routeName: string;
    path: string;
    accessCount: number;
    responseTime: number;
    successRate: number;
    errorCount: number;
}

export interface SystemStatus {
    onlineUsers: number;
    todayRequests: number;
    errorRate: number;
    cpuUsage: number;
    memoryUsage: number;
    diskUsage: number;
    services: ServiceStatus[];
}

export interface ServiceStatus {
    name: string;
    status: 'normal' | 'warning' | 'error';
    info: string;
}

export interface AccessTrend {
    timestamp: string;
    accessCount: number;
    responseTime: number;
    errorRate: number;
}

// 添加匹配后端实际返回的访问趋势数据结构
export interface AccessTrendData {
    timestamps: string[];
    accessCounts: number[];
    responseTimes: number[];
    errorRates: number[];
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
    // 获取系统概览统计数据
    getStatistics: async (timespan: string = 'day'): Promise<DashboardStats | null> => {
        const response = await get<{ code: number, message: string, data: DashboardStats }>('/api/dashboard/statistics', { timespan });
        return response?.data ?? null;
    },

    // 获取热门路由访问统计
    getPopularRoutes: async (timespan: string = 'day', limit: number = 10): Promise<{ items: PopularRoute[], total: number } | null> => {
        const response = await get<{ code: number, message: string, data: { items: PopularRoute[], total: number } }>('/api/dashboard/routes/popular', { timespan, limit });
        return response?.data ?? null;
    },

    // 获取系统状态数据
    getSystemStatus: async (): Promise<SystemStatus | null> => {
        const response = await get<{ code: number, message: string, data: SystemStatus }>('/api/dashboard/system/status');
        return response?.data ?? null;
    },

    // 获取访问趋势数据 - 修改为匹配后端实际返回结构
    getAccessTrend: async (timespan: string = 'day', interval?: string): Promise<AccessTrendData | null> => {
        const response = await get<{ code: number, message: string, data: AccessTrendData }>('/api/dashboard/access/trend', { timespan, interval });
        return response?.data ?? null;
    },

    // 以下是为了保持兼容性的旧接口

    // 获取系统概览数据（映射到getStatistics和getSystemStatus）
    getSystemOverview: async (): Promise<SystemOverview | null> => {
        try {
            const stats = await dashboardService.getStatistics();
            const status = await dashboardService.getSystemStatus();

            if (!stats || !status) return null;

            return {
                totalRoutes: stats.totalRoutes,
                activeRoutes: stats.activeRoutes,
                totalMediaFiles: 0, // 需要从其他接口获取或者添加到后端接口
                totalRequests: stats.totalAccess,
                requestsToday: status.todayRequests,
                errorRatesToday: status.errorRate / 100, // 转换为小数
                storageUsed: 0, // 需要从其他接口获取或者添加到后端接口
                storageLimit: 0, // 需要从其他接口获取或者添加到后端接口
            };
        } catch (error) {
            console.error('获取系统概览数据失败', error);
            return null;
        }
    },

    // 获取请求趋势数据（映射到getAccessTrend）- 修改实现以适配实际数据结构
    getRequestTrends: async (timeRange: string = 'week'): Promise<RequestTrend[] | null> => {
        try {
            // 映射时间范围
            const timeRangeMap: Record<string, string> = {
                '今日': 'day',
                '本周': 'week',
                '本月': 'month',
                '全年': 'month',
            };

            const timespanValue = timeRangeMap[timeRange] || 'day';
            const trendData = await dashboardService.getAccessTrend(timespanValue);

            if (!trendData) return null;

            // 转换为OverviewChart组件所需的数据格式
            const result: RequestTrend[] = [];

            // 遍历时间戳，组装数据
            for (let i = 0; i < trendData.timestamps.length; i++) {
                result.push({
                    date: trendData.timestamps[i],
                    value: trendData.accessCounts[i],
                    category: '访问量'
                });

                result.push({
                    date: trendData.timestamps[i],
                    value: trendData.responseTimes[i],
                    category: '响应时间(ms)'
                });

                result.push({
                    date: trendData.timestamps[i],
                    value: trendData.errorRates[i],
                    category: '错误率(%)'
                });
            }

            return result;
        } catch (error) {
            console.error('获取请求趋势数据失败', error);
            return null;
        }
    },

    // 获取热门路由数据（映射到getPopularRoutes）
    getTopRoutes: async (limit: number = 5): Promise<TopRoute[] | null> => {
        try {
            const popularRoutes = await dashboardService.getPopularRoutes('week', limit);

            if (!popularRoutes) return null;

            // 转换数据格式
            return popularRoutes.items.map(route => ({
                id: route.id,
                path: route.path,
                method: 'GET', // 后端接口未提供method信息，这里默认为GET
                requests: route.accessCount,
                errorRate: 1 - (route.successRate / 100), // 转换成功率为错误率
            }));
        } catch (error) {
            console.error('获取热门路由数据失败', error);
            return null;
        }
    },

    // 获取资源使用数据（映射到getSystemStatus）
    getResourceUsage: async (timeRange: string = 'day'): Promise<ResourceUsage[] | null> => {
        try {
            const status = await dashboardService.getSystemStatus();

            if (!status) return null;

            // 由于后端接口未提供历史资源使用数据，这里只返回当前状态
            const now = new Date().toISOString();
            return [
                {
                    date: now,
                    cpu: status.cpuUsage,
                    memory: status.memoryUsage,
                    storage: status.diskUsage
                }
            ];
        } catch (error) {
            console.error('获取资源使用数据失败', error);
            return null;
        }
    },

    // 获取最近错误数据
    getRecentErrors: async (limit: number = 10): Promise<any[] | null> => {
        // 后端暂无此接口，返回空数组
        return [];
    }
};

export default dashboardService; 