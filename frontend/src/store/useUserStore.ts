import { create } from 'zustand';
import { persist } from 'zustand/middleware';

interface User {
    id: string;
    name: string;
    email: string;
    avatar?: string;
    role: string;
    permissions: string[];
}

interface UserState {
    user: User | null;
    token: string | null;
    isAuthenticated: boolean;
    setUser: (user: User | null) => void;
    setToken: (token: string | null) => void;
    login: (user: User, token: string) => void;
    logout: () => void;
    hasPermission: (permission: string) => boolean;
}

export const useUserStore = create<UserState>()(
    persist(
        (set, get) => ({
            user: null,
            token: null,
            isAuthenticated: false,
            setUser: (user) => set({ user }),
            setToken: (token) => set({ token }),
            login: (user, token) => set({ user, token, isAuthenticated: true }),
            logout: () => set({ user: null, token: null, isAuthenticated: false }),
            hasPermission: (permission) => {
                const user = get().user;
                if (!user) return false;
                return user.permissions.includes(permission);
            },
        }),
        {
            name: 'user-storage',
        }
    )
); 