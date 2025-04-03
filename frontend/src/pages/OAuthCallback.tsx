import React, { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { Spin, Alert, Result, Button, message } from 'antd';
import { useAuth } from '@/contexts/AuthContext'; // 假设 AuthContext 提供处理回调的函数

const OAuthCallback: React.FC = () => {
    const location = useLocation();
    const navigate = useNavigate();
    const { handleOAuthCallback } = useAuth(); // 假设 AuthContext 提供 handleOAuthCallback
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const processCallback = async () => {
            const searchParams = new URLSearchParams(location.search);
            const code = searchParams.get('code'); // 获取授权码
            const state = searchParams.get('state'); // 获取 state (用于防止 CSRF)
            const errorParam = searchParams.get('error');
            const errorDescription = searchParams.get('error_description');

            if (errorParam) {
                setError(errorDescription || errorParam);
                setLoading(false);
                return;
            }

            if (!code) {
                setError('无效的回调：缺少授权码 (code)。');
                setLoading(false);
                return;
            }

            try {
                // 调用 AuthContext 中的函数处理回调
                // 这个函数应该包含与后端通信以验证 code 并获取用户信息的逻辑
                // await handleOAuthCallback(code, state); 

                // --- 模拟处理 --- 
                console.log('OAuth Callback - Code:', code);
                console.log('OAuth Callback - State:', state);
                await new Promise(resolve => setTimeout(resolve, 1500)); // 模拟网络请求
                // 假设处理成功
                // --- 模拟结束 ---

                message.success('第三方登录成功！');
                // 登录成功后跳转到仪表盘或其他目标页面
                navigate('/dashboard', { replace: true });

            } catch (err: any) {
                console.error('OAuth 回调处理失败:', err);
                setError(err.message || '处理第三方登录时发生错误。');
                setLoading(false);
            }
        };

        processCallback();
    }, [location, navigate, handleOAuthCallback]);

    return (
        <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh', background: '#f0f2f5' }}>
            {loading && (
                <Spin size="large" tip="处理登录中，请稍候...">
                    <div style={{ padding: '50px', background: 'rgba(0, 0, 0, 0.05)', borderRadius: '4px', width: '300px', height: '200px' }} />
                </Spin>
            )}
            {error && (
                <Result
                    status="error"
                    title="登录失败"
                    subTitle={error}
                    extra={[
                        <Button type="primary" key="login" onClick={() => navigate('/login')}>
                            返回登录页面
                        </Button>,
                    ]}
                />
            )}
        </div>
    );
};

export default OAuthCallback; 