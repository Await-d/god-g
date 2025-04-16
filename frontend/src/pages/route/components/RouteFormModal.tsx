import React, { useState, useEffect } from 'react';
import {
    Modal,
    Form,
    Input,
    Select,
    Switch,
    message,
    InputNumber,
    Divider,
    Tabs,
    Button,
    Row,
    Col,
    Space,
    Tooltip,
    Spin,
    Typography,
    Card,
    Empty
} from 'antd';
import {
    QuestionCircleOutlined,
    PlusOutlined,
    MinusCircleOutlined,
    EyeOutlined
} from '@ant-design/icons';
import {
    Route,
    CustomRouteTargetType,
    CustomRouteResponseType,
    CreateRouteRequest,
    UpdateRouteRequest,
    RouteParameter
} from '@/types/route';
import routeService from '@/services/routeService';
import MediaCategorySelector from './MediaCategorySelector';
import MediaFileSelector from './MediaFileSelector';

const { Option } = Select;
const { TabPane } = Tabs;
const { TextArea } = Input;

interface RouteFormModalProps {
    visible: boolean;
    route: Route | null;
    onCancel: () => void;
    onFinish: () => void;
}

/**
 * 路由表单模态框
 */
const RouteFormModal: React.FC<RouteFormModalProps> = ({
    visible,
    route,
    onCancel,
    onFinish
}) => {
    const [form] = Form.useForm();
    const [loading, setLoading] = useState<boolean>(false);
    const [activeTab, setActiveTab] = useState<string>('basic');
    const [targetType, setTargetType] = useState<CustomRouteTargetType | undefined>(
        route?.targetType ?? CustomRouteTargetType.Text
    );
    const [responseType, setResponseType] = useState<CustomRouteResponseType | undefined>(
        route?.responseType ?? CustomRouteResponseType.Text
    );
    const [categoryId, setCategoryId] = useState<string | undefined>(route?.categoryId);

    // 预览相关状态
    const [previewVisible, setPreviewVisible] = useState<boolean>(false);
    const [previewLoading, setPreviewLoading] = useState<boolean>(false);
    const [previewResult, setPreviewResult] = useState<any>(null);
    const [previewError, setPreviewError] = useState<string>('');

    /**
     * 当路由信息变更时重置表单
     */
    useEffect(() => {
        if (visible) {
            form.resetFields();

            if (route) {
                form.setFieldsValue({
                    ...route,
                });

                setTargetType(route.targetType);
                setResponseType(route.responseType);
                setCategoryId(route.categoryId);
            } else {
                setTargetType(CustomRouteTargetType.Text);
                setResponseType(CustomRouteResponseType.Text);
                setCategoryId(undefined);

                // 设置默认值
                form.setFieldsValue({
                    targetType: CustomRouteTargetType.Text,
                    responseType: CustomRouteResponseType.Text,
                    isActive: true,
                    isRandom: false,
                    cacheSeconds: 0,
                    accessControl: 0
                });
            }
        }
    }, [visible, route, form]);

    /**
     * 处理表单提交
     */
    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();
            setLoading(true);

            // 处理空字符串
            Object.keys(values).forEach(key => {
                if (values[key] === '') {
                    values[key] = undefined;
                }
            });

            // 确保参数格式正确
            if (values.parameters) {
                values.parameters = values.parameters.map((param: any) => ({
                    ...param,
                    type: Number(param.type),
                    isRequired: Boolean(param.isRequired)
                }));
            }

            if (route) {
                // 更新路由
                const updateData: UpdateRouteRequest = {
                    ...values,
                    id: route.id
                };

                const updatedRoute = await routeService.updateRoute(updateData);
                if (updatedRoute) {
                    message.success('更新路由成功');
                    onFinish();
                } else {
                    message.error('更新路由失败');
                }
            } else {
                // 创建路由
                const createData: CreateRouteRequest = values;

                const createdRoute = await routeService.createRoute(createData);
                if (createdRoute) {
                    message.success('创建路由成功');
                    onFinish();
                } else {
                    message.error('创建路由失败');
                }
            }
        } catch (error) {
            console.error('提交表单失败:', error);
            message.error('提交表单失败，请检查表单内容');
        } finally {
            setLoading(false);
        }
    };

    /**
     * 预览路由效果
     */
    const handlePreview = async () => {
        try {
            // 验证表单中最基本的字段
            await form.validateFields(['path', 'targetType', 'responseType']);

            setPreviewVisible(true);
            setPreviewLoading(true);
            setPreviewError('');

            const values = form.getFieldsValue(true);

            // 处理参数，构建参数对象
            const parameters: Record<string, string> = {};
            if (values.parameters && Array.isArray(values.parameters)) {
                values.parameters.forEach((param: any) => {
                    if (param.name && param.defaultValue) {
                        parameters[param.name] = param.defaultValue;
                    }
                });
            }

            // 调用路由执行接口
            const result = await routeService.executeRoute(
                values.path,
                parameters,
                values.accessPassword
            );

            setPreviewResult(result);
        } catch (error: any) {
            console.error('预览路由失败:', error);
            setPreviewError(error.message || '预览失败，请检查表单内容');
            setPreviewResult(null);
        } finally {
            setPreviewLoading(false);
        }
    };

    /**
     * 关闭预览模态框
     */
    const handleClosePreview = () => {
        setPreviewVisible(false);
    };

    /**
     * 检查路径是否存在
     */
    const checkPathExists = async (path: string): Promise<boolean> => {
        if (!path) return false;

        try {
            const exists = await routeService.checkPathExists(path, route?.id);
            return !exists;
        } catch (error) {
            console.error('检查路径是否存在失败:', error);
            return false;
        }
    };

    /**
     * 处理目标类型变更
     */
    const handleTargetTypeChange = (value: CustomRouteTargetType) => {
        setTargetType(value);

        // 当目标类型变更时，调整相关字段
        if (value === CustomRouteTargetType.Text) {
            form.setFieldsValue({
                targetUrl: undefined
            });
        } else if (value === CustomRouteTargetType.ExternalUrl) {
            form.setFieldsValue({
                content: undefined
            });
        } else if (value === CustomRouteTargetType.Image) {
            form.setFieldsValue({
                content: undefined,
                targetUrl: undefined,
                responseType: CustomRouteResponseType.Image
            });
            setResponseType(CustomRouteResponseType.Image);
        } else if (value === CustomRouteTargetType.Music) {
            form.setFieldsValue({
                content: undefined,
                targetUrl: undefined,
                responseType: CustomRouteResponseType.Audio
            });
            setResponseType(CustomRouteResponseType.Audio);
        } else if (value === CustomRouteTargetType.Video) {
            form.setFieldsValue({
                content: undefined,
                targetUrl: undefined,
                responseType: CustomRouteResponseType.Video
            });
            setResponseType(CustomRouteResponseType.Video);
        }
    };

    /**
     * 处理响应类型变更
     */
    const handleResponseTypeChange = (value: CustomRouteResponseType) => {
        setResponseType(value);
    };

    /**
     * 处理选择媒体分类
     */
    const handleSelectCategory = (id: string, name: string) => {
        setCategoryId(id);
        form.setFieldsValue({ categoryId: id });
    };

    /**
     * 渲染目标类型相关的表单项
     */
    const renderTargetTypeFields = () => {
        if (!targetType && !form.getFieldValue('targetType')) {
            return null;
        }

        const currentTargetType = targetType || form.getFieldValue('targetType');

        if (currentTargetType === CustomRouteTargetType.Text) {
            return (
                <Form.Item
                    name="content"
                    label="内容"
                    rules={[{ required: true, message: '请输入内容' }]}
                >
                    <TextArea rows={8} placeholder="请输入文字内容" />
                </Form.Item>
            );
        } else if (currentTargetType === CustomRouteTargetType.ExternalUrl) {
            return (
                <Form.Item
                    name="targetUrl"
                    label="目标URL"
                    rules={[
                        { required: true, message: '请输入目标URL' },
                        { type: 'url', message: '请输入有效的URL' }
                    ]}
                >
                    <Input placeholder="请输入外部URL，例如: https://example.com" />
                </Form.Item>
            );
        }

        return null;
    };

    /**
     * 渲染基本信息表单
     */
    const renderBasicForm = () => {
        return (
            <TabPane tab="基本信息" key="basic">
                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name="name"
                            label="路由名称"
                            rules={[{ required: true, message: '请输入路由名称' }]}
                        >
                            <Input placeholder="请输入路由名称" />
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name="path"
                            label="路由路径"
                            rules={[
                                { required: true, message: '请输入路由路径' },
                                {
                                    validator: async (_, value) => {
                                        if (value && !(await checkPathExists(value))) {
                                            throw new Error('路径已存在');
                                        }
                                    }
                                }
                            ]}
                        >
                            <Input placeholder="请输入路由路径，例如: api/data" />
                        </Form.Item>
                    </Col>
                </Row>

                <Form.Item
                    name="categoryId"
                    label={
                        <span>
                            媒体分类
                            <Tooltip title="选择路由的数据源分类">
                                <QuestionCircleOutlined style={{ marginLeft: 4 }} />
                            </Tooltip>
                        </span>
                    }
                    rules={[{ required: true, message: '请选择媒体分类' }]}
                >
                    <MediaCategorySelector
                        value={categoryId}
                        onChange={handleSelectCategory}
                    />
                </Form.Item>

                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name="targetType"
                            label={
                                <span>
                                    目标类型
                                    <Tooltip title="选择路由的目标类型">
                                        <QuestionCircleOutlined style={{ marginLeft: 4 }} />
                                    </Tooltip>
                                </span>
                            }
                            rules={[{ required: true, message: '请选择目标类型' }]}
                        >
                            <Select placeholder="请选择目标类型" onChange={handleTargetTypeChange}>
                                <Option value={CustomRouteTargetType.Text}>文字</Option>
                                <Option value={CustomRouteTargetType.Image}>图片</Option>
                                <Option value={CustomRouteTargetType.Music}>音乐</Option>
                                <Option value={CustomRouteTargetType.Video}>视频</Option>
                                <Option value={CustomRouteTargetType.ExternalUrl}>外部URL</Option>
                            </Select>
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name="responseType"
                            label="响应类型"
                            rules={[{ required: true, message: '请选择响应类型' }]}
                        >
                            <Select placeholder="请选择响应类型" onChange={handleResponseTypeChange}>
                                <Option value={CustomRouteResponseType.Text}>文本</Option>
                                <Option value={CustomRouteResponseType.Json}>JSON</Option>
                                <Option value={CustomRouteResponseType.Html}>HTML</Option>
                                <Option value={CustomRouteResponseType.Image}>图片</Option>
                                <Option value={CustomRouteResponseType.Video}>视频</Option>
                                <Option value={CustomRouteResponseType.Audio}>音频</Option>
                                <Option value={CustomRouteResponseType.FileStream}>文件流</Option>
                                <Option value={CustomRouteResponseType.Xml}>XML</Option>
                            </Select>
                        </Form.Item>
                    </Col>
                </Row>

                {renderTargetTypeFields()}

                <Row gutter={16}>
                    <Col span={8}>
                        <Form.Item
                            name="isActive"
                            label="是否启用"
                            valuePropName="checked"
                        >
                            <Switch />
                        </Form.Item>
                    </Col>
                    <Col span={8}>
                        <Form.Item
                            name="isRandom"
                            label="随机返回"
                            valuePropName="checked"
                        >
                            <Switch />
                        </Form.Item>
                    </Col>
                    <Col span={8}>
                        <Form.Item
                            name="cacheSeconds"
                            label="缓存时间(秒)"
                        >
                            <InputNumber min={0} placeholder="0表示不缓存" style={{ width: '100%' }} />
                        </Form.Item>
                    </Col>
                </Row>
            </TabPane>
        );
    };

    /**
     * 渲染访问控制表单
     */
    const renderAccessControlForm = () => {
        return (
            <TabPane tab="访问控制" key="access">
                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name="accessControl"
                            label="访问控制级别"
                            rules={[{ required: true, message: '请选择访问控制级别' }]}
                            initialValue={0}
                        >
                            <Select placeholder="请选择访问控制级别">
                                <Option value={0}>无限制</Option>
                                <Option value={1}>需要密码</Option>
                                <Option value={2}>需要登录</Option>
                                <Option value={3}>需要特定角色</Option>
                            </Select>
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name="accessPassword"
                            label="访问密码"
                        >
                            <Input.Password placeholder="请输入访问密码" />
                        </Form.Item>
                    </Col>
                </Row>

                <Form.Item
                    name="accessLimit"
                    label="访问限制次数"
                >
                    <InputNumber min={0} placeholder="0表示不限制" style={{ width: '100%' }} />
                </Form.Item>
            </TabPane>
        );
    };

    /**
     * 渲染参数表单
     */
    const renderParametersForm = () => {
        return (
            <TabPane tab="路由参数" key="params">
                <Form.List name="parameters">
                    {(fields, { add, remove }) => (
                        <>
                            {fields.map(({ key, name, ...restField }) => (
                                <Row key={key} gutter={16} style={{ marginBottom: 8 }}>
                                    <Col span={6}>
                                        <Form.Item
                                            {...restField}
                                            name={[name, 'name']}
                                            rules={[{ required: true, message: '请输入参数名称' }]}
                                        >
                                            <Input placeholder="参数名称" />
                                        </Form.Item>
                                    </Col>
                                    <Col span={4}>
                                        <Form.Item
                                            {...restField}
                                            name={[name, 'type']}
                                            rules={[{ required: true, message: '请选择参数类型' }]}
                                        >
                                            <Select placeholder="参数类型">
                                                <Option value={0}>字符串</Option>
                                                <Option value={1}>数字</Option>
                                                <Option value={2}>布尔值</Option>
                                                <Option value={3}>日期</Option>
                                            </Select>
                                        </Form.Item>
                                    </Col>
                                    <Col span={5}>
                                        <Form.Item
                                            {...restField}
                                            name={[name, 'defaultValue']}
                                        >
                                            <Input placeholder="默认值" />
                                        </Form.Item>
                                    </Col>
                                    <Col span={4}>
                                        <Form.Item
                                            {...restField}
                                            name={[name, 'isRequired']}
                                            valuePropName="checked"
                                        >
                                            <Switch checkedChildren="必填" unCheckedChildren="可选" />
                                        </Form.Item>
                                    </Col>
                                    <Col span={4}>
                                        <Form.Item
                                            {...restField}
                                            name={[name, 'description']}
                                        >
                                            <Input placeholder="描述" />
                                        </Form.Item>
                                    </Col>
                                    <Col span={1}>
                                        <MinusCircleOutlined onClick={() => remove(name)} />
                                    </Col>
                                </Row>
                            ))}
                            <Form.Item>
                                <Button
                                    type="dashed"
                                    onClick={() => add()}
                                    block
                                    icon={<PlusOutlined />}
                                >
                                    添加参数
                                </Button>
                            </Form.Item>
                        </>
                    )}
                </Form.List>
            </TabPane>
        );
    };

    /**
     * 渲染高级设置表单
     */
    const renderAdvancedForm = () => {
        return (
            <TabPane tab="高级设置" key="advanced">
                <Form.Item
                    name="responseTemplate"
                    label="响应模板"
                >
                    <TextArea rows={6} placeholder="可选的响应模板（支持模板变量）" />
                </Form.Item>

                <Divider>过滤器设置</Divider>

                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name={['filter', 'fileTypeFilter']}
                            label="文件类型过滤"
                        >
                            <Input placeholder="例如: jpg,png,gif" />
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name={['filter', 'fileNameFilter']}
                            label="文件名过滤"
                        >
                            <Input placeholder="例如: *.jpg" />
                        </Form.Item>
                    </Col>
                </Row>

                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name={['filter', 'tagFilter']}
                            label="标签过滤"
                        >
                            <Input placeholder="例如: tag1,tag2" />
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name={['filter', 'maxResults']}
                            label="最大结果数"
                        >
                            <InputNumber min={1} style={{ width: '100%' }} />
                        </Form.Item>
                    </Col>
                </Row>

                <Divider>响应策略设置</Divider>

                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name={['responseStrategy', 'selectionStrategy']}
                            label="选择策略"
                        >
                            <Select placeholder="请选择选择策略">
                                <Option value="random">随机</Option>
                                <Option value="sequential">顺序</Option>
                                <Option value="newest">最新</Option>
                                <Option value="oldest">最旧</Option>
                            </Select>
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name={['responseStrategy', 'ensureDistinct']}
                            label="确保不同"
                            valuePropName="checked"
                        >
                            <Switch />
                        </Form.Item>
                    </Col>
                </Row>

                <Row gutter={16}>
                    <Col span={12}>
                        <Form.Item
                            name={['responseStrategy', 'cacheDurationSeconds']}
                            label="缓存持续时间(秒)"
                        >
                            <InputNumber min={0} placeholder="0表示不缓存" style={{ width: '100%' }} />
                        </Form.Item>
                    </Col>
                    <Col span={12}>
                        <Form.Item
                            name={['responseStrategy', 'supportPagination']}
                            label="支持分页"
                            valuePropName="checked"
                        >
                            <Switch />
                        </Form.Item>
                    </Col>
                </Row>
            </TabPane>
        );
    };

    /**
     * 渲染预览结果
     */
    const renderPreviewContent = () => {
        const { Text, Title, Paragraph } = Typography;

        if (previewLoading) {
            return (
                <div style={{ textAlign: 'center', padding: '30px 0' }}>
                    <Spin tip="预览加载中..." />
                </div>
            );
        }

        if (previewError) {
            return (
                <div style={{ textAlign: 'center', padding: '20px 0' }}>
                    <Text type="danger">{previewError}</Text>
                </div>
            );
        }

        if (!previewResult) {
            return <Empty description="暂无预览数据" />;
        }

        // 根据不同的响应类型渲染不同的内容
        const responseType = form.getFieldValue('responseType');

        return (
            <div>
                <Divider>预览结果</Divider>

                {/* 预览信息 */}
                <Row gutter={[16, 16]}>
                    <Col span={24}>
                        <Text type="secondary">响应类型: {previewResult.responseTypeName}</Text>
                    </Col>
                </Row>

                {/* 内容展示 */}
                {(responseType === CustomRouteResponseType.Text ||
                    responseType === CustomRouteResponseType.Html ||
                    responseType === CustomRouteResponseType.Xml) && (
                        <Card
                            size="small"
                            title="内容"
                            style={{ marginTop: 16 }}
                            bodyStyle={{ maxHeight: '300px', overflow: 'auto' }}
                        >
                            <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                                {previewResult.content}
                            </pre>
                        </Card>
                    )}

                {/* JSON数据 */}
                {responseType === CustomRouteResponseType.Json && previewResult.jsonData && (
                    <Card
                        size="small"
                        title="JSON数据"
                        style={{ marginTop: 16 }}
                        bodyStyle={{ maxHeight: '300px', overflow: 'auto' }}
                    >
                        <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                            {JSON.stringify(previewResult.jsonData, null, 2)}
                        </pre>
                    </Card>
                )}

                {/* 重定向URL */}
                {previewResult.redirectUrl && (
                    <Card size="small" title="重定向URL" style={{ marginTop: 16 }}>
                        <a href={previewResult.redirectUrl} target="_blank" rel="noopener noreferrer">
                            {previewResult.redirectUrl}
                        </a>
                    </Card>
                )}

                {/* 文件路径 */}
                {previewResult.filePaths && previewResult.filePaths.length > 0 && (
                    <Card
                        size="small"
                        title="文件路径"
                        style={{ marginTop: 16 }}
                        bodyStyle={{ maxHeight: '300px', overflow: 'auto' }}
                    >
                        <ul>
                            {previewResult.filePaths.map((path: string, index: number) => (
                                <li key={index}>
                                    <Text copyable>{path}</Text>
                                </li>
                            ))}
                        </ul>
                    </Card>
                )}

                {/* 图片预览 */}
                {responseType === CustomRouteResponseType.Image && previewResult.filePaths && previewResult.filePaths.length > 0 && (
                    <Card
                        size="small"
                        title="图片预览"
                        style={{ marginTop: 16 }}
                        bodyStyle={{ textAlign: 'center' }}
                    >
                        <img
                            src={previewResult.filePaths[0]}
                            alt="图片预览"
                            style={{ maxWidth: '100%', maxHeight: '300px' }}
                        />
                    </Card>
                )}

                {/* 执行信息 */}
                <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
                    <Col span={24}>
                        <Text type="secondary">
                            执行时间: {previewResult.executionTimeMs}ms |
                            {previewResult.isFromCache ? ' 来自缓存' : ' 实时生成'}
                        </Text>
                    </Col>
                </Row>
            </div>
        );
    };

    return (
        <>
            <Modal
                title={route ? '编辑路由' : '创建路由'}
                visible={visible}
                width={800}
                onCancel={onCancel}
                confirmLoading={loading}
                onOk={handleSubmit}
                footer={[
                    <Button key="preview" type="dashed" icon={<EyeOutlined />} onClick={handlePreview}>
                        预览
                    </Button>,
                    <Button key="cancel" onClick={onCancel}>
                        取消
                    </Button>,
                    <Button key="submit" type="primary" loading={loading} onClick={handleSubmit}>
                        确定
                    </Button>
                ]}
            >
                <Form
                    form={form}
                    layout="vertical"
                    initialValues={{
                        isActive: true,
                        isRandom: false,
                        cacheSeconds: 0,
                        targetType: CustomRouteTargetType.Text,
                        responseType: CustomRouteResponseType.Text,
                        ...route
                    }}
                >
                    <Tabs activeKey={activeTab} onChange={setActiveTab}>
                        {renderBasicForm()}
                        {renderAccessControlForm()}
                        {renderParametersForm()}
                        {renderAdvancedForm()}
                    </Tabs>
                </Form>
            </Modal>

            {/* 预览结果模态框 */}
            <Modal
                title="路由预览"
                visible={previewVisible}
                width={700}
                onCancel={handleClosePreview}
                footer={[
                    <Button key="close" onClick={handleClosePreview}>
                        关闭
                    </Button>
                ]}
            >
                {renderPreviewContent()}
            </Modal>
        </>
    );
};

export default RouteFormModal; 