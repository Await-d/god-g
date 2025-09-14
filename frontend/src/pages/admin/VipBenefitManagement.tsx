import React from 'react';
import { Card, Typography, Space, Breadcrumb, Row, Col } from 'antd';
import { CrownOutlined, HomeOutlined, SettingOutlined } from '@ant-design/icons';
import { VipBenefitConfig } from '@/components/admin';

const { Title, Paragraph } = Typography;

/**
 * VIP权益管理页面组件
 * 提供VIP权益配置的完整管理界面
 */
const VipBenefitManagement: React.FC = () => {
    return (
        <div
            style={{
                padding: '24px',
                background: 'linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%)',
                minHeight: '100vh',
            }}
        >
            {/* 页面头部 */}
            <div style={{ marginBottom: '24px' }}>
                {/* 面包屑导航 */}
                <Breadcrumb
                    style={{ marginBottom: '16px' }}
                    items={[
                        {
                            href: '/dashboard',
                            title: (
                                <Space>
                                    <HomeOutlined />
                                    控制台
                                </Space>
                            ),
                        },
                        {
                            href: '/config',
                            title: (
                                <Space>
                                    <SettingOutlined />
                                    系统配置
                                </Space>
                            ),
                        },
                        {
                            title: (
                                <Space>
                                    <CrownOutlined />
                                    VIP权益管理
                                </Space>
                            ),
                        },
                    ]}
                />

                {/* 页面标题和描述 */}
                <Card
                    style={{
                        borderRadius: '12px',
                        background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
                        border: 'none',
                        color: 'white',
                    }}
                    bodyStyle={{ padding: '32px 24px' }}
                >
                    <Row align="middle">
                        <Col flex="auto">
                            <Space direction="vertical" size={8}>
                                <Title
                                    level={2}
                                    style={{
                                        margin: 0,
                                        color: 'white',
                                        display: 'flex',
                                        alignItems: 'center',
                                    }}
                                >
                                    <CrownOutlined
                                        style={{
                                            marginRight: 12,
                                            fontSize: '28px',
                                            color: '#ffd700',
                                        }}
                                    />
                                    VIP权益管理
                                </Title>
                                <Paragraph
                                    style={{
                                        margin: 0,
                                        color: 'rgba(255, 255, 255, 0.9)',
                                        fontSize: '16px',
                                    }}
                                >
                                    管理VIP权益配置、模板和分析数据，为不同等级的VIP用户提供差异化服务
                                </Paragraph>
                            </Space>
                        </Col>
                        <Col>
                            <div
                                style={{
                                    fontSize: '64px',
                                    color: 'rgba(255, 255, 255, 0.3)',
                                }}
                            >
                                <CrownOutlined />
                            </div>
                        </Col>
                    </Row>
                </Card>
            </div>

            {/* 主要内容区域 */}
            <VipBenefitConfig />
        </div>
    );
};

export default VipBenefitManagement;