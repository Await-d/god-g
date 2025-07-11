/**
 * 通用响应类型
 */
export interface ApiResponse<T = any> {
    /**
     * 是否成功
     */
    success: boolean;
    /**
     * 状态码
     */
    code: number;
    /**
     * 消息
     */
    message: string;
    /**
     * 数据
     */
    data: T;
}

/**
 * 用户信息
 */
export interface UserInfo {
    /**
     * 用户名
     */
    username: string;
    /**
     * 邮箱
     */
    email: string;
    /**
     * 角色列表
     */
    roles: string[];
}

/**
 * 登录请求
 */
export interface LoginRequest {
    /**
     * 用户名
     */
    username: string;
    /**
     * 密码
     */
    password: string;
}

/**
 * 登录响应
 */
export interface LoginResponse {
    /**
     * 令牌
     */
    token: string;
    /**
     * 用户名
     */
    username: string;
}

/**
 * 注册请求
 */
export interface RegisterRequest {
    /**
     * 用户名
     */
    username: string;
    /**
     * 邮箱
     */
    email: string;
    /**
     * 密码
     */
    password: string;
}

/**
 * 内容项
 */
export interface ContentItem {
    /**
     * ID
     */
    id: string;
    /**
     * 标题
     */
    title: string;
    /**
     * 内容
     */
    content: string;
    /**
     * 作者ID
     */
    authorId: string;
    /**
     * 标签
     */
    tags: string[];
    /**
     * 是否已发布
     */
    isPublished: boolean;
    /**
     * 发布日期
     */
    publishedAt?: string;
    /**
     * 创建日期
     */
    createdAt: string;
    /**
     * 更新日期
     */
    updatedAt?: string;
}

/**
 * 文件信息
 */
export interface FileInfo {
    /**
     * ID
     */
    id: string;
    /**
     * 文件名
     */
    fileName: string;
    /**
     * 文件路径
     */
    filePath: string;
    /**
     * 文件大小（字节）
     */
    fileSize: number;
    /**
     * MIME类型
     */
    mimeType: string;
    /**
     * 上传者ID
     */
    uploaderId: string;
    /**
     * 上传日期
     */
    uploadedAt: string;
}

/**
 * 分页参数
 */
export interface PaginationParams {
    /**
     * 页码
     */
    pageIndex: number;
    /**
     * 每页大小
     */
    pageSize: number;
}

/**
 * 分页响应
 */
export interface PaginatedResponse<T> {
    /**
     * 数据列表
     */
    items: T[];
    /**
     * 总数
     */
    totalCount: number;
    /**
     * 页码
     */
    pageIndex: number;
    /**
     * 每页大小
     */
    pageSize: number;
    /**
     * 总页数
     */
    totalPages: number;
}

/**
 * 主题类型
 */
export type ThemeType = 'light' | 'dark';

/**
 * 主题配置
 */
export interface ThemeConfig {
    /**
     * 主题类型
     */
    type: ThemeType;
    /**
     * 主色调
     */
    primaryColor: string;
    /**
     * 是否紧凑模式
     */
    compact: boolean;
}

// 导出路由相关类型
export * from './route'; 