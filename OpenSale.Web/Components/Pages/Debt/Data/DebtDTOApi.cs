using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public record DebtDTOApi(
    [NotEmptyGuid]
    Guid Id,
    [Required] [StringLength(200)]
    string Description,

    [NotEmptyGuid]
    Guid StoreId,
    Guid? AccountChartRegisterId,

    [NotEmptyGuid]
    Guid SupplierId,

    [Required] [DataType(DataType.Date)]
    DateTime IssueDate,

    [Required]
    [DataType(DataType.Date)]
    DateTime DueDate,

    [Required] [Range(0.01, double.MaxValue)] [DataType(DataType.Currency)]
    decimal Amount,

    [Range(0, double.MaxValue)] [DataType(DataType.Currency)]
    decimal RemainingBalance,

    [Required]
    DebtSituation Situation,

    [Required] [StringLength(100)]
    string Document,

    [StringLength(500)]
    string? Observation,

    [Required]
    int CreatedBy
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        return DebtDTO.Validation(this.ToDomainDTO());
    }
}

public static class DebtsApiMapper {
    extension (DebtDTOApi api)
    {
        public DebtDTO ToDomainDTO ()
        {
            return new ()
            {
                Id = api.Id,
                AccountChartRegisterId = api.AccountChartRegisterId,
                Amount = api.Amount,
                Description = api.Description,
                Document = api.Document,
                DueDate = api.DueDate,
                IssueDate = api.IssueDate,
                Observation = api.Observation,
                RemainingBalance = api.RemainingBalance,
                Situation = api.Situation,
                SupplierId = api.SupplierId,
                StoreId = api.StoreId,
                CreatedBy = api.CreatedBy
            };
        }
    }

    extension (DebtDTO SupplierDTO)
    {
         public DebtDTOApi ToApiDTO () => new (
            Id: SupplierDTO.Id,
            AccountChartRegisterId: SupplierDTO.AccountChartRegisterId,
            Amount: SupplierDTO.Amount,
            Description: SupplierDTO.Description,
            Document: SupplierDTO.Document,
            DueDate: SupplierDTO.DueDate,
            IssueDate: SupplierDTO.IssueDate,
            Observation: SupplierDTO.Observation,
            RemainingBalance: SupplierDTO.RemainingBalance,
            Situation: SupplierDTO.Situation,
            SupplierId: SupplierDTO.SupplierId,
            StoreId: SupplierDTO.StoreId,
            CreatedBy: SupplierDTO.CreatedBy
         );
    }
}