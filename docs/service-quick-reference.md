# Service Implementation Quick Reference

## Service Implementation Checklist

### ✅ Required Components

- [ ] Model class implementing `IBaseModel<TDTO, TModel>`
- [ ] DTO class extending `BaseDTO`
- [ ] Error constants class (`ServiceNameError`)
- [ ] Service class implementing `IService<T>`
- [ ] DbContext registration
- [ ] Service registration in DI container

### ✅ Required Methods

- [ ] `CreateAsync(T dto)`
- [ ] `GetByIdAsync(int id)`
- [ ] `GetAllAsync(QueryFilter filter)`
- [ ] `GetFilteredQueryableAsync(QueryFilter filter)`
- [ ] `GetQueryableAsync()`
- [ ] `UpdateAsync(T dto)`
- [ ] `DeleteAsync(T dto)`

## Code Templates

### Model Template
```csharp
public class YourEntity : BaseModel, IBaseModel<YourEntityDTO, YourEntity>
{
    // Properties
    public string Name { get; set; } = string.Empty;
    
    // Foreign key
    [ForeignKey("Related")] 
    public Guid? RelatedId { get; set; }
    public virtual Related? Related { get; set; }

    // Required methods
    public static YourEntity DTOToModel(YourEntityDTO dto) => new();
    public static YourEntityDTO ModelToDTO(YourEntity model) => new();
    public void SetFromDTO(YourEntityDTO dto) { }
}
```

### DTO Template
```csharp
public class YourEntityDTO : BaseDTO
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    public Guid? RelatedId { get; set; }
    public virtual RelatedDTO? Related { get; set; }
}
```

### Service Template
```csharp
public static class YourEntityError
{
    public static readonly Error NotFound = new Error(
        "YourEntityError.NotFound", "Entity not found");
    public static readonly Error AlreadyExists = new Error(
        "YourEntityError.AlreadyExists", "Entity already exists");
}

public class YourEntityService(
    IDbContextFactory<ApiContext> ContextFactory, 
    ILogger<YourEntityService> Logger) : IService<YourEntityDTO>
{
    // Implement IService methods
}
```

## Quick Command Reference

### DbContext Operations
```csharp
// Create context
await using var _context = await ContextFactory.CreateDbContextAsync();

// Add entity
_context.YourEntity.Add(entity);

// Update entity (change tracking is automatic)
entity.Property = value;

// Remove entity
_context.YourEntity.Remove(entity);

// Save changes
await _context.SaveChangesAsync();
```

### Query Operations
```csharp
// Find by primary key
var entity = await _context.YourEntity.FindAsync(id);

// Query with predicate
var entity = await _context.YourEntity
    .FirstOrDefaultAsync(e => e.ShortId == id);

// Include related entities
var entity = await _context.YourEntity
    .Include(e => e.Related)
    .FirstOrDefaultAsync(e => e.Id == id);

// Multiple includes
var entity = await _context.YourEntity
    .Include(e => e.Related1)
    .Include(e => e.Related2)
    .Include(e => e.Collection)
        .ThenInclude(c => c.Child)
    .FirstOrDefaultAsync(e => e.Id == id);
```

### LINQ Query Patterns
```csharp
// Where clause
query = query.Where(e => e.Name == "value");

// Case-insensitive search
query = query.Where(e => EF.Functions.ILike(e.Name, "%value%"));

// Multiple conditions
query = query.Where(e => 
    e.Name.Contains(search) || 
    e.Description.Contains(search));

// Ordering
query = query.OrderBy(e => e.Name);
query = query.OrderByDescending(e => e.CreatedAt);

// Pagination
var results = await query
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .ToListAsync();

// Projection
var results = await query
    .Select(e => new { e.Id, e.Name })
    .ToListAsync();
```

### Error Handling Pattern
```csharp
try
{
    // Database operations
    await using var _context = await ContextFactory.CreateDbContextAsync();
    // ... operations ...
    await _context.SaveChangesAsync();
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

## Common Patterns

### Uniqueness Validation
```csharp
// Create - check if exists
if (await _context.YourEntity.AnyAsync(e => e.UniqueField == dto.UniqueField))
    return YourEntityError.AlreadyExists;

// Update - check if changed and conflicts
if (entity.UniqueField != dto.UniqueField && 
    await _context.YourEntity.AnyAsync(e => e.UniqueField == dto.UniqueField))
    return YourEntityError.AlreadyExists;
```

### Relationship Management
```csharp
// One-to-many - update collection
entity.Items.RemoveAll(i => !dto.Items.Any(d => d.Id == i.Id));
foreach (var itemDto in dto.Items)
{
    var existing = entity.Items.FirstOrDefault(i => i.Id == itemDto.Id);
    if (existing != null)
        existing.SetFromDTO(itemDto);
    else
        entity.Items.Add(Item.DTOToModel(itemDto));
}

// Many-to-many - sync relationships
entity.Related.Clear();
foreach (var relatedDto in dto.Related)
{
    var related = await _context.Related.FindAsync(relatedDto.Id);
    if (related != null)
        entity.Related.Add(related);
}
```

### Search Implementation
```csharp
// Basic search
if (!string.IsNullOrWhiteSpace(filter.Search))
{
    entity = entity.Where(e =>
        e.ShortId.ToString().Contains(filter.Search) ||
        (e.Name != null && e.Name.Contains(filter.Search)) ||
        (e.Description != null && e.Description.Contains(filter.Search))
    );
}

// Case-insensitive search
if (!string.IsNullOrWhiteSpace(filter.Search))
{
    var search = filter.Search.Trim();
    query = query.Where(e =>
        EF.Functions.ILike(e.Name, $"%{search}%") ||
        EF.Functions.ILike(e.Description, $"%{search}%")
    );
}

// Search with GUID parsing
if (!string.IsNullOrWhiteSpace(filter.Search))
{
    var hasValidGuid = Guid.TryParse(filter.Search, out Guid guidId);
    entity = entity.Where(e =>
        e.ShortId.ToString().Contains(filter.Search) ||
        (e.Name != null && e.Name.Contains(filter.Search)) ||
        (hasValidGuid && e.SomeGuid == guidId)
    );
}
```

### Dynamic Sorting
```csharp
if (!string.IsNullOrWhiteSpace(filter.SortBy))
{
    var param = Expression.Parameter(typeof(YourEntity), "x");
    var property = Expression.PropertyOrField(param, filter.SortBy);
    var selector = Expression.Lambda(property, param);

    string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

    var method = typeof(Queryable).GetMethods()
        .First(m => m.Name == methodName && m.GetParameters().Length == 2)
        .MakeGenericMethod(typeof(YourEntity), property.Type);

    entity = (IQueryable<YourEntity>)method.Invoke(null, [entity, selector])!;
}
```

### Foreign Key Filtering
```csharp
entity = filter.HasFK switch
{
    Filter<RelatedDTO>(var Id) => entity.Where(e => e.RelatedId == Id),
    Filter<AnotherDTO>(var Id) => entity.Where(e => e.AnotherId == Id),
    null => entity,
    _ => entity.Where((e) => false)
};
```

## Performance Tips

### Optimization Commands
```csharp
// Read-only operations
.AsNoTracking()

// Query building
.AsQueryable()

// Efficient includes
.Include(e => e.Related)  // Good
.Include(e => e.Related).ThenInclude(r => r.Child)  // When needed

// Projection
.Select(e => new { e.Id, e.Name })  // Fetch only needed fields
```

### When to Use What
| Scenario | Method |
|----------|--------|
| Primary key lookup | `FindAsync(id)` |
| Simple query | `FirstOrDefaultAsync(predicate)` |
| Complex query | `Include().Where().FirstOrDefaultAsync()` |
| Read operations | Add `AsNoTracking()` |
| Large results | Use pagination |
| Dynamic queries | Build with `AsQueryable()` |

## Logging Templates

### Error Logging
```csharp
Logger.LogError(ex, "Database error creating {EntityType}: {dto}", typeof(T), dto);
Logger.LogError(ex, "Error updating {EntityType} {id}", typeof(T), id);
Logger.LogError(ex, "Error retrieving {EntityType} of id {id}", typeof(T), id);
```

### Information Logging
```csharp
Logger.LogInformation("Creating new {EntityType}: {name}", typeof(T), dto.Name);
Logger.LogInformation("Updated {EntityType} {id}", typeof(T), id);
Logger.LogInformation("Deleted {EntityType} {id}", typeof(T), id);
```

### Warning Logging
```csharp
Logger.LogWarning("{EntityType} {id} not found", typeof(T), id);
Logger.LogWarning("Duplicate {EntityType} detected: {name}", typeof(T), dto.Name);
```

## Common Mistakes to Avoid

### ❌ Don't Do This
```csharp
// Don't forget to dispose context
var _context = await ContextFactory.CreateDbContextAsync();
// Missing await using

// Don't use synchronous methods
var entity = _context.YourEntity.Find(id);  // ❌
var entity = await _context.YourEntity.FindAsync(id);  // ✅

// Don't forget includes
var entity = await _context.YourEntity.FindAsync(id);  // ❌ No includes
var entity = await _context.YourEntity.Include(e => e.Related).FirstOrDefaultAsync(e => e.Id == id);  // ✅

// Don't ignore null checks
if (entity.Related.Name == "test")  // ❌ Potential null reference
if (entity.Related?.Name == "test")  // ✅ Null-conditional
```

### ✅ Do This Instead
```csharp
// Always dispose context
await using var _context = await ContextFactory.CreateDbContextAsync();

// Always use async methods
var entity = await _context.YourEntity.FindAsync(id);

// Always include related entities when needed
var entity = await _context.YourEntity
    .Include(e => e.Related)
    .FirstOrDefaultAsync(e => e.Id == id);

// Always check for nulls
if (entity.Related != null && entity.Related.Name == "test")
```

## Validation Patterns

### DTO Validation
```csharp
public class YourEntityDTO : BaseDTO, IValidatableObject
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price < 0)
        {
            yield return new ValidationResult(
                "Price cannot be negative",
                [nameof(Price)]);
        }
    }
}
```

### Business Logic Validation
```csharp
// In service layer
if (dto.StartDate > dto.EndDate)
{
    return new Error("InvalidDateRange", "Start date must be before end date");
}

if (await _context.YourEntity.AnyAsync(e => e.Name == dto.Name))
{
    return YourEntityError.AlreadyExists;
}
```

## Testing Quick Reference

### Unit Test Structure
```csharp
[Fact]
public async Task CreateAsync_ValidDto_ReturnsSuccess()
{
    // Arrange
    var service = new YourEntityService(mockContextFactory.Object, mockLogger.Object);
    var dto = new YourEntityDTO { Name = "Test" };
    
    // Act
    var result = await service.CreateAsync(dto);
    
    // Assert
    Assert.True(result.IsRight);
}
```

### Integration Test Structure
```csharp
[Fact]
public async Task CreateAsync_ValidDto_SavesToDatabase()
{
    // Arrange
    await using var context = await contextFactory.CreateDbContextAsync();
    var service = new YourEntityService(contextFactory, logger);
    var dto = new YourEntityDTO { Name = "Test" };
    
    // Act
    var result = await service.CreateAsync(dto);
    
    // Assert
    var saved = await context.YourEntity.FirstOrDefaultAsync(e => e.Name == "Test");
    Assert.NotNull(saved);
}
```

## Common Service Operations

### Batch Operations
```csharp
// Update multiple entities
var entities = await _context.YourEntity
    .Where(e => dto.Ids.Contains(e.Id))
    .ToListAsync();

foreach (var entity in entities)
{
    entity.SetFromDTO(dto);
}

await _context.SaveChangesAsync();
```

### Conditional Updates
```csharp
// Update only if value provided
if (dto.Name != null)
    entity.Name = dto.Name;

if (dto.Price.HasValue && dto.Price.Value > 0)
    entity.Price = dto.Price.Value;

// Update foreign keys only if valid
if (dto.RelatedId.HasValue && dto.RelatedId.Value != Guid.Empty)
    entity.RelatedId = dto.RelatedId.Value;
```

### Soft Delete Pattern
```csharp
public async Task<Either<bool, Error>> DeleteAsync(YourEntityDTO dto)
{
    // Soft delete - update status
    var entity = await _context.YourEntity.FindAsync(dto.Id);
    if (entity == null)
        return YourEntityError.NotFound;
    
    entity.Status = Status.Inactive;
    entity.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
    
    return true;
}
```

## Quick Reference Summary

### Always Remember
1. Use `await using` for DbContext
2. Implement all IService methods
3. Handle DbUpdateException separately
4. Log all errors with context
5. Use domain-specific errors
6. Validate business rules
7. Include related entities when needed
8. Use `AsNoTracking()` for read operations
9. Test both success and failure paths
10. Dispose resources properly

### File Locations
- Models: `Model/YourEntity.cs`
- DTOs: `DTO/YourEntityDTO.cs`
- Services: `Services/YourEntityService.cs`
- Errors: Defined in service file

### Dependencies
- `IDbContextFactory<ApiContext>` - Database access
- `ILogger<T>` - Logging
- LanguageExt - `Either<TSuccess, Error>` for error handling