/*
 * @Author: Await
 * @Date: 2025-04-02 20:28:53
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 20:24:15
 * @Description: 请填写简介
 */
import React, { useState, useEffect } from 'react';
import { Form, Input, Button, Typography, message, Card, Spin, Tooltip, Space, Divider, Checkbox } from 'antd';
import { UserOutlined, LockOutlined, ApiOutlined, SafetyOutlined, EyeTwoTone, EyeInvisibleOutlined, GithubOutlined, GoogleOutlined } from '@ant-design/icons';
import { useNavigate, useLocation, Link } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import { FaGit } from 'react-icons/fa';
import './Login.css';

const { Title } = Typography;

const Login: React.FC = () => {
    const { login, getOAuthUrl } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const [loading, setLoading] = useState(false);
    const [loginSuccess, setLoginSuccess] = useState(false);

    // 获取重定向URL，如果没有则默认跳转到首页
    const from = location.state?.from?.pathname || '/';

    // 处理登录表单提交
    const onFinish = async (values: { username: string; password: string; rememberMe?: boolean; }) => {
        try {
            setLoading(true);

            await login(
                values.username,
                values.password,
                values.rememberMe,
                undefined,
                undefined
            );

            setLoginSuccess(true);
            message.success('登录成功');

            // 登录成功，重定向到原来的页面或默认页面
            const redirectPath = localStorage.getItem('redirectPath') || '/dashboard';
            localStorage.removeItem('redirectPath'); // 使用后删除
            console.log('登录成功，重定向到：', redirectPath);
            navigate(redirectPath);
        } catch (error: any) {
            console.error('登录失败:', error);
            message.error(error.message || '登录失败');
        } finally {
            setLoading(false);
        }
    };

    // 生成随机流星元素
    const [stars, setStars] = useState<JSX.Element[]>([]);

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

    // 处理第三方登录
    const handleThirdPartyLogin = async (provider: string) => {
        try {
            setLoading(true);
            message.loading(`正在通过 ${provider} 登录...`, 1);

            // 获取当前页面URL作为回调地址
            const redirectUrl = `${window.location.origin}/oauth/callback`;

            // 获取授权URL
            const url = await getOAuthUrl(provider, redirectUrl);

            // 跳转到授权页面
            window.location.href = url;
        } catch (error: any) {
            message.error(`${provider}登录失败: ${error.message}`);
            setLoading(false);
        }
    };

    return (
        <div className="login-container">
            {/* 添加动态星星元素 */}
            {stars}

            <Card className={`login-card ${loginSuccess ? 'login-success' : ''}`}>
                <Spin spinning={loading} size="large" tip="登录中...">
                    <div className="form-header">
                        <div className="logo-icon">
                            <ApiOutlined />
                        </div>
                        <Title level={2}>God API 管理系统</Title>
                        <p>输入您的账号和密码登录系统</p>
                    </div>

                    <Form
                        name="login"
                        initialValues={{ rememberMe: true }}
                        onFinish={onFinish}
                        size="large"
                        layout="vertical"
                    >
                        <Form.Item>
                            <Form.Item
                                name="username"
                                rules={[{ required: true, message: '请输入用户名!' }]}
                                noStyle
                            >
                                <Input
                                    prefix={<UserOutlined />}
                                    placeholder="用户名或邮箱"
                                    className="custom-input"
                                    autoComplete="username"
                                    disabled={loginSuccess}
                                />
                            </Form.Item>
                            <span className="form-text">其他提示文本或元素</span>
                        </Form.Item>

                        <Form.Item
                            name="password"
                            rules={[{ required: true, message: '请输入密码!' }]}
                            className="custom-form-item"
                        >
                            <Input.Password
                                prefix={<LockOutlined />}
                                placeholder="密码"
                                className="custom-input"
                                autoComplete="current-password"
                                disabled={loginSuccess}
                                iconRender={visible => (visible ? <EyeTwoTone /> : <EyeInvisibleOutlined />)}
                            />
                        </Form.Item>

                        <Form.Item>
                            <Form.Item name="rememberMe" valuePropName="checked" noStyle>
                                <Checkbox>记住我</Checkbox>
                            </Form.Item>
                            <Link to="/forgot-password" className="forgot-password-link">
                                忘记密码？
                            </Link>
                        </Form.Item>

                        <Button
                            type="primary"
                            htmlType="submit"
                            className="login-button"
                            loading={loading}
                            disabled={loginSuccess}
                            icon={loginSuccess ? <SafetyOutlined /> : null}
                        >
                            {loginSuccess ? '验证成功' : '登 录'}
                        </Button>
                    </Form>

                    {/* 第三方登录 */}
                    <Divider className="third-party-divider">或使用以下方式登录</Divider>
                    <Space className="third-party-login-icons" align="center" size="large">
                        <Tooltip title="使用 Gitee 登录">
                            <Button
                                shape="circle"
                                icon={<FaGit />}
                                className="third-party-icon gitee"
                                onClick={() => handleThirdPartyLogin('gitee')}
                            />
                        </Tooltip>
                        <Tooltip title="使用 GitHub 登录">
                            <Button
                                shape="circle"
                                icon={<GithubOutlined />}
                                className="third-party-icon github"
                                onClick={() => handleThirdPartyLogin('github')}
                            />
                        </Tooltip>
                        <Tooltip title="使用 Google 登录">
                            <Button
                                shape="circle"
                                icon={<GoogleOutlined />}
                                className="third-party-icon google"
                                onClick={() => handleThirdPartyLogin('google')}
                            />
                        </Tooltip>
                    </Space>

                    {/* 添加注册入口 */}
                    <div className="login-footer-link">
                        还没有账户？<Link to="/register">立即注册</Link>
                    </div>

                    <div className="footer-info">
                        <p>God API 管理系统 © {new Date().getFullYear()}</p>
                    </div>
                </Spin>
            </Card>
        </div>
    );
};

export default Login; 