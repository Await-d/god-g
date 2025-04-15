import React, { useState, useEffect } from 'react';
import { Select, Spin, message, Empty, Cascader } from 'antd';
import routeService from '@/services/routeService';

interface MediaFileSelectorProps {
    value?: string;
    onChange?: (value: string, label: string) => void;
    style?: React.CSSProperties;
    placeholder?: string;
    disabled?: boolean;
}

/**
 * 媒体文件选择器组件
 */
const MediaFileSelector: React.FC<MediaFileSelectorProps> = ({
    value,
    onChange,
    style,
    placeholder = '请选择媒体文件',
    disabled = false
}) => {
    const [loading, setLoading] = useState<boolean>(false);
    const [categories, setCategories] = useState<{ id: string; name: string }[]>([]);
    const [files, setFiles] = useState<{ categoryId: string; files: { id: string; name: string; fileType: string }[] }[]>([]);
    const [options, setOptions] = useState<any[]>([]);

    /**
     * 加载媒体分类列表
     */
    const loadCategories = async () => {
        try {
            setLoading(true);
            const data = await routeService.getMediaCategories();
            if (data) {
                setCategories(data);

                // 构建级联选择器选项
                const cascaderOptions = data.map(category => ({
                    value: category.id,
                    label: category.name,
                    isLeaf: false,
                }));

                setOptions(cascaderOptions);
            }
        } catch (error) {
            console.error('加载媒体分类失败:', error);
            message.error('加载媒体分类失败');
        } finally {
            setLoading(false);
        }
    };

    /**
     * 获取分类下的文件
     */
    const loadFiles = async (categoryId: string) => {
        // 检查是否已加载过此分类下的文件
        const existingFiles = files.find(item => item.categoryId === categoryId);
        if (existingFiles) return;

        try {
            setLoading(true);
            const data = await routeService.getMediaFiles(categoryId);
            if (data) {
                // 更新文件列表
                setFiles([...files, { categoryId, files: data }]);

                // 更新级联选择器选项
                const newOptions = [...options];
                const targetOption = newOptions.find(option => option.value === categoryId);

                if (targetOption) {
                    targetOption.children = data.map(file => ({
                        value: file.id,
                        label: file.name,
                        isLeaf: true,
                        fileType: file.fileType
                    }));

                    setOptions(newOptions);
                }
            }
        } catch (error) {
            console.error('加载媒体文件失败:', error);
            message.error('加载媒体文件失败');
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
     * 处理级联选择加载
     */
    const loadData = async (selectedOptions: any[]) => {
        const targetOption = selectedOptions[selectedOptions.length - 1];
        targetOption.loading = true;

        await loadFiles(targetOption.value);
        targetOption.loading = false;
    };

    /**
     * 处理选择变更
     */
    const handleChange = (value: string[]) => {
        if (!onChange || !value || value.length < 2) return;

        // 获取选中的分类和文件
        const categoryId = value[0];
        const fileId = value[1];

        // 找到分类名和文件名
        const category = categories.find(cat => cat.id === categoryId);
        const fileList = files.find(item => item.categoryId === categoryId)?.files || [];
        const file = fileList.find(f => f.id === fileId);

        if (category && file) {
            onChange(fileId, `${category.name} / ${file.name}`);
        }
    };

    /**
     * 处理显示值
     */
    const displayRender = (labels: string[]) => {
        if (labels.length === 0) return placeholder;
        return labels.join(' / ');
    };

    return (
        <Cascader
            options={options}
            loadData={loadData}
            onChange={handleChange as any}
            changeOnSelect={false}
            displayRender={displayRender}
            placeholder={placeholder}
            style={{ width: '100%', ...style }}
            disabled={disabled || loading}
            notFoundContent={loading ? <Spin size="small" /> : <Empty description="暂无数据" />}
        />
    );
};

export default MediaFileSelector; 