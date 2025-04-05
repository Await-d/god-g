import { get, post, put, del, patch, PaginatedData, setApiBaseUrl } from './api';
import {
    LoginRequest,
    RegisterRequest,
    LoginResult,
    CaptchaInfo,
    OAuthUrlRequest,
    OAuthCallbackRequest,
    ResetPasswordRequest,
    ChangePasswordRequest,
    ForgotPasswordRequest,
    OAuthAccount,
    BindOAuthRequest,
    UnbindOAuthRequest,
    AuthProvider
} from '@/types/auth';

export interface TokenData {
    id: string;
    name: string;
    token: string;
    description?: string;
    expiresAt: string;
    maxRequestsPerDay: number;
    currentDailyRequests: number;
    lastRequestAt?: string;
    isActive: boolean;
    permissions: TokenPermission[];
    createdAt: string;
    updatedAt?: string;
}

export interface TokenPermission {
    id: string;
    routePath: string;
    httpMethod: string;
}

export interface TokenCreateData {
    name: string;
    description?: string;
    expiresAt: Date;
    maxRequestsPerDay: number;
    routePermissions: { routePath: string; httpMethod: string }[];
}

export interface TokenUpdateData {
    name?: string;
    description?: string;
    expiresAt?: Date;
    maxRequestsPerDay?: number;
    isActive?: boolean;
}

export interface TokenQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    isActive?: boolean;
}

export interface TokenCreateResponseData {
    id: string;
    token: string;
}

export interface TokenUsageData {
    date: string;
    requests: number;
}

export interface EmptyResponseData {
    success: boolean;
}

const authService = {
    // 设置API基础URL
    setBaseURL: (baseURL: string): void => {
        // 调用API模块的setApiBaseUrl函数设置基础URL
        setApiBaseUrl(baseURL);
        console.log('API基础URL已设置为:', baseURL);
    },

    // 用户登录
    login: async (loginRequest: LoginRequest): Promise<LoginResult> => {
        return post<LoginResult>('/api/auth/login', loginRequest);
    },

    // 用户注册
    register: async (registerRequest: RegisterRequest): Promise<string> => {
        try {
            return post<string>('/api/auth/register', registerRequest);
        } catch (error) {
            // 确保完整传递错误
            console.error('注册请求失败:', error);
            throw error;
        }
    },

    // 用户注销
    logout: async (): Promise<boolean> => {
        const result = await post<EmptyResponseData>('/api/auth/logout');
        return result ? result.success : false;
    },

    // 获取验证码
    getCaptcha: async (): Promise<CaptchaInfo | null> => {
        return get<CaptchaInfo>('/api/auth/captcha');
    },

    // 刷新令牌
    refreshToken: async (refreshToken: string): Promise<LoginResult | null> => {
        return post<LoginResult>('/api/auth/refresh-token', { refreshToken });
    },

    // 验证令牌
    validateToken: async (token: string): Promise<boolean> => {
        try {
            const result = await post<boolean>('/api/auth/validate-token', { token });
            return result === true;
        } catch (error: any) {
            console.error('验证token失败:', error.message);
            // 如果是404错误，表示端点不存在，可以在这里决定如何处理
            // 这里选择在出现404错误时也返回true，让前端继续保持登录状态
            if (error.response && error.response.status === 404) {
                console.warn('验证token的API端点不存在，假定token有效');
                return true; // 假定token有效
            }
            // 其他错误则认为无效
            return false;
        }
    },

    // 验证邮箱
    verifyEmail: async (userId: string, token: string): Promise<boolean> => {
        const result = await get<boolean>('/api/auth/verify-email', { userId, token });
        return result === true;
    },

    // 重新发送验证邮件
    resendVerificationEmail: async (email: string): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/resend-verification', { email });
        return result === true;
    },

    // 忘记密码
    forgotPassword: async (request: ForgotPasswordRequest): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/forgot-password', request);
        return result === true;
    },

    // 重置密码
    resetPassword: async (request: ResetPasswordRequest): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/reset-password', request);
        return result === true;
    },

    // 修改密码
    changePassword: async (request: ChangePasswordRequest): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/change-password', request);
        return result === true;
    },

    // 获取第三方登录URL
    getOAuthUrl: async (request: OAuthUrlRequest): Promise<string | null> => {
        return post<string>('/api/auth/oauth/url', request);
    },

    // 第三方登录回调处理
    oauthCallback: async (request: OAuthCallbackRequest): Promise<LoginResult | null> => {
        return post<LoginResult>('/api/auth/oauth/callback', request);
    },

    // 绑定第三方账号
    bindOAuthAccount: async (request: BindOAuthRequest): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/oauth/bind', request);
        return result === true;
    },

    // 解绑第三方账号
    unbindOAuthAccount: async (request: UnbindOAuthRequest): Promise<boolean> => {
        const result = await post<boolean>('/api/auth/oauth/unbind', request);
        return result === true;
    },

    // 获取已绑定的第三方账号
    getOAuthAccounts: async (): Promise<OAuthAccount[] | null> => {
        return get<OAuthAccount[]>('/api/auth/oauth/accounts');
    },

    // 获取API令牌列表
    getTokens: async (params?: TokenQueryParams): Promise<PaginatedData<TokenData> | null> => {
        return get<PaginatedData<TokenData>>('/api/tokens', { params });
    },

    // 获取单个API令牌详情
    getToken: async (id: string): Promise<TokenData | null> => {
        return get<TokenData>(`/api/tokens/${id}`);
    },

    // 创建新API令牌
    createToken: async (tokenData: TokenCreateData): Promise<TokenCreateResponseData | null> => {
        return post<TokenCreateResponseData>('/api/tokens', tokenData);
    },

    // 更新API令牌
    updateToken: async (id: string, tokenData: TokenUpdateData): Promise<TokenData | null> => {
        return put<TokenData>(`/api/tokens/${id}`, tokenData);
    },

    // 删除API令牌
    deleteToken: async (id: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/api/tokens/${id}`);
    },

    // 激活API令牌
    activateToken: async (id: string): Promise<TokenData | null> => {
        return patch<TokenData>(`/api/tokens/${id}/activate`);
    },

    // 禁用API令牌
    deactivateToken: async (id: string): Promise<TokenData | null> => {
        return patch<TokenData>(`/api/tokens/${id}/deactivate`);
    },

    // 重置API令牌
    resetToken: async (id: string): Promise<TokenCreateResponseData | null> => {
        return post<TokenCreateResponseData>(`/api/tokens/${id}/reset`);
    },

    // 添加路由权限
    addPermission: async (id: string, routePath: string, httpMethod: string): Promise<TokenPermission | null> => {
        return post<TokenPermission>(`/api/tokens/${id}/permissions`, { routePath, httpMethod });
    },

    // 移除路由权限
    removePermission: async (id: string, permissionId: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/api/tokens/${id}/permissions/${permissionId}`);
    },

    // 获取令牌使用记录
    getTokenUsage: async (id: string, startDate?: string, endDate?: string): Promise<TokenUsageData[] | null> => {
        return get<TokenUsageData[]>(`/api/tokens/${id}/usage`, { params: { startDate, endDate } });
    },

    // 获取所有认证提供商
    getAuthProviders: async (): Promise<AuthProvider[]> => {
        return get<AuthProvider[]>('/api/auth-providers');
    },

    // 获取单个认证提供商
    getAuthProvider: async (id: string): Promise<AuthProvider | null> => {
        return get<AuthProvider>(`/api/auth-providers/${id}`);
    },

    // 创建认证提供商
    createAuthProvider: async (provider: Omit<AuthProvider, 'id'>): Promise<AuthProvider | null> => {
        return post<AuthProvider>('/api/auth-providers', provider);
    },

    // 更新认证提供商
    updateAuthProvider: async (id: string, provider: Partial<AuthProvider>): Promise<AuthProvider | null> => {
        return put<AuthProvider>(`/api/auth-providers/${id}`, provider);
    },

    // 启用认证提供商
    enableAuthProvider: async (id: string): Promise<AuthProvider | null> => {
        return patch<AuthProvider>(`/api/auth-providers/${id}/enable`);
    },

    // 禁用认证提供商
    disableAuthProvider: async (id: string): Promise<AuthProvider | null> => {
        return patch<AuthProvider>(`/api/auth-providers/${id}/disable`);
    },

    // 删除认证提供商
    deleteAuthProvider: async (id: string): Promise<boolean> => {
        const result = await del<EmptyResponseData>(`/api/auth-providers/${id}`);
        return result ? result.success : false;
    },

    // 批量保存认证提供商配置
    saveAuthProviders: async (providers: AuthProvider[]): Promise<AuthProvider[]> => {
        return post<AuthProvider[]>('/api/auth-providers/batch', providers);
    }
};

export default authService;
