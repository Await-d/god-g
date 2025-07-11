import { create } from 'zustand';
import { persist } from 'zustand/middleware';

interface ThemeConfig {
    primaryColor: string;
    isDarkMode: boolean;
    layout: 'side' | 'top' | 'mix';
    collapsed: boolean;
    fixedHeader: boolean;
    fixedSidebar: boolean;
    showBreadcrumb: boolean;
    showTabs: boolean;
    showFooter: boolean;
    contentWidth: 'fluid' | 'fixed';
    colorWeak: boolean;
    grayMode: boolean;
}

interface ThemeState extends ThemeConfig {
    setPrimaryColor: (color: string) => void;
    toggleDarkMode: () => void;
    setLayout: (layout: ThemeConfig['layout']) => void;
    toggleCollapsed: () => void;
    setFixedHeader: (fixed: boolean) => void;
    setFixedSidebar: (fixed: boolean) => void;
    setShowBreadcrumb: (show: boolean) => void;
    setShowTabs: (show: boolean) => void;
    setShowFooter: (show: boolean) => void;
    setContentWidth: (width: 'fluid' | 'fixed') => void;
    setColorWeak: (weak: boolean) => void;
    setGrayMode: (gray: boolean) => void;
    resetTheme: () => void;
}

const defaultConfig: ThemeConfig = {
    primaryColor: '#1890ff',
    isDarkMode: false,
    layout: 'side',
    collapsed: false,
    fixedHeader: true,
    fixedSidebar: true,
    showBreadcrumb: true,
    showTabs: true,
    showFooter: true,
    contentWidth: 'fluid',
    colorWeak: false,
    grayMode: false,
};

export const useThemeStore = create<ThemeState>()(
    persist(
        (set) => ({
            ...defaultConfig,
            setPrimaryColor: (color) => set({ primaryColor: color }),
            toggleDarkMode: () => set((state) => ({ isDarkMode: !state.isDarkMode })),
            setLayout: (layout) => set({ layout }),
            toggleCollapsed: () => set((state) => ({ collapsed: !state.collapsed })),
            setFixedHeader: (fixed) => set({ fixedHeader: fixed }),
            setFixedSidebar: (fixed) => set({ fixedSidebar: fixed }),
            setShowBreadcrumb: (show) => set({ showBreadcrumb: show }),
            setShowTabs: (show) => set({ showTabs: show }),
            setShowFooter: (show) => set({ showFooter: show }),
            setContentWidth: (width) => set({ contentWidth: width }),
            setColorWeak: (weak) => set({ colorWeak: weak }),
            setGrayMode: (gray) => set({ grayMode: gray }),
            resetTheme: () => set(defaultConfig),
        }),
        {
            name: 'theme-storage',
        }
    )
); 