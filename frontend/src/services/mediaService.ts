import { get, post, put, del, patch, ApiResponse, PaginatedData } from './api';

export interface MediaItem {
    id: string;
    name: string;
    description?: string;
    type: string;
    contentPath: string;
    mimeType: string;
    fileSize: number;
    sourceType: string;
    sourceId?: string;
    isActive: boolean;
    tags: string[];
    createdAt: string;
    updatedAt?: string;
}

export interface MediaCreateData {
    name: string;
    description?: string;
    file: File;
    sourceType: string;
    tags?: string[];
}

export interface MediaUpdateData {
    name?: string;
    description?: string;
    isActive?: boolean;
    tags?: string[];
}

export interface MediaQueryParams {
    page?: number;
    pageSize?: number;
    search?: string;
    type?: string;
    tags?: string[];
    sourceType?: string;
    isActive?: boolean;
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
    // 获取媒体列表
    getMediaItems: async (params?: MediaQueryParams): Promise<PaginatedData<MediaItem> | null> => {
        return get<PaginatedData<MediaItem>>('/media', { params });
    },

    // 获取单个媒体详情
    getMediaItem: async (id: string): Promise<MediaItem | null> => {
        return get<MediaItem>(`/media/${id}`);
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
    updateMedia: async (id: string, mediaData: MediaUpdateData): Promise<MediaItem | null> => {
        return put<MediaItem>(`/media/${id}`, mediaData);
    },

    // 删除媒体
    deleteMedia: async (id: string): Promise<EmptyResponseData | null> => {
        return del<EmptyResponseData>(`/media/${id}`);
    },

    // 激活媒体
    activateMedia: async (id: string): Promise<MediaItem | null> => {
        return patch<MediaItem>(`/media/${id}/activate`);
    },

    // 禁用媒体
    deactivateMedia: async (id: string): Promise<MediaItem | null> => {
        return patch<MediaItem>(`/media/${id}/deactivate`);
    },

    // 添加标签
    addTag: async (id: string, tag: string): Promise<MediaItem | null> => {
        return post<MediaItem>(`/media/${id}/tags`, { tag });
    },

    // 删除标签
    removeTag: async (id: string, tag: string): Promise<MediaItem | null> => {
        return del<MediaItem>(`/media/${id}/tags/${encodeURIComponent(tag)}`);
    },

    // 获取所有标签
    getAllTags: async (): Promise<string[] | null> => {
        return get<string[]>('/media/tags');
    },

    // 批量上传
    batchUpload: async (files: File[], sourceType: string, tags?: string[]): Promise<MediaBatchUploadResponseData | null> => {
        const formData = new FormData();
        files.forEach(file => {
            formData.append('files', file);
        });
        formData.append('sourceType', sourceType);
        if (tags && tags.length > 0) {
            tags.forEach(tag => {
                formData.append('tags', tag);
            });
        }

        return post<MediaBatchUploadResponseData>('/media/batch', formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
    },

    // 获取媒体内容
    getMediaContent: async (id: string): Promise<Blob | null> => {
        return get(`/media/${id}/content`, {
            responseType: 'blob'
        }) as unknown as Promise<Blob | null>;
    }
};

export default mediaService; 