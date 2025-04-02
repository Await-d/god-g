/*
 * @Author: Await
 * @Date: 2025-04-02 20:20:24
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 20:52:32
 * @Description: 请填写简介
 */
import React from 'react';
import { Breadcrumb as AntBreadcrumb } from 'antd';
import { useLocation, Link } from 'react-router-dom';
import routes from '@/router/routes';
import { HomeOutlined } from '@ant-design/icons';
import { getBreadcrumbItems } from '@/router/menuUtils';
import { ItemType } from 'antd/es/breadcrumb/Breadcrumb';

const Breadcrumb: React.FC = () => {
    const location = useLocation();

    // 获取面包屑项
    const breadcrumbData = getBreadcrumbItems(location.pathname, routes);

    // 生成面包屑项数组
    const items: ItemType[] = [
        {
            title: (
                <Link to="/">
                    <HomeOutlined /> 门户页
                </Link>
            ),
            key: 'home'
        },
        ...breadcrumbData.map(item => ({
            title: <Link to={item.path}>{item.label}</Link>,
            key: item.path
        }))
    ];

    return (
        <AntBreadcrumb style={{ margin: '16px 0' }} items={items} />
    );
};

export default Breadcrumb;