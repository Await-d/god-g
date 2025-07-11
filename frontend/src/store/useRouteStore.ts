import { create } from 'zustand';
import { useUserStore } from './useUserStore';

interface Route {
    id: string;
    path: string;
    name: string;
    component: string;
    meta: {
        title: string;
        icon?: string;
        permissions?: string[];
        keepAlive?: boolean;
    };
    children?: Route[];
}

interface RouteState {
    routes: Route[];
    activeRoute: Route | null;
    cachedRoutes: string[];
    setRoutes: (routes: Route[]) => void;
    setActiveRoute: (route: Route | null) => void;
    addCachedRoute: (route: Route) => void;
    removeCachedRoute: (route: Route) => void;
    clearCachedRoutes: () => void;
    hasPermission: (route: Route) => boolean;
}

export const useRouteStore = create<RouteState>((set, get) => ({
    routes: [],
    activeRoute: null,
    cachedRoutes: [],
    setRoutes: (routes) => set({ routes }),
    setActiveRoute: (route) => set({ activeRoute: route }),
    addCachedRoute: (route) => {
        const { cachedRoutes } = get();
        if (!cachedRoutes.includes(route.path)) {
            set({ cachedRoutes: [...cachedRoutes, route.path] });
        }
    },
    removeCachedRoute: (route) => {
        const { cachedRoutes } = get();
        set({
            cachedRoutes: cachedRoutes.filter((path) => path !== route.path),
        });
    },
    clearCachedRoutes: () => set({ cachedRoutes: [] }),
    hasPermission: (route) => {
        const { user } = useUserStore.getState();
        if (!user) return false;
        if (!route.meta.permissions) return true;
        return route.meta.permissions.some((permission) =>
            user.permissions?.includes(permission as any) || false
        );
    },
})); 