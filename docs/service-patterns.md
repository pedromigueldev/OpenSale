# Service Implementation Patterns

## Overview

This document describes the standard patterns and conventions used in the OpenSale service layer for implementing CRUD operations, error handling, and business logic.

## Core Service Interface

All services implement the `IService<T>` interface where `T : BaseDTO`:

```csharp
public interface IService<T> where T : BaseDTO 
{
    Task<Either<IEnumerable<T>, Error>> GetAllAsync(QueryFilter filter);
    Task<Either<IQueryable<T>, Error>> GetQueryableAsync();
    Task<Either<IQueryable<T>, Error>> GetFilteredQueryableAsync(QueryFilter filter);
    Task<Either<T, Error>> GetByIdAsync(int id);
    Task<Either<T, Error>> CreateAsync(T dto);
    Task<Either<T, Error>> UpdateAsync(T dto);
    Task<Either<bool, Error>> DeleteAsync(T dto);
}
```

## Standard Service Structure

### 1. Constructor Pattern (Primary Constructor)

```csharp
public class ProductNameService(
    IDbContextFactory<ApiContext> ContextFactory, 
    ILogger<ProductNameService> Logger) : IService<ProductNameDTO>
{
    // Service implementation
}
```

**Required Dependencies:**
- `IDbContextFactory<ApiContext>` - Database context factory
- `ILogger<ProductNameService>` - Structured logging

### 2. Error Definition Pattern

Define domain-specific errors at the top of your service:

```csharp
public static class ProductNameError
{
    public static readonly Error NotFound = new Error(
        "ProductNameError.NotFound", "Entity not found");
    
    public static readonly Error AlreadyExists = new Error(
        "ProductNameError.AlreadyExists", "Entity already exists");
}
```

### 3. CreateAsync Pattern

```csharp
public async Task<Either<ProductNameDTO, Error>> CreateAsync(ProductNameDTO dto)
{
    try
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();

        // Check for duplicates
        if (await _context.ProductName.AnyAsync(e => e.UniqueField == dto.UniqueField))
            return ProductNameError.AlreadyExists;

        var entity = ProductName.DTOToModel(dto);
        
        // Handle relationships if needed
        if (dto.RelatedId.HasValue)
        {
            var related = await _context.Related.FindAsync(dto.RelatedId.Value);
            if (related != null)
                entity.Related = related;
        }

        _context.ProductName.Add(entity);
        await _context.SaveChangesAsync();
        
        return dto;
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error creating ProductName: {dto}", dto);
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error creating ProductName: {dto}", dto);
        return Error.UnknownError;
    }
}
```

### 4. GetByIdAsync Pattern

```csharp
public async Task<Either<ProductNameDTO, Error>> GetByIdAsync(int id)
{
    try
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        var entity = await _context.ProductName
            .Include(p => p.RelatedEntity1)
            .Include(p => p.RelatedEntity2)
            .Where(e => e.ShortId == id)
            .FirstOrDefaultAsync();

        if (entity is null)
            return ProductNameError.NotFound;

        return ProductName.ModelToDTO(entity);
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error retrieving ProductName {id}", id);
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error retrieving ProductName {id}", id);
        return Error.UnknownError;
    }
}
```

### 5. GetAllAsync Pattern

```csharp
public async Task<Either<IEnumerable<ProductNameDTO>, Error>> GetAllAsync(QueryFilter filter)
{
    try
    { 
        await using var _context = await ContextFactory.CreateDbContextAsync();
        var entity = _context.ProductName
            .Include(p => p.RelatedEntities)
            .AsNoTracking()
            .AsQueryable();

        // Search functionality
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            entity = entity.Where(c =>
                c.ShortId.ToString().Contains(filter.Search) ||
                (c.Name != null && c.Name.Contains(filter.Search)) ||
                (c.Description != null && c.Description.Contains(filter.Search))
            );
        }
        
        // Dynamic sorting
        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            var param = Expression.Parameter(typeof(ProductName), "x");
            var property = Expression.PropertyOrField(param, filter.SortBy);
            var selector = Expression.Lambda(property, param);

            string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(ProductName), property.Type);

            entity = (IQueryable<ProductName>)method.Invoke(null, [entity, selector])!;
        }

        // Foreign key filtering
        entity = filter.HasFK switch
        {
            Filter<RelatedDTO>(var Id) => entity.Where(p => p.RelatedId == Id),
            _ => entity
        };

        return await entity
            .Select(c => ProductName.ModelToDTO(c))
            .Skip(filter.Page - 1)
            .Take(filter.PageSize)
            .ToListAsync();
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error listing ProductName.");
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error retrieving all ProductName");
        return Error.UnknownError;
    }
}
```

### 6. GetFilteredQueryableAsync Pattern

```csharp
public async Task<Either<IQueryable<ProductNameDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
{
    try
    {
        var _context = await ContextFactory.CreateDbContextAsync();
        var query = _context.ProductName
            .Include(p => p.RelatedEntities)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(c =>
                c.ShortId.ToString().Contains(filter.Search) ||
                (c.Name != null && c.Name.Contains(filter.Search))
            );
        }
        
        return Left(query.Select(c => ProductName.ModelToDTO(c)));
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error returning queryable ProductName.");
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error retrieving all ProductName");
        return Error.UnknownError;
    }
}
```

### 7. UpdateAsync Pattern

```csharp
public async Task<Either<ProductNameDTO, Error>> UpdateAsync(ProductNameDTO dto)
{
    try
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        var entity = await _context.ProductName
            .Include(p => p.RelatedEntities)
            .FirstOrDefaultAsync(p => p.ShortId == dto.ShortId);

        if (entity == null)
            return ProductNameError.NotFound;

        // Check for duplicates if unique field changed
        if (await _context.ProductName.AnyAsync(e =>
            e.UniqueField == dto.UniqueField && e.Id != entity.Id))
        {
            return ProductNameError.AlreadyExists;
        }

        entity.SetFromDTO(dto);
        await _context.SaveChangesAsync();
        
        return ProductName.ModelToDTO(entity);
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error updating ProductName {dto}", dto);
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error updating ProductName {dto}", dto);
        return Error.UnknownError;
    }
}
```

### 8. DeleteAsync Pattern

```csharp
public async Task<Either<bool, Error>> DeleteAsync(ProductNameDTO dto)
{
    try
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        var entity = await _context.ProductName.FindAsync(dto.Id);
        if (entity == null)
            return ProductNameError.NotFound;

        _context.ProductName.Remove(entity);
        await _context.SaveChangesAsync();
        
        return true;
    }
    catch (DbUpdateException ex)
    {
        Logger.LogError(ex, "Database error deleting ProductName {dto}", dto);
        return Error.DataBaseError;
    }
    catch (Exception ex)
    {
        Logger.LogError(ex, "Error deleting ProductName {dto}", dto);
        return Error.UnknownError;
    }
}
```

## Model-DTO Mapping Patterns

### Model Implementation

All models should implement `IBaseModel<TDTO, TModel>`:

```csharp
public class ProductName : BaseModel, IBaseModel<ProductNameDTO, ProductName>
{
    public string Name { get; set; } = string.Empty;
    
    // Foreign key property
    [ForeignKey("Related")] 
    public Guid? RelatedId { get; set; }
    
    // Navigation property
    public virtual Related? Related
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                RelatedId = value.Id;
        }
    }

    // DTO to Model conversion
    public static ProductName DTOToModel(ProductNameDTO dto)
    {
        return new ProductName
        {
            Name = dto.Name,
            RelatedId = dto.RelatedId
        };
    }

    // Model to DTO conversion
    public static ProductNameDTO ModelToDTO(ProductName model)
    {
        if (model is null)
            return new ();
        
        return new ProductNameDTO
        {
            Name = model.Name,
            RelatedId = model.RelatedId,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            Related = Related.ModelToDTO(model.Related)
        };
    }

    // Update from DTO
    public void SetFromDTO(ProductNameDTO dto)
    {
        Name = dto.Name ?? string.Empty;
        RelatedId = dto.RelatedId;
    }
}
```

### DTO Implementation

```csharp
public class ProductNameDTO : BaseDTO
{
    [Required(ErrorMessage = "The 'Name' field is required.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 200 characters.")]
    public string Name { get; set; } = string.Empty;
    
    public Guid? RelatedId { get; set; }
    public virtual RelatedDTO? Related { get; set; }
}
```

## Advanced Patterns

### Collection Management in UpdateAsync

```csharp
public async Task<Either<ProductDTO, Error>> UpdateAsync(ProductDTO dto)
{
    // ... existing code ...
    
    // Remove items not in DTO
    entity.Items.RemoveAll(s => !dto.Items.Any(d => d.Id == s.Id));
    
    // Update existing and add new
    foreach (var dtoItem in dto.Items)
    {
        var existing = entity.Items.FirstOrDefault(s => s.Id == dtoItem.Id);
        
        if (existing != null)
            existing.SetFromDTO(dtoItem);
        else
            entity.Items.Add(Item.DTOToModel(dtoItem));
    }
    
    // ... save changes ...
}
```

### Case-Insensitive Search

```csharp
if (!string.IsNullOrWhiteSpace(filter.Search))
{
    query = query.Where(c =>
        EF.Functions.ILike(c.Name, $"%{filter.Search}%") ||
        EF.Functions.ILike(c.Description, $"%{filter.Search}%")
    );
}
```

### Custom Business Logic

```csharp
// Example from EncarteService - automatic status setting
if (encarte.StartDate.Date > DateTime.UtcNow.Date)
{
    encarte.EncarteStatus = Status.PENDING;
}
else
{
    encarte.EncarteStatus = Status.ACTIVE;
}
```

## Special Service Types

### Identity-Based Services

For services using ASP.NET Identity (like UserService):

```csharp
public class UserService(
    UserManager<IdentityUser> userManager,
    RoleManager<IdentityRole> roleManager,
    SignInManager<IdentityUser> signInManager,
    ILogger<UserService> logger) : IUserService
{
    // Identity-specific implementations
}
```

### Background Services

For scheduled/background tasks:

```csharp
public class EncarteInvocable(
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<EncarteInvocable> Logger) : IInvocable
{
    public async Task Invoke()
    {
        // Background task implementation
    }
}
```

## Error Handling Best Practices

1. **Always use specific error constants** for domain-specific errors
2. **Log all exceptions** with structured logging using `Logger.LogError`
3. **Return appropriate error types**: `Error.DataBaseError` for DB issues, `Error.UnknownError` for unexpected errors
4. **Use `Either<TSuccess, Error>`** for functional error handling
5. **Handle `DbUpdateException`** separately from general exceptions

## Testing Considerations

When writing services, consider:
- Database context disposal (use `await using`)
- Proper null checking for entity relationships
- Unique constraint validation
- Transaction management for complex operations
- Performance optimization with `AsNoTracking()` for read operations

## Common Mistakes to Avoid

1. **Not disposing DbContext properly** - Always use `await using`
2. **Missing includes** - Don't forget to include related entities when needed
3. **Not validating business rules** - Check for duplicates and other constraints
4. **Inefficient queries** - Use `AsNoTracking()` for read-only operations
5. **Poor error messages** - Provide clear, actionable error descriptions
6. **Missing null checks** - Always handle potential null values from relationships