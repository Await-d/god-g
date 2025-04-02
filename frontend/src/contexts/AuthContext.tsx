import React, { createContext, useContext, useState, useEffect } from 'react';
import { UserInfo, UserRole, Permission, ROLE_PERMISSIONS } from '@/types/auth';

// 判断是否为开发环境
const isDevelopment = import.meta.env.DEV || import.meta.env.MODE === 'development';

interface AuthContextType {
    user: UserInfo | null;
    loading: boolean;
    error: string | null;
    login: (username: string, password: string) => Promise<void>;
    logout: () => void;
    hasPermission: (permission: Permission) => boolean;
    hasRole: (role: UserRole) => boolean;
}

// 创建认证上下文
const AuthContext = createContext<AuthContextType>({
    user: null,
    loading: false,
    error: null,
    login: async () => { },
    logout: () => { },
    hasPermission: () => false,
    hasRole: () => false,
});

// 默认用户（开发环境使用）
const DEFAULT_USER: UserInfo = {
    id: '1',
    username: 'admin',
    role: UserRole.ADMIN,
    avatar: 'https://gw.alipayobjects.com/zos/rmsportal/BiazfanxmamNRoxxVxka.png',
    email: 'admin@godapi.com',
};

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [user, setUser] = useState<UserInfo | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    // 初始加载用户信息
    useEffect(() => {
        const loadUser = async () => {
            try {
                setLoading(true);
                // 从本地存储获取用户信息
                const storedUser = localStorage.getItem('user');
                if (storedUser) {
                    const parsedUser = JSON.parse(storedUser);
                    setUser(parsedUser);
                } else {
                    // 开发环境自动登录
                    if (isDevelopment) {
                        setUser(DEFAULT_USER);
                        localStorage.setItem('user', JSON.stringify(DEFAULT_USER));
                    }
                }
            } catch (err) {
                console.error('加载用户信息失败', err);
                setError('加载用户信息失败');
            } finally {
                setLoading(false);
            }
        };

        loadUser();
    }, []);

    // 登录
    const login = async (username: string, password: string) => {
        try {
            setLoading(true);
            setError(null);

            // TODO: 实际项目中应该调用后端API进行登录
            // 这里使用模拟数据
            await new Promise(resolve => setTimeout(resolve, 1000));

            if (username === 'admin' && password === 'admin') {
                setUser(DEFAULT_USER);
                localStorage.setItem('user', JSON.stringify(DEFAULT_USER));
            } else {
                throw new Error('用户名或密码错误');
            }
        } catch (err: any) {
            setError(err.message || '登录失败');
            throw err;
        } finally {
            setLoading(false);
        }
    };

    // 登出
    const logout = () => {
        setUser(null);
        localStorage.removeItem('user');
    };

    // 检查是否有特定权限
    const hasPermission = (permission: Permission): boolean => {
        if (!user) return false;

        // 从用户信息中获取权限
        const userPermissions = user.permissions ||
            ROLE_PERMISSIONS[user.role] ||
            [];

        return userPermissions.includes(permission);
    };

    // 检查是否有特定角色
    const hasRole = (role: UserRole): boolean => {
        if (!user) return false;

        // 管理员具有所有角色
        if (user.role === UserRole.ADMIN) return true;

        return user.role === role;
    };

    const contextValue: AuthContextType = {
        user,
        loading,
        error,
        login,
        logout,
        hasPermission,
        hasRole,
    };

    return (
        <AuthContext.Provider value={contextValue}>
            {children}
        </AuthContext.Provider>
    );
};

// 自定义Hook，方便在组件中使用AuthContext
export const useAuth = () => useContext(AuthContext);

export default AuthContext; 