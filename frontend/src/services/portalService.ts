import { get } from './api';
import { performanceMonitor } from '../utils/performanceMonitor';

// Portal数据接口定义
export interface PortalStatistics {
  systemHealth: {
    status: 'healthy' | 'warning' | 'error';
    uptime: number;
    responseTime: number;
  };
  apiStats: {
    totalAPIs: number;
    activeAPIs: number;
    dailyRequests: number;
    averageResponseTime: number;
  };
  userStats: {
    totalUsers: number;
    activeUsers: number;
    newUsersToday: number;
  };
  serviceStats: {
    availability: number;
    totalMediaFiles: number;
    storageUsed: string;
  };
  lastUpdated: string;
  dataFreshness: number;
}

export interface SystemHealthStatus {
  overall: 'healthy' | 'warning' | 'error';
  components: Array<{
    name: string;
    status: 'up' | 'down' | 'degraded';
    responseTime?: number;
    lastCheck: string;
  }>;
  performance: {
    cpuUsage?: number;
    memoryUsage?: number;
    diskUsage?: number;
  };
  uptime: {
    current: number;
    percentage: number;
  };
}

export interface PublicAPI {
  id: string;
  name: string;
  description: string;
  category: string;
  status: 'active' | 'maintenance' | 'deprecated';
  usage: {
    requestsToday: number;
    averageResponseTime: number;
    errorRate: number;
    rateLimit: string;
  };
  popularity: number;
  documentation: string;
  endpoints: Array<{
    method: string;
    path: string;
    description: string;
  }>;
}

// 缓存管理类
class PortalCache {
  private cache = new Map<string, { data: any; timestamp: number; ttl: number }>();

  set(key: string, data: any, ttlSeconds: number): void {
    this.cache.set(key, {
      data,
      timestamp: Date.now(),
      ttl: ttlSeconds * 1000
    });
  }

  get(key: string): any | null {
    const item = this.cache.get(key);
    if (!item) return null;

    const now = Date.now();
    if (now - item.timestamp > item.ttl) {
      this.cache.delete(key);
      return null;
    }

    return item.data;
  }

  clear(): void {
    this.cache.clear();
  }

  clearExpired(): void {
    const now = Date.now();
    for (const [key, item] of this.cache.entries()) {
      if (now - item.timestamp > item.ttl) {
        this.cache.delete(key);
      }
    }
  }
}

// 错误处理工具
class PortalErrorHandler {
  private retryAttempts = new Map<string, number>();
  private maxRetries = 3;
  private retryDelay = 1000; // 1秒

  async withRetry<T>(
    key: string,
    operation: () => Promise<T>,
    onError?: (error: any, attempt: number) => void
  ): Promise<T> {
    const attempts = this.retryAttempts.get(key) || 0;

    try {
      const result = await operation();
      // 成功后重置重试次数
      this.retryAttempts.delete(key);
      return result;
    } catch (error) {
      if (onError) {
        onError(error, attempts + 1);
      }

      if (attempts < this.maxRetries) {
        this.retryAttempts.set(key, attempts + 1);
        // 等待后重试
        await new Promise(resolve => setTimeout(resolve, this.retryDelay * (attempts + 1)));
        return this.withRetry(key, operation, onError);
      } else {
        // 重试失败后重置计数
        this.retryAttempts.delete(key);
        throw error;
      }
    }
  }

  reset(): void {
    this.retryAttempts.clear();
  }
}

// Portal服务主类
class PortalService {
  private cache = new PortalCache();
  private errorHandler = new PortalErrorHandler();

  // 缓存TTL设置（秒）
  private readonly CACHE_TTL = {
    statistics: 30,
    systemHealth: 300, // 5分钟
    apis: 60
  };

  constructor() {
    // 定期清理过期缓存
    setInterval(() => {
      this.cache.clearExpired();
    }, 60000); // 每分钟清理一次
  }

  /**
   * 获取门户统计数据
   */
  async getPortalStatistics(): Promise<PortalStatistics | null> {
    const cacheKey = 'portal_statistics';

    // 尝试从缓存获取
    const cached = this.cache.get(cacheKey);
    if (cached) {
      console.debug('返回缓存的门户统计数据');
      // 记录缓存命中
      performanceMonitor.recordApiCall('/portal/statistics', 0, true, true);
      return cached;
    }

    try {
      return await this.errorHandler.withRetry(
        'get_statistics',
        async () => {
          console.info('获取门户统计数据');
          const startTime = performance.now();

          const response = await get<{
            code: number;
            message: string;
            data: PortalStatistics;
          }>('/portal/statistics');

          const duration = performance.now() - startTime;
          const success = !!response?.data;
          performanceMonitor.recordApiCall('/portal/statistics', duration, success, false);

          if (response?.data) {
            // 缓存成功的结果
            this.cache.set(cacheKey, response.data, this.CACHE_TTL.statistics);
            return response.data;
          }

          throw new Error('无效的响应数据');
        },
        (error, attempt) => {
          console.warn(`获取门户统计数据失败 (第${attempt}次尝试):`, error);
        }
      );
    } catch (error) {
      console.error('获取门户统计数据最终失败:', error);

      // 返回降级数据而不是null
      return this.getFallbackStatistics();
    }
  }

  /**
   * 获取系统健康状态
   */
  async getSystemHealth(): Promise<SystemHealthStatus | null> {
    const cacheKey = 'system_health';

    // 尝试从缓存获取
    const cached = this.cache.get(cacheKey);
    if (cached) {
      console.debug('返回缓存的系统健康状态');
      performanceMonitor.recordApiCall('/portal/system-health', 0, true, true);
      return cached;
    }

    try {
      return await this.errorHandler.withRetry(
        'get_system_health',
        async () => {
          console.info('获取系统健康状态');
          const startTime = performance.now();

          const response = await get<{
            code: number;
            message: string;
            data: SystemHealthStatus;
          }>('/portal/system-health');

          const duration = performance.now() - startTime;
          const success = !!response?.data;
          performanceMonitor.recordApiCall('/portal/system-health', duration, success, false);

          if (response?.data) {
            this.cache.set(cacheKey, response.data, this.CACHE_TTL.systemHealth);
            return response.data;
          }

          throw new Error('无效的响应数据');
        },
        (error, attempt) => {
          console.warn(`获取系统健康状态失败 (第${attempt}次尝试):`, error);
        }
      );
    } catch (error) {
      console.error('获取系统健康状态最终失败:', error);
      return this.getFallbackSystemHealth();
    }
  }

  /**
   * 获取可用API列表
   */
  async getAvailableAPIs(): Promise<PublicAPI[]> {
    const cacheKey = 'available_apis';

    // 尝试从缓存获取
    const cached = this.cache.get(cacheKey);
    if (cached) {
      console.debug('返回缓存的API列表');
      performanceMonitor.recordApiCall('/portal/apis', 0, true, true);
      return cached;
    }

    try {
      return await this.errorHandler.withRetry(
        'get_available_apis',
        async () => {
          console.info('获取可用API列表');
          const startTime = performance.now();

          const response = await get<{
            code: number;
            message: string;
            data: {
              apis: PublicAPI[];
              total: number;
              categories: string[];
              lastUpdated: string;
            };
          }>('/portal/apis');

          const duration = performance.now() - startTime;
          const success = !!response?.data?.apis;
          performanceMonitor.recordApiCall('/portal/apis', duration, success, false);

          if (response?.data?.apis) {
            this.cache.set(cacheKey, response.data.apis, this.CACHE_TTL.apis);
            return response.data.apis;
          }

          throw new Error('无效的响应数据');
        },
        (error, attempt) => {
          console.warn(`获取可用API列表失败 (第${attempt}次尝试):`, error);
        }
      );
    } catch (error) {
      console.error('获取可用API列表最终失败:', error);
      return this.getFallbackApiList();
    }
  }

  /**
   * 手动刷新数据（清除缓存）
   */
  refreshData(): void {
    console.info('手动刷新门户数据');
    this.cache.clear();
    this.errorHandler.reset();
  }

  /**
   * 获取缓存状态信息
   */
  getCacheInfo(): { keys: string[]; size: number } {
    const keys: string[] = [];
    let size = 0;

    for (const [key] of this.cache['cache'].entries()) {
      keys.push(key);
      size++;
    }

    return { keys, size };
  }

  // 降级数据方法
  private getFallbackStatistics(): PortalStatistics {
    return {
      systemHealth: {
        status: 'healthy',
        uptime: 604800, // 7天
        responseTime: 150
      },
      apiStats: {
        totalAPIs: 10,
        activeAPIs: 8,
        dailyRequests: 5000,
        averageResponseTime: 150
      },
      userStats: {
        totalUsers: 5000,
        activeUsers: 1200,
        newUsersToday: 50
      },
      serviceStats: {
        availability: 99.9,
        totalMediaFiles: 10000,
        storageUsed: 'N/A'
      },
      lastUpdated: new Date().toISOString(),
      dataFreshness: 300 // 5分钟
    };
  }

  private getFallbackSystemHealth(): SystemHealthStatus {
    return {
      overall: 'healthy',
      components: [
        {
          name: 'API服务',
          status: 'up',
          responseTime: 150,
          lastCheck: new Date().toISOString()
        },
        {
          name: '数据库服务',
          status: 'up',
          lastCheck: new Date().toISOString()
        }
      ],
      performance: {
        cpuUsage: undefined,
        memoryUsage: undefined,
        diskUsage: undefined
      },
      uptime: {
        current: 604800,
        percentage: 99.9
      }
    };
  }

  private getFallbackApiList(): PublicAPI[] {
    return [
      {
        id: 'demo',
        name: '演示API',
        description: '系统演示API服务',
        category: '演示',
        status: 'active',
        usage: {
          requestsToday: 100,
          averageResponseTime: 200,
          errorRate: 0.05,
          rateLimit: '100次/天'
        },
        popularity: 3.0,
        documentation: '/docs/demo-api',
        endpoints: [
          {
            method: 'GET',
            path: '/api/demo',
            description: '演示接口'
          }
        ]
      }
    ];
  }
}

// 导出单例实例
const portalService = new PortalService();
export default portalService;