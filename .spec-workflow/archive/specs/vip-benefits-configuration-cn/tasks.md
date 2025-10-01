# 任务文档

<!-- AI Instructions: For each task, generate a _Prompt field with structured AI guidance following this format:
_Prompt: Role: [specialized developer role] | Task: [clear task description with context references] | Restrictions: [what not to do, constraints] | Success: [specific completion criteria]_
This helps provide better AI agent guidance beyond simple "work on this task" prompts. -->

- [x] 1. 创建VIP权益配置分析DTO和映射配置
  - File: src/Application/Analytics/DTOs/VipBenefitAnalyticsDto.cs
  - 定义VIP权益分析数据传输对象
  - 添加VIP转化率、留存率等关键指标DTO
  - Purpose: 为VIP分析服务提供数据传输结构
  - _Leverage: src/Application/Analytics/DTOs/DashboardStatisticsDto.cs, src/Application/Analytics/Mapping/AnalyticsMappingProfile.cs_
  - _Requirements: 2.1, 2.2_
  - _Prompt: Role: .NET Developer specializing in DTO design and AutoMapper configuration | Task: Create comprehensive VIP analytics DTOs following requirements 2.1 and 2.2, leveraging existing AnalyticsMappingProfile patterns and DTO structures | Restrictions: Must follow existing naming conventions, maintain AutoMapper compatibility, do not duplicate existing DTOs | Success: All VIP analytics DTOs compile correctly, AutoMapper profiles are properly configured, DTOs support all required analytics operations_

- [x] 2. 扩展VipBenefit实体配置管理功能
  - File: src/Domain/Models/Access/VipBenefit.cs (modify existing)
  - 添加配置模板、优先级、生效时间等属性
  - 实现批量配置和模板管理方法
  - Purpose: 增强VIP权益实体的配置管理能力
  - _Leverage: src/Domain/Models/Access/VipBenefit.cs, src/Domain/Models/Technical/ValidationEntity.cs_
  - _Requirements: 1.1, 1.5_
  - _Prompt: Role: Domain-Driven Design Expert with expertise in C# entity modeling | Task: Extend existing VipBenefit entity with configuration management features following requirements 1.1 and 1.5, maintaining ValidationEntity patterns and domain validation rules | Restrictions: Must not break existing functionality, maintain domain validation integrity, follow existing entity patterns | Success: VipBenefit entity supports advanced configuration features, all validation rules pass, backward compatibility maintained_

- [x] 3. 创建VIP权益模板实体和配置
  - File: src/Domain/Models/Access/VipBenefitTemplate.cs
  - 实现VIP权益模板实体，支持快速配置部署
  - 添加模板验证和激活/禁用逻辑
  - Purpose: 提供VIP权益配置模板功能
  - _Leverage: src/Domain/Models/Technical/ValidationEntity.cs, src/Domain/Models/Access/VipBenefit.cs_
  - _Requirements: 1.5_
  - _Prompt: Role: Domain Model Architect with expertise in template pattern implementation | Task: Create VipBenefitTemplate entity following requirement 1.5, extending ValidationEntity patterns and integrating with existing VipBenefit model | Restrictions: Must follow domain model conventions, ensure template validation integrity, maintain entity relationship consistency | Success: VipBenefitTemplate entity is fully functional with validation, supports template operations, integrates seamlessly with VipBenefit_

- [x] 4. 实现VIP权益配置服务
  - File: src/Application/Analytics/Services/VipBenefitConfigurationService.cs
  - 创建VIP权益配置管理的应用服务
  - 实现配置CRUD、批量操作、模板管理功能
  - Purpose: 提供VIP权益配置的业务逻辑层
  - _Leverage: src/Application/Common/IApplicationService.cs, src/Application/Auth/UserApplicationService.cs_
  - _Requirements: 1.1, 1.2, 1.5_
  - _Prompt: Role: Application Service Developer with expertise in .NET Core and business logic implementation | Task: Implement comprehensive VIP benefit configuration service following requirements 1.1, 1.2, and 1.5, leveraging existing application service patterns and user service integration | Restrictions: Must follow existing service patterns, implement proper transaction management, ensure data validation at service level | Success: All VIP configuration operations work correctly, service handles transactions properly, integrates with existing services seamlessly_

- [x] 5. 扩展VIP分析服务
  - File: src/Application/Analytics/Services/VipAnalyticsService.cs (create new)
  - 实现VIP转化率、留存率、收入分析功能
  - 添加分析数据导出和报告生成
  - Purpose: 提供VIP分析数据的业务服务
  - _Leverage: src/Application/Analytics/Services/AnalyticsService.cs, src/Domain/Repositories/IVipSubscriptionRepository.cs_
  - _Requirements: 2.1, 2.2_
  - _Prompt: Role: Analytics Developer with expertise in data analysis and reporting systems | Task: Create comprehensive VIP analytics service following requirements 2.1 and 2.2, leveraging existing analytics patterns and VIP subscription data | Restrictions: Must follow existing analytics service patterns, ensure data accuracy and performance, maintain analytical integrity | Success: All VIP analytics calculations are accurate, reports generate correctly, service performs well with large datasets_

- [x] 6. 创建VIP权益缓存服务
  - File: src/Infrastructure/Cache/VipBenefitCacheService.cs
  - 实现VIP权益配置的缓存管理
  - 支持缓存刷新、失效和一致性保证
  - Purpose: 提高VIP权益验证性能
  - _Leverage: src/Infrastructure/Cache/MemoryCacheService.cs, src/Domain/Services/Cache/ICacheService.cs_
  - _Requirements: 4.1, 4.4_
  - _Prompt: Role: Infrastructure Developer specializing in caching strategies and .NET Core | Task: Implement VIP benefit caching service following requirements 4.1 and 4.4, leveraging existing cache service patterns and ensuring high-performance benefit validation | Restrictions: Must maintain cache consistency, follow existing caching patterns, ensure thread safety | Success: VIP benefit validation performs under 100ms, cache consistency maintained, integrates with existing cache infrastructure_

- [x] 7. 扩展VIP控制器添加配置管理端点
  - File: src/GodApi.Api/Controllers/VipController.cs (modify existing)
  - 添加VIP权益配置管理的API端点
  - 实现配置CRUD操作和分析数据端点
  - Purpose: 提供VIP配置管理的HTTP API
  - _Leverage: src/GodApi.Api/Controllers/VipController.cs, src/Application/Responses/ApiResult.cs_
  - _Requirements: 1.1, 1.2, 2.1_
  - _Prompt: Role: Web API Developer with expertise in ASP.NET Core and RESTful design | Task: Extend existing VipController with configuration management endpoints following requirements 1.1, 1.2, and 2.1, maintaining existing API patterns and response structures | Restrictions: Must maintain existing API compatibility, follow RESTful conventions, ensure proper authorization | Success: All new API endpoints work correctly, maintain existing functionality, follow project API standards_

- [x] 8. 创建VIP配置管理请求/响应对象
  - File: src/GodApi.Api/Models/Requests/VipConfig/VipBenefitConfigRequestVo.cs
  - File: src/GodApi.Api/Models/Responses/VipConfig/VipBenefitConfigResponseVo.cs
  - 定义VIP配置管理的请求和响应数据结构
  - Purpose: 标准化VIP配置API的输入输出格式
  - _Leverage: src/GodApi.Api/Models/Requests/BaseRequestVo.cs, src/GodApi.Api/Controllers/VipController.cs_
  - _Requirements: 1.1, 1.5_
  - _Prompt: Role: API Model Designer with expertise in request/response pattern design | Task: Create comprehensive VIP configuration request and response models following requirements 1.1 and 1.5, leveraging existing VO patterns and VIP controller structures | Restrictions: Must follow existing VO naming conventions, ensure proper validation attributes, maintain API contract consistency | Success: All VIP configuration VOs are properly structured, validation works correctly, API contracts are well-defined_

- [x] 9. 添加VIP权益数据库配置
  - File: src/Infrastructure/Data/EntityConfigurations/Access/VipBenefitTemplateConfiguration.cs
  - File: src/Infrastructure/Data/GodApiDbContext.cs (modify existing)
  - 配置VIP权益模板实体的数据库映射
  - Purpose: 确保新实体正确映射到数据库
  - _Leverage: src/Infrastructure/Data/EntityConfigurations/VipSubscriptionConfiguration.cs, src/Infrastructure/Data/GodApiDbContext.cs_
  - _Requirements: 1.5_
  - _Prompt: Role: Database Developer with expertise in Entity Framework Core configuration | Task: Configure VipBenefitTemplate entity mapping following requirement 1.5, leveraging existing VIP entity configurations and DbContext patterns | Restrictions: Must follow existing EF configuration patterns, ensure proper relationships, maintain database consistency | Success: VipBenefitTemplate entity maps correctly to database, relationships work properly, migrations generate successfully_

- [x] 10. 创建VIP权益仓储接口和实现
  - File: src/Domain/Repositories/Access/IVipBenefitConfigRepository.cs
  - File: src/Infrastructure/Data/Repositories/VipBenefitConfigRepository.cs
  - 实现VIP权益配置的数据访问层
  - Purpose: 提供VIP权益配置的数据持久化功能
  - _Leverage: src/Domain/Repositories/IRepository.cs, src/Infrastructure/Data/Repositories/Repository.cs_
  - _Requirements: 1.1, 1.5_
  - _Prompt: Role: Repository Pattern Specialist with expertise in .NET Core data access | Task: Implement VIP benefit configuration repository following requirements 1.1 and 1.5, extending existing repository patterns and base repository functionality | Restrictions: Must follow existing repository patterns, implement proper LINQ queries, ensure data consistency | Success: Repository supports all required VIP configuration operations, follows existing patterns, data access is efficient and reliable_

- [x] 11. 创建数据库迁移脚本
  - File: src/Infrastructure/Migrations/AddVipBenefitConfigurationTables.cs
  - 生成VIP权益配置功能的数据库迁移
  - 确保数据库架构正确更新
  - Purpose: 部署VIP权益配置功能所需的数据库变更
  - _Leverage: existing migration patterns in src/Infrastructure/Migrations/_
  - _Requirements: 1.5_
  - _Prompt: Role: Database Migration Specialist with expertise in Entity Framework migrations | Task: Create comprehensive database migration for VIP benefit configuration features following requirement 1.5, using existing migration patterns and ensuring data integrity | Restrictions: Must follow existing migration conventions, ensure reversible migrations, test migration safety | Success: Migration creates all required tables and indexes, reversible migration works correctly, no data loss during deployment_

- [x] 12. 创建VIP配置管理前端服务
  - File: frontend/src/services/vipConfigService.ts
  - 实现VIP权益配置的前端API调用服务
  - 添加类型定义和错误处理
  - Purpose: 为前端提供VIP配置管理的数据访问
  - _Leverage: frontend/src/services/api.ts, frontend/src/types/index.ts_
  - _Requirements: 3.1, 3.2_
  - _Prompt: Role: Frontend API Developer with expertise in TypeScript and service layer design | Task: Create comprehensive VIP configuration frontend service following requirements 3.1 and 3.2, leveraging existing API service patterns and type definitions | Restrictions: Must follow existing service patterns, implement proper error handling, maintain type safety | Success: All VIP configuration API calls work correctly, proper TypeScript types defined, error handling is robust_

- [x] 13. 创建VIP配置管理界面组件
  - File: frontend/src/components/admin/VipBenefitConfig.tsx
  - 实现VIP权益配置的管理界面
  - 添加配置表单、列表展示和批量操作
  - Purpose: 为管理员提供VIP权益配置界面
  - _Leverage: frontend/src/components/ui/, frontend/src/components/admin/_
  - _Requirements: 3.1, 3.2_
  - _Prompt: Role: React Developer specializing in admin interfaces and form handling | Task: Create comprehensive VIP benefit configuration interface following requirements 3.1 and 3.2, leveraging existing UI components and admin interface patterns | Restrictions: Must use existing UI component library, follow admin interface patterns, ensure accessibility | Success: VIP configuration interface is intuitive and fully functional, follows existing design patterns, provides good user experience_

- [x] 14. 扩展VIP用户仪表盘
  - File: frontend/src/pages/admin/Dashboard.tsx (modify existing)
  - 添加VIP权益使用情况和分析图表
  - 集成VIP分析数据展示
  - Purpose: 为用户展示VIP权益使用状态
  - _Leverage: frontend/src/components/Dashboard/, frontend/src/services/analyticsService.ts_
  - _Requirements: 3.3_
  - _Prompt: Role: Dashboard Developer with expertise in data visualization and React | Task: Extend user dashboard with VIP benefit usage display following requirement 3.3, leveraging existing dashboard components and analytics service integration | Restrictions: Must maintain existing dashboard functionality, use consistent visualization patterns, ensure performance | Success: VIP benefit information displays correctly in dashboard, integrates seamlessly with existing components, provides clear user value proposition_

- [x] 15. 添加VIP权益配置到依赖注入
  - File: src/Infrastructure/Extensions/ServiceCollectionExtensions.cs (modify existing)
  - 注册新的VIP服务到依赖注入容器
  - 配置服务生命周期和依赖关系
  - Purpose: 确保新服务正确集成到DI容器
  - _Leverage: existing DI configuration in src/Infrastructure/Extensions/ServiceCollectionExtensions.cs_
  - _Requirements: 1.1, 2.1_
  - _Prompt: Role: .NET Core Dependency Injection Expert with expertise in service configuration | Task: Register new VIP services in DI container following requirements 1.1 and 2.1, leveraging existing service registration patterns and ensuring proper service lifetimes | Restrictions: Must follow existing DI patterns, avoid circular dependencies, ensure proper service scoping | Success: All new VIP services are properly registered and resolvable, dependencies work correctly, service lifetimes are appropriate_

- [x] 16. 创建VIP权益配置集成测试
  - File: tests/Integration/VipBenefitConfigurationTests.cs
  - 编写VIP权益配置功能的集成测试
  - 测试API端点和数据库操作
  - Purpose: 确保VIP配置功能端到端正常工作
  - _Leverage: existing test patterns in tests/Integration/, tests/Helpers/_
  - _Requirements: All_
  - _Prompt: Role: Integration Test Developer with expertise in ASP.NET Core testing and test frameworks | Task: Create comprehensive integration tests for VIP benefit configuration covering all requirements, leveraging existing test patterns and helpers | Restrictions: Must test real database operations, ensure test isolation, use existing test infrastructure | Success: All VIP configuration scenarios are tested, tests run reliably, integration points are validated_

- [x] 17. 更新前端路由和菜单
  - File: frontend/src/router/routes.tsx (modify existing)
  - File: frontend/src/router/menuUtils.ts (modify existing)
  - 添加VIP配置管理的路由和菜单项
  - Purpose: 集成VIP配置界面到应用导航
  - _Leverage: existing routing configuration in frontend/src/router/_
  - _Requirements: 3.1_
  - _Prompt: Role: Frontend Routing Specialist with expertise in React Router and navigation systems | Task: Integrate VIP configuration routes and menu items following requirement 3.1, leveraging existing routing patterns and menu configuration | Restrictions: Must follow existing routing conventions, maintain menu hierarchy, ensure proper access control | Success: VIP configuration pages are accessible through navigation, routing works correctly, menu integration follows existing patterns_

- [x] 18. 性能优化和缓存集成测试
  - File: tests/Performance/VipBenefitCachePerformanceTests.cs
  - 验证VIP权益验证性能达到100ms要求
  - 测试缓存一致性和并发性能
  - Purpose: 确保VIP系统满足性能要求
  - _Leverage: existing performance test patterns_
  - _Requirements: 4.1, 4.4_
  - _Prompt: Role: Performance Engineer with expertise in .NET performance testing and caching systems | Task: Create comprehensive performance tests for VIP benefit validation following requirements 4.1 and 4.4, ensuring 100ms response time and cache consistency | Restrictions: Must test realistic load scenarios, measure actual performance metrics, validate cache behavior | Success: VIP benefit validation consistently performs under 100ms, cache consistency maintained under load, concurrent access works correctly_

- [x] 19. 文档更新和API文档生成
  - File: docs/api/vip-configuration-api.md
  - 更新项目文档和API规范
  - 生成Swagger/OpenAPI文档
  - Purpose: 提供完整的VIP配置功能文档
  - _Leverage: existing documentation patterns in docs/_
  - _Requirements: All_
  - _Prompt: Role: Technical Writer with expertise in API documentation and Swagger/OpenAPI | Task: Create comprehensive documentation for VIP configuration features covering all requirements, leveraging existing documentation patterns and generating proper API specifications | Restrictions: Must follow existing documentation standards, ensure accuracy, maintain consistency with codebase | Success: All VIP configuration features are well documented, API documentation is complete and accurate, follows existing documentation patterns_

- [x] 20. 最终集成测试和部署验证
  - File: tests/E2E/VipConfigurationE2ETests.cs
  - 执行端到端测试验证完整功能
  - 验证部署脚本和配置
  - Purpose: 确保VIP配置功能可以成功部署和使用
  - _Leverage: existing E2E test infrastructure_
  - _Requirements: All_
  - _Prompt: Role: QA Engineer with expertise in end-to-end testing and deployment validation | Task: Execute comprehensive end-to-end tests for VIP configuration system covering all requirements, validating deployment readiness and user workflows | Restrictions: Must test complete user journeys, validate deployment scenarios, ensure production readiness | Success: All user workflows work correctly end-to-end, system is ready for production deployment, performance and reliability requirements are met_