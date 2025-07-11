import React, { useState, useEffect } from 'react';
import { Select, Spin, message } from 'antd';
import routeService from '@/services/routeService';

const { Option } = Select;

interface MediaCategorySelectorProps {
    value?: string;
    onChange?: (value: string, label: string) => void;
    style?: React.CSSProperties;
    placeholder?: string;
    disabled?: boolean;
}

/**
 * 媒体分类选择器组件
 */
const MediaCategorySelector: React.FC<MediaCategorySelectorProps> = ({
    value,
    onChange,
    style,
    placeholder = '请选择媒体分类',
    disabled = false
}) => {
    const [loading, setLoading] = useState<boolean>(false);
    const [categories, setCategories] = useState<{ id: string; name: string }[]>([]);

    /**
     * 加载媒体分类列表
     */
    const loadCategories = async () => {
        try {
            setLoading(true);
            const data = await routeService.getMediaCategories();
            if (data) {
                setCategories(data);
            }
        } catch (error) {
            console.error('加载媒体分类失败:', error);
            message.error('加载媒体分类失败');
        } finally {
            setLoading(false);
        }
    };

    /**
     * 组件加载时获取媒体分类列表
     */
    useEffect(() => {
        loadCategories();
    }, []);

    /**
     * 处理选择变更
     */
    const handleChange = (selectedValue: string) => {
        if (!onChange) return;

        const selected = categories.find(cat => cat.id === selectedValue);
        if (selected) {
            onChange(selected.id, selected.name);
        }
    };

    return (
        <Select
            showSearch
            value={value}
            placeholder={placeholder}
            style={{ width: '100%', ...style }}
            onChange={handleChange}
            filterOption={(input, option) =>
                option?.children?.toString().toLowerCase().indexOf(input.toLowerCase()) >= 0 || false
            }
            notFoundContent={loading ? <Spin size="small" /> : null}
            disabled={disabled || loading}
        >
            {categories.map(category => (
                <Option key={category.id} value={category.id}>
                    {category.name}
                </Option>
            ))}
        </Select>
    );
};

export default MediaCategorySelector; 