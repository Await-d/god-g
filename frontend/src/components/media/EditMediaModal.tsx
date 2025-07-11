import React, { useEffect } from 'react';
import { Modal, Form, Input, Switch, message } from 'antd';
import { updateMediaFile, MediaFile, MediaFileUpdateParams } from '@/services/mediaService';

interface EditMediaModalProps {
    visible: boolean;
    file: MediaFile;
    onCancel: () => void;
    onSuccess: () => void;
}

/**
 * 编辑媒体文件弹窗组件
 */
const EditMediaModal: React.FC<EditMediaModalProps> = ({
    visible,
    file,
    onCancel,
    onSuccess
}) => {
    const [form] = Form.useForm();
    const [submitting, setSubmitting] = React.useState<boolean>(false);

    // 初始化表单
    useEffect(() => {
        if (visible && file) {
            form.setFieldsValue({
                fileName: file.fileName,
                description: file.description,
                isActive: file.isActive
            });
        }
    }, [visible, file, form]);

    // 处理提交
    const handleSubmit = async () => {
        try {
            await form.validateFields();
            const values = form.getFieldsValue();

            setSubmitting(true);

            const updateParams: MediaFileUpdateParams = {
                fileName: values.fileName,
                description: values.description,
                isActive: values.isActive
            };

            const result = await updateMediaFile(file.id, updateParams);

            if (result) {
                onSuccess();
            } else {
                message.error('更新失败');
            }
        } catch (error) {
            console.error('更新文件失败', error);
            message.error('更新文件失败');
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <Modal
            title="编辑媒体文件"
            open={visible}
            onCancel={onCancel}
            onOk={handleSubmit}
            okText="保存"
            cancelText="取消"
            confirmLoading={submitting}
        >
            <Form form={form} layout="vertical">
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

                <Form.Item
                    name="isActive"
                    label="状态"
                    valuePropName="checked"
                >
                    <Switch checkedChildren="可用" unCheckedChildren="停用" />
                </Form.Item>

                <div style={{ marginBottom: 16 }}>
                    <div>文件类型: {file.fileType}</div>
                    <div>文件大小: {file.sizeInMB} MB</div>
                    <div>创建时间: {new Date(file.createdAt).toLocaleString()}</div>
                    {file.updatedAt && (
                        <div>更新时间: {new Date(file.updatedAt).toLocaleString()}</div>
                    )}
                </div>
            </Form>
        </Modal>
    );
};

export default EditMediaModal; 