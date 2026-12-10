using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Client.Data;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class PaymentDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(200, ErrorMessage = "Descrição deve possuir no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Extensions.NotEmptyGuid(ErrorMessage = "Loja é obrigatória.")]
    public Guid StoreId { get; set; }

    [Extensions.NotEmptyGuid(ErrorMessage = "Plano de contas é obrigatório.")]
    public Guid AccountChartRegisterId { get; set; }

    [Extensions.NotEmptyGuid(ErrorMessage = "Cliente é obrigatório.")]
    public Guid ClientId { get; set; }

    [Required(ErrorMessage = "Data de emissão é obrigatória.")]
    [DataType(DataType.Date, ErrorMessage = "Data de emissão inválida.")]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Data de vencimento é obrigatória.")]
    [DataType(DataType.Date, ErrorMessage = "Data de vencimento inválida.")]
    public DateTime DueDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Valor é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que zero.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Saldo restante não pode ser negativo.")]
    [DataType(DataType.Currency)]
    public decimal RemainingBalance { get; set; }

    [Required(ErrorMessage = "Situação é obrigatória.")]
    public DebtSituation Situation { get; set; } = DebtSituation.ABERTO;

    [Required(ErrorMessage = "Número do documento é obrigatório.")]
    [StringLength(100, ErrorMessage = "Número do documento deve possuir no máximo 100 caracteres.")]
    public string Document { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Observação deve possuir no máximo 500 caracteres.")]
    public string? Observation { get; set; }

    [Required(ErrorMessage = "Usuário criador é obrigatório.")]
    public int CreatedBy { get; set; }

    public ClientDTO? Client { 
        get; set
        {
            field = value;
            ClientId = value switch
            {
                null => Guid.Empty,
                var a => a.Id
            };
        } 
    }
    public AccountChartRegisterDTO? AccountChartRegister { 
        get; set
        {
            field = value;
            AccountChartRegisterId = value switch
            {
                null => Guid.Empty,
                var a => a.Id
            };
        } 
    }
    public StoreDTO? Store { 
        get; set
        {
            field = value;
            StoreId = value switch
            {
                null => Guid.Empty,
                var a => a.Id
            };
        } 
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Cross-field validation
        if (IssueDate != default && DueDate != default && DueDate < IssueDate)
        {
            yield return new ValidationResult(
                "Data de vencimento não pode ser anterior à data de emissão.",
                [nameof(DueDate), nameof(IssueDate)]
            );
        }

        // Validate that RemainingBalance doesn't exceed Amount when Situation is ABERTO
        if (Situation == DebtSituation.ABERTO && RemainingBalance > Amount)
        {
            yield return new ValidationResult(
                "Saldo restante não pode ser maior que o valor total para dívidas em aberto.",
                [nameof(RemainingBalance), nameof(Amount)]
            );
        }

        // Validate that RemainingBalance is zero when Situation is PAGO
        if (Situation == DebtSituation.LIQUIDADO && RemainingBalance != 0)
        {
            yield return new ValidationResult(
                "Saldo restante deve ser zero para dívidas pagas.",
                [nameof(RemainingBalance), nameof(Situation)]
            );
        }

        // Validate Document uniqueness per Supplier
    }
}

public static class PaymentMapper
{
    extension(Payment model)
    {
        public PaymentDTO ShallowModelToDTO()
        {
            if (model is null)
                return new PaymentDTO();

            return new PaymentDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                ClientId = model.ClientId,
                IssueDate = model.IssueDate,
                DueDate = model.DueDate,
                Amount = model.Amount,
                RemainingBalance = model.RemainingBalance,
                Situation = model.Situation,
                Document = model.DocumentNumber,
                Observation = model.Observation,
                AccountChartRegisterId = model.AccountChartRegisterId ?? Guid.Empty,
                StoreId = model.StoreId,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                Description = model.Description,
                CreatedBy = model.CreatedBy
            };
        }

        public PaymentDTO ModelToDTO()
        {
            if (model is null)
                return new PaymentDTO();

            var dto = model.ShallowModelToDTO();

            if (model.Client != null)
                dto.Client = Client.ToDTO(model.Client);

            if (model.AccountChartRegister != null)
                dto.AccountChartRegister = model.AccountChartRegister.ModelToDTO();

            if (model.Store != null)
                dto.Store = Store.ModelToDTO(model.Store);

            return dto;
        }
    }

    extension(PaymentDTO dto)
    {
        public Payment DTOToModel()
        {
            return new Payment
            {
                Id = dto.Id,
                ClientId = dto.ClientId,
                IssueDate = dto.IssueDate.ToUniversalTime(),
                DueDate = dto.DueDate.ToUniversalTime(),
                Amount = dto.Amount,
                RemainingBalance = dto.RemainingBalance,
                Situation = dto.Situation,
                DocumentNumber = dto.Document,
                Observation = dto.Observation,
                AccountChartRegisterId = dto.AccountChartRegisterId == Guid.Empty
                    ? null
                    : dto.AccountChartRegisterId,
                StoreId = dto.StoreId,
                Description = dto.Description,
                CreatedBy = dto.CreatedBy
            };
        }

        public Either<ValidationResult, Payment> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);

            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();
                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return dto.DTOToModel();
        }
    }
}

public class PaymentLiquidationDTO : IValidatableObject
{
    public List<Guid> PaymentIds { get; set; } = [];
    public Guid CurrentAccountId { get; set; }
    public decimal AmountToReceive { get; set; }
    public DateTime ReceiptDate { get; set; } = DateTime.UtcNow;
    
    // For validation context
    public decimal TotalSelectedForValidation { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentIds == null || PaymentIds.Count == 0)
        {
            yield return new ValidationResult(
                "Selecione ao menos uma conta.",
                new[] { nameof(PaymentIds) });
        }

        if (AmountToReceive <= 0)
        {
            yield return new ValidationResult(
                "O valor deve ser maior que zero.",
                new[] { nameof(AmountToReceive) });
        }

        if (AmountToReceive > TotalSelectedForValidation)
        {
            yield return new ValidationResult(
                "Valor não pode exceder o total selecionado.",
                new[] { nameof(AmountToReceive) });
        }

        if (CurrentAccountId == Guid.Empty)
        {
            yield return new ValidationResult(
                "Selecione uma conta corrente.",
                new[] { nameof(CurrentAccountId) });
        }

        if (PaymentIds!.Distinct().Count() != PaymentIds!.Count)
        {
            yield return new ValidationResult(
                "A lista contém IDs duplicados.",
                new[] { nameof(PaymentIds) });
        }
    }
}