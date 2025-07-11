import { get, post, put, del } from './api';
import { ContentItem, PaginatedResponse } from '@/types';
import { AxiosRequestConfig } from 'axios';

/**
 * 获取内容列表
 * @param params 查询参数
 * @returns 内容列表
 */
export const getContents = async (params?: {
    pageIndex?: number;
    pageSize?: number;
    search?: string;
    authorId?: string;
    isPublished?: boolean;
    tags?: string[];
}): Promise<PaginatedResponse<ContentItem> | null> => {
    return await get<PaginatedResponse<ContentItem>>('/api/contents', params);
};

/**
 * 获取内容详情
 * @param id 内容ID
 * @returns 内容详情
 */
export const getContent = async (id: string): Promise<ContentItem | null> => {
    return await get<ContentItem>(`/api/contents/${id}`);
};

/**
 * 创建内容
 * @param data 内容数据
 * @returns 创建的内容ID
 */
export const createContent = async (data: {
    title: string;
    content: string;
    authorId: string;
    tags?: string[];
}): Promise<string | null> => {
    return await post<string>('/api/contents', data);
};

/**
 * 更新内容
 * @param id 内容ID
 * @param data 更新数据
 * @returns 是否成功
 */
export const updateContent = async (
    id: string,
    data: {
        title?: string;
        content?: string;
        tags?: string[];
    }
): Promise<boolean | null> => {
    return await put<boolean>(`/api/contents/${id}`, data);
};

/**
 * 发布内容
 * @param id 内容ID
 * @param publishDate 发布日期（可选）
 * @returns 是否成功
 */
export const publishContent = async (
    id: string,
    publishDate?: Date
): Promise<boolean | null> => {
    const config: AxiosRequestConfig = {};
    if (publishDate) {
        config.params = { publishDate: publishDate.toISOString() };
    }
    return await post<boolean>(`/api/contents/${id}/publish`, {}, config);
};

/**
 * 撤回内容
 * @param id 内容ID
 * @returns 是否成功
 */
export const unpublishContent = async (id: string): Promise<boolean | null> => {
    return await post<boolean>(`/api/contents/${id}/unpublish`);
};

/**
 * 删除内容
 * @param id 内容ID
 * @returns 是否成功
 */
export const deleteContent = async (id: string): Promise<boolean | null> => {
    return await del<boolean>(`/api/contents/${id}`);
};

const contentService = {
    getContents,
    getContent,
    createContent,
    updateContent,
    publishContent,
    unpublishContent,
    deleteContent,
};

export default contentService; 