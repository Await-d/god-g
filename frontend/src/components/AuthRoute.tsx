/*
 * @Author: Await
 * @Date: 2025-04-02 20:47:48
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 11:27:29
 * @Description: 请填写简介
 */
import React, { useEffect } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { Permission, UserRole } from '@/types/auth';

interface AuthRouteProps {
    permission?: Permission;
    role?: UserRole;
    redirectTo?: string;
    isPublic?: boolean;
    children?: React.ReactNode;
}

/**
 * 认证路由组件，用于路由级别的权限控制
 * @param permission 需要的权限
 * @param role 需要的角色
 * @param redirectTo 未授权时重定向的路径
 * @param isPublic 是否为公开路由，不需要登录即可访问
 * @param children 子组件，如果提供则渲染子组件而不是Outlet
 */
const AuthRoute: React.FC<AuthRouteProps> = ({
    permission,
    role,
    redirectTo = '/login',
    isPublic = false,
    children,
}) => {
    const { user, loading, hasPermission, hasRole } = useAuth();

    useEffect(() => {
        if (permission) {
            console.log(`授权检查：需要 ${permission} 权限，用户:`, user);
            console.log(`权限检查结果: ${hasPermission(permission)}`);
        }
        if (role) {
            console.log(`角色检查：需要 ${role} 角色，用户:`, user);
            console.log(`角色检查结果: ${hasRole(role)}`);
        }
    }, [permission, role, user, hasPermission, hasRole]);

    // 如果是公开路由，无需验证直接通过
    if (isPublic) {
        return children ? <>{children}</> : <Outlet />;
    }

    // 加载中显示加载状态 - 可以根据需要替换为加载组件
    if (loading) {
        return (
            <div className="flex justify-center items-center h-full w-full">
                <div className="text-center">
                    <div className="text-lg">加载中...</div>
                </div>
            </div>
        );
    }

    // 用户未登录时重定向到登录页
    if (!user) {
        console.log("用户未登录，重定向到:", redirectTo);
        // 保存当前路径，以便登录后重定向回来
        const currentPath = window.location.pathname;
        // 不为登录页面时才存储路径
        if (currentPath !== '/login') {
            localStorage.setItem('redirectPath', currentPath);
        }
        return <Navigate to={redirectTo} replace />;
    }

    // 检查权限
    if (permission && !hasPermission(permission)) {
        console.log(`权限不足：需要 ${permission}，重定向到 403`);
        return <Navigate to="/403" replace />;
    }

    // 检查角色
    if (role && !hasRole(role)) {
        console.log(`角色不足：需要 ${role}，重定向到 403`);
        return <Navigate to="/403" replace />;
    }

    // 通过所有检查，渲染子元素或子路由
    console.log("授权通过，渲染内容");
    return children ? <>{children}</> : <Outlet />;
};

export default AuthRoute; 