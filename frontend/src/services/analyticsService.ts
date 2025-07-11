import { get, ApiResponse, PaginatedData } from './api';

export interface AccessLog {
    id: string;
    routePath: string;
    httpMethod: string;
    statusCode: number;
    responseTime: number;
    ipAddress: string;
    userAgent?: string;
    country?: string;
    city?: string;
    timestamp: string;
}

export interface AnalyticsOverview {
    totalRequests: number;
    averageResponseTime: number;
    uniqueIps: number;
    successRate: number;
}

export interface RouteStats {
    routePath: string;
    httpMethod: string;
    count: number;
    averageResponseTime: number;
}

export interface CountryStats {
    country: string;
    count: number;
    percentage: number;
}

export interface DeviceStats {
    deviceType: string;
    count: number;
    percentage: number;
}

export interface BrowserStats {
    browser: string;
    count: number;
    percentage: number;
}

export interface TimeSeriesData {
    timestamp: string;
    value: number;
}

export interface AnalyticsQueryParams {
    startDate?: string;
    endDate?: string;
    routePath?: string;
    httpMethod?: string;
    statusCode?: number;
    country?: string;
}

export interface StatusCodeStats {
    statusCode: number;
    count: number;
    percentage: number;
}

export interface SystemMetrics {
    name: string;
    value: number;
    unit: string;
    timestamp: string;
}

const analyticsService = {
    // 获取分析概览
    getOverview: async (params?: AnalyticsQueryParams): Promise<AnalyticsOverview | null> => {
        return get<AnalyticsOverview>('/api/analytics/overview', { params });
    },

    // 获取访问日志
    getAccessLogs: async (page: number = 1, pageSize: number = 20, params?: AnalyticsQueryParams): Promise<PaginatedData<AccessLog> | null> => {
        return get<PaginatedData<AccessLog>>('/api/analytics/logs', { params: { page, pageSize, ...params } });
    },

    // 获取热门路由
    getTopRoutes: async (limit: number = 10, params?: AnalyticsQueryParams): Promise<RouteStats[] | null> => {
        return get<RouteStats[]>('/api/analytics/routes', { params: { limit, ...params } });
    },

    // 获取国家/地区统计
    getCountryStats: async (params?: AnalyticsQueryParams): Promise<CountryStats[] | null> => {
        return get<CountryStats[]>('/api/analytics/countries', { params });
    },

    // 获取设备类型统计
    getDeviceStats: async (params?: AnalyticsQueryParams): Promise<DeviceStats[] | null> => {
        return get<DeviceStats[]>('/api/analytics/devices', { params });
    },

    // 获取浏览器统计
    getBrowserStats: async (params?: AnalyticsQueryParams): Promise<BrowserStats[] | null> => {
        return get<BrowserStats[]>('/api/analytics/browsers', { params });
    },

    // 获取时间序列数据
    getTimeSeriesData: async (interval: 'hourly' | 'daily' | 'weekly' | 'monthly', params?: AnalyticsQueryParams): Promise<TimeSeriesData[] | null> => {
        return get<TimeSeriesData[]>('/api/analytics/timeseries', { params: { interval, ...params } });
    },

    // 获取状态码统计
    getStatusCodeStats: async (params?: AnalyticsQueryParams): Promise<StatusCodeStats[] | null> => {
        return get<StatusCodeStats[]>('/api/analytics/status-codes', { params });
    },

    // 导出报表
    exportReport: async (format: 'csv' | 'excel' | 'pdf', reportType: string, params?: AnalyticsQueryParams): Promise<Blob | null> => {
        return get('/api/analytics/export', {
            params: { format, reportType, ...params },
            responseType: 'blob'
        }) as unknown as Promise<Blob | null>;
    },

    // 获取系统指标
    getSystemMetrics: async (category?: string, startDate?: string, endDate?: string): Promise<SystemMetrics[] | null> => {
        return get<SystemMetrics[]>('/api/analytics/metrics', { params: { category, startDate, endDate } });
    }
};

export default analyticsService; 