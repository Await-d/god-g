import React, { useEffect, useState, useRef } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Card, Row, Col, Typography, Button, Spin, Badge, Tag, Space, Tooltip, Divider, Input, Alert } from 'antd';
import {
    ThunderboltOutlined,
    ApiOutlined,
    GlobalOutlined,
    ClockCircleOutlined,
    StarOutlined,
    HomeOutlined,
    CodeOutlined,
    CloudOutlined,
    FireOutlined,
    SecurityScanOutlined,
    UserOutlined,
    RocketOutlined,
    SearchOutlined
} from '@ant-design/icons';
import portalService from '../../services/portalService';
import type { PublicAPI } from '../../types/portal';
import './FreeApiShowcase.css';

const { Title, Paragraph, Text } = Typography;

interface ApiCardProps {
    id: string;
    title: string;
    description: string;
    category: string;
    tags: string[];
    requestsLimit: string;
    responseTime: string;
    popularity: number;
    icon: React.ReactNode;
    status: 'active' | 'maintenance' | 'deprecated';
    errorRate: number;
    requestsToday: number;
    documentation: string;
}

const FreeApiShowcase: React.FC = () => {
    const [loading, setLoading] = useState(true);
    const [activeCategory, setActiveCategory] = useState('全部');
    const [showParticles, setShowParticles] = useState(false);
    const [realApiData, setRealApiData] = useState<PublicAPI[]>([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [error, setError] = useState<string | null>(null);
    const particlesRef = useRef<HTMLDivElement>(null);
    const navigate = useNavigate();

    // 后备模拟API数据（当真实数据加载失败时使用）
    const fallbackApiData: ApiCardProps[] = [
        {
            id: 'weather',
            title: '天气预报API',
            description: '提供全球城市的实时天气数据、未来预报和历史数据查询，支持多语言和多参数查询。',
            category: '气象',
            tags: ['实时数据', '免费版', '高精度'],
            requestsLimit: '1000次/天',
            responseTime: '~200ms',
            popularity: 4.8,
            icon: <CloudOutlined />,
            status: 'active',
            errorRate: 0.01,
            requestsToday: 850,
            documentation: '/docs/weather-api'
        },
        {
            id: 'translation',
            title: '翻译API',
            description: '支持100+种语言的实时翻译服务，包括文本翻译、语音识别翻译和文档翻译功能。',
            category: '语言',
            tags: ['多语言', '免费版', 'AI支持'],
            requestsLimit: '1500次/天',
            responseTime: '~150ms',
            popularity: 4.9,
            icon: <GlobalOutlined />,
            status: 'active',
            errorRate: 0.005,
            requestsToday: 1200,
            documentation: '/docs/translation-api'
        },
        {
            id: 'news',
            title: '新闻聚合API',
            description: '整合全球新闻源，提供分类、搜索和个性化推荐功能，覆盖各类热点新闻和行业资讯。',
            category: '内容',
            tags: ['实时更新', '免费版', '多语种'],
            requestsLimit: '2000次/天',
            responseTime: '~180ms',
            popularity: 4.6,
            icon: <FireOutlined />,
            status: 'active',
            errorRate: 0.02,
            requestsToday: 1600,
            documentation: '/docs/news-api'
        },
        {
            id: 'currency',
            title: '货币汇率API',
            description: '提供170+种货币的实时汇率、历史汇率查询和汇率转换功能，数据源自权威金融机构。',
            category: '金融',
            tags: ['实时数据', '免费版', '高精度'],
            requestsLimit: '1000次/天',
            responseTime: '~120ms',
            popularity: 4.7,
            icon: <ThunderboltOutlined />
        },
        {
            id: 'image',
            title: '图像处理API',
            description: '提供图像裁剪、缩放、滤镜、特效等处理功能，支持多种图片格式和输出选项。',
            category: '多媒体',
            tags: ['高性能', '免费版', '丰富功能'],
            requestsLimit: '800次/天',
            responseTime: '~300ms',
            popularity: 4.5,
            icon: <CodeOutlined />
        },
        {
            id: 'geo',
            title: '地理位置API',
            description: '提供地址解析、逆地理编码、距离计算、路线规划等地理位置服务，覆盖全球范围。',
            category: '地图',
            tags: ['高精度', '免费版', '全球覆盖'],
            requestsLimit: '1200次/天',
            responseTime: '~180ms',
            popularity: 4.7,
            icon: <GlobalOutlined />
        },
        {
            id: 'ai',
            title: 'AI文本分析API',
            description: '提供文本情感分析、关键词提取、内容分类等AI文本处理功能，支持多语言文本分析。',
            category: 'AI',
            tags: ['深度学习', '免费版', '多语言'],
            requestsLimit: '500次/天',
            responseTime: '~400ms',
            popularity: 4.9,
            icon: <RocketOutlined />
        },
        {
            id: 'stock',
            title: '股票行情API',
            description: '提供全球主要股票市场的实时行情、历史数据和公司信息查询，数据更新快速准确。',
            category: '金融',
            tags: ['实时数据', '免费版', '全球市场'],
            requestsLimit: '800次/天',
            responseTime: '~200ms',
            popularity: 4.6,
            icon: <ThunderboltOutlined />
        },
        {
            id: 'sms',
            title: '短信验证API',
            description: '提供短信验证码发送、验证和管理功能，支持全球范围的手机号码，高可靠性和安全性。',
            category: '通讯',
            tags: ['高可靠', '免费版', '全球覆盖'],
            requestsLimit: '50次/天',
            responseTime: '~250ms',
            popularity: 4.5,
            icon: <SecurityScanOutlined />
        },
        {
            id: 'auth',
            title: '用户认证API',
            description: '提供安全的用户认证、授权和身份管理功能，支持多种认证方式和第三方登录集成。',
            category: '安全',
            tags: ['高安全', '免费版', 'OAuth'],
            requestsLimit: '1000次/天',
            responseTime: '~150ms',
            popularity: 4.8,
            icon: <UserOutlined />
        }
    ];

    // 转换真实API数据为组件需要的格式
    const convertApiData = (apis: PublicAPI[]): ApiCardProps[] => {
        return apis.map(api => ({
            id: api.id,
            title: api.name,
            description: api.description,
            category: api.category,
            tags: [`${api.status === 'active' ? '服务中' : api.status === 'maintenance' ? '维护中' : '已弃用'}`, `热度${api.popularity.toFixed(1)}`],
            requestsLimit: api.usage.rateLimit,
            responseTime: `~${api.usage.averageResponseTime}ms`,
            popularity: api.popularity,
            icon: getCategoryIcon(api.category),
            status: api.status,
            errorRate: api.usage.errorRate,
            requestsToday: api.usage.requestsToday,
            documentation: api.documentation
        }));
    };

    // 根据类别获取对应图标
    const getCategoryIcon = (category: string): React.ReactNode => {
        const iconMap: Record<string, React.ReactNode> = {
            '气象': <CloudOutlined />,
            '语言': <GlobalOutlined />,
            '内容': <FireOutlined />,
            '金融': <ThunderboltOutlined />,
            '多媒体': <CodeOutlined />,
            '地图': <GlobalOutlined />,
            'AI': <RocketOutlined />,
            '通讯': <SecurityScanOutlined />,
            '安全': <UserOutlined />,
            '演示': <ApiOutlined />
        };
        return iconMap[category] || <ApiOutlined />;
    };

    // 获取当前显示的API数据
    const currentApiData = realApiData.length > 0 ? convertApiData(realApiData) : fallbackApiData;

    // 搜索过滤
    const searchFilteredApis = searchTerm
        ? currentApiData.filter(api =>
            api.title.toLowerCase().includes(searchTerm.toLowerCase()) ||
            api.description.toLowerCase().includes(searchTerm.toLowerCase()) ||
            api.category.toLowerCase().includes(searchTerm.toLowerCase())
          )
        : currentApiData;

    // 所有API类别
    const categories = ['全部', ...Array.from(new Set(currentApiData.map(api => api.category)))];

    // 加载真实API数据
    useEffect(() => {
        loadApiData();
        setShowParticles(true);
    }, []);

    const loadApiData = async () => {
        try {
            setLoading(true);
            setError(null);
            const apis = await portalService.getAvailableAPIs();
            setRealApiData(apis);
        } catch (err) {
            console.error('Failed to load API data:', err);
            setError('API数据加载失败，显示演示数据');
            // 使用fallback数据，不设置错误状态
        } finally {
            setLoading(false);
        }
    };

    // 创建动态背景效果
    useEffect(() => {

        const createParticles = () => {
            if (!particlesRef.current) return;

            // 清除现有粒子
            particlesRef.current.innerHTML = '';

            // 创建新粒子
            for (let i = 0; i < 50; i++) {
                const particle = document.createElement('div');
                particle.className = 'api-particle';

                // 随机位置和大小
                const size = Math.random() * 5 + 2;
                const posX = Math.random() * 100;
                const posY = Math.random() * 100;
                const delay = Math.random() * 5;
                const duration = Math.random() * 20 + 10;

                particle.style.width = `${size}px`;
                particle.style.height = `${size}px`;
                particle.style.left = `${posX}%`;
                particle.style.top = `${posY}%`;
                particle.style.animationDelay = `${delay}s`;
                particle.style.animationDuration = `${duration}s`;

                particlesRef.current.appendChild(particle);
            }
        };

        createParticles();

        // 定期刷新粒子动画
        const interval = setInterval(createParticles, 30000);

        return () => {
            clearInterval(interval);
        };
    }, []);

    // 根据类别筛选API
    const filteredApis = activeCategory === '全部'
        ? searchFilteredApis
        : searchFilteredApis.filter(api => api.category === activeCategory);

    // 点击API卡片，导航到详情页
    const handleApiClick = (apiId: string) => {
        navigate(`/free-api/${apiId}`);
    };

    // 创建动态波浪效果
    const renderWaves = () => (
        <div className="waves-container">
            <div className="wave wave1"></div>
            <div className="wave wave2"></div>
            <div className="wave wave3"></div>
        </div>
    );

    return (
        <div className="free-api-showcase">
            {/* 背景动画 */}
            <div className="api-particles-container" ref={particlesRef}></div>

            {/* 波浪动画 */}
            {renderWaves()}

            {/* 头部导航 */}
            <header className="api-header">
                <div className="api-logo">
                    <ApiOutlined className="api-logo-icon" />
                    <span>God API</span>
                </div>
                <nav className="api-nav">
                    <Link to="/" className="nav-link">
                        <HomeOutlined /> 门户
                    </Link>
                    <Link to="/login" className="nav-link">
                        <UserOutlined /> 登录
                    </Link>
                    <Link to="/dashboard" className="nav-button">
                        <RocketOutlined /> 控制台
                    </Link>
                </nav>
            </header>

            {/* 英雄区域 */}
            <section className="api-hero">
                <div className="api-hero-content">
                    <div className="hero-title-container">
                        <Title className="hero-title">
                            <span className="hero-title-line">免费API</span>
                            <span className="hero-title-line">开放共享<span className="dot">.</span></span>
                        </Title>
                        <div className="hero-subtitle">
                            高性能、稳定可靠的API服务，为开发者提供丰富的免费接口
                        </div>
                        <div className="hero-description">
                            所有API支持HTTPS安全访问，提供详细的文档和示例代码，助力开发者快速集成
                        </div>
                        <div className="hero-actions">
                            <Button type="primary" size="large" icon={<CodeOutlined />} className="hero-button main-button">
                                立即使用
                            </Button>
                            <Button size="large" className="hero-button secondary-button">
                                查看文档
                            </Button>
                        </div>
                    </div>
                    <div className="hero-stats">
                        <div className="stat-item">
                            <div className="stat-value">{currentApiData.length}+</div>
                            <div className="stat-label">免费API</div>
                        </div>
                        <div className="stat-item">
                            <div className="stat-value">{(currentApiData.filter(api => api.status === 'active').length / currentApiData.length * 100).toFixed(1)}%</div>
                            <div className="stat-label">可用性</div>
                        </div>
                        <div className="stat-item">
                            <div className="stat-value">~{Math.round(currentApiData.reduce((acc, api) => acc + parseInt(api.responseTime.replace(/[^0-9]/g, '')), 0) / currentApiData.length)}ms</div>
                            <div className="stat-label">响应速度</div>
                        </div>
                        <div className="stat-item">
                            <div className="stat-value">{currentApiData.reduce((acc, api) => acc + api.requestsToday, 0).toLocaleString()}+</div>
                            <div className="stat-label">日调用量</div>
                        </div>
                    </div>
                </div>
            </section>

            {/* API分类过滤和搜索 */}
            <section className="api-categories">
                <div className="search-container" style={{ marginBottom: '16px', textAlign: 'center' }}>
                    <Input
                        size="large"
                        placeholder="搜索API..."
                        prefix={<SearchOutlined />}
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                        className="api-search"
                        style={{ maxWidth: '300px' }}
                    />
                </div>
                <div className="category-container">
                    {categories.map(category => (
                        <Button
                            key={category}
                            type={activeCategory === category ? 'primary' : 'default'}
                            className={`category-button ${activeCategory === category ? 'active' : ''}`}
                            onClick={() => setActiveCategory(category)}
                        >
                            {category}
                        </Button>
                    ))}
                </div>
                {error && (
                    <Alert
                        message={error}
                        type="warning"
                        showIcon
                        style={{ margin: '16px 0' }}
                        closable
                        onClose={() => setError(null)}
                    />
                )}
                <Divider className="category-divider" />
            </section>

            {/* API卡片展示 */}
            <section className="api-cards-section">
                <Spin spinning={loading} size="large" tip="加载中...">
                    <div className="api-cards-container">
                        {filteredApis.map(api => (
                            <Card
                                className="api-card"
                                hoverable
                                onClick={() => handleApiClick(api.id)}
                                key={api.id}
                            >
                                <div className="api-card-header">
                                    <div className="api-icon">{api.icon}</div>
                                    <Badge count={api.category} className="api-category-badge" />
                                </div>
                                <Title level={4} className="api-title">{api.title}</Title>
                                <Paragraph className="api-description">{api.description}</Paragraph>
                                <div className="api-tags">
                                    {api.tags.map(tag => (
                                        <Tag key={tag} color="blue">{tag}</Tag>
                                    ))}
                                </div>
                                <div className="api-meta">
                                    <Tooltip title="每日请求限制">
                                        <div className="api-meta-item">
                                            <ThunderboltOutlined />
                                            <span>{api.requestsLimit}</span>
                                        </div>
                                    </Tooltip>
                                    <Tooltip title="平均响应时间">
                                        <div className="api-meta-item">
                                            <ClockCircleOutlined />
                                            <span>{api.responseTime}</span>
                                        </div>
                                    </Tooltip>
                                    <Tooltip title="用户评分">
                                        <div className="api-meta-item">
                                            <StarOutlined />
                                            <span>{api.popularity}</span>
                                        </div>
                                    </Tooltip>
                                </div>
                                <div className="api-card-action">
                                    <Button type="primary" className="api-detail-btn">查看详情</Button>
                                </div>
                            </Card>
                        ))}
                    </div>
                </Spin>
            </section>

            {/* 页脚 */}
            <footer className="api-footer">
                <div className="footer-content">
                    <div className="footer-logo">
                        <ApiOutlined className="footer-logo-icon" />
                        <span>God API</span>
                    </div>
                    <div className="footer-links">
                        <a href="#" className="footer-link">API文档</a>
                        <a href="#" className="footer-link">使用条款</a>
                        <a href="#" className="footer-link">隐私政策</a>
                        <a href="#" className="footer-link">联系我们</a>
                    </div>
                    <div className="footer-copyright">
                        © {new Date().getFullYear()} God API 管理系统 - 保留所有权利
                    </div>
                </div>
            </footer>
        </div>
    );
};

export default FreeApiShowcase; 