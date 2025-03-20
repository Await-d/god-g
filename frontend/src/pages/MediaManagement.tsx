import React, { useState } from 'react';
import {
    Typography,
    Button,
    Card,
    Row,
    Col,
    Upload,
    Modal,
    Form,
    Input,
    Select,
    Tabs,
    Tag,
    Space,
    Pagination
} from 'antd';
import {
    PlusOutlined,
    UploadOutlined,
    EditOutlined,
    DeleteOutlined,
    TagsOutlined,
    LinkOutlined,
    CloudOutlined
} from '@ant-design/icons';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;
const { Meta } = Card;

interface MediaItem {
    id: string;
    name: string;
    type: string;
    size: string;
    tags: string[];
    url: string;
    thumbnail: string;
    source: string;
}

const MediaManagement: React.FC = () => {
    const [visible, setVisible] = useState(false);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('library');

    // 模拟数据
    const mediaItems: MediaItem[] = [
        {
            id: '1',
            name: '风景照片1',
            type: 'image/jpeg',
            size: '1.2 MB',
            tags: ['自然', '风景', '山'],
            url: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            thumbnail: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            source: 'Local'
        },
        {
            id: '2',
            name: '风景照片2',
            type: 'image/jpeg',
            size: '1.5 MB',
            tags: ['自然', '风景', '海'],
            url: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            thumbnail: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            source: 'S3'
        },
        {
            id: '3',
            name: '产品视频',
            type: 'video/mp4',
            size: '15.2 MB',
            tags: ['产品', '演示'],
            url: 'https://example.com/video1.mp4',
            thumbnail: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            source: 'GitHub'
        },
        {
            id: '4',
            name: '背景音乐',
            type: 'audio/mp3',
            size: '5.4 MB',
            tags: ['音乐', '背景'],
            url: 'https://example.com/audio1.mp3',
            thumbnail: 'https://zos.alipayobjects.com/rmsportal/jkjgkEfvpUPVyRjUImniVslZfWPnJuuZ.png',
            source: 'Local'
        },
    ];

    const handleAdd = () => {
        setVisible(true);
    };

    const handleCancel = () => {
        setVisible(false);
        form.resetFields();
    };

    const handleSubmit = () => {
        form.validateFields()
            .then(values => {
                console.log('提交的表单数据: ', values);
                setVisible(false);
                form.resetFields();
            })
            .catch(info => {
                console.log('验证失败: ', info);
            });
    };

    return (
        <div>
            <Title level={2}>媒体管理</Title>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="媒体库" key="library">
                    <div style={{ marginBottom: 16 }}>
                        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd} style={{ marginRight: 8 }}>
                            添加媒体
                        </Button>
                        <Button icon={<UploadOutlined />}>批量上传</Button>
                    </div>

                    <Row gutter={[16, 16]}>
                        {mediaItems.map(item => (
                            <Col span={6} key={item.id}>
                                <Card
                                    hoverable
                                    cover={<img alt={item.name} src={item.thumbnail} style={{ height: 150, objectFit: 'cover' }} />}
                                    actions={[
                                        <EditOutlined key="edit" title="编辑" />,
                                        <DeleteOutlined key="delete" title="删除" />,
                                        <TagsOutlined key="tags" title="管理标签" />,
                                        <LinkOutlined key="link" title="获取链接" />
                                    ]}
                                >
                                    <Meta
                                        title={item.name}
                                        description={
                                            <div>
                                                <div>{item.type} · {item.size}</div>
                                                <div style={{ marginTop: 8 }}>
                                                    <Space size={[0, 4]} wrap>
                                                        {item.tags.map(tag => (
                                                            <Tag key={tag}>{tag}</Tag>
                                                        ))}
                                                    </Space>
                                                </div>
                                                <div style={{ marginTop: 8 }}>
                                                    <Tag icon={<CloudOutlined />} color="blue">{item.source}</Tag>
                                                </div>
                                            </div>
                                        }
                                    />
                                </Card>
                            </Col>
                        ))}
                    </Row>

                    <div style={{ marginTop: 16, textAlign: 'right' }}>
                        <Pagination defaultCurrent={1} total={50} />
                    </div>
                </TabPane>
                <TabPane tab="数据源" key="sources">
                    <p>数据源管理</p>
                </TabPane>
                <TabPane tab="标签管理" key="tags">
                    <p>标签管理</p>
                </TabPane>
            </Tabs>

            <Modal
                title="添加媒体"
                open={visible}
                onOk={handleSubmit}
                onCancel={handleCancel}
                width={600}
            >
                <Form
                    form={form}
                    layout="vertical"
                >
                    <Form.Item
                        name="name"
                        label="媒体名称"
                        rules={[{ required: true, message: '请输入媒体名称!' }]}
                    >
                        <Input placeholder="例如：产品宣传图" />
                    </Form.Item>

                    <Form.Item
                        name="file"
                        label="上传文件"
                        rules={[{ required: true, message: '请上传文件!' }]}
                    >
                        <Upload>
                            <Button icon={<UploadOutlined />}>选择文件</Button>
                        </Upload>
                    </Form.Item>

                    <Form.Item
                        name="mediaType"
                        label="媒体类型"
                        rules={[{ required: true, message: '请选择媒体类型!' }]}
                    >
                        <Select placeholder="请选择媒体类型">
                            <Option value="Image">图片</Option>
                            <Option value="Video">视频</Option>
                            <Option value="Audio">音频</Option>
                            <Option value="Text">文本</Option>
                            <Option value="Document">文档</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="source"
                        label="存储位置"
                        rules={[{ required: true, message: '请选择存储位置!' }]}
                    >
                        <Select placeholder="请选择存储位置">
                            <Option value="Local">本地存储</Option>
                            <Option value="S3">Amazon S3</Option>
                            <Option value="GitHub">GitHub</Option>
                            <Option value="AzureBlob">Azure Blob</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="tags"
                        label="标签"
                    >
                        <Select mode="tags" placeholder="添加标签，回车确认">
                            <Option value="风景">风景</Option>
                            <Option value="产品">产品</Option>
                            <Option value="背景">背景</Option>
                            <Option value="音乐">音乐</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述"
                    >
                        <Input.TextArea rows={2} placeholder="为媒体添加描述信息" />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default MediaManagement; 