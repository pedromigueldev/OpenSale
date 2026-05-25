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
    public AccountChartRegisterType? Nature { get; set; } = AccountChartRegisterType.Expense;
    public bool IsActive { get; set; } = true;
    public ICollection<AccountChartRegisterDTO> AccountChartRegisters { get; set;} = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Level == AccountChartRegisterLevel.Account)
            AcceptDirectLaunch = true;
        
        if (AcceptDirectLaunch && Nature is null)
            yield return new ValidationResult(
                "Nature is required when AcceptDirectLaunch is true",
                new[] { nameof(Nature) });
        
        if ((Level == AccountChartRegisterLevel.Subgroup || 
            Level == AccountChartRegisterLevel.Account) 
            && !ParentId.HasValue)
            yield return new ValidationResult(
                $"ParentId is required for {Level}",
                new[] { nameof(ParentId) });
        
        if (Level == AccountChartRegisterLevel.Group && ParentId.HasValue)
            yield return new ValidationResult(
                "Group cannot have a ParentId",
                new[] { nameof(ParentId) });

        if (string.IsNullOrWhiteSpace(Description))
            yield return new ValidationResult(
                "Description is required",
                new[] { nameof(Description) });
    }
}

public static class AccountChartRegisterMapper
{
    extension(AccountChartRegister register)
    {
        public AccountChartRegisterDTO ToDto()
        {
            return new AccountChartRegisterDTO
            {
                Id = register.Id,
                Code = register.Code,
                Description = register.Description,
                Level = register.AccountChartRegisterLevel,
                ParentId = register.ParentId,
                AcceptDirectLaunch = register.AcceptDirectLaunch,
                Nature = register.AccountChartRegisterType,
                AccountChartRegisters = register.AccountChartRegisters
                    .Select(r => r.ToDto())
                    .ToList()
            };
        }
    }

    extension (AccountChartRegisterDTO dto)
    {
        public Either<ValidationError, AccountChartRegister> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);
            
            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();
                return new ValidationError(
                    firstError.MemberNames.FirstOrDefault() ?? "", 
                    firstError.ErrorMessage ?? "");
            }

            var register = new AccountChartRegister(
                AcceptDirectLaunch: dto.AcceptDirectLaunch,
                AccountChartRegisterType: dto.Nature,
                AccountChartRegisters: [],
                Description: dto.Description,
                AccountChartRegisterLevel: dto.Level
            )
            {
                ParentId = dto.ParentId,
            };

            var childRegisters = dto.AccountChartRegisters
                .Select(childDto => childDto.ToDomain())
                .Where(e => e.IsRight)
                .Select(e => e.ValueUnsafe())
                .OfType<AccountChartRegister>()
                .ToList();

            return register with { AccountChartRegisters = childRegisters };
        }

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