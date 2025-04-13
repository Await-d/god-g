import React from 'react';
import { Button, Space, Typography, Row, Col, Divider } from 'antd';
import { ArrowLeftOutlined } from '@ant-design/icons';

const { Title, Text } = Typography;

export interface CustomPageHeaderProps {
    title: React.ReactNode;
    subTitle?: React.ReactNode;
    onBack?: () => void;
    extra?: React.ReactNode[];
    className?: string;
    style?: React.CSSProperties;
}

/**
 * 自定义页头组件
 * 支持标题、副标题、返回按钮和操作按钮
 */
const CustomPageHeader: React.FC<CustomPageHeaderProps> = ({
    title,
    subTitle,
    onBack,
    extra,
    className,
    style
}) => {
    return (
        <div
            className={`custom-page-header ${className || ''}`}
            style={{
                marginBottom: 24,
                ...style
            }}
        >
            <Row align="middle" gutter={16}>
                <Col>
                    {onBack && (
                        <Button
                            icon={<ArrowLeftOutlined />}
                            style={{
                                marginRight: 16,
                                transition: 'all 0.3s',
                                borderRadius: '50%',
                                width: 40,
                                height: 40,
                                display: 'flex',
                                alignItems: 'center',
                                justifyContent: 'center'
                            }}
                            onClick={onBack}
                            className="back-button"
                        />
                    )}
                </Col>
                <Col flex="auto">
                    <Title level={4} style={{ marginBottom: 0, fontSize: '20px', fontWeight: 600 }}>{title}</Title>
                    {subTitle && (
                        <Text type="secondary" style={{ fontSize: '14px' }}>
                            {subTitle}
                        </Text>
                    )}
                </Col>
                {extra && extra.length > 0 && (
                    <Col>
                        <Space>
                            {extra}
                        </Space>
                    </Col>
                )}
            </Row>
            <Divider style={{ marginTop: 16, marginBottom: 16 }} />

            {/* 替换样式方法 */}
            <style dangerouslySetInnerHTML={{
                __html: `
                .custom-page-header {
                  animation: fadeIn 0.5s ease;
                }
                .custom-page-header .back-button {
                  transition: all 0.3s ease;
                }
                .custom-page-header .back-button:hover {
                  transform: translateX(-4px);
                  background-color: #f0f0f0;
                }
                @keyframes fadeIn {
                  from {
                    opacity: 0;
                    transform: translateY(-10px);
                  }
                  to {
                    opacity: 1;
                    transform: translateY(0);
                  }
                }
              `}} />
        </div>
    );
};

export default CustomPageHeader; 