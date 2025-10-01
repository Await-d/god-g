/**
 * 用户角色定义
 */
export enum UserRole {
    ADMIN = 'admin',        // 管理员
    USER = 'user',          // 普通用户
    GUEST = 'guest'         // 访客
}

/**
 * VIP订阅计划类型
 */
export enum VipPlanType {
    NONE = 0,               // 非VIP
    BASIC = 1,              // 基础版
    STANDARD = 2,           // 标准版
    PREMIUM = 3,            // 高级版
    ULTIMATE = 4            // 旗舰版
}

/**
 * VIP计划名称映射
 */
export const VipPlanNames: Record<VipPlanType, string> = {
    [VipPlanType.NONE]: '非会员',
    [VipPlanType.BASIC]: '基础版',
    [VipPlanType.STANDARD]: '标准版',
    [VipPlanType.PREMIUM]: '高级版',
    [VipPlanType.ULTIMATE]: '旗舰版'
};

/**
 * 权限定义
 */
export enum Permission {
    // 系统管理
    SYSTEM_SETTINGS = 'system:settings',     // 系统设置权限
    DASHBOARD_VIEW = 'dashboard:view',       // 查看仪表盘权限

    // 路由管理
    ROUTE_VIEW = 'route:view',               // 查看路由
    ROUTE_CREATE = 'route:create',           // 创建路由
    ROUTE_EDIT = 'route:edit',               // 编辑路由
    ROUTE_DELETE = 'route:delete',           // 删除路由

    // 监控中心
    MONITOR_VIEW = 'monitor:view',           // 查看监控
    MONITOR_USAGE = 'monitor:usage',         // 查看使用情况
    MONITOR_PERFORMANCE = 'monitor:performance', // 查看性能监控

    // 媒体管理
    MEDIA_VIEW = 'media:view',               // 查看媒体
    MEDIA_UPLOAD = 'media:upload',           // 上传媒体
    MEDIA_EDIT = 'media:edit',               // 编辑媒体
    MEDIA_DELETE = 'media:delete',           // 删除媒体

    // 安全管理
    SECURITY_VIEW = 'security:view',         // 查看安全管理
    SECURITY_MANAGE = 'security:manage',     // 管理安全设置
    SECURITY_AUDIT = 'security:audit',       // 安全审计

    // VIP权益管理
    VIP_VIEW = 'vip:view',                   // 查看VIP权益
    VIP_MANAGE = 'vip:manage',               // 管理VIP权益
    VIP_CONFIG = 'vip:config',               // 配置VIP权益
    VIP_ANALYTICS = 'vip:analytics',         // 查看VIP分析

    // Git认证管理
    GIT_VIEW = 'git:view',                   // 查看Git凭据
    GIT_MANAGE = 'git:manage',               // 管理Git凭据
    GIT_CREATE = 'git:create',               // 创建Git凭据
    GIT_EDIT = 'git:edit',                   // 编辑Git凭据
    GIT_DELETE = 'git:delete',               // 删除Git凭据
    GIT_TEST = 'git:test',                   // 测试Git凭据

    // 激活码管理
    ACTIVATION_VIEW = 'activation:view',     // 查看激活码
    ACTIVATION_MANAGE = 'activation:manage', // 管理激活码
    ACTIVATION_CREATE = 'activation:create', // 创建激活码
    ACTIVATION_DELETE = 'activation:delete', // 删除激活码
    ACTIVATION_EXPORT = 'activation:export', // 导出激活码
    ACTIVATION_ANALYTICS = 'activation:analytics', // 查看激活码分析
    ADMIN_VIEW = 'admin:view',               // 管理员视图权限

}

/**
 * 角色权限映射
 */
export const ROLE_PERMISSIONS: Record<UserRole, Permission[]> = {
    [UserRole.ADMIN]: Object.values(Permission),  // 管理员拥有所有权限

    [UserRole.USER]: [
        Permission.DASHBOARD_VIEW,
        Permission.MONITOR_USAGE,
        Permission.ROUTE_VIEW,
        Permission.ROUTE_CREATE,
        Permission.ROUTE_EDIT,
        Permission.ROUTE_DELETE,
        Permission.MEDIA_VIEW,
        Permission.MEDIA_UPLOAD,
        Permission.MEDIA_EDIT,
        Permission.MEDIA_DELETE,
        Permission.SECURITY_VIEW,
        Permission.GIT_VIEW,
        Permission.GIT_MANAGE,
        Permission.GIT_CREATE,
        Permission.GIT_EDIT,
        Permission.GIT_DELETE,
        Permission.GIT_TEST,
    ],
    [UserRole.GUEST]: [
        Permission.DASHBOARD_VIEW,
        Permission.ROUTE_VIEW,
        Permission.MEDIA_VIEW,
    ]
};

/**
 * 用户信息接口
 */
export interface UserInfo {
    id: string;
    username: string;
    role: UserRole;
    permissions?: Permission[];
    avatar?: string;
    email?: string;
}

// 登录请求参数
export interface LoginRequest {
    Username: string;
    Password: string;
    RememberMe?: boolean;
    CaptchaCode?: string;
    CaptchaId?: string;
}

// 注册请求参数
export interface RegisterRequest {
    username: string;
    email: string;
    password: string;
    confirmPassword: string;
    captchaCode?: string;
    captchaId?: string;
}

// 登录返回结果
export interface LoginResult {
    userId: string;
    username: string;
    avatar?: string;
    accessToken: string;
    refreshToken: string;
    expiresAt: number;
    roles: string[];
}

// 验证码信息
export interface CaptchaInfo {
    captchaId: string;
    captchaImage: string;
    expiresIn: number;
}

// OAuth登录URL请求
export interface OAuthUrlRequest {
    provider: string;
    redirectUrl: string;
    state?: string;
}

// OAuth回调请求
export interface OAuthCallbackRequest {
    provider: string;
    code: string;
    state?: string;
}

// 重置密码请求
export interface ResetPasswordRequest {
    userId: string;
    token: string;
    newPassword: string;
    confirmPassword: string;
}

// 修改密码请求
export interface ChangePasswordRequest {
    oldPassword: string;
    newPassword: string;
    confirmPassword: string;
}

// 忘记密码请求
export interface ForgotPasswordRequest {
    email: string;
    captchaCode?: string;
    captchaId?: string;
}

// 第三方账户信息
export interface OAuthAccount {
    provider: string;
    providerId: string;
    displayName: string;
    avatarUrl: string;
    bindTime: string;
}

// 绑定第三方账号请求
export interface BindOAuthRequest {
    provider: string;
    code: string;
}

// 解绑第三方账号请求
export interface UnbindOAuthRequest {
    provider: string;
}

// 认证提供商类型
export interface AuthProvider {
    id: string;
    type: string;
    name: string;
    enabled: boolean;
    clientId: string;
    clientSecret: string;
    redirectUri: string;
    scope: string[];
    iconUrl?: string;
    color?: string;
    order: number;
    autoRegister: boolean;
    defaultRole: string;
    config: Record<string, any>;
    createdAt?: string;
    updatedAt?: string;
}
