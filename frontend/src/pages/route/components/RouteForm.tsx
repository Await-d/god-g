import React, { useState, useEffect } from 'react';
import { Form, Input, Button, Select, Switch, Tabs, message, Space, Divider, Card } from 'antd';
import { MinusCircleOutlined, PlusOutlined } from '@ant-design/icons';
import { createRoute, updateRoute, RouteDto, checkPathExists } from '@/services/routeService';
import CodeEditor, { CodeLanguage } from '@/components/common/CodeEditor';

const { Option } = Select;
const { TabPane } = Tabs;
const { TextArea } = Input;

interface RouteFormProps {
    route: RouteDto | null;
    type: 'create' | 'edit';
    onSuccess: () => void;
    onCancel: () => void;
}

const RouteForm: React.FC<RouteFormProps> = ({ route, type, onSuccess, onCancel }) => {
    const [form] = Form.useForm();
    const [loading, setLoading] = useState(false);
    const [activeTab, setActiveTab] = useState('basic');
    const [responseType, setResponseType] = useState(route?.responseType || 'Json');
    const [targetType, setTargetType] = useState(route?.targetType || 'Static');
    const [isPathValid, setIsPathValid] = useState(true);
    const [isValidating, setIsValidating] = useState(false);

    // 表单初始化
    useEffect(() => {
        if (route) {
            form.setFieldsValue({
                ...route,
                // 特殊处理嵌套字段
                parameters: route.parameters || [],
                filter: route.filter || {
                    fileTypeFilter: "",
                    fileNameFilter: "",
                    tagFilter: "",
                    maxResults: 0,
                    orderBy: "CreatedAt",
                    isAscending: true
                },
                responseStrategy: route.responseStrategy || {
                    selectionStrategy: "First",
                    supportPagination: false,
                    defaultPageSize: 10
                }
            });
            setResponseType(route.responseType);
            setTargetType(route.targetType);
        } else {
            form.setFieldsValue({
                name: "",
                path: "",
                responseType: "Json",
                targetType: "Static",
                content: "",
                targetUrl: "",
                isRandom: false,
                isActive: true,
                accessControl: "Public",
                accessPassword: "",
                accessLimit: 0,
                cacheSeconds: 0,
                responseTemplate: "",
                parameters: [],
                filter: {
                    fileTypeFilter: "",
                    fileNameFilter: "",
                    tagFilter: "",
                    maxResults: 0,
                    orderBy: "CreatedAt",
                    isAscending: true
                },
                responseStrategy: {
                    selectionStrategy: "First",
                    supportPagination: false,
                    defaultPageSize: 10
                }
            });
        }
    }, [route, form]);

    // 验证路径是否存在
    const validatePath = async (path: string) => {
        if (!path) return;
        setIsValidating(true);
        try {
            const excludeId = type === 'edit' ? route?.id : undefined;
            const exists = await checkPathExists(path, excludeId);
            setIsPathValid(!exists);
            return exists ? Promise.reject(new Error('路径已存在')) : Promise.resolve();
        } catch (error) {
            setIsPathValid(true);
            return Promise.resolve();
        } finally {
            setIsValidating(false);
        }
    };

    // 提交表单
    const handleSubmit = async (values: any) => {
        setLoading(true);
        try {
            if (type === 'create') {
                await createRoute(values);
                message.success('创建成功');
            } else if (type === 'edit' && route) {
                await updateRoute(route.id, { ...values, id: route.id });
                message.success('更新成功');
            }
            onSuccess();
        } catch (error) {
            console.error('保存路由失败:', error);
            message.error('保存失败');
        } finally {
            setLoading(false);
        }
    };

    return (
        <Form
            form={form}
            layout="vertical"
            onFinish={handleSubmit}
            initialValues={{
                isRandom: false,
                isActive: true,
                parameters: [],
                filter: {},
                responseStrategy: {
                    defaultPageSize: 10
                }
            }}
            style={{ maxHeight: '70vh', overflow: 'auto', padding: '0 20px' }}
        >
            <Tabs
                activeKey={activeTab}
                onChange={setActiveTab}
                items={[
                    {
                        key: 'basic',
                        label: '基础信息',
                        children: (
                            <>
                                <Form.Item
                                    name="name"
                                    label="路由名称"
                                    rules={[{ required: true, message: '请输入路由名称' }]}
                                >
                                    <Input placeholder="请输入路由名称" />
                                </Form.Item>

                                <Form.Item
                                    name="path"
                                    label="路由路径"
                                    rules={[
                                        { required: true, message: '请输入路由路径' },
                                        { validator: async (_, value) => validatePath(value) }
                                    ]}
                                    validateStatus={isPathValid ? 'success' : 'error'}
                                    help={!isPathValid && '路径已存在'}
                                >
                                    <Input
                                        placeholder="请输入路由路径，以/开头"
                                        addonBefore="/"
                                        onChange={(e) => {
                                            const value = e.target.value;
                                            if (value && !value.startsWith('/')) {
                                                form.setFieldsValue({ path: '/' + value });
                                            }
                                        }}
                                    />
                                </Form.Item>

                                <Form.Item
                                    name="responseType"
                                    label="响应类型"
                                    rules={[{ required: true, message: '请选择响应类型' }]}
                                >
                                    <Select placeholder="请选择响应类型" onChange={(value) => setResponseType(value)}>
                                        <Option value={4}>JSON</Option>
                                        <Option value={7}>HTML</Option>
                                        <Option value={1}>Text</Option>
                                        <Option value={8}>XML</Option>
                                        <Option value={0}>Image</Option>
                                        <Option value={2}>Video</Option>
                                        <Option value={3}>Audio</Option>
                                        <Option value={5}>FileStream</Option>
                                        <Option value={6}>Redirect</Option>
                                    </Select>
                                </Form.Item>

                                <Form.Item
                                    name="targetType"
                                    label="目标类型"
                                    rules={[{ required: true, message: '请选择目标类型' }]}
                                >
                                    <Select placeholder="请选择目标类型" onChange={(value) => setTargetType(value)}>
                                        <Option value="Static">静态内容</Option>
                                        <Option value="Url">外部URL</Option>
                                        <Option value="MediaFile">媒体文件</Option>
                                        <Option value="MediaCategory">媒体分类</Option>
                                        <Option value="Api">API</Option>
                                        <Option value="Template">模板</Option>
                                    </Select>
                                </Form.Item>

                                {targetType === 'MediaCategory' && (
                                    <Form.Item
                                        name="categoryId"
                                        label="媒体分类"
                                        rules={[{ required: true, message: '请选择媒体分类' }]}
                                    >
                                        <Select placeholder="请选择媒体分类">
                                            {/* 这里应该是从API获取媒体分类列表 */}
                                            <Option value="placeholder">示例分类</Option>
                                        </Select>
                                    </Form.Item>
                                )}

                                {targetType === 'Url' && (
                                    <Form.Item
                                        name="targetUrl"
                                        label="目标URL"
                                        rules={[
                                            { required: true, message: '请输入目标URL' },
                                            { type: 'url', message: '请输入有效的URL' }
                                        ]}
                                    >
                                        <Input placeholder="请输入目标URL" />
                                    </Form.Item>
                                )}

                                {(targetType === 'Static' || targetType === 'Template') && (
                                    <Form.Item
                                        name="content"
                                        label="内容"
                                        rules={[{ required: true, message: '请输入内容' }]}
                                    >
                                        {responseType === 'Html' || responseType === 'Xml' || responseType === 'Json' ? (
                                            <CodeEditor
                                                value={form.getFieldValue('content')}
                                                language={(responseType.toLowerCase() as CodeLanguage)}
                                                onChange={(value) => form.setFieldsValue({ content: value })}
                                                height="300px"
                                            />
                                        ) : (
                                            <TextArea rows={10} placeholder="请输入内容" />
                                        )}
                                    </Form.Item>
                                )}

                                <Form.Item name="isRandom" valuePropName="checked" label="随机返回">
                                    <Switch />
                                </Form.Item>

                                <Form.Item name="isActive" valuePropName="checked" label="启用状态">
                                    <Switch />
                                </Form.Item>
                            </>
                        )
                    },
                    {
                        key: 'params',
                        label: '参数配置',
                        children: (
                            <Card title="路由参数" bordered={false}>
                                <Form.List name="parameters">
                                    {(fields, { add, remove }) => (
                                        <>
                                            {fields.map(({ key, name, ...restField }) => (
                                                <div key={key} style={{ display: 'flex', marginBottom: 8, gap: 8, alignItems: 'baseline' }}>
                                                    <Form.Item
                                                        {...restField}
                                                        name={[name, 'name']}
                                                        rules={[{ required: true, message: '参数名称不能为空' }]}
                                                        style={{ flex: 1 }}
                                                    >
                                                        <Input placeholder="参数名称" />
                                                    </Form.Item>
                                                    <Form.Item
                                                        {...restField}
                                                        name={[name, 'type']}
                                                        rules={[{ required: true, message: '请选择类型' }]}
                                                        style={{ flex: 1 }}
                                                    >
                                                        <Select placeholder="参数类型">
                                                            <Option value="String">字符串</Option>
                                                            <Option value="Number">数字</Option>
                                                            <Option value="Boolean">布尔值</Option>
                                                            <Option value="Date">日期</Option>
                                                            <Option value="File">文件</Option>
                                                        </Select>
                                                    </Form.Item>
                                                    <Form.Item
                                                        {...restField}
                                                        name={[name, 'defaultValue']}
                                                        style={{ flex: 1 }}
                                                    >
                                                        <Input placeholder="默认值" />
                                                    </Form.Item>
                                                    <Form.Item
                                                        {...restField}
                                                        name={[name, 'isRequired']}
                                                        valuePropName="checked"
                                                        style={{ flex: 0.5 }}
                                                    >
                                                        <Switch checkedChildren="必填" unCheckedChildren="选填" />
                                                    </Form.Item>
                                                    <MinusCircleOutlined onClick={() => remove(name)} />
                                                </div>
                                            ))}
                                            <Form.Item>
                                                <Button type="dashed" onClick={() => add()} block icon={<PlusOutlined />}>
                                                    添加参数
                                                </Button>
                                            </Form.Item>
                                        </>
                                    )}
                                </Form.List>
                            </Card>
                        )
                    },
                    {
                        key: 'access',
                        label: '访问控制',
                        children: (
                            <>
                                <Form.Item name="accessControl" label="访问控制">
                                    <Select placeholder="请选择访问控制方式">
                                        <Option value="Public">公开访问</Option>
                                        <Option value="Private">私有（仅创建者）</Option>
                                        <Option value="Password">密码访问</Option>
                                        <Option value="Token">令牌访问</Option>
                                        <Option value="Login">登录用户</Option>
                                    </Select>
                                </Form.Item>

                                <Form.Item
                                    name="accessPassword"
                                    label="访问密码"
                                    rules={[
                                        {
                                            required: form.getFieldValue('accessControl') === 'Password',
                                            message: '请设置访问密码'
                                        }
                                    ]}
                                >
                                    <Input.Password placeholder="请设置访问密码" />
                                </Form.Item>

                                <Form.Item name="accessLimit" label="访问限制（次/天）">
                                    <Input type="number" placeholder="每天允许访问的次数，0表示不限制" />
                                </Form.Item>

                                <Form.Item name="cacheSeconds" label="缓存时间（秒）">
                                    <Input type="number" placeholder="缓存响应的时间，0表示不缓存" />
                                </Form.Item>
                            </>
                        )
                    },
                    {
                        key: 'advanced',
                        label: '高级设置',
                        children: (
                            <>
                                <Card title="过滤器设置" bordered={false} style={{ marginBottom: 16 }}>
                                    <Form.Item name={['filter', 'fileTypeFilter']} label="文件类型过滤">
                                        <Input placeholder="例如: jpg,png,pdf" />
                                    </Form.Item>

                                    <Form.Item name={['filter', 'fileNameFilter']} label="文件名过滤">
                                        <Input placeholder="文件名包含的关键词" />
                                    </Form.Item>

                                    <Form.Item name={['filter', 'tagFilter']} label="标签过滤">
                                        <Input placeholder="例如: 风景,人物,建筑" />
                                    </Form.Item>

                                    <Form.Item name={['filter', 'maxResults']} label="最大结果数">
                                        <Input type="number" placeholder="返回的最大结果数量" />
                                    </Form.Item>

                                    <Form.Item name={['filter', 'orderBy']} label="排序字段">
                                        <Select placeholder="请选择排序字段">
                                            <Option value="CreatedAt">创建时间</Option>
                                            <Option value="UpdatedAt">更新时间</Option>
                                            <Option value="FileName">文件名</Option>
                                            <Option value="FileSize">文件大小</Option>
                                            <Option value="Random">随机</Option>
                                        </Select>
                                    </Form.Item>

                                    <Form.Item name={['filter', 'isAscending']} valuePropName="checked" label="升序排列">
                                        <Switch />
                                    </Form.Item>
                                </Card>

                                <Card title="响应策略设置" bordered={false}>
                                    <Form.Item name={['responseStrategy', 'selectionStrategy']} label="选择策略">
                                        <Select placeholder="请选择数据选择策略">
                                            <Option value="First">第一个</Option>
                                            <Option value="Last">最后一个</Option>
                                            <Option value="Random">随机选择</Option>
                                            <Option value="All">全部</Option>
                                            <Option value="Rotation">轮换</Option>
                                        </Select>
                                    </Form.Item>

                                    <Form.Item name={['responseStrategy', 'cacheDurationSeconds']} label="缓存持续时间（秒）">
                                        <Input type="number" placeholder="结果缓存时间" />
                                    </Form.Item>

                                    <Form.Item name={['responseStrategy', 'supportPagination']} valuePropName="checked" label="支持分页">
                                        <Switch />
                                    </Form.Item>

                                    <Form.Item name={['responseStrategy', 'defaultPageSize']} label="默认页大小">
                                        <Input type="number" placeholder="默认每页显示数量" />
                                    </Form.Item>

                                    <Form.Item name={['responseStrategy', 'sessionSticky']} valuePropName="checked" label="会话粘性">
                                        <Switch />
                                    </Form.Item>

                                    <Form.Item name={['responseStrategy', 'userSticky']} valuePropName="checked" label="用户粘性">
                                        <Switch />
                                    </Form.Item>
                                </Card>
                            </>
                        )
                    }
                ]}
            />

            <Divider />

            <Form.Item>
                <Space>
                    <Button type="primary" htmlType="submit" loading={loading}>
                        保存
                    </Button>
                    <Button onClick={onCancel}>取消</Button>
                </Space>
            </Form.Item>
        </Form>
    );
};

export default RouteForm; 