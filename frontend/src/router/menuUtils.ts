import { RouteConfig } from './routes';

/**
 * 根据当前路径获取选中的菜单键
 * @param pathname 当前路径
 * @param routes 路由配置
 * @returns 选中的菜单键数组
 */
export const getSelectedMenuKeys = (pathname: string, routes: RouteConfig[]): string[] => {
    // 修复路径匹配，确保以/开头
    const normalizedPath = pathname.startsWith('/') ? pathname : `/${pathname}`;

    // 选中的菜单键
    const selectedKeys: string[] = [normalizedPath];

    // 查找父级菜单
    const findParent = (routeList: RouteConfig[], path: string): string | null => {
        for (const route of routeList) {
            if (route.children) {
                // 检查子路由中是否有匹配的路径
                const childHasPath = route.children.some(child => {
                    return child.path === path || path.startsWith(`${child.path}/`);
                });

                if (childHasPath) {
                    return route.path || null;
                }

                // 递归查找更深层级的匹配
                const foundInChildren = findParent(route.children, path);
                if (foundInChildren) {
                    return route.path || null;
                }
            }
        }

        return null;
    };

    // 添加父级菜单到选中键
    const parentKey = findParent(routes, normalizedPath);
    if (parentKey) {
        selectedKeys.push(parentKey);
    }

    return selectedKeys;
};

/**
 * 获取打开的子菜单键
 * @param pathname 当前路径
 * @param routes 路由配置
 * @returns 打开的子菜单键数组
 */
export const getOpenSubMenuKeys = (pathname: string, routes: RouteConfig[]): string[] => {
    const normalizedPath = pathname.startsWith('/') ? pathname : `/${pathname}`;
    const openKeys: string[] = [];

    // 递归查找所有匹配的父级菜单
    const findAllParents = (routeList: RouteConfig[], path: string) => {
        for (const route of routeList) {
            if (route.children) {
                // 检查子路由中是否有匹配的路径
                const childHasPath = route.children.some(child => {
                    return child.path === path || path.startsWith(`${child.path}/`);
                });

                if (childHasPath && route.path) {
                    openKeys.push(route.path);
                }

                // 继续递归查找
                findAllParents(route.children, path);
            }
        }
    };

    findAllParents(routes, normalizedPath);

    return openKeys;
};

/**
    // 路径匹配辅助函数
    const isPathMatched = (routePath: string, currentPath: string): boolean => {
        // 处理动态路由参数，如 /routes/test/:id
        if (routePath === '*') return false;

        const routeParts = routePath.split('/').filter(Boolean);
        const currentParts = currentPath.split('/').filter(Boolean);

        // 路径部分长度不匹配且不是父级路径
        if (routeParts.length > currentParts.length) return false;

        // 检查路径前缀是否匹配
        for (let i = 0; i < routeParts.length; i++) {
            const routePart = routeParts[i];
            const currentPart = currentParts[i];

            // 跳过路由参数 (以:开头的部分)
            if (routePart.startsWith(':')) continue;

            if (routePart !== currentPart) return false;
        }

        return true;
    };

    // 递归查找匹配的路由和其父级
    const findMatchedRoute = (routeList: RouteConfig[], parentKeys: string[] = []): void => {
        for (const route of routeList) {
            const currentKeys = [...parentKeys];

            if (route.key) {
                currentKeys.push(route.key);
            }

            if (isPathMatched(route.path, pathname)) {
                selectedKeys.push(...currentKeys);
            }

            // 递归处理子路由
            if (route.children && route.children.length > 0) {
                findMatchedRoute(route.children, currentKeys);
            }
        }
    };

    findMatchedRoute(routes);

    return [...new Set(selectedKeys)]; // 去重
};

/**
 * 根据路径获取面包屑项
 * @param pathname 当前路径
 * @param routes 路由配置
 */
export const getBreadcrumbItems = (pathname: string, routes: RouteConfig[]): { label: string, path: string }[] => {
    const result: { label: string, path: string }[] = [];

    // 按路径层级拆分
    const pathSegments = pathname.split('/').filter(Boolean);
    let currentPath = '';

    // 路径匹配辅助函数
    const findRouteByPath = (path: string, routeList: RouteConfig[]): RouteConfig | null => {
        for (const route of routeList) {
            if (route.path === path && route.label) {
                return route;
            }

            if (route.children) {
                const childRoute = findRouteByPath(path, route.children);
                if (childRoute) return childRoute;
            }
        }

        return null;
    };

    // 构建面包屑
    for (const segment of pathSegments) {
        currentPath += `/${segment}`;
        const route = findRouteByPath(currentPath, routes);

        if (route && route.label) {
            result.push({
                label: route.label,
                path: route.path || ''
            });
        }
    }

    return result;
};

export default {
    getSelectedMenuKeys,
    getBreadcrumbItems
}; 