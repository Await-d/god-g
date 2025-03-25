import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';

export interface MediaFile {
    id: string;
    fileName: string;
    fileSize: number;
    fileType: string;
    mimeType: string;
    url: string;
    thumbnailUrl?: string;
    metadata?: Record<string, any>;
    tags?: string[];
    isPublic: boolean;
    uploadedAt: string;
    uploadedBy?: string;
}

export interface MediaUploadResult {
    id: string;
    fileName: string;
    url: string;
}

export interface MediaQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    fileType?: string;
    tags?: string[];
    isPublic?: boolean;
}

export interface MediaUpdateData {
    fileName?: string;
    tags?: string[];
    metadata?: Record<string, any>;
    isPublic?: boolean;
}

export interface MediaCreateData {
    name: string;
    description?: string;
    file: File;
    sourceType: string;
    tags?: string[];
}

export interface MediaCreateResponseData {
    id: string;
    contentPath: string;
}

export interface MediaBatchUploadResponseData {
    successCount: number;
    failedCount: number;
    items: MediaCreateResponseData[];
}

export interface EmptyResponseData {
    success: boolean;
}

const mediaService = {
    // 获取媒体文件列表
    getMediaFiles: async (params?: MediaQueryParams): Promise<PaginatedData<MediaFile> | null> => {
        return get<PaginatedData<MediaFile>>('/media', params);
    },

    // 获取单个媒体文件详情
    getMediaFile: async (id: string): Promise<MediaFile | null> => {
        return get<MediaFile>(`/media/${id}`);
    },

    // 上传媒体文件
    uploadMediaFile: async (formData: FormData): Promise<MediaUploadResult | null> => {
        return post<MediaUploadResult>('/media/upload', formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
    },

    // 更新媒体文件信息
    updateMediaFile: async (id: string, data: MediaUpdateData): Promise<MediaFile | null> => {
        return put<MediaFile>(`/media/${id}`, data);
    },

    // 删除媒体文件
    deleteMediaFile: async (id: string): Promise<boolean | null> => {
        return del<boolean>(`/media/${id}`);
    },

    // 获取所有标签
    getAllTags: async (): Promise<string[] | null> => {
        return get<string[]>('/media/tags');
    },

    // 公开/私有切换
    toggleVisibility: async (id: string, isPublic: boolean): Promise<MediaFile | null> => {
        return put<MediaFile>(`/media/${id}/visibility`, { isPublic });
    },

    // 批量上传
    bulkUpload: async (formData: FormData): Promise<MediaUploadResult[] | null> => {
        return post<MediaUploadResult[]>('/media/bulk-upload', formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
    },

    // 根据标签获取文件
    getMediaByTag: async (tag: string, params?: MediaQueryParams): Promise<PaginatedData<MediaFile> | null> => {
        return get<PaginatedData<MediaFile>>('/media/by-tag', { ...params, tag });
    },

    // 获取媒体列表
    getMediaItems: async (params?: MediaQueryParams): Promise<PaginatedData<MediaFile> | null> => {
        return get<PaginatedData<MediaFile>>('/media', { params });
    },

    // 上传媒体文件
    uploadMedia: async (mediaData: MediaCreateData): Promise<MediaCreateResponseData | null> => {
        const formData = new FormData();
        formData.append('name', mediaData.name);
        if (mediaData.description) {
            formData.append('description', mediaData.description);
        }
        formData.append('file', mediaData.file);
        formData.append('sourceType', mediaData.sourceType);
        if (mediaData.tags && mediaData.tags.length > 0) {
            mediaData.tags.forEach(tag => {
                formData.append('tags', tag);
            });
        }

        return post<MediaCreateResponseData>('/media', formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
    },

    // 更新媒体信息
    updateMedia: async (id: string, mediaData: MediaUpdateData): Promise<MediaFile | null> => {
        return put<MediaFile>(`/media/${id}`, mediaData);
    },

    // 删除媒体
    deleteMedia: async (id: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/media/${id}`);
    },

    // 激活媒体
    activateMedia: async (id: string): Promise<MediaFile | null> => {
        return patch<MediaFile>(`/media/${id}/activate`);
    },

    // 禁用媒体
    deactivateMedia: async (id: string): Promise<MediaFile | null> => {
        return patch<MediaFile>(`/media/${id}/deactivate`);
    },

    // 添加标签
    addTag: async (id: string, tag: string): Promise<MediaFile | null> => {
        return post<MediaFile>(`/media/${id}/tags`, { tag });
    },

    // 删除标签
    removeTag: async (id: string, tag: string): Promise<MediaFile | null> => {
        return del<MediaFile>(`/media/${id}/tags/${encodeURIComponent(tag)}`);
    },

    // 获取媒体内容
    getMediaContent: async (id: string): Promise<Blob | null> => {
        return get(`/media/${id}/content`, {
            responseType: 'blob'
        }) as unknown as Promise<Blob | null>;
    }
};

export default mediaService; 