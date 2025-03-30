import React, { useState, useEffect } from 'react';
import { Form, Input, Select, Button, Card, Space, Tag, Divider, Dropdown, Menu, message } from 'antd';
import { SearchOutlined, PlusOutlined, SaveOutlined, DeleteOutlined, FilterOutlined } from '@ant-design/icons';
import type { MenuProps } from 'antd';

const { Option } = Select;

export interface FilterCondition {
    name?: string;
    path?: string;
    method?: string;
    responseType?: string;
    isActive?: boolean;
    tags?: string[];
}

export interface SavedFilter {
    id: string;
    name: string;
    conditions: FilterCondition;
}

export interface AdvancedSearchFilterProps {
    onSearch?: (values: FilterCondition) => void;
    loading?: boolean;
    value?: any;
    onChange?: (values: any) => void;
    methodOptions?: Array<{ label: string; value: string }>;
    statusOptions?: Array<{ label: string; value: string }>;
    tagOptions?: Array<{ label: string; value: string }>;
}

const AdvancedSearchFilter: React.FC<AdvancedSearchFilterProps> = ({
    onSearch,
    loading = false,
    value,
    onChange,
    methodOptions = [],
    statusOptions = [],
    tagOptions = []
}) => {
    const [form] = Form.useForm();
    const [savedFilters, setSavedFilters] = useState<SavedFilter[]>([]);
    const [saveFilterVisible, setSaveFilterVisible] = useState(false);
    const [filterName, setFilterName] = useState('');

    // 支持外部value和onChange
    useEffect(() => {
        if (value && onChange) {
            form.setFieldsValue(value);
        }
    }, [value, form]);

    // 从本地存储加载已保存的筛选条件
    useEffect(() => {
        const storedFilters = localStorage.getItem('route-saved-filters');
        if (storedFilters) {
            setSavedFilters(JSON.parse(storedFilters));
        }
    }, []);

    // 保存筛选条件到本地存储
    const saveFilters = (filters: SavedFilter[]) => {
        localStorage.setItem('route-saved-filters', JSON.stringify(filters));
        setSavedFilters(filters);
    };

    // 处理表单搜索
    const handleSearch = () => {
        form.validateFields().then(values => {
            if (onSearch) {
                onSearch(values);
            }
            // 支持外部onChange
            if (onChange) {
                onChange(values);
            }
        });
    };

    // 重置表单
    const handleReset = () => {
        form.resetFields();
        if (onSearch) {
            onSearch({});
        }
        // 支持外部onChange
        if (onChange) {
            onChange({});
        }
    };

    // 保存当前筛选条件
    const handleSaveFilter = () => {
        if (!filterName.trim()) {
            message.error('请输入筛选条件名称');
            return;
        }

        const formValues = form.getFieldsValue();
        const newFilter: SavedFilter = {
            id: Date.now().toString(),
            name: filterName,
            conditions: formValues,
        };

        const updatedFilters = [...savedFilters, newFilter];
        saveFilters(updatedFilters);
        setFilterName('');
        setSaveFilterVisible(false);
        message.success('筛选条件已保存');
    };

    // 应用已保存的筛选条件
    const applyFilter = (filter: SavedFilter) => {
        form.setFieldsValue(filter.conditions);
        handleSearch();
    };

    // 删除已保存的筛选条件
    const deleteFilter = (id: string) => {
        const updatedFilters = savedFilters.filter(f => f.id !== id);
        saveFilters(updatedFilters);
        message.success('筛选条件已删除');
    };

    // 构建已保存筛选条件的下拉菜单
    const savedFiltersMenu: MenuProps = {
        items: savedFilters.map(filter => ({
            key: filter.id,
            label: (
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <span>{filter.name}</span>
                    <Button
                        type="text"
                        icon={<DeleteOutlined />}
                        size="small"
                        onClick={(e) => {
                            e.stopPropagation();
                            deleteFilter(filter.id);
                        }}
                    />
                </div>
            ),
            onClick: () => applyFilter(filter)
        })),
    };

    return (
        <Card bordered={false} style={{ marginBottom: 16 }}>
            <Form form={form} layout="vertical" onFinish={handleSearch}>
                <div style={{ display: 'flex', flexWrap: 'wrap', gap: '16px' }}>
                    <Form.Item name="name" label="路由名称" style={{ flex: '1 1 200px' }}>
                        <Input placeholder="请输入路由名称" allowClear />
                    </Form.Item>

                    <Form.Item name="path" label="路由路径" style={{ flex: '1 1 200px' }}>
                        <Input placeholder="请输入路由路径" allowClear />
                    </Form.Item>

                    <Form.Item name="method" label="请求方法" style={{ flex: '1 1 150px' }}>
                        <Select placeholder="请选择请求方法" allowClear>
                            <Option value="GET">GET</Option>
                            <Option value="POST">POST</Option>
                            <Option value="PUT">PUT</Option>
                            <Option value="DELETE">DELETE</Option>
                            <Option value="PATCH">PATCH</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item name="responseType" label="响应类型" style={{ flex: '1 1 150px' }}>
                        <Select placeholder="请选择响应类型" allowClear>
                            <Option value="JSON">JSON</Option>
                            <Option value="XML">XML</Option>
                            <Option value="TEXT">TEXT</Option>
                            <Option value="BINARY">BINARY</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item name="isActive" label="状态" style={{ flex: '1 1 150px' }}>
                        <Select placeholder="请选择状态" allowClear>
                            <Option value={true}>激活</Option>
                            <Option value={false}>禁用</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item name="tags" label="标签" style={{ flex: '1 1 200px' }}>
                        <Select mode="tags" placeholder="请输入标签" allowClear />
                    </Form.Item>
                </div>

                <div style={{ display: 'flex', justifyContent: 'space-between', marginTop: 16 }}>
                    <Space>
                        <Button type="primary" onClick={handleSearch} loading={loading} icon={<SearchOutlined />}>
                            搜索
                        </Button>
                        <Button onClick={handleReset}>重置</Button>
                        <Dropdown menu={savedFiltersMenu} disabled={savedFilters.length === 0}>
                            <Button icon={<FilterOutlined />}>
                                已保存筛选条件 ({savedFilters.length})
                            </Button>
                        </Dropdown>
                    </Space>
                    <Button
                        type="link"
                        icon={<SaveOutlined />}
                        onClick={() => setSaveFilterVisible(!saveFilterVisible)}
                    >
                        保存当前筛选条件
                    </Button>
                </div>

                {saveFilterVisible && (
                    <div style={{ marginTop: 16, display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <Input
                            placeholder="输入筛选条件名称"
                            value={filterName}
                            onChange={(e) => setFilterName(e.target.value)}
                            style={{ maxWidth: '300px' }}
                        />
                        <Button type="primary" onClick={handleSaveFilter}>保存</Button>
                        <Button onClick={() => {
                            setSaveFilterVisible(false);
                            setFilterName('');
                        }}>取消</Button>
                    </div>
                )}
            </Form>
        </Card>
    );
};

export default AdvancedSearchFilter; 