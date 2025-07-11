/*
 * @Author: Await
 * @Date: 2025-03-20 19:04:47
 * @LastEditors: Await
 * @LastEditTime: 2025-04-20 12:38:53
 * @Description: 请填写简介
 */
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
    fileCount?: number;
    mediaItemCount?: number;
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
    categoryId?: string;
}

// 媒体文件上传参数
export interface MediaFileUploadParams {
    file: File;
    fileName: string;
    description?: string;
    categoryId?: string;
}

// 媒体文件批量上传参数
export interface MediaFileBatchUploadParams {
    files: File[];
    fileNames?: string[];
    descriptions?: string[];
    categoryId?: string;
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

// 分片上传相关参数
export interface ChunkUploadParams {
    file: File;
    chunkSize: number;
    fileName: string;
    description?: string;
    categoryId?: string;
}

// 分片信息
export interface ChunkInfo {
    index: number;
    start: number;
    end: number;
    blob: Blob;
}

// 分片上传响应
export interface ChunkUploadResponse {
    chunkIndex: number;
    fileName: string;
    tempId: string;
    success: boolean;
}

// 分片合并参数
export interface MergeChunksParams {
    fileName: string;
    fileSize: number;
    totalChunks: number;
    tempId: string;
    mimeType: string;
    description?: string;
    categoryId?: string;
}

// ----- 媒体文件服务 -----

/**
 * 获取存储使用情况
 * @returns 存储使用情况信息
 */
export interface StorageUsageInfo {
    usedMB: number;
    totalMB: number;
    usagePercentage: number;
}

/**
 * 获取当前用户的存储使用情况
 */
export const getStorageUsage = async (): Promise<StorageUsageInfo | null> => {
    try {
        const result = await get<StorageUsageInfo>('/api/mediafile/usage');
        return result;
    } catch (error) {
        console.error('获取存储使用情况失败:', error);
        return null;
    }
};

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
    if (params.categoryId) {
        formData.append('categoryId', params.categoryId);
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
 * 批量删除媒体文件
 * @param ids 媒体文件ID列表
 * @returns 批量删除结果
 */
export interface BatchDeleteResult {
    successCount: number;
    failCount: number;
    totalCount: number;
    failedIds: string[];
}

export const batchDeleteMediaFiles = async (ids: string[]): Promise<BatchDeleteResult | null> => {
    return await del<BatchDeleteResult>('/api/mediafile/batch', { ids });
};

/**
 * 按类型获取媒体文件
 * @param fileType 文件类型
 */
export const getMediaFilesByType = async (fileType: string): Promise<MediaFile[] | null> => {
    return await get<MediaFile[]>(`/api/mediafile/type/${fileType}`);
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

// ----- 媒体项与分类关联服务 -----


/**
 * 上传单个分片
 * @param params 分片参数
 * @param chunk 分片信息
 * @param tempId 临时ID
 */
const uploadChunk = async (
    params: ChunkUploadParams,
    chunk: ChunkInfo,
    tempId: string
): Promise<ChunkUploadResponse | null> => {
    const formData = new FormData();
    formData.append('file', chunk.blob, params.fileName);
    formData.append('chunkIndex', chunk.index.toString());
    formData.append('totalChunks', Math.ceil(params.file.size / params.chunkSize).toString());
    formData.append('tempId', tempId);
    formData.append('fileName', params.fileName);

    if (params.description) {
        formData.append('description', params.description);
    }

    if (params.categoryId) {
        formData.append('categoryId', params.categoryId);
    }

    return await post<ChunkUploadResponse>('/api/mediafile/chunk', formData, {
        headers: {
            'Content-Type': 'multipart/form-data'
        },
        timeout: 120000 // 2分钟超时
    });
};

/**
 * 合并分片
 * @param params 合并参数
 */
export const mergeChunks = async (params: MergeChunksParams): Promise<MediaFile | null> => {
    return await post<MediaFile>('/api/mediafile/merge', params);
};

/**
 * 分片上传文件
 * @param params 上传参数
 * @param onProgress 进度回调函数
 */
export const uploadFileWithChunks = async (
    params: ChunkUploadParams,
    onProgress?: (progress: number) => void
): Promise<MediaFile | null> => {
    const { file, chunkSize } = params;
    const totalSize = file.size;
    const totalChunks = Math.ceil(totalSize / chunkSize);
    const tempId = Date.now().toString() + Math.random().toString(36).substring(2, 15);

    // 准备所有分片
    const chunks: ChunkInfo[] = [];
    for (let i = 0; i < totalChunks; i++) {
        const start = i * chunkSize;
        const end = Math.min(start + chunkSize, totalSize);
        const blob = file.slice(start, end);

        chunks.push({
            index: i,
            start,
            end,
            blob
        });
    }

    let uploadedChunks = 0;
    // 上传所有分片
    for (const chunk of chunks) {
        try {
            const response = await uploadChunk(params, chunk, tempId);
            if (!response || !response.success) {
                console.error('分片上传失败:', chunk.index);
                throw new Error(`分片 ${chunk.index} 上传失败`);
            }

            uploadedChunks++;
            if (onProgress) {
                onProgress((uploadedChunks / totalChunks) * 90); // 上传部分占90%进度
            }
        } catch (error) {
            console.error('分片上传错误:', error);
            throw error;
        }
    }

    // 所有分片上传成功后，合并分片
    try {
        if (onProgress) {
            onProgress(95); // 开始合并
        }

        const mergeResponse = await mergeChunks({
            fileName: params.fileName,
            fileSize: totalSize,
            totalChunks,
            tempId,
            mimeType: file.type,
            description: params.description,
            categoryId: params.categoryId
        });

        if (onProgress) {
            onProgress(100); // 完成
        }

        return mergeResponse;
    } catch (error) {
        console.error('合并分片错误:', error);
        throw error;
    }
};

/**
 * 自动选择上传方式，超过500MB使用分片上传
 * @param file 文件
 * @param fileName 文件名
 * @param description 描述
 * @param categoryId 分类ID
 * @param onProgress 进度回调
 */
export const smartUploadFile = async (
    file: File,
    fileName: string,
    description?: string,
    categoryId?: string,
    onProgress?: (progress: number) => void
): Promise<MediaFile | null> => {
    const MAX_FILE_SIZE = 500 * 1024 * 1024; // 500MB
    const CHUNK_SIZE = 5 * 1024 * 1024; // 5MB分片

    // 如果文件大小超过500MB，使用分片上传
    if (file.size > MAX_FILE_SIZE) {
        console.log(`文件大小超过500MB，使用分片上传: ${file.size / (1024 * 1024)}MB`);
        return await uploadFileWithChunks({
            file,
            chunkSize: CHUNK_SIZE,
            fileName,
            description,
            categoryId
        }, onProgress);
    } else {
        // 否则使用普通上传
        console.log(`文件大小在500MB以内，使用普通上传: ${file.size / (1024 * 1024)}MB`);
        const result = await uploadMediaFile({
            file,
            fileName,
            description,
            categoryId
        });

        if (onProgress) {
            onProgress(100);
        }

        return result;
    }
};

/**
 * 批量上传媒体文件
 * @param params 批量上传参数
 */
export const uploadMultipleMediaFiles = async (params: MediaFileBatchUploadParams): Promise<MediaFile[] | null> => {
    const formData = new FormData();
    const MAX_FILE_SIZE = 500 * 1024 * 1024; // 500MB
    const largeFiles: {
        file: File,
        index: number,
        fileName?: string,
        description?: string
    }[] = [];

    // 添加所有文件
    params.files.forEach((file, index) => {
        // 检查文件大小
        if (file.size > MAX_FILE_SIZE) {
            // 收集大文件，稍后使用分片上传
            largeFiles.push({
                file,
                index,
                fileName: params.fileNames ? params.fileNames[index] : undefined,
                description: params.descriptions ? params.descriptions[index] : undefined
            });
            return;
        }

        formData.append(`Files`, file);
    });

    // 添加文件名（如果提供）
    if (params.fileNames) {
        let normalFileIndex = 0;
        params.fileNames.forEach((name, index) => {
            // 如果当前索引对应的文件是大文件，则跳过
            if (largeFiles.some(lf => lf.index === index)) {
                return;
            }
            formData.append(`FileNames[${normalFileIndex}]`, name);
            normalFileIndex++;
        });
    }

    // 添加描述（如果提供）
    if (params.descriptions) {
        let normalFileIndex = 0;
        params.descriptions.forEach((desc, index) => {
            // 如果当前索引对应的文件是大文件，则跳过
            if (largeFiles.some(lf => lf.index === index)) {
                return;
            }
            if (desc) {
                formData.append(`Descriptions[${normalFileIndex}]`, desc);
            }
            normalFileIndex++;
        });
    }

    // 添加分类ID（如果提供）
    if (params.categoryId) {
        formData.append('CategoryId', params.categoryId);
    }

    try {
        // 只有当有普通大小的文件时，才发送批量请求
        let results: MediaFile[] = [];
        if (params.files.length > largeFiles.length) {
            const normalFilesResult = await post<MediaFile[]>('/api/mediafile/batch', formData, {
                headers: {
                    'Content-Type': 'multipart/form-data'
                },
                timeout: 300000 // 5分钟超时
            });

            if (normalFilesResult) {
                results = normalFilesResult;
            }
        }

        // 处理大文件，使用分片上传
        if (largeFiles.length > 0) {
            console.log(`开始处理 ${largeFiles.length} 个大文件，将使用分片上传`);

            for (const largeFile of largeFiles) {
                const fileName = largeFile.fileName || largeFile.file.name;
                try {
                    const result = await smartUploadFile(
                        largeFile.file,
                        fileName,
                        largeFile.description,
                        params.categoryId
                    );

                    if (result) {
                        results.push(result);
                    }
                } catch (error) {
                    console.error(`大文件 ${fileName} 上传失败:`, error);
                    // 继续上传其他文件
                }
            }
        }

        return results;
    } catch (error) {
        console.error('批量上传文件失败:', error);
        if (error instanceof Error) {
            // 检查是否是超时错误
            if (error.message.includes('timeout') || error.message.includes('超时')) {
                throw new Error('上传超时，请尝试减少文件大小或数量');
            }
            // 检查是否是文件大小超限错误
            if (error.message.includes('413') || error.message.includes('Payload Too Large')) {
                throw new Error('文件太大，超过服务器允许的上传限制');
            }
        }
        throw error; // 重新抛出错误，让调用者处理
    }
}; 