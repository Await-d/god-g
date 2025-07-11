import React, { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { Result, Spin } from 'antd';
import { useAuth } from '@/contexts/AuthContext';

const OAuthCallback: React.FC = () => {
    const location = useLocation();
    const navigate = useNavigate();
    const { handleOAuthCallback } = useAuth();
    const [error, setError] = useState<string | null>(null);
    const [processing, setProcessing] = useState(true);

    useEffect(() => {
        const processOAuthCallback = async () => {
            try {
                // 从URL查询参数中获取provider、code和state
                const params = new URLSearchParams(location.search);
                const code = params.get('code');
                const state = params.get('state');

                // 从路径中提取提供商信息 - 假设路径是 /oauth/callback/:provider
                let provider = location.pathname.split('/').pop();

                // 如果路径中没有提供商信息，则尝试从state中获取
                if (!provider && state) {
                    try {
                        // state参数可能包含提供商信息，例如: github:randomstring
                        const stateParts = state.split(':');
                        if (stateParts.length > 1) {
                            provider = stateParts[0];
                        }
                    } catch (e) {
                        console.error('解析state参数失败', e);
                    }
                }

                // 默认使用通用提供商
                if (!provider) {
                    provider = 'generic';
                }

                // 验证必要参数
                if (!code) {
                    throw new Error('缺少必要的授权码参数');
                }

                // 处理OAuth回调
                await handleOAuthCallback(provider, code, state || undefined);

                // 登录成功，重定向到主页
                setTimeout(() => {
                    navigate('/dashboard', { replace: true });
                }, 1000);
            } catch (err: any) {
                console.error('处理OAuth回调失败', err);
                setError(err.message || '第三方登录失败');
            } finally {
                setProcessing(false);
            }
        };

        processOAuthCallback();
    }, [location, navigate, handleOAuthCallback]);

    if (processing) {
        return (
            <div style={{
                display: 'flex',
                justifyContent: 'center',
                alignItems: 'center',
                height: '100vh',
                flexDirection: 'column',
                background: 'linear-gradient(135deg, #1a237e 0%, #283593 100%)'
            }}>
                <Spin size="large" />
                <p style={{ marginTop: 20, color: 'white' }}>正在处理第三方登录，请稍候...</p>
            </div>
        );
    }

    if (error) {
        return (
            <Result
                status="error"
                title="登录失败"
                subTitle={error}
                extra={[
                    <button
                        key="back"
                        onClick={() => navigate('/login')}
                        style={{
                            padding: '10px 20px',
                            border: 'none',
                            borderRadius: '4px',
                            background: '#1890ff',
                            color: 'white',
                            cursor: 'pointer'
                        }}
                    >
                        返回登录页
                    </button>,
                ]}
            />
        );
    }

    return (
        <div style={{
            display: 'flex',
            justifyContent: 'center',
            alignItems: 'center',
            height: '100vh',
            flexDirection: 'column',
            background: 'linear-gradient(135deg, #1a237e 0%, #283593 100%)'
        }}>
            <Result
                status="success"
                title="登录成功"
                subTitle="正在为您跳转到系统首页..."
            />
        </div>
    );
};

export default OAuthCallback; 