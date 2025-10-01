import React, { useState, useRef, useEffect } from 'react';
import {
    Card,
    Form,
    Input,
    Button,
    Space,
    Typography,
    Steps,
    Result,
    Alert,
    Row,
    Col,
    Tag,
    Divider,
    Modal,
    Spin,
    message,
    Progress,
    Avatar,
    List,
    Badge,
    Tooltip
} from 'antd';
import {
    KeyOutlined,
    CheckCircleOutlined,
    ExclamationCircleOutlined,
    GiftOutlined,
    CrownOutlined,
    ScanOutlined,
    ReloadOutlined,
    StarOutlined,
    CalendarOutlined,
    ClockCircleOutlined,
    SafetyCertificateOutlined
} from '@ant-design/icons';
import QrScanner from 'qr-scanner';
import dayjs from 'dayjs';
import activationCodeService, {
    ActivationResult,
    ActivationBenefit,
    ActivateCodeRequest
} from '@/services/activationCodeService';

const { Title, Paragraph, Text } = Typography;
const { Step } = Steps;

// 本地接口定义（用于组件内部使用）
interface LocalActivationResult {
    success: boolean;
    message: string;
    benefits?: LocalActivationBenefit[];
    expiresAt?: string;
    activationType?: string;
}

interface LocalActivationBenefit {
    id: string;
    name: string;
    description: string;
    icon?: React.ReactNode;
    value: string;
    unit?: string;
    duration?: number;
}


// 激活步骤枚举
enum ActivationStep {
    INPUT = 0,
    VERIFYING = 1,
    RESULT = 2
}

/**
 * 激活码激活页面组件
 * 为用户提供简单友好的激活码输入和激活流程
 */
const CodeActivation: React.FC = () => {
    const [form] = Form.useForm();
    const [currentStep, setCurrentStep] = useState<ActivationStep>(ActivationStep.INPUT);
    const [loading, setLoading] = useState(false);
    const [activationResult, setActivationResult] = useState<LocalActivationResult | null>(null);
    const [qrScannerVisible, setQrScannerVisible] = useState(false);
    const [inputValue, setInputValue] = useState('');
    const videoRef = useRef<HTMLVideoElement>(null);
    const qrScannerRef = useRef<QrScanner | null>(null);

    useEffect(() => {
        return () => {
            // 清理QR扫描器
            if (qrScannerRef.current) {
                qrScannerRef.current.stop();
                qrScannerRef.current.destroy();
            }
        };
    }, []);

    // 激活码验证
    const handleActivate = async (values: { activationCode: string }) => {
        setLoading(true);
        setCurrentStep(ActivationStep.VERIFYING);

        try {
            const request: ActivateCodeRequest = {
                activationCode: values.activationCode
            };

            const result = await activationCodeService.activateCode(request);

            // 转换权益数据格式以支持现有组件
            const convertedResult: LocalActivationResult = {
                ...result,
                benefits: result.benefits?.map(benefit => ({
                    ...benefit,
                    icon: (() => {
                        // 根据名称或类型选择合适的图标
                        if (benefit.name.includes('VIP') || benefit.name.includes('会员')) {
                            return <CrownOutlined style={{ color: '#faad14' }} />;
                        } else if (benefit.name.includes('API') || benefit.name.includes('配额')) {
                            return <SafetyCertificateOutlined style={{ color: '#52c41a' }} />;
                        } else if (benefit.name.includes('存储') || benefit.name.includes('空间')) {
                            return <GiftOutlined style={{ color: '#1890ff' }} />;
                        } else if (benefit.name.includes('支持') || benefit.name.includes('优先')) {
                            return <StarOutlined style={{ color: '#eb2f96' }} />;
                        }
                        return <GiftOutlined style={{ color: '#1890ff' }} />;
                    })()
                }))
            };

            setActivationResult(convertedResult);
            setCurrentStep(ActivationStep.RESULT);

            if (convertedResult.success) {
                message.success('激活成功！');
            } else {
                message.error(convertedResult.message || '激活失败');
            }
        } catch (error) {
            console.error('Activation failed:', error);

            const errorMessage = error instanceof Error ? error.message : '激活失败，请检查激活码是否正确或已过期';

            const errorResult: LocalActivationResult = {
                success: false,
                message: errorMessage
            };
            setActivationResult(errorResult);
            setCurrentStep(ActivationStep.RESULT);
            message.error(errorMessage);
        } finally {
            setLoading(false);
        }
    };

    // 启动QR码扫描
    const startQrScanner = async () => {
        setQrScannerVisible(true);

        try {
            if (videoRef.current) {
                qrScannerRef.current = new QrScanner(
                    videoRef.current,
                    (result: any) => {
                        // 处理扫描结果
                        setInputValue(result.data);
                        form.setFieldsValue({ activationCode: result.data });
                        stopQrScanner();
                        message.success('扫描成功');
                    },
                    {
                        highlightScanRegion: true,
                        highlightCodeOutline: true
                    }
                );

                await qrScannerRef.current.start();
            }
        } catch (error) {
            message.error('摄像头访问失败，请检查权限设置');
            setQrScannerVisible(false);
        }
    };

    // 停止QR码扫描
    const stopQrScanner = () => {
        if (qrScannerRef.current) {
            qrScannerRef.current.stop();
            qrScannerRef.current.destroy();
            qrScannerRef.current = null;
        }
        setQrScannerVisible(false);
    };

    // 重新开始激活
    const handleRestart = () => {
        setCurrentStep(ActivationStep.INPUT);
        setActivationResult(null);
        form.resetFields();
        setInputValue('');
    };

    // 渲染激活步骤
    const renderSteps = () => (
        <Steps current={currentStep} style={{ marginBottom: 32 }}>
            <Step
                title="输入激活码"
                description="输入或扫描激活码"
                icon={<KeyOutlined />}
            />
            <Step
                title="验证中"
                description="正在验证激活码"
                icon={loading ? <Spin size="small" /> : <CheckCircleOutlined />}
            />
            <Step
                title="激活结果"
                description="查看激活结果"
                icon={activationResult?.success ? <CheckCircleOutlined /> : <ExclamationCircleOutlined />}
            />
        </Steps>
    );

    // 渲染输入界面
    const renderInputForm = () => (
        <Card
            style={{
                maxWidth: 500,
                margin: '0 auto',
                borderRadius: '12px',
                boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)'
            }}
        >
            <div style={{ textAlign: 'center', marginBottom: 24 }}>
                <Avatar
                    size={64}
                    style={{
                        backgroundColor: '#1890ff',
                        marginBottom: 16
                    }}
                    icon={<KeyOutlined />}
                />
                <Title level={3}>激活您的权益</Title>
                <Paragraph type="secondary">
                    输入激活码或扫描二维码来激活您的专属权益
                </Paragraph>
            </div>

            <Form
                form={form}
                layout="vertical"
                onFinish={handleActivate}
                size="large"
            >
                <Form.Item
                    name="activationCode"
                    label="激活码"
                    rules={[
                        { required: true, message: '请输入激活码' },
                        { min: 8, message: '激活码长度不能少于8位' }
                    ]}
                >
                    <Input
                        placeholder="请输入激活码"
                        value={inputValue}
                        onChange={(e) => setInputValue(e.target.value)}
                        suffix={
                            <Tooltip title="扫描二维码">
                                <Button
                                    type="text"
                                    size="small"
                                    icon={<ScanOutlined />}
                                    onClick={startQrScanner}
                                />
                            </Tooltip>
                        }
                    />
                </Form.Item>

                <Form.Item>
                    <Button
                        type="primary"
                        htmlType="submit"
                        block
                        size="large"
                        icon={<GiftOutlined />}
                        loading={loading}
                    >
                        立即激活
                    </Button>
                </Form.Item>
            </Form>

            <Divider />

            <div style={{ textAlign: 'center' }}>
                <Space direction="vertical" size={4}>
                    <Text type="secondary" style={{ fontSize: 12 }}>
                        激活码格式示例：VIP2024001、TRIAL2024001
                    </Text>
                    <Text type="secondary" style={{ fontSize: 12 }}>
                        如有问题，请联系客服获取帮助
                    </Text>
                </Space>
            </div>
        </Card>
    );

    // 渲染验证中界面
    const renderVerifying = () => (
        <Card
            style={{
                maxWidth: 400,
                margin: '0 auto',
                textAlign: 'center',
                borderRadius: '12px',
                boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)'
            }}
        >
            <Space direction="vertical" size={24} style={{ width: '100%' }}>
                <Spin size="large" />
                <div>
                    <Title level={4}>验证激活码中...</Title>
                    <Paragraph type="secondary">
                        正在验证您的激活码，请稍候
                    </Paragraph>
                    <Progress percent={75} showInfo={false} strokeColor="#1890ff" />
                </div>
            </Space>
        </Card>
    );

    // 渲染激活结果界面
    const renderResult = () => {
        if (!activationResult) return null;

        return (
            <div style={{ maxWidth: 600, margin: '0 auto' }}>
                <Result
                    status={activationResult.success ? 'success' : 'error'}
                    title={activationResult.success ? '激活成功！' : '激活失败'}
                    subTitle={activationResult.message}
                    extra={[
                        <Button
                            key="restart"
                            onClick={handleRestart}
                            icon={<ReloadOutlined />}
                        >
                            再次激活
                        </Button>
                    ]}
                />

                {activationResult.success && activationResult.benefits && (
                    <Card
                        title="您获得的权益"
                        style={{ marginTop: 24 }}
                    >
                        {activationResult.expiresAt && (
                            <Alert
                                message={
                                    <Space>
                                        <CalendarOutlined />
                                        权益有效期至：{dayjs(activationResult.expiresAt).format('YYYY年MM月DD日')}
                                    </Space>
                                }
                                type="info"
                                showIcon={false}
                                style={{ marginBottom: 16 }}
                            />
                        )}

                        <List
                            dataSource={activationResult.benefits}
                            renderItem={(benefit) => (
                                <List.Item>
                                    <List.Item.Meta
                                        avatar={
                                            <Avatar
                                                size={40}
                                                style={{ backgroundColor: '#f0f0f0' }}
                                                icon={benefit.icon}
                                            />
                                        }
                                        title={
                                            <Space>
                                                {benefit.name}
                                                <Badge
                                                    count={`${benefit.value}${benefit.unit || ''}`}
                                                    style={{
                                                        backgroundColor: '#52c41a',
                                                        color: 'white'
                                                    }}
                                                />
                                            </Space>
                                        }
                                        description={
                                            <div>
                                                <Text type="secondary">{benefit.description}</Text>
                                                {benefit.duration && (
                                                    <div style={{ marginTop: 4 }}>
                                                        <Tag
                                                            icon={<ClockCircleOutlined />}
                                                            color="blue"
                                                        >
                                                            有效期 {benefit.duration} 天
                                                        </Tag>
                                                    </div>
                                                )}
                                            </div>
                                        }
                                    />
                                </List.Item>
                            )}
                        />
                    </Card>
                )}
            </div>
        );
    };

    return (
        <div
            style={{
                minHeight: '100vh',
                background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
                padding: '40px 24px'
            }}
        >
            <div style={{ maxWidth: 800, margin: '0 auto' }}>
                {/* 页面标题 */}
                <div style={{ textAlign: 'center', marginBottom: 40 }}>
                    <Title
                        level={1}
                        style={{
                            color: 'white',
                            fontSize: 48,
                            fontWeight: 'bold',
                            marginBottom: 16,
                            textShadow: '0 2px 4px rgba(0, 0, 0, 0.3)'
                        }}
                    >
                        激活您的权益
                    </Title>
                    <Paragraph
                        style={{
                            color: 'rgba(255, 255, 255, 0.9)',
                            fontSize: 18
                        }}
                    >
                        使用激活码解锁专属功能和服务
                    </Paragraph>
                </div>

                {/* 步骤指示器 */}
                <Card style={{ marginBottom: 32, borderRadius: '12px' }}>
                    {renderSteps()}
                </Card>

                {/* 主要内容 */}
                {currentStep === ActivationStep.INPUT && renderInputForm()}
                {currentStep === ActivationStep.VERIFYING && renderVerifying()}
                {currentStep === ActivationStep.RESULT && renderResult()}
            </div>

            {/* QR码扫描模态框 */}
            <Modal
                title="扫描激活码二维码"
                open={qrScannerVisible}
                onCancel={stopQrScanner}
                footer={[
                    <Button key="cancel" onClick={stopQrScanner}>
                        取消
                    </Button>
                ]}
                width={400}
            >
                <div style={{ textAlign: 'center' }}>
                    <video
                        ref={videoRef}
                        style={{
                            width: '100%',
                            maxWidth: 300,
                            height: 200,
                            borderRadius: '8px',
                            border: '2px solid #1890ff'
                        }}
                    />
                    <div style={{ marginTop: 16 }}>
                        <Text type="secondary">
                            将摄像头对准二维码进行扫描
                        </Text>
                    </div>
                </div>
            </Modal>
        </div>
    );
};

export default CodeActivation;