import { get, post, put, del, ApiResponse } from './api';

export interface MediaCategoryDto {
    id: string;
    name: string;
    description: string;
    fileCount: number;
    sortOrder: number;
    parentId: string | null;
    path: string;
    level: number;
    isActive: boolean;
    createdAt: string;
    updatedAt: string;
    childCount?: number;
    children?: MediaCategoryDto[];
    userId: string;
}

export interface MediaItemDto {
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
    updatedAt: string;
}

export interface MediaCategoryCreateRequest {
    name: string;
    description: string;
    parentId: string | null;
    sortOrder: number;
}

export interface MediaCategoryUpdateRequest {
    name: string;
    description: string;
    sortOrder: number;
}

export interface MediaCategoryMoveRequest {
    parentId: string | null;
}

export interface MediaItemCategoryRequest {
    mediaItemId: string;
    categoryId: string;
    sortOrder?: number;
}

const mediaCategoryService = {
    // 获取分类树
    getCategoryTree: async (): Promise<MediaCategoryDto[] | null> => {
        return get<MediaCategoryDto[]>('/api/mediacategory/tree');
    },

    // 获取根分类
    getRootCategories: async (): Promise<MediaCategoryDto[] | null> => {
        return get<MediaCategoryDto[]>('/api/mediacategory/root');
    },

    // 获取子分类
    getChildCategories: async (parentId: string): Promise<MediaCategoryDto[] | null> => {
        return get<MediaCategoryDto[]>(`/api/mediacategory/children/${parentId}`);
    },

    // 获取指定分类
    getCategory: async (id: string): Promise<MediaCategoryDto | null> => {
        return get<MediaCategoryDto>(`/api/mediacategory/${id}`);
    },

    // 创建分类
    createCategory: async (data: MediaCategoryCreateRequest): Promise<MediaCategoryDto | null> => {
        return post<MediaCategoryDto>('/api/mediacategory', data);
    },

    // 更新分类
    updateCategory: async (id: string, data: MediaCategoryUpdateRequest): Promise<MediaCategoryDto | null> => {
        return put<MediaCategoryDto>(`/api/mediacategory/${id}`, data);
    },

    // 移动分类
    moveCategory: async (id: string, data: MediaCategoryMoveRequest): Promise<MediaCategoryDto | null> => {
        return put<MediaCategoryDto>(`/api/mediacategory/${id}/move`, data);
    },

    // 删除分类
    deleteCategory: async (id: string): Promise<boolean> => {
        const result = await del<ApiResponse>(`/api/mediacategory/${id}`);
        return result?.success || false;
    },

    // 激活分类
    activateCategory: async (id: string): Promise<MediaCategoryDto | null> => {
        return put<MediaCategoryDto>(`/api/mediacategory/${id}/activate`, {});
    },

    // 停用分类
    deactivateCategory: async (id: string): Promise<MediaCategoryDto | null> => {
        return put<MediaCategoryDto>(`/api/mediacategory/${id}/deactivate`, {});
    },

    // 获取媒体项所属的分类
    getCategoriesByMediaItem: async (mediaItemId: string): Promise<MediaCategoryDto[] | null> => {
        return get<MediaCategoryDto[]>(`/api/mediacategory/bymediaitem/${mediaItemId}`);
    },

    // 获取分类下的媒体项
    getMediaItemsByCategory: async (categoryId: string, includeSubcategories: boolean = false): Promise<MediaItemDto[] | null> => {
        return get<MediaItemDto[]>(`/api/mediacategory/${categoryId}/mediaitems`, { includeSubcategories });
    },

    // 将媒体项添加到分类
    addMediaItemToCategory: async (data: MediaItemCategoryRequest): Promise<boolean> => {
        const result = await post<ApiResponse>('/api/mediacategory/addmediaitem', data);
        return result?.success || false;
    },

    // 从分类中移除媒体项
    removeMediaItemFromCategory: async (data: MediaItemCategoryRequest): Promise<boolean> => {
        const result = await post<ApiResponse>('/api/mediacategory/removemediaitem', data);
        return result?.success || false;
    }
};

export default mediaCategoryService; 