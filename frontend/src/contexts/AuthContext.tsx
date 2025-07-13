import React, { createContext, useContext, useState, useEffect } from 'react';
import { UserInfo, UserRole, Permission, ROLE_PERMISSIONS } from '@/types/auth';
import authService from '@/services/authService';
import { useUserStore } from '@/store/useUserStore';
import { LoginRequest, RegisterRequest, OAuthUrlRequest, OAuthCallbackRequest } from '@/types/auth';
import { message } from 'antd';
import { useConfig } from './ConfigContext';

interface AuthContextType {
    user: UserInfo | null;
    loading: boolean;
    error: string | null;
    login: (username: string, password: string, rememberMe?: boolean, captchaCode?: string, captchaId?: string) => Promise<void>;
    register: (username: string, email: string, password: string, confirmPassword: string, captchaCode?: string, captchaId?: string) => Promise<string>;
    logout: () => Promise<void>;
    hasPermission: (permission: Permission) => boolean;
    hasRole: (role: UserRole) => boolean;
    getCaptcha: () => Promise<{ captchaId: string, captchaImage: string }>;
    getOAuthUrl: (provider: string, redirectUrl: string) => Promise<string>;
    handleOAuthCallback: (provider: string, code: string, state?: string) => Promise<void>;
    verifyEmail: (userId: string, token: string) => Promise<boolean>;
    resendVerification: (email: string) => Promise<boolean>;
    forgotPassword: (email: string, captchaCode?: string, captchaId?: string) => Promise<boolean>;
    resetPassword: (userId: string, token: string, newPassword: string, confirmPassword: string) => Promise<boolean>;
    changePassword: (oldPassword: string, newPassword: string, confirmPassword: string) => Promise<boolean>;
}

// 创建认证上下文
const AuthContext = createContext<AuthContextType>({
    user: null,
    loading: false,
    error: null,
    login: async () => { },
    register: async () => { return ''; },
    logout: async () => { },
    hasPermission: () => false,
    hasRole: () => false,
    getCaptcha: async () => ({ captchaId: '', captchaImage: '' }),
    getOAuthUrl: async () => { return ''; },
    handleOAuthCallback: async () => { },
    verifyEmail: async () => false,
    resendVerification: async () => false,
    forgotPassword: async () => false,
    resetPassword: async () => false,
    changePassword: async () => false,
});

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const { config, isLoading: configLoading } = useConfig();
    const { user: storeUser, login: storeLogin, logout: storeLogout } = useUserStore();
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    // 转换store中的用户信息到组件状态
    const user: UserInfo | null = storeUser ? {
        id: storeUser.id,
        username: storeUser.name,
        email: storeUser.email,
        avatar: storeUser.avatar,
        role: storeUser.role as UserRole,
        permissions: storeUser.permissions as unknown as Permission[],
    } : null;

    // 初始加载用户信息 - 从token自动恢复
    useEffect(() => {
        // 只有在配置加载完成后才执行
        if (configLoading) {
            console.log('等待配置加载完成...');
            return;
        }

        // 设置API服务的baseURL
        if (config.baseURL) {
            console.log('设置API服务的baseURL:', config.baseURL);
            authService.setBaseURL(config.baseURL);
        }

        const loadUser = async () => {
            try {
                setLoading(true);

                // 检查token有效性
                const token = localStorage.getItem('token');
                if (token) {
                    try {
                        const isValid = await authService.validateToken(token);
                        if (!isValid) {
                            console.log('Token无效，执行登出操作');
                            storeLogout();
                        }
                    } catch (error: any) {
                        // 如果是404错误，说明验证endpoint不存在，暂时保留token
                        // 这里可以根据实际情况处理，例如只在非404错误时登出
                        if (error.response && error.response.status === 404) {
                            console.warn('验证token的API端点不存在，跳过验证');
                            // 这里可以选择保留登录状态，等待后续API请求失败再处理
                        } else {
                            // 其他错误导致的验证失败，执行登出
                            console.error('验证token时出错，执行登出', error);
                            storeLogout();
                        }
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
    }, [configLoading, config]);

    // 登录
    const login = async (username: string, password: string, rememberMe: boolean = false, captchaCode?: string, captchaId?: string): Promise<void> => {
        setLoading(true);
        setError(null);

        try {
            // 准备登录请求数据
            const loginData: LoginRequest = {
                Username: username,
                Password: password,
                RememberMe: rememberMe,
                CaptchaCode: captchaCode,
                CaptchaId: captchaId || '',
            };

            // 发送登录请求
            const loginResult = await authService.login(loginData);

            if (loginResult) {
                // 登录成功，设置用户状态
                // 确定用户角色
                const userRole = loginResult.roles && loginResult.roles.includes('admin')
                    ? UserRole.ADMIN
                    : UserRole.USER;

                // 转换角色名称到权限列表
                let permissions: Permission[] = [];
                if (loginResult.roles && loginResult.roles.length > 0) {
                    // 根据角色名称获取对应的权限
                    loginResult.roles.forEach(roleName => {
                        if (roleName === 'admin') {
                            // 管理员拥有所有权限
                            permissions = [...Object.values(Permission)];
                        } else if (ROLE_PERMISSIONS[UserRole[roleName.toUpperCase() as keyof typeof UserRole]]) {
                            // 添加该角色的权限
                            const rolePermissions = ROLE_PERMISSIONS[UserRole[roleName.toUpperCase() as keyof typeof UserRole]];
                            if (rolePermissions) {
                                permissions = [...permissions, ...rolePermissions];
                            }
                        }
                    });
                    // 去重
                    permissions = [...new Set(permissions)];
                }

                // 转换登录结果为用户信息
                const userInfo = {
                    id: loginResult.userId,
                    name: loginResult.username,
                    avatar: loginResult.avatar,
                    email: '',  // API结果中没有email，可以根据需要调整
                    role: userRole,
                    permissions: permissions as Permission[], // 使用转换后的权限列表，确保类型正确
                };
                // 更新全局状态
                storeLogin(userInfo, loginResult.accessToken);

                // 如果选择了记住我，则存储刷新令牌
                if (rememberMe && loginResult.refreshToken) {
                    localStorage.setItem('refreshToken', loginResult.refreshToken);
                }
            } else {
                throw new Error('登录失败');
            }
        } catch (err: any) {
            setError(err.message || '登录失败');
            throw err;
        } finally {
            setLoading(false);
        }
    };

    // 注册
    const register = async (username: string, email: string, password: string, confirmPassword: string, captchaCode?: string, captchaId?: string) => {
        try {
            setLoading(true);
            setError(null);

            const registerRequest: RegisterRequest = {
                username,
                email,
                password,
                confirmPassword,
                captchaCode,
                captchaId
            };

            // 发送注册请求
            const userId = await authService.register(registerRequest);

            if (!userId) {
                throw new Error('注册失败');
            }

            return userId;
        } catch (err: any) {
            // 检查是否有详细的验证错误信息
            if (err.response && err.response.data) {
                setError(err.message || '注册失败');
                // 直接抛出错误，保留原始响应数据，让调用方获取详细错误
                throw err;
            } else {
                setError(err.message || '注册失败');
                throw err;
            }
        } finally {
            setLoading(false);
        }
    };

    // 登出
    const logout = async () => {
        try {
            setLoading(true);

            // 调用后端注销接口
            await authService.logout();

            // 清除本地状态
            storeLogout();
            localStorage.removeItem('refreshToken');

            message.success('已成功退出登录');
        } catch (err) {
            console.error('注销失败', err);
        } finally {
            setLoading(false);
        }
    };

    // 获取验证码
    const getCaptcha = async () => {
        try {
            const captcha = await authService.getCaptcha();
            if (!captcha) {
                throw new Error('获取验证码失败');
            }
            return {
                captchaId: captcha.captchaId,
                captchaImage: captcha.captchaImage
            };
        } catch (err: any) {
            setError(err.message || '获取验证码失败');
            throw err;
        }
    };

    // 获取OAuth登录URL
    const getOAuthUrl = async (provider: string, redirectUrl: string) => {
        try {
            const request: OAuthUrlRequest = {
                provider,
                redirectUrl,
                state: Math.random().toString(36).substring(2, 15)
            };

            const url = await authService.getOAuthUrl(request);
            if (!url) {
                throw new Error(`获取${provider}登录URL失败`);
            }

            // 保存state用于验证回调
            localStorage.setItem(`oauth_state_${provider}`, request.state || '');

            return url;
        } catch (err: any) {
            setError(err.message || '获取第三方登录URL失败');
            throw err;
        }
    };

    // 处理OAuth回调
    const handleOAuthCallback = async (provider: string, code: string, state?: string) => {
        try {
            setLoading(true);

            // 验证state参数（防止CSRF攻击）
            const savedState = localStorage.getItem(`oauth_state_${provider}`);
            if (state && savedState && state !== savedState) {
                throw new Error('非法请求，state参数不匹配');
            }

            // 清除state
            localStorage.removeItem(`oauth_state_${provider}`);

            const request: OAuthCallbackRequest = {
                provider,
                code,
                state
            };

            const result = await authService.oauthCallback(request);
            if (!result) {
                throw new Error('第三方登录失败');
            }

            // 确定用户角色
            const userRole = result.roles && result.roles.includes('admin')
                ? UserRole.ADMIN
                : UserRole.USER;

            // 转换登录结果为用户信息
            const userInfo = {
                id: result.userId,
                name: result.username,
                email: '',
                role: userRole,
                permissions: result.roles || [],
            };

            // 更新全局状态
            storeLogin(userInfo, result.accessToken);

            // 存储刷新令牌
            if (result.refreshToken) {
                localStorage.setItem('refreshToken', result.refreshToken);
            }
        } catch (err: any) {
            setError(err.message || '第三方登录失败');
            throw err;
        } finally {
            setLoading(false);
        }
    };

    // 验证邮箱
    const verifyEmail = async (userId: string, token: string) => {
        try {
            const result = await authService.verifyEmail(userId, token);
            return result;
        } catch (err: any) {
            setError(err.message || '验证邮箱失败');
            throw err;
        }
    };

    // 重新发送验证邮件
    const resendVerification = async (email: string) => {
        try {
            const result = await authService.resendVerificationEmail(email);
            return result;
        } catch (err: any) {
            setError(err.message || '发送验证邮件失败');
            throw err;
        }
    };

    // 忘记密码
    const forgotPassword = async (email: string, captchaCode?: string, captchaId?: string) => {
        try {
            const result = await authService.forgotPassword({ email, captchaCode, captchaId });
            return result;
        } catch (err: any) {
            setError(err.message || '操作失败');
            throw err;
        }
    };

    // 重置密码
    const resetPassword = async (userId: string, token: string, newPassword: string, confirmPassword: string) => {
        try {
            const result = await authService.resetPassword({ userId, token, newPassword, confirmPassword });
            return result;
        } catch (err: any) {
            setError(err.message || '重置密码失败');
            throw err;
        }
    };

    // 修改密码
    const changePassword = async (oldPassword: string, newPassword: string, confirmPassword: string) => {
        try {
            const result = await authService.changePassword({ oldPassword, newPassword, confirmPassword });
            return result;
        } catch (err: any) {
            setError(err.message || '修改密码失败');
            throw err;
        }
    };

    // 检查是否有特定权限
    const hasPermission = (permission: Permission): boolean => {
        if (!user) {
            console.log("检查权限失败：用户未登录");
            return false;
        }

        // 管理员具有所有权限
        if (user.role === UserRole.ADMIN) {
            console.log(`管理员用户自动拥有权限: ${permission}`);
            return true;
        }

        // 从用户信息中获取权限
        const userPermissions = user.permissions || [];
        const hasAuth = userPermissions.includes(permission);

        console.log(`权限检查: ${permission}, 用户权限:`, userPermissions);
        console.log(`检查结果: ${hasAuth}`);

        return hasAuth;
    };

    // 检查是否有特定角色
    const hasRole = (role: UserRole): boolean => {
        if (!user) {
            console.log("检查角色失败：用户未登录");
            return false;
        }

        // 管理员具有所有角色
        if (user.role === UserRole.ADMIN) {
            console.log(`管理员用户自动拥有角色: ${role}`);
            return true;
        }

        const hasAuth = user.role === role;
        console.log(`角色检查: ${role}, 用户角色: ${user.role}`);
        console.log(`检查结果: ${hasAuth}`);

        return hasAuth;
    };

    const contextValue: AuthContextType = {
        user,
        loading,
        error,
        login,
        register,
        logout,
        hasPermission,
        hasRole,
        getCaptcha,
        getOAuthUrl,
        handleOAuthCallback,
        verifyEmail,
        resendVerification,
        forgotPassword,
        resetPassword,
        changePassword,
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
