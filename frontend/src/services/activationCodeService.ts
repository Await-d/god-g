import api from './api';

// 激活码类型枚举
export enum ActivationCodeType {
    VIP_MEMBERSHIP = 'vip_membership',
    FREE_TRIAL = 'free_trial',
    FEATURE_UNLOCK = 'feature_unlock',
    STORAGE_EXPANSION = 'storage_expansion',
    API_QUOTA = 'api_quota'
}

// 激活码状态枚举
export enum ActivationCodeStatus {
    ACTIVE = 'active',
    USED = 'used',
    EXPIRED = 'expired',
    DISABLED = 'disabled'
}

// 激活码接口
export interface ActivationCode {
    id: string;
    code: string;
    type: ActivationCodeType;
    status: ActivationCodeStatus;
    description: string;
    maxUsageCount: number;
    currentUsageCount: number;
    validFrom: string;
    validTo: string;
    createdAt: string;
    createdBy: string;
    lastUsedAt?: string;
    lastUsedBy?: string;
    metadata?: Record<string, any>;
}

// 批量生成表单接口
export interface BatchGenerateForm {
    type: ActivationCodeType;
    count: number;
    description: string;
    validDays: number;
    maxUsageCount: number;
    prefix?: string;
    autoActivate: boolean;
}

// 激活请求接口
export interface ActivateCodeRequest {
    activationCode: string;
    userId?: string;
}

// 激活结果接口
export interface ActivationResult {
    success: boolean;
    message: string;
    benefits?: ActivationBenefit[];
    expiresAt?: string;
    activationType?: string;
    activatedAt?: string;
}

// 激活权益接口
export interface ActivationBenefit {
    id: string;
    name: string;
    description: string;
    icon?: string;
    value: string;
    unit?: string;
    duration?: number; // 天数
}

// 统计数据接口
export interface ActivationStats {
    totalCodes: number;
    usedCodes: number;
    expiredCodes: number;
    activeCodes: number;
    usageRate: number;
    todayActivations: number;
    weeklyActivations: number;
    monthlyActivations: number;
}

// 趋势数据接口
export interface ActivationTrend {
    date: string;
    activations: number;
    generations: number;
}

// 类型分布接口
export interface CodeTypeDistribution {
    type: string;
    count: number;
    percentage: number;
    color: string;
}

// 最近激活记录接口
export interface RecentActivation {
    id: string;
    code: string;
    type: string;
    userId: string;
    username: string;
    activatedAt: string;
    expiresAt: string;
    status: 'active' | 'expired' | 'used';
}

// 查询参数接口
export interface ActivationCodeQuery {
    page?: number;
    pageSize?: number;
    searchText?: string;
    type?: string;
    status?: string;
    dateRange?: [string, string];
}

// 分页结果接口
export interface PagedResult<T> {
    items: T[];
    total: number;
    page: number;
    pageSize: number;
}

// 导出选项接口
export interface ExportOptions {
    format: 'excel' | 'pdf';
    includeUsageHistory?: boolean;
    dateRange?: [string, string];
    types?: ActivationCodeType[];
    statuses?: ActivationCodeStatus[];
}

/**
 * 激活码服务
 * 提供激活码管理的完整API服务
 */
export class ActivationCodeService {
    private baseUrl = '/api/activation-codes';

    /**
     * 获取激活码列表
     */
    async getActivationCodes(query: ActivationCodeQuery = {}): Promise<PagedResult<ActivationCode>> {
        try {
            const params = new URLSearchParams();

            if (query.page) params.append('page', query.page.toString());
            if (query.pageSize) params.append('pageSize', query.pageSize.toString());
            if (query.searchText) params.append('searchText', query.searchText);
            if (query.type && query.type !== 'all') params.append('type', query.type);
            if (query.status && query.status !== 'all') params.append('status', query.status);
            if (query.dateRange) {
                params.append('startDate', query.dateRange[0]);
                params.append('endDate', query.dateRange[1]);
            }

            const response = await api.get(`${this.baseUrl}?${params.toString()}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch activation codes:', error);
            throw new Error('获取激活码列表失败');
        }
    }

    /**
     * 获取激活码详情
     */
    async getActivationCode(id: string): Promise<ActivationCode> {
        try {
            const response = await api.get(`${this.baseUrl}/${id}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch activation code:', error);
            throw new Error('获取激活码详情失败');
        }
    }

    /**
     * 创建单个激活码
     */
    async createActivationCode(data: Partial<ActivationCode>): Promise<ActivationCode> {
        try {
            const response = await api.post(this.baseUrl, data);
            return response.data;
        } catch (error) {
            console.error('Failed to create activation code:', error);
            throw new Error('创建激活码失败');
        }
    }

    /**
     * 批量生成激活码
     */
    async batchGenerateCodes(data: BatchGenerateForm): Promise<ActivationCode[]> {
        try {
            const response = await api.post(`${this.baseUrl}/batch`, data);
            return response.data;
        } catch (error) {
            console.error('Failed to batch generate codes:', error);
            throw new Error('批量生成激活码失败');
        }
    }

    /**
     * 更新激活码
     */
    async updateActivationCode(id: string, data: Partial<ActivationCode>): Promise<ActivationCode> {
        try {
            const response = await api.put(`${this.baseUrl}/${id}`, data);
            return response.data;
        } catch (error) {
            console.error('Failed to update activation code:', error);
            throw new Error('更新激活码失败');
        }
    }

    /**
     * 删除激活码
     */
    async deleteActivationCodes(ids: string[]): Promise<void> {
        try {
            await api.delete(this.baseUrl, { data: { ids } });
        } catch (error) {
            console.error('Failed to delete activation codes:', error);
            throw new Error('删除激活码失败');
        }
    }

    /**
     * 激活激活码
     */
    async activateCode(request: ActivateCodeRequest): Promise<ActivationResult> {
        try {
            const response = await api.post(`${this.baseUrl}/activate`, request);
            return response.data;
        } catch (error) {
            console.error('Failed to activate code:', error);

            // 处理不同类型的激活错误
            if (error instanceof Error) {
                throw error;
            }

            // API错误处理
            const apiError = error as any;
            if (apiError.response?.data?.message) {
                throw new Error(apiError.response.data.message);
            }

            throw new Error('激活码激活失败');
        }
    }

    /**
     * 验证激活码有效性
     */
    async validateCode(code: string): Promise<{ valid: boolean; reason?: string }> {
        try {
            const response = await api.post(`${this.baseUrl}/validate`, { code });
            return response.data;
        } catch (error) {
            console.error('Failed to validate code:', error);
            return { valid: false, reason: '验证失败' };
        }
    }

    /**
     * 获取激活统计数据
     */
    async getActivationStats(dateRange?: [string, string]): Promise<ActivationStats> {
        try {
            const params = new URLSearchParams();
            if (dateRange) {
                params.append('startDate', dateRange[0]);
                params.append('endDate', dateRange[1]);
            }

            const response = await api.get(`${this.baseUrl}/stats?${params.toString()}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch activation stats:', error);
            throw new Error('获取激活统计失败');
        }
    }

    /**
     * 获取激活趋势数据
     */
    async getActivationTrend(dateRange: [string, string]): Promise<ActivationTrend[]> {
        try {
            const params = new URLSearchParams();
            params.append('startDate', dateRange[0]);
            params.append('endDate', dateRange[1]);

            const response = await api.get(`${this.baseUrl}/trend?${params.toString()}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch activation trend:', error);
            throw new Error('获取激活趋势失败');
        }
    }

    /**
     * 获取激活码类型分布
     */
    async getTypeDistribution(dateRange?: [string, string]): Promise<CodeTypeDistribution[]> {
        try {
            const params = new URLSearchParams();
            if (dateRange) {
                params.append('startDate', dateRange[0]);
                params.append('endDate', dateRange[1]);
            }

            const response = await api.get(`${this.baseUrl}/distribution?${params.toString()}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch type distribution:', error);
            throw new Error('获取类型分布失败');
        }
    }

    /**
     * 获取最近激活记录
     */
    async getRecentActivations(limit: number = 10): Promise<RecentActivation[]> {
        try {
            const response = await api.get(`${this.baseUrl}/recent?limit=${limit}`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch recent activations:', error);
            throw new Error('获取最近激活记录失败');
        }
    }

    /**
     * 导出激活码数据
     */
    async exportCodes(options: ExportOptions): Promise<Blob> {
        try {
            const response = await api.post(`${this.baseUrl}/export`, options, {
                responseType: 'blob'
            });
            return response.data;
        } catch (error) {
            console.error('Failed to export activation codes:', error);
            throw new Error('导出激活码数据失败');
        }
    }

    /**
     * 获取用户的激活历史
     */
    async getUserActivationHistory(userId: string): Promise<RecentActivation[]> {
        try {
            const response = await api.get(`${this.baseUrl}/user/${userId}/history`);
            return response.data;
        } catch (error) {
            console.error('Failed to fetch user activation history:', error);
            throw new Error('获取用户激活历史失败');
        }
    }

    /**
     * 禁用激活码
     */
    async disableCode(id: string): Promise<void> {
        try {
            await api.patch(`${this.baseUrl}/${id}/disable`);
        } catch (error) {
            console.error('Failed to disable code:', error);
            throw new Error('禁用激活码失败');
        }
    }

    /**
     * 启用激活码
     */
    async enableCode(id: string): Promise<void> {
        try {
            await api.patch(`${this.baseUrl}/${id}/enable`);
        } catch (error) {
            console.error('Failed to enable code:', error);
            throw new Error('启用激活码失败');
        }
    }

    /**
     * 生成激活码二维码
     */
    async generateQrCode(code: string): Promise<string> {
        try {
            const response = await api.get(`${this.baseUrl}/qr/${code}`);
            return response.data.qrCodeUrl;
        } catch (error) {
            console.error('Failed to generate QR code:', error);
            throw new Error('生成二维码失败');
        }
    }
}

// 创建服务实例
export const activationCodeService = new ActivationCodeService();

// 默认导出服务实例
export default activationCodeService;