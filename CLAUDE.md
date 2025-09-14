# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

GodApi is a full-stack web application built with .NET 9.0 and React 19.1.0, following Domain-Driven Design (DDD) architecture principles. The project implements a four-layer architecture pattern with clean separation of concerns.

**Key Technologies:**
- **Backend:** .NET 9.0, ASP.NET Core, Entity Framework Core 9.0.3
- **Frontend:** React 19.1.0, TypeScript 5.8.2, Vite 5.4.17, Ant Design 5.24.6
- **Database:** Multi-provider support (SQLite default, SQL Server, PostgreSQL, MySQL)
- **Architecture:** Domain-Driven Design (DDD) with CQRS patterns

... [previous content remains the same]

## VIP Benefits Configuration System

### System Overview

The VIP Benefits Configuration System is a flexible and extensible privilege management solution that supports multiple VIP benefit types. The system is built on a Domain-Driven Design (DDD) architecture, providing highly configurable benefit templates and fine-grained benefit management capabilities.

### Key Features

- Multi-dimensional VIP benefit types
- Dynamic benefit template management
- Fine-grained benefit configuration
- Time and condition-based control
- High-performance caching support

### Benefit Types

The system supports the following VIP benefit types:

1. **Custom Route Quota**: Allows creation and usage of custom routes
2. **Media Storage**: Provides additional media storage capacity
3. **API Call Frequency**: Increases API call limit
4. **Concurrent Connections**: Raises maximum concurrent connection limit
5. **Data Transfer Bandwidth**: Increases data transfer bandwidth limit
6. **Priority Support**: Provides higher request processing priority
7. **Advanced Feature Access**: Unlocks system advanced features
8. **Dedicated Support**: Offers dedicated technical support
9. **Data Backup**: Increases data backup quota
10. **Performance Monitoring**: Provides detailed performance monitoring reports

### Key Design Patterns

- **Aggregate Root Pattern**: Each VIP benefit managed as an independent aggregate root
- **Specification Pattern**: Strict validation through `Validate()` method
- **Template Method**: Supports benefit template copying and inheritance
- **State Pattern**: Manages benefit status through `IsActive` and `IsValidAt()`

### Configuration Process

1. Select benefit type
2. Configure basic information
3. Set benefit value and unit
4. Define validity period
5. Add optional advanced configuration
6. Set conditional expression (optional)

### Performance Optimization

- In-memory caching for benefit queries
- Supports horizontal scaling
- Asynchronous benefit calculation
- Multi-level caching strategy

### Documentation and Resources

- Detailed system architecture: `/docs/vip-benefits-system.md`
- API reference: `/docs/api/vip-configuration-api.md`

### Deployment Recommendations

```json
{
  "VipBenefits": {
    "CacheEnabled": true,
    "CacheDuration": "00:30:00",
    "DefaultTemplates": [
      "BasicStorageTemplate",
      "StandardApiTemplate"
    ]
  }
}
```

### Monitoring and Maintenance

- VIP benefit usage dashboard
- Real-time configuration change tracking
- Performance and resource usage reports

## Development Guidelines for VIP Benefits System

### Adding New Benefit Types

1. Update `VipBenefitType` enum in domain model
2. Create corresponding repository and service implementations
3. Add validation logic
4. Update frontend configuration UI
5. Write comprehensive unit and integration tests

### Best Practices

1. Use condition expressions for complex benefit rules
2. Leverage benefit templates
3. Regularly review and clean up expired benefits
4. Monitor benefit usage
5. Implement caching for performance optimization

### Security Considerations

- Strict input validation
- Comprehensive benefit configuration integrity checks
- Audit logging
- Fine-grained permission control

### Testing Strategy

- Unit tests for domain entities
- Integration tests for repository implementations
- API endpoint tests
- Benefit configuration scenario tests

### Performance Testing

- Concurrent benefit assignment
- Large-scale benefit template management
- Cache performance under high load

Refer to individual documentation for detailed implementation guidelines and API specifications.