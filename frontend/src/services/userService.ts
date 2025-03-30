import { get, post, put, del } from './api';

export interface User {
    id: string;
    username: string;
    email: string;
    role: string;
    status: 'active' | 'inactive';
    avatar?: string;
    createdAt: string;
    lastLogin?: string;
}

export interface UserCreateParams {
    username: string;
    email: string;
    password: string;
    role: string;
}

export interface UserUpdateParams {
    username?: string;
    email?: string;
    password?: string;
    role?: string;
    status?: 'active' | 'inactive';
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
    }>('/users', params);
};

/**
 * 获取用户详情
 * @param id 用户ID
 * @returns 用户详情
 */
export const getUser = async (id: string) => {
    return await get<User>(`/users/${id}`);
};

/**
 * 创建用户
 * @param data 用户数据
 * @returns 创建结果
 */
export const createUser = async (data: UserCreateParams) => {
    return await post<{ id: string }>('/users', data);
};

/**
 * 更新用户
 * @param id 用户ID
 * @param data 更新数据
 * @returns 更新结果
 */
export const updateUser = async (id: string, data: UserUpdateParams) => {
    return await put<void>(`/users/${id}`, data);
};

/**
 * 删除用户
 * @param id 用户ID
 * @returns 删除结果
 */
export const deleteUser = async (id: string) => {
    return await del<void>(`/users/${id}`);
};

/**
 * 重置用户密码
 * @param id 用户ID
 * @returns 重置结果
 */
export const resetPassword = async (id: string) => {
    return await post<{ password: string }>(`/users/${id}/reset-password`);
};

/**
 * 更新用户状态
 * @param id 用户ID
 * @param status 状态
 * @returns 更新结果
 */
export const updateUserStatus = async (id: string, status: 'active' | 'inactive') => {
    return await put<void>(`/users/${id}/status`, { status });
};

const userService = {
    getUsers,
    getUser,
    createUser,
    updateUser,
    deleteUser,
    resetPassword,
    updateUserStatus
};

export default userService; 