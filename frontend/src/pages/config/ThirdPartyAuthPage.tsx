import React, { useState, useEffect } from 'react';
import { message, Typography, Space, Button } from 'antd';
import { SaveOutlined, ReloadOutlined } from '@ant-design/icons';
import ThirdPartyAuthConfig, { AuthProvider } from '../../components/config/ThirdPartyAuthConfig';

const { Title } = Typography;

// 模拟API服务
const mockApiService = {
    getAuthProviders: () => {
        return Promise.resolve([
            {
                id: 'github',
                type: 'github',
                name: 'GitHub',
                enabled: true,
                clientId: 'your-github-client-id',
                clientSecret: 'your-github-client-secret',
                redirectUri: 'http://localhost:3000/auth/github/callback',
                scope: ['user:email', 'read:user'],
                order: 0,
                autoRegister: true,
                defaultRole: 'user',
                config: {}
            },
            {
                id: 'google',
                type: 'google',
                name: 'Google',
                enabled: false,
                clientId: '',
                clientSecret: '',
                redirectUri: 'http://localhost:3000/auth/google/callback',
                scope: ['email', 'profile'],
                order: 1,
                autoRegister: true,
                defaultRole: 'user',
                config: {}
            },
            {
                id: 'wechat',
                type: 'wechat',
                name: '微信',
                enabled: false,
                clientId: '',
                clientSecret: '',
                redirectUri: 'http://localhost:3000/auth/wechat/callback',
                scope: ['snsapi_login'],
                order: 2,
                autoRegister: true,
                defaultRole: 'user',
                config: {}
            }
        ]);
    },
    saveAuthProviders: (providers: AuthProvider[]) => {
        console.log('Saving providers:', providers);
        return Promise.resolve(providers);
    }
};

const ThirdPartyAuthPage: React.FC = () => {
    const [authProviders, setAuthProviders] = useState<AuthProvider[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [saving, setSaving] = useState<boolean>(false);

    useEffect(() => {
        loadAuthProviders();
    }, []);

    const loadAuthProviders = async () => {
        setLoading(true);
        try {
            const providers = await mockApiService.getAuthProviders();
            setAuthProviders(providers);
        } catch (error) {
            console.error('加载第三方认证配置失败:', error);
            message.error('加载第三方认证配置失败');
        } finally {
            setLoading(false);
        }
    };

    const handleSaveProviders = async () => {
        setSaving(true);
        try {
            await mockApiService.saveAuthProviders(authProviders);
            message.success('保存第三方认证配置成功');
        } catch (error) {
            console.error('保存第三方认证配置失败:', error);
            message.error('保存第三方认证配置失败');
        } finally {
            setSaving(false);
        }
    };

    const handleProvidersChange = (providers: AuthProvider[]) => {
        setAuthProviders(providers);
    };

    return (
        <div className="third-party-auth-page">
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
                <Title level={4}>第三方认证管理</Title>
                <Space>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={loadAuthProviders}
                        loading={loading}
                    >
                        刷新
                    </Button>
                    <Button
                        type="primary"
                        icon={<SaveOutlined />}
                        onClick={handleSaveProviders}
                        loading={saving}
                    >
                        保存配置
                    </Button>
                </Space>
            </div>

            <ThirdPartyAuthConfig
                value={authProviders}
                onChange={handleProvidersChange}
            />
        </div>
    );
};

export default ThirdPartyAuthPage; 