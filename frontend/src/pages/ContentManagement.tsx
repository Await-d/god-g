import React, { useState, useEffect } from 'react';
import {
    Table, Button, Input, Space, Modal, Form, Tag, message, Popconfirm,
    Select, DatePicker, Typography, Row, Col, Card, Spin, Divider
} from 'antd';
import {
    PlusOutlined, EditOutlined, DeleteOutlined, SearchOutlined,
    CheckCircleOutlined, StopOutlined, EyeOutlined
} from '@ant-design/icons';
import contentService from '@/services/contentService';
import { ContentItem } from '@/types';
import dayjs from 'dayjs';

const { Title, Text } = Typography;
const { TextArea } = Input;
const { Option } = Select;

const ContentManagement: React.FC = () => {
    // 状态定义
    const [contents, setContents] = useState<ContentItem[]>([]);
    const [total, setTotal] = useState<number>(0);
    const [loading, setLoading] = useState<boolean>(false);
    const [pageIndex, setPageIndex] = useState<number>(1);
    const [pageSize, setPageSize] = useState<number>(10);
    const [searchText, setSearchText] = useState<string>('');
    const [isPublishedFilter, setIsPublishedFilter] = useState<boolean | undefined>(undefined);

    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [modalTitle, setModalTitle] = useState<string>('');
    const [currentContent, setCurrentContent] = useState<ContentItem | null>(null);
    const [previewModalVisible, setPreviewModalVisible] = useState<boolean>(false);

    const [form] = Form.useForm();

    // 加载内容列表
    const loadContents = async () => {
        try {
            setLoading(true);
            const response = await contentService.getContents({
                pageIndex,
                pageSize,
                search: searchText || undefined,
                isPublished: isPublishedFilter
            });

            // 修复空值检查
            if (response) {
                setContents(response.items);
                setTotal(response.totalCount);
            } else {
                setContents([]);
                setTotal(0);
                message.error('获取内容数据失败');
            }
        } catch (error) {
            message.error('加载内容列表失败');
            console.error('加载内容列表失败:', error);
        } finally {
            setLoading(false);
        }
    };

    // 首次加载和依赖变化时重新加载
    useEffect(() => {
        loadContents();
    }, [pageIndex, pageSize, searchText, isPublishedFilter]);

    // 表格列定义
    const columns = [
        {
            title: '标题',
            dataIndex: 'title',
            key: 'title',
            render: (text: string, record: ContentItem) => (
                <a onClick={() => handlePreview(record)}>{text}</a>
            ),
        },
        {
            title: '状态',
            dataIndex: 'isPublished',
            key: 'isPublished',
            render: (isPublished: boolean) => (
                isPublished ?
                    <Tag color="green">已发布</Tag> :
                    <Tag color="orange">未发布</Tag>
            ),
        },
        {
            title: '标签',
            dataIndex: 'tags',
            key: 'tags',
            render: (tags: string[]) => (
                <>
                    {tags && tags.map(tag => (
                        <Tag key={tag}>{tag}</Tag>
                    ))}
                </>
            ),
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (text: string) => dayjs(text).format('YYYY-MM-DD HH:mm'),
        },
        {
            title: '发布时间',
            dataIndex: 'publishedAt',
            key: 'publishedAt',
            render: (text: string) => text ? dayjs(text).format('YYYY-MM-DD HH:mm') : '-',
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: ContentItem) => (
                <Space size="small">
                    <Button
                        icon={<EyeOutlined />}
                        onClick={() => handlePreview(record)}
                        type="link"
                    />
                    <Button
                        icon={<EditOutlined />}
                        onClick={() => handleEdit(record)}
                        type="link"
                    />
                    {record.isPublished ? (
                        <Popconfirm
                            title="确定要撤回该内容吗？"
                            onConfirm={() => handleUnpublish(record.id)}
                            okText="确定"
                            cancelText="取消"
                        >
                            <Button
                                icon={<StopOutlined />}
                                type="link"
                                danger
                            />
                        </Popconfirm>
                    ) : (
                        <Popconfirm
                            title="确定要发布该内容吗？"
                            onConfirm={() => handlePublish(record.id)}
                            okText="确定"
                            cancelText="取消"
                        >
                            <Button
                                icon={<CheckCircleOutlined />}
                                type="link"
                            />
                        </Popconfirm>
                    )}
                    <Popconfirm
                        title="确定要删除该内容吗？"
                        onConfirm={() => handleDelete(record.id)}
                        okText="确定"
                        cancelText="取消"
                    >
                        <Button
                            icon={<DeleteOutlined />}
                            type="link"
                            danger
                        />
                    </Popconfirm>
                </Space>
            ),
        },
    ];

    // 处理预览
    const handlePreview = (content: ContentItem) => {
        setCurrentContent(content);
        setPreviewModalVisible(true);
    };

    // 处理新建
    const handleCreate = () => {
        setModalTitle('创建内容');
        setCurrentContent(null);
        form.resetFields();
        setModalVisible(true);
    };

    // 处理编辑
    const handleEdit = (content: ContentItem) => {
        setModalTitle('编辑内容');
        setCurrentContent(content);
        form.setFieldsValue({
            title: content.title,
            content: content.content,
            tags: content.tags
        });
        setModalVisible(true);
    };

    // 处理发布
    const handlePublish = async (id: string) => {
        try {
            await contentService.publishContent(id);
            message.success('内容发布成功');
            loadContents();
        } catch (error) {
            message.error('内容发布失败');
            console.error('内容发布失败:', error);
        }
    };

    // 处理撤回
    const handleUnpublish = async (id: string) => {
        try {
            await contentService.unpublishContent(id);
            message.success('内容撤回成功');
            loadContents();
        } catch (error) {
            message.error('内容撤回失败');
            console.error('内容撤回失败:', error);
        }
    };

    // 处理删除
    const handleDelete = async (id: string) => {
        try {
            await contentService.deleteContent(id);
            message.success('内容删除成功');
            loadContents();
        } catch (error) {
            message.error('内容删除失败');
            console.error('内容删除失败:', error);
        }
    };

    // 处理保存
    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            if (currentContent) {
                // 更新
                await contentService.updateContent(currentContent.id, values);
                message.success('内容更新成功');
            } else {
                // 创建
                await contentService.createContent({
                    ...values,
                    authorId: '系统' // 这里应该使用实际的用户ID
                });
                message.success('内容创建成功');
            }
            setModalVisible(false);
            loadContents();
        } catch (error) {
            message.error('操作失败');
            console.error('操作失败:', error);
        }
    };

    // 处理搜索
    const handleSearch = (value: string) => {
        setSearchText(value);
        setPageIndex(1);
    };

    // 处理状态筛选
    const handleStatusFilterChange = (value: string) => {
        setIsPublishedFilter(value === 'all' ? undefined : value === 'published');
        setPageIndex(1);
    };

    return (
        <div className="content-management">
            <Title level={2}>内容管理</Title>
            <Divider />

            {/* 搜索和筛选 */}
            <Row gutter={16} style={{ marginBottom: 16 }}>
                <Col span={8}>
                    <Input.Search
                        placeholder="搜索内容"
                        onSearch={handleSearch}
                        enterButton
                    />
                </Col>
                <Col span={4}>
                    <Select
                        placeholder="内容状态"
                        style={{ width: '100%' }}
                        defaultValue="all"
                        onChange={handleStatusFilterChange}
                    >
                        <Option value="all">全部</Option>
                        <Option value="published">已发布</Option>
                        <Option value="unpublished">未发布</Option>
                    </Select>
                </Col>
                <Col span={12} style={{ textAlign: 'right' }}>
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={handleCreate}
                    >
                        新建内容
                    </Button>
                </Col>
            </Row>

            {/* 内容列表 */}
            <Table
                columns={columns}
                dataSource={contents}
                rowKey="id"
                loading={loading}
                pagination={{
                    current: pageIndex,
                    pageSize: pageSize,
                    total: total,
                    showSizeChanger: true,
                    showQuickJumper: true,
                    showTotal: (total) => `共 ${total} 条记录`,
                    onChange: (page, pageSize) => {
                        setPageIndex(page);
                        setPageSize(pageSize);
                    },
                }}
            />

            {/* 创建/编辑表单 */}
            <Modal
                title={modalTitle}
                open={modalVisible}
                onOk={handleSave}
                onCancel={() => setModalVisible(false)}
                width={800}
                destroyOnClose
            >
                <Form
                    form={form}
                    layout="vertical"
                    initialValues={{ tags: [] }}
                >
                    <Form.Item
                        name="title"
                        label="标题"
                        rules={[{ required: true, message: '请输入标题' }]}
                    >
                        <Input placeholder="请输入标题" />
                    </Form.Item>
                    <Form.Item
                        name="content"
                        label="内容"
                        rules={[{ required: true, message: '请输入内容' }]}
                    >
                        <TextArea rows={10} placeholder="请输入内容" />
                    </Form.Item>
                    <Form.Item
                        name="tags"
                        label="标签"
                    >
                        <Select
                            mode="tags"
                            placeholder="添加标签"
                            style={{ width: '100%' }}
                        />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 预览内容 */}
            <Modal
                title="内容预览"
                open={previewModalVisible}
                onCancel={() => setPreviewModalVisible(false)}
                footer={null}
                width={800}
            >
                {currentContent && (
                    <Card>
                        <Title level={3}>{currentContent.title}</Title>
                        <Space size={8} style={{ marginBottom: 16 }}>
                            {currentContent.isPublished ? (
                                <Tag color="green">已发布</Tag>
                            ) : (
                                <Tag color="orange">未发布</Tag>
                            )}
                            {currentContent.tags && currentContent.tags.map(tag => (
                                <Tag key={tag}>{tag}</Tag>
                            ))}
                        </Space>
                        <Divider />
                        <div style={{ whiteSpace: 'pre-wrap' }}>
                            {currentContent.content}
                        </div>
                        <Divider />
                        <Row>
                            <Col span={12}>
                                <Text type="secondary">
                                    创建时间: {dayjs(currentContent.createdAt).format('YYYY-MM-DD HH:mm')}
                                </Text>
                            </Col>
                            <Col span={12} style={{ textAlign: 'right' }}>
                                {currentContent.publishedAt && (
                                    <Text type="secondary">
                                        发布时间: {dayjs(currentContent.publishedAt).format('YYYY-MM-DD HH:mm')}
                                    </Text>
                                )}
                            </Col>
                        </Row>
                    </Card>
                )}
            </Modal>
        </div>
    );
};

export default ContentManagement; 