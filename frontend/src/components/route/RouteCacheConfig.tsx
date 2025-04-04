import React, { useState, useEffect, useRef } from 'react';
import {
    Card,
    Form,
    Input,
    Select,
    Switch,
    InputNumber,
    Radio,
    Space,
    Typography,
    Divider,
    Tooltip,
    Alert
} from 'antd';
import { QuestionCircleOutlined } from '@ant-design/icons';

const { Option } = Select;
const { Title, Text } = Typography;

export interface CacheConfig {
    enabled: boolean;
    strategy: 'memory' | 'redis' | 'file';
    ttl: number;
    timeUnit: 'seconds' | 'minutes' | 'hours' | 'days';
    maxSize?: number;
    keyPattern?: string;
    varyByHeaders?: string[];
    varyByParams?: string[];
    refreshOnUpdate?: boolean;
    description?: string;
}

export interface RouteCacheConfigProps {
    value?: CacheConfig;
    onChange?: (value: CacheConfig) => void;
    readOnly?: boolean;
}

const defaultConfig: CacheConfig = {
    enabled: false,
    strategy: 'memory',
    ttl: 5,
    timeUnit: 'minutes',
    maxSize: 1000,
    varyByHeaders: [],
    varyByParams: [],
    refreshOnUpdate: true,
    description: ''
};

const RouteCacheConfig: React.FC<RouteCacheConfigProps> = ({
    value,
    onChange,
    readOnly = false
}) => {
    const [config, setConfig] = useState<CacheConfig>(value || defaultConfig);
    const prevValueRef = useRef<CacheConfig | undefined>();

    useEffect(() => {
        // 通过深度比较避免不必要的状态更新
        if (value && JSON.stringify(value) !== JSON.stringify(prevValueRef.current)) {
            setConfig(value);
            prevValueRef.current = value;
        }
    }, [value]);

    const handleValueChange = (key: keyof CacheConfig, newValue: any) => {
        const newConfig = { ...config, [key]: newValue };
        setConfig(newConfig);

        // 避免因为小的状态变化而导致无限循环
        if (JSON.stringify(newConfig) !== JSON.stringify(value)) {
            onChange?.(newConfig);
        }
    };

    // 计算缓存过期时间的人类可读表示
    const getReadableTTL = (ttl: number, unit: string) => {
        if (ttl <= 0) return '永不过期';

        switch (unit) {
            case 'seconds':
                if (ttl < 60) return `${ttl}秒`;
                return `${Math.floor(ttl / 60)}分${ttl % 60}秒`;
            case 'minutes':
                if (ttl < 60) return `${ttl}分钟`;
                return `${Math.floor(ttl / 60)}小时${ttl % 60}分钟`;
            case 'hours':
                if (ttl < 24) return `${ttl}小时`;
                return `${Math.floor(ttl / 24)}天${ttl % 24}小时`;
            case 'days':
                return `${ttl}天`;
            default:
                return `${ttl} ${unit}`;
        }
    };

    return (
        <Card variant="outlined">
            <Title level={5}>
                缓存配置
                <Tooltip title="配置API路由的响应缓存策略，提高请求性能">
                    <QuestionCircleOutlined style={{ marginLeft: 8, color: '#1890ff' }} />
                </Tooltip>
            </Title>

            <div className="cache-config-form">
                <Form.Item
                    label="缓存状态"
                    style={{ marginBottom: 8 }}
                >
                    <Switch
                        checkedChildren="启用缓存"
                        unCheckedChildren="关闭缓存"
                        checked={config.enabled}
                        onChange={(checked) => handleValueChange('enabled', checked)}
                        disabled={readOnly}
                    />
                </Form.Item>

                {config.enabled && (
                    <>
                        <Alert
                            message="缓存提示"
                            description="启用缓存可以显著提升API性能，减少后端负载，但需要合理配置过期策略确保数据一致性"
                            type="info"
                            showIcon
                            style={{ marginBottom: 16 }}
                        />

                        <Form.Item
                            label="缓存存储"
                            tooltip="选择缓存数据的存储方式"
                        >
                            <Radio.Group
                                value={config.strategy}
                                onChange={(e) => handleValueChange('strategy', e.target.value)}
                                disabled={readOnly}
                            >
                                <Radio.Button value="memory">内存</Radio.Button>
                                <Radio.Button value="redis">Redis</Radio.Button>
                                <Radio.Button value="file">文件</Radio.Button>
                            </Radio.Group>
                        </Form.Item>

                        <Space direction="horizontal" size="large" style={{ display: 'flex', marginBottom: 16 }}>
                            <Form.Item
                                label="过期时间"
                                style={{ marginBottom: 0 }}
                            >
                                <InputNumber
                                    min={0}
                                    style={{ width: 120 }}
                                    value={config.ttl}
                                    onChange={(value) => handleValueChange('ttl', value)}
                                    disabled={readOnly}
                                />
                            </Form.Item>

                            <Form.Item
                                style={{ marginBottom: 0 }}
                            >
                                <Select
                                    style={{ width: 100 }}
                                    value={config.timeUnit}
                                    onChange={(value) => handleValueChange('timeUnit', value)}
                                    disabled={readOnly}
                                >
                                    <Option value="seconds">秒</Option>
                                    <Option value="minutes">分钟</Option>
                                    <Option value="hours">小时</Option>
                                    <Option value="days">天</Option>
                                </Select>
                            </Form.Item>

                            <div style={{ alignSelf: 'flex-end', paddingBottom: 4 }}>
                                <Text type="secondary">
                                    {getReadableTTL(config.ttl, config.timeUnit)}
                                </Text>
                            </div>
                        </Space>

                        {config.strategy === 'memory' && (
                            <Form.Item
                                label="最大缓存条目数"
                                tooltip="内存缓存的最大条目数，超过此数量将使用LRU策略淘汰"
                            >
                                <InputNumber
                                    min={1}
                                    style={{ width: 200 }}
                                    value={config.maxSize}
                                    onChange={(value) => handleValueChange('maxSize', value)}
                                    disabled={readOnly}
                                />
                            </Form.Item>
                        )}

                        <Form.Item
                            label="缓存键模式"
                            tooltip="定义缓存键的生成模式，支持模板语法 {param}, {header} 等变量"
                        >
                            <Input
                                placeholder="例如: {method}:{path}:{query}"
                                value={config.keyPattern}
                                onChange={(e) => handleValueChange('keyPattern', e.target.value)}
                                disabled={readOnly}
                            />
                        </Form.Item>

                        <Divider orientation="left" plain>缓存变化因素</Divider>

                        <Form.Item
                            label="按参数变化"
                            tooltip="指定哪些请求参数的变化会导致使用不同的缓存"
                        >
                            <Select
                                mode="tags"
                                placeholder="输入参数名称后回车"
                                style={{ width: '100%' }}
                                value={config.varyByParams}
                                onChange={(value) => handleValueChange('varyByParams', value)}
                                disabled={readOnly}
                            />
                        </Form.Item>

                        <Form.Item
                            label="按请求头变化"
                            tooltip="指定哪些请求头的变化会导致使用不同的缓存"
                        >
                            <Select
                                mode="tags"
                                placeholder="输入请求头名称后回车"
                                style={{ width: '100%' }}
                                value={config.varyByHeaders}
                                onChange={(value) => handleValueChange('varyByHeaders', value)}
                                disabled={readOnly}
                            />
                        </Form.Item>

                        <Form.Item
                            label="更新时刷新缓存"
                            tooltip="当通过POST/PUT/DELETE请求修改资源时，自动刷新相关缓存"
                        >
                            <Switch
                                checked={config.refreshOnUpdate}
                                onChange={(checked) => handleValueChange('refreshOnUpdate', checked)}
                                disabled={readOnly}
                            />
                        </Form.Item>

                        <Form.Item
                            label="描述"
                        >
                            <Input.TextArea
                                rows={2}
                                placeholder="缓存策略描述（可选）"
                                value={config.description}
                                onChange={(e) => handleValueChange('description', e.target.value)}
                                disabled={readOnly}
                            />
                        </Form.Item>
                    </>
                )}
            </div>

            {config.enabled && (
                <Space style={{ marginTop: 8 }}>
                    <Text type="secondary">
                        提示：合理配置缓存可以大幅提升API响应速度，减少后端服务负载
                    </Text>
                </Space>
            )}
        </Card>
    );
};

export default RouteCacheConfig; 