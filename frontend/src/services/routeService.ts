import { get, post, put, del, ApiResponse, PaginatedData } from './api';

// 路由模型接口
export interface RouteDto {
    id: string;
    name: string;
    path: string;
    responseType: string;
    targetType: string;
    categoryId?: string;
    targetUrl?: string;
    content?: string;
    isRandom: boolean;
    cacheSeconds?: number;
    accessControl?: string;
    accessPassword?: string;
    accessLimit?: number;
    responseTemplate?: string;
    isActive: boolean;
    createdAt: string;
    updatedAt: string;
    createdBy: string;
    parameters?: RouteParameterDto[];
    filter?: RouteFilterDto;
    responseStrategy?: RouteResponseStrategyDto;
}

// 路由参数接口
export interface RouteParameterDto {
    id?: string;
    routeId?: string;
    name: string;
    type: string;
    defaultValue?: string;
    isRequired: boolean;
    validationRule?: string;
    description?: string;
    sortOrder?: number;
}

// 路由过滤器接口
export interface RouteFilterDto {
    id?: string;
    routeId?: string;
    fileTypeFilter?: string;
    fileNameFilter?: string;
    tagFilter?: string;
    minSize?: number;
    maxSize?: number;
    minCreatedAt?: string;
    maxCreatedAt?: string;
    maxResults?: number;
    orderBy?: string;
    isAscending?: boolean;
}

// 路由响应策略接口
export interface RouteResponseStrategyDto {
    id?: string;
    routeId?: string;
    selectionStrategy?: string;
    ensureDistinct?: boolean;
    useWeightedRandom?: boolean;
    weightField?: string;
    rotationIntervalSeconds?: number;
    cacheDurationSeconds?: number;
    cacheKey?: string;
    supportPagination?: boolean;
    defaultPageSize?: number;
    usePopularityBased?: boolean;
    popularityField?: string;
    timeSpecificRules?: string;
    useSeasonalRules?: boolean;
    seasonalRulesConfig?: string;
    sessionSticky?: boolean;
    userSticky?: boolean;
}

// 创建路由请求
export interface CreateRouteRequest {
    name: string;
    path: string;
    responseType: string;
    targetType: string;
    categoryId?: string;
    targetUrl?: string;
    content?: string;
    isRandom: boolean;
    cacheSeconds?: number;
    accessControl?: string;
    accessPassword?: string;
    accessLimit?: number;
    responseTemplate?: string;
    isActive: boolean;
    parameters?: RouteParameterDto[];
    filter?: RouteFilterDto;
    responseStrategy?: RouteResponseStrategyDto;
}

// 更新路由请求
export interface UpdateRouteRequest extends CreateRouteRequest {
    id: string;
}

// 查询参数
export interface RouteQueryParams {
    page?: number;
    pageSize?: number;
    searchTerm?: string;
    responseType?: string;
    targetType?: string;
    categoryId?: string;
    includeInactive?: boolean;
}

/**
 * 获取路由列表
 * @param params 查询参数
 * @returns 分页路由列表
 */
export const getRoutes = (params: RouteQueryParams): Promise<PaginatedData<RouteDto>> => {
    return get<PaginatedData<RouteDto>>('/api/route-management', params);
};

/**
 * 获取当前用户的路由列表
 * @param includeInactive 是否包含未激活的路由
 * @returns 路由列表
 */
export const getMyRoutes = (includeInactive: boolean = false): Promise<RouteDto[]> => {
    return get<RouteDto[]>('/api/route-management/my-routes', { includeInactive });
};

/**
 * 获取路由详情
 * @param id 路由ID
 * @returns 路由详情
 */
export const getRouteById = (id: string): Promise<RouteDto> => {
    return get<RouteDto>(`/api/routes/${id}`);
};

/**
 * 创建路由
 * @param data 路由数据
 * @returns 创建的路由
 */
export const createRoute = (data: CreateRouteRequest): Promise<RouteDto> => {
    return post<RouteDto>('/api/routes', { requestVo: data });
};

/**
 * 更新路由
 * @param id 路由ID
 * @param data 路由数据
 * @returns 更新后的路由
 */
export const updateRoute = (id: string, data: UpdateRouteRequest): Promise<RouteDto> => {
    return put<RouteDto>(`/api/routes/${id}`, { requestVo: data });
};

/**
 * 删除路由
 * @param id 路由ID
 * @returns 删除结果
 */
export const deleteRoute = (id: string): Promise<void> => {
    return del<void>(`/api/routes/${id}`);
};

/**
 * 检查路径是否存在
 * @param path 路由路径
 * @param excludeId 排除的路由ID（编辑时使用）
 * @returns 是否存在
 */
export const checkPathExists = (path: string, excludeId?: string): Promise<boolean> => {
    return get<boolean>('/api/route-management/path-exists', { path, excludeId });
};

/**
 * 执行路由（测试用）
 * @param path 路由路径
 * @param parameters 参数
 * @returns 执行结果
 */
export const executeRoute = (path: string, parameters?: Record<string, string>): Promise<any> => {
    return post<any>('/api/routes/execute', { path, parameters });
};