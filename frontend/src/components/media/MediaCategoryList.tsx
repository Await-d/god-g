import React, { useState, useEffect } from 'react';
import {
    Tree,
    Button,
    Card,
    Space,
    message,
    Modal,
    Input,
    Form,
    Popconfirm,
    Switch,
    Tag
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    ExclamationCircleOutlined,
    FolderOutlined,
    FolderOpenOutlined
} from '@ant-design/icons';
import {
    getCategoryTree,
    createCategory,
    updateCategory,
    deleteCategory,
    activateCategory,
    deactivateCategory,
    moveCategory,
    MediaCategory
} from '@/services/mediaService';
import { DataNode } from 'antd/lib/tree';

/**
 * 媒体分类管理组件
 */
const MediaCategoryList: React.FC = () => {
    // 状态
    const [categories, setCategories] = useState<MediaCategory[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [treeData, setTreeData] = useState<DataNode[]>([]);
    const [expandedKeys, setExpandedKeys] = useState<React.Key[]>([]);
    const [selectedKey, setSelectedKey] = useState<string | null>(null);
    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [modalType, setModalType] = useState<'create' | 'edit'>('create');
    const [parentId, setParentId] = useState<string | null>(null);
    const [currentCategory, setCurrentCategory] = useState<MediaCategory | null>(null);
    const [form] = Form.useForm();

    // 加载分类树
    const loadCategories = async () => {
        setLoading(true);
        try {
            const result = await getCategoryTree();
            if (result) {
                setCategories(result);
                // 转换为Tree组件需要的数据结构
                const treeData = convertToTreeData(result);
                setTreeData(treeData);
                // 默认展开所有一级节点
                const rootKeys = result
                    .filter(item => !item.parentId)
                    .map(item => item.id);
                setExpandedKeys(rootKeys);
            }
        } catch (error) {
            console.error('加载分类失败', error);
            message.error('加载分类失败');
        } finally {
            setLoading(false);
        }
    };

    // 初次加载
    useEffect(() => {
        loadCategories();
    }, []);

    // 将分类数据转换为树形结构
    const convertToTreeData = (categories: MediaCategory[]): DataNode[] => {
        // 构建ID到节点的映射
        const idToNodeMap = new Map<string, MediaCategory>();
        categories.forEach(category => {
            idToNodeMap.set(category.id, { ...category, children: [] });
        });

        // 构建树形结构
        const treeData: MediaCategory[] = [];
        categories.forEach(category => {
            const currentNode = idToNodeMap.get(category.id);
            if (currentNode) {
                if (category.parentId) {
                    const parentNode = idToNodeMap.get(category.parentId);
                    if (parentNode && parentNode.children) {
                        parentNode.children.push(currentNode);
                    }
                } else {
                    treeData.push(currentNode);
                }
            }
        });

        // 转换为Tree组件需要的数据结构
        const convertNode = (node: MediaCategory): DataNode => {
            return {
                key: node.id,
                title: (
                    <div className="category-tree-node">
                        <span style={{ marginRight: 8 }}>
                            {node.name}
                        </span>
                        {!node.isActive && (
                            <Tag color="red" style={{ marginRight: 8 }}>已停用</Tag>
                        )}
                        <div className="category-tree-node-actions">
                            <Space size="small">
                                <Button
                                    type="text"
                                    size="small"
                                    icon={<PlusOutlined />}
                                    onClick={(e) => {
                                        e.stopPropagation();
                                        handleCreateSubCategory(node.id);
                                    }}
                                    title="添加子分类"
                                />
                                <Button
                                    type="text"
                                    size="small"
                                    icon={<EditOutlined />}
                                    onClick={(e) => {
                                        e.stopPropagation();
                                        handleEditCategory(node);
                                    }}
                                    title="编辑分类"
                                />
                                <Switch
                                    size="small"
                                    checked={node.isActive}
                                    onChange={(checked, e) => {
                                        e.stopPropagation();
                                        handleToggleStatus(node, checked);
                                    }}
                                    title={node.isActive ? '停用' : '启用'}
                                />
                                <Popconfirm
                                    title="确定要删除该分类吗？"
                                    onConfirm={(e) => {
                                        if (e) e.stopPropagation();
                                        handleDeleteCategory(node.id);
                                    }}
                                    onCancel={(e) => {
                                        if (e) e.stopPropagation();
                                    }}
                                    okText="删除"
                                    cancelText="取消"
                                >
                                    <Button
                                        type="text"
                                        size="small"
                                        danger
                                        icon={<DeleteOutlined />}
                                        onClick={(e) => e.stopPropagation()}
                                        title="删除分类"
                                    />
                                </Popconfirm>
                            </Space>
                        </div>
                    </div>
                ),
                isLeaf: !node.children || node.children.length === 0,
                children: node.children?.map(child => convertNode(child)),
                icon: ({ expanded }) => expanded ? <FolderOpenOutlined /> : <FolderOutlined />
            };
        };

        return treeData.map(node => convertNode(node));
    };

    // 处理选择分类
    const handleSelectCategory = (selectedKeys: React.Key[]) => {
        setSelectedKey(selectedKeys[0] as string);
    };

    // 打开创建根分类弹窗
    const handleCreateRootCategory = () => {
        form.resetFields();
        setModalType('create');
        setParentId(null);
        setCurrentCategory(null);
        setModalVisible(true);
    };

    // 打开创建子分类弹窗
    const handleCreateSubCategory = (parentId: string) => {
        form.resetFields();
        setModalType('create');
        setParentId(parentId);
        setCurrentCategory(null);
        setModalVisible(true);
    };

    // 打开编辑分类弹窗
    const handleEditCategory = (category: MediaCategory) => {
        form.setFieldsValue({
            name: category.name,
            description: category.description,
            sortOrder: category.sortOrder
        });
        setModalType('edit');
        setCurrentCategory(category);
        setModalVisible(true);
    };

    // 处理删除分类
    const handleDeleteCategory = async (id: string) => {
        try {
            const success = await deleteCategory(id);
            if (success) {
                message.success('删除成功');
                loadCategories();
            } else {
                message.error('删除失败');
            }
        } catch (error) {
            console.error('删除分类失败', error);
            message.error('删除分类失败，请确保该分类下没有媒体项或子分类');
        }
    };

    // 处理状态切换
    const handleToggleStatus = async (category: MediaCategory, active: boolean) => {
        try {
            const result = active
                ? await activateCategory(category.id)
                : await deactivateCategory(category.id);

            if (result) {
                message.success(`分类已${active ? '激活' : '停用'}`);
                loadCategories();
            } else {
                message.error(`${active ? '激活' : '停用'}失败`);
            }
        } catch (error) {
            console.error('更新分类状态失败', error);
            message.error('更新分类状态失败');
        }
    };

    // 处理提交
    const handleSubmit = async () => {
        try {
            await form.validateFields();
            const values = form.getFieldsValue();

            if (modalType === 'create') {
                // 创建分类
                const result = await createCategory({
                    name: values.name,
                    description: values.description || '',
                    parentId: parentId,
                    sortOrder: values.sortOrder || 0
                });

                if (result) {
                    message.success('创建成功');
                    setModalVisible(false);
                    loadCategories();
                    // 如果是子分类，展开父节点
                    if (parentId) {
                        setExpandedKeys([...expandedKeys, parentId]);
                    }
                } else {
                    message.error('创建失败');
                }
            } else if (modalType === 'edit' && currentCategory) {
                // 更新分类
                const result = await updateCategory(currentCategory.id, {
                    name: values.name,
                    description: values.description,
                    sortOrder: values.sortOrder
                });

                if (result) {
                    message.success('更新成功');
                    setModalVisible(false);
                    loadCategories();
                } else {
                    message.error('更新失败');
                }
            }
        } catch (error) {
            console.error('操作失败', error);
            message.error('操作失败');
        }
    };

    return (
        <div className="media-category-list">
            <Card
                title="媒体分类管理"
                extra={
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={handleCreateRootCategory}
                    >
                        添加根分类
                    </Button>
                }
            >
                {/* 分类树 */}
                <Tree
                    showIcon
                    showLine
                    treeData={treeData}
                    expandedKeys={expandedKeys}
                    onExpand={setExpandedKeys}
                    onSelect={handleSelectCategory}
                    loading={loading}
                />

                {/* 空状态提示 */}
                {categories.length === 0 && !loading && (
                    <div style={{ textAlign: 'center', padding: '20px 0' }}>
                        <ExclamationCircleOutlined style={{ fontSize: 24, marginBottom: 16 }} />
                        <p>暂无分类，请点击"添加根分类"创建</p>
                    </div>
                )}
            </Card>

            {/* 创建/编辑分类弹窗 */}
            <Modal
                title={modalType === 'create'
                    ? (parentId ? '添加子分类' : '添加根分类')
                    : '编辑分类'
                }
                open={modalVisible}
                onCancel={() => setModalVisible(false)}
                onOk={handleSubmit}
                okText="保存"
                cancelText="取消"
            >
                <Form form={form} layout="vertical">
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
                        <Input.TextArea placeholder="请输入分类描述" rows={4} />
                    </Form.Item>

                    <Form.Item
                        name="sortOrder"
                        label="排序序号"
                        rules={[{ type: 'number', min: 0, message: '序号必须大于等于0' }]}
                    >
                        <Input type="number" placeholder="请输入排序序号，数字越小越靠前" />
                    </Form.Item>

                    {parentId && modalType === 'create' && (
                        <div style={{ marginBottom: 16 }}>
                            <div>父分类: {categories.find(c => c.id === parentId)?.name}</div>
                        </div>
                    )}
                </Form>
            </Modal>
        </div>
    );
};

export default MediaCategoryList; 