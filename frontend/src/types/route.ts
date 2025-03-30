import { Route as BaseRoute } from '../services/routeService';

/**
 * 路由相关类型定义
 */

/**
 * 扩展路由接口
 */
export interface Route extends BaseRoute {
    /** 标签 */
    tags?: string[];
    /** 认证类型 */
    authType?: 'none' | 'apiKey' | 'oauth' | 'jwt';
    /** 是否公开访问 */
    isPublic?: boolean;
    /** 是否启用缓存 */
    cacheEnabled?: boolean;
    /** 缓存有效期(秒) */
    cacheTTL?: number;
    /** 速率限制(每分钟请求数) */
    rateLimit?: number;
    /** 是否启用CORS */
    corsEnabled?: boolean;
    /** 允许的源 */
    allowedOrigins?: string[];
}

/**
 * 路由访问日志
 */
export interface RouteAccessLog {
    /** 访问时间戳 */
    timestamp: string;
    /** 客户端IP */
    clientIp: string;
    /** HTTP状态码 */
    statusCode: number;
    /** 响应时间(毫秒) */
    responseTime: number;
    /** 用户代理 */
    userAgent: string;
    /** 查询参数 */
    queryParams?: Record<string, string>;
} 