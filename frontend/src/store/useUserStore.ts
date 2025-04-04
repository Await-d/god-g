/*
 * @Author: Await
 * @Date: 2025-03-20 20:43:43
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 11:34:54
 * @Description: 请填写简介
 */
import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { Permission } from '@/types/auth';

interface User {
    id: string;
    name: string;
    email: string;
    avatar?: string;
    role: string;
    permissions: string[] | Permission[];
}

interface UserState {
    user: User | null;
    token: string | null;
    isAuthenticated: boolean;
    setUser: (user: User | null) => void;
    setToken: (token: string | null) => void;
    login: (user: User, token: string) => void;
    logout: () => void;
    hasPermission: (permission: Permission | string) => boolean;
}

export const useUserStore = create<UserState>()(
    persist(
        (set, get) => ({
            user: null,
            token: null,
            isAuthenticated: false,
            setUser: (user) => set({ user }),
            setToken: (token) => set({ token }),
            login: (user, token) => {
                console.log('Store登录，设置用户信息：', user);
                localStorage.setItem('token', token);
                set({ user, token, isAuthenticated: true });
            },
            logout: () => {
                localStorage.removeItem('token');
                set({ user: null, token: null, isAuthenticated: false });
            },
            hasPermission: (permission) => {
                const user = get().user;
                if (!user) return false;

                // 管理员拥有所有权限
                if (user.role === 'admin') return true;

                // 检查用户是否有指定权限(转换为字符串后比较)
                const permissionStr = typeof permission === 'string' ? permission : String(permission);
                return user.permissions.some(p =>
                    typeof p === 'string' ? p === permissionStr : String(p) === permissionStr
                );
            },
        }),
        {
            name: 'user-storage',
        }
    )
); 