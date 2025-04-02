import React from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { Permission, UserRole } from '@/types/auth';

interface PermissionGuardProps {
    children: React.ReactNode;
    permission?: Permission;
    role?: UserRole;
    redirectTo?: string;
}

/**
 * 权限保护组件
 * @param children 子组件
 * @param permission 需要的权限
 * @param role 需要的角色
 * @param redirectTo 重定向路径
 */
const PermissionGuard: React.FC<PermissionGuardProps> = ({
    children,
    permission,
    role,
    redirectTo = '/login',
}) => {
    const { user, loading, hasPermission, hasRole } = useAuth();

    // 加载中显示加载状态
    if (loading) {
        return <div className="flex justify-center items-center h-full">加载中...</div>;
    }

    // 用户未登录时重定向到登录页
    if (!user) {
        return <Navigate to={redirectTo} replace />;
    }

    // 检查权限
    if (permission && !hasPermission(permission)) {
        return <Navigate to="/403" replace />;
    }

    // 检查角色
    if (role && !hasRole(role)) {
        return <Navigate to="/403" replace />;
    }

    // 通过权限检查，渲染子组件
    return <>{children}</>;
};

export default PermissionGuard; 