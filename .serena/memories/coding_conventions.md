# GodApi 编码规范和约定

## 后端编码规范 (.NET/C#)

### 命名约定
- **类名**: PascalCase，如 `ActivationCodeService`
- **方法名**: PascalCase，如 `CreateActivationCodeAsync`
- **属性名**: PascalCase，如 `CodeValue`
- **字段名**: camelCase + 下划线前缀，如 `_activationRecords`
- **参数名**: camelCase，如 `codeValue`
- **常量**: PascalCase，如 `DefaultExpirationDays`

### 架构模式

#### DDD (领域驱动设计)
```csharp
// 聚合根示例
public class ActivationCode : ValidationEntity
{
    private readonly List<ActivationRecord> _activationRecords;
    
    // 公共属性用于数据访问
    public string CodeValue { get; private set; }
    
    // 私有setter保护不变量
    public bool IsActive { get; private set; }
    
    // 业务方法封装逻辑
    public ActivationRecord Activate(Guid userId, string deviceFingerprint)
    {
        if (!CanActivate())
            throw new InvalidOperationException("激活码当前无法使用");
        // 业务逻辑...
    }
}
```

#### CQRS分离
```csharp
// 命令
public class CreateActivationCodeCommand
{
    public string CodeValue { get; set; }
    public ActivationCodeType CodeType { get; set; }
}

// 查询
public class GetActivationCodeQuery
{
    public Guid Id { get; set; }
}

// DTOs
public class ActivationCodeDto
{
    public Guid Id { get; set; }
    public string CodeValue { get; set; }
    public bool IsActive { get; set; }
}
```

#### 仓储模式
```csharp
// 接口定义
public interface IActivationCodeRepository : IRepository<ActivationCode, Guid>
{
    Task<ActivationCode?> GetByCodeValueAsync(string codeValue);
    Task<IEnumerable<ActivationCode>> GetByBatchIdAsync(string batchId);
}

// 实现
public class ActivationCodeRepository : Repository<ActivationCode, Guid>, IActivationCodeRepository
{
    public async Task<ActivationCode?> GetByCodeValueAsync(string codeValue)
    {
        return await _context.ActivationCodes
            .Include(ac => ac.ActivationRecords)
            .FirstOrDefaultAsync(ac => ac.CodeValue == codeValue);
    }
}
```

### 验证和错误处理
```csharp
// 领域验证
public override ValidationResult Validate()
{
    var result = ValidationResult.Success();

    if (string.IsNullOrWhiteSpace(CodeValue))
        result.AddError(nameof(CodeValue), "激活码值不能为空");

    if (CodeValue?.Length < 6 || CodeValue?.Length > 100)
        result.AddError(nameof(CodeValue), "激活码长度必须在6-100个字符之间");

    return result;
}

// 控制器错误处理
[HttpPost]
public async Task<ActionResult<ApiResult<string>>> CreateUser([FromBody] CreateUserRequest request)
{
    try
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResult<string>.Fail("输入数据无效"));

        var result = await _userService.CreateUserAsync(request);
        return Ok(ApiResult<string>.Success(result));
    }
    catch (ValidationException ex)
    {
        _logger.LogWarning("用户创建验证失败: {Message}", ex.Message);
        return BadRequest(ApiResult<string>.Fail(ex.Message));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "用户创建过程中发生未知错误");
        return StatusCode(500, ApiResult<string>.Fail("内部服务器错误"));
    }
}
```

### 文档注释
```csharp
/// <summary>
/// 激活码聚合根
/// 管理激活码的生命周期，包括生成、验证、激活状态管理等核心业务逻辑
/// </summary>
public class ActivationCode : ValidationEntity
{
    /// <summary>
    /// 执行激活操作
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="deviceFingerprint">设备指纹</param>
    /// <param name="ipAddress">IP地址</param>
    /// <returns>激活记录</returns>
    public ActivationRecord Activate(Guid userId, string deviceFingerprint, string ipAddress)
    {
        // 实现...
    }
}
```

## 前端编码规范 (React/TypeScript)

### 命名约定
- **组件名**: PascalCase，如 `ActivationCodeManagement`
- **Hook名**: camelCase + use前缀，如 `useActivationCode`
- **变量名**: camelCase，如 `activationCode`
- **常量**: UPPER_SNAKE_CASE，如 `API_BASE_URL`
- **类型名**: PascalCase，如 `ActivationCodeType`

### 组件模式
```tsx
// 功能组件with TypeScript
interface ActivationCodeManagementProps {
  userId: string;
  onSuccess?: (code: ActivationCode) => void;
}

const ActivationCodeManagement: React.FC<ActivationCodeManagementProps> = ({
  userId,
  onSuccess
}) => {
  const [codes, setCodes] = useState<ActivationCode[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  // 使用useCallback优化性能
  const fetchCodes = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      const response = await activationCodeService.getCodes(userId);
      setCodes(response.data);
    } catch (err) {
      setError(err instanceof Error ? err.message : '获取激活码失败');
    } finally {
      setLoading(false);
    }
  }, [userId]);

  return (
    <div>
      {error && <Alert message={error} type="error" />}
      {loading && <Spin />}
      <ActivationCodeList codes={codes} />
    </div>
  );
};

export default React.memo(ActivationCodeManagement);
```

### 类型定义
```typescript
// 接口定义
export interface ActivationCode {
  id: string;
  codeValue: string;
  codeType: ActivationCodeType;
  isActive: boolean;
  createdAt: string;
  expiresAt?: string;
}

export enum ActivationCodeType {
  Individual = 0,
  Shared = 1,
  Temporary = 2
}

// API响应类型
export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: Record<string, string[]>;
}
```

### 服务层模式
```typescript
class ActivationCodeService {
  private readonly api = axios.create({
    baseURL: '/api/activation-codes',
    timeout: 10000
  });

  async getCodes(userId: string): Promise<ApiResponse<ActivationCode[]>> {
    try {
      const response = await this.api.get(`/user/${userId}`);
      return response.data;
    } catch (error) {
      if (axios.isAxiosError(error)) {
        throw new Error(error.response?.data?.message || '网络请求失败');
      }
      throw error;
    }
  }

  async createCode(request: CreateActivationCodeRequest): Promise<ApiResponse<string>> {
    const response = await this.api.post('/', request);
    return response.data;
  }
}

export const activationCodeService = new ActivationCodeService();
```

## 数据库设计规范

### 表命名
- **表名**: PascalCase复数形式，如 `ActivationCodes`
- **字段名**: PascalCase，如 `CodeValue`
- **外键**: 主表名+Id，如 `ActivationCodeId`
- **索引名**: IX_表名_字段名，如 `IX_ActivationCodes_CodeValue`

### 架构组织
```sql
-- 使用Schema分组相关表
CREATE SCHEMA License;

-- 表设计示例
CREATE TABLE License.ActivationCodes (
    Id uniqueidentifier NOT NULL PRIMARY KEY,
    CodeValue nvarchar(100) NOT NULL,
    CodeType int NOT NULL,
    IsActive bit NOT NULL DEFAULT 1,
    CreatedAt datetime2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT IX_ActivationCodes_CodeValue UNIQUE (CodeValue)
);
```

### 约束和验证
```sql
-- 检查约束
ALTER TABLE RateLimitRules 
ADD CONSTRAINT CK_RateLimitRules_MaxRequests 
CHECK (MaxRequests > 0);

-- 复合索引
CREATE INDEX IX_FreeRouteUsages_RouteId_IpAddress_AccessTime 
ON FreeRouteUsages (RouteId, IpAddress, AccessTime);
```

## 安全编码规范

### 输入验证
```csharp
// 后端验证
[Required]
[StringLength(100, MinimumLength = 6)]
public string CodeValue { get; set; }

// 前端验证
const validationRules = {
  codeValue: [
    { required: true, message: '请输入激活码' },
    { min: 6, max: 100, message: '激活码长度必须在6-100个字符之间' }
  ]
};
```

### 加密处理
```csharp
// 敏感数据加密
public class ActivationCodeCryptographyService
{
    public string EncryptCredentialData(string plainText)
    {
        // 使用AES加密
        // 实现细节...
    }

    public string DecryptCredentialData(string encryptedText)
    {
        // 解密实现
        // 实现细节...
    }
}
```

## 性能优化规范

### 缓存策略
```csharp
// 多层缓存
public class FreeRouteQuotaCacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;

    public async Task<FreeRouteQuota?> GetQuotaAsync(Guid routeId)
    {
        // 先检查内存缓存
        var cacheKey = $"route_quota_{routeId}";
        if (_memoryCache.TryGetValue(cacheKey, out FreeRouteQuota? quota))
            return quota;

        // 再检查分布式缓存
        // 最后查询数据库
    }
}
```

### 数据库优化
```csharp
// 分页查询
public async Task<PagedResult<ActivationCode>> GetPagedCodesAsync(int page, int pageSize)
{
    var query = _context.ActivationCodes
        .Where(ac => ac.IsActive)
        .OrderByDescending(ac => ac.CreatedAt);

    var total = await query.CountAsync();
    var items = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return new PagedResult<ActivationCode>(items, total, page, pageSize);
}
```

## 测试规范

### 单元测试
```csharp
[TestClass]
public class ActivationCodeTests
{
    [TestMethod]
    public void Activate_ValidUser_ReturnsActivationRecord()
    {
        // Arrange
        var code = new ActivationCode("TEST123", ActivationCodeType.Individual, Guid.NewGuid());
        var userId = Guid.NewGuid();

        // Act
        var record = code.Activate(userId, "device123", "192.168.1.1");

        // Assert
        Assert.IsNotNull(record);
        Assert.AreEqual(userId, record.UserId);
        Assert.AreEqual(1, code.CurrentUsage);
    }
}
```

### 集成测试
```csharp
[TestClass]
public class ActivationCodeControllerTests : IntegrationTestBase
{
    [TestMethod]
    public async Task CreateCode_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new CreateActivationCodeRequest
        {
            CodeType = ActivationCodeType.Individual,
            UsageLimit = 1
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/activation-codes", request);

        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResult<string>>();
        Assert.IsTrue(result.Success);
    }
}
```