import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';

// 媒体文件类型定义
export interface MediaFile {
    id: string;
    userId: string;
    fileName: string;
    filePath: string;
    fileType: string;
    sizeInMB: number;
    description: string;
    isActive: boolean;
    url: string;
    tags: string;
    createdAt: string;
    updatedAt: string;
}

// 媒体分类类型定义
export interface MediaCategory {
    id: string;
    name: string;
    description: string;
    sortOrder: number;
    parentId: string | null;
    path: string;
    level: number;
    isActive: boolean;
    createdAt: string;
    updatedAt: string;
    children?: MediaCategory[];
}

// 媒体项类型定义
export interface MediaItem {
    id: string;
    name: string;
    description: string;
    type: string;
    contentPath: string;
    mimeType: string;
    fileSize: number;
    isActive: boolean;
    sourceType: string;
    sourceId: string;
    createdAt: string;
    updatedAt: string | null;
}

// 媒体文件查询参数
export interface MediaFileQueryParams {
    pageIndex: number;
    pageSize: number;
    fileType?: string;
    keyword?: string;
    onlyActive?: boolean;
}

// 媒体文件上传参数
export interface MediaFileUploadParams {
    file: File;
    fileName: string;
    description?: string;
}

// 媒体文件更新参数
export interface MediaFileUpdateParams {
    fileName?: string;
    description?: string;
    isActive?: boolean;
}

// 分类创建参数
export interface CategoryCreateParams {
    name: string;
    description: string;
    parentId?: string | null;
    sortOrder: number;
}

// 分类更新参数
export interface CategoryUpdateParams {
    name?: string;
    description?: string;
    sortOrder?: number;
}

// 分类移动参数
export interface CategoryMoveParams {
    parentId: string | null;
}

// 媒体项与分类关联参数
export interface MediaItemCategoryParams {
    mediaItemId: string;
    categoryId: string;
    sortOrder?: number;
}

// ----- 媒体文件服务 -----

/**
 * 获取媒体文件列表
 * @param params 查询参数
 */
export const getMediaFiles = async (params: MediaFileQueryParams): Promise<PaginatedData<MediaFile> | null> => {
    return await get<PaginatedData<MediaFile>>('/api/mediafile', params);
};

/**
 * 获取指定媒体文件
 * @param id 媒体文件ID
 */
export const getMediaFileById = async (id: string): Promise<MediaFile | null> => {
    return await get<MediaFile>(`/api/mediafile/${id}`);
};

/**
 * 上传媒体文件
 * @param params 上传参数
 */
export const uploadMediaFile = async (params: MediaFileUploadParams): Promise<MediaFile | null> => {
    const formData = new FormData();
    formData.append('file', params.file);
    formData.append('fileName', params.fileName);
    if (params.description) {
        formData.append('description', params.description);
    }

    return await post<MediaFile>('/api/mediafile', formData, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
};

/**
 * 更新媒体文件
 * @param id 媒体文件ID
 * @param params 更新参数
 */
export const updateMediaFile = async (id: string, params: MediaFileUpdateParams): Promise<MediaFile | null> => {
    return await put<MediaFile>(`/api/mediafile/${id}`, params);
};

/**
 * 删除媒体文件
 * @param id 媒体文件ID
 */
export const deleteMediaFile = async (id: string): Promise<boolean> => {
    const result = await del<any>(`/api/mediafile/${id}`);
    return result !== null;
};

/**
 * 按类型获取媒体文件
 * @param fileType 文件类型
 */
export const getMediaFilesByType = async (fileType: string): Promise<MediaFile[] | null> => {
    return await get<MediaFile[]>(`/api/mediafile/type/${fileType}`);
};

/**
 * 获取存储使用情况
 */
export const getStorageUsage = async (): Promise<{ used: number, total: number } | null> => {
    return await get<{ used: number, total: number }>('/api/mediafile/usage');
};

// ----- 媒体分类服务 -----

/**
 * 获取分类树
 */
export const getCategoryTree = async (): Promise<MediaCategory[] | null> => {
    return await get<MediaCategory[]>('/api/mediacategory/tree');
};

/**
 * 获取根分类
 */
export const getRootCategories = async (): Promise<MediaCategory[] | null> => {
    return await get<MediaCategory[]>('/api/mediacategory/root');
};

/**
 * 获取子分类
 * @param parentId 父分类ID
 */
export const getChildCategories = async (parentId: string): Promise<MediaCategory[] | null> => {
    return await get<MediaCategory[]>(`/api/mediacategory/children/${parentId}`);
};

/**
 * 获取指定分类
 * @param id 分类ID
 */
export const getCategoryById = async (id: string): Promise<MediaCategory | null> => {
    return await get<MediaCategory>(`/api/mediacategory/${id}`);
};

/**
 * 创建分类
 * @param params 创建参数
 */
export const createCategory = async (params: CategoryCreateParams): Promise<MediaCategory | null> => {
    return await post<MediaCategory>('/api/mediacategory', params);
};

/**
 * 更新分类
 * @param id 分类ID
 * @param params 更新参数
 */
export const updateCategory = async (id: string, params: CategoryUpdateParams): Promise<MediaCategory | null> => {
    return await put<MediaCategory>(`/api/mediacategory/${id}`, params);
};

/**
 * 移动分类
 * @param id 分类ID
 * @param params 移动参数
 */
export const moveCategory = async (id: string, params: CategoryMoveParams): Promise<MediaCategory | null> => {
    return await put<MediaCategory>(`/api/mediacategory/${id}/move`, params);
};

/**
 * 删除分类
 * @param id 分类ID
 */
export const deleteCategory = async (id: string): Promise<boolean> => {
    const result = await del<any>(`/api/mediacategory/${id}`);
    return result !== null;
};

/**
 * 激活分类
 * @param id 分类ID
 */
export const activateCategory = async (id: string): Promise<MediaCategory | null> => {
    return await put<MediaCategory>(`/api/mediacategory/${id}/activate`, {});
};

/**
 * 停用分类
 * @param id 分类ID
 */
export const deactivateCategory = async (id: string): Promise<MediaCategory | null> => {
    return await put<MediaCategory>(`/api/mediacategory/${id}/deactivate`, {});
};

/**
 * 获取媒体项所属的分类
 * @param mediaItemId 媒体项ID
 */
export const getCategoriesByMediaItem = async (mediaItemId: string): Promise<MediaCategory[] | null> => {
    return await get<MediaCategory[]>(`/api/mediacategory/bymediaitem/${mediaItemId}`);
};

/**
 * 获取分类下的媒体项
 * @param categoryId 分类ID
 * @param includeSubcategories 是否包含子分类的媒体项
 */
export const getMediaItemsByCategory = async (
    categoryId: string,
    includeSubcategories: boolean = false
): Promise<MediaItem[] | null> => {
    return await get<MediaItem[]>(`/api/mediacategory/${categoryId}/mediaitems`, { includeSubcategories });
};

/**
 * 将媒体项添加到分类
 * @param params 媒体项与分类关联参数
 */
export const addMediaItemToCategory = async (params: MediaItemCategoryParams): Promise<boolean> => {
    const result = await post<any>('/api/mediacategory/addmediaitem', params);
    return result !== null;
};

/**
 * 从分类中移除媒体项
 * @param params 媒体项与分类关联参数
 */
export const removeMediaItemFromCategory = async (params: MediaItemCategoryParams): Promise<boolean> => {
    const result = await post<any>('/api/mediacategory/removemediaitem', params);
    return result !== null;
}; 