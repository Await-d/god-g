import { get, post, put, del } from './api';
import type { ApiResponse, PaginatedData } from './api';

// VIP权益类型枚举
export enum VipBenefitType {
  CustomRouteQuota = 'CustomRouteQuota',
  MediaStorageQuota = 'MediaStorageQuota',
  ApiRateLimit = 'ApiRateLimit',
  PrioritySupport = 'PrioritySupport',
  AdvancedFeatures = 'AdvancedFeatures',
  DataExport = 'DataExport',
  CustomDomain = 'CustomDomain',
  AnalyticsAccess = 'AnalyticsAccess'
}

// VIP计划类型枚举
export enum VipPlanType {
  Basic = 'Basic',
  Standard = 'Standard',
  Premium = 'Premium',
  Enterprise = 'Enterprise'
}

// VIP权益配置接口
export interface BenefitConfiguration {
  id: string;
  planId: string;
  benefitType: string;
  name: string;
  description: string;
  benefitValue: number;
  unit: string;
  priority: number;
  sortOrder: number;
  iconUrl?: string;
  templateId?: string;
  validFrom?: string;
  validTo?: string;
  configurationJson?: string;
  tags?: string;
  isActive: boolean;
  isTemplate: boolean;
  conditionExpression?: string;
  createdAt: string;
  updatedAt?: string;
  isValidNow: boolean;
}

// VIP权益模板接口
export interface BenefitTemplate {
  id: string;
  name: string;
  description: string;
  category: string;
  configurationJson: string;
  createdBy: string;
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
}

// VIP订阅信息接口
export interface VipSubscription {
  id: string;
  userId: string;
  planType: VipPlanType;
  startDate: string;
  endDate: string;
  isActive: boolean;
  autoRenew: boolean;
  customRouteLimit: number;
  mediaStorageLimit: number;
  createdAt: string;
  updatedAt?: string;
}

// VIP状态响应接口
export interface VipStatus {
  isVip: boolean;
  planType?: VipPlanType;
  expirationDate?: string;
  customRouteLimit: number;
  mediaStorageLimit: number;
}

// 用户配额响应接口
export interface UserQuota {
  customRouteQuota: number;
  mediaStorageQuota: number;
}

// VIP分析数据接口
export interface VipAnalytics {
  startDate: string;
  endDate: string;
  totalVipUsers: number;
  activeVipUsers: number;
  newVipUsers: number;
  churnedVipUsers: number;
  conversionRate: number;
  retentionRate: number;
  totalRevenue: number;
  averageRevenuePerUser: number;
  planStatistics: VipPlanStatistics[];
  benefitUsageStatistics: BenefitUsageStatistics[];
  lastUpdated: string;
}

// VIP计划统计数据接口
export interface VipPlanStatistics {
  planType: string;
  userCount: number;
  revenue: number;
  conversionRate: number;
  averageSubscriptionDays: number;
  renewalRate: number;
}

// 权益使用统计数据接口
export interface BenefitUsageStatistics {
  benefitType: string;
  benefitName: string;
  usersCount: number;
  totalUsage: number;
  averageUsageRate: number;
  quotaUtilizationRate: number;
  popularityRank: number;
}

// 创建权益配置请求接口
export interface CreateBenefitConfigurationRequest {
  planId: string;
  benefitType: VipBenefitType;
  name: string;
  description?: string;
  benefitValue: number;
  unit?: string;
  priority?: number;
  validFrom?: string;
  validTo?: string;
  configurationJson?: string;
  tags?: string;
  templateId?: string;
}

// 更新权益配置请求接口
export interface UpdateBenefitConfigurationRequest {
  name: string;
  description?: string;
  benefitValue: number;
  unit?: string;
  priority?: number;
  validFrom?: string;
  validTo?: string;
  configurationJson?: string;
  tags?: string;
}

// 批量创建权益配置请求接口
export interface BatchCreateBenefitRequest {
  configurations: Array<{
    planId: string;
    benefitType: VipBenefitType;
    name: string;
    description?: string;
    benefitValue: number;
  }>;
}

// 创建权益模板请求接口
export interface CreateBenefitTemplateRequest {
  name: string;
  description: string;
  category: string;
  configurationJson: string;
}

// 从模板创建权益配置请求接口
export interface CreateFromTemplateRequest {
  templateId: string;
  planId: string;
}

// 创建订阅请求接口
export interface CreateSubscriptionRequest {
  userId: string;
  planType: VipPlanType;
  months: number;
  autoRenew: boolean;
}

// 延长订阅请求接口
export interface ExtendSubscriptionRequest {
  months: number;
}

// 更改计划请求接口
export interface ChangePlanRequest {
  newPlanType: VipPlanType;
}

// 取消订阅请求接口
export interface CancelSubscriptionRequest {
  reason: string;
}

// 设置自动续费请求接口
export interface SetAutoRenewRequest {
  autoRenew: boolean;
}

// VIP配置预览接口
export interface VipConfigPreview {
  planType: VipPlanType;
  totalBenefits: number;
  estimatedValue: number;
  monthlyPrice: number;
  yearlyPrice: number;
  popularityScore: number;
  recommendations: string[];
  warnings: string[];
}

class VipConfigService {
  private readonly baseUrl = '/api/vip';

  // VIP订阅管理
  async getCurrentUserSubscription(): Promise<VipSubscription | null> {
    try {
      const response = await get<VipSubscription>(`${this.baseUrl}/subscription`);
      return response;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return null;
      }
      throw error;
    }
  }

  async createSubscription(request: CreateSubscriptionRequest): Promise<VipSubscription> {
    const response = await post<VipSubscription>(`${this.baseUrl}/subscription`, request);
    return response;
  }

  async getSubscription(id: string): Promise<VipSubscription | null> {
    try {
      const response = await get<VipSubscription>(`${this.baseUrl}/subscription/${id}`);
      return response;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return null;
      }
      throw error;
    }
  }

  async extendSubscription(id: string, request: ExtendSubscriptionRequest): Promise<VipSubscription> {
    const response = await put<VipSubscription>(`${this.baseUrl}/subscription/${id}/extend`, request);
    return response;
  }

  async changePlan(id: string, request: ChangePlanRequest): Promise<VipSubscription> {
    const response = await put<VipSubscription>(`${this.baseUrl}/subscription/${id}/plan`, request);
    return response;
  }

  async cancelSubscription(id: string, request: CancelSubscriptionRequest): Promise<void> {
    await del(`${this.baseUrl}/subscription/${id}`, request);
  }

  async setAutoRenew(id: string, request: SetAutoRenewRequest): Promise<VipSubscription> {
    const response = await put<VipSubscription>(`${this.baseUrl}/subscription/${id}/autorenew`, request);
    return response;
  }

  // VIP状态和配额
  async getVipStatus(): Promise<VipStatus> {
    const response = await get<VipStatus>(`${this.baseUrl}/status`);
    return response;
  }

  async getUserQuota(): Promise<UserQuota> {
    const response = await get<UserQuota>(`${this.baseUrl}/quota`);
    return response;
  }

  // 权益配置管理
  async getBenefitConfigurations(): Promise<BenefitConfiguration[]> {
    const response = await get<BenefitConfiguration[]>(`${this.baseUrl}/benefits`);
    return response;
  }

  async createBenefitConfiguration(request: CreateBenefitConfigurationRequest): Promise<BenefitConfiguration> {
    const response = await post<BenefitConfiguration>(`${this.baseUrl}/benefits`, request);
    return response;
  }

  async getBenefitConfiguration(id: string): Promise<BenefitConfiguration | null> {
    try {
      const response = await get<BenefitConfiguration>(`${this.baseUrl}/benefits/${id}`);
      return response;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return null;
      }
      throw error;
    }
  }

  async updateBenefitConfiguration(id: string, request: UpdateBenefitConfigurationRequest): Promise<BenefitConfiguration> {
    const response = await put<BenefitConfiguration>(`${this.baseUrl}/benefits/${id}`, request);
    return response;
  }

  async deleteBenefitConfiguration(id: string): Promise<boolean> {
    try {
      await del(`${this.baseUrl}/benefits/${id}`);
      return true;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return false;
      }
      throw error;
    }
  }

  // 批量操作
  async batchCreateBenefitConfigurations(request: BatchCreateBenefitRequest): Promise<BenefitConfiguration[]> {
    const response = await post<BenefitConfiguration[]>(`${this.baseUrl}/benefits/batch`, request);
    return response;
  }

  // 权益模板管理
  async getBenefitTemplates(): Promise<BenefitTemplate[]> {
    const response = await get<BenefitTemplate[]>(`${this.baseUrl}/templates`);
    return response;
  }

  async createBenefitTemplate(request: CreateBenefitTemplateRequest): Promise<BenefitTemplate> {
    const response = await post<BenefitTemplate>(`${this.baseUrl}/templates`, request);
    return response;
  }

  async getBenefitTemplate(id: string): Promise<BenefitTemplate | null> {
    try {
      const response = await get<BenefitTemplate>(`${this.baseUrl}/templates/${id}`);
      return response;
    } catch (error) {
      if ((error as any)?.response?.status === 404) {
        return null;
      }
      throw error;
    }
  }

  async createFromTemplate(request: CreateFromTemplateRequest): Promise<BenefitConfiguration[]> {
    const response = await post<BenefitConfiguration[]>(`${this.baseUrl}/benefits/from-template`, request);
    return response;
  }

  // 分析和统计
  async getVipAnalytics(startDate?: string, endDate?: string): Promise<VipAnalytics> {
    const params: Record<string, any> = {};
    if (startDate) params.startDate = startDate;
    if (endDate) params.endDate = endDate;
    
    const response = await get<VipAnalytics>(`${this.baseUrl}/analytics`, params);
    return response;
  }

  // 工具方法
  getBenefitTypeText(type: string): string {
    const typeMap: Record<string, string> = {
      CustomRouteQuota: '自定义路由配额',
      MediaStorageQuota: '媒体存储配额',
      ApiRateLimit: 'API调用限制',
      PrioritySupport: '优先客服支持',
      AdvancedFeatures: '高级功能',
      DataExport: '数据导出',
      CustomDomain: '自定义域名',
      AnalyticsAccess: '分析数据访问'
    };
    return typeMap[type] || type;
  }

  getPlanTypeText(type: string): string {
    const typeMap: Record<string, string> = {
      Basic: '基础版',
      Standard: '标准版',
      Premium: '专业版',
      Enterprise: '企业版'
    };
    return typeMap[type] || type;
  }

  getPlanTypeColor(type: string): string {
    const colorMap: Record<string, string> = {
      Basic: 'blue',
      Standard: 'green',
      Premium: 'gold',
      Enterprise: 'purple'
    };
    return colorMap[type] || 'default';
  }

  getBenefitTypeIcon(type: string): string {
    const iconMap: Record<string, string> = {
      CustomRouteQuota: 'api',
      MediaStorageQuota: 'cloud-server',
      ApiRateLimit: 'dashboard',
      PrioritySupport: 'customer-service',
      AdvancedFeatures: 'experiment',
      DataExport: 'download',
      CustomDomain: 'global',
      AnalyticsAccess: 'bar-chart'
    };
    return iconMap[type] || 'setting';
  }

  formatBenefitValue(value: number, unit?: string): string {
    if (!unit) return value.toString();
    
    // 格式化大数值
    if (value >= 1000000000) {
      return `${(value / 1000000000).toFixed(1)}B ${unit}`;
    } else if (value >= 1000000) {
      return `${(value / 1000000).toFixed(1)}M ${unit}`;
    } else if (value >= 1000) {
      return `${(value / 1000).toFixed(1)}K ${unit}`;
    }
    
    return `${value} ${unit}`;
  }

  isSubscriptionActive(subscription: VipSubscription): boolean {
    if (!subscription.isActive) return false;
    const endDate = new Date(subscription.endDate);
    const now = new Date();
    return endDate > now;
  }

  getDaysUntilExpiry(subscription: VipSubscription): number {
    const endDate = new Date(subscription.endDate);
    const now = new Date();
    const diffTime = endDate.getTime() - now.getTime();
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  }

  getSubscriptionStatus(subscription: VipSubscription): 'active' | 'expiring' | 'expired' | 'inactive' {
    if (!subscription.isActive) return 'inactive';
    
    const daysRemaining = this.getDaysUntilExpiry(subscription);
    
    if (daysRemaining < 0) return 'expired';
    if (daysRemaining <= 7) return 'expiring';
    return 'active';
  }

  calculateUsagePercentage(current: number, limit: number): number {
    if (limit === 0) return 0;
    return Math.min(Math.round((current / limit) * 100), 100);
  }

  generateConfigPreview(configurations: BenefitConfiguration[], planType: VipPlanType): VipConfigPreview {
    const totalBenefits = configurations.length;
    const estimatedValue = configurations.reduce((sum, config) => sum + config.benefitValue, 0);
    
    // 简单的价格计算逻辑
    const basePrices: Record<VipPlanType, { monthly: number; yearly: number }> = {
      [VipPlanType.Basic]: { monthly: 9.99, yearly: 99.99 },
      [VipPlanType.Standard]: { monthly: 19.99, yearly: 199.99 },
      [VipPlanType.Premium]: { monthly: 39.99, yearly: 399.99 },
      [VipPlanType.Enterprise]: { monthly: 79.99, yearly: 799.99 }
    };
    
    const prices = basePrices[planType];
    const popularityScore = Math.random() * 100; // 实际中应该从分析数据获取
    
    const recommendations = [];
    const warnings = [];
    
    // 生成推荐和警告
    if (totalBenefits < 3) {
      warnings.push('权益配置较少，建议增加更多权益项目');
    }
    
    if (planType === VipPlanType.Enterprise && totalBenefits < 8) {
      recommendations.push('企业版建议配置更多高级权益');
    }
    
    if (configurations.some(c => c.benefitType === VipBenefitType.CustomRouteQuota.toString())) {
      recommendations.push('包含自定义路由配额，有助于提升用户体验');
    }
    
    return {
      planType,
      totalBenefits,
      estimatedValue,
      monthlyPrice: prices.monthly,
      yearlyPrice: prices.yearly,
      popularityScore,
      recommendations,
      warnings
    };
  }
}

const vipConfigService = new VipConfigService();
export default vipConfigService;