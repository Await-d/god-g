import React, { useState, useEffect } from 'react';
import {
    Modal,
    Form,
    Input,
    Upload,
    Button,
    message,
    TreeSelect,
    Switch,
    Tooltip,
    Space,
    Progress,
    Alert,
    Radio,
    Row,
    Col,
    Card
} from 'antd';
import {
    UploadOutlined,
    InboxOutlined,
    FileOutlined,
    DeleteOutlined,
    EditOutlined,
    DatabaseOutlined,
    EyeOutlined,
    UnorderedListOutlined,
    AppstoreOutlined,
    FileImageOutlined,
    FilePdfOutlined,
    FileTextOutlined,
    WarningOutlined
} from '@ant-design/icons';
import { RcFile, UploadFile } from 'antd/lib/upload';
import {
    uploadMediaFile,
    MediaFileUploadParams,
    uploadMultipleMediaFiles,
    MediaFileBatchUploadParams,
    getCategoryTree,
    MediaCategory,
    smartUploadFile,
    getStorageUsage,
    StorageUsageInfo,
    MediaFile
} from '@/services/mediaService';
import { DataNode } from 'antd/lib/tree';
import { formatFileSize } from '@/utils/formatter';

interface UploadMediaModalProps {
    visible: boolean;
    onCancel: () => void;
    onSuccess: () => void;
}

/**
 * 将 MediaCategory 转换为 TreeSelect 需要的数据结构
 */
const convertCategoryToTreeSelectData = (categories: MediaCategory[]): DataNode[] => {
    const convertNode = (node: MediaCategory): DataNode => {
        const option: DataNode = {
            title: node.name,
            key: node.id,
            // @ts-ignore - DataNode类型可能缺少value属性，但TreeSelect需要它
            value: node.id
        };
        if (node.children && node.children.length > 0) {
            option.children = node.children.map(child => convertNode(child));
        }
        return option;
    };
    return categories.map(category => convertNode(category));
};

interface FileUploadProgress {
    [key: string]: number; // 文件名: 进度值(0-100)
}

/**
 * 上传媒体文件弹窗组件
 */
const UploadMediaModal: React.FC<UploadMediaModalProps> = ({
    visible,
    onCancel,
    onSuccess
}) => {
    const [form] = Form.useForm();
    const [uploading, setUploading] = useState<boolean>(false);
    const [fileList, setFileList] = useState<UploadFile[]>([]);
    const [categoryTreeData, setCategoryTreeData] = useState<DataNode[]>([]);
    const [loadingCategories, setLoadingCategories] = useState<boolean>(false);
    const [isMultipleMode, setIsMultipleMode] = useState<boolean>(true); // 默认开启多文件上传模式
    const [uploadProgress, setUploadProgress] = useState<FileUploadProgress>({});
    const [storageUsage, setStorageUsage] = useState<StorageUsageInfo | null>(null);
    const [loadingStorage, setLoadingStorage] = useState<boolean>(false);
    const [previewVisible, setPreviewVisible] = useState(false);
    const [previewImage, setPreviewImage] = useState('');
    const [previewTitle, setPreviewTitle] = useState('');
    const [viewMode, setViewMode] = useState<'list' | 'card'>('list'); // 新增视图模式状态

    // 加载分类树和存储使用情况数据
    useEffect(() => {
        const loadData = async () => {
            if (visible) { // 仅在模态框可见时加载
                setLoadingCategories(true);
                setLoadingStorage(true);
                try {
                    const [categoryResult, storageResult] = await Promise.all([
                        getCategoryTree(),
                        getStorageUsage()
                    ]);

                    if (categoryResult) {
                        const treeData = convertCategoryToTreeSelectData(categoryResult);
                        setCategoryTreeData(treeData);
                    } else {
                        message.error('加载分类列表失败');
                    }

                    if (storageResult) {
                        setStorageUsage(storageResult);
                    } else {
                        message.error('加载存储空间信息失败');
                    }
                } catch (error) {
                    console.error('加载数据失败', error);
                    message.error('加载分类或存储空间信息失败');
                } finally {
                    setLoadingCategories(false);
                    setLoadingStorage(false);
                }
            }
        };

        loadData();
    }, [visible]); // 当模态框可见性变化时触发

    // 处理提交
    const handleSubmit = async () => {
        try {
            // 先通过JavaScript检查文件列表
            if (fileList.length === 0) {
                message.error('请选择要上传的文件');
                return;
            }

            const values = await form.validateFields();
            const selectedCategoryId = values.categoryId; // 获取选中的分类ID

            // --- 检查存储空间 --- 
            if (!storageUsage) {
                message.error('无法获取存储空间信息，请稍后重试');
                return;
            }

            const totalUploadSize = fileList.reduce((sum, file) => sum + (file.originFileObj?.size || 0), 0);
            const totalUploadSizeMB = Math.ceil(totalUploadSize / (1024 * 1024));
            const availableSpaceMB = storageUsage.totalMB - storageUsage.usedMB;

            if (totalUploadSizeMB > availableSpaceMB) {
                Modal.warning({
                    title: '存储空间不足',
                    content: (
                        <div>
                            <p>您选择的文件总大小约为 {formatFileSize(totalUploadSize)} ({totalUploadSizeMB} MB)，</p>
                            <p>当前剩余存储空间为 {availableSpaceMB} MB，</p>
                            <p>空间不足，无法完成上传。</p>
                            <p>请删除部分文件或联系管理员增加配额。</p>
                        </div>
                    ),
                });
                return; // 停止上传
            }
            // --- 存储空间检查结束 ---

            setUploading(true);
            setUploadProgress({});

            if (isMultipleMode) {
                // 多文件上传模式
                const files = fileList.map(file => file.originFileObj as File);

                // 初始化所有文件的上传进度为0
                const initialProgress: FileUploadProgress = {};
                files.forEach(file => {
                    initialProgress[file.name] = 0;
                });
                setUploadProgress(initialProgress);

                try {
                    // 识别和分离大文件
                    const MAX_FILE_SIZE = 500 * 1024 * 1024; // 500MB
                    const normalFiles: File[] = [];
                    const largeFiles: File[] = [];

                    files.forEach(file => {
                        if (file.size > MAX_FILE_SIZE) {
                            largeFiles.push(file);
                            // 大文件初始进度为0，之后会单独处理
                        } else {
                            normalFiles.push(file);
                        }
                    });

                    // 更新常规文件的进度到5%表示开始上传
                    const updatedProgress: FileUploadProgress = { ...initialProgress };
                    normalFiles.forEach(file => {
                        updatedProgress[file.name] = 5;
                    });
                    setUploadProgress(updatedProgress);

                    // 批量上传常规文件
                    let results: MediaFile[] = [];
                    if (normalFiles.length > 0) {
                        const normalFilesResult = await uploadMultipleMediaFiles({
                            files: normalFiles,
                            categoryId: selectedCategoryId
                        });

                        if (normalFilesResult) {
                            results = normalFilesResult;
                            // 更新常规文件进度为100%
                            const progressAfterNormal: FileUploadProgress = { ...updatedProgress };
                            normalFiles.forEach(file => {
                                progressAfterNormal[file.name] = 100;
                            });
                            setUploadProgress(progressAfterNormal);
                        }
                    }

                    // 处理大文件
                    if (largeFiles.length > 0) {
                        // 顺序处理每个大文件，使用分片上传
                        for (const largeFile of largeFiles) {
                            const fileName = largeFile.name;
                            try {
                                // 为每个大文件创建一个进度回调
                                const onProgress = (progress: number) => {
                                    setUploadProgress(prev => ({
                                        ...prev,
                                        [fileName]: progress
                                    }));
                                };

                                const result = await smartUploadFile(
                                    largeFile,
                                    fileName,
                                    undefined, // 描述暂不提供
                                    selectedCategoryId,
                                    onProgress
                                );

                                if (result) {
                                    results.push(result);
                                    // smartUploadFile 已经会更新进度到100%
                                }
                            } catch (error: any) {
                                console.error(`大文件 ${fileName} 上传失败:`, error);
                                // 设置失败状态
                                setUploadProgress(prev => ({
                                    ...prev,
                                    [fileName]: -1 // 使用-1表示上传失败
                                }));
                            }
                        }
                    }

                    // 处理上传结果
                    if (results.length > 0) {
                        if (results.length === files.length) {
                            message.success(`成功上传${results.length}个文件`);
                            form.resetFields();
                            setFileList([]);
                            onSuccess();
                        } else {
                            message.warning(`部分文件上传成功 (${results.length}/${files.length})，请检查失败的文件`);
                        }
                    } else {
                        message.error('上传失败，请重试');
                    }
                } catch (error: any) {
                    console.error('批量上传文件失败:', error);
                    message.error('批量上传文件失败: ' + (error.message || '未知错误'));

                    // 设置所有未完成的文件为失败状态
                    setUploadProgress(prev => {
                        const failedProgress = { ...prev };
                        Object.keys(failedProgress).forEach(fileName => {
                            if (failedProgress[fileName] < 100) {
                                failedProgress[fileName] = -1; // 标记为失败
                            }
                        });
                        return failedProgress;
                    });
                }
            } else {
                // 单文件上传模式
                const file = fileList[0].originFileObj as RcFile;
                const fileName = values.fileName || file.name;
                const description = values.description || '';

                // 创建一个跟踪上传进度的函数
                const onProgress = (progress: number) => {
                    setUploadProgress({ [fileName]: progress });
                };

                try {
                    // 使用智能上传函数，自动判断是否需要分片上传
                    const uploadResult = await smartUploadFile(
                        file,
                        fileName,
                        description,
                        selectedCategoryId,
                        onProgress
                    );

                    if (uploadResult && uploadResult.id) {
                        message.success('上传成功');
                        form.resetFields();
                        setFileList([]);
                        onSuccess();
                    } else {
                        // 如果uploadResult为null，可能是上传过程中出错
                        message.error('上传失败');
                    }
                } catch (error: any) {
                    console.error(`文件 ${fileName} 上传失败:`, error);
                    // 检查是否是存储空间不足的错误
                    if (error?.message && error.message.includes('存储空间不足')) {
                        message.error(`文件 ${fileName} 上传失败：存储空间不足`);
                    } else {
                        message.error(`文件 ${fileName} 上传失败`);
                    }
                    // 设置失败状态
                    setUploadProgress({ [fileName]: -1 });
                }
            }
        } catch (error) {
            // 表单验证失败或其他上传错误
            if (error instanceof Error && error.message.includes('validateFields')) {
                // 如果是表单验证错误，通常不需要额外提示，字段会标红
            } else {
                console.error('上传处理失败', error);
                message.error('上传处理失败');
            }
        } finally {
            setUploading(false);
            // 上传完成后，重新获取存储空间信息
            getStorageUsage().then(setStorageUsage);
        }
    };

    // 处理取消
    const handleCancel = () => {
        form.resetFields();
        setFileList([]);
        setUploadProgress({});
        onCancel();
    };

    // 处理文件列表变化
    const handleFileChange = (info: any) => {
        // 使用解构赋值获取fileList，避免直接传递fileList作为属性名
        const { fileList: newUploadFiles } = info;
        let updatedFileList = [...newUploadFiles];

        // 如果是单文件模式，只保留最后一个文件
        if (!isMultipleMode) {
            updatedFileList = updatedFileList.slice(-1);
        }

        // 对于单文件模式，更新文件名
        if (!isMultipleMode && updatedFileList.length > 0 && !form.getFieldValue('fileName')) {
            form.setFieldsValue({ fileName: updatedFileList[0].name });
        }

        setFileList(updatedFileList as UploadFile[]);
    };

    // 文件类型校验
    const beforeUpload = (file: RcFile) => {
        // 文件大小提示
        const size = file.size / 1024 / 1024;
        const maxNormalSize = 500; // 500MB

        if (size > maxNormalSize) {
            message.info(`文件 ${file.name} 大小为 ${size.toFixed(2)}MB，将使用分片上传`);
        }

        return false; // 阻止自动上传
    };

    // 处理文件列表值转换
    const normFile = (e: any) => {
        console.log('Upload normFile:', e);
        if (Array.isArray(e)) {
            return e;
        }
        // 确保fileList存在且不为空
        return e?.fileList?.length ? e.fileList : undefined;
    };

    // 切换上传模式
    const handleModeChange = (checked: boolean) => {
        setIsMultipleMode(checked);
        // 如果从多文件切换到单文件，且当前有多个文件，只保留第一个
        if (!checked && fileList.length > 1) {
            setFileList([fileList[0]]);
        }
    };

    // 处理预览
    const handlePreview = async (file: UploadFile) => {
        if (!file.originFileObj) return;

        const { type, name } = file.originFileObj;
        let previewUrl = ''; // 用于存储临时URL，以便后续释放

        try {
            if (type?.startsWith('image/')) {
                // Ant Design Upload 组件会自动为图片生成预览URL，优先使用它
                if (file.url || file.thumbUrl) {
                    setPreviewImage(file.url || file.thumbUrl || '');
                    setPreviewVisible(true);
                    setPreviewTitle(file.name || file.url?.substring(file.url.lastIndexOf('/') + 1) || '图片预览');
                    return; // 使用现有URL，不需要创建或释放
                }
                // 如果没有现成URL，再创建临时URL
                previewUrl = URL.createObjectURL(file.originFileObj);
                setPreviewImage(previewUrl);
                setPreviewVisible(true);
                setPreviewTitle(name);
                // 注意：这个临时URL需要在预览模态框关闭时释放

            } else if (type === 'application/pdf') {
                previewUrl = URL.createObjectURL(file.originFileObj);
                window.open(previewUrl, '_blank');
                // PDF在新标签页打开，不需要设置状态
                // 打开后立即释放URL是个好习惯，但要确保浏览器有时间加载
                // 注意：如果浏览器阻止弹出窗口，用户可能看不到PDF
                setTimeout(() => {
                    if (previewUrl) URL.revokeObjectURL(previewUrl);
                }, 100);
                previewUrl = ''; // 清除引用，防止下面重复释放

            } else {
                message.info('该文件类型不支持预览');
            }
        } catch (error) {
            console.error("预览文件失败", error);
            message.error("无法预览此文件");
            if (previewUrl) {
                URL.revokeObjectURL(previewUrl); // 确保出错时也释放
            }
        }
    };

    const handlePreviewCancel = () => {
        setPreviewVisible(false);
        // 如果previewImage是临时的Object URL，在这里释放
        if (previewImage && previewImage.startsWith('blob:')) {
            URL.revokeObjectURL(previewImage);
            setPreviewImage(''); // 清空，避免重复释放
        }
    };

    // 自定义文件列表渲染
    const itemRender = (originNode: React.ReactElement, file: UploadFile, currentFileList: object[], actions: { download: Function; preview: Function; remove: Function }): React.ReactNode => {
        const canPreview = file.type?.startsWith('image/') || file.type === 'application/pdf';
        return (
            <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', width: '100%' }}>
                {/* 使用 Flexbox 来让原始节点占据大部分空间 */}
                <div style={{ flexGrow: 1, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap', paddingRight: '8px' }}>
                    {originNode}
                </div>
                <Space size="small">
                    {canPreview && (
                        <Tooltip title="预览">
                            <Button
                                type="text"
                                icon={<EyeOutlined />}
                                onClick={() => handlePreview(file)}
                                size="small"
                                style={{ padding: '0 4px' }} // 减小按钮内边距
                            />
                        </Tooltip>
                    )}
                    {/* 保留 Ant Design 默认的删除按钮，它会自动处理移除逻辑 */}
                    {/* 如果需要完全自定义，可以调用 actions.remove() */}
                </Space>
            </div>
        );
    };

    // 渲染存储空间信息
    const renderStorageInfo = () => {
        if (loadingStorage) {
            return <Alert message="正在加载存储空间信息..." type="info" showIcon />;
        }
        if (!storageUsage) {
            return <Alert message="无法加载存储空间信息" type="error" showIcon />;
        }

        const { usedMB, totalMB } = storageUsage;
        const percentage = totalMB > 0 ? (usedMB / totalMB) * 100 : 0;
        const usedGB = (usedMB / 1024).toFixed(2);
        const totalGB = (totalMB / 1024).toFixed(2);
        const isLowSpace = percentage > 90;

        return (
            <div style={{ marginBottom: 16 }}>
                <div style={{
                    borderRadius: '8px',
                    overflow: 'hidden',
                    border: `1px solid ${isLowSpace ? '#faad14' : '#e6f7ff'}`,
                }}>
                    <div style={{
                        padding: '12px 16px',
                        background: isLowSpace ? '#fffbe6' : '#e6f7ff',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'space-between',
                        borderBottom: `1px solid ${isLowSpace ? '#faad14' : '#91caff'}`
                    }}>
                        <div style={{ display: 'flex', alignItems: 'center' }}>
                            <DatabaseOutlined style={{
                                fontSize: '18px',
                                color: isLowSpace ? '#faad14' : '#1890ff',
                                marginRight: '8px'
                            }} />
                            <span style={{ fontWeight: 500 }}>存储空间</span>
                        </div>
                        <div>
                            <span style={{
                                fontWeight: 600,
                                color: isLowSpace ? '#fa8c16' : '#1890ff'
                            }}>
                                {usedGB} GB
                            </span>
                            <span style={{ margin: '0 4px' }}>/</span>
                            <span>{totalGB} GB</span>
                        </div>
                    </div>
                    <div style={{ padding: '8px 2px' }}>
                        <Progress
                            percent={percentage}
                            size="small"
                            strokeColor={
                                percentage > 90 ? '#ff4d4f' :
                                    percentage > 70 ? '#faad14' :
                                        '#1890ff'
                            }
                            trailColor="#f0f0f0"
                            showInfo={false}
                            style={{ margin: '0 16px' }}
                        />
                    </div>
                    {isLowSpace && (
                        <div style={{
                            padding: '8px 16px',
                            fontSize: '12px',
                            color: '#fa8c16',
                            background: '#fffbe6',
                            borderTop: '1px dashed #faad14'
                        }}>
                            <WarningOutlined style={{ marginRight: '4px' }} />
                            存储空间即将用尽，请考虑清理不必要的文件或联系管理员升级空间。
                        </div>
                    )}
                </div>
            </div>
        );
    };

    // 渲染上传进度
    const renderUploadProgress = () => {
        if (Object.keys(uploadProgress).length === 0) return null;

        return (
            <div style={{ marginTop: 16 }}>
                <h4>上传进度</h4>
                {Object.entries(uploadProgress).map(([fileName, progress]) => (
                    <div key={fileName} style={{ marginBottom: 8 }}>
                        <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 4 }}>
                            <span style={{
                                maxWidth: '70%',
                                overflow: 'hidden',
                                textOverflow: 'ellipsis',
                                whiteSpace: 'nowrap'
                            }}>
                                {fileName}
                            </span>
                            <span>{progress < 0 ? '失败' : progress === 100 ? '完成' : `${progress.toFixed(0)}%`}</span>
                        </div>
                        <Progress
                            percent={progress < 0 ? 0 : progress}
                            status={progress < 0 ? 'exception' : progress === 100 ? 'success' : 'active'}
                            size="small"
                        />
                    </div>
                ))}
            </div>
        );
    };

    // 获取文件预览URL
    const getFilePreviewUrl = (file: UploadFile): string => {
        if (!file.originFileObj) return '';

        if (file.url) return file.url;
        if (file.thumbUrl) return file.thumbUrl;

        // 对于图片类型，创建一个对象URL
        if (file.type?.startsWith('image/')) {
            return URL.createObjectURL(file.originFileObj);
        }

        return '';
    };

    // 释放所有创建的对象URL，避免内存泄漏
    useEffect(() => {
        return () => {
            // 组件卸载时清理所有临时URL
            fileList.forEach(file => {
                if (file.preview && file.preview.startsWith('blob:')) {
                    URL.revokeObjectURL(file.preview);
                }
            });
        };
    }, [fileList]);

    // 为所有文件生成预览URL，不仅仅是在viewMode为card时
    useEffect(() => {
        const newFileList = fileList.map(file => {
            if (file.originFileObj && !file.preview) {
                if (file.type?.startsWith('image/')) {
                    return {
                        ...file,
                        preview: URL.createObjectURL(file.originFileObj)
                    };
                }
            }
            return file;
        });

        if (JSON.stringify(newFileList) !== JSON.stringify(fileList)) {
            setFileList(newFileList);
        }
    }, [fileList]);

    // 获取文件图标
    const getFileIcon = (file: UploadFile) => {
        const fileType = file.type || '';

        if (fileType.startsWith('image/')) {
            return <FileImageOutlined style={{ fontSize: 24, color: '#1890ff' }} />;
        } else if (fileType === 'application/pdf') {
            return <FilePdfOutlined style={{ fontSize: 24, color: '#f5222d' }} />;
        } else {
            return <FileTextOutlined style={{ fontSize: 24, color: '#faad14' }} />;
        }
    };

    // 渲染卡片视图
    const renderCardView = () => {
        // 创建一个新变量，避免fileList名称被错误地解析为DOM属性
        const uploadFiles = [...fileList];
        return (
            <div className="upload-card-view" style={{ padding: '8px 0' }}>
                <Row gutter={[24, 24]}>
                    {/* 上传按钮 - 移到最前面 */}
                    <Col xs={24} sm={12} md={8} lg={8} xl={6} style={{ marginBottom: 8 }}>
                        <div
                            style={{
                                border: '1px dashed #d9d9d9',
                                borderRadius: '12px',
                                background: 'rgba(0, 0, 0, 0.02)',
                                height: '100%',
                                minHeight: 200,
                                cursor: isMultipleMode ? 'pointer' : uploading ? 'not-allowed' : 'pointer',
                                display: 'flex',
                                flexDirection: 'column',
                                justifyContent: 'center',
                                alignItems: 'center',
                                transition: 'all 0.3s ease',
                                opacity: uploading ? 0.6 : 1,
                                boxShadow: 'none',
                                position: 'relative',
                                overflow: 'hidden'
                            }}
                            onClick={() => {
                                if (uploading) return;

                                // 创建一个隐藏的文件上传元素并触发点击
                                const input = document.createElement('input');
                                input.type = 'file';
                                input.multiple = isMultipleMode;
                                input.style.display = 'none';

                                input.onchange = (e) => {
                                    const files = (e.target as HTMLInputElement).files;
                                    if (files && files.length) {
                                        const newFiles = Array.from(files).map(file => {
                                            return {
                                                uid: `rc-upload-${Date.now()}-${Math.random().toString(36).substring(2)}`,
                                                name: file.name,
                                                size: file.size,
                                                type: file.type,
                                                originFileObj: file,
                                            } as UploadFile;
                                        });

                                        // 修复：将新文件添加到现有列表中，而不是替换
                                        const combinedFiles = isMultipleMode
                                            ? [...fileList, ...newFiles]
                                            : newFiles; // 单文件模式下直接替换

                                        // 然后调用handleFileChange，使用新的命名传递
                                        handleFileChange({ fileList: combinedFiles });
                                    }
                                };

                                document.body.appendChild(input);
                                input.click();
                                document.body.removeChild(input);
                            }}
                            onMouseOver={(e) => {
                                e.currentTarget.style.borderColor = '#1890ff';
                                e.currentTarget.style.background = 'rgba(24, 144, 255, 0.04)';
                            }}
                            onMouseOut={(e) => {
                                e.currentTarget.style.borderColor = '#d9d9d9';
                                e.currentTarget.style.background = 'rgba(0, 0, 0, 0.02)';
                            }}
                        >
                            <div style={{
                                padding: '24px 16px',
                                textAlign: 'center',
                                display: 'flex',
                                flexDirection: 'column',
                                alignItems: 'center',
                                gap: '16px'
                            }}>
                                <div style={{
                                    width: '64px',
                                    height: '64px',
                                    borderRadius: '50%',
                                    background: 'rgba(24, 144, 255, 0.1)',
                                    display: 'flex',
                                    alignItems: 'center',
                                    justifyContent: 'center'
                                }}>
                                    <InboxOutlined style={{ fontSize: 28, color: '#1890ff' }} />
                                </div>
                                <div>
                                    <p style={{
                                        fontSize: '16px',
                                        fontWeight: 500,
                                        margin: '0 0 8px 0',
                                        color: 'rgba(0, 0, 0, 0.85)'
                                    }}>
                                        点击或拖拽{isMultipleMode ? '多个文件' : '文件'}
                                    </p>
                                    <p style={{
                                        fontSize: '14px',
                                        color: 'rgba(0, 0, 0, 0.45)',
                                        margin: 0
                                    }}>
                                        {isMultipleMode
                                            ? '支持多文件同时上传'
                                            : '一次仅能上传一个文件'}
                                    </p>
                                </div>
                            </div>
                        </div>
                    </Col>

                    {/* 文件卡片 */}
                    {uploadFiles.map((file, index) => (
                        <Col xs={24} sm={12} md={8} lg={8} xl={6} key={file.uid || index}>
                            <Card
                                hoverable
                                styles={{
                                    body: { padding: '12px' }
                                }}
                                style={{
                                    position: 'relative',
                                    overflow: 'hidden',
                                    borderRadius: '12px',
                                    boxShadow: '0 1px 2px rgba(0,0,0,0.06)',
                                    border: '1px solid #f0f0f0',
                                    height: '100%',
                                    transition: 'all 0.3s ease'
                                }}
                                cover={
                                    file.type?.startsWith('image/') ? (
                                        <div
                                            style={{
                                                height: 200,
                                                overflow: 'hidden',
                                                display: 'flex',
                                                alignItems: 'center',
                                                justifyContent: 'center',
                                                backgroundColor: '#fafafa',
                                                position: 'relative',
                                                borderTopLeftRadius: '12px',
                                                borderTopRightRadius: '12px'
                                            }}
                                        >
                                            {/* 修复图片src为空字符串的问题 */}
                                            {(file.preview || file.thumbUrl) ? (
                                                <img
                                                    alt={file.name}
                                                    src={file.preview || file.thumbUrl || undefined}
                                                    style={{
                                                        width: '100%',
                                                        height: '100%',
                                                        objectFit: 'contain',
                                                        padding: '12px',
                                                        transition: 'transform 0.3s ease'
                                                    }}
                                                    onClick={() => handlePreview(file)}
                                                    onMouseOver={(e) => {
                                                        e.currentTarget.style.transform = 'scale(1.05)';
                                                    }}
                                                    onMouseOut={(e) => {
                                                        e.currentTarget.style.transform = 'scale(1)';
                                                    }}
                                                />
                                            ) : (
                                                <div style={{ width: '100%', height: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                                                    <FileImageOutlined style={{ fontSize: 48, color: '#d9d9d9' }} />
                                                </div>
                                            )}
                                            {/* 添加漂亮的悬浮遮罩 */}
                                            <div
                                                className="image-mask"
                                                style={{
                                                    position: 'absolute',
                                                    top: 0,
                                                    left: 0,
                                                    right: 0,
                                                    bottom: 0,
                                                    background: 'rgba(0,0,0,0.45)',
                                                    opacity: 0,
                                                    transition: 'opacity 0.3s',
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    gap: '16px'
                                                }}
                                                onMouseOver={(e) => {
                                                    e.currentTarget.style.opacity = '1';
                                                }}
                                                onMouseOut={(e) => {
                                                    e.currentTarget.style.opacity = '0';
                                                }}
                                            >
                                                <Button
                                                    type="primary"
                                                    shape="circle"
                                                    icon={<EyeOutlined />}
                                                    onClick={() => handlePreview(file)}
                                                    style={{
                                                        width: '40px',
                                                        height: '40px',
                                                        display: 'flex',
                                                        alignItems: 'center',
                                                        justifyContent: 'center'
                                                    }}
                                                />
                                                <Button
                                                    danger
                                                    shape="circle"
                                                    icon={<DeleteOutlined />}
                                                    onClick={() => {
                                                        const newFileList = fileList.filter(item => item.uid !== file.uid);
                                                        setFileList(newFileList);
                                                    }}
                                                    style={{
                                                        width: '40px',
                                                        height: '40px',
                                                        display: 'flex',
                                                        alignItems: 'center',
                                                        justifyContent: 'center'
                                                    }}
                                                />
                                            </div>
                                        </div>
                                    ) : (
                                        <div
                                            style={{
                                                height: 200,
                                                display: 'flex',
                                                alignItems: 'center',
                                                justifyContent: 'center',
                                                backgroundColor: '#fafafa',
                                                padding: '16px',
                                                position: 'relative',
                                                borderTopLeftRadius: '12px',
                                                borderTopRightRadius: '12px'
                                            }}
                                            onClick={() => handlePreview(file)}
                                        >
                                            {getFileIcon(file)}

                                            {/* 添加悬浮遮罩 */}
                                            <div
                                                className="file-mask"
                                                style={{
                                                    position: 'absolute',
                                                    top: 0,
                                                    left: 0,
                                                    right: 0,
                                                    bottom: 0,
                                                    background: 'rgba(0,0,0,0.45)',
                                                    opacity: 0,
                                                    transition: 'opacity 0.3s',
                                                    display: 'flex',
                                                    alignItems: 'center',
                                                    justifyContent: 'center',
                                                    gap: '16px'
                                                }}
                                                onMouseOver={(e) => {
                                                    e.currentTarget.style.opacity = '1';
                                                }}
                                                onMouseOut={(e) => {
                                                    e.currentTarget.style.opacity = '0';
                                                }}
                                            >
                                                <Button
                                                    type="primary"
                                                    shape="circle"
                                                    icon={<EyeOutlined />}
                                                    onClick={() => handlePreview(file)}
                                                    style={{
                                                        width: '40px',
                                                        height: '40px',
                                                        display: 'flex',
                                                        alignItems: 'center',
                                                        justifyContent: 'center'
                                                    }}
                                                />
                                                <Button
                                                    danger
                                                    shape="circle"
                                                    icon={<DeleteOutlined />}
                                                    onClick={() => {
                                                        const newFileList = fileList.filter(item => item.uid !== file.uid);
                                                        setFileList(newFileList);
                                                    }}
                                                    style={{
                                                        width: '40px',
                                                        height: '40px',
                                                        display: 'flex',
                                                        alignItems: 'center',
                                                        justifyContent: 'center'
                                                    }}
                                                />
                                            </div>
                                        </div>
                                    )
                                }
                            >
                                <div style={{
                                    width: '100%',
                                    padding: '8px 4px 0',
                                }}>
                                    <div style={{
                                        width: '100%',
                                        overflow: 'hidden',
                                        textOverflow: 'ellipsis',
                                        whiteSpace: 'nowrap',
                                        fontSize: '14px',
                                        fontWeight: 500,
                                        color: 'rgba(0, 0, 0, 0.85)',
                                        marginBottom: '4px'
                                    }}>
                                        {file.name}
                                    </div>
                                    <div style={{
                                        display: 'flex',
                                        justifyContent: 'space-between',
                                        alignItems: 'center',
                                        fontSize: '12px',
                                        color: 'rgba(0, 0, 0, 0.45)',
                                        marginTop: '4px'
                                    }}>
                                        <span>{formatFileSize(file.size || 0)}</span>
                                        {file.type?.split('/')[1] && (
                                            <span style={{
                                                background: '#f5f5f5',
                                                padding: '2px 8px',
                                                borderRadius: '10px',
                                                fontSize: '11px',
                                                color: 'rgba(0, 0, 0, 0.65)'
                                            }}>
                                                {file.type?.split('/')[1].toUpperCase()}
                                            </span>
                                        )}
                                    </div>
                                </div>
                            </Card>
                        </Col>
                    ))}
                </Row>
            </div>
        );
    };

    // 渲染列表视图
    const renderListView = () => {
        return (
            <Upload.Dragger
                name="file"
                fileList={fileList}
                beforeUpload={beforeUpload}
                onChange={handleFileChange}
                multiple={isMultipleMode}
                maxCount={isMultipleMode ? undefined : 1}
                disabled={uploading}
                itemRender={itemRender} // 使用自定义渲染
                // 禁用自动上传，让我们手动控制上传过程
                customRequest={({ onSuccess }) => {
                    if (onSuccess) {
                        onSuccess("ok", undefined as any);
                    }
                }}
            >
                <p className="ant-upload-drag-icon">
                    <InboxOutlined />
                </p>
                <p className="ant-upload-text">
                    {isMultipleMode ? '点击或拖拽多个文件到此区域上传' : '点击或拖拽文件到此区域上传'}
                </p>
                <p className="ant-upload-hint">
                    {isMultipleMode ?
                        '支持多个文件上传，超过500MB的文件将使用分片上传' :
                        '支持单个文件上传，超过500MB的文件将使用分片上传'}
                </p>
            </Upload.Dragger>
        );
    };

    return (
        <>
            <Modal
                title={
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                        <span>上传媒体文件</span>
                        <Space>
                            <span>单文件</span>
                            <Switch checked={isMultipleMode} onChange={handleModeChange} disabled={uploading} />
                            <span>多文件</span>
                        </Space>
                    </div>
                }
                open={visible}
                onCancel={handleCancel}
                onOk={handleSubmit}
                okText="上传"
                cancelText="取消"
                confirmLoading={uploading}
                destroyOnClose
                width={700} // 稍微增加了模态框宽度以更好地显示卡片
            >
                {/* 显示存储空间信息 */}
                {renderStorageInfo()}

                {/* 添加视图模式切换 */}
                <div style={{ marginBottom: 16, textAlign: 'right' }}>
                    <Radio.Group
                        value={viewMode}
                        onChange={e => setViewMode(e.target.value)}
                        buttonStyle="solid"
                        disabled={uploading}
                    >
                        <Radio.Button value="list"><UnorderedListOutlined /> 列表</Radio.Button>
                        <Radio.Button value="card"><AppstoreOutlined /> 卡片</Radio.Button>
                    </Radio.Group>
                </div>

                <Form form={form} layout="vertical">
                    <Form.Item
                        name="file"
                        valuePropName="fileList"
                        getValueFromEvent={normFile}
                        rules={[
                            {
                                required: true,
                                message: '请选择文件',
                                validator: (_, value) => {
                                    if (fileList.length > 0) {
                                        return Promise.resolve();
                                    }
                                    return Promise.reject(new Error('请选择文件'));
                                }
                            }
                        ]}
                    >
                        {viewMode === 'list' ? renderListView() : renderCardView()}
                    </Form.Item>

                    {/* 单文件模式下显示文件名输入框 */}
                    {!isMultipleMode && (
                        <Form.Item
                            name="fileName"
                            label="文件名称"
                            rules={[{ required: true, message: '请输入文件名称' }]}
                        >
                            <Input placeholder="请输入文件名称" disabled={uploading} />
                        </Form.Item>
                    )}

                    {/* 分类选择在两种模式下都显示 */}
                    <Form.Item
                        name="categoryId"
                        label="选择分类"
                        rules={[{ required: false, message: '请选择分类' }]}
                    >
                        <TreeSelect
                            style={{ width: '100%' }}
                            dropdownStyle={{ maxHeight: 400, overflow: 'auto' }}
                            treeData={categoryTreeData}
                            placeholder="请选择要关联的分类"
                            treeDefaultExpandAll
                            allowClear
                            loading={loadingCategories}
                            disabled={uploading}
                        />
                    </Form.Item>

                    {/* 单文件模式下显示描述输入框 */}
                    {!isMultipleMode && (
                        <Form.Item
                            name="description"
                            label="文件描述"
                        >
                            <Input.TextArea placeholder="请输入文件描述" rows={3} disabled={uploading} />
                        </Form.Item>
                    )}

                    {/* 多文件模式下的说明 */}
                    {isMultipleMode && !uploading && (
                        <div style={{ marginTop: 16, color: '#999' }}>
                            <p>多文件上传说明：</p>
                            <ul>
                                <li>所有文件将使用原始文件名上传</li>
                                <li>如选择了分类，所有文件将关联到同一个分类</li>
                                <li>支持大文件上传（超过500MB的文件将自动使用分片上传）</li>
                                <li>上传数量建议不超过10个文件</li>
                            </ul>
                        </div>
                    )}

                    {/* 上传进度显示 */}
                    {renderUploadProgress()}
                </Form>
            </Modal>
            {/* 图片预览模态框 */}
            <Modal
                open={previewVisible}
                title={previewTitle}
                footer={null}
                onCancel={handlePreviewCancel}
                width={800} // 增加预览模态框的宽度
                centered // 居中显示
            >
                <img
                    alt="预览"
                    style={{
                        width: '100%',
                        maxHeight: '70vh',  // 最大高度为视口高度的70%
                        objectFit: 'contain' // 保持图片比例
                    }}
                    src={previewImage}
                />
            </Modal>
        </>
    );
};

export default UploadMediaModal; 