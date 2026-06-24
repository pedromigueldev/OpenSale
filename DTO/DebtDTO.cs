using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class DebtDTO : BaseDTO, IValidatableObject
{
    public string Description = string.Empty;
    public Guid StoreId { get; set; } = Guid.Empty;
    public Guid AccountChartRegisterId { get; set; } = Guid.Empty;
    public Guid SupplierId { get; set; } = Guid.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal RemainingBalance { get; set; }
    public DebtSituation Situation { get; set; } = DebtSituation.ABERTO;

    [StringLength(100, ErrorMessage = "Número do documento deve possuir no máximo 100 caracteres.")]
    public string Document { get; set; } = "";
    public string? Observation { get; set; }
    public SupplierDTO? Supplier
    {
        get;
        set
        {
            field = value;
            SupplierId = value switch
            {
                null => Guid.Empty,
                var s => s.Id
            };
        }
    }
    public AccountChartRegisterDTO? AccountChartRegister
    {
        get;
        set
        {
            field = value;
            AccountChartRegisterId = value switch
            {
                null => Guid.Empty,
                var p => p.Id
            };
        }
    }

    public StoreDTO? Store
    {
        get;
        set
        {
            field = value;
            StoreId = value switch
            {
                null => Guid.Empty,
                var p => p.Id
            };
        }
    }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SupplierId == Guid.Empty)
            yield return new ValidationResult(
                "Fornecedor é obrigatório.",
                [nameof(SupplierId), nameof(Supplier)]
            );
        
        if (AccountChartRegisterId == Guid.Empty)
            yield return new ValidationResult(
                "Plano de contas é obrigatório.",
                [nameof(AccountChartRegisterId), nameof(AccountChartRegister)]
            );

        if (IssueDate == default)
            yield return new ValidationResult(
                "Data de emissão é obrigatória.",
                [nameof(IssueDate)]
            );

        if (DueDate == default)
            yield return new ValidationResult(
                "Data de vencimento é obrigatória.",
                [nameof(DueDate)]
            );

        if (IssueDate != default &&
            DueDate != default &&
            DueDate < IssueDate)
        {
            yield return new ValidationResult(
                "Data de vencimento não pode ser anterior à data de emissão.",
                [nameof(DueDate)]
            );
        }

        if (Amount <= 0)
            yield return new ValidationResult(
                "Valor deve ser maior que zero.",
                [nameof(Amount)]
            );

        if (RemainingBalance < 0)
            yield return new ValidationResult(
                "Saldo restante não pode ser negativo.",
                [nameof(RemainingBalance)]
            );

        if (string.IsNullOrWhiteSpace(Document))
            yield return new ValidationResult(
                "Número do documento é obrigatório.",
                [nameof(Document)]
            );
    }
}

public static class DebtMapper
{
    extension(Debt model)
    {
        public DebtDTO ShallowModelToDTO()
        {
            if (model is null)
                return new DebtDTO();

            return new DebtDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                SupplierId = model.SupplierId,
                IssueDate = model.IssueDate,
                DueDate = model.DueDate,
                Amount = model.Amount,
                RemainingBalance = model.RemainingBalance,
                Situation = model.Situation,
                Document = model.DocumentNumber,
                Observation = model.Observation,
                AccountChartRegisterId = model.AccountChartRegisterId ?? Guid.Empty,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                Description = model.Description
            };
        }

        public DebtDTO ModelToDTO()
        {
            if (model is null)
                return new DebtDTO();

            var dto = model.ShallowModelToDTO();

            if (model.Supplier != null)
                dto.Supplier = Supplier.ModelToDTO(model.Supplier);

            if (model.AccountChartRegister != null)
                dto.AccountChartRegister = model.AccountChartRegister.ModelToDTO();

            return dto;
        }
    }

    extension(DebtDTO dto)
    {
        public Debt DTOToModel()
        {
            return new Debt
            {
                SupplierId = dto.SupplierId,
                IssueDate = dto.IssueDate,
                DueDate = dto.DueDate,
                Amount = dto.Amount,
                RemainingBalance = dto.RemainingBalance,
                Situation = dto.Situation,
                DocumentNumber = dto.Document,
                Observation = dto.Observation,
                AccountChartRegisterId = dto.AccountChartRegisterId == Guid.Empty
                    ? null
                    : dto.AccountChartRegisterId,

                Description = dto.Description

            };
        }

        public Either<ValidationResult, Debt> ToDomain()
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
}