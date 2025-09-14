import React from 'react';
import { render, screen, waitFor, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { vi, beforeEach, afterEach, describe, it, expect } from 'vitest';
import FreeApiShowcase from '../FreeApiShowcase';
import portalService from '../../../services/portalService';
import type { PublicAPI } from '../../../types/portal';

// Mock portal service
vi.mock('../../../services/portalService', () => ({
  default: {
    getAvailableAPIs: vi.fn(),
    refreshData: vi.fn(),
    getCacheInfo: vi.fn(),
  },
}));

// Mock CSS imports
vi.mock('../FreeApiShowcase.css', () => ({}));

// Mock react-router-dom navigate
const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual('react-router-dom');
  return {
    ...actual,
    useNavigate: () => mockNavigate,
  };
});

const mockPortalService = vi.mocked(portalService);

const mockPublicAPIs: PublicAPI[] = [
  {
    id: 'weather-api',
    name: '天气预报API',
    description: '提供全球城市的实时天气数据和预报信息',
    category: '气象',
    status: 'active',
    usage: {
      requestsToday: 1250,
      averageResponseTime: 180,
      errorRate: 0.01,
      rateLimit: '1000次/天',
    },
    popularity: 4.8,
    documentation: '/docs/weather-api',
    endpoints: [
      {
        method: 'GET',
        path: '/api/weather/current',
        description: '获取当前天气',
      },
    ],
  },
  {
    id: 'translation-api',
    name: '翻译API',
    description: '支持多种语言的实时翻译服务',
    category: '语言',
    status: 'active',
    usage: {
      requestsToday: 850,
      averageResponseTime: 120,
      errorRate: 0.005,
      rateLimit: '1500次/天',
    },
    popularity: 4.9,
    documentation: '/docs/translation-api',
    endpoints: [
      {
        method: 'POST',
        path: '/api/translate',
        description: '翻译文本',
      },
    ],
  },
  {
    id: 'news-api',
    name: '新闻聚合API',
    description: '整合全球新闻源，提供分类和搜索功能',
    category: '内容',
    status: 'maintenance',
    usage: {
      requestsToday: 500,
      averageResponseTime: 220,
      errorRate: 0.02,
      rateLimit: '2000次/天',
    },
    popularity: 4.6,
    documentation: '/docs/news-api',
    endpoints: [
      {
        method: 'GET',
        path: '/api/news',
        description: '获取新闻列表',
      },
    ],
  },
];

const renderFreeApiShowcaseWithRouter = () => {
  return render(
    <BrowserRouter>
      <FreeApiShowcase />
    </BrowserRouter>
  );
};

describe('FreeApiShowcase Component', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockNavigate.mockClear();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('should render the showcase page with loading state initially', () => {
    mockPortalService.getAvailableAPIs.mockImplementation(
      () => new Promise((resolve) => setTimeout(() => resolve(mockPublicAPIs), 100))
    );

    renderFreeApiShowcaseWithRouter();

    expect(screen.getByText('加载中...')).toBeInTheDocument();
    expect(screen.getByText('免费API')).toBeInTheDocument();
    expect(screen.getByText('开放共享')).toBeInTheDocument();
  });

  it('should display real API data when loaded successfully', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载中...')).not.toBeInTheDocument();
    });

    // Check if real API data is displayed
    expect(screen.getByText('天气预报API')).toBeInTheDocument();
    expect(screen.getByText('翻译API')).toBeInTheDocument();
    expect(screen.getByText('新闻聚合API')).toBeInTheDocument();
  });

  it('should display fallback data when API call fails', async () => {
    mockPortalService.getAvailableAPIs.mockRejectedValue(new Error('Network error'));

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载中...')).not.toBeInTheDocument();
    });

    expect(screen.getByText('API数据加载失败，显示演示数据')).toBeInTheDocument();
    // Should still display fallback demo API
    expect(screen.getByText('演示API')).toBeInTheDocument();
  });

  it('should filter APIs by category', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Click on 气象 category
    const weatherCategory = screen.getByText('气象');
    fireEvent.click(weatherCategory);

    // Should only show weather API
    expect(screen.getByText('天气预报API')).toBeInTheDocument();
    expect(screen.queryByText('翻译API')).not.toBeInTheDocument();
    expect(screen.queryByText('新闻聚合API')).not.toBeInTheDocument();
  });

  it('should search APIs by name and description', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Search for "天气"
    const searchInput = screen.getByPlaceholderText('搜索API...');
    fireEvent.change(searchInput, { target: { value: '天气' } });

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
      expect(screen.queryByText('翻译API')).not.toBeInTheDocument();
      expect(screen.queryByText('新闻聚合API')).not.toBeInTheDocument();
    });
  });

  it('should navigate to API details when clicking on API card', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Click on weather API card
    const weatherCard = screen.getByText('天气预报API').closest('.api-card');
    expect(weatherCard).toBeInTheDocument();

    if (weatherCard) {
      fireEvent.click(weatherCard);
      expect(mockNavigate).toHaveBeenCalledWith('/free-api/weather-api');
    }
  });

  it('should display correct statistics based on real data', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Should display correct counts based on real data
    expect(screen.getByText('3+')).toBeInTheDocument(); // Total APIs
    expect(screen.getByText('66.7%')).toBeInTheDocument(); // Active APIs (2/3 active)
    expect(screen.getByText('2,600+')).toBeInTheDocument(); // Total requests (1250+850+500)
  });

  it('should render navigation links correctly', () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    expect(screen.getByText('门户')).toBeInTheDocument();
    expect(screen.getByText('登录')).toBeInTheDocument();
    expect(screen.getByText('控制台')).toBeInTheDocument();
  });

  it('should render hero section content', () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    expect(screen.getByText('免费API')).toBeInTheDocument();
    expect(screen.getByText('开放共享')).toBeInTheDocument();
    expect(screen.getByText('高性能、稳定可靠的API服务，为开发者提供丰富的免费接口')).toBeInTheDocument();
    expect(screen.getByText('立即使用')).toBeInTheDocument();
    expect(screen.getByText('查看文档')).toBeInTheDocument();
  });

  it('should display all category filters', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('全部')).toBeInTheDocument();
    });

    expect(screen.getByText('气象')).toBeInTheDocument();
    expect(screen.getByText('语言')).toBeInTheDocument();
    expect(screen.getByText('内容')).toBeInTheDocument();
  });

  it('should show API status badges correctly', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Check for status indicators (converted to Chinese)
    expect(screen.getAllByText('服务中')).toHaveLength(2); // active status
    expect(screen.getByText('维护中')).toBeInTheDocument(); // maintenance status
  });

  it('should handle search input changes', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    const searchInput = screen.getByPlaceholderText('搜索API...');

    fireEvent.change(searchInput, { target: { value: 'translation' } });
    expect(searchInput).toHaveValue('translation');

    fireEvent.change(searchInput, { target: { value: '' } });
    expect(searchInput).toHaveValue('');
  });

  it('should display API metadata correctly', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('1000次/天')).toBeInTheDocument();
    });

    expect(screen.getByText('1500次/天')).toBeInTheDocument();
    expect(screen.getByText('2000次/天')).toBeInTheDocument();
    expect(screen.getByText('~180ms')).toBeInTheDocument();
    expect(screen.getByText('~120ms')).toBeInTheDocument();
  });

  it('should handle component unmount gracefully', () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    const { unmount } = renderFreeApiShowcaseWithRouter();

    expect(() => unmount()).not.toThrow();
  });

  it('should call portal service on mount', () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    expect(mockPortalService.getAvailableAPIs).toHaveBeenCalledTimes(1);
  });

  it('should render footer with correct content', () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    expect(screen.getByText('God API')).toBeInTheDocument();
    expect(screen.getByText('API文档')).toBeInTheDocument();
    expect(screen.getByText('使用条款')).toBeInTheDocument();
    expect(screen.getByText('隐私政策')).toBeInTheDocument();
    expect(screen.getByText('联系我们')).toBeInTheDocument();
  });

  it('should close error alert when clicking close button', async () => {
    mockPortalService.getAvailableAPIs.mockRejectedValue(new Error('Network error'));

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('API数据加载失败，显示演示数据')).toBeInTheDocument();
    });

    // Find and click close button on alert
    const closeButton = screen.getByRole('button', { name: /close/i });
    fireEvent.click(closeButton);

    await waitFor(() => {
      expect(screen.queryByText('API数据加载失败，显示演示数据')).not.toBeInTheDocument();
    });
  });

  it('should handle empty API list gracefully', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue([]);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.queryByText('加载中...')).not.toBeInTheDocument();
    });

    // Should show zero statistics
    expect(screen.getByText('0+')).toBeInTheDocument();
  });

  it('should show all categories when "全部" is selected', async () => {
    mockPortalService.getAvailableAPIs.mockResolvedValue(mockPublicAPIs);

    renderFreeApiShowcaseWithRouter();

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
    });

    // Click on a specific category first
    fireEvent.click(screen.getByText('气象'));

    await waitFor(() => {
      expect(screen.queryByText('翻译API')).not.toBeInTheDocument();
    });

    // Then click "全部" to show all
    fireEvent.click(screen.getByText('全部'));

    await waitFor(() => {
      expect(screen.getByText('天气预报API')).toBeInTheDocument();
      expect(screen.getByText('翻译API')).toBeInTheDocument();
      expect(screen.getByText('新闻聚合API')).toBeInTheDocument();
    });
  });
});