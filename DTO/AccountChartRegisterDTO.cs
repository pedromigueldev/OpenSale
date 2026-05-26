using System.ComponentModel.DataAnnotations;
using LanguageExt;
using LanguageExt.UnsafeValueAccess;
using OpenSale.Model;

namespace OpenSale.DTO;

public class AccountChartRegisterDTO : BaseDTO, IValidatableObject
{
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public AccountChartRegisterLevel Level { get; set; }
    public Guid? ParentId { get; set; }
    public bool AcceptDirectLaunch { get; set; }
    public AccountChartRegisterType? Nature { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<AccountChartRegisterDTO> AccountChartRegisters { get; set; } = [];
    public IEnumerable<AccountChartRegisterDTO> ChildSubgroups => AccountChartRegisters.Where(e => e.Level == AccountChartRegisterLevel.Subgroup);
    public IEnumerable<AccountChartRegisterDTO> ChildAccounts => AccountChartRegisters.Where(e => e.Level == AccountChartRegisterLevel.Account);
    public IEnumerable<AccountChartRegisterDTO> ChildGroups => AccountChartRegisters.Where(e => e.Level == AccountChartRegisterLevel.Group);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Level == AccountChartRegisterLevel.Account)
            AcceptDirectLaunch = true;
        
        if (AcceptDirectLaunch && Nature is null)
            yield return new ValidationResult(
                "Natureza é obrigatória quando AceitaLançamento for verdadeiro",
                new[] { nameof(Nature) });
        
        if ((Level == AccountChartRegisterLevel.Subgroup || 
            Level == AccountChartRegisterLevel.Account) 
            && !ParentId.HasValue)
            yield return new ValidationResult(
                $"IdPai é obrigatório para {Level switch 
                {
                    AccountChartRegisterLevel.Subgroup => "Subgrupo",
                    AccountChartRegisterLevel.Account => "Conta",
                    _ => Level.ToString()
                }}",
                new[] { nameof(ParentId) });
        
        if (Level == AccountChartRegisterLevel.Group && ParentId.HasValue)
            yield return new ValidationResult(
                "Grupo não pode ter um IdPai",
                new[] { nameof(ParentId) });

        if (string.IsNullOrWhiteSpace(Description))
            yield return new ValidationResult(
                "Descrição é obrigatória",
                new[] { nameof(Description) });
    }
}

public static class AccountChartRegisterMapper
{
    extension(AccountChartRegister model)
    {
        public AccountChartRegisterDTO ShallowModelToDTO()
        {
            if (model is null)
                return new();

            return new AccountChartRegisterDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                Code = model.Code,
                Description = model.Description,
                Level = model.AccountChartRegisterLevel,
                ParentId = model.ParentId,
                AcceptDirectLaunch = model.AcceptDirectLaunch,
                Nature = model.AccountChartRegisterType,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            };
        }

        public AccountChartRegisterDTO ModelToDTO()
        {
            if (model is null)
                return new();

            var dto = new AccountChartRegisterDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                Code = model.Code,
                Description = model.Description,
                Level = model.AccountChartRegisterLevel,
                ParentId = model.ParentId,
                AcceptDirectLaunch = model.AcceptDirectLaunch,
                Nature = model.AccountChartRegisterType,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                AccountChartRegisters = model.AccountChartRegisters
                    .Select(r => r.ModelToDTO())
                    .ToList()
            };

            return dto;
        }
    }

    extension(AccountChartRegisterDTO dto)
    {
        public AccountChartRegister DTOToModel()
        {
            return new AccountChartRegister
            {
                Code = dto.Code,
                Description = dto.Description,
                AccountChartRegisterLevel = dto.Level,
                ParentId = dto.ParentId,
                AcceptDirectLaunch = dto.AcceptDirectLaunch,
                AccountChartRegisterType = dto.Nature,
                AccountChartRegisters = dto.AccountChartRegisters
                    .Select(r => r.DTOToModel())
                    .ToList()
            };
        }

        public Either<ValidationResult, AccountChartRegister> ToDomain()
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

    extension(AccountChartRegisterDTO)
    {
        public static AccountChartRegisterDTO CreateGroup(
            string description,
            bool acceptDirectLaunch = false,
            AccountChartRegisterType? nature = null)
        {
            return new AccountChartRegisterDTO
            {
                Description = description,
                Level = AccountChartRegisterLevel.Group,
                AcceptDirectLaunch = acceptDirectLaunch,
                Nature = nature
            };
        }

        public static AccountChartRegisterDTO CreateSubgroup(
            string description,
            Guid parentId,
            bool acceptDirectLaunch = false,
            AccountChartRegisterType? nature = null)
        {
            return new AccountChartRegisterDTO
            {
                Description = description,
                Level = AccountChartRegisterLevel.Subgroup,
                ParentId = parentId,
                AcceptDirectLaunch = acceptDirectLaunch,
                Nature = nature
            };
        }

        public static AccountChartRegisterDTO CreateAccount(
            string description,
            Guid parentId,
            AccountChartRegisterType nature)
        {
            return new AccountChartRegisterDTO
            {
                Description = description,
                Level = AccountChartRegisterLevel.Account,
                ParentId = parentId,
                AcceptDirectLaunch = true,
                Nature = nature
            };
        }
    }
}