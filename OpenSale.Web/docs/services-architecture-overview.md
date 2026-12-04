# Services Architecture Overview

## Architecture Summary

The OpenSale service layer implements a clean architecture pattern with clear separation of concerns between data access, business logic, and API layers. The architecture follows functional programming principles using the LanguageExt library for error handling.

## Core Components

### 1. Base Abstractions

```
IEntity (Interface)
    ↓
BaseModel (Abstract Class)
    ↓
Domain Models (Product, StockLocation, etc.)
```

**BaseModel** provides common properties for all entities:
- `Id` (Guid) - Primary key
- `ShortId` (int) - Human-readable identifier
- `CreatedAt`, `UpdatedAt` (DateTime) - Audit timestamps
- `Status` (enum) - Entity lifecycle status

### 2. Data Transfer Objects

```
BaseDTO (Abstract Class)
    ↓
Domain DTOs (ProductDTO, StockLocationDTO, etc.)
```

**Purpose**: 
- Decouple API models from domain models
- Provide validation attributes
- Control data exposure to clients
- Support serialization/deserialization

### 3. Service Interface

```csharp
public interface IService<T> where T : BaseDTO
```

**Standard CRUD Operations**:
- `CreateAsync` - Insert new entities
- `GetByIdAsync` - Retrieve single entity by ShortId
- `GetAllAsync` - Retrieve paginated list with search/filter
- `GetFilteredQueryableAsync` - Return IQueryable for advanced filtering
- `GetQueryableAsync` - Return base IQueryable
- `UpdateAsync` - Modify existing entities
- `DeleteAsync` - Remove entities

### 4. Error Handling System

```csharp
public sealed record Error(string Code, string Description)
```

**Standard Errors**:
- `Error.None` - No error
- `Error.DataBaseError` - Database-related issues
- `Error.UnknownError` - Unexpected exceptions

**Domain-Specific Errors**:
- Defined per service (e.g., `ProductError.NotFound`)
- Provide clear, actionable error messages
- Use consistent naming: `[ServiceName]Error.[Reason]`

## Layer Responsibilities

### Model Layer (`Model/`)
**Responsibilities**:
- Define database schema
- Implement EF Core relationships
- Provide static mapping methods
- Enforce data integrity at domain level

**Key Patterns**:
- `IBaseModel<TDTO, TModel>` interface for mapping
- Static `DTOToModel` and `ModelToDTO` methods
- Instance `SetFromDTO` method for updates
- Navigation property management with automatic FK sync

### DTO Layer (`DTO/`)
**Responsibilities**:
- API contract definition
- Validation rules
- Client-side data representation
- Serialization control

**Key Patterns**:
- Validation attributes (`[Required]`, `[StringLength]`)
- Custom validation (`IValidatableObject`)
- Navigation properties with automatic ID syncing
- Computed properties for API convenience

### Service Layer (`Services/`)
**Responsibilities**:
- Business logic implementation
- Data access coordination
- Error handling and logging
- Transaction management

**Key Patterns**:
- Constructor dependency injection
- Functional error handling with `Either<TSuccess, Error>`
- Structured logging
- DbContext lifecycle management

## Data Flow

### Create Flow
```
Client Request
    ↓
API Controller (Validates DTO)
    ↓
Service.CreateAsync
    ↓
DTO → Model Conversion
    ↓
DbContext.AddAsync
    ↓
DbContext.SaveChangesAsync
    ↓
Model → DTO Conversion
    ↓
Client Response
```

### Query Flow
```
Client Request
    ↓
Service.GetXAsync
    ↓
DbContext with Includes
    ↓
Apply Filters/Search
    ↓
Apply Sorting
    ↓
Apply Pagination
    ↓
Model → DTO Conversion
    ↓
Client Response
```

### Update Flow
```
Client Request
    ↓
Service.UpdateAsync
    ↓
Fetch Existing Entity
    ↓
Validate Changes
    ↓
Apply Updates via SetFromDTO
    ↓
DbContext.SaveChangesAsync
    ↓
Updated Model → DTO
    ↓
Client Response
```

## Database Context Management

### Pattern: Factory Pattern
```csharp
IDbContextFactory<ApiContext> ContextFactory
```

**Benefits**:
- Thread-safe context creation
- Proper scope management
- Efficient connection pooling
- Support for parallel operations

### Lifecycle Management
```csharp
// Short-lived (recommended)
await using var _context = await ContextFactory.CreateDbContextAsync();
// Automatic disposal at end of scope

// Long-lived (complex operations)
var _context = await ContextFactory.CreateDbContextAsync();
// Manual disposal when complete
```

## Relationship Management

### One-to-Many
```csharp
// Parent
[ForeignKey("Child")]
public Guid? ChildId { get; set; }
public virtual Child? Child { get; set; }

// Navigation property syncs FK automatically
```

### Many-to-Many
```csharp
// Join entity management
entity.RelatedEntities.RemoveAll(e => !dto.RelatedEntities.Any(d => d.Id == e.Id));
foreach (var relatedDto in dto.RelatedEntities) {
    // Add or update related entities
}
```

### Self-Referencing
```csharp
// Parent/Child relationships
public Guid? ParentId { get; set; }
public virtual YourEntity? Parent { get; set; }
public virtual ICollection<YourEntity> Children { get; set; }
```

## Advanced Features

### Functional Error Handling
```csharp
// Using LanguageExt Either type
public async Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto)
{
    if (invalid)
        return ProductError.Invalid; // Left (Error)
    
    return dto; // Right (Success)
}

// Usage
var result = await service.CreateAsync(dto);
if (result.IsRight) {
    var productDto = result.RightToList()[0];
    // Handle success
} else {
    var error = result.LeftToList()[0];
    // Handle error
}
```

### Dynamic Query Building
```csharp
// Expression trees for dynamic sorting
var param = Expression.Parameter(typeof(TEntity), "x");
var property = Expression.PropertyOrField(param, sortBy);
var selector = Expression.Lambda(property, param);
var method = typeof(Queryable).GetMethods()
    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
    .MakeGenericMethod(typeof(TEntity), property.Type);
query = (IQueryable<TEntity>)method.Invoke(null, [query, selector])!;
```

### Advanced Filtering
```csharp
// Foreign key filtering via QueryFilter.HasFK
entity = filter.HasFK switch
{
    Filter<StoreDTO>(var Id) => entity.Where(p => p.StoreId == Id),
    Filter<CategoryDTO>(var Id) => entity.Where(p => p.CategoryId == Id),
    null => entity,
    _ => entity.Where((p) => false)
};
```

## Performance Optimization

### Query Optimization
```csharp
// Read-only queries
.AsNoTracking()

// Projection (select specific fields)
.Select(c => new { c.Id, c.Name })

// Eager loading
.Include(e => e.Related)
    .ThenInclude(r => r.ChildRelated)
```

### Caching Strategy
```csharp
// Reference data (rarely changes)
services.AddSingleton<ICacheService, CacheService>();

// Transactional data (changes frequently)
services.AddScoped<IService<T>, Service<T>>();
```

### Bulk Operations
```csharp
// For large updates, consider bulk operations
await _context.Database.ExecuteSqlAsync(
    "UPDATE YourEntity SET Status = {0} WHERE ...", status);
```

## Security Considerations

### Input Validation
- DTO validation attributes
- Business rule validation in services
- SQL injection prevention via parameterization

### Authorization
- Service-level authorization checks
- Resource ownership verification
- Audit logging for sensitive operations

### Data Protection
- Sensitive data filtering in DTOs
- Secure error messages (no internal details)
- Proper exception handling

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

### Test Data Management
- Seed data setup
- Transaction rollback after tests
- Isolated test data per test

## Monitoring and Observability

### Structured Logging
```csharp
Logger.LogInformation("Processing request for {EntityType} {Id}", typeof(T), id);
Logger.LogWarning("Entity {Id} not found", id);
Logger.LogError(ex, "Database error: {Message}", ex.Message);
```

### Performance Metrics
- Query execution time
- Database connection pool usage
- Memory usage patterns
- Error rates by type

## Extensibility Points

### Custom Service Patterns
```csharp
// Services with additional methods
public interface IProductService : IService<ProductDTO>
{
    Task<Either<IEnumerable<ProductDTO>, Error>> GetByCategoryAsync(int categoryId);
    Task<Either<decimal, Error>> CalculatePriceAsync(ProductDTO product);
}
```

### Background Services
```csharp
// Scheduled tasks
public class YourInvocable : IInvocable
{
    public async Task Invoke()
    {
        // Background processing
    }
}
```

### Event-Driven Architecture
```csharp
// Domain events (extensibility point)
public delegate Task<EntityChangedEventHandler<T>>(T entity);
public event EntityChangedEventHandler<Product>? OnProductChanged;
```

## Best Practices Summary

1. **Always use `await using`** for DbContext lifecycle
2. **Implement comprehensive error handling** with domain-specific errors
3. **Use structured logging** for debugging and monitoring
4. **Validate at multiple layers** (DTO, service, database)
5. **Optimize queries** with proper includes and projections
6. **Handle relationships carefully** to avoid orphaned records
7. **Use functional error handling** for predictable error flows
8. **Test both success and failure paths** comprehensively
9. **Monitor performance** of database operations
10. **Keep services focused** on single responsibility

## Common Service Implementations

### Simple Entity Service
- Basic CRUD operations
- Simple uniqueness checks
- Minimal relationships

### Complex Entity Service
- Multiple relationships
- Collection management
- Complex validation rules
- Business logic calculations

### Identity-Based Service
- ASP.NET Identity integration
- User/Role management
- Authentication/Authorization
- Password management

### Reporting/Query Service
- Read operations only
- Complex aggregations
- Performance optimization
- Caching strategies

This architecture provides a solid foundation for building scalable, maintainable business applications with clear separation of concerns and comprehensive error handling.