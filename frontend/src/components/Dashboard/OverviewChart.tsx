import React, { useState, useEffect } from 'react';
import { Card, Empty, Spin, Radio, Tooltip } from 'antd';
import { InfoCircleOutlined } from '@ant-design/icons';
import { Line } from '@ant-design/charts';

interface ChartDataItem {
    date: string;
    value: number;
    category: string;
}

interface OverviewChartProps {
    /**
     * 图表数据
     */
    data: ChartDataItem[];
    /**
     * 图表标题
     */
    title: string;
    /**
     * 是否加载中
     */
    loading?: boolean;
    /**
     * Y轴标签
     */
    yAxisLabel?: string;
    /**
     * 图表说明
     */
    description?: string;
    /**
     * 时间周期选项
     */
    periodOptions?: { label: string; value: string }[];
    /**
     * 时间周期变化回调
     */
    onPeriodChange?: (period: string) => void;
    /**
     * 时间范围选项(用于兼容旧API)
     */
    timeRanges?: string[];
    /**
     * 选中的时间范围(用于兼容旧API)
     */
    selectedTimeRange?: string;
    /**
     * 时间范围变化回调(用于兼容旧API)
     */
    onTimeRangeChange?: (range: string) => void;
    /**
     * 图表高度
     */
    height?: number;
}

/**
 * 概览图表组件
 * 用于Dashboard中展示趋势数据
 */
const OverviewChart: React.FC<OverviewChartProps> = ({
    data,
    title,
    loading = false,
    yAxisLabel = '',
    description,
    periodOptions = [
        { label: '今日', value: 'today' },
        { label: '本周', value: 'week' },
        { label: '本月', value: 'month' }
    ],
    onPeriodChange,
    // 兼容旧API
    timeRanges,
    selectedTimeRange,
    onTimeRangeChange,
    height = 300
}) => {
    // 使用timeRanges或periodOptions
    const effectivePeriodOptions = timeRanges
        ? timeRanges.map(range => ({ label: range, value: range }))
        : periodOptions;

    // 使用selectedTimeRange或内部state
    const [internalPeriod, setInternalPeriod] = useState(effectivePeriodOptions[0]?.value || 'today');
    const period = selectedTimeRange || internalPeriod;

    // 处理周期变化
    const handlePeriodChange = (e: any) => {
        const value = e.target.value;

        // 如果提供了selectedTimeRange和onTimeRangeChange，则使用它们
        if (selectedTimeRange !== undefined && onTimeRangeChange) {
            onTimeRangeChange(value);
        } else {
            setInternalPeriod(value);
            if (onPeriodChange) {
                onPeriodChange(value);
            }
        }
    };

    // 图表配置
    const config = {
        data,
        xField: 'date',
        yField: 'value',
        seriesField: 'category',
        yAxis: {
            title: {
                text: yAxisLabel,
            },
        },
        legend: {
            position: 'top-right',
        },
        smooth: true,
        animation: {
            appear: {
                animation: 'path-in',
                duration: 1000,
            },
        },
        tooltip: {
            formatter: (datum: any) => {
                return { name: datum.category, value: datum.value };
            },
        },
        height: height - 70, // 减去标题和内边距的高度
    };

    return (
        <Card
            title={
                <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <span>{title}</span>
                        {description && (
                            <Tooltip title={description}>
                                <InfoCircleOutlined style={{ color: '#999' }} />
                            </Tooltip>
                        )}
                    </div>
                    <Radio.Group
                        value={period}
                        onChange={handlePeriodChange}
                        optionType="button"
                        buttonStyle="solid"
                        size="small"
                    >
                        {effectivePeriodOptions.map(option => (
                            <Radio.Button key={option.value} value={option.value}>
                                {option.label}
                            </Radio.Button>
                        ))}
                    </Radio.Group>
                </div>
            }
            styles={{
                body: { padding: '12px', height: `${height - 70}px` }
            }}
            style={{
                height: `${height}px`,
                borderRadius: '8px',
                overflow: 'hidden',
                boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)',
            }}
        >
            {loading ? (
                <div style={{ height: '100%', display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
                    <Spin />
                </div>
            ) : data.length === 0 ? (
                <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="暂无数据" />
            ) : (
                <Line {...config} />
            )}
        </Card>
    );
};

export default OverviewChart; 