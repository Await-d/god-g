/*
 * @Author: Await
 * @Date: 2025-03-29 21:40:58
 * @LastEditors: Await
 * @LastEditTime: 2025-03-29 21:42:23
 * @Description: 请填写简介
 */
import React from 'react';
import { Card, Statistic, Tooltip } from 'antd';
import { StatisticProps } from 'antd/es/statistic/Statistic';
import { InfoCircleOutlined, ArrowUpOutlined, ArrowDownOutlined } from '@ant-design/icons';

interface StatCardProps {
    /**
     * 卡片标题
     */
    title: string;
    /**
     * 卡片值
     */
    value: string | number;
    /**
     * 前缀图标
     */
    icon?: React.ReactNode;
    /**
     * 前缀图标(用于兼容旧API)
     */
    prefix?: React.ReactNode;
    /**
     * 单位或后缀文本
     */
    suffix?: React.ReactNode;
    /**
     * 值的格式化函数
     */
    formatter?: StatisticProps['formatter'];
    /**
     * 精度（小数点位数）
     */
    precision?: number;
    /**
     * 加载状态
     */
    loading?: boolean;
    /**
     * 卡片颜色
     */
    color?: string;
    /**
     * 描述信息
     */
    description?: string;
    /**
     * 趋势值(-100到100)，用于显示上升/下降箭头
     */
    trend?: number;
}

/**
 * 统计卡片组件
 * 用于Dashboard中显示关键统计指标
 */
const StatCard: React.FC<StatCardProps> = ({
    title,
    value,
    icon,
    prefix,
    suffix,
    formatter,
    precision,
    loading = false,
    color,
    description,
    trend
}) => {
    // 使用icon或prefix
    const effectiveIcon = icon || prefix;

    // 趋势指示器
    const renderTrend = () => {
        if (trend === undefined) return null;

        const isTrendPositive = trend > 0;
        const trendIcon = isTrendPositive ? (
            <ArrowUpOutlined style={{ color: '#52c41a' }} />
        ) : (
            <ArrowDownOutlined style={{ color: '#f5222d' }} />
        );

        return (
            <div style={{ marginTop: '8px', display: 'flex', alignItems: 'center', gap: '4px' }}>
                {trendIcon}
                <span style={{
                    color: isTrendPositive ? '#52c41a' : '#f5222d',
                    fontSize: '12px'
                }}>
                    {Math.abs(trend).toFixed(1)}%
                </span>
            </div>
        );
    };

    return (
        <Card
            className="stat-card"
            loading={loading}
            style={{
                height: '100%',
                borderRadius: '8px',
                overflow: 'hidden',
                boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)',
                border: color ? `1px solid ${color}` : undefined,
                borderTop: color ? `3px solid ${color}` : undefined
            }}
        >
            <Statistic
                title={
                    <div style={{
                        display: 'flex',
                        alignItems: 'center',
                        gap: '8px',
                        marginBottom: '8px',
                        color: '#666'
                    }}>
                        {effectiveIcon && <span className="stat-icon">{effectiveIcon}</span>}
                        <span>{title}</span>
                        {description && (
                            <Tooltip title={description}>
                                <InfoCircleOutlined style={{ color: '#999', fontSize: '14px' }} />
                            </Tooltip>
                        )}
                    </div>
                }
                value={value}
                suffix={suffix}
                precision={precision}
                formatter={formatter}
                valueStyle={{
                    fontSize: '24px',
                    fontWeight: 'bold',
                    color: color || '#1890ff'
                }}
            />
            {renderTrend()}
        </Card>
    );
};

export default StatCard; 