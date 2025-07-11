import React, { useState, useEffect } from 'react';
import {
    Form, Select, Input, Button, Card, message, Typography,
    Row, Col, Space, Tooltip, Divider, Alert, Switch
} from 'antd';
import {
    SaveOutlined, ReloadOutlined, DatabaseOutlined, CloudServerOutlined,
    FolderOpenOutlined, HddOutlined
} from '@ant-design/icons';

const { Title, Text } = Typography;
const { Option } = Select;

// 存储驱动类型
type StorageDriver = 'local' | 's3' | 'oss' | 'cos';

// 存储设置接口
interface StorageSettings {
    driver: StorageDriver; // 当前使用的存储驱动

    // 本地存储配置
    local?: {
        root: string;       // 存储根目录
        url?: string;       // 可选的公开访问 URL 前缀
    };

    // AWS S3 配置
    s3?: {
        key: string;        // Access Key ID
        secret: string;     // Secret Access Key
        region: string;     // 区域
        bucket: string;     // Bucket 名称
        url?: string;       // 可选的自定义域名或 CloudFront URL
        endpoint?: string;  // 可选的 Endpoint (用于兼容 S3 的服务)
    };

    // 阿里云 OSS 配置
    oss?: {
        accessKeyId: string;
        accessKeySecret: string;
        endpoint: string;   // 例如：oss-cn-hangzhou.aliyuncs.com
        bucket: string;
        url?: string;       // 可选的自定义域名
        isCname?: boolean;  // 自定义域名是否 CNAME
    };

    // 腾讯云 COS 配置
    cos?: {
        secretId: string;
        secretKey: string;
        region: string;     // 例如：ap-guangzhou
        bucket: string;
        url?: string;       // 可选的自定义域名
        appId?: string;     // 可选，部分场景需要
    };
}

// 模拟API服务
const mockStorageService = {
    getStorageSettings: (): Promise<StorageSettings> => {
        // 默认使用本地存储
        return Promise.resolve({
            driver: 'local',
            local: {
                root: '/app/storage/public',
                url: '/storage'
            },
            s3: { key: '', secret: '', region: 'us-east-1', bucket: '' },
            oss: { accessKeyId: '', accessKeySecret: '', endpoint: 'oss-cn-hangzhou.aliyuncs.com', bucket: '' },
            cos: { secretId: '', secretKey: '', region: 'ap-guangzhou', bucket: '' }
        });
    },
    saveStorageSettings: (settings: StorageSettings): Promise<StorageSettings> => {
        console.log('Saving Storage Settings:', settings);
        return Promise.resolve(settings);
    }
};

// 存储管理页面组件
const StorageManagementPage: React.FC = () => {
    const [settings, setSettings] = useState<StorageSettings | null>(null);
    const [loading, setLoading] = useState(false);
    const [saving, setSaving] = useState(false);
    const [form] = Form.useForm();
    const [selectedDriver, setSelectedDriver] = useState<StorageDriver>('local');

    // 加载设置数据
    const loadSettings = async () => {
        setLoading(true);
        try {
            const data = await mockStorageService.getStorageSettings();
            setSettings(data);
            setSelectedDriver(data.driver);
            // 将各驱动的配置平铺到表单值中，以便 Form 能正确处理
            form.setFieldsValue({
                driver: data.driver,
                ...data.local,
                ...data.s3,
                ...data.oss,
                ...data.cos
            });
        } catch (error) {
            console.error('加载存储设置失败:', error);
            message.error('加载存储设置失败');
        } finally {
            setLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadSettings();
    }, []);

    // 保存设置
    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            const driver = values.driver;
            const newSettings: StorageSettings = {
                driver,
                local: driver === 'local' ? { root: values.root, url: values.url } : undefined,
                s3: driver === 's3' ? {
                    key: values.key,
                    secret: values.secret,
                    region: values.region,
                    bucket: values.bucket,
                    url: values.s3Url,
                    endpoint: values.s3Endpoint
                } : undefined,
                oss: driver === 'oss' ? {
                    accessKeyId: values.accessKeyId,
                    accessKeySecret: values.accessKeySecret,
                    endpoint: values.ossEndpoint,
                    bucket: values.ossBucket,
                    url: values.ossUrl,
                    isCname: values.isCname
                } : undefined,
                cos: driver === 'cos' ? {
                    secretId: values.secretId,
                    secretKey: values.secretKey,
                    region: values.cosRegion,
                    bucket: values.cosBucket,
                    url: values.cosUrl,
                    appId: values.appId
                } : undefined,
            };

            setSaving(true);
            await mockStorageService.saveStorageSettings(newSettings);
            setSettings(newSettings);
            message.success('存储设置保存成功');
        } catch (error) {
            console.error('保存存储设置失败:', error);
            message.error('保存存储设置失败');
        } finally {
            setSaving(false);
        }
    };

    // 驱动切换时更新状态
    const handleDriverChange = (value: StorageDriver) => {
        setSelectedDriver(value);
    };

    if (loading || !settings) {
        return <Card><Text>加载中...</Text></Card>;
    }

    // 根据选择的驱动显示不同的配置项
    const renderDriverSettings = () => {
        switch (selectedDriver) {
            case 'local':
                return (
                    <>
                        <Divider orientation="left" plain><FolderOpenOutlined /> 本地存储配置</Divider>
                        <Form.Item
                            name="root"
                            label="存储根目录"
                            rules={[{ required: true, message: '请输入存储根目录' }]}
                            tooltip="服务器上用于存储文件的绝对路径"
                        >
                            <Input placeholder="例如：/var/www/storage 或 D:\storage" />
                        </Form.Item>
                        <Form.Item
                            name="url"
                            label="公开访问 URL 前缀 (可选)"
                            tooltip="如果文件需要通过 URL 访问，请设置此前缀"
                        >
                            <Input placeholder="例如：/storage 或 https://cdn.example.com/storage" />
                        </Form.Item>
                        <Alert
                            message="使用本地存储时，请确保 Web 服务器有权访问根目录，并配置正确的 URL 访问规则。"
                            type="warning"
                            showIcon
                        />
                    </>
                );
            case 's3':
                return (
                    <>
                        <Divider orientation="left" plain><CloudServerOutlined /> AWS S3 配置</Divider>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="key"
                                    label="Access Key ID"
                                    rules={[{ required: true, message: '请输入 Access Key ID' }]}
                                >
                                    <Input.Password placeholder="您的 AWS Access Key ID" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="secret"
                                    label="Secret Access Key"
                                    rules={[{ required: true, message: '请输入 Secret Access Key' }]}
                                >
                                    <Input.Password placeholder="您的 AWS Secret Access Key" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="region"
                                    label="区域 (Region)"
                                    rules={[{ required: true, message: '请输入 S3 区域' }]}
                                >
                                    <Input placeholder="例如：us-east-1" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="bucket"
                                    label="Bucket 名称"
                                    rules={[{ required: true, message: '请输入 Bucket 名称' }]}
                                >
                                    <Input placeholder="您的 S3 Bucket 名称" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Form.Item
                            name="s3Url"
                            label="自定义 URL 前缀 (可选)"
                            tooltip="例如：CloudFront URL 或自定义域名"
                        >
                            <Input placeholder="https://cdn.example.com" />
                        </Form.Item>
                        <Form.Item
                            name="s3Endpoint"
                            label="自定义 Endpoint (可选)"
                            tooltip="用于兼容 S3 的其他服务，如 MinIO"
                        >
                            <Input placeholder="https://minio.example.com" />
                        </Form.Item>
                    </>
                );
            case 'oss':
                return (
                    <>
                        <Divider orientation="left" plain><CloudServerOutlined /> 阿里云 OSS 配置</Divider>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="accessKeyId"
                                    label="AccessKey ID"
                                    rules={[{ required: true, message: '请输入 AccessKey ID' }]}
                                >
                                    <Input.Password placeholder="您的阿里云 AccessKey ID" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="accessKeySecret"
                                    label="AccessKey Secret"
                                    rules={[{ required: true, message: '请输入 AccessKey Secret' }]}
                                >
                                    <Input.Password placeholder="您的阿里云 AccessKey Secret" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="ossEndpoint"
                                    label="Endpoint"
                                    rules={[{ required: true, message: '请输入 Endpoint' }]}
                                >
                                    <Input placeholder="例如：oss-cn-hangzhou.aliyuncs.com" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="bucket"
                                    label="Bucket 名称"
                                    rules={[{ required: true, message: '请输入 Bucket 名称' }]}
                                >
                                    <Input placeholder="您的 OSS Bucket 名称" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="ossUrl"
                                    label="自定义域名 (可选)"
                                    tooltip="用于访问文件的自定义域名"
                                >
                                    <Input placeholder="https://oss.example.com" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="isCname"
                                    label="自定义域名是否 CNAME"
                                    valuePropName="checked"
                                    tooltip="如果自定义域名使用 CNAME 解析到 OSS，请勾选此项"
                                >
                                    <Switch />
                                </Form.Item>
                            </Col>
                        </Row>
                    </>
                );
            case 'cos':
                return (
                    <>
                        <Divider orientation="left" plain><CloudServerOutlined /> 腾讯云 COS 配置</Divider>
                        <Row gutter={24}>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="secretId"
                                    label="SecretId"
                                    rules={[{ required: true, message: '请输入 SecretId' }]}
                                >
                                    <Input.Password placeholder="您的腾讯云 SecretId" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={12}>
                                <Form.Item
                                    name="secretKey"
                                    label="SecretKey"
                                    rules={[{ required: true, message: '请输入 SecretKey' }]}
                                >
                                    <Input.Password placeholder="您的腾讯云 SecretKey" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Row gutter={24}>
                            <Col xs={24} md={8}>
                                <Form.Item
                                    name="cosRegion"
                                    label="区域 (Region)"
                                    rules={[{ required: true, message: '请输入区域' }]}
                                >
                                    <Input placeholder="例如：ap-guangzhou" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={8}>
                                <Form.Item
                                    name="bucket"
                                    label="Bucket 名称"
                                    rules={[{ required: true, message: '请输入 Bucket 名称' }]}
                                >
                                    <Input placeholder="格式：your-bucket-appid" />
                                </Form.Item>
                            </Col>
                            <Col xs={24} md={8}>
                                <Form.Item
                                    name="appId"
                                    label="APPID (可选)"
                                    tooltip="部分操作可能需要填写"
                                >
                                    <Input placeholder="您的腾讯云 APPID" />
                                </Form.Item>
                            </Col>
                        </Row>
                        <Form.Item
                            name="cosUrl"
                            label="自定义访问域名 (可选)"
                        >
                            <Input placeholder="https://cos.example.com" />
                        </Form.Item>
                    </>
                );
            default:
                return null;
        }
    };

    return (
        <div className="storage-management-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Title level={4}>存储管理</Title>
                <Space>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={loadSettings}
                        loading={loading}
                    >
                        刷新
                    </Button>
                    <Button
                        type="primary"
                        icon={<SaveOutlined />}
                        onClick={handleSave}
                        loading={saving}
                    >
                        保存设置
                    </Button>
                </Space>
            </div>

            <Card>
                <Form
                    form={form}
                    layout="vertical"
                    // 使用 initialValues 设置初始值，驱动切换时不会丢失其他驱动的输入
                    initialValues={{
                        driver: settings.driver,
                        ...settings.local,
                        ...settings.s3,
                        ...settings.oss,
                        ...settings.cos,
                        // 重命名 URL 和 Endpoint 字段以避免冲突
                        s3Url: settings.s3?.url,
                        s3Endpoint: settings.s3?.endpoint,
                        ossUrl: settings.oss?.url,
                        ossEndpoint: settings.oss?.endpoint,
                        cosUrl: settings.cos?.url,
                        cosRegion: settings.cos?.region
                    }}
                >
                    <Divider orientation="left" plain>
                        <Space><DatabaseOutlined /> 存储驱动选择</Space>
                    </Divider>
                    <Form.Item
                        name="driver"
                        label="选择存储驱动"
                        rules={[{ required: true, message: '请选择存储驱动' }]}
                    >
                        <Select style={{ maxWidth: 300 }} onChange={handleDriverChange}>
                            <Option value="local"><HddOutlined /> 本地存储</Option>
                            <Option value="s3"><CloudServerOutlined /> AWS S3</Option>
                            <Option value="oss"><CloudServerOutlined /> 阿里云 OSS</Option>
                            <Option value="cos"><CloudServerOutlined /> 腾讯云 COS</Option>
                        </Select>
                    </Form.Item>

                    {/* 渲染当前驱动的配置项 */}
                    {renderDriverSettings()}

                </Form>
            </Card>
        </div>
    );
};

export default StorageManagementPage; 