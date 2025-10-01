# Design Document

## Overview

The GitHub Git Authentication feature extends the existing GodApi authentication infrastructure to support multiple Git authentication methods. This implementation leverages the established OAuth provider pattern and authentication service architecture to provide secure, scalable Git integration capabilities.

The design follows the existing Domain-Driven Design (DDD) principles and four-layer architecture, integrating seamlessly with the current authentication, security, and access control systems.

## Steering Document Alignment

### Technical Standards (tech.md)

The design follows established DDD patterns and architectural conventions:
- **Domain Service Pattern**: Git authentication providers implement domain service interfaces
- **Repository Pattern**: Credential storage utilizes existing repository infrastructure
- **Service Layer Separation**: Clear separation between domain logic, application services, and API controllers
- **Dependency Injection**: Leverages existing ServiceCollectionExtensions for service registration

### Project Structure (structure.md)

The implementation follows the established four-layer architecture:
- **Domain Layer**: Authentication providers, credential entities, and domain services
- **Application Layer**: Git operation application services and DTOs
- **Infrastructure Layer**: Credential repositories, encryption services, and Git client implementations
- **API Layer**: Controllers, request/response models, and middleware integration

## Code Reuse Analysis

### Existing Components to Leverage

- **IOAuthProvider Interface**: Extended for GitHub App authentication token management
- **IAuthService**: Integrated for user authentication and permission validation
- **ICacheService**: Utilized for credential and token caching
- **IIpAccessControlService**: Applied to Git operations for IP-based restrictions
- **IRateLimitService**: Used for Git operation rate limiting
- **SecurityLoggingMiddleware**: Extended for Git authentication audit logging

### Integration Points

- **Authentication System**: Integrates with existing User and Role entities
- **Security Framework**: Utilizes existing IP access control and rate limiting infrastructure
- **Database Schema**: Extends existing authentication tables for credential storage
- **Caching Layer**: Leverages established caching patterns for performance optimization
- **Audit System**: Integrates with existing security logging and monitoring

## Architecture

The GitHub Git Authentication system follows a provider-based architecture with pluggable authentication methods. Each authentication provider implements a common interface while maintaining method-specific implementation details.

### Modular Design Principles

- **Single File Responsibility**: Each authentication provider is isolated in its own service class
- **Component Isolation**: Authentication methods are independently configurable and testable
- **Service Layer Separation**: Clear boundaries between credential management, Git operations, and API exposure
- **Utility Modularity**: Shared encryption, validation, and caching utilities are reusable across providers

```mermaid
graph TD
    A[Git API Controller] --> B[Git Auth Application Service]
    B --> C{Authentication Provider}
    C --> D[PAT Provider]
    C --> E[SSH Provider]
    C --> F[GitHub App Provider]

    D --> G[Credential Repository]
    E --> G
    F --> G

    B --> H[Git Client Service]
    H --> I[LibGit2Sharp Integration]

    B --> J[Access Control Integration]
    J --> K[IP Access Control Service]
    J --> L[Rate Limit Service]
    J --> M[VIP Service]

    G --> N[Encryption Service]
    G --> O[Cache Service]

    style C fill:#e1f5fe
    style J fill:#f3e5f5
    style G fill:#e8f5e8
```

## Components and Interfaces

### IGitAuthProvider Interface
- **Purpose:** Defines common contract for all Git authentication methods
- **Interfaces:** `AuthenticateAsync()`, `ValidateCredentialsAsync()`, `RefreshTokenAsync()`
- **Dependencies:** None (base abstraction)
- **Reuses:** Follows existing IOAuthProvider pattern

### PersonalAccessTokenProvider
- **Purpose:** Handles GitHub Personal Access Token authentication
- **Interfaces:** Implements IGitAuthProvider, manages PAT lifecycle
- **Dependencies:** ICredentialRepository, IEncryptionService, ICacheService
- **Reuses:** Existing caching and encryption infrastructure

### SshKeyProvider
- **Purpose:** Manages SSH key-based authentication for Git operations
- **Interfaces:** Implements IGitAuthProvider, handles SSH key operations
- **Dependencies:** ICredentialRepository, ISshAgentService, IFileSystemService
- **Reuses:** Existing security logging and audit patterns

### GitHubAppProvider
- **Purpose:** Provides GitHub App installation token management
- **Interfaces:** Implements IGitAuthProvider, extends IOAuthProvider patterns
- **Dependencies:** IOAuthService, ICredentialRepository, ICacheService
- **Reuses:** Existing OAuth infrastructure and token refresh mechanisms

### GitAuthApplicationService
- **Purpose:** Orchestrates Git operations with authentication
- **Interfaces:** Public API for Git operations, credential management
- **Dependencies:** IGitAuthProvider[], IAccessControlService, IAuditService
- **Reuses:** Existing access control and logging infrastructure

### GitCredentialRepository
- **Purpose:** Secure storage and retrieval of Git credentials
- **Interfaces:** CRUD operations for encrypted credentials
- **Dependencies:** GodApiDbContext, IEncryptionService
- **Reuses:** Existing repository base classes and Entity Framework patterns

## Data Models

### GitCredential Entity
```csharp
public class GitCredential : BaseEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string RepositoryUrl { get; set; }
    public GitAuthType AuthType { get; set; }
    public string EncryptedCredentialData { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public string Description { get; set; }
}
```

### GitAuthConfiguration Entity
```csharp
public class GitAuthConfiguration : BaseEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public GitAuthType PrimaryAuthType { get; set; }
    public string FallbackAuthTypes { get; set; } // JSON array
    public bool EnableAutoFallback { get; set; }
    public int MaxRetryAttempts { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### GitOperation Entity (Audit Log)
```csharp
public class GitOperation : BaseEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string RepositoryUrl { get; set; }
    public string Operation { get; set; } // clone, pull, push, etc.
    public GitAuthType AuthType { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; }
    public DateTime Timestamp { get; set; }
    public string IpAddress { get; set; }
    public TimeSpan Duration { get; set; }
}
```

## Error Handling

### Error Scenarios

1. **Invalid/Expired Credentials:**
   - **Handling:** Attempt credential refresh, fallback to alternative methods
   - **User Impact:** Clear error message with renewal guidance

2. **SSH Key Issues:**
   - **Handling:** Validate key format, check SSH agent availability
   - **User Impact:** Diagnostic information and setup instructions

3. **GitHub App Permission Insufficient:**
   - **Handling:** Check installation permissions, provide upgrade path
   - **User Impact:** Specific permission requirements and installation link

4. **Network/Connectivity Issues:**
   - **Handling:** Retry mechanism with exponential backoff
   - **User Impact:** Temporary failure message with retry indication

5. **Rate Limit Exceeded:**
   - **Handling:** Honor rate limit headers, implement queuing
   - **User Impact:** Clear wait time and limit information

## Testing Strategy

### Unit Testing
- Authentication provider implementations with mocked dependencies
- Credential encryption/decryption operations
- Token refresh and validation logic
- Error handling scenarios and edge cases

### Integration Testing
- End-to-end Git operations with real credential providers
- Database credential storage and retrieval operations
- Cache performance and invalidation scenarios
- OAuth integration for GitHub App authentication

### End-to-End Testing
- Complete user authentication flows for each method
- Multi-method configuration and fallback scenarios
- Integration with existing access control and audit systems
- Performance testing under concurrent operations