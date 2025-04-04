import React, { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { Row, Col, Typography, Breadcrumb, Button, Spin, Tabs, Card, Tag, Descriptions, Collapse, Space } from 'antd';
import type { BreadcrumbProps } from 'antd';
import {
    HomeOutlined,
    ApiOutlined,
    CodeOutlined,
    BookOutlined,
    ThunderboltOutlined,
    ClockCircleOutlined,
    StarOutlined,
    ArrowLeftOutlined,
    CopyOutlined,
    CheckCircleOutlined
} from '@ant-design/icons';
import { Prism as SyntaxHighlighter } from 'react-syntax-highlighter';
import { atomDark } from 'react-syntax-highlighter/dist/esm/styles/prism';
import './ApiDetail.css';

const { Title, Paragraph, Text } = Typography;
const { TabPane } = Tabs;
const { Panel } = Collapse;

// 模拟API详细数据
const mockApiDetails: Record<string, any> = {
    weather: {
        title: '天气预报API',
        description: '提供全球城市的实时天气、未来预报和历史数据，支持多参数查询。',
        endpoint: 'https://api.godgateway.com/v1/weather',
        parameters: [
            { name: 'city', type: 'string', required: true, description: '城市名称 (例如: Beijing)' },
            { name: 'lang', type: 'string', required: false, description: '语言 (默认: zh_cn)' },
            { name: 'units', type: 'string', required: false, description: '单位 (metric/imperial, 默认: metric)' }
        ],
        responseExample: {
            current: {
                temperature: 25,
                description: '晴朗',
                humidity: 60,
                wind_speed: 5
            },
            forecast: [
                { date: '2024-07-26', temp_min: 22, temp_max: 30, description: '多云' },
                { date: '2024-07-27', temp_min: 23, temp_max: 31, description: '雷阵雨' }
            ]
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/weather?city=Beijing&apiKey=YOUR_API_KEY')
  .then(response => response.json())
  .then(data => console.log(data));`,
            python: `import requests

params = {
    'city': 'Beijing',
    'apiKey': 'YOUR_API_KEY'
}
response = requests.get('https://api.godgateway.com/v1/weather', params=params)
print(response.json())`,
            curl: `curl -X GET "https://api.godgateway.com/v1/weather?city=Beijing&apiKey=YOUR_API_KEY"`
        },
        requestsLimit: '1000次/天',
        responseTime: '~200ms',
        popularity: 4.8
    },
    translation: {
        title: '翻译API',
        description: '支持100+种语言的实时翻译服务。',
        endpoint: 'https://api.godgateway.com/v1/translate',
        parameters: [
            { name: 'text', type: 'string', required: true, description: '需要翻译的文本' },
            { name: 'target_lang', type: 'string', required: true, description: '目标语言代码 (例如: en, zh)' },
            { name: 'source_lang', type: 'string', required: false, description: '源语言代码 (可选, 自动检测)' }
        ],
        responseExample: {
            translated_text: "Hello World",
            detected_source_language: "zh"
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/translate', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': 'Bearer YOUR_API_KEY'
  },
  body: JSON.stringify({
    text: '你好世界',
    target_lang: 'en'
  })
})
.then(response => response.json())
.then(data => console.log(data));`,
            python: `import requests

data = {
    'text': '你好世界',
    'target_lang': 'en'
}
headers = {
    'Authorization': 'Bearer YOUR_API_KEY'
}
response = requests.post('https://api.godgateway.com/v1/translate', json=data, headers=headers)
print(response.json())`,
            curl: `curl -X POST "https://api.godgateway.com/v1/translate" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer YOUR_API_KEY" \
     -d '{"text":"你好世界", "target_lang":"en"}'`
        },
        requestsLimit: '1500次/天',
        responseTime: '~150ms',
        popularity: 4.9
    },
    news: {
        title: '新闻聚合API',
        description: '整合全球新闻源，提供分类、搜索和个性化推荐功能。',
        endpoint: 'https://api.godgateway.com/v1/news',
        parameters: [
            { name: 'category', type: 'string', required: false, description: '新闻类别 (例如: technology, sports)' },
            { name: 'q', type: 'string', required: false, description: '搜索关键词' },
            { name: 'country', type: 'string', required: false, description: '国家代码 (例如: us, cn)' },
            { name: 'pageSize', type: 'number', required: false, description: '每页数量 (默认: 20)' },
            { name: 'page', type: 'number', required: false, description: '页码 (默认: 1)' }
        ],
        responseExample: {
            articles: [
                { title: "科技新闻标题", description: "新闻摘要...", url: "http://example.com/news1", source: "新闻来源" },
                { title: "体育新闻标题", description: "新闻摘要...", url: "http://example.com/news2", source: "新闻来源" }
            ],
            totalResults: 100
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/news?category=technology&apiKey=YOUR_API_KEY')
  .then(response => response.json())
  .then(data => console.log(data));`,
            python: `import requests

params = {
    'category': 'technology',
    'apiKey': 'YOUR_API_KEY'
}
response = requests.get('https://api.godgateway.com/v1/news', params=params)
print(response.json())`,
            curl: `curl -X GET "https://api.godgateway.com/v1/news?category=technology&apiKey=YOUR_API_KEY"`
        },
        requestsLimit: '2000次/天',
        responseTime: '~180ms',
        popularity: 4.6
    },
    currency: {
        title: '货币汇率API',
        description: '提供170+种货币的实时汇率和历史汇率查询。',
        endpoint: 'https://api.godgateway.com/v1/currency',
        parameters: [
            { name: 'base', type: 'string', required: true, description: '基础货币代码 (例如: USD)' },
            { name: 'symbols', type: 'string', required: false, description: '目标货币代码，逗号分隔 (例如: EUR,JPY)' },
            { name: 'date', type: 'string', required: false, description: '历史日期 (YYYY-MM-DD)' }
        ],
        responseExample: {
            base: "USD",
            date: "2024-07-26",
            rates: {
                EUR: 0.92,
                JPY: 140.5
            }
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/currency?base=USD&symbols=EUR,JPY&apiKey=YOUR_API_KEY')
  .then(response => response.json())
  .then(data => console.log(data));`,
            python: `import requests

params = {
    'base': 'USD',
    'symbols': 'EUR,JPY',
    'apiKey': 'YOUR_API_KEY'
}
response = requests.get('https://api.godgateway.com/v1/currency', params=params)
print(response.json())`,
            curl: `curl -X GET "https://api.godgateway.com/v1/currency?base=USD&symbols=EUR,JPY&apiKey=YOUR_API_KEY"`
        },
        requestsLimit: '1000次/天',
        responseTime: '~120ms',
        popularity: 4.7
    },
    image: {
        title: '图像处理API',
        description: '提供图像裁剪、缩放、滤镜等处理功能。',
        endpoint: 'https://api.godgateway.com/v1/image/process',
        parameters: [
            { name: 'image_url', type: 'string', required: true, description: '输入图像URL' },
            { name: 'operation', type: 'string', required: true, description: '操作类型 (resize, crop, filter)' },
            { name: 'width', type: 'number', required: false, description: '目标宽度 (resize/crop)' },
            { name: 'height', type: 'number', required: false, description: '目标高度 (resize/crop)' },
            { name: 'filter_name', type: 'string', required: false, description: '滤镜名称 (grayscale, sepia) (filter)' }
        ],
        responseExample: {
            processed_image_url: "https://cdn.godgateway.com/processed/image123.jpg"
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/image/process', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': 'Bearer YOUR_API_KEY'
  },
  body: JSON.stringify({
    image_url: 'http://example.com/image.jpg',
    operation: 'resize',
    width: 800
  })
})
.then(response => response.json())
.then(data => console.log(data));`,
            python: `import requests

data = {
    'image_url': 'http://example.com/image.jpg',
    'operation': 'resize',
    'width': 800
}
headers = {
    'Authorization': 'Bearer YOUR_API_KEY'
}
response = requests.post('https://api.godgateway.com/v1/image/process', json=data, headers=headers)
print(response.json())`,
            curl: `curl -X POST "https://api.godgateway.com/v1/image/process" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer YOUR_API_KEY" \
     -d '{"image_url":"http://example.com/image.jpg", "operation":"resize", "width": 800}'`
        },
        requestsLimit: '800次/天',
        responseTime: '~300ms',
        popularity: 4.5
    },
    geo: {
        title: '地理位置API',
        description: '提供地址解析、逆地理编码、距离计算等服务。',
        endpoint: 'https://api.godgateway.com/v1/geo',
        parameters: [
            { name: 'address', type: 'string', required: false, description: '地址查询 (用于解析)' },
            { name: 'lat', type: 'number', required: false, description: '纬度 (用于逆编码)' },
            { name: 'lon', type: 'number', required: false, description: '经度 (用于逆编码)' }
        ],
        responseExample: {
            latitude: 39.9042,
            longitude: 116.4074,
            formatted_address: "北京市, 中国"
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/geo?address=Beijing&apiKey=YOUR_API_KEY')
  .then(response => response.json())
  .then(data => console.log(data));`,
            python: `import requests

params = {
    'address': 'Beijing',
    'apiKey': 'YOUR_API_KEY'
}
response = requests.get('https://api.godgateway.com/v1/geo', params=params)
print(response.json())`,
            curl: `curl -X GET "https://api.godgateway.com/v1/geo?address=Beijing&apiKey=YOUR_API_KEY"`
        },
        requestsLimit: '1200次/天',
        responseTime: '~180ms',
        popularity: 4.7
    },
    ai: {
        title: 'AI文本分析API',
        description: '提供情感分析、关键词提取等AI文本处理功能。',
        endpoint: 'https://api.godgateway.com/v1/ai/text',
        parameters: [
            { name: 'text', type: 'string', required: true, description: '需要分析的文本' },
            { name: 'features', type: 'string', required: true, description: '分析功能，逗号分隔 (sentiment, keywords)' }
        ],
        responseExample: {
            sentiment: { score: 0.8, label: 'positive' },
            keywords: ['AI', '文本分析', 'API']
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/ai/text', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': 'Bearer YOUR_API_KEY'
  },
  body: JSON.stringify({
    text: '这个API非常棒！',
    features: 'sentiment,keywords'
  })
})
.then(response => response.json())
.then(data => console.log(data));`,
            python: `import requests

data = {
    'text': '这个API非常棒！',
    'features': 'sentiment,keywords'
}
headers = {
    'Authorization': 'Bearer YOUR_API_KEY'
}
response = requests.post('https://api.godgateway.com/v1/ai/text', json=data, headers=headers)
print(response.json())`,
            curl: `curl -X POST "https://api.godgateway.com/v1/ai/text" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer YOUR_API_KEY" \
     -d '{"text":"这个API非常棒！", "features":"sentiment,keywords"}'`
        },
        requestsLimit: '500次/天',
        responseTime: '~400ms',
        popularity: 4.9
    },
    stock: {
        title: '股票行情API',
        description: '提供全球主要股票市场的实时行情和历史数据。',
        endpoint: 'https://api.godgateway.com/v1/stock',
        parameters: [
            { name: 'symbol', type: 'string', required: true, description: '股票代码 (例如: AAPL, GOOG)' },
            { name: 'interval', type: 'string', required: false, description: '时间间隔 (1min, 5min, 1day, 默认: 1day)' }
        ],
        responseExample: {
            symbol: "AAPL",
            price: 175.50,
            change_percent: 1.25,
            volume: 50000000
        },
        codeExamples: {
            javascript: `fetch('https://api.godgateway.com/v1/stock?symbol=AAPL&apiKey=YOUR_API_KEY')
  .then(response => response.json())
  .then(data => console.log(data));`,
            python: `import requests

params = {
    'symbol': 'AAPL',
    'apiKey': 'YOUR_API_KEY'
}
response = requests.get('https://api.godgateway.com/v1/stock', params=params)
print(response.json())`,
            curl: `curl -X GET "https://api.godgateway.com/v1/stock?symbol=AAPL&apiKey=YOUR_API_KEY"`
        },
        requestsLimit: '800次/天',
        responseTime: '~200ms',
        popularity: 4.6
    },
    sms: {
        title: '短信验证API',
        description: '提供短信验证码发送和验证功能。',
        endpoint: 'https://api.godgateway.com/v1/sms/verify',
        parameters: [
            { name: 'phone_number', type: 'string', required: true, description: '接收短信的手机号' },
            { name: 'code', type: 'string', required: false, description: '用户输入的验证码 (用于验证)' }
        ],
        responseExample: {
            status: "sent", // 或 "verified"
            message: "验证码已发送" // 或 "验证成功"
        },
        codeExamples: {
            javascript: `// 发送验证码
fetch('https://api.godgateway.com/v1/sms/verify', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': 'Bearer YOUR_API_KEY'
  },
  body: JSON.stringify({ phone_number: '+8613800138000' })
})
.then(res => res.json()).then(console.log);

// 验证验证码
fetch('https://api.godgateway.com/v1/sms/verify', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': 'Bearer YOUR_API_KEY'
  },
  body: JSON.stringify({ phone_number: '+8613800138000', code: '123456' })
})
.then(res => res.json()).then(console.log);`,
            python: `import requests
headers = {'Authorization': 'Bearer YOUR_API_KEY'}

# 发送验证码
data_send = {'phone_number': '+8613800138000'}
res_send = requests.post('https://api.godgateway.com/v1/sms/verify', json=data_send, headers=headers)
print(res_send.json())

# 验证验证码
data_verify = {'phone_number': '+8613800138000', 'code': '123456'}
res_verify = requests.post('https://api.godgateway.com/v1/sms/verify', json=data_verify, headers=headers)
print(res_verify.json())`,
            curl: `# 发送验证码
curl -X POST "https://api.godgateway.com/v1/sms/verify" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer YOUR_API_KEY" \
     -d '{"phone_number":"+8613800138000"}'

# 验证验证码
curl -X POST "https://api.godgateway.com/v1/sms/verify" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer YOUR_API_KEY" \
     -d '{"phone_number":"+8613800138000", "code":"123456"}'`
        },
        requestsLimit: '50次/天',
        responseTime: '~250ms',
        popularity: 4.5
    },
    auth: {
        title: '用户认证API',
        description: '提供安全的用户认证、授权和身份管理功能。',
        endpoint: 'https://api.godgateway.com/v1/auth',
        parameters: [
            { name: 'grant_type', type: 'string', required: true, description: '授权类型 (password, refresh_token)' },
            { name: 'username', type: 'string', required: false, description: '用户名 (password类型必需)' },
            { name: 'password', type: 'string', required: false, description: '密码 (password类型必需)' },
            { name: 'refresh_token', type: 'string', required: false, description: '刷新令牌 (refresh_token类型必需)' }
        ],
        responseExample: {
            access_token: "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
            refresh_token: "defdefdefdefdefdef...",
            expires_in: 3600,
            token_type: "Bearer"
        },
        codeExamples: {
            javascript: `// 使用密码获取令牌
fetch('https://api.godgateway.com/v1/auth/token', {
  method: 'POST',
  headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
  body: 'grant_type=password&username=user&password=pass&client_id=YOUR_CLIENT_ID'
})
.then(res => res.json()).then(console.log);

// 使用刷新令牌获取新令牌
fetch('https://api.godgateway.com/v1/auth/token', {
  method: 'POST',
  headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
  body: 'grant_type=refresh_token&refresh_token=REFRESH_TOKEN&client_id=YOUR_CLIENT_ID'
})
.then(res => res.json()).then(console.log);`,
            python: `import requests

# 使用密码获取令牌
data_pass = {
    'grant_type': 'password',
    'username': 'user',
    'password': 'pass',
    'client_id': 'YOUR_CLIENT_ID'
}
res_pass = requests.post('https://api.godgateway.com/v1/auth/token', data=data_pass)
print(res_pass.json())

# 使用刷新令牌获取新令牌
data_refresh = {
    'grant_type': 'refresh_token',
    'refresh_token': 'REFRESH_TOKEN',
    'client_id': 'YOUR_CLIENT_ID'
}
res_refresh = requests.post('https://api.godgateway.com/v1/auth/token', data=data_refresh)
print(res_refresh.json())`,
            curl: `# 使用密码获取令牌
curl -X POST "https://api.godgateway.com/v1/auth/token" \
     -H "Content-Type: application/x-www-form-urlencoded" \
     -d 'grant_type=password&username=user&password=pass&client_id=YOUR_CLIENT_ID'

# 使用刷新令牌获取新令牌
curl -X POST "https://api.godgateway.com/v1/auth/token" \
     -H "Content-Type: application/x-www-form-urlencoded" \
     -d 'grant_type=refresh_token&refresh_token=REFRESH_TOKEN&client_id=YOUR_CLIENT_ID'`
        },
        requestsLimit: '1000次/天',
        responseTime: '~150ms',
        popularity: 4.8
    }
};

const ApiDetail: React.FC = () => {
    const { apiId } = useParams<{ apiId: string }>();
    const [apiDetail, setApiDetail] = useState<any>(null);
    const [loading, setLoading] = useState(true);
    const [copiedStates, setCopiedStates] = useState<Record<string, boolean>>({});

    useEffect(() => {
        if (apiId && mockApiDetails[apiId]) {
            setApiDetail(mockApiDetails[apiId]);
        } else {
            // 处理API未找到的情况，例如跳转到404页面
            console.error('API not found');
        }
        setLoading(false);
    }, [apiId]);

    const handleCopy = (text: string, key: string) => {
        navigator.clipboard.writeText(text).then(() => {
            setCopiedStates(prev => ({ ...prev, [key]: true }));
            setTimeout(() => {
                setCopiedStates(prev => ({ ...prev, [key]: false }));
            }, 2000);
        });
    };

    // 更新面包屑配置
    const breadcrumbItems: BreadcrumbProps['items'] = [
        {
            title: <Link to="/"><HomeOutlined /></Link>,
        },
        {
            title: <Link to="/free-api"><ApiOutlined /> 免费API</Link>,
        },
        {
            title: apiDetail?.title || 'API详情', // 使用 Optional Chaining
        },
    ];

    if (loading) {
        return <div className="api-detail-loading"><Spin size="large" /></div>;
    }

    if (!apiDetail) {
        return <div className="api-detail-not-found">API 未找到</div>;
    }

    return (
        <div className="api-detail-container">
            {/* 顶部导航和面包屑 */}
            <header className="api-detail-header">
                <Link to="/free-api" className="back-link">
                    <ArrowLeftOutlined /> 返回列表
                </Link>
                {/* 使用 items prop 更新 Breadcrumb */}
                <Breadcrumb className="api-breadcrumb" items={breadcrumbItems} />
            </header>

            {/* 主内容区域 */}
            <Row gutter={[24, 24]} className="api-detail-main">
                {/* 左侧信息栏 */}
                <Col xs={24} md={8}>
                    <Card className="api-info-card">
                        <Title level={3} className="api-info-title">{apiDetail.title}</Title>
                        <Paragraph className="api-info-description">{apiDetail.description}</Paragraph>
                        <Descriptions bordered column={1} size="small">
                            <Descriptions.Item label="端点">
                                <Text copyable={{ text: apiDetail.endpoint }}>{apiDetail.endpoint}</Text>
                            </Descriptions.Item>
                            <Descriptions.Item label={<><ThunderboltOutlined /> 请求限制</>}>
                                <Tag color="processing">{apiDetail.requestsLimit}</Tag>
                            </Descriptions.Item>
                            <Descriptions.Item label={<><ClockCircleOutlined /> 响应时间</>}>
                                <Tag color="success">{apiDetail.responseTime}</Tag>
                            </Descriptions.Item>
                            <Descriptions.Item label={<><StarOutlined /> 评分</>}>
                                <Tag color="warning">{apiDetail.popularity} / 5.0</Tag>
                            </Descriptions.Item>
                        </Descriptions>
                        <Button type="primary" icon={<CodeOutlined />} block style={{ marginTop: '16px' }}>
                            获取API密钥
                        </Button>
                    </Card>
                </Col>

                {/* 右侧文档和示例 */}
                <Col xs={24} md={16}>
                    <Card className="api-docs-card">
                        <Tabs defaultActiveKey="1" type="card">
                            <TabPane tab={<><BookOutlined /> 文档</>} key="1">
                                <Title level={4}>请求参数</Title>
                                <Collapse defaultActiveKey={['params']} accordion>
                                    <Panel header="参数列表" key="params">
                                        <Descriptions bordered column={1} size="small">
                                            {apiDetail.parameters.map((param: any, index: number) => (
                                                <Descriptions.Item key={index} label={param.name}>
                                                    <Space direction="vertical" size="small" style={{ width: '100%' }}>
                                                        <Text><Tag color={param.required ? 'red' : 'blue'}>{param.type}</Tag> {param.required ? '必需' : '可选'}</Text>
                                                        <Text type="secondary">{param.description}</Text>
                                                    </Space>
                                                </Descriptions.Item>
                                            ))}
                                        </Descriptions>
                                    </Panel>
                                </Collapse>

                                <Title level={4} style={{ marginTop: '24px' }}>响应示例</Title>
                                <div className="code-block-container">
                                    <SyntaxHighlighter language="json" style={atomDark} showLineNumbers>
                                        {JSON.stringify(apiDetail.responseExample, null, 2)}
                                    </SyntaxHighlighter>
                                    <Button
                                        className="copy-button"
                                        icon={copiedStates['response'] ? <CheckCircleOutlined /> : <CopyOutlined />}
                                        onClick={() => handleCopy(JSON.stringify(apiDetail.responseExample, null, 2), 'response')}
                                        size="small"
                                    >
                                        {copiedStates['response'] ? '已复制' : '复制'}
                                    </Button>
                                </div>
                            </TabPane>
                            <TabPane tab={<><CodeOutlined /> 代码示例</>} key="2">
                                <Tabs tabPosition="left">
                                    {Object.entries(apiDetail.codeExamples).map(([lang, code]) => (
                                        <TabPane tab={lang.charAt(0).toUpperCase() + lang.slice(1)} key={lang}>
                                            <div className="code-block-container">
                                                <SyntaxHighlighter language={lang} style={atomDark} showLineNumbers>
                                                    {code as string}
                                                </SyntaxHighlighter>
                                                <Button
                                                    className="copy-button"
                                                    icon={copiedStates[lang] ? <CheckCircleOutlined /> : <CopyOutlined />}
                                                    onClick={() => handleCopy(code as string, lang)}
                                                    size="small"
                                                >
                                                    {copiedStates[lang] ? '已复制' : '复制'}
                                                </Button>
                                            </div>
                                        </TabPane>
                                    ))}
                                </Tabs>
                            </TabPane>
                        </Tabs>
                    </Card>
                </Col>
            </Row>
        </div>
    );
};

export default ApiDetail; 