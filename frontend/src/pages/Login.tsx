/*
 * @Author: Await
 * @Date: 2025-04-02 20:28:53
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 21:14:45
 * @Description: 请填写简介
 */
import React, { useState, useEffect } from 'react';
import { Form, Input, Button, Typography, message, Card, Spin } from 'antd';
import { UserOutlined, LockOutlined, ApiOutlined, SafetyOutlined, EyeTwoTone, EyeInvisibleOutlined } from '@ant-design/icons';
import { useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '@/contexts/AuthContext';
import './Login.css';

const { Title } = Typography;

const Login: React.FC = () => {
    const { login } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const [loading, setLoading] = useState(false);
    const [loginSuccess, setLoginSuccess] = useState(false);

    // 获取重定向URL，如果没有则默认跳转到首页
    const from = location.state?.from?.pathname || '/';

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

    // 处理登录表单提交
    const onFinish = async (values: { username: string; password: string }) => {
        try {
            setLoading(true);
            await login(values.username, values.password);
            setLoginSuccess(true);
            message.success('登录成功');

            // 添加成功动画的延迟
            setTimeout(() => {
                // 登录成功后导航到来源页面或首页
                navigate(from, { replace: true });
            }, 500);
        } catch (error: any) {
            message.error(error.message || '登录失败');
        } finally {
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
                        initialValues={{ username: 'admin', password: 'admin' }}
                        onFinish={onFinish}
                        size="large"
                        layout="vertical"
                    >
                        <Form.Item
                            name="username"
                            rules={[{ required: true, message: '请输入用户名!' }]}
                            className="custom-form-item"
                        >
                            <Input
                                prefix={<UserOutlined />}
                                placeholder="用户名"
                                className="custom-input"
                                autoComplete="username"
                                disabled={loginSuccess}
                            />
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

                    <div className="demo-info">
                        <p>演示账号: admin / 密码: admin</p>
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