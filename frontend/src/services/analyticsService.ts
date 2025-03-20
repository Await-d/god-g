import api from './api';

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

const analyticsService = {
    // 获取分析概览
    getOverview: async (params?: AnalyticsQueryParams) => {
        return api.get('/analytics/overview', { params });
    },

    // 获取访问日志
    getAccessLogs: async (page: number = 1, pageSize: number = 20, params?: AnalyticsQueryParams) => {
        return api.get('/analytics/logs', { params: { page, pageSize, ...params } });
    },

    // 获取热门路由
    getTopRoutes: async (limit: number = 10, params?: AnalyticsQueryParams) => {
        return api.get('/analytics/routes', { params: { limit, ...params } });
    },

    // 获取国家/地区统计
    getCountryStats: async (params?: AnalyticsQueryParams) => {
        return api.get('/analytics/countries', { params });
    },

    // 获取设备类型统计
    getDeviceStats: async (params?: AnalyticsQueryParams) => {
        return api.get('/analytics/devices', { params });
    },

    // 获取浏览器统计
    getBrowserStats: async (params?: AnalyticsQueryParams) => {
        return api.get('/analytics/browsers', { params });
    },

    // 获取时间序列数据
    getTimeSeriesData: async (interval: 'hourly' | 'daily' | 'weekly' | 'monthly', params?: AnalyticsQueryParams) => {
        return api.get('/analytics/timeseries', { params: { interval, ...params } });
    },

    // 获取状态码统计
    getStatusCodeStats: async (params?: AnalyticsQueryParams) => {
        return api.get('/analytics/status-codes', { params });
    },

    // 导出报表
    exportReport: async (format: 'csv' | 'excel' | 'pdf', reportType: string, params?: AnalyticsQueryParams) => {
        return api.get('/analytics/export', {
            params: { format, reportType, ...params },
            responseType: 'blob'
        });
    },

    // 获取系统指标
    getSystemMetrics: async (category?: string, startDate?: string, endDate?: string) => {
        return api.get('/analytics/metrics', { params: { category, startDate, endDate } });
    }
};

export default analyticsService; 