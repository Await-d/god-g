import React, { useState, useEffect } from 'react';
import { Form, Input, Button, Typography, message, Card, Spin, Divider, Space, Tooltip } from 'antd';
import { UserOutlined, LockOutlined, MailOutlined, ApiOutlined, SafetyOutlined, EyeTwoTone, EyeInvisibleOutlined, GithubOutlined, GoogleOutlined } from '@ant-design/icons';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext'; // 假设 AuthContext 提供 register 函数
import './Login.css'; // 复用登录页面的CSS
import { FaGit } from 'react-icons/fa'; // 尝试使用 FaGit 替代 FaGitee

const { Title } = Typography;

const Register: React.FC = () => {
    const { register } = useAuth(); // 移除 getCaptcha
    const navigate = useNavigate();
    const [loading, setLoading] = useState(false);
    const [registerSuccess, setRegisterSuccess] = useState(false);
    const [form] = Form.useForm(); // 用于密码确认验证

    // 移除验证码相关状态
    // const [showCaptcha, setShowCaptcha] = useState(false);
    // const [captchaId, setCaptchaId] = useState('');
    // const [captchaImage, setCaptchaImage] = useState('');

    // 生成随机流星元素 (与Login页面相同)
    const [stars, setStars] = useState<JSX.Element[]>([]);

    // 移除获取验证码相关函数
    // const fetchCaptcha = async () => {
    //     try {
    //         const captcha = await getCaptcha();
    //         setCaptchaImage(captcha.captchaImage);
    //         setCaptchaId(captcha.captchaId);
    //     } catch (error) {
    //         console.error('获取验证码失败:', error);
    //     }
    // };

    // 移除初始加载验证码的useEffect
    // useEffect(() => {
    //     if (showCaptcha) {
    //         fetchCaptcha();
    //     }
    // }, [showCaptcha]);

    useEffect(() => {
        // 创建星星背景元素
        const newStars = Array.from({ length: 20 }).map((_, i) => {
            const top = Math.random() * 100;
            const left = Math.random() * 100;
            const size = Math.random() * 2 + 1;
            const duration = Math.random() * 5 + 2;
            const delay = Math.random() * 3;

            return (
                <div
                    key={i}
                    className="star-particle"
                    style={{
                        top: `${top}%`,
                        left: `${left}%`,
                        width: `${size}px`,
                        height: `${size}px`,
                        animationDuration: `${duration}s`,
                        animationDelay: `${delay}s`
                    }}
                />
            );
        });

        setStars(newStars);
    }, []);

    // 处理注册表单提交
    const onFinish = async (values: any) => {
        try {
            setLoading(true);
            // 使用真实的register方法，移除验证码参数
            await register(
                values.username,
                values.email,
                values.password,
                values.confirmPassword,
                undefined, // 移除验证码
                undefined  // 移除验证码ID
            );

            setRegisterSuccess(true);
            message.success('注册成功！即将进入登录页面...');

            // 添加成功动画的延迟并跳转到登录页面
            setTimeout(() => {
                navigate('/login', { replace: true });
            }, 1500);
        } catch (error: any) {
            console.error('注册失败:', error);

            // 处理后端返回的验证错误
            if (error.response && error.response.data && error.response.data.errors) {
                // 提取错误消息
                const errors = error.response.data.errors;
                const errorMessages: string[] = [];

                // 遍历所有错误字段
                for (const field in errors) {
                    if (Array.isArray(errors[field])) {
                        errors[field].forEach((msg: string) => {
                            errorMessages.push(msg);
                        });
                    }
                }

                // 显示所有错误
                if (errorMessages.length > 0) {
                    message.error(errorMessages.join('; '));
                } else {
                    message.error('注册失败: 请检查表单填写是否正确');
                }
            } else {
                // 常规错误处理
                message.error(error.message || '注册失败');
            }
        } finally {
            setLoading(false);
        }
    };

    // 处理第三方登录 (模拟) - 与 Login 页面相同
    const handleThirdPartyLogin = (provider: string) => {
        message.info(`正在通过 ${provider} 注册...`);
        // 实际应调用 AuthContext 中的函数，例如: thirdPartyLogin(provider)
    };

    return (
        <div className="login-container"> {/* 复用login的容器样式 */}
            {/* 添加动态星星元素 */}
            {stars}

            <Card className={`login-card ${registerSuccess ? 'login-success' : ''}`}> {/* 复用login的卡片样式 */}
                <Spin spinning={loading} size="large" tip="注册中...">
                    <div className="form-header">
                        <div className="logo-icon">
                            <ApiOutlined />
                        </div>
                        <Title level={2}>创建 God API 账户</Title>
                        <p>快速注册，开启您的API管理之旅</p>
                    </div>

                    <Form
                        form={form}
                        name="register"
                        onFinish={onFinish}
                        size="large"
                        layout="vertical"
                    >
                        <Form.Item
                            name="username"
                            rules={[{ required: true, message: '请输入用户名!' }, { min: 4, message: '用户名长度不能小于4位!' }]}
                            className="custom-form-item"
                        >
                            <Input
                                prefix={<UserOutlined />}
                                placeholder="用户名"
                                className="custom-input"
                                autoComplete="username"
                                disabled={registerSuccess}
                            />
                        </Form.Item>

                        <Form.Item
                            name="email"
                            rules={[
                                { required: true, message: '请输入邮箱地址!' },
                                { type: 'email', message: '请输入有效的邮箱地址!' },
                            ]}
                            className="custom-form-item"
                        >
                            <Input
                                prefix={<MailOutlined />}
                                placeholder="邮箱地址"
                                className="custom-input"
                                autoComplete="email"
                                disabled={registerSuccess}
                            />
                        </Form.Item>

                        <Form.Item
                            name="password"
                            rules={[
                                { required: true, message: '请输入密码!' },
                                {
                                    min: 6,
                                    message: '密码长度不能小于6位!'
                                }
                                // {
                                //     pattern: /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$/,
                                //     message: '密码必须包含大小写字母和数字!'
                                // }
                            ]}
                            hasFeedback
                            className="custom-form-item"
                        >
                            <Input.Password
                                prefix={<LockOutlined />}
                                placeholder="设置密码"
                                className="custom-input"
                                autoComplete="new-password"
                                disabled={registerSuccess}
                                iconRender={visible => (visible ? <EyeTwoTone /> : <EyeInvisibleOutlined />)}
                            />
                        </Form.Item>

                        <Form.Item
                            name="confirmPassword"  // 改为与后端匹配的字段名
                            dependencies={['password']} // 依赖于 password 字段
                            hasFeedback
                            rules={[
                                { required: true, message: '请确认您的密码!' },
                                // 自定义验证规则
                                ({ getFieldValue }) => ({
                                    validator(_, value) {
                                        if (!value || getFieldValue('password') === value) {
                                            return Promise.resolve();
                                        }
                                        return Promise.reject(new Error('两次输入的密码不一致!'));
                                    },
                                }),
                            ]}
                            className="custom-form-item"
                        >
                            <Input.Password
                                prefix={<LockOutlined />}
                                placeholder="确认密码"
                                className="custom-input"
                                autoComplete="new-password"
                                disabled={registerSuccess}
                                iconRender={visible => (visible ? <EyeTwoTone /> : <EyeInvisibleOutlined />)}
                            />
                        </Form.Item>

                        {/* 移除验证码组件
                        {showCaptcha && (
                            <Form.Item
                                name="captchaCode"
                                rules={[{ required: true, message: '请输入验证码!' }]}
                                className="custom-form-item"
                            >
                                <div style={{ display: 'flex' }}>
                                    <Input
                                        placeholder="验证码"
                                        className="custom-input"
                                        style={{ flex: 1, marginRight: 8 }}
                                        disabled={registerSuccess}
                                    />
                                    <div
                                        dangerouslySetInnerHTML={{ __html: captchaImage }}
                                        onClick={fetchCaptcha}
                                        style={{ cursor: 'pointer' }}
                                        title="点击刷新验证码"
                                    />
                                </div>
                            </Form.Item>
                        )}
                        */}

                        <Button
                            type="primary"
                            htmlType="submit"
                            className="login-button" // 复用登录按钮样式
                            loading={loading}
                            disabled={registerSuccess}
                            icon={registerSuccess ? <SafetyOutlined /> : null}
                        >
                            {registerSuccess ? '注册成功' : '立即注册'}
                        </Button>
                    </Form>

                    {/* 第三方注册 */}
                    <Divider className="third-party-divider">或使用以下方式注册</Divider>
                    <Space className="third-party-login-icons" align="center" size="large">
                        <Tooltip title="使用 Gitee 注册">
                            <Button
                                shape="circle"
                                icon={<FaGit />}
                                className="third-party-icon gitee"
                                onClick={() => handleThirdPartyLogin('Gitee')}
                            />
                        </Tooltip>
                        <Tooltip title="使用 GitHub 注册">
                            <Button
                                shape="circle"
                                icon={<GithubOutlined />}
                                className="third-party-icon github"
                                onClick={() => handleThirdPartyLogin('GitHub')}
                            />
                        </Tooltip>
                        <Tooltip title="使用 Google 注册">
                            <Button
                                shape="circle"
                                icon={<GoogleOutlined />}
                                className="third-party-icon google"
                                onClick={() => handleThirdPartyLogin('Google')}
                            />
                        </Tooltip>
                    </Space>

                    <div className="login-footer-link">
                        已有账户？<Link to="/login">立即登录</Link>
                    </div>

                </Spin>
            </Card>
        </div>
    );
};

export default Register; 