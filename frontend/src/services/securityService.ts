import { get, post, put, del } from './api';

// Rate Limit Interfaces
export interface RateLimitRule {
    id: string;
    endpoint: string;
    method: string;
    limit: number;
    windowSizeInSeconds: number;
    enabled: boolean;
    createdAt: string;
    updatedAt: string;
}

export interface CreateRateLimitRuleRequest {
    endpoint: string;
    method: string;
    limit: number;
    windowSizeInSeconds: number;
    enabled?: boolean;
}

export interface UpdateRateLimitRuleRequest {
    endpoint?: string;
    method?: string;
    limit?: number;
    windowSizeInSeconds?: number;
    enabled?: boolean;
}

export interface RateLimitViolation {
    id: string;
    endpoint: string;
    method: string;
    ipAddress: string;
    userAgent: string;
    requestCount: number;
    windowStart: string;
    windowEnd: string;
    violationTime: string;
}

// IP Access Control Interfaces
export interface IpAccessControl {
    id: string;
    ipAddress: string;
    accessType: 'allow' | 'deny';
    description?: string;
    enabled: boolean;
    createdAt: string;
    updatedAt: string;
}

export interface CreateIpAccessControlRequest {
    ipAddress: string;
    accessType: 'allow' | 'deny';
    description?: string;
    enabled?: boolean;
}

export interface UpdateIpAccessControlRequest {
    ipAddress?: string;
    accessType?: 'allow' | 'deny';
    description?: string;
    enabled?: boolean;
}

// Security Statistics Interfaces
export interface SecurityStatistics {
    totalRequests: number;
    blockedRequests: number;
    rateLimitViolations: number;
    ipAccessViolations: number;
    threatScore: number;
    topThreats: ThreatInfo[];
    securityTrends: SecurityTrend[];
}

export interface ThreatInfo {
    type: string;
    count: number;
    severity: 'low' | 'medium' | 'high' | 'critical';
    description: string;
}

export interface SecurityTrend {
    date: string;
    requests: number;
    blocked: number;
    violations: number;
}

export interface SecurityEvent {
    id: string;
    eventType: string;
    severity: 'low' | 'medium' | 'high' | 'critical';
    ipAddress: string;
    userAgent: string;
    endpoint: string;
    method: string;
    description: string;
    timestamp: string;
    handled: boolean;
}

// Pagination Interface
export interface PaginatedResponse<T> {
    items: T[];
    totalCount: number;
    pageIndex: number;
    pageSize: number;
    totalPages: number;
}

export interface PaginationParams {
    pageIndex?: number;
    pageSize?: number;
    search?: string;
}

// Rate Limit Services
export const getRateLimitRules = async (params?: PaginationParams) => {
    return await get<PaginatedResponse<RateLimitRule>>('/security/rate-limit/rules', params);
};

export const getRateLimitRule = async (id: string) => {
    return await get<RateLimitRule>(`/security/rate-limit/rules/${id}`);
};

export const createRateLimitRule = async (data: CreateRateLimitRuleRequest) => {
    return await post<{ id: string }>('/security/rate-limit/rules', data);
};

export const updateRateLimitRule = async (id: string, data: UpdateRateLimitRuleRequest) => {
    return await put<void>(`/security/rate-limit/rules/${id}`, data);
};

export const deleteRateLimitRule = async (id: string) => {
    return await del<void>(`/security/rate-limit/rules/${id}`);
};

export const getRateLimitViolations = async (params?: PaginationParams & {
    startDate?: string;
    endDate?: string;
    ipAddress?: string;
}) => {
    return await get<PaginatedResponse<RateLimitViolation>>('/security/rate-limit/violations', params);
};

// IP Access Control Services
export const getIpAccessControls = async (params?: PaginationParams & {
    accessType?: 'allow' | 'deny';
}) => {
    return await get<PaginatedResponse<IpAccessControl>>('/security/ip-access/rules', params);
};

export const getIpAccessControl = async (id: string) => {
    return await get<IpAccessControl>(`/security/ip-access/rules/${id}`);
};

export const createIpAccessControl = async (data: CreateIpAccessControlRequest) => {
    return await post<{ id: string }>('/security/ip-access/rules', data);
};

export const updateIpAccessControl = async (id: string, data: UpdateIpAccessControlRequest) => {
    return await put<void>(`/security/ip-access/rules/${id}`, data);
};

export const deleteIpAccessControl = async (id: string) => {
    return await del<void>(`/security/ip-access/rules/${id}`);
};

export const validateIpAddress = async (ipAddress: string) => {
    return await post<{ isValid: boolean; isCidr: boolean; message?: string }>('/security/ip-access/validate', {
        ipAddress
    });
};

// Security Analytics Services
export const getSecurityStatistics = async (timeRange?: '24h' | '7d' | '30d' | '90d') => {
    return await get<SecurityStatistics>('/security/analytics/statistics', timeRange ? { timeRange } : undefined);
};

export const getSecurityEvents = async (params?: PaginationParams & {
    severity?: 'low' | 'medium' | 'high' | 'critical';
    eventType?: string;
    startDate?: string;
    endDate?: string;
    handled?: boolean;
}) => {
    return await get<PaginatedResponse<SecurityEvent>>('/security/analytics/events', params);
};

export const markEventAsHandled = async (eventId: string) => {
    return await put<void>(`/security/analytics/events/${eventId}/handle`);
};

export const getSecurityTrends = async (timeRange: '24h' | '7d' | '30d' | '90d' = '7d') => {
    return await get<SecurityTrend[]>('/security/analytics/trends', { timeRange });
};

// Bulk Operations
export const bulkCreateIpAccessControls = async (data: CreateIpAccessControlRequest[]) => {
    return await post<{ created: number; failed: number; errors?: string[] }>('/security/ip-access/bulk', {
        rules: data
    });
};

export const bulkDeleteRateLimitRules = async (ids: string[]) => {
    return await del<{ deleted: number; failed: number }>('/security/rate-limit/rules/bulk', { ids });
};

export const bulkDeleteIpAccessControls = async (ids: string[]) => {
    return await del<{ deleted: number; failed: number }>('/security/ip-access/rules/bulk', { ids });
};

// Test & Preview Services
export const testRateLimitRule = async (rule: CreateRateLimitRuleRequest, testRequests: number) => {
    return await post<{
        passed: boolean;
        blocked: boolean;
        remainingRequests: number;
        resetTime: string;
    }>('/security/rate-limit/test', {
        rule,
        testRequests
    });
};

export const previewIpAccess = async (ipAddress: string) => {
    return await post<{
        allowed: boolean;
        matchedRule?: IpAccessControl;
        reason: string;
    }>('/security/ip-access/preview', {
        ipAddress
    });
};

// Configuration Services
export const getSecurityConfiguration = async () => {
    return await get<{
        rateLimitEnabled: boolean;
        ipAccessControlEnabled: boolean;
        securityLoggingEnabled: boolean;
        defaultRateLimit: {
            limit: number;
            windowSizeInSeconds: number;
        };
        defaultAccessType: 'allow' | 'deny';
    }>('/security/configuration');
};

export const updateSecurityConfiguration = async (config: {
    rateLimitEnabled?: boolean;
    ipAccessControlEnabled?: boolean;
    securityLoggingEnabled?: boolean;
    defaultRateLimit?: {
        limit: number;
        windowSizeInSeconds: number;
    };
    defaultAccessType?: 'allow' | 'deny';
}) => {
    return await put<void>('/security/configuration', config);
};

const securityService = {
    // Rate Limit
    getRateLimitRules,
    getRateLimitRule,
    createRateLimitRule,
    updateRateLimitRule,
    deleteRateLimitRule,
    getRateLimitViolations,
    
    // IP Access Control
    getIpAccessControls,
    getIpAccessControl,
    createIpAccessControl,
    updateIpAccessControl,
    deleteIpAccessControl,
    validateIpAddress,
    
    // Analytics
    getSecurityStatistics,
    getSecurityEvents,
    markEventAsHandled,
    getSecurityTrends,
    
    // Bulk Operations
    bulkCreateIpAccessControls,
    bulkDeleteRateLimitRules,
    bulkDeleteIpAccessControls,
    
    // Testing
    testRateLimitRule,
    previewIpAccess,
    
    // Configuration
    getSecurityConfiguration,
    updateSecurityConfiguration
};

export default securityService;