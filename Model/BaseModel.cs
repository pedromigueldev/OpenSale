
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using OpenSale.DTO;
using OpenSale.Interfaces;

namespace OpenSale.Model;

[Index(nameof(ShortId), IsUnique = true)]
[Index(nameof(Status), nameof(CreatedAt))]
public abstract class BaseModel : IEntity
{
    [Key]
    public Guid Id { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ShortId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Status Status { get; set; }
}

[Index(nameof(Status), nameof(CreatedAt))]
public abstract record BaseRecordModel : IEntity
{
    [Key]
    public Guid Id { get; set; }
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ShortId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Status Status { get; set; }
}

public interface IBaseModel<T, G> where T : BaseDTO where G : BaseModel
{
    public static abstract G DTOToModel(T dto);
    public static abstract T ModelToDTO(G model);
    public void SetFromDTO(T dto);
}
