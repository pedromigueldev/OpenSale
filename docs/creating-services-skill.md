# Creating Services: Quick Reference Skill

## Quick Start: Creating a New Service

### Step 1: Create the Model
```csharp
// Model/YourEntity.cs
public class YourEntity : BaseModel, IBaseModel<YourEntityDTO, YourEntity>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    [ForeignKey("Related")] 
    public Guid? RelatedId { get; set; }
    public virtual Related? Related { get; set; }

    public static YourEntity DTOToModel(YourEntityDTO dto) => new() {
        Name = dto.Name,
        Description = dto.Description,
        RelatedId = dto.RelatedId
    };

    public static YourEntityDTO ModelToDTO(YourEntityModel model) => new() {
        Name = model.Name,
        Description = model.Description,
        RelatedId = model.RelatedId,
        // ... base properties
        Related = Related.ModelToDTO(model.Related)
    };

    public void SetFromDTO(YourEntityDTO dto) {
        Name = dto.Name;
        Description = dto.Description;
        RelatedId = dto.RelatedId;
    }
}
```

### Step 2: Create the DTO
```csharp
// DTO/YourEntityDTO.cs
public class YourEntityDTO : BaseDTO
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public Guid? RelatedId { get; set; }
    public virtual RelatedDTO? Related { get; set; }
}
```

### Step 3: Create the Service
```csharp
// Services/YourEntityService.cs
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
    // Implement all IService methods
}
```

## Service Method Templates

### Basic CRUD Template
```csharp
public async Task<Either<YourEntityDTO, Error>> CreateAsync(YourEntityDTO dto)
{
    try {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        
        // Validation
        if (await _context.YourEntity.AnyAsync(e => e.Name == dto.Name))
            return YourEntityError.AlreadyExists;

        var entity = YourEntity.DTOToModel(dto);
        _context.YourEntity.Add(entity);
        await _context.SaveChangesAsync();
        
        return dto;
    }
    catch (DbUpdateException ex) {
        Logger.LogError(ex, "Database error creating YourEntity: {dto}", dto);
        return Error.DataBaseError;
    }
    catch (Exception ex) {
        Logger.LogError(ex, "Error creating YourEntity: {dto}", dto);
        return Error.UnknownError;
    }
}
```

### Search Template
```csharp
// Basic search
entity = entity.Where(c =>
    c.ShortId.ToString().Contains(filter.Search) ||
    (c.Name != null && c.Name.Contains(filter.Search))
);

// Case-insensitive search
query = query.Where(c =>
    EF.Functions.ILike(c.Name, $"%{filter.Search}%")
);

// Multiple field search
entity = entity.Where(c =>
    c.ShortId.ToString().Contains(filter.Search) ||
    (c.Name != null && c.Name.Contains(filter.Search)) ||
    (c.Description != null && c.Description.Contains(filter.Search)) ||
    (c.Code != null && c.Code.Contains(filter.Search))
);
```

### Relationship Management Template
```csharp
// Many-to-many relationship update
entity.RelatedEntities.RemoveAll(e => !dto.RelatedEntities.Any(d => d.Id == e.Id));

foreach (var relatedDto in dto.RelatedEntities) {
    var existing = entity.RelatedEntities.FirstOrDefault(e => e.Id == relatedDto.Id);
    
    if (existing != null)
        existing.SetFromDTO(relatedDto);
    else {
        var relatedEntity = await _context.Related.FindAsync(relatedDto.Id);
        if (relatedEntity != null)
            entity.RelatedEntities.Add(relatedEntity);
    }
}
```

## Common Patterns by Scenario

### Simple Entity (No Relationships)
- Skip `.Include()` statements
- Use direct property mapping
- Basic uniqueness checks

### Complex Entity (Multiple Relationships)
```csharp
var entity = await _context.YourEntity
    .Include(p => p.Brand)
    .Include(p => p.Category)
    .Include(p => p.Suppliers)
        .ThenInclude(p => p.Supplier)
    .Include(p => p.Prices)
    .AsNoTracking()
    .FirstOrDefaultAsync(e => e.ShortId == id);
```

### Self-Referencing Entity
```csharp
// Handle parent/child relationships
if (dto.ParentId.HasValue) {
    var parent = await _context.YourEntity.FindAsync(dto.ParentId.Value);
    if (parent != null)
        entity.Parent = parent;
}
```

### Entity with Collections
```csharp
// Clear and rebuild collections
entity.Items.Clear();
foreach (var itemDto in dto.Items) {
    var item = await _context.Item.FindAsync(itemDto.Id);
    if (item != null)
        entity.Items.Add(item);
}
```

## Database Context Patterns

### Using Statements
```csharp
// Short-lived context (recommended)
await using var _context = await ContextFactory.CreateDbContextAsync();

// Long-lived context (for complex operations)
var _context = await ContextFactory.CreateDbContextAsync();
// ... perform multiple operations ...
```

### Include Patterns
```csharp
// Single level include
.Include(e => e.Related)

// Multiple levels (ThenInclude)
.Include(e => e.Related)
    .ThenInclude(r => r.ChildRelated)

// Multiple includes
.Include(e => e.Related1)
.Include(e => e.Related2)
.Include(e => e.Related3)
```

### Performance Optimization
```csharp
// For read-only operations
.AsNoTracking()

// For queries
.AsQueryable()

// For single results
.FirstOrDefaultAsync()
.FindAsync(id)
```

## Error Handling Patterns

### Domain-Specific Errors
```csharp
public static class YourEntityError
{
    public static readonly Error NotFound = new Error(
        "YourEntityError.NotFound", "Your entity not found");
    
    public static readonly Error DuplicateName = new Error(
        "YourEntityError.DuplicateName", "An entity with this name already exists");
    
    public static readonly Error InvalidOperation = new Error(
        "YourEntityError.InvalidOperation", "This operation is not allowed");
}
```

### Validation Patterns
```csharp
// Uniqueness check
if (await _context.YourEntity.AnyAsync(e => e.UniqueField == dto.UniqueField))
    return YourEntityError.DuplicateName;

// Conditional validation (only on update)
if (entity.UniqueField != dto.UniqueField && 
    await _context.YourEntity.AnyAsync(e => e.UniqueField == dto.UniqueField))
    return YourEntityError.DuplicateName;

// Cross-entity validation
if (dto.RelatedId.HasValue && 
    !await _context.Related.AnyAsync(r => r.Id == dto.RelatedId.Value))
    return YourEntityError.RelatedEntityNotFound;
```

## Logging Patterns

### Structured Logging
```csharp
// Error logging with context
Logger.LogError(ex, "Database error creating YourEntity: {dto}", dto);
Logger.LogError(ex, "Error updating YourEntity {id}", id);
Logger.LogError(ex, "Error retrieving YourEntity of id {id}", id);

// Information logging
Logger.LogInformation("Creating new YourEntity: {name}", dto.Name);
Logger.LogWarning("YourEntity {id} not found", id);
```

## Query Filter Patterns

### Foreign Key Filtering
```csharp
entity = filter.HasFK switch
{
    Filter<StoreDTO>(var Id) => entity.Where(p => p.StoreId == Id),
    Filter<CategoryDTO>(var Id) => entity.Where(p => p.CategoryId == Id),
    null => entity,
    _ => entity.Where((p) => false)
};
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

### Pagination
```csharp
return await entity
    .Select(c => YourEntity.ModelToDTO(c))
    .Skip(filter.Page - 1)
    .Take(filter.PageSize)
    .ToListAsync();
```

## Testing Your Service

### Unit Test Structure
```csharp
[Fact]
public async Task CreateAsync_ValidDto_ReturnsDto()
{
    // Arrange
    var service = new YourEntityService(contextFactory, logger);
    var dto = new YourEntityDTO { Name = "Test" };
    
    // Act
    var result = await service.CreateAsync(dto);
    
    // Assert
    Assert.True(result.IsLeft);
    // ... more assertions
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

## Quick Reference: Error Types

| Error Type | When to Use |
|------------|-------------|
| `Error.DataBaseError` | Database connection, constraint violations |
| `Error.UnknownError` | Unexpected exceptions |
| `YourEntityError.NotFound` | Entity doesn't exist |
| `YourEntityError.AlreadyExists` | Uniqueness constraint violation |
| `YourEntityError.InvalidOperation` | Business rule violation |

## Quick Reference: Context Usage

| Method | Best For |
|--------|----------|
| `FindAsync(id)` | Primary key lookup |
| `FirstOrDefaultAsync(predicate)` | Complex queries |
| `AnyAsync(predicate)` | Existence checks |
| `Include()` | Loading relationships |
| `AsNoTracking()` | Read-only operations |
| `AsQueryable()` | Building dynamic queries |

## Performance Tips

1. **Use `AsNoTracking()`** for read operations to improve performance
2. **Be selective with Includes** - only include what you need
3. **Use `FindAsync()`** for simple primary key lookups
4. **Filter at the database level** using `.Where()` instead of in-memory filtering
5. **Use pagination** to avoid loading large result sets
6. **Dispose context properly** with `await using`

## Common Gotchas

1. **Not using `await using`** - Can cause memory leaks
2. **Forgotten includes** - Will cause null reference exceptions
3. **Not checking for nulls** - Navigation properties can be null
4. **Using synchronous methods** - Always use async methods (`*Async)
5. **Not validating business rules** - Check for duplicates and constraints
6. **Poor error messages** - Provide clear, actionable error descriptions