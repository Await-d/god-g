/*
 * @Author: Await
 * @Date: 2025-03-29 21:50:42
 * @LastEditors: Await
 * @LastEditTime: 2025-04-05 16:53:49
 * @Description: 请填写简介
 */
import { get, post, put, del } from './api';
import { UserRole, VipPlanType } from '@/types/auth';

export interface User {
    id: string;
    username: string;
    email: string;
    role: UserRole;
    vipPlan: VipPlanType;
    status: 'active' | 'inactive' | 'locked';
    avatar?: string;
    createdAt: string;
    lastLogin?: string;
}

export interface UserCreateParams {
    username: string;
    email: string;
    password: string;
    role: UserRole;
    vipPlan?: VipPlanType;
    status?: 'active' | 'inactive';
}

export interface UserUpdateParams {
    username?: string;
    email?: string;
    password?: string;
    role?: UserRole;
    vipPlan?: VipPlanType;
    status?: 'active' | 'inactive' | 'locked';
    avatar?: string;
}

/**
 * 获取用户列表
 * @param params 查询参数
 * @returns 用户列表及分页信息
 */
export const getUsers = async (params?: {
    pageIndex?: number;
    pageSize?: number;
    search?: string;
    role?: string;
    status?: 'active' | 'inactive';
}) => {
    return await get<{
        items: User[];
        totalCount: number;
        pageIndex: number;
        pageSize: number;
        totalPages: number;
    }>('/api/users', params);
};

/**
 * 获取用户详情
 * @param id 用户ID
 * @returns 用户详情
 */
export const getUser = async (id: string) => {
    return await get<User>(`/api/users/${id}`);
};

/**
 * 创建用户
 * @param data 用户数据
 * @returns 创建结果
 */
export const createUser = async (data: UserCreateParams) => {
    return await post<{ id: string }>('/api/users', data);
};

/**
 * 更新用户
 * @param id 用户ID
 * @param data 更新数据
 * @returns 更新结果
 */
export const updateUser = async (id: string, data: UserUpdateParams) => {
    return await put<void>(`/api/users/${id}`, data);
};

/**
 * 删除用户
 * @param id 用户ID
 * @returns 删除结果
 */
export const deleteUser = async (id: string) => {
    return await del<void>(`/api/users/${id}`);
};

/**
 * 重置用户密码
 * @param id 用户ID
 * @returns 重置结果
 */
export const resetPassword = async (id: string) => {
    return await post<{ password: string }>(`/api/users/${id}/reset-password`);
};

/**
 * 更新用户状态
 * @param id 用户ID
 * @param status 状态
 * @returns 更新结果
 */
export const updateUserStatus = async (id: string, status: 'active' | 'inactive' | 'locked') => {
    return await put<void>(`/api/users/${id}/status`, { status });
};

// 定义API通用响应格式
export interface ApiResponse<T> {
    success: boolean;
    code: number;
    message: string;
    data: T;
}

// 用户资料数据类型
export interface UserProfileData {
    username: string;
    email: string;
    avatar?: string;
}

// 用户资料数据类型
export interface UserProfileResponse {
    id: string;
    username: string;
    email: string;
    avatar?: string;
    roles: string[];
    createdAt: string;
    lastLoginAt?: string;
    isEmailVerified: boolean;
}


// 获取当前用户个人资料
export const getUserProfile = async () => {
    return await get<UserProfileResponse>('/api/auth/profile');
};

// 更新当前用户个人资料
export const updateUserProfile = async (data: UserProfileData) => {
    return await put<UserProfileResponse>('/api/auth/profile', data);
};

// 上传用户头像
export const uploadAvatar = async (file: File) => {
    const formData = new FormData();
    formData.append('file', file);

    return await post<string>('/api/upload/avatar', formData, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
};

const userService = {
    getUsers,
    getUser,
    createUser,
    updateUser,
    deleteUser,
    resetPassword,
    updateUserStatus,
    getUserProfile,
    updateUserProfile,
    uploadAvatar
};

export default userService;
