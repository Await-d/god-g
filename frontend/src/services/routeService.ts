import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';
import {
    Route,
    RouteList,
    CreateRouteRequest,
    UpdateRouteRequest,
    RouteQueryParams,
    RouteExecuteResponse,
    CustomRouteTargetType
} from '@/types/route';
import mediaCategoryService from './mediaCategoryService';

const baseUrl = '/api/routes';

// 定义分页请求接口
interface PageRequest {
    page?: number;
    pageSize?: number;
}

/**
 * 路由服务
 */
const routeService = {
    /**
     * 获取路由列表
     * @param params 查询参数
     * @returns 路由列表
     */
    getRoutes: async (params?: PageRequest & { name?: string }): Promise<PaginatedData<RouteList>> => {
        try {
            // 使用POST方法获取列表数据，避免405错误
            // 直接传递page和pageSize参数，避免嵌套结构
            const queryParams = {
                page: params?.page || 1,
                pageSize: params?.pageSize || 10,
                name: params?.name
            };

            return await post<PaginatedData<RouteList>>(`${baseUrl}/list`, queryParams);
        } catch (error) {
            console.error('获取路由列表失败:', error);
            throw error;
        }
    },

    /**
     * 根据ID获取路由
     * @param id 路由ID
     * @returns 路由详情
     */
    getRouteById: async (id: string): Promise<Route> => {
        try {
            return await get<Route>(`${baseUrl}/${id}`);
        } catch (error) {
            console.error('获取路由详情失败:', error);
            throw error;
        }
    },

    /**
     * 创建路由
     * @param route 路由信息
     * @returns 创建的路由
     */
    createRoute: async (route: CreateRouteRequest): Promise<Route> => {
        // 根据目标类型处理数据
        const processedData = processRouteData(route);

        try {
            return await post<Route>(baseUrl, processedData);
        } catch (error) {
            console.error('创建路由失败:', error);
            throw error;
        }
    },

    /**
     * 更新路由
     * @param route 路由信息
     * @returns 更新后的路由
     */
    updateRoute: async (route: UpdateRouteRequest): Promise<Route> => {
        // 根据目标类型处理数据
        const processedData = processRouteData(route);

        try {
            return await put<Route>(`${baseUrl}/${route.id}`, processedData);
        } catch (error) {
            console.error('更新路由失败:', error);
            throw error;
        }
    },

    /**
     * 删除路由
     * @param id 路由ID
     * @returns 是否成功
     */
    deleteRoute: async (id: string): Promise<boolean> => {
        try {
            await del(`${baseUrl}/${id}`);
            return true;
        } catch (error) {
            console.error('删除路由失败:', error);
            throw error;
        }
    },

    /**
     * 执行路由
     * @param path 路由路径
     * @param params 参数
     * @param password 访问密码
     * @returns 执行结果
     */
    executeRoute: async (path: string, params?: Record<string, string>, password?: string): Promise<RouteExecuteResponse | null> => {
        return post<RouteExecuteResponse>('/api/routes/execute', { path, parameters: params, accessPassword: password });
    },

    /**
     * 检查路由路径是否存在
     * @param path 路由路径
     * @param excludeId 排除的路由ID
     * @returns 是否存在
     */
    checkPathExists: async (path: string, excludeId?: string): Promise<boolean> => {
        try {
            // 构建查询字符串，不使用params对象
            let url = `${baseUrl}/check-path?path=${encodeURIComponent(path)}`;
            if (excludeId) {
                url += `&excludeId=${encodeURIComponent(excludeId)}`;
            }

            // 直接使用URL，不传递params对象
            const result = await get<{ exists: boolean }>(url);
            return result.exists;
        } catch (error) {
            console.error('检查路径是否存在失败:', error);
            throw error;
        }
    },

    /**
     * 切换路由活跃状态
     * @param id 路由ID
     * @param isActive 是否活跃
     * @returns 是否成功
     */
    toggleRouteActive: async (id: string, isActive: boolean): Promise<boolean> => {
        return put<boolean>(`${baseUrl}/${id}/active`, { isActive });
    },

    /**
     * 获取媒体分类列表
     * @returns 媒体分类列表
     */
    getMediaCategories: async (): Promise<{ id: string, name: string }[] | null> => {
        try {
            // 使用mediaCategoryService中的getRootCategories方法
            const categories = await mediaCategoryService.getRootCategories();
            if (!categories) return null;

            // 转换格式，只返回id和name字段
            return categories.map(c => ({
                id: c.id,
                name: c.name
            }));
        } catch (error) {
            console.error('获取媒体分类失败:', error);
            return null;
        }
    },

    /**
     * 获取媒体文件列表
     * @param categoryId 分类ID
     * @returns 媒体文件列表
     */
    getMediaFiles: async (categoryId: string): Promise<{ id: string, name: string, fileType: string }[] | null> => {
        try {
            // 使用mediaCategoryService中的getMediaItemsByCategory方法
            const mediaItems = await mediaCategoryService.getMediaItemsByCategory(categoryId);
            if (!mediaItems) return null;

            // 转换格式，返回需要的字段
            return mediaItems.map(item => ({
                id: item.id,
                name: item.name,
                fileType: item.mimeType
            }));
        } catch (error) {
            console.error('获取媒体文件失败:', error);
            return null;
        }
    },

    /**
     * 根据目标类型获取可用选项
     * @param targetType 目标类型
     * @returns 可用选项
     */
    getTargetOptions: async (targetType: CustomRouteTargetType): Promise<{ id: string, name: string, [key: string]: any }[] | null> => {
        switch (targetType) {
            case CustomRouteTargetType.Text:
                return routeService.getMediaCategories();
            case CustomRouteTargetType.Image:
                // 需要先选择分类，然后再获取文件
                return [];
            case CustomRouteTargetType.Music:
            case CustomRouteTargetType.Video:
            case CustomRouteTargetType.ExternalUrl:
            default:
                return [];
        }
    }
};

/**
 * 根据目标类型处理路由数据
 * @param data 路由数据
 * @returns 处理后的数据
 */
const processRouteData = (data: CreateRouteRequest | UpdateRouteRequest) => {
    const processedData = { ...data };

    // 根据目标类型清理不需要的字段
    switch (processedData.targetType) {
        case CustomRouteTargetType.Text:
            // 文本类型，清除targetUrl字段
            delete processedData.targetUrl;
            break;

        case CustomRouteTargetType.ExternalUrl:
            // 外部URL类型，清除content字段
            delete processedData.content;
            break;

        case CustomRouteTargetType.Image:
        case CustomRouteTargetType.Music:
        case CustomRouteTargetType.Video:
            // 媒体类型，清除content和targetUrl字段
            delete processedData.content;
            delete processedData.targetUrl;
            break;

        default:
            break;
    }

    return processedData;
};

export default routeService; 