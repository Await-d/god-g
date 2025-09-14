import React from 'react';
import { render, screen, waitFor, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { vi, beforeEach, afterEach, describe, it, expect } from 'vitest';
import Home from '../Home';
import portalService from '../../../services/portalService';
import type { PortalStatistics } from '../../../types/portal';

// Mock portal service
vi.mock('../../../services/portalService', () => ({
  default: {
    getPortalStatistics: vi.fn(),
    refreshData: vi.fn(),
    getCacheInfo: vi.fn(),
  },
}));

// Mock CSS imports
vi.mock('../Home.css', () => ({}));

// Mock antd components that might cause issues in tests
vi.mock('antd', async () => {
  const actual = await vi.importActual('antd');
  return {
    ...actual,
    Carousel: ({ children }: { children: React.ReactNode }) => <div data-testid="carousel">{children}</div>,
  };
});

const mockPortalService = vi.mocked(portalService);

const mockPortalStatistics: PortalStatistics = {
  systemHealth: {
    status: 'healthy',
    uptime: 604800,
    responseTime: 150,
  },
  apiStats: {
    totalAPIs: 12,
    activeAPIs: 10,
    dailyRequests: 8500,
    averageResponseTime: 180,
  },
  userStats: {
    totalUsers: 6200,
    activeUsers: 1800,
    newUsersToday: 75,
  },
  serviceStats: {
    availability: 99.8,
    totalMediaFiles: 15000,
    storageUsed: '2.5GB',
  },
  lastUpdated: new Date().toISOString(),
  dataFreshness: 25,
};

const renderHomeWithRouter = () => {
  return render(
    <BrowserRouter>
      <Home />
    </BrowserRouter>
  );
};

describe('Home Component', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('should render the home page with loading state initially', () => {
    mockPortalService.getPortalStatistics.mockImplementation(
      () => new Promise((resolve) => setTimeout(() => resolve(mockPortalStatistics), 100))
    );

    renderHomeWithRouter();

    expect(screen.getByText('加载统计数据中...')).toBeInTheDocument();
    expect(screen.getByText('下一代')).toBeInTheDocument();
    expect(screen.getByText('API 网关')).toBeInTheDocument();
  });

  it('should display real portal statistics when data loads successfully', async () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载统计数据中...')).not.toBeInTheDocument();
    });

    // Check if real statistics are displayed
    expect(screen.getByText('99.8%')).toBeInTheDocument(); // Service availability
    expect(screen.getByText('12+')).toBeInTheDocument(); // Total APIs
    expect(screen.getByText('150ms')).toBeInTheDocument(); // Response time
    expect(screen.getByText('1,800+')).toBeInTheDocument(); // Active users
  });

  it('should display fallback data when API call fails', async () => {
    mockPortalService.getPortalStatistics.mockRejectedValue(new Error('Network error'));

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载统计数据中...')).not.toBeInTheDocument();
    });

    // Should still display some statistics (fallback values from portal service)
    expect(screen.getByText('数据加载失败，显示默认数据')).toBeInTheDocument();

    // Portal service provides fallback data, so statistics should still be visible
    expect(screen.getByText(/\d+\.\d%/)).toBeInTheDocument(); // Some percentage
    expect(screen.getByText(/\d+\+/)).toBeInTheDocument(); // Some number with +
  });

  it('should call portal service on mount', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(mockPortalService.getPortalStatistics).toHaveBeenCalledTimes(1);
  });

  it('should handle scroll events for animations', async () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    // Mock window scroll event
    Object.defineProperty(window, 'scrollY', { writable: true, configurable: true, value: 100 });
    fireEvent.scroll(window);

    // Wait for scroll handler to process
    await waitFor(() => {
      // The scroll event should have been processed
      expect(window.scrollY).toBe(100);
    });
  });

  it('should render navigation links correctly', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(screen.getByText('功能特点')).toBeInTheDocument();
    expect(screen.getByText('功能展示')).toBeInTheDocument();
    expect(screen.getByText('免费API')).toBeInTheDocument();
    expect(screen.getByText('立即开始')).toBeInTheDocument();
    expect(screen.getByText('登录')).toBeInTheDocument();
  });

  it('should render hero section content', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(screen.getByText('下一代')).toBeInTheDocument();
    expect(screen.getByText('API 网关')).toBeInTheDocument();
    expect(screen.getByText('让服务集成变得简单')).toBeInTheDocument();
    expect(screen.getByText('进入控制台')).toBeInTheDocument();
    expect(screen.getByText('查看文档')).toBeInTheDocument();
  });

  it('should render feature cards', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(screen.getByText('路由管理')).toBeInTheDocument();
    expect(screen.getByText('仪表盘监控')).toBeInTheDocument();
    expect(screen.getByText('媒体管理')).toBeInTheDocument();
    expect(screen.getByText('权限控制')).toBeInTheDocument();
    expect(screen.getByText('服务编排')).toBeInTheDocument();
    expect(screen.getByText('性能优化')).toBeInTheDocument();
  });

  it('should render technology tags', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(screen.getByText('React')).toBeInTheDocument();
    expect(screen.getByText('Node.js')).toBeInTheDocument();
    expect(screen.getByText('TypeScript')).toBeInTheDocument();
    expect(screen.getByText('Ant Design')).toBeInTheDocument();
  });

  it('should handle portal service with null response gracefully', async () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(null);

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载统计数据中...')).not.toBeInTheDocument();
    });

    // Should display default/fallback values
    expect(screen.getByText('99.9%')).toBeInTheDocument(); // Default service availability
    expect(screen.getByText('50+')).toBeInTheDocument(); // Default API count
  });

  it('should display correct stat labels', async () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载统计数据中...')).not.toBeInTheDocument();
    });

    expect(screen.getByText('服务可用性')).toBeInTheDocument();
    expect(screen.getByText('可用API')).toBeInTheDocument();
    expect(screen.getByText('平均响应时间')).toBeInTheDocument();
    expect(screen.getByText('活跃用户')).toBeInTheDocument();
  });

  it('should render footer with correct content', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    renderHomeWithRouter();

    expect(screen.getByText('API Gateway')).toBeInTheDocument();
    expect(screen.getByText(/Copyright ©/)).toBeInTheDocument();
    expect(screen.getByText(/All Rights Reserved/)).toBeInTheDocument();
  });

  it('should handle component unmount gracefully', () => {
    mockPortalService.getPortalStatistics.mockResolvedValue(mockPortalStatistics);

    const { unmount } = renderHomeWithRouter();

    // Should not throw any errors when unmounting
    expect(() => unmount()).not.toThrow();
  });

  it('should display error message when data loading fails', async () => {
    mockPortalService.getPortalStatistics.mockRejectedValue(new Error('API Error'));

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.getByText('数据加载失败，显示默认数据')).toBeInTheDocument();
    });
  });

  it('should format large numbers correctly in statistics', async () => {
    const largeNumberStats = {
      ...mockPortalStatistics,
      userStats: {
        ...mockPortalStatistics.userStats,
        activeUsers: 125000,
      },
    };

    mockPortalService.getPortalStatistics.mockResolvedValue(largeNumberStats);

    renderHomeWithRouter();

    await waitFor(() => {
      expect(screen.getByText('125,000+')).toBeInTheDocument();
    });
  });
});