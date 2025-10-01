import React, { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { Button, Carousel, Card, Row, Col, Typography, Space, Divider, Avatar, Tag, Spin } from 'antd';
import {
    ApiOutlined,
    DashboardOutlined,
    FileImageOutlined,
    SettingOutlined,
    RocketOutlined,
    SafetyOutlined,
    ThunderboltOutlined,
    CloudServerOutlined,
    LoadingOutlined
} from '@ant-design/icons';
import portalService from '../../services/portalService';
import type { PortalStatistics } from '../../types/portal';
import { performanceMonitor } from '../../utils/performanceMonitor';
import './Home.css';

const { Title, Paragraph, Text } = Typography;

const Home: React.FC = () => {
    const [showAnimation, setShowAnimation] = useState(false);
    const [scrolled, setScrolled] = useState(false);
    const [portalData, setPortalData] = useState<PortalStatistics | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        // 页面加载后触发动画
        setShowAnimation(true);

        // 生成页面性能报告
        performanceMonitor.generateReport('Home');

        // 加载门户数据
        loadPortalData();

        // 页面滚动事件监听，用于滚动动画和头部导航样式变化
        const handleScroll = () => {
            // 处理滚动导航栏样式
            if (window.scrollY > 30) {
                setScrolled(true);
            } else {
                setScrolled(false);
            }

            // 处理滚动动画
            const elements = document.querySelectorAll('.animate-on-scroll');
            elements.forEach(element => {
                const rect = element.getBoundingClientRect();
                const isVisible = rect.top < window.innerHeight - 100;
                if (isVisible) {
                    element.classList.add('animate-visible');
                }
            });
        };

        window.addEventListener('scroll', handleScroll);
        // 初始触发一次
        setTimeout(handleScroll, 100);

        return () => window.removeEventListener('scroll', handleScroll);
    }, []);

    const loadPortalData = async () => {
        try {
            setLoading(true);
            setError(null);

            performanceMonitor.startTimer('home_page_data_load');
            const data = await portalService.getPortalStatistics();
            setPortalData(data);

            const loadTime = performanceMonitor.endTimer('home_page_data_load');
            console.log(`Home page data loaded in ${loadTime?.toFixed(2)}ms`);

        } catch (err) {
            console.error('Failed to load portal data:', err);
            setError('数据加载失败，显示默认数据');
            performanceMonitor.endTimer('home_page_data_load');
        } finally {
            setLoading(false);
        }
    };

    // 功能特点数据
    const features = [
        {
            icon: <ApiOutlined className="feature-icon" />,
            title: "路由管理",
            description: "集中管理和配置所有API路由，支持动态路由与预设模板，轻松实现接口的转发和整合。"
        },
        {
            icon: <DashboardOutlined className="feature-icon" />,
            title: "仪表盘监控",
            description: "实时监控系统性能和API调用情况，直观展示流量、响应时间和错误率等关键指标。"
        },
        {
            icon: <FileImageOutlined className="feature-icon" />,
            title: "媒体管理",
            description: "一站式管理所有媒体资源，支持图片、视频等多种格式的上传、存储和分发。"
        },
        {
            icon: <SafetyOutlined className="feature-icon" />,
            title: "权限控制",
            description: "完善的RBAC权限系统，精确控制用户对各功能模块的访问权限，保障系统安全。"
        },
        {
            icon: <CloudServerOutlined className="feature-icon" />,
            title: "服务编排",
            description: "灵活配置和编排各类微服务，实现复杂业务流程的自动化处理和调度。"
        },
        {
            icon: <ThunderboltOutlined className="feature-icon" />,
            title: "性能优化",
            description: "内置多种性能优化策略，包括缓存、负载均衡和限流，确保系统高效稳定运行。"
        }
    ];

    // 轮播图案例数据
    const showcaseItems = [
        {
            title: "高效的路由转发",
            description: "通过简单配置，实现复杂API的智能路由和转发，大幅提升开发效率。",
            image: "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?ixlib=rb-1.2.1&auto=format&fit=crop&w=600&q=80"
        },
        {
            title: "直观的监控面板",
            description: "全方位监控系统性能，及时发现并解决潜在问题，确保服务稳定运行。",
            image: "https://images.unsplash.com/photo-1504384308090-c894fdcc538d?ixlib=rb-1.2.1&auto=format&fit=crop&w=600&q=80"
        },
        {
            title: "便捷的媒体管理",
            description: "拖拽式上传，智能分类，一键式发布，让媒体资源管理变得简单高效。",
            image: "https://images.unsplash.com/photo-1517694712202-14dd9538aa97?ixlib=rb-1.2.1&auto=format&fit=crop&w=600&q=80"
        }
    ];

    return (
        <div className="home-container">
            {/* 顶部导航 */}
            <header className={`home-header ${scrolled ? 'scrolled' : ''} ${showAnimation ? 'animate-in' : ''}`}>
                <div className="logo-container">
                    <RocketOutlined className="logo-icon" />
                    <span className="logo-text">API Gateway</span>
                </div>
                <nav className="nav-links">
                    <a href="#features">功能特点</a>
                    <a href="#showcase">功能展示</a>
                    <Link to="/free-api">免费API</Link>
                    <a href="#cta">立即开始</a>
                    <Link to="/login" className="login-button">登录</Link>
                </nav>
            </header>

            {/* 英雄区域 */}
            <section className={`hero-section ${showAnimation ? 'animate-in' : ''}`}>
                <div className="hero-content">
                    <Title level={1} className="hero-title">
                        下一代 <span className="highlight">API 网关</span><br />
                        让服务集成变得简单
                    </Title>
                    <Paragraph className="hero-description">
                        一站式解决方案，轻松管理API路由、监控系统性能、整合各类服务，
                        助力企业快速构建现代化微服务架构。
                    </Paragraph>
                    <Space size="large" className="hero-buttons">
                        <Link to="/dashboard">
                            <Button type="primary" size="large" className="cta-button">
                                进入控制台
                            </Button>
                        </Link>
                        <Button size="large" className="secondary-button">
                            查看文档
                        </Button>
                    </Space>
                </div>
                <div className="hero-image-container">
                    <div className="hero-image">
                        <img src="https://images.unsplash.com/photo-1518770660439-4636190af475?ixlib=rb-1.2.1&auto=format&fit=crop&w=500&q=80" alt="API Gateway Platform" />
                    </div>
                    <div className="floating-elements">
                        <div className="float-element e1"><ApiOutlined /></div>
                        <div className="float-element e2"><CloudServerOutlined /></div>
                        <div className="float-element e3"><DashboardOutlined /></div>
                        <div className="float-element e4"><ThunderboltOutlined /></div>
                    </div>
                </div>
            </section>

            {/* 统计数据 */}
            <section className="stats-section">
                {loading ? (
                    <div style={{ textAlign: 'center', padding: '60px 0' }}>
                        <Spin size="large" indicator={<LoadingOutlined style={{ fontSize: 36 }} spin />} />
                        <div style={{ marginTop: 16, color: '#666' }}>加载统计数据中...</div>
                    </div>
                ) : (
                    <Row gutter={[48, 24]} className="stats-row">
                        <Col xs={12} md={6}>
                            <div className="stat-item animate-on-scroll">
                                <div className="stat-number">{portalData?.serviceStats?.availability?.toFixed(1) || '99.9'}%</div>
                                <div className="stat-label">服务可用性</div>
                            </div>
                        </Col>
                        <Col xs={12} md={6}>
                            <div className="stat-item animate-on-scroll">
                                <div className="stat-number">{portalData?.apiStats?.totalAPIs || '50'}+</div>
                                <div className="stat-label">可用API</div>
                            </div>
                        </Col>
                        <Col xs={12} md={6}>
                            <div className="stat-item animate-on-scroll">
                                <div className="stat-number">{portalData?.systemHealth?.responseTime || '10'}ms</div>
                                <div className="stat-label">平均响应时间</div>
                            </div>
                        </Col>
                        <Col xs={12} md={6}>
                            <div className="stat-item animate-on-scroll">
                                <div className="stat-number">{portalData?.userStats?.activeUsers?.toLocaleString() || '5000'}+</div>
                                <div className="stat-label">活跃用户</div>
                            </div>
                        </Col>
                    </Row>
                )}
                {error && (
                    <div style={{ textAlign: 'center', marginTop: '16px', color: '#ff6b6b', fontSize: '14px' }}>
                        {error}
                    </div>
                )}
            </section>

            {/* 功能特点 */}
            <section id="features" className="features-section">
                <div className="section-header animate-on-scroll">
                    <Title level={2} className="section-title">强大的功能特点</Title>
                    <Paragraph className="section-description">
                        全面的功能套件，满足企业级API网关和服务治理的各种需求
                    </Paragraph>
                </div>

                <div className="features-grid">
                    {features.map((feature, index) => (
                        <Card className="feature-card animate-on-scroll" key={index}>
                            <div className="feature-icon-wrapper">{feature.icon}</div>
                            <Title level={4} className="feature-title">{feature.title}</Title>
                            <Paragraph className="feature-description">{feature.description}</Paragraph>
                        </Card>
                    ))}
                </div>
            </section>

            {/* 功能展示轮播 */}
            <section id="showcase" className="showcase-section">
                <div className="section-header animate-on-scroll">
                    <Title level={2} className="section-title">功能展示</Title>
                    <Paragraph className="section-description">
                        探索我们的主要功能，了解如何提升您的API管理体验
                    </Paragraph>
                </div>

                <div className="carousel-container animate-on-scroll">
                    <Carousel autoplay effect="fade" className="showcase-carousel">
                        {showcaseItems.map((item, index) => (
                            <div key={index} className="carousel-item">
                                <Row gutter={24} align="middle">
                                    <Col xs={24} md={12} className="carousel-content">
                                        <Title level={3}>{item.title}</Title>
                                        <Paragraph>{item.description}</Paragraph>
                                        <Button type="primary">了解更多</Button>
                                    </Col>
                                    <Col xs={24} md={12} className="carousel-image">
                                        <img src={item.image} alt={item.title} />
                                    </Col>
                                </Row>
                            </div>
                        ))}
                    </Carousel>
                </div>
            </section>

            {/* 技术标签 */}
            <section className="tech-section animate-on-scroll">
                <Title level={4} className="tech-title">采用现代技术栈构建</Title>
                <div className="tech-tags">
                    <Tag color="blue">React</Tag>
                    <Tag color="green">Node.js</Tag>
                    <Tag color="purple">TypeScript</Tag>
                    <Tag color="magenta">Ant Design</Tag>
                    <Tag color="cyan">Redux</Tag>
                    <Tag color="orange">Webpack</Tag>
                    <Tag color="red">Docker</Tag>
                    <Tag color="volcano">Kubernetes</Tag>
                </div>
            </section>

            {/* 号召性动作区 */}
            <section id="cta" className="cta-section animate-on-scroll">
                <div className="cta-content">
                    <Title level={2} className="section-title">准备好开始使用了吗？</Title>
                    <Paragraph className="section-description">
                        立即体验我们的API网关服务，让您的微服务架构更加高效、安全和可靠。
                    </Paragraph>
                    <Space size="large" className="cta-buttons">
                        <Link to="/dashboard">
                            <Button type="primary" size="large" className="cta-button">
                                进入控制台
                            </Button>
                        </Link>
                        <Button type="default" size="large" className="secondary-button">
                            了解更多
                        </Button>
                    </Space>
                </div>
            </section>

            {/* 页脚 */}
            <footer className="home-footer">
                <div className="footer-content">
                    <div className="footer-logo">
                        <RocketOutlined className="logo-icon" />
                        <span className="logo-text">API Gateway</span>
                    </div>
                    <div className="footer-links">
                        <a href="#features">功能特点</a>
                        <a href="#showcase">功能展示</a>
                        <a href="#cta">立即开始</a>
                        <a href="#">文档</a>
                        <a href="#">关于我们</a>
                    </div>
                    <Divider className="divider" />
                    <div className="footer-copyright">
                        Copyright © {new Date().getFullYear()} API Gateway. All Rights Reserved.
                    </div>
                </div>
            </footer>
        </div>
    );
};

export default Home;