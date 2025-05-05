import { get, post } from './api';

// 系统性能监控接口类型
export interface PerformanceOverview {
  cpu: {
    usage: number;
    coreCount: number;
    temperature: number;
  };
  memory: {
    total: number;
    used: number;
    usage: number;
    swap: {
      total: number;
      used: number;
      usage: number;
    };
  };
  disk: {
    total: number;
    used: number;
    usage: number;
    iops: number;
    readSpeed: number;
    writeSpeed: number;
  };
  network: {
    inbound: number;
    outbound: number;
    connections: number;
  };
  uptime: number;
  lastUpdateTime: string;
}

export interface HistoricalPerformanceData {
  metric: string;
  unit: string;
  timespan: string;
  interval: string;
  timestamps: string[];
  values: number[];
}

export interface AlertItem {
  id: string;
  timestamp: string;
  category: string;
  metric: string;
  severity: 'info' | 'warning' | 'error' | 'critical';
  message: string;
  details: string;
  status: 'active' | 'resolved';
  resolvedAt?: string;
}

export interface AlertsResponse {
  items: AlertItem[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// API调用统计接口类型
export interface ApiUsageOverview {
  totalRequests: number;
  averageResponseTime: number;
  successRate: number;
  errorRate: number;
  peakRequests: number;
  averageRequestSize: number;
  averageResponseSize: number;
  statusCodes: Record<string, number>;
  timespan: string;
  lastUpdateTime: string;
}

export interface ApiUsageTrend {
  metric: string;
  unit: string;
  timespan: string;
  interval: string;
  timestamps: string[];
  values: number[];
}

export interface PopularApiRoute {
  path: string;
  method: string;
  requestCount: number;
  responseTime: number;
  errorRate: number;
  successRate: number;
  avgRequestSize: number;
  avgResponseSize: number;
}

export interface PopularApiResponse {
  items: PopularApiRoute[];
  total: number;
  timespan: string;
}

export interface ApiLogItem {
  id: string;
  timestamp: string;
  path: string;
  method: string;
  statusCode: number;
  responseTime: number;
  requestSize: number;
  responseSize: number;
  userAgent: string;
  ipAddress: string;
  userId?: string;
  error?: string;
}

export interface ApiLogsResponse {
  items: ApiLogItem[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

// 用户行为分析接口类型
export interface UserActivityOverview {
  totalUsers: number;
  activeUsers: number;
  newUsers: number;
  averageSessionTime: number;
  averageRequestsPerUser: number;
  deviceDistribution: Record<string, number>;
  browserDistribution: Record<string, number>;
  timespan: string;
  lastUpdateTime: string;
}

export interface UserActivityTrend {
  metric: string;
  unit: string;
  timespan: string;
  interval: string;
  timestamps: string[];
  values: number[];
}

export interface GeoDistributionCountry {
  name: string;
  code: string;
  users: number;
  percentage: number;
  cities: {
    name: string;
    users: number;
    percentage: number;
  }[];
}

export interface GeoDistributionResponse {
  countries: GeoDistributionCountry[];
  timespan: string;
}

// 资源使用监控接口类型
export interface StorageStats {
  total: number;
  used: number;
  available: number;
  usagePercent: number;
  breakdown: {
    media: {
      size: number;
      percent: number;
      fileCount: number;
    };
    logs: {
      size: number;
      percent: number;
      fileCount: number;
    };
    database: {
      size: number;
      percent: number;
      fileCount: number;
    };
  };
  lastUpdateTime: string;
}

export interface StorageTrend {
  category: string;
  unit: string;
  timespan: string;
  interval: string;
  timestamps: string[];
  values: number[];
}

export interface QuotaUserData {
  userId: string;
  username: string;
  allocated: number;
  used: number;
  usagePercent: number;
  lastUpdateTime: string;
}

export interface QuotaResponse {
  type: string;
  unit: string;
  summary: {
    allocated: number;
    used: number;
    usagePercent: number;
  };
  users: QuotaUserData[];
}

// 监控设置接口类型
export interface MonitorSettings {
  metrics: {
    performance: {
      enabled: boolean;
      interval: number;
      retention: number;
    };
    apiUsage: {
      enabled: boolean;
      interval: number;
      retention: number;
    };
    userActivity: {
      enabled: boolean;
      interval: number;
      retention: number;
    };
    resourceUsage: {
      enabled: boolean;
      interval: number;
      retention: number;
    };
  };
  alerts: {
    enabled: boolean;
    channels: {
      email: {
        enabled: boolean;
      };
      webhook: {
        enabled: boolean;
        url: string;
      };
      sms: {
        enabled: boolean;
      };
    };
    thresholds: {
      cpu: {
        warning: number;
        critical: number;
      };
      memory: {
        warning: number;
        critical: number;
      };
      disk: {
        warning: number;
        critical: number;
      };
      errorRate: {
        warning: number;
        critical: number;
      };
    };
  };
  lastUpdateTime: string;
}

// 报表接口类型
export interface ReportRequest {
  name: string;
  type: string;
  timeRange: {
    start: string;
    end: string;
  };
  format: string;
  sections: string[];
}

export interface ReportResponse {
  reportId: string;
  name: string;
  type?: string;
  timeRange?: {
    start: string;
    end: string;
  };
  format?: string;
  status: 'processing' | 'completed' | 'failed';
  createdAt: string;
  estimatedCompletionTime?: string;
  completedAt?: string;
  fileSize?: number;
  downloadUrl?: string;
  expiresAt?: string;
}

// 监控服务实现
const monitorService = {
  // 系统性能监控接口
  getPerformanceOverview: async (): Promise<PerformanceOverview | null> => {
    const response = await get<{ code: number; message: string; data: PerformanceOverview }>('/api/monitor/performance/overview');
    return response?.data ?? null;
  },

  getHistoricalPerformance: async (metric: string, timespan: string = 'day', interval?: string): Promise<HistoricalPerformanceData | null> => {
    const response = await get<{ code: number; message: string; data: HistoricalPerformanceData }>(
      '/api/monitor/performance/history',
      { params: { metric, timespan, interval } }
    );
    return response?.data ?? null;
  },

  getAlerts: async (params?: {
    severity?: 'info' | 'warning' | 'error' | 'critical';
    startTime?: string;
    endTime?: string;
    page?: number;
    pageSize?: number;
  }): Promise<AlertsResponse | null> => {
    const response = await get<{ code: number; message: string; data: AlertsResponse }>(
      '/api/monitor/alerts',
      { params }
    );
    return response?.data ?? null;
  },

  // API调用统计接口
  getApiUsageOverview: async (timespan: string = 'day'): Promise<ApiUsageOverview | null> => {
    const response = await get<{ code: number; message: string; data: ApiUsageOverview }>(
      '/api/monitor/api-usage/overview',
      { params: { timespan } }
    );
    return response?.data ?? null;
  },

  getApiUsageTrend: async (metric: string, timespan: string = 'day', interval?: string): Promise<ApiUsageTrend | null> => {
    const response = await get<{ code: number; message: string; data: ApiUsageTrend }>(
      '/api/monitor/api-usage/trend',
      { params: { metric, timespan, interval } }
    );
    return response?.data ?? null;
  },

  getPopularApis: async (timespan: string = 'day', sortBy: string = 'requests', limit: number = 10): Promise<PopularApiResponse | null> => {
    const response = await get<{ code: number; message: string; data: PopularApiResponse }>(
      '/api/monitor/api-usage/popular',
      { params: { timespan, sortBy, limit } }
    );
    return response?.data ?? null;
  },

  getApiLogs: async (params?: {
    path?: string;
    method?: string;
    status?: number;
    startTime?: string;
    endTime?: string;
    page?: number;
    pageSize?: number;
  }): Promise<ApiLogsResponse | null> => {
    const response = await get<{ code: number; message: string; data: ApiLogsResponse }>(
      '/api/monitor/api-usage/logs',
      { params }
    );
    return response?.data ?? null;
  },

  // 用户行为分析接口
  getUserActivityOverview: async (timespan: string = 'day'): Promise<UserActivityOverview | null> => {
    const response = await get<{ code: number; message: string; data: UserActivityOverview }>(
      '/api/monitor/user-activity/overview',
      { params: { timespan } }
    );
    return response?.data ?? null;
  },

  getUserActivityTrend: async (metric: string, timespan: string = 'day', interval?: string): Promise<UserActivityTrend | null> => {
    const response = await get<{ code: number; message: string; data: UserActivityTrend }>(
      '/api/monitor/user-activity/trend',
      { params: { metric, timespan, interval } }
    );
    return response?.data ?? null;
  },

  getGeoDistribution: async (timespan: string = 'day'): Promise<GeoDistributionResponse | null> => {
    const response = await get<{ code: number; message: string; data: GeoDistributionResponse }>(
      '/api/monitor/user-activity/geo-distribution',
      { params: { timespan } }
    );
    return response?.data ?? null;
  },

  // 资源使用监控接口
  getStorageStats: async (): Promise<StorageStats | null> => {
    const response = await get<{ code: number; message: string; data: StorageStats }>(
      '/api/monitor/resources/storage'
    );
    return response?.data ?? null;
  },

  getStorageTrend: async (category: string = 'all', timespan: string = 'month', interval?: string): Promise<StorageTrend | null> => {
    const response = await get<{ code: number; message: string; data: StorageTrend }>(
      '/api/monitor/resources/storage/trend',
      { params: { category, timespan, interval } }
    );
    return response?.data ?? null;
  },

  getQuotaUsage: async (type: string, userId?: string): Promise<QuotaResponse | null> => {
    const response = await get<{ code: number; message: string; data: QuotaResponse }>(
      '/api/monitor/resources/quota',
      { params: { type, userId } }
    );
    return response?.data ?? null;
  },

  // 监控设置接口
  getMonitorSettings: async (): Promise<MonitorSettings | null> => {
    const response = await get<{ code: number; message: string; data: MonitorSettings }>(
      '/api/monitor/settings'
    );
    return response?.data ?? null;
  },

  updateMonitorSettings: async (settings: Partial<MonitorSettings>): Promise<MonitorSettings | null> => {
    const response = await post<{ code: number; message: string; data: MonitorSettings }>(
      '/api/monitor/settings',
      settings
    );
    return response?.data ?? null;
  },

  // 导出与报表接口
  exportMonitorData: async (type: string, format: 'csv' | 'excel' | 'pdf', startTime?: string, endTime?: string): Promise<Blob | null> => {
    return get('/api/monitor/export', {
      params: { type, format, startTime, endTime },
      responseType: 'blob'
    }) as unknown as Promise<Blob | null>;
  },

  generateReport: async (reportRequest: ReportRequest): Promise<ReportResponse | null> => {
    const response = await post<{ code: number; message: string; data: ReportResponse }>(
      '/api/monitor/reports',
      reportRequest
    );
    return response?.data ?? null;
  },

  getReportStatus: async (reportId: string): Promise<ReportResponse | null> => {
    const response = await get<{ code: number; message: string; data: ReportResponse }>(
      `/api/monitor/reports/${reportId}`
    );
    return response?.data ?? null;
  },

  // 辅助函数转换时间范围格式
  convertTimeRange: (uiTimeRange: '1h' | '6h' | '12h' | '24h' | '7d' | '30d'): string => {
    switch (uiTimeRange) {
      case '1h':
      case '6h':
      case '12h':
      case '24h':
        return 'day';
      case '7d':
        return 'week';
      case '30d':
        return 'month';
      default:
        return 'day';
    }
  }
};

export default monitorService;