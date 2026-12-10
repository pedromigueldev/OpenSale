# Skill: Model and DTO Generator from Requirements

```markdown
# Skill: Model and DTO Generator

## Description
This skill enables the automatic generation of complete Model and DTO (Data Transfer Object) classes based on business requirements. It analyzes provided specifications and creates fully functional C# code following established patterns, including validation attributes, mapping extensions, and factory methods.

## When to Use
Use this skill when:
- New entities need to be created from business requirements
- Existing entities need to be extended with new properties
- DTOs need to be created for existing models
- You need to convert requirements into code following project standards
- You want to maintain consistency across the codebase

## Input Format
The skill accepts requirements in the following format:
```
EntityName
Description: Brief description of the entity
Fields:
- field_name: data_type | Required/Optional | Validation rules | Description
- field_name: data_type | Required/Optional | Validation rules | Description
Relationships:
- EntityName: relation_type (One-to-One, One-to-Many, Many-to-One, Many-to-Many)
Special rules:
- Business rule 1
- Business rule 2
```

## Processing Steps

### 1. Analyze Requirements
- Extract entity name and description
- Parse all fields with their types and validations
- Identify relationships between entities
- Determine business rules and special requirements

### 2. Generate Model Class
- Create class with proper inheritance (BaseModel or BaseDTO)
- Add all properties with appropriate data types
- Apply database-specific attributes (Column, ForeignKey)
- Implement SetFromDTO method
- Configure navigation properties

### 3. Generate DTO Class
- Create DTO class with appropriate inheritance
- Add validation attributes (Required, StringLength, Range, RegularExpression)
- Implement IValidatableObject for custom validation
- Add factory methods for common scenarios

### 4. Generate Mapper Class
- Create extension methods for Model ↔ DTO conversion
- Implement ShallowModelToDTO and ModelToDTO methods
- Add DTOToModel and ToDomain methods
- Create factory methods for common instances

## Template Patterns

### Model Template
```csharp
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class [EntityName] : BaseModel
{
    [Column(TypeName = "text")] // or appropriate type
    public string [PropertyName] { get; set; } = "";
    
    // Properties with default values
    public [Type] [PropertyName] { get; set; } = [DefaultValue];
    
    // Foreign keys
    [ForeignKey(nameof([RelatedEntity]))]
    public int? [RelatedEntity]Id { get; set; }
    public virtual [RelatedEntity]? [RelatedEntity] { get; set; }
    
    // Navigation collections
    public virtual ICollection<[ChildEntity]>? [Children] { get; set; }
    
    public void SetFromDTO([EntityName]DTO dto)
    {
        // Map all properties
        [PropertyName] = dto.[PropertyName];
        // Handle relationships
        // Set UpdatedAt = DateTime.UtcNow;
    }
}
```

### DTO Template
```csharp
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class [EntityName]DTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "[Field] é obrigatório")]
    [StringLength(maxLength, MinimumLength = minLength, ErrorMessage = "Mensagem")]
    public string [PropertyName] { get; set; } = "";
    
    [Range(min, max, ErrorMessage = "Mensagem")]
    public [Type] [PropertyName] { get; set; } = [DefaultValue];
    
    // Navigation properties as DTOs
    public [RelatedDTO]? [RelatedEntity] { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Custom validation rules
        if (/* condition */)
            yield return new ValidationResult("Message", [nameof(Property)]);
    }
}
```

### Mapper Template
```csharp
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public static class [EntityName]Mapper
{
    extension([EntityName] model)
    {
        public [EntityName]DTO ShallowModelToDTO()
        {
            if (model is null)
                return new [EntityName]DTO();

            return new [EntityName]DTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                // Map all properties
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }

        public [EntityName]DTO ModelToDTO()
        {
            var dto = ShallowModelToDTO();
            
            // Include navigation properties if loaded
            if (model.[RelatedEntity] != null)
                dto.[RelatedEntity] = model.[RelatedEntity].ShallowModelToDTO();
            
            return dto;
        }
    }

    extension([EntityName]DTO dto)
    {
        public [EntityName] DTOToModel()
        {
            return new [EntityName]
            {
                // Map all properties
            };
        }

        public Either<ValidationResult, [EntityName]> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);
            
            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();
                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "", 
                    new[] { firstError.ErrorMessage ?? "" }
                );
            }

            return dto.DTOToModel();
        }
    }

    // Factory methods
    public static [EntityName]DTO Create[Scenario]()
    {
        return new [EntityName]DTO
        {
            // Set default values for scenario
        };
    }
}
```

## Field Type Mappings

| Requirement Type | C# Type | Database Type | Validation |
|-----------------|---------|---------------|------------|
| text, string | string | text, varchar(n) | StringLength |
| integer | int | int | Range |
| decimal, numeric | decimal | numeric(p,s) | Range |
| boolean | bool | bit | - |
| date, datetime | DateTime | datetime | - |
| enum | Enum | int, varchar | - |
| foreign key | int? | int | - |

## Validation Attribute Mapping

| Requirement | Attribute | Parameters |
|-------------|-----------|------------|
| Required | [Required] | ErrorMessage |
| Max length | [StringLength] | MaximumLength, MinimumLength |
| Range | [Range] | Minimum, Maximum |
| Format | [RegularExpression] | Pattern |
| Email | [EmailAddress] | - |
| Phone | [Phone] | - |
| Custom | IValidatableObject | Custom logic |

## Examples

### Input Example 1: Simple Entity
```
ProductCategory
Description: Product categories for classification
Fields:
- name: string | Required | Length 3-100 | Category name
- description: string | Optional | Length up to 500 | Category description
- is_active: boolean | Required | Default true | Active status
- parent_id: integer | Optional | Self-reference | Parent category
Relationships:
- Product: One-to-Many
```

### Input Example 2: Complex Entity
```
TaxConfiguration
Description: ICMS tax regime configuration
Fields:
- description: text | Required | 3-200 chars | Tax regime name
- table_a_exit: integer | Required | 0-9 | Exit table A
- table_a_entry: integer | Required | 0-9 | Entry table A
- tax_rate_exit: decimal | Required | 0-99% | Exit tax rate
- cfop_exit: string | Required | 4 digits | Exit CFOP code
- csosn_exit: string | Required | 2-4 chars | Exit CSOSN/CST
- reduction_exit: decimal | Required | 0-100% | Base reduction
Relationships:
- Product: One-to-Many
Special rules:
- At least one of tax_rate or csosn must be configured
- CFOP must be unique for entry and exit
```

## Output Generation

The skill generates the following files:
1. `[EntityName].cs` - Model class
2. `[EntityName]DTO.cs` - DTO class (includes mapper)
3. Optional: `I[EntityName]Service.cs` - Service interface
4. Optional: `[EntityName]Service.cs` - Service implementation

## Quality Checks

Before outputting code, verify:
- [ ] All required fields have [Required] attribute
- [ ] String fields have appropriate StringLength
- [ ] Numeric fields have Range validation
- [ ] Foreign keys are properly configured
- [ ] Navigation properties are virtual
- [ ] DTO has IValidatableObject if needed
- [ ] Mapper methods cover all properties
- [ ] Factory methods for common scenarios
- [ ] Proper error messages in Portuguese
- [ ] Consistent naming conventions

## Best Practices Applied

1. **Validation**: Always validate data at both model and DTO level
2. **Immutability**: Use readonly/init where appropriate
3. **Null Safety**: Use nullable types appropriately
4. **Performance**: Use shallow vs deep mapping appropriately
5. **Consistency**: Follow project naming conventions
6. **Documentation**: Include XML comments for public APIs
7. **Separation**: Keep models and DTOs separate
8. **Testing**: Include validation test scenarios

## Common Patterns Recognized

### Self-Referencing
```csharp
[ForeignKey(nameof(Parent))]
public int? ParentId { get; set; }
public virtual [Entity]? Parent { get; set; }
public virtual ICollection<[Entity]>? Children { get; set; }
```

### Enum Handling
```csharp
public enum [Entity]Type
{
    [Description("Value 1")]
    VALUE1,
    [Description("Value 2")]
    VALUE2
}
```

### Soft Delete
```csharp
public bool IsActive { get; set; } = true;
public DateTime? DeletedAt { get; set; }
```

### Audit Fields
```csharp
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
public string? CreatedBy { get; set; }
public string? UpdatedBy { get; set; }
```

## Error Handling Patterns

```csharp
public Either<ValidationResult, T> ToDomain()
{
    // Validate and return Either
}

public void SetFromDTO(TDTO dto)
{
    // Update only allowed fields
    // Set audit fields
}
```

## Usage Tips

1. **Start with simple entities** to understand the pattern
2. **Identify relationships** early to plan navigation properties
3. **Group related fields** for better organization
4. **Use factory methods** for common scenarios
5. **Always include audit fields** (CreatedAt, UpdatedAt)
6. **Think about validation** from both UI and API perspectives
7. **Consider performance** when mapping collections

## Extension Scenarios

### Adding to Existing Entity
```
Add to User:
Fields:
- phone: string | Optional | 10-15 digits
- department_id: integer | Required | Foreign key to Department
- birth_date: date | Optional
```

### Creating Lookup Entity
```
PaymentMethod
Description: Available payment methods
Fields:
- code: string | Required | 2-10 chars | Unique code
- name: string | Required | 3-100 chars | Display name
- is_active: boolean | Required | Default true
- requires_approval: boolean | Required | Default false
```