# Create Model and DTO

This skill documents how to create Models and DTOs following the current design patterns in the OpenSale project.

## Architecture Overview

The project uses a layered architecture with clear separation between database entities (Models) and data transfer objects (DTOs):

- **Models** (`Model/*.cs`): Database entities with Entity Framework Core
- **DTOs** (`DTO/*.cs`): Data transfer objects with validation for API/frontend

## Base Classes

### IEntity Interface
Both Models and DTOs implement `IEntity` which defines:
- `Guid Id` - Primary key
- `DateTime CreatedAt` - Creation timestamp
- `DateTime UpdatedAt` - Last update timestamp

### BaseModel
All models inherit from `BaseModel` which adds:
- `int ShortId` - Short integer identifier
- `Status Status` - Entity status (enum)

### BaseDTO
All DTOs inherit from `BaseDTO` which includes IEntity properties.

## Model Creation Pattern

### Basic Structure

```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using OpenSale.DTO;
using OpenSale.Interfaces;

namespace OpenSale.Model;

public class YourEntity : BaseModel, IBaseModel<YourEntityDTO, YourEntity>
{
    // Foreign key ID
    [ForeignKey("RelatedEntity")]
    public Guid? RelatedEntityId { get; set; }

    // Navigation property with backing field
    public virtual RelatedEntity? RelatedEntity
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                RelatedEntityId = value.Id;
        }
    }

    // Simple properties
    public string Description { get; set; } = string.Empty;
    public decimal? SomeValue { get; set; }

    // Required static methods
    public static YourEntity DTOToModel(YourEntityDTO dto)
    {
        return new YourEntity
        {
            Description = dto.Description,
            SomeValue = dto.SomeValue,
            RelatedEntityId = dto.RelatedEntityId
        };
    }

    public static YourEntityDTO ModelToDTO(YourEntity model)
    {
        if (model is null)
            return new();

        return new YourEntityDTO
        {
            Description = model.Description,
            SomeValue = model.SomeValue,
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            ShortId = model.ShortId,
            UpdatedAt = model.UpdatedAt,
            RelatedEntityId = model.RelatedEntityId,
            RelatedEntity = RelatedEntity.ModelToDTO(model.RelatedEntity)
        };
    }

    public void SetFromDTO(YourEntityDTO dto)
    {
        Description = dto.Description ?? string.Empty;
        SomeValue = dto.SomeValue;
        RelatedEntityId = dto.RelatedEntityId;
    }
}
```

### Navigation Properties Pattern

Use this pattern for navigation properties to ensure ID synchronization:

```csharp
public virtual RelatedEntity? RelatedEntity
{
    get => field;
    set
    {
        field = value;
        if (value is not null)
            RelatedEntityId = value.Id;
    }
}
```

### Collections Pattern

For child collections, initialize with `[]`:

```csharp
public List<ChildEntity> Children { get; set; } = [];
```

## DTO Creation Pattern

### Basic Structure

```csharp
using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class YourEntityDTO : BaseDTO
{
    // Validation attributes
    [StringLength(200, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 200 caracteres.")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.", AllowEmptyStrings = false)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Valor' é obrigatório.")]
    public decimal? SomeValue { get; set; }

    // Foreign key
    [Required(ErrorMessage = "O campo 'Entidade Relacionada' é obrigatório.")]
    public Guid? RelatedEntityId { get; set; }

    // Navigation property with auto ID sync
    public virtual RelatedEntityDTO? RelatedEntity { get; set; }

    // Equality comparison (optional but recommended)
    public override bool Equals(object? obj) =>
        obj is YourEntityDTO other && Id == other.Id;

    public override int GetHashCode() =>
        Id.GetHashCode();
}
```

### Navigation Properties with Auto ID Sync

```csharp
public RelatedEntityDTO? RelatedEntity
{
    get => field;
    set
    {
        field = value;
        if (value is not null)
            RelatedEntityId = value.Id;
    }
}
```

### Validation Attributes

Common validation attributes:
- `[Required]` - Required field
- `[StringLength(min, max)]` - String length validation
- `[Range(min, max)]` - Numeric range validation
- `[RegularExpression]` - Pattern matching (e.g., phone, email)
- Custom attributes: `[NotEmptyGuid]`, `[DocumentValidator]`

### Custom Validation

For complex validation, implement `IValidatableObject`:

```csharp
using System.ComponentModel.DataAnnotations;

public class YourEntityDTO : BaseDTO, IValidatableObject
{
    public decimal MinValue { get; set; }
    public decimal MaxValue { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinValue > 0 && MaxValue > 0 && MinValue > MaxValue)
        {
            yield return new ValidationResult(
                "O valor mínimo não pode ser maior que o valor máximo.",
                [nameof(MinValue), nameof(MaxValue)]
            );
        }
    }
}
```

## Advanced Patterns

### Inheritance

For entities with shared properties, create intermediate base classes:

```csharp
// Model
public abstract class PersonBaseModel : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;

    public void SetBaseModelFromDTO<T>(T dto) where T : PersonBaseModelDTO
    {
        Name = dto.Name;
        Document = dto.Document;
        // ... map common fields
    }
}

public class Client : PersonBaseModel, IBaseModel<ClientDTO, Client>
{
    public string ClientSpecificField { get; set; }

    public static Client DTOToModel(ClientDTO dto)
    {
        var client = new Client { ClientSpecificField = dto.ClientSpecificField };
        client.SetBaseModelFromDTO(dto);
        return client;
    }
}
```

### Collections in DTO

```csharp
public List<ChildDTO> Children { get; set; } = [];
```

### Shallow DTO Conversion

For performance, create shallow DTO methods (exclude navigation properties):

```csharp
public static YourEntityDTO ShallowModelToDTO(YourEntity model)
{
    if (model is null)
        return new();

    return new YourEntityDTO
    {
        Id = model.Id,
        Description = model.Description,
        // Only scalar properties, no navigation properties
    };
}
```

## Key Principles

1. **Always inherit from base classes** - `BaseModel` for entities, `BaseDTO` for DTOs
2. **Implement IBaseModel** - Models must implement `IBaseModel<DTOType, ModelType>`
3. **Null safety** - Always check for null in `ModelToDTO()` and return `new()` if null
4. **ID synchronization** - Use the backing field pattern for navigation properties
5. **Validation** - Add validation attributes to DTOs, not Models
6. **Portuguese error messages** - All validation messages should be in Portuguese
7. **Initialize collections** - Use `= []` for collection properties
8. **Status property** - Models inherit `Status` from `BaseModel`

## File Locations

- Models: `Model/YourEntity.cs`
- DTOs: `DTO/YourEntityDTO.cs`

## Common Mistakes to Avoid

1. **Don't add validation to Models** - Validation belongs in DTOs
2. **Don't forget to map all properties** - Include all properties in DTOToModel/ModelToDTO
3. **Don't use empty Guid checks** - Use `Guid?` for optional foreign keys
4. **Don't forget null checks** - Always handle null navigation properties
5. **Don't skip SetFromDTO** - Implement this method for partial updates
