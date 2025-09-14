// Portal相关的TypeScript接口定义

/**
 * 门户统计数据接口
 */
export interface PortalStatistics {
  systemHealth: SystemHealthSummary;
  apiStats: ApiStatistics;
  userStats: UserStatistics;
  serviceStats: ServiceStatistics;
  lastUpdated: string;
  dataFreshness: number; // 数据新鲜度（秒）
}

/**
 * 系统健康摘要接口
 */
export interface SystemHealthSummary {
  status: 'healthy' | 'warning' | 'error';
  uptime: number; // 运行时间（秒）
  responseTime: number; // 平均响应时间（毫秒）
}

/**
 * 完整系统健康状态接口
 */
export interface SystemHealthStatus {
  overall: 'healthy' | 'warning' | 'error';
  components: ComponentStatus[];
  performance: PerformanceMetrics;
  uptime: UptimeInfo;
}

/**
 * 组件状态接口
 */
export interface ComponentStatus {
  name: string;
  status: 'up' | 'down' | 'degraded';
  responseTime?: number;
  lastCheck: string;
}

/**
 * 性能指标接口
 */
export interface PerformanceMetrics {
  cpuUsage?: number;
  memoryUsage?: number;
  diskUsage?: number;
}

/**
 * 运行时间信息接口
 */
export interface UptimeInfo {
  current: number; // 当前运行时间（秒）
  percentage: number; // 可用性百分比
}

/**
 * API统计接口
 */
export interface ApiStatistics {
  totalAPIs: number;
  activeAPIs: number;
  dailyRequests: number;
  averageResponseTime: number;
}

/**
 * 用户统计接口
 */
export interface UserStatistics {
  totalUsers: number;
  activeUsers: number;
  newUsersToday: number;
}

/**
 * 服务统计接口
 */
export interface ServiceStatistics {
  availability: number; // 可用性百分比
  totalMediaFiles: number;
  storageUsed: string; // 存储使用情况（字符串形式）
}

/**
 * 公开API接口
 */
export interface PublicAPI {
  id: string;
  name: string;
  description: string;
  category: string;
  status: 'active' | 'maintenance' | 'deprecated';
  usage: ApiUsage;
  popularity: number; // 受欢迎程度（1-5）
  documentation: string; // 文档链接
  endpoints: ApiEndpoint[];
}

/**
 * API使用统计接口
 */
export interface ApiUsage {
  requestsToday: number;
  averageResponseTime: number;
  errorRate: number; // 错误率（0-1）
  rateLimit: string; // 速率限制描述
}

/**
 * API端点接口
 */
export interface ApiEndpoint {
  method: string; // HTTP方法
  path: string; // 端点路径
  description: string; // 端点描述
}

/**
 * 门户数据加载状态接口
 */
export interface PortalDataLoadState {
  statistics: DataLoadState;
  systemHealth: DataLoadState;
  apis: DataLoadState;
}

/**
 * 数据加载状态接口
 */
export interface DataLoadState {
  loading: boolean;
  error: string | null;
  lastUpdated: Date | null;
  retryCount: number;
}

/**
 * 门户缓存配置接口
 */
export interface PortalCacheConfig {
  statisticsTTL: number; // 统计数据缓存时间（秒）
  systemHealthTTL: number; // 系统健康缓存时间（秒）
  apisTTL: number; // API列表缓存时间（秒）
  maxRetries: number; // 最大重试次数
  retryDelay: number; // 重试延迟（毫秒）
}

/**
 * Portal API响应接口
 */
export interface PortalApiResponse<T> {
  code: number;
  message: string;
  data: T;
}

/**
 * 错误处理接口
 */
export interface PortalError {
  code: string;
  message: string;
  details?: any;
  timestamp: string;
  retryable: boolean;
}

/**
 * 门户刷新选项接口
 */
export interface RefreshOptions {
  force?: boolean; // 强制刷新，忽略缓存
  timeout?: number; // 超时时间（毫秒）
  retryOnError?: boolean; // 出错时是否重试
}

/**
 * 门户服务配置接口
 */
export interface PortalServiceConfig {
  baseUrl?: string;
  cache: PortalCacheConfig;
  timeout: number;
  enableDebugLogging: boolean;
}

// 类型守卫函数
export function isValidPortalStatistics(data: any): data is PortalStatistics {
  return (
    data &&
    typeof data === 'object' &&
    data.systemHealth &&
    data.apiStats &&
    data.userStats &&
    data.serviceStats &&
    typeof data.lastUpdated === 'string' &&
    typeof data.dataFreshness === 'number'
  );
}

export function isValidPublicAPI(data: any): data is PublicAPI {
  return (
    data &&
    typeof data === 'object' &&
    typeof data.id === 'string' &&
    typeof data.name === 'string' &&
    typeof data.category === 'string' &&
    typeof data.status === 'string' &&
    data.usage &&
    Array.isArray(data.endpoints)
  );
}

export function isValidSystemHealthStatus(data: any): data is SystemHealthStatus {
  return (
    data &&
    typeof data === 'object' &&
    typeof data.overall === 'string' &&
    Array.isArray(data.components) &&
    data.performance &&
    data.uptime
  );
}

// 常量定义
export const PORTAL_API_CATEGORIES = [
  '气象',
  '语言',
  '金融',
  '多媒体',
  '地图',
  'AI',
  '通讯',
  '安全',
  '演示'
] as const;

export const SYSTEM_HEALTH_STATUSES = [
  'healthy',
  'warning',
  'error'
] as const;

export const API_STATUSES = [
  'active',
  'maintenance',
  'deprecated'
] as const;

export const COMPONENT_STATUSES = [
  'up',
  'down',
  'degraded'
] as const;

// 导出类型别名
export type PortalApiCategory = typeof PORTAL_API_CATEGORIES[number];
export type SystemHealthStatusType = typeof SYSTEM_HEALTH_STATUSES[number];
export type ApiStatusType = typeof API_STATUSES[number];
export type ComponentStatusType = typeof COMPONENT_STATUSES[number];