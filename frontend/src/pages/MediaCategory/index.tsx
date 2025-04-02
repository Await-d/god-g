import React, { useEffect, useState } from 'react';
import {
    Typography,
    Tree,
    Button,
    Card,
    Row,
    Col,
    Modal,
    Form,
    Input,
    Dropdown,
    Menu,
    Space,
    Popconfirm,
    message,
    InputNumber,
    Tooltip,
    Empty,
    Tag,
    Select
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    MoreOutlined,
    NodeExpandOutlined,
    SortAscendingOutlined,
    FolderOpenOutlined,
    FolderOutlined,
    EyeOutlined,
    EyeInvisibleOutlined
} from '@ant-design/icons';
import type { DataNode } from 'antd/es/tree';
import mediaCategoryService, { MediaCategoryDto, MediaCategoryCreateRequest, MediaCategoryUpdateRequest, MediaCategoryMoveRequest } from '@/services/mediaCategoryService';

const { Title } = Typography;
const { DirectoryTree } = Tree;

// 将后端分类数据转换为Tree组件需要的数据结构
const convertToTreeData = (categories: MediaCategoryDto[]): DataNode[] => {
    return categories.map(cat => ({
        title: cat.name,
        key: cat.id,
        isLeaf: (cat.children?.length || 0) === 0,
        icon: ({ expanded }: { expanded: boolean }) => expanded ? <FolderOpenOutlined /> : <FolderOutlined />,
        selectable: true,
        data: cat,
        children: cat.children ? convertToTreeData(cat.children) : []
    }));
};

const MediaCategoryPage: React.FC = () => {
    const [categories, setCategories] = useState<MediaCategoryDto[]>([]);
    const [treeData, setTreeData] = useState<DataNode[]>([]);
    const [selectedCategory, setSelectedCategory] = useState<MediaCategoryDto | null>(null);
    const [loading, setLoading] = useState<boolean>(false);

    // 模态框状态
    const [createModalVisible, setCreateModalVisible] = useState<boolean>(false);
    const [editModalVisible, setEditModalVisible] = useState<boolean>(false);
    const [moveModalVisible, setMoveModalVisible] = useState<boolean>(false);

    // 表单实例
    const [createForm] = Form.useForm();
    const [editForm] = Form.useForm();
    const [moveForm] = Form.useForm();

    // 加载分类树数据
    const loadCategoryTree = async () => {
        setLoading(true);
        try {
            const data = await mediaCategoryService.getCategoryTree();
            if (data) {
                setCategories(data);
                setTreeData(convertToTreeData(data));
            }
        } catch (error) {
            message.error('获取分类树失败');
            console.error('Failed to load category tree:', error);
        } finally {
            setLoading(false);
        }
    };

    // 首次加载数据
    useEffect(() => {
        loadCategoryTree();
    }, []);

    // 处理树节点选择
    const handleSelect = (selectedKeys: React.Key[], info: any) => {
        if (selectedKeys.length > 0 && info.node.data) {
            setSelectedCategory(info.node.data);
        } else {
            setSelectedCategory(null);
        }
    };

    // 创建分类相关函数
    const showCreateModal = (parentId: string | null = null) => {
        createForm.setFieldsValue({
            parentId: parentId,
            name: '',
            description: '',
            sortOrder: 0
        });
        setCreateModalVisible(true);
    };

    const handleCreateSubmit = async () => {
        try {
            const values = await createForm.validateFields();
            const newCategory = await mediaCategoryService.createCategory(values as MediaCategoryCreateRequest);
            if (newCategory) {
                message.success('创建分类成功');
                setCreateModalVisible(false);
                createForm.resetFields();
                loadCategoryTree();
            }
        } catch (error) {
            message.error('创建分类失败');
            console.error('Failed to create category:', error);
        }
    };

    // 编辑分类相关函数
    const showEditModal = (category: MediaCategoryDto) => {
        editForm.setFieldsValue({
            name: category.name,
            description: category.description,
            sortOrder: category.sortOrder
        });
        setEditModalVisible(true);
    };

    const handleEditSubmit = async () => {
        if (!selectedCategory) return;

        try {
            const values = await editForm.validateFields();
            const updatedCategory = await mediaCategoryService.updateCategory(
                selectedCategory.id,
                values as MediaCategoryUpdateRequest
            );
            if (updatedCategory) {
                message.success('更新分类成功');
                setEditModalVisible(false);
                editForm.resetFields();
                loadCategoryTree();
            }
        } catch (error) {
            message.error('更新分类失败');
            console.error('Failed to update category:', error);
        }
    };

    // 移动分类相关函数
    const showMoveModal = (category: MediaCategoryDto) => {
        moveForm.setFieldsValue({
            parentId: category.parentId
        });
        setMoveModalVisible(true);
    };

    const handleMoveSubmit = async () => {
        if (!selectedCategory) return;

        try {
            const values = await moveForm.validateFields();
            const movedCategory = await mediaCategoryService.moveCategory(
                selectedCategory.id,
                values as MediaCategoryMoveRequest
            );
            if (movedCategory) {
                message.success('移动分类成功');
                setMoveModalVisible(false);
                moveForm.resetFields();
                loadCategoryTree();
            }
        } catch (error) {
            message.error('移动分类失败');
            console.error('Failed to move category:', error);
        }
    };

    // 删除分类
    const handleDelete = async (categoryId: string) => {
        try {
            const success = await mediaCategoryService.deleteCategory(categoryId);
            if (success) {
                message.success('删除分类成功');
                if (selectedCategory?.id === categoryId) {
                    setSelectedCategory(null);
                }
                loadCategoryTree();
            } else {
                message.error('删除分类失败');
            }
        } catch (error) {
            message.error('删除分类失败，可能存在子分类');
            console.error('Failed to delete category:', error);
        }
    };

    // 激活/停用分类
    const handleToggleActivation = async (categoryId: string, isActive: boolean) => {
        try {
            const updatedCategory = isActive
                ? await mediaCategoryService.deactivateCategory(categoryId)
                : await mediaCategoryService.activateCategory(categoryId);

            if (updatedCategory) {
                message.success(`${isActive ? '停用' : '激活'}分类成功`);
                loadCategoryTree();
                if (selectedCategory?.id === categoryId) {
                    setSelectedCategory(updatedCategory);
                }
            }
        } catch (error) {
            message.error(`${isActive ? '停用' : '激活'}分类失败`);
            console.error(`Failed to ${isActive ? 'deactivate' : 'activate'} category:`, error);
        }
    };

    // 渲染分类操作菜单
    const renderCategoryActions = (category: MediaCategoryDto) => (
        <Menu>
            <Menu.Item key="edit" icon={<EditOutlined />} onClick={() => showEditModal(category)}>
                编辑分类
            </Menu.Item>
            <Menu.Item key="move" icon={<NodeExpandOutlined />} onClick={() => showMoveModal(category)}>
                移动分类
            </Menu.Item>
            <Menu.Item
                key="activation"
                icon={category.isActive ? <EyeInvisibleOutlined /> : <EyeOutlined />}
                onClick={() => handleToggleActivation(category.id, category.isActive)}
            >
                {category.isActive ? '停用分类' : '激活分类'}
            </Menu.Item>
            <Menu.Divider />
            <Menu.Item
                key="delete"
                icon={<DeleteOutlined />}
                danger
            >
                <Popconfirm
                    title="确定要删除这个分类吗?"
                    description="删除分类将同时移除其与媒体项的关联，但不会删除媒体项本身。"
                    onConfirm={() => handleDelete(category.id)}
                    okText="确定"
                    cancelText="取消"
                >
                    删除分类
                </Popconfirm>
            </Menu.Item>
        </Menu>
    );

    // 渲染分类树的展示区域
    const renderCategoryTree = () => (
        <Card loading={loading} title="分类结构">
            {treeData.length > 0 ? (
                <DirectoryTree
                    defaultExpandAll
                    treeData={treeData}
                    onSelect={handleSelect}
                    blockNode
                />
            ) : (
                <Empty
                    description="没有分类数据"
                    image={Empty.PRESENTED_IMAGE_SIMPLE}
                />
            )}
            <div style={{ marginTop: 16 }}>
                <Button
                    type="dashed"
                    icon={<PlusOutlined />}
                    onClick={() => showCreateModal(null)}
                    block
                >
                    添加根分类
                </Button>
            </div>
        </Card>
    );

    // 渲染分类详情区域
    const renderCategoryDetail = () => (
        <Card
            title="分类详情"
            extra={
                selectedCategory && (
                    <Dropdown menu={{ items: renderCategoryActions(selectedCategory) }}>
                        <Button
                            icon={<MoreOutlined />}
                            type="text"
                        />
                    </Dropdown>
                )
            }
        >
            {selectedCategory ? (
                <Row gutter={[16, 16]}>
                    <Col span={24}>
                        <Space direction="vertical" style={{ width: '100%' }}>
                            <div>
                                <strong>名称：</strong> {selectedCategory.name}
                                {!selectedCategory.isActive && (
                                    <Tag color="red" style={{ marginLeft: 8 }}>已停用</Tag>
                                )}
                            </div>
                            <div><strong>描述：</strong> {selectedCategory.description}</div>
                            <div><strong>路径：</strong> {selectedCategory.path}</div>
                            <div><strong>排序序号：</strong> {selectedCategory.sortOrder}</div>
                            <div><strong>创建时间：</strong> {new Date(selectedCategory.createdAt).toLocaleString()}</div>
                            <div><strong>更新时间：</strong> {new Date(selectedCategory.updatedAt).toLocaleString()}</div>
                            <div><strong>子分类数量：</strong> {selectedCategory.childCount || 0}</div>
                        </Space>
                    </Col>
                    <Col span={24}>
                        <Space>
                            <Button
                                type="primary"
                                icon={<PlusOutlined />}
                                onClick={() => showCreateModal(selectedCategory.id)}
                            >
                                添加子分类
                            </Button>
                            <Button
                                icon={<EditOutlined />}
                                onClick={() => showEditModal(selectedCategory)}
                            >
                                编辑分类
                            </Button>
                            <Popconfirm
                                title="确定要删除这个分类吗?"
                                description="删除分类将同时移除其与媒体项的关联，但不会删除媒体项本身。"
                                onConfirm={() => handleDelete(selectedCategory.id)}
                                okText="确定"
                                cancelText="取消"
                            >
                                <Button
                                    danger
                                    icon={<DeleteOutlined />}
                                >
                                    删除分类
                                </Button>
                            </Popconfirm>
                        </Space>
                    </Col>
                </Row>
            ) : (
                <Empty description="请从左侧选择一个分类" />
            )}
        </Card>
    );

    return (
        <div>
            <Title level={2}>媒体分类管理</Title>
            <Row gutter={16}>
                <Col span={8}>
                    {renderCategoryTree()}
                </Col>
                <Col span={16}>
                    {renderCategoryDetail()}
                </Col>
            </Row>

            {/* 创建分类模态框 */}
            <Modal
                title="创建分类"
                open={createModalVisible}
                onOk={handleCreateSubmit}
                onCancel={() => setCreateModalVisible(false)}
                destroyOnClose
            >
                <Form
                    form={createForm}
                    layout="vertical"
                >
                    <Form.Item
                        name="parentId"
                        label="父分类"
                        hidden
                    >
                        <Input />
                    </Form.Item>
                    <Form.Item
                        name="name"
                        label="分类名称"
                        rules={[{ required: true, message: '请输入分类名称' }]}
                    >
                        <Input placeholder="请输入分类名称" />
                    </Form.Item>
                    <Form.Item
                        name="description"
                        label="分类描述"
                    >
                        <Input.TextArea rows={3} placeholder="请输入分类描述" />
                    </Form.Item>
                    <Form.Item
                        name="sortOrder"
                        label="排序序号"
                        initialValue={0}
                        tooltip="序号越小显示越靠前"
                    >
                        <InputNumber min={0} max={1000} />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 编辑分类模态框 */}
            <Modal
                title="编辑分类"
                open={editModalVisible}
                onOk={handleEditSubmit}
                onCancel={() => setEditModalVisible(false)}
                destroyOnClose
            >
                <Form
                    form={editForm}
                    layout="vertical"
                >
                    <Form.Item
                        name="name"
                        label="分类名称"
                        rules={[{ required: true, message: '请输入分类名称' }]}
                    >
                        <Input placeholder="请输入分类名称" />
                    </Form.Item>
                    <Form.Item
                        name="description"
                        label="分类描述"
                    >
                        <Input.TextArea rows={3} placeholder="请输入分类描述" />
                    </Form.Item>
                    <Form.Item
                        name="sortOrder"
                        label="排序序号"
                        tooltip="序号越小显示越靠前"
                    >
                        <InputNumber min={0} max={1000} />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 移动分类模态框 */}
            <Modal
                title="移动分类"
                open={moveModalVisible}
                onOk={handleMoveSubmit}
                onCancel={() => setMoveModalVisible(false)}
                destroyOnClose
            >
                <Form
                    form={moveForm}
                    layout="vertical"
                >
                    <Form.Item
                        name="parentId"
                        label="选择新的父分类"
                        extra="选择空表示移动到根级别"
                    >
                        <Select
                            placeholder="请选择新的父分类"
                            allowClear
                            options={categories.map(cat => ({
                                label: cat.name,
                                value: cat.id,
                                disabled: selectedCategory?.id === cat.id || cat.path.includes(selectedCategory?.id || '')
                            }))}
                        />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default MediaCategoryPage; 