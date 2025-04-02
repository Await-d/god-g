import React, { useState } from 'react';
import { Modal, Form, Input, Upload, Button, message } from 'antd';
import { UploadOutlined, InboxOutlined } from '@ant-design/icons';
import { RcFile } from 'antd/lib/upload';
import { uploadMediaFile, MediaFileUploadParams } from '@/services/mediaService';

interface UploadMediaModalProps {
    visible: boolean;
    onCancel: () => void;
    onSuccess: () => void;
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
    const [fileList, setFileList] = useState<RcFile[]>([]);

    // 处理提交
    const handleSubmit = async () => {
        if (fileList.length === 0) {
            message.error('请选择要上传的文件');
            return;
        }

        try {
            await form.validateFields();
            const values = form.getFieldsValue();

            setUploading(true);

            const uploadParams: MediaFileUploadParams = {
                file: fileList[0],
                fileName: values.fileName || fileList[0].name,
                description: values.description
            };

            const result = await uploadMediaFile(uploadParams);

            if (result) {
                form.resetFields();
                setFileList([]);
                onSuccess();
            } else {
                message.error('上传失败');
            }
        } catch (error) {
            console.error('上传文件失败', error);
            message.error('上传文件失败');
        } finally {
            setUploading(false);
        }
    };

    // 处理取消
    const handleCancel = () => {
        form.resetFields();
        setFileList([]);
        onCancel();
    };

    // 处理文件列表变化
    const handleFileChange = (info: any) => {
        let fileList = [...info.fileList];

        // 只保留最后一个文件
        fileList = fileList.slice(-1);

        // 更新文件名
        if (fileList.length > 0) {
            form.setFieldsValue({ fileName: fileList[0].name });
        }

        setFileList(fileList as RcFile[]);
    };

    // 文件类型校验
    const beforeUpload = (file: RcFile) => {
        // 这里可以根据需要添加文件类型和大小的校验
        const isValidSize = file.size / 1024 / 1024 < 50; // 限制50MB

        if (!isValidSize) {
            message.error('文件大小不能超过50MB');
            return Upload.LIST_IGNORE;
        }

        return false; // 阻止自动上传
    };

    const normFile = (e: any) => {
        if (Array.isArray(e)) {
            return e;
        }
        return e && e.fileList;
    };

    return (
        <Modal
            title="上传媒体文件"
            open={visible}
            onCancel={handleCancel}
            onOk={handleSubmit}
            okText="上传"
            cancelText="取消"
            confirmLoading={uploading}
        >
            <Form form={form} layout="vertical">
                <Form.Item
                    name="file"
                    valuePropName="fileList"
                    getValueFromEvent={normFile}
                    rules={[{ required: true, message: '请选择文件' }]}
                >
                    <Upload.Dragger
                        name="file"
                        fileList={fileList as any}
                        beforeUpload={beforeUpload}
                        onChange={handleFileChange}
                        maxCount={1}
                    >
                        <p className="ant-upload-drag-icon">
                            <InboxOutlined />
                        </p>
                        <p className="ant-upload-text">点击或拖拽文件到此区域上传</p>
                        <p className="ant-upload-hint">
                            支持单个文件上传，大小不超过50MB
                        </p>
                    </Upload.Dragger>
                </Form.Item>

                <Form.Item
                    name="fileName"
                    label="文件名称"
                    rules={[{ required: true, message: '请输入文件名称' }]}
                >
                    <Input placeholder="请输入文件名称" />
                </Form.Item>

                <Form.Item
                    name="description"
                    label="文件描述"
                >
                    <Input.TextArea placeholder="请输入文件描述" rows={4} />
                </Form.Item>
            </Form>
        </Modal>
    );
};

export default UploadMediaModal; 