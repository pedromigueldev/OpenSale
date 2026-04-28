# Service Documentation Index

This directory contains comprehensive documentation for implementing services in the OpenSale application. The documentation covers service patterns, architecture, and best practices for building scalable, maintainable business logic.

## Documentation Files

### 📚 [Service Patterns Guide](./service-patterns.md)
**Comprehensive guide to service implementation patterns**

**When to use**: 
- You're implementing a new service from scratch
- You need to understand the standard patterns and conventions
- You want to learn about error handling, logging, and data access patterns
- You're working on complex services with relationships

**Contents**:
- Core service interface and structure
- Method implementation templates (CRUD operations)
- Error handling patterns
- Model-DTO mapping patterns
- Advanced patterns (collections, business logic)
- Testing considerations

### 🚀 [Creating Services Skill](./creating-services-skill.md)
**Practical skill guide for creating services**

**When to use**:
- You need step-by-step guidance for creating a service
- You want quick reference templates for common scenarios
- You're implementing specific features (search, relationships, validation)
- You need solutions to common implementation challenges

**Contents**:
- Quick start guide with step-by-step instructions
- Service method templates
- Common patterns by scenario
- Database context patterns
- Error handling and logging patterns
- Testing templates

### 🏗️ [Services Architecture Overview](./services-architecture-overview.md)
**High-level architecture and design principles**

**When to use**:
- You're new to the codebase and need architectural context
- You want to understand the design decisions and patterns
- You need to understand how components interact
- You're planning system improvements or refactoring

**Contents**:
- Architecture summary and core components
- Layer responsibilities and data flow
- Relationship management strategies
- Advanced features and extensibility points
- Performance optimization strategies
- Security considerations

### ⚡ [Service Quick Reference](./service-quick-reference.md)
**Cheat sheet for common operations and patterns**

**When to use**:
- You need quick answers while implementing services
- You want to look up syntax or method signatures
- You need reminders of best practices
- You're troubleshooting common issues

**Contents**:
- Implementation checklist
- Code templates for all components
- Quick command reference
- Common patterns and shortcuts
- Performance tips
- Common mistakes to avoid

## Quick Start Guide

### For New Developers
1. Start with [Services Architecture Overview](./services-architecture-overview.md) to understand the big picture
2. Read [Service Patterns Guide](./service-patterns.md) to learn standard patterns
3. Use [Creating Services Skill](./creating-services-skill.md) when implementing your first service
4. Reference [Service Quick Reference](./service-quick-reference.md) during daily development

### For Experienced Developers
1. Reference [Service Quick Reference](./service-quick-reference.md) for quick lookups
2. Consult [Service Patterns Guide](./service-patterns.md) for complex scenarios
3. Use [Creating Services Skill](./creating-services-skill.md) for specific implementation challenges

## Key Concepts

### Core Principles
- **Functional Error Handling**: Use `Either<TSuccess, Error>` for predictable error flows
- **Dependency Injection**: Constructor injection with `IDbContextFactory` and `ILogger`
- **Separation of Concerns**: Clear boundaries between Models, DTOs, and Services
- **Immutable Errors**: Use `sealed record Error` for compile-time safety

### Standard Patterns
- **BaseModel**: Abstract base class for all entities
- **BaseDTO**: Abstract base class for all DTOs
- **IService<T>**: Generic interface for all services
- **Domain Errors**: Service-specific error constants

### Data Access Patterns
- **DbContext Factory**: Thread-safe context creation
- **Async Operations**: All database operations are async
- **Explicit Includes**: Eager loading of relationships
- **AsNoTracking**: Read-only query optimization

## Common Scenarios

### Creating a Simple Service
1. Define Model implementing `IBaseModel<TDTO, TModel>`
2. Define DTO extending `BaseDTO`
3. Define service-specific errors
4. Implement `IService<T>` interface
5. Register service in DI container

### Creating a Complex Service
1. Follow simple service steps
2. Add relationship management
3. Implement collection synchronization
4. Add business logic validation
5. Consider transaction management

### Optimizing Performance
1. Use `AsNoTracking()` for read operations
2. Be selective with `Include()` statements
3. Implement proper pagination
4. Consider caching for reference data
5. Monitor query performance

## Error Handling Strategy

### Error Types
- `Error.DataBaseError`: Database-related issues
- `Error.UnknownError`: Unexpected exceptions
- `[Service]Error.NotFound`: Entity not found
- `[Service]Error.AlreadyExists`: Uniqueness violations
- Custom errors for business rules

### Error Handling Pattern
```csharp
try
{
    // Database operations
    return successResult;
}
catch (DbUpdateException ex)
{
    Logger.LogError(ex, "Database error: {operation}", operation);
    return Error.DataBaseError;
}
catch (Exception ex)
{
    Logger.LogError(ex, "Unexpected error: {operation}", operation);
    return Error.UnknownError;
}
```

## Testing Strategy

### Unit Tests
- Mock `IDbContextFactory<ApiContext>`
- Mock `ILogger<T>`
- Test business logic in isolation
- Verify error handling paths

### Integration Tests
- Use test database
- Test complete workflows
- Verify database operations
- Test error scenarios

## Best Practices

### Always Do
- Use `await using` for DbContext
- Implement all IService methods
- Handle DbUpdateException separately
- Log all errors with context
- Use domain-specific errors
- Validate business rules
- Include related entities when needed
- Use `AsNoTracking()` for read operations

### Never Do
- Forget to dispose DbContext
- Use synchronous database methods
- Ignore null checks on navigation properties
- Return generic errors for specific failures
- Skip validation for business rules
- Include unnecessary relationships
- Expose internal implementation details

## Additional Resources

### Related Documentation
- Entity Framework Core documentation
- LanguageExt documentation for functional patterns
- ASP.NET Core dependency injection
- C# primary constructors

### Code Examples
See existing service implementations:
- `Services/ProductService.cs` - Complex entity with multiple relationships
- `Services/ClientService.cs` - Simple entity implementation
- `Services/EncarteService.cs` - Business logic and collection management
- `Services/UserService.cs` - Identity-based service

## Contributing

When adding new service patterns or updating documentation:
1. Maintain consistency with existing patterns
2. Provide clear examples
3. Include common pitfalls
4. Add testing guidance
5. Update this index

## Support

For questions or issues with service implementation:
1. Check the relevant documentation file
2. Review existing service implementations
3. Consult with senior developers
4. Document new patterns as they emerge

---

**Documentation Version**: 1.0  
**Last Updated**: 2026-04-24  
**Maintained By**: Development Team