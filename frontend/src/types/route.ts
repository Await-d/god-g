/**
 * 自定义路由目标类型枚举
 */
export enum CustomRouteTargetType {
    /**
     * 文字
     */
    Text = 0,

    /**
     * 图片
     */
    Image = 1,

    /**
     * 音乐
     */
    Music = 2,

    /**
     * 视频
     */
    Video = 3,

    /**
     * 外部URL 
     */
    ExternalUrl = 4,
}

/**
 * 自定义路由响应类型枚举
 */
export enum CustomRouteResponseType {
    /**
     * 图片
     */
    Image = 0,

    /**
     * 文本
     */
    Text = 1,

    /**
     * 视频
     */
    Video = 2,

    /**
     * 音频
     */
    Audio = 3,

    /**
     * JSON
     */
    Json = 4,

    /**
     * 文件流
     */
    FileStream = 5,

    /**
     * HTML
     */
    Html = 6,

    /**
     * XML
     */
    Xml = 7,
}

/**
 * 路由参数类型
 */
export interface RouteParameter {
    /**
     * 参数名称
     */
    name: string;

    /**
     * 参数类型
     */
    type: number;

    /**
     * 默认值
     */
    defaultValue?: string;

    /**
     * 是否必需
     */
    isRequired: boolean;

    /**
     * 验证规则
     */
    validationRule?: string;

    /**
     * 描述
     */
    description?: string;

    /**
     * 排序顺序
     */
    sortOrder?: number;
}

/**
 * 路由过滤器
 */
export interface RouteFilter {
    /**
     * 文件类型过滤器
     */
    fileTypeFilter?: string;

    /**
     * 文件名过滤器
     */
    fileNameFilter?: string;

    /**
     * 标签过滤器
     */
    tagFilter?: string;

    /**
     * 最小大小
     */
    minSize?: number;

    /**
     * 最大大小
     */
    maxSize?: number;

    /**
     * 最小创建时间
     */
    minCreatedAt?: string;

    /**
     * 最大创建时间
     */
    maxCreatedAt?: string;

    /**
     * 最大结果数
     */
    maxResults?: number;

    /**
     * 排序字段
     */
    orderBy?: string;

    /**
     * 是否升序
     */
    isAscending?: boolean;
}

/**
 * 路由响应策略
 */
export interface RouteResponseStrategy {
    /**
     * 选择策略
     */
    selectionStrategy?: string;

    /**
     * 确保不同
     */
    ensureDistinct?: boolean;

    /**
     * 使用加权随机
     */
    useWeightedRandom?: boolean;

    /**
     * 权重字段
     */
    weightField?: string;

    /**
     * 轮换间隔秒数
     */
    rotationIntervalSeconds?: number;

    /**
     * 缓存持续时间（秒）
     */
    cacheDurationSeconds?: number;

    /**
     * 缓存键
     */
    cacheKey?: string;

    /**
     * 支持分页
     */
    supportPagination?: boolean;

    /**
     * 默认页面大小
     */
    defaultPageSize?: number;

    /**
     * 使用基于流行度
     */
    usePopularityBased?: boolean;

    /**
     * 流行度字段
     */
    popularityField?: string;

    /**
     * 时间特定规则
     */
    timeSpecificRules?: string;

    /**
     * 使用季节性规则
     */
    useSeasonalRules?: boolean;

    /**
     * 季节性规则配置
     */
    seasonalRulesConfig?: string;

    /**
     * 会话粘性
     */
    sessionSticky?: boolean;

    /**
     * 用户粘性
     */
    userSticky?: boolean;
}

/**
 * 路由模型
 */
export interface Route {
    /**
     * ID
     */
    id: string;

    /**
     * 名称
     */
    name: string;

    /**
     * 路径
     */
    path: string;

    /**
     * 响应类型
     */
    responseType: CustomRouteResponseType;

    /**
     * 目标类型
     */
    targetType: CustomRouteTargetType;

    /**
     * 目标分类ID
     */
    categoryId?: string;

    /**
     * 目标URL
     */
    targetUrl?: string;

    /**
     * 内容
     */
    content?: string;

    /**
     * 是否随机
     */
    isRandom?: boolean;

    /**
     * 缓存秒数
     */
    cacheSeconds?: number;

    /**
     * 访问控制
     */
    accessControl?: number;

    /**
     * 访问密码
     */
    accessPassword?: string;

    /**
     * 访问限制
     */
    accessLimit?: number;

    /**
     * 响应模板
     */
    responseTemplate?: string;

    /**
     * 是否活跃
     */
    isActive: boolean;

    /**
     * 参数列表
     */
    parameters?: RouteParameter[];

    /**
     * 过滤器
     */
    filter?: RouteFilter;

    /**
     * 响应策略
     */
    responseStrategy?: RouteResponseStrategy;

    /**
     * 创建时间
     */
    createdAt: string;

    /**
     * 更新时间
     */
    updatedAt?: string;

    /**
     * 创建者ID
     */
    createdBy: string;

    /**
     * 最后修改者ID
     */
    lastModifiedBy?: string;
}

/**
 * 创建路由请求
 */
export interface CreateRouteRequest {
    /**
     * 名称
     */
    name: string;

    /**
     * 路径
     */
    path: string;

    /**
     * 响应类型
     */
    responseType: CustomRouteResponseType;

    /**
     * 目标类型
     */
    targetType: CustomRouteTargetType;

    /**
     * 目标分类ID
     */
    categoryId?: string;

    /**
     * 目标URL
     */
    targetUrl?: string;

    /**
     * 内容
     */
    content?: string;

    /**
     * 是否随机
     */
    isRandom?: boolean;

    /**
     * 缓存秒数
     */
    cacheSeconds?: number;

    /**
     * 访问控制
     */
    accessControl?: number;

    /**
     * 访问密码
     */
    accessPassword?: string;

    /**
     * 访问限制
     */
    accessLimit?: number;

    /**
     * 响应模板
     */
    responseTemplate?: string;

    /**
     * 是否活跃
     */
    isActive: boolean;

    /**
     * 参数列表
     */
    parameters?: RouteParameter[];

    /**
     * 过滤器
     */
    filter?: RouteFilter;

    /**
     * 响应策略
     */
    responseStrategy?: RouteResponseStrategy;
}

/**
 * 更新路由请求
 */
export interface UpdateRouteRequest extends CreateRouteRequest {
    /**
     * ID
     */
    id: string;
}

/**
 * 路由查询参数
 */
export interface RouteQueryParams {
    /**
     * 搜索关键字
     */
    keyword?: string;

    /**
     * 是否活跃
     */
    isActive?: boolean;

    /**
     * 响应类型
     */
    responseType?: CustomRouteResponseType;

    /**
     * 目标类型
     */
    targetType?: CustomRouteTargetType;

    /**
     * 分页参数
     */
    pageIndex?: number;

    /**
     * 页大小
     */
    pageSize?: number;

    /**
     * 排序字段
     */
    orderBy?: string;

    /**
     * 是否升序排序
     */
    isAscending?: boolean;

    /**
     * 访问次数过滤器
     * low: 0-10
     * medium: 11-100
     * high: >100
     */
    accessCountFilter?: 'low' | 'medium' | 'high';
}

/**
 * 路由执行响应
 */
export interface RouteExecuteResponse {
    /**
     * 路由ID
     */
    routeId: string;

    /**
     * 路径
     */
    path: string;

    /**
     * 响应类型
     */
    responseType: number;

    /**
     * 响应类型名称
     */
    responseTypeName: string;

    /**
     * 内容类型
     */
    contentType: string;

    /**
     * 内容
     */
    content: string;

    /**
     * 文件路径
     */
    filePaths: string[];

    /**
     * 重定向URL
     */
    redirectUrl: string;

    /**
     * JSON数据
     */
    jsonData?: any;

    /**
     * 是否来自缓存
     */
    isFromCache: boolean;

    /**
     * 执行时间（毫秒）
     */
    executionTimeMs: number;
}

/**
 * 路由列表项
 */
export interface RouteList {
    /**
     * ID
     */
    id: string;

    /**
     * 名称
     */
    name: string;

    /**
     * 路径
     */
    path: string;

    /**
     * 响应类型
     */
    responseType: CustomRouteResponseType;

    /**
     * 目标类型
     */
    targetType: CustomRouteTargetType;

    /**
     * 是否活跃
     */
    isActive: boolean;

    /**
     * 创建时间
     */
    createdAt: string;

    /**
     * 更新时间
     */
    updatedAt?: string;

    /**
     * 访问次数
     */
    accessCount?: number;
} 