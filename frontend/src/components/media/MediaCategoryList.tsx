import React, { useState, useEffect, useCallback } from 'react';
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
    Tag,
    TreeProps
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
import { DataNode, EventDataNode } from 'antd/lib/tree';
import './MediaCategoryList.css'; // 确保有相应的CSS文件

// 扩展 DataNode 类型以包含原始分类数据
interface CategoryDataNode extends DataNode {
    categoryData: MediaCategory;
}

/**
 * 媒体分类管理组件
 */
const MediaCategoryList: React.FC = () => {
    // 状态
    const [categories, setCategories] = useState<MediaCategory[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [treeData, setTreeData] = useState<CategoryDataNode[]>([]); // 使用扩展类型
    const [expandedKeys, setExpandedKeys] = useState<React.Key[]>([]);
    const [selectedKey, setSelectedKey] = useState<string | null>(null);
    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [modalType, setModalType] = useState<'create' | 'edit'>('create');
    const [parentId, setParentId] = useState<string | null>(null);
    const [currentCategory, setCurrentCategory] = useState<MediaCategory | null>(null);
    const [form] = Form.useForm();

    // 加载分类树
    const loadCategories = useCallback(async () => {
        setLoading(true);
        try {
            const result = await getCategoryTree();
            if (result) {
                setCategories(result);

                // 转换为Tree组件需要的数据结构
                const treeData = convertToTreeData(result);
                setTreeData(treeData);

                // 提取所有节点ID以便默认全部展开
                const getAllKeys = (data: CategoryDataNode[]): string[] => {
                    let keys: string[] = [];
                    data.forEach(node => {
                        keys.push(node.key as string);
                        if (node.children) {
                            keys = [...keys, ...getAllKeys(node.children as CategoryDataNode[])];
                        }
                    });
                    return keys;
                };

                // 设置所有节点为展开状态
                const allKeys = getAllKeys(treeData);
                setExpandedKeys(allKeys);
            }
        } catch (error) {
            message.error('加载分类失败');
        } finally {
            setLoading(false);
        }
    }, []); // 添加 useCallback

    // 初次加载
    useEffect(() => {
        loadCategories();
    }, [loadCategories]); // 依赖 loadCategories

    // 将分类数据转换为树形结构
    const convertToTreeData = (categories: MediaCategory[]): CategoryDataNode[] => {
        const convertNode = (node: MediaCategory): CategoryDataNode => {

            const nodeData: CategoryDataNode = {
                key: node.id,
                title: (
                    <div className="category-tree-node">
                        <div className="node-name-section">
                            <span>{node.name}</span>
                            {(node.fileCount !== undefined || node.mediaItemCount !== undefined) && (
                                <Tag color="blue" style={{ marginLeft: 8, flexShrink: 0 }}>
                                    {node.fileCount !== undefined ? node.fileCount : node.mediaItemCount}
                                </Tag>
                            )}
                            {!node.isActive && (
                                <Tag color="red" style={{ marginLeft: 8, flexShrink: 0 }}>已停用</Tag>
                            )}
                        </div>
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
                icon: ({ expanded }) => expanded ? <FolderOpenOutlined /> : <FolderOutlined />,
                categoryData: node, // 存储原始数据
            };

            // 处理子节点
            if (node.children && node.children.length > 0) {
                nodeData.children = node.children.map(child => convertNode(child));
            }

            return nodeData;
        };

        // 转换根节点
        return categories.map(category => convertNode(category));
    };

    // 处理选择分类
    const handleSelectCategory = (selectedKeys: React.Key[], info: { node: EventDataNode<CategoryDataNode> }) => {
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
                        setExpandedKeys(prevKeys => [...prevKeys, parentId]);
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
            message.error('操作失败');
        }
    };

    // 每次选择和展开节点时打印信息
    const handleExpand = (expandedKeysValue: React.Key[]) => {
        setExpandedKeys(expandedKeysValue);
    };

    // 处理拖拽放置
    const onDrop: TreeProps['onDrop'] = async (info) => {
        const dragNode = info.dragNode as EventDataNode<CategoryDataNode>; // 强制类型转换
        const dropNode = info.node as EventDataNode<CategoryDataNode>;     // 强制类型转换
        const dropKey = dropNode.key as string;
        const dragKey = dragNode.key as string;
        const dropPos = info.node.pos.split('-');
        const dropPosition = info.dropPosition - Number(dropPos[dropPos.length - 1]); // 计算精确放置位置
        // 暂时只处理移动到不同父节点的情况 (放置到内部)
        if (dropPosition === 0) {
            // 移动到目标节点内部，即修改父节点
            const newParentId = dropKey;
            if (dragNode.categoryData.parentId === newParentId) {
                message.info('未改变父分类');
                return;
            }

            try {
                setLoading(true);
                const result = await moveCategory(dragKey, { parentId: newParentId });
                if (result) {
                    message.success('分类移动成功');
                    loadCategories(); // 重新加载数据以更新树
                } else {
                    message.error('分类移动失败');
                }
            } catch (error) {
                message.error('移动分类失败');
            } finally {
                setLoading(false);
            }
        } else {
            // 拖拽到节点前后 (排序) - 暂不支持
            message.warning('暂不支持同级排序，仅支持移动到不同分类下。');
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
                loading={loading} // 添加加载状态
            >
                {/* 分类树 */}
                <Tree
                    showIcon
                    showLine={{ showLeafIcon: false }}
                    treeData={treeData}
                    expandedKeys={expandedKeys}
                    onExpand={handleExpand}
                    onSelect={handleSelectCategory as any}
                    defaultExpandAll={false} // 初始不展开，由useEffect控制
                    selectable={true}
                    blockNode
                    autoExpandParent={true}
                    className="category-tree"
                    fieldNames={{ key: 'key', title: 'title', children: 'children' }}
                    draggable // 启用拖拽
                    onDrop={onDrop} // 处理拖拽放置事件
                />

                {/* 空状态提示 */}
                {!loading && categories.length === 0 && (
                    <div style={{ textAlign: 'center', padding: '20px 0' }}>
                        <ExclamationCircleOutlined style={{ fontSize: 24, marginBottom: 16 }} />
                        <p>暂无分类，请点击"添加根分类"创建</p>
                    </div>
                )}

                {/* 调试信息 */}
                {process.env.NODE_ENV === 'development' && (
                    <div style={{ marginTop: 20, padding: 16, background: '#f5f5f5', borderRadius: 4 }}>
                        <h4>API数据结构验证</h4>
                        <div>
                            <p>根分类数量: {categories.length}</p>
                            <ul>
                                {categories.map(category => (
                                    <li key={category.id}>
                                        {category.name}
                                        {category.children && category.children.length > 0 && (
                                            <span> - 子分类数量: {category.children.length}</span>
                                        )}
                                        {(category.fileCount !== undefined || category.mediaItemCount !== undefined) && (
                                            <Tag color="geekblue" style={{ marginLeft: 5 }}>
                                                媒体项: {category.fileCount !== undefined ? category.fileCount : category.mediaItemCount}
                                            </Tag>
                                        )}
                                    </li>
                                ))}
                            </ul>
                        </div>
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
                        rules={[{ type: 'number', min: 0, message: '序号必须大于等于0' }]} // 确保是数字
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