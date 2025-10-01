import api from './api';

// 免费路由相关类型定义
export interface FreeRouteQuota {
  id: string;
  routeId: string;
  routeName: string;
  routePath: string;
  dailyLimit: number;
  weeklyLimit: number;
  monthlyLimit: number;
  ipDailyLimit: number;
  requireAuth: boolean;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
  currentUsage?: FreeRouteUsageStats;
}

export interface FreeRouteUsageStats {
  routeId: string;
  todayUsageCount: number;
  weekUsageCount: number;
  monthUsageCount: number;
  totalUsageCount: number;
  uniqueIpCount: number;
  lastAccessTime?: string;
  todayRemainingQuota: number;
  weekRemainingQuota: number;
  monthRemainingQuota: number;
}

export interface FreeRouteUsage {
  id: string;
  routeId: string;
  ipAddress: string;
  requestMethod: string;
  requestPath: string;
  responseStatus: number;
  responseTime: number;
  userAgent?: string;
  userId?: string;
  accessedAt: string;
}

export interface IpAccessControl {
  id: string;
  routeId: string;
  ipAddress: string;
  listType: 'Whitelist' | 'Blacklist';
  listTypeName: string;
  description?: string;
  createdAt: string;
  updatedAt: string;
  isCidrRange: boolean;
  lastMatchedAt?: string;
  matchCount: number;
}

export interface QuotaCheckResult {
  isAllowed: boolean;
  rejectionReason?: string;
  currentUsageCount: number;
  quotaLimit: number;
  remainingQuota: number;
  resetTime?: string;
  ipAddress: string;
  routeId: string;
  checkedAt: string;
  quotaType: string;
  usagePercentage: number;
}

export interface FreeRouteAnalytics {
  routeId: string;
  routeName: string;
  timeRange: {
    startTime: string;
    endTime: string;
    daysSpan: number;
  };
  overallStats: {
    totalRequests: number;
    uniqueIps: number;
    averageResponseTime: number;
    successRate: number;
    errorRate: number;
    peakRequestVolume: number;
    peakTime?: string;
  };
  timeSeriesData: Array<{
    timestamp: string;
    requestCount: number;
    uniqueIpCount: number;
    averageResponseTime: number;
    errorCount: number;
  }>;
  topIpStats: Array<{
    ipAddress: string;
    requestCount: number;
    errorCount: number;
    lastAccessTime: string;
    percentage: number;
  }>;
  statusCodeStats: Array<{
    statusCode: number;
    statusCodeName: string;
    count: number;
    percentage: number;
  }>;
  userAgentStats: Array<{
    userAgent: string;
    count: number;
    percentage: number;
    browserName?: string;
    operatingSystem?: string;
  }>;
}

export interface ConfigureFreeRouteRequest {
  routeId: string;
  dailyLimit: number;
  weeklyLimit: number;
  monthlyLimit: number;
  ipDailyLimit: number;
  requireAuth: boolean;
}

export interface UpdateFreeRouteQuotaRequest extends ConfigureFreeRouteRequest {
  isActive: boolean;
}

export interface FreeRouteUsageQueryParams {
  routeId: string;
  startTime: string;
  endTime: string;
  ipAddress?: string;
  pageNumber: number;
  pageSize: number;
}

export interface IpAccessControlRequest {
  routeId: string;
  ipAddress: string;
  listType: 'Whitelist' | 'Blacklist';
  description?: string;
}

export interface RemoveIpAccessControlRequest {
  routeId: string;
  ipAddress: string;
  listType: 'Whitelist' | 'Blacklist';
}

export interface ResetQuotaRequest {
  routeId: string;
  resetType: 'Daily' | 'Weekly' | 'Monthly';
  reason?: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

class FreeRouteService {
  private readonly baseUrl = '/api/freeroute';

  // 免费路由配置管理
  async configureFreeRoute(request: ConfigureFreeRouteRequest): Promise<FreeRouteQuota> {
    const response = await api.post(`${this.baseUrl}/configure`, request);
    return response.data;
  }

  async updateFreeRouteQuota(request: UpdateFreeRouteQuotaRequest): Promise<void> {
    await api.put(`${this.baseUrl}/quota`, request);
  }

  async removeFreeRouteConfiguration(routeId: string): Promise<void> {
    await api.delete(`${this.baseUrl}/configure/${routeId}`);
  }

  async getFreeRouteConfiguration(routeId: string): Promise<FreeRouteQuota | null> {
    try {
      const response = await api.get(`${this.baseUrl}/configuration/${routeId}`);
      return response.data;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return null;
      }
      throw error;
    }
  }

  async getAllFreeRoutes(isActive?: boolean): Promise<FreeRouteQuota[]> {
    const params = isActive !== undefined ? { isActive } : {};
    const response = await api.get(`${this.baseUrl}/all`, { params });
    return response.data;
  }

  // 配额检查和管理
  async checkQuota(routeId: string, ipAddress: string, userId?: string): Promise<QuotaCheckResult> {
    const params = { routeId, ipAddress, ...(userId && { userId }) };
    const response = await api.get(`${this.baseUrl}/quota/check`, { params });
    return response.data;
  }

  async getUsageStatistics(routeId: string): Promise<FreeRouteUsageStats> {
    const response = await api.get(`${this.baseUrl}/usage/statistics/${routeId}`);
    return response.data;
  }

  async resetQuotaCounters(request: ResetQuotaRequest): Promise<void> {
    await api.post(`${this.baseUrl}/quota/reset`, request);
  }

  async getUsageHistory(params: FreeRouteUsageQueryParams): Promise<PagedResult<FreeRouteUsage>> {
    const response = await api.get(`${this.baseUrl}/usage/history`, { params });
    return response.data;
  }

  // IP访问控制
  async addIpToAccessList(request: IpAccessControlRequest): Promise<IpAccessControl> {
    const response = await api.post(`${this.baseUrl}/ip/access-control`, request);
    return response.data;
  }

  async removeIpFromAccessList(request: RemoveIpAccessControlRequest): Promise<void> {
    await api.delete(`${this.baseUrl}/ip/access-control`, { data: request });
  }

  async getIpAccessControlList(routeId: string): Promise<IpAccessControl[]> {
    const response = await api.get(`${this.baseUrl}/ip/access-control/${routeId}`);
    return response.data;
  }

  async checkIpAccess(routeId: string, ipAddress: string): Promise<{
    isAllowed: boolean;
    accessStatus: 'Allowed' | 'Whitelisted' | 'Blacklisted' | 'Unknown';
    accessStatusName: string;
    rejectionReason?: string;
    ipAddress: string;
    checkedAt: string;
  }> {
    const response = await api.get(`${this.baseUrl}/ip/check`, {
      params: { routeId, ipAddress }
    });
    return response.data;
  }

  // 分析和监控
  async getFreeRouteAnalytics(
    routeId: string,
    startTime: string,
    endTime: string
  ): Promise<FreeRouteAnalytics> {
    const response = await api.get(`${this.baseUrl}/analytics/${routeId}`, {
      params: { startTime, endTime }
    });
    return response.data;
  }

  // 工具方法
  formatUsagePercentage(current: number, limit: number): string {
    if (limit === 0) return '0%';
    return `${Math.round((current / limit) * 100)}%`;
  }

  getRemainingQuota(current: number, limit: number): number {
    return Math.max(0, limit - current);
  }

  getQuotaStatus(current: number, limit: number): 'normal' | 'warning' | 'danger' {
    const percentage = limit > 0 ? current / limit : 0;
    if (percentage >= 0.9) return 'danger';
    if (percentage >= 0.7) return 'warning';
    return 'normal';
  }

  formatResponseTime(ms: number): string {
    if (ms < 1000) return `${ms}ms`;
    return `${(ms / 1000).toFixed(2)}s`;
  }

  formatDataSize(bytes: number): string {
    const units = ['B', 'KB', 'MB', 'GB'];
    let size = bytes;
    let unitIndex = 0;
    
    while (size >= 1024 && unitIndex < units.length - 1) {
      size /= 1024;
      unitIndex++;
    }
    
    return `${size.toFixed(1)}${units[unitIndex]}`;
  }
}

const freeRouteService = new FreeRouteService();
export default freeRouteService;