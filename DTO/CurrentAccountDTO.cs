using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;
public class CurrentAccountDTO : BaseDTO, IValidatableObject
{
    [StringLength(200, MinimumLength = 8, ErrorMessage = "Necessário um nome maior que 8 carácteres.")]
    public string Name { get; set; } = "";
    public CurrentAccountType Type { get; set; } = CurrentAccountType.CAIXA;
    public bool IsActive { get; set; } = true;
    public Guid StoreId { get; set; } = Guid.Empty;
    public Guid BankId { get; set; } = Guid.Empty;
    public string? Agency { get; set; }
    public string? Account { get; set; }
    public string? Operation { get; set; }

    [Required(ErrorMessage = "O campo 'Fator' é obrigatório.")]
    [Range(0.1, double.MaxValue, ErrorMessage = "O fator deve ser maior que 0.")]
    public decimal InitialBalance { get; set; }
    public StoreDTO? Store {
        get;
        set {
            field = value;
            if (value is not null) Bank = null;
            StoreId = value switch
            {
                null => Guid.Empty,
                var a => a.Id,
            };
        }
    }
    public BankDTO? Bank { 
        get;
        set {
            field = value;
            if (value is not null) Store = null;
            BankId = value switch
            {
                null => Guid.Empty,
                var a => a.Id,
            };
        }
    }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult("Nome é obrigatório", [nameof(Name)]);

        if (Type != CurrentAccountType.CAIXA && Type != CurrentAccountType.BANCARIA)
            yield return new ValidationResult("Tipo deve ser CAIXA ou BANCARIA", [nameof(Type)]);

        if (Type == CurrentAccountType.CAIXA)
        {
            if (StoreId == Guid.Empty)
                yield return new ValidationResult("Loja é obrigatória para contas do tipo CAIXA", [nameof(StoreId), nameof(Store)]);

            if (BankId != Guid.Empty)
                yield return new ValidationResult("Contas do tipo CAIXA não devem ter banco vinculado", [nameof(BankId), nameof(Bank)]);
        }

        if (Type == CurrentAccountType.BANCARIA)
        {
            if (BankId == Guid.Empty)
                yield return new ValidationResult("Banco é obrigatório para contas do tipo BANCARIA", [nameof(BankId), nameof(Bank)]);
        
            if (StoreId != Guid.Empty)
                yield return new ValidationResult("Contas do tipo BANCARIA não devem ter loja vinculada", [nameof(StoreId), nameof(Store)]);

            if (string.IsNullOrEmpty(Agency))
                yield return new ValidationResult("Contas bancarias devem ter agencia", [nameof(Agency)]);

            if (string.IsNullOrEmpty(Account))
                yield return new ValidationResult("Contas bancarias devem ter numero de conta", [nameof(Account)]);

            if (string.IsNullOrEmpty(Operation))
                yield return new ValidationResult("Contas bancarias devem ter operação", [nameof(Operation)]);
        }

        if (InitialBalance < 0)
            yield return new ValidationResult("Saldo inicial não pode ser negativo", [nameof(InitialBalance)]);
    }
}

public static class CurrentAccountMapper
{
    extension(CurrentAccount model)
    {
        public CurrentAccountDTO ShallowModelToDTO()
        {
            if (model is null)
                return new CurrentAccountDTO();

            return new CurrentAccountDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                Name = model.Name,
                Type = model.Type,
                IsActive = model.IsActive,
                StoreId = model.StoreId ?? Guid.Empty,
                BankId = model.BankId ?? Guid.Empty,
                Agency = model.Agency,
                Account = model.Account,
                Operation = model.Operation,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }
        public CurrentAccountDTO ModelToDTO()
        {
            if (model is null)
                return new CurrentAccountDTO();

            var dto = new CurrentAccountDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                Name = model.Name,
                Type = model.Type,
                IsActive = model.IsActive,
                StoreId = model.StoreId ?? Guid.Empty,
                BankId = model.BankId ?? Guid.Empty,
                Agency = model.Agency,
                Account = model.Account,
                Operation = model.Operation,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };

            // Include navigation properties if loaded
            if (model.Store != null)
                dto.Store = Store.ModelToDTO(model.Store);
            
            if (model.Bank != null)
                dto.Bank = model.Bank.ShallowModelToDTO();

            return dto;
        }
    }

    extension(CurrentAccountDTO dto)
    {
        public CurrentAccount DTOToModel()
        {
            var model = new CurrentAccount
            {
                Name = dto.Name,
                Type = dto.Type,
                IsActive = dto.IsActive
            };

            // Set type-specific fields
            if (dto.Type == CurrentAccountType.CAIXA)
            {
                model.StoreId = dto.StoreId;
            }
            else if (dto.Type == CurrentAccountType.BANCARIA)
            {
                model.BankId = dto.BankId;
                model.Agency = dto.Agency;
                model.Account = dto.Account;
                model.Operation = dto.Operation;
            }

            return model;
        }

        public Either<ValidationResult, CurrentAccount> ToDomain()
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

    public static CurrentAccountDTO CreateCashAccount(string name, Guid storeId, decimal initialBalance = 0)
    {
        return new CurrentAccountDTO
        {
            Name = name,
            Type = CurrentAccountType.CAIXA,
            StoreId = storeId,
            InitialBalance = initialBalance
        };
    }

    public static CurrentAccountDTO CreateBankAccount(
        string name, 
        Guid bankId, 
        decimal initialBalance = 0, 
        string? agency = null, 
        string? account = null, 
        string? operation = null)
    {
        return new CurrentAccountDTO
        {
            Name = name,
            Type = CurrentAccountType.BANCARIA,
            BankId = bankId,
            Agency = agency,
            Account = account,
            Operation = operation,
            InitialBalance = initialBalance
        };
    }
}