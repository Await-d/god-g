import React, { useState, useEffect, useRef } from 'react';
import {
    Form,
    Input,
    Select,
    Button,
    Table,
    Space,
    Popconfirm,
    Card,
    Typography,
    Switch,
    InputNumber,
    Tooltip
} from 'antd';
import { DeleteOutlined, PlusOutlined, QuestionCircleOutlined } from '@ant-design/icons';
// 使用any类型代替特定的接口，以避免丢失的模块依赖
type Rule = any;

const { Option } = Select;
const { Title, Text } = Typography;

export interface ParamRule {
    key: string;
    name: string;
    type: string;
    required: boolean;
    defaultValue?: string | number | boolean;
    min?: number;
    max?: number;
    pattern?: string;
    description?: string;
}

export interface RouteParamValidatorProps {
    value?: ParamRule[];
    onChange?: (params: ParamRule[]) => void;
    readOnly?: boolean;
}

const typeOptions = [
    { label: '字符串', value: 'string' },
    { label: '数字', value: 'number' },
    { label: '布尔值', value: 'boolean' },
    { label: '数组', value: 'array' },
    { label: '对象', value: 'object' },
    { label: '日期', value: 'date' },
];

const RouteParamValidator: React.FC<RouteParamValidatorProps> = ({
    value = [],
    onChange,
    readOnly = false
}) => {
    const [params, setParams] = useState<ParamRule[]>(value);
    const [form] = Form.useForm();
    const [editingKey, setEditingKey] = useState<string>('');
    const prevValueRef = useRef<ParamRule[] | undefined>();

    useEffect(() => {
        // 通过深度比较避免不必要的状态更新
        if (JSON.stringify(value) !== JSON.stringify(prevValueRef.current)) {
            setParams(value);
            prevValueRef.current = value;
        }
    }, [value]);

    const handleDelete = (key: string) => {
        const newParams = params.filter(item => item.key !== key);
        setParams(newParams);

        // 避免因为小的状态变化而导致无限循环
        if (JSON.stringify(newParams) !== JSON.stringify(value)) {
            onChange?.(newParams);
        }
    };

    const isEditing = (record: ParamRule) => record.key === editingKey;

    const edit = (record: ParamRule) => {
        form.setFieldsValue({
            ...record,
            // 默认值只在记录没有值时设置
            name: record.name || '',
            type: record.type || 'string',
            required: record.required ?? true,
            defaultValue: record.defaultValue || '',
            min: record.min,
            max: record.max,
            pattern: record.pattern || '',
            description: record.description || '',
        });
        setEditingKey(record.key);
    };

    const cancel = () => {
        setEditingKey('');
    };

    const save = async (key: string) => {
        try {
            const row = await form.validateFields();
            const newParams = [...params];
            const index = newParams.findIndex(item => key === item.key);

            if (index > -1) {
                const item = newParams[index];
                newParams.splice(index, 1, { ...item, ...row, key });
                setParams(newParams);
                setEditingKey('');

                // 避免因为小的状态变化而导致无限循环
                if (JSON.stringify(newParams) !== JSON.stringify(value)) {
                    onChange?.(newParams);
                }
            } else {
                const newParam = {
                    ...row,
                    key: `param-${Date.now()}`
                };
                newParams.push(newParam);
                setParams(newParams);
                setEditingKey('');

                // 避免因为小的状态变化而导致无限循环
                if (JSON.stringify(newParams) !== JSON.stringify(value)) {
                    onChange?.(newParams);
                }
            }
        } catch (errInfo) {
            console.error('Validate Failed:', errInfo);
        }
    };

    const addParam = () => {
        const newParam = {
            key: `param-${Date.now()}`,
            name: '',
            type: 'string',
            required: true,
            defaultValue: '',
            description: ''
        };

        edit(newParam);
    };

    const columns = [
        {
            title: '参数名',
            dataIndex: 'name',
            key: 'name',
            editable: true,
            width: '15%',
            render: (_: any, record: ParamRule) => record.name,
        },
        {
            title: '类型',
            dataIndex: 'type',
            key: 'type',
            editable: true,
            width: '12%',
            render: (_: any, record: ParamRule) => {
                const typeLabel = typeOptions.find(option => option.value === record.type)?.label || record.type;
                return typeLabel;
            }
        },
        {
            title: '必填',
            dataIndex: 'required',
            key: 'required',
            editable: true,
            width: '8%',
            render: (_: any, record: ParamRule) => (
                record.required ? '是' : '否'
            ),
        },
        {
            title: '默认值',
            dataIndex: 'defaultValue',
            key: 'defaultValue',
            editable: true,
            width: '12%',
            render: (_: any, record: ParamRule) => {
                if (record.defaultValue === undefined || record.defaultValue === null) return '-';
                if (typeof record.defaultValue === 'boolean') {
                    return record.defaultValue ? '是' : '否';
                }
                return String(record.defaultValue);
            },
        },
        {
            title: '验证规则',
            dataIndex: 'validationRules',
            key: 'validationRules',
            width: '20%',
            render: (_: any, record: ParamRule) => {
                const rules = [];

                if (record.min !== undefined && record.type === 'number') {
                    rules.push(`最小值: ${record.min}`);
                } else if (record.min !== undefined && (record.type === 'string' || record.type === 'array')) {
                    rules.push(`最小长度: ${record.min}`);
                }

                if (record.max !== undefined && record.type === 'number') {
                    rules.push(`最大值: ${record.max}`);
                } else if (record.max !== undefined && (record.type === 'string' || record.type === 'array')) {
                    rules.push(`最大长度: ${record.max}`);
                }

                if (record.pattern) {
                    rules.push(`正则: ${record.pattern}`);
                }

                return rules.length ? rules.join(', ') : '-';
            },
        },
        {
            title: '描述',
            dataIndex: 'description',
            key: 'description',
            editable: true,
            ellipsis: true,
            width: '20%',
        },
        {
            title: '操作',
            dataIndex: 'operation',
            width: '13%',
            render: (_: any, record: ParamRule) => {
                const editable = isEditing(record);

                if (readOnly) return null;

                return editable ? (
                    <span>
                        <a onClick={() => save(record.key)} style={{ marginRight: 8 }}>
                            保存
                        </a>
                        <a onClick={cancel}>取消</a>
                    </span>
                ) : (
                    <Space>
                        <a
                            onClick={() => edit(record)}
                            style={{
                                color: editingKey !== '' ? '#d9d9d9' : '',
                                pointerEvents: editingKey !== '' ? 'none' : 'auto',
                                cursor: editingKey !== '' ? 'not-allowed' : 'pointer'
                            }}
                        >
                            编辑
                        </a>
                        <Popconfirm
                            title="确定删除此参数?"
                            onConfirm={() => handleDelete(record.key)}
                            okText="是"
                            cancelText="否"
                        >
                            <a
                                style={{
                                    color: editingKey !== '' ? '#d9d9d9' : '',
                                    pointerEvents: editingKey !== '' ? 'none' : 'auto',
                                    cursor: editingKey !== '' ? 'not-allowed' : 'pointer'
                                }}
                            >
                                删除
                            </a>
                        </Popconfirm>
                    </Space>
                );
            },
        },
    ];

    const mergedColumns = columns.map(col => {
        if (!col.editable) {
            return col;
        }
        return {
            ...col,
            onCell: (record: ParamRule) => ({
                record,
                dataIndex: col.dataIndex,
                title: col.title,
                editing: isEditing(record),
            }),
        };
    });

    const EditableCell: React.FC<any> = ({
        editing,
        dataIndex,
        title,
        record,
        children,
        ...restProps
    }) => {
        let inputNode = <Input />;

        if (dataIndex === 'type') {
            inputNode = (
                <Select>
                    {typeOptions.map(option => (
                        <Option key={option.value} value={option.value}>{option.label}</Option>
                    ))}
                </Select>
            );
        } else if (dataIndex === 'required') {
            inputNode = <Switch />;
        } else if (dataIndex === 'defaultValue') {
            // 根据类型选择不同的输入组件
            if (record?.type === 'number') {
                inputNode = <InputNumber style={{ width: '100%' }} />;
            } else if (record?.type === 'boolean') {
                inputNode = <Switch />;
            } else {
                inputNode = <Input />;
            }
        }

        const rules: Rule[] = [];
        if (dataIndex === 'name') {
            rules.push({ required: true, message: `请输入${title}!` });
        }

        return (
            <td {...restProps}>
                {editing ? (
                    <Form.Item
                        name={dataIndex}
                        style={{ margin: 0 }}
                        rules={rules}
                    >
                        {inputNode}
                    </Form.Item>
                ) : (
                    children
                )}
            </td>
        );
    };

    const renderValidationFields = () => {
        const currentType = Form.useWatch('type', form);

        return (
            <>
                {(currentType === 'string' || currentType === 'array') && (
                    <>
                        <Form.Item name="min" label="最小长度">
                            <InputNumber min={0} />
                        </Form.Item>
                        <Form.Item name="max" label="最大长度">
                            <InputNumber min={1} />
                        </Form.Item>
                    </>
                )}

                {currentType === 'number' && (
                    <>
                        <Form.Item name="min" label="最小值">
                            <InputNumber />
                        </Form.Item>
                        <Form.Item name="max" label="最大值">
                            <InputNumber />
                        </Form.Item>
                    </>
                )}

                {currentType === 'string' && (
                    <Form.Item name="pattern" label="正则表达式">
                        <Input />
                    </Form.Item>
                )}
            </>
        );
    };

    return (
        <Card variant="outlined">
            <Title level={5}>
                路由参数验证
                <Tooltip title="配置API路由的参数验证规则，支持类型检查和自定义验证">
                    <QuestionCircleOutlined style={{ marginLeft: 8, color: '#1890ff' }} />
                </Tooltip>
            </Title>

            <Form form={form} component={false}>
                <Table
                    components={{
                        body: {
                            cell: EditableCell,
                        },
                    }}
                    bordered
                    dataSource={params}
                    columns={mergedColumns}
                    rowClassName="editable-row"
                    pagination={false}
                    scroll={{ x: 1200, y: 300 }}
                />
            </Form>

            {editingKey !== '' && (
                <Card style={{ marginTop: 16 }} size="small" title="参数详细配置" variant="outlined">
                    <div className="param-edit-container">
                        <Form.Item name="name" label="参数名" rules={[{ required: true }]}>
                            <Input placeholder="参数名称" />
                        </Form.Item>

                        <Form.Item name="type" label="参数类型" rules={[{ required: true }]}>
                            <Select>
                                {typeOptions.map(option => (
                                    <Option key={option.value} value={option.value}>{option.label}</Option>
                                ))}
                            </Select>
                        </Form.Item>

                        <Form.Item name="required" label="是否必填" valuePropName="checked">
                            <Switch />
                        </Form.Item>

                        <Form.Item name="defaultValue" label="默认值">
                            {Form.useWatch('type', form) === 'boolean' ? (
                                <Switch />
                            ) : Form.useWatch('type', form) === 'number' ? (
                                <InputNumber style={{ width: '100%' }} />
                            ) : (
                                <Input />
                            )}
                        </Form.Item>

                        {renderValidationFields()}

                        <Form.Item name="description" label="描述">
                            <Input.TextArea rows={2} />
                        </Form.Item>

                        <Form.Item>
                            <Space>
                                <Button type="primary" onClick={() => save(editingKey)}>
                                    保存
                                </Button>
                                <Button onClick={cancel}>
                                    取消
                                </Button>
                            </Space>
                        </Form.Item>
                    </div>
                </Card>
            )}

            {!readOnly && editingKey === '' && (
                <Button
                    type="dashed"
                    onClick={addParam}
                    style={{ width: '100%', marginTop: 16 }}
                    icon={<PlusOutlined />}
                >
                    添加参数
                </Button>
            )}
        </Card>
    );
};

export default RouteParamValidator; 