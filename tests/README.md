# GodApi 测试套件

VIP权益配置系统的全面测试套件，包含集成测试和性能测试。

## 项目结构

```
tests/
├── Shared/                    # 共享测试基础设施
│   ├── TestWebApplicationFactory.cs  # 测试Web应用工厂
│   ├── TestDataFactory.cs           # 测试数据生成工厂
│   ├── TestAuthenticationHelper.cs  # 测试认证帮助类
│   └── IntegrationTestBase.cs       # 集成测试基类
├── Integration/               # 集成测试
│   ├── VipBenefitConfigurationTests.cs  # VIP权益配置功能测试
│   └── VipBenefitExceptionTests.cs      # 异常场景和边界条件测试
└── Performance/               # 性能测试
    ├── VipBenefitCachePerformanceTests.cs # 缓存性能测试
    ├── VipBenefitConcurrencyTests.cs      # 并发一致性测试
    ├── VipBenefitStressTests.cs           # 压力测试和基准测试
    └── Program.cs                         # 性能测试入口
```

## 测试类型

### 集成测试 (Integration Tests)

集成测试验证VIP权益配置系统的端到端功能：

- **VipBenefitConfigurationTests**: 测试完整的API流程
  - CRUD操作测试
  - 权限验证测试
  - 数据一致性测试
  - 并发操作测试

- **VipBenefitExceptionTests**: 测试异常场景和边界条件
  - 输入验证测试
  - 错误处理测试
  - 安全性测试（SQL注入、XSS防护）
  - 事务回滚测试

### 性能测试 (Performance Tests)

性能测试验证系统的性能指标和可扩展性：

- **VipBenefitCachePerformanceTests**: 缓存性能测试
  - 响应时间验证（< 100ms）
  - 缓存命中率测试
  - 高并发性能测试

- **VipBenefitConcurrencyTests**: 并发和一致性测试
  - 数据一致性验证
  - 竞态条件测试
  - 缓存热点测试

- **VipBenefitStressTests**: 压力和基准测试
  - 极限负载测试
  - 内存泄漏测试
  - 资源争抢测试
  - NBomber负载测试

## 性能要求

### 响应时间要求
- VIP权益验证：< 100ms (平均)
- VIP权益验证：< 150ms (P95)
- 高并发场景：< 200ms (平均)

### 吞吐量要求
- 正常负载：> 100 ops/sec
- 高并发：> 1000 ops/sec (热缓存)

### 可靠性要求
- 错误率：< 1% (正常负载)
- 错误率：< 5% (极限负载)
- 数据一致性：100%

## 运行测试

### 运行所有测试
```bash
# 运行所有测试
dotnet test

# 运行集成测试
dotnet test --filter Category=Integration

# 运行性能测试
dotnet test --filter Category=Performance
```

### 运行特定测试类
```bash
# 运行VIP权益配置测试
dotnet test --filter FullyQualifiedName~VipBenefitConfigurationTests

# 运行性能测试
dotnet test --filter FullyQualifiedName~VipBenefitCachePerformanceTests
```

### 运行BenchmarkDotNet基准测试
```bash
cd tests/Performance
dotnet run -c Release -- benchmark
```

### 生成测试报告
```bash
# 生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"

# 生成详细测试报告
dotnet test --logger:trx --results-directory:TestResults
```

## 测试配置

### 测试环境配置
- **数据库**: 内存数据库 (EF Core InMemory)
- **缓存**: IMemoryCache
- **认证**: 测试JWT令牌
- **日志**: 控制台输出

### 测试数据
测试使用 `TestDataFactory` 生成随机化测试数据：
- 用户数据（普通用户、VIP用户、管理员）
- VIP计划和权益配置
- 权益模板数据

### 认证和授权
测试使用 `TestAuthenticationHelper` 生成测试JWT令牌：
- 支持不同角色（User、VipUser、Admin）
- 可配置用户ID和权限
- 自动处理令牌认证

## 测试最佳实践

### AAA模式
所有测试严格遵循 Arrange-Act-Assert 模式：
```csharp
[Fact]
public async Task TestMethod_Condition_ExpectedResult()
{
    // Arrange - 准备测试数据和环境
    var request = new CreateBenefitConfigurationRequestVo { /* ... */ };
    
    // Act - 执行被测试的操作
    var response = await HttpClient.PostAsJsonAsync("/api/vip/benefits", request);
    
    // Assert - 验证结果
    response.StatusCode.Should().Be(HttpStatusCode.Created);
}
```

### 测试独立性
- 每个测试方法独立运行
- 使用 `IAsyncLifetime` 进行测试初始化和清理
- 避免测试间的数据污染

### 性能测试指导
- 使用 `Stopwatch` 测量响应时间
- 收集多次运行的统计数据
- 验证P95、P99等性能指标
- 监控内存使用和垃圾回收

### 并发测试指导
- 使用 `Task.WhenAll` 执行并发操作
- 使用 `ConcurrentBag` 收集并发结果
- 验证数据一致性和竞态条件
- 测试缓存一致性

## 故障排除

### 常见问题
1. **测试数据库连接失败**: 检查内存数据库配置
2. **认证测试失败**: 验证JWT密钥配置
3. **性能测试超时**: 调整测试超时设置
4. **并发测试不稳定**: 增加重试机制或减少并发数

### 调试技巧
- 使用 `ITestOutputHelper` 输出调试信息
- 检查测试日志中的详细错误信息
- 使用断点调试单个测试方法
- 隔离测试运行以排除干扰

## 持续集成

### CI/CD 集成
测试可以集成到CI/CD流水线中：
```yaml
# GitHub Actions 示例
- name: Run Tests
  run: |
    dotnet test --no-build --verbosity normal
    dotnet test --filter Category=Integration
    dotnet test --filter Category=Performance --logger trx
```

### 测试报告
- 生成测试覆盖率报告
- 导出性能测试指标
- 集成到构建报告中

## 性能基准

当前系统性能基准（参考值）：
- VIP权益验证平均响应时间: ~50ms
- 缓存命中率: >95%
- 高并发吞吐量: ~2000 ops/sec
- 内存使用稳定性: <50MB增长/小时