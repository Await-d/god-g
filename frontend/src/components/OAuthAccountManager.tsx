import React, { useEffect, useState } from 'react';
import { Card, List, Avatar, Button, message, Tooltip, Spin, Typography, Empty } from 'antd';
import { GithubOutlined, GoogleOutlined, DeleteOutlined, LinkOutlined } from '@ant-design/icons';
import { FaGit } from 'react-icons/fa';
import { useAuth } from '@/contexts/AuthContext';
import authService from '@/services/authService';
import { OAuthAccount } from '@/types/auth';

const { Title, Text } = Typography;

// 图标映射表
const PROVIDER_ICONS = {
    github: <GithubOutlined style={{ fontSize: 24 }} />,
    google: <GoogleOutlined style={{ fontSize: 24 }} />,
    gitee: <FaGit style={{ fontSize: 20 }} />,
    wechat: <span className="iconfont icon-wechat" style={{ fontSize: 24 }} />,
    qq: <span className="iconfont icon-QQ" style={{ fontSize: 24 }} />
};

// 提供商显示名称
const PROVIDER_NAMES = {
    github: 'GitHub',
    google: 'Google',
    gitee: 'Gitee',
    wechat: '微信',
    qq: 'QQ'
};

const OAuthAccountManager: React.FC = () => {
    const { getOAuthUrl } = useAuth();
    const [accounts, setAccounts] = useState<OAuthAccount[]>([]);
    const [loading, setLoading] = useState(true);

    // 获取已绑定的第三方账号
    const fetchAccounts = async () => {
        try {
            setLoading(true);
            const data = await authService.getOAuthAccounts();
            if (data) {
                setAccounts(data);
            }
        } catch (error: any) {
            message.error('获取第三方账号失败: ' + error.message);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchAccounts();
    }, []);

    // 绑定新的第三方账号
    const handleBindAccount = async (provider: string) => {
        try {
            setLoading(true);

            // 获取当前页面URL作为回调地址
            const redirectUrl = `${window.location.origin}/oauth/callback`;

            // 获取授权URL
            const url = await getOAuthUrl(provider, redirectUrl);

            // 在新标签页中打开授权页面
            window.open(url, '_blank');

            message.info('请在新窗口中完成授权');
        } catch (error: any) {
            message.error(`获取${PROVIDER_NAMES[provider as keyof typeof PROVIDER_NAMES] || provider}登录URL失败: ${error.message}`);
        } finally {
            setLoading(false);
        }
    };

    // 解绑第三方账号
    const handleUnbindAccount = async (provider: string) => {
        try {
            setLoading(true);
            const result = await authService.unbindOAuthAccount({ provider });

            if (result) {
                message.success(`成功解绑${PROVIDER_NAMES[provider as keyof typeof PROVIDER_NAMES] || provider}账号`);
                // 刷新账号列表
                await fetchAccounts();
            }
        } catch (error: any) {
            message.error(`解绑账号失败: ${error.message}`);
        } finally {
            setLoading(false);
        }
    };

    // 要显示的提供商列表（已绑定的放前面）
    const providers = ['github', 'gitee', 'google'];

    // 过滤出已绑定的提供商
    const boundProviders = accounts.map(account => account.provider);

    // 过滤出未绑定的提供商
    const unboundProviders = providers.filter(provider => !boundProviders.includes(provider));

    return (
        <Card
            title="第三方账号关联"
            bordered={false}
            style={{ width: '100%', marginBottom: 20 }}
            extra={
                <Tooltip title="刷新">
                    <Button type="text" icon={<LinkOutlined />} onClick={fetchAccounts} />
                </Tooltip>
            }
        >
            <Spin spinning={loading}>
                {/* 已绑定的账号 */}
                {accounts.length > 0 && (
                    <>
                        <Title level={5}>已关联的账号</Title>
                        <List
                            dataSource={accounts}
                            renderItem={account => (
                                <List.Item
                                    actions={[
                                        <Button
                                            key="unbind"
                                            danger
                                            type="text"
                                            icon={<DeleteOutlined />}
                                            onClick={() => handleUnbindAccount(account.provider)}
                                        >
                                            解除绑定
                                        </Button>
                                    ]}
                                >
                                    <List.Item.Meta
                                        avatar={
                                            <Avatar
                                                src={account.avatarUrl}
                                                icon={PROVIDER_ICONS[account.provider as keyof typeof PROVIDER_ICONS]}
                                            />
                                        }
                                        title={account.displayName}
                                        description={`${PROVIDER_NAMES[account.provider as keyof typeof PROVIDER_NAMES] || account.provider} · 绑定于 ${new Date(account.bindTime).toLocaleDateString()}`}
                                    />
                                </List.Item>
                            )}
                        />
                    </>
                )}

                {/* 未绑定的账号 */}
                <div style={{ marginTop: 20 }}>
                    <Title level={5}>添加新关联</Title>
                    {unboundProviders.length > 0 ? (
                        <List
                            grid={{ gutter: 16, column: 3 }}
                            dataSource={unboundProviders}
                            renderItem={provider => (
                                <List.Item>
                                    <Card
                                        hoverable
                                        style={{ textAlign: 'center' }}
                                        onClick={() => handleBindAccount(provider)}
                                    >
                                        <div style={{ padding: '10px 0' }}>
                                            {PROVIDER_ICONS[provider as keyof typeof PROVIDER_ICONS]}
                                            <div style={{ marginTop: 10 }}>
                                                <Text>{PROVIDER_NAMES[provider as keyof typeof PROVIDER_NAMES]}</Text>
                                            </div>
                                        </div>
                                    </Card>
                                </List.Item>
                            )}
                        />
                    ) : (
                        <Empty description="您已绑定所有支持的第三方账号" />
                    )}
                </div>
            </Spin>
        </Card>
    );
};

export default OAuthAccountManager; 