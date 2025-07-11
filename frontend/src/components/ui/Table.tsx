import React from 'react';
import { Table as AntTable, TableProps as AntTableProps } from 'antd';
import { SizeType } from 'antd/es/config-provider/SizeContext';

export interface TableProps<RecordType extends object = any> extends AntTableProps<RecordType> {
    /**
     * 表格尺寸
     */
    size?: SizeType;
    /**
     * 是否显示边框
     */
    bordered?: boolean;
    /**
     * 是否显示表头
     */
    showHeader?: boolean;
    /**
     * 加载状态
     */
    loading?: boolean;
    /**
     * 表格行是否可选择
     */
    rowSelection?: AntTableProps<RecordType>['rowSelection'];
    /**
     * 分页设置
     */
    pagination?: AntTableProps<RecordType>['pagination'];
    /**
     * 行数据
     */
    dataSource?: RecordType[];
    /**
     * 列定义
     */
    columns?: AntTableProps<RecordType>['columns'];
    /**
     * 自定义类名
     */
    className?: string;
    /**
     * 自定义样式
     */
    style?: React.CSSProperties;
}

/**
 * 自定义表格组件，基于Ant Design的Table组件封装
 */
function Table<RecordType extends object = any>({
    size = 'middle',
    bordered = false,
    showHeader = true,
    loading = false,
    rowSelection,
    pagination = {
        showSizeChanger: true,
        showQuickJumper: true,
        showTotal: (total) => `共 ${total} 条`,
        pageSize: 10,
    },
    dataSource,
    columns,
    className = '',
    style,
    ...restProps
}: TableProps<RecordType>) {
    return (
        <AntTable<RecordType>
            size={size}
            bordered={bordered}
            showHeader={showHeader}
            loading={loading}
            rowSelection={rowSelection}
            pagination={pagination}
            dataSource={dataSource}
            columns={columns}
            className={className}
            style={style}
            {...restProps}
        />
    );
}

export default Table; 