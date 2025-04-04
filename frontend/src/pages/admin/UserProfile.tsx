import React, { useState, useEffect, useRef } from 'react';
import {
    Card,
    Row,
    Col,
    Avatar,
    Typography,
    Tabs,
    Form,
    Input,
    Button,
    message,
    Divider,
    Upload,
    Switch,
    Tag,
    Descriptions
} from 'antd';
import {
    UserOutlined,
    MailOutlined,
    LockOutlined,
    UploadOutlined,
    BellOutlined,
    SafetyCertificateOutlined,
    ApiOutlined
} from '@ant-design/icons';
import { useAuth } from '@/contexts/AuthContext';
import type { TabsProps } from 'antd';
import type { UploadProps } from 'antd';
import { getUserProfile, updateUserProfile, uploadAvatar } from '@/services/userService';
import { UserProfileResponse } from '@/services/userService';

const { Title, Paragraph } = Typography;

// 包裹表单组件
const PasswordChangeForm = () => {
    const [form] = Form.useForm();

    const handlePasswordChange = async (values: any) => {
        try {
            // 这里实现API调用，修改密码
            console.log('密码修改信息:', values);
            message.success('密码修改成功');
            form.resetFields();
        } catch (error) {
            message.error('密码修改失败，请重试');
        }
    };

    return (
        <Form form={form} layout="vertical" onFinish={handlePasswordChange}>
            <Form.Item
                name="oldPassword"
                label="当前密码"
                rules={[{ required: true, message: '请输入当前密码' }]}
            >
                <Input.Password placeholder="当前密码" />
            </Form.Item>

            <Form.Item
                name="newPassword"
                label="新密码"
                rules={[
                    { required: true, message: '请输入新密码' },
                    { min: 8, message: '密码长度不能少于8个字符' }
                ]}
            >
                <Input.Password placeholder="新密码" />
            </Form.Item>

            <Form.Item
                name="confirmPassword"
                label="确认新密码"
                dependencies={['newPassword']}
                rules={[
                    { required: true, message: '请确认新密码' },
                    ({ getFieldValue }) => ({
                        validator(_, value) {
                            if (!value || getFieldValue('newPassword') === value) {
                                return Promise.resolve();
                            }
                            return Promise.reject(new Error('两次输入的密码不一致'));
                        },
                    }),
                ]}
            >
                <Input.Password placeholder="确认新密码" />
            </Form.Item>

            <Form.Item>
                <Button type="primary" htmlType="submit">
                    更新密码
                </Button>
            </Form.Item>
        </Form>
    );
};

// 通知设置表单组件
const NotificationSettingsForm = () => {
    const [form] = Form.useForm();

    const handleNotificationSave = () => {
        message.success('通知设置已保存');
    };

    return (
        <Form form={form} layout="vertical" onFinish={handleNotificationSave}>
            <Form.Item name="emailNotifications" label="邮件通知">
                <Switch defaultChecked />
            </Form.Item>

            <Form.Item name="systemNotifications" label="系统通知">
                <Switch defaultChecked />
            </Form.Item>

            <Form.Item name="securityAlerts" label="安全提醒">
                <Switch defaultChecked />
            </Form.Item>

            <Form.Item name="updateNotifications" label="系统更新通知">
                <Switch defaultChecked />
            </Form.Item>

            <Form.Item>
                <Button type="primary" htmlType="submit">
                    保存设置
                </Button>
            </Form.Item>
        </Form>
    );
};

// 创建个人资料表单组件
const ProfileForm = ({ profileData, onFinish, onCancel, uploadProps }: {
    profileData: UserProfileResponse | null,
    onFinish: (values: any) => void,
    onCancel: () => void,
    uploadProps: UploadProps
}) => {
    const [form] = Form.useForm();

    // 更新表单数据
    useEffect(() => {
        if (profileData) {
            form.setFieldsValue({
                username: profileData.username,
                email: profileData.email || '',
            });
        }
    }, [profileData, form]);

    return (
        <Form
            form={form}
            layout="vertical"
            onFinish={onFinish}
        >
            <Row gutter={[16, 16]} align="middle">
                <Col span={24} style={{ textAlign: 'center', marginBottom: 20 }}>
                    <Avatar
                        size={100}
                        icon={<UserOutlined />}
                        src={profileData?.avatar || null}
                    />
                    <div style={{ marginTop: 10 }}>
                        <Upload {...uploadProps}>
                            <Button icon={<UploadOutlined />}>更换头像</Button>
                        </Upload>
                    </div>
                </Col>
            </Row>

            <Form.Item
                name="username"
                label="用户名"
                rules={[{ required: true, message: '请输入用户名' }]}
            >
                <Input prefix={<UserOutlined />} placeholder="用户名" />
            </Form.Item>

            <Form.Item
                name="email"
                label="邮箱"
                rules={[
                    { required: true, message: '请输入邮箱' },
                    { type: 'email', message: '请输入有效的邮箱地址' }
                ]}
            >
                <Input prefix={<MailOutlined />} placeholder="邮箱" />
            </Form.Item>

            <Form.Item>
                <Button type="primary" htmlType="submit">
                    保存
                </Button>
                <Button style={{ marginLeft: 8 }} onClick={onCancel}>
                    取消
                </Button>
            </Form.Item>
        </Form>
    );
};

const UserProfile: React.FC = () => {
    const { user } = useAuth();
    const [isEditing, setIsEditing] = useState(false);
    const [loading, setLoading] = useState(false);
    const [profileData, setProfileData] = useState<UserProfileResponse | null>(null);

    // 加载用户资料
    const fetchUserProfile = async () => {
        try {
            setLoading(true);
            const response = await getUserProfile();

            // API返回的response已经是解包后的data
            setProfileData(response);
        } catch (error) {
            console.error('获取用户资料失败', error);
            message.error('获取用户资料失败');
        } finally {
            setLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        fetchUserProfile();
    }, []);

    // 保存个人信息
    const handleSaveProfile = async (values: any) => {
        try {
            setLoading(true);
            const response = await updateUserProfile(values);

            // API返回的response已经是解包后的data
            setProfileData(response);
            message.success('个人信息更新成功');
            setIsEditing(false);
        } catch (error) {
            console.error('保存个人信息失败', error);
            message.error('保存失败，请重试');
        } finally {
            setLoading(false);
        }
    };

    // 头像上传
    const uploadProps: UploadProps = {
        name: 'file',
        action: '/api/upload/avatar', // 实际API端点
        headers: {
            authorization: `Bearer ${localStorage.getItem('token')}`,
        },
        showUploadList: false,
        beforeUpload: (file) => {
            const isPNG = file.type === 'image/png';
            const isJPG = file.type === 'image/jpeg';
            const isJPEG = file.type === 'image/jpeg';
            const isGIF = file.type === 'image/gif';
            const isLt2M = file.size / 1024 / 1024 < 2;

            if (!(isPNG || isJPG || isJPEG || isGIF)) {
                message.error('只能上传PNG/JPG/JPEG/GIF格式的图片!');
                return Upload.LIST_IGNORE;
            }

            if (!isLt2M) {
                message.error('图片必须小于2MB!');
                return Upload.LIST_IGNORE;
            }

            return true;
        },
        customRequest: async ({ file, onSuccess, onError }) => {
            try {
                const response = await uploadAvatar(file as File);
                // API返回的response已经是解包后的data
                if (response) {
                    // 更新头像URL
                    setProfileData(prev => {
                        if (prev) {
                            return {
                                ...prev,
                                avatar: response
                            };
                        }
                        return prev;
                    });
                    message.success('头像上传成功');
                    onSuccess?.(response);
                } else {
                    message.error('上传失败');
                    onError?.(new Error('上传失败'));
                }
            } catch (error) {
                message.error('头像上传失败');
                onError?.(error as Error);
            }
        },
    };

    // 标签页配置
    const items: TabsProps['items'] = [
        {
            key: 'basic',
            label: (
                <span>
                    <UserOutlined />
                    基本信息
                </span>
            ),
            children: (
                <Card variant="borderless">
                    {!isEditing ? (
                        <>
                            <Row gutter={[16, 16]} align="middle">
                                <Col span={24} style={{ textAlign: 'center', marginBottom: 20 }}>
                                    <Avatar
                                        size={100}
                                        icon={<UserOutlined />}
                                        src={profileData?.avatar || null}
                                    />
                                    <div style={{ marginTop: 10 }}>
                                        <Upload {...uploadProps}>
                                            <Button type="link" icon={<UploadOutlined />}>
                                                更换头像
                                            </Button>
                                        </Upload>
                                    </div>
                                </Col>
                            </Row>

                            <Descriptions column={1} bordered>
                                <Descriptions.Item label="用户名">{profileData?.username}</Descriptions.Item>
                                <Descriptions.Item label="邮箱">{profileData?.email || '未设置'}</Descriptions.Item>
                                <Descriptions.Item label="角色">
                                    {profileData?.roles?.map((role: string) => (
                                        <Tag color={role === 'admin' ? 'red' : 'blue'} key={role}>
                                            {role === 'admin' ? '管理员' : '普通用户'}
                                        </Tag>
                                    ))}
                                </Descriptions.Item>
                                <Descriptions.Item label="注册时间">
                                    {profileData?.createdAt ? new Date(profileData.createdAt).toLocaleString() : '未知'}
                                </Descriptions.Item>
                                <Descriptions.Item label="最后登录">
                                    {profileData?.lastLoginAt ? new Date(profileData.lastLoginAt).toLocaleString() : '未知'}
                                </Descriptions.Item>
                                <Descriptions.Item label="邮箱验证">
                                    {profileData?.isEmailVerified ?
                                        <Tag color="green">已验证</Tag> :
                                        <Tag color="orange">未验证</Tag>
                                    }
                                </Descriptions.Item>
                            </Descriptions>

                            <div style={{ marginTop: 20, textAlign: 'center' }}>
                                <Button type="primary" onClick={() => setIsEditing(true)}>
                                    编辑信息
                                </Button>
                            </div>
                        </>
                    ) : (
                        <ProfileForm
                            profileData={profileData}
                            onFinish={handleSaveProfile}
                            onCancel={() => setIsEditing(false)}
                            uploadProps={uploadProps}
                        />
                    )}
                </Card>
            ),
        },
        {
            key: 'security',
            label: (
                <span>
                    <LockOutlined />
                    安全设置
                </span>
            ),
            children: (
                <Card variant="borderless">
                    <Title level={4}>修改密码</Title>
                    <PasswordChangeForm />

                    <Divider />

                    <Title level={4}>账号安全</Title>
                    <Descriptions column={1} bordered>
                        <Descriptions.Item label="两步验证">
                            <Switch defaultChecked={false} />
                            <span style={{ marginLeft: 8 }}>未启用</span>
                        </Descriptions.Item>
                        <Descriptions.Item label="登录通知">
                            <Switch defaultChecked />
                            <span style={{ marginLeft: 8 }}>已启用</span>
                        </Descriptions.Item>
                    </Descriptions>
                </Card>
            ),
        },
        {
            key: 'tokens',
            label: (
                <span>
                    <ApiOutlined />
                    API 令牌
                </span>
            ),
            children: (
                <Card variant="borderless">
                    <Title level={4}>您的API访问令牌</Title>
                    <Paragraph>
                        API令牌用于第三方应用访问您的账号。请谨慎管理您的令牌。
                    </Paragraph>

                    <Card
                        type="inner"
                        title="个人访问令牌"
                        extra={<Button type="primary" size="small">创建新令牌</Button>}
                    >
                        <p>您当前没有任何活跃的API令牌</p>
                    </Card>
                </Card>
            ),
        },
        {
            key: 'notify',
            label: (
                <span>
                    <BellOutlined />
                    通知设置
                </span>
            ),
            children: (
                <Card variant="borderless">
                    <Title level={4}>通知偏好设置</Title>
                    <NotificationSettingsForm />
                </Card>
            ),
        },
    ];

    return (
        <div className="user-profile-container" style={{ padding: '24px' }}>
            <Row gutter={[24, 24]}>
                <Col span={24}>
                    <Card>
                        <Row align="middle" gutter={24}>
                            <Col>
                                <Avatar
                                    size={64}
                                    icon={<UserOutlined />}
                                    src={profileData?.avatar || null}
                                />
                            </Col>
                            <Col>
                                <Title level={4} style={{ margin: 0 }}>
                                    {profileData?.username || '用户'}的个人中心
                                </Title>
                                <div>
                                    {profileData?.roles?.map((role: string) => (
                                        <Tag color={role === 'admin' ? 'red' : 'blue'} key={role}>
                                            {role === 'admin' ? '管理员' : '普通用户'}
                                        </Tag>
                                    ))}
                                    {profileData?.isEmailVerified && <Tag color="green">已验证</Tag>}
                                </div>
                            </Col>
                        </Row>
                    </Card>
                </Col>

                <Col span={24}>
                    <Tabs defaultActiveKey="basic" items={items} tabPosition="left" />
                </Col>
            </Row>
        </div>
    );
};

export default UserProfile;
