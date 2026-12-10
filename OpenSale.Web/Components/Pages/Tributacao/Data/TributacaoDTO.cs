using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class TributacaoDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    public string Descricao { get; set; } = "";

    [Range(0, 9, ErrorMessage = "Tabela A deve estar entre 0 e 9")]
    public int? TabelaASaidaId { get; set; } = 0;
    
    [Range(0, 9, ErrorMessage = "Tabela A deve estar entre 0 e 9")]
    public int? TabelaAEntradaId { get; set; } = 0;
    public TableADTO? TabelaASaida {
        get; set {
            field = value;
            TabelaASaidaId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();
    public TableADTO? TabelaAEntrada {
        get; set {
            field = value;
            TabelaAEntradaId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();
    
    [Range(0, 99, ErrorMessage = "Tabela B deve estar entre 0 e 99")]
    public int? TabelaBSaidaId { get; set; } = 0;
    
    [Range(0, 99, ErrorMessage = "Tabela B deve estar entre 0 e 99")]
    public int? TabelaBEntradaId { get; set; } = 0;
    public TableBDTO? TabelaBSaida {
        get; set {
            field = value;
            TabelaBSaidaId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();
    public TableBDTO? TabelaBEntrada {
        get; set {
            field = value;
            TabelaBEntradaId = int.Parse($"{value?.Code ?? "0"}");
        }
    } = new ();


    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    public decimal AliquotaSaida { get; set; } = 0;
    
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    public decimal AliquotaEntrada { get; set; } = 0;

    [Required(ErrorMessage = "CFOP de saída é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    public string? CfopSaidaId { get; set; } = "";
    
    [Required(ErrorMessage = "CFOP de entrada é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    public string? CfopEntradaId { get; set; } = "";

    public CfopDTO? CfopSaida {
        get; set {
            field = value;
            CfopSaidaId = value?.Id;
        }
    }
    public CfopDTO? CfopEntrada {
        get; set {
            field = value;
            CfopEntradaId = value?.Id;
        }
    }

    [Required(ErrorMessage = "CSOSN/CST de saída é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    public string CsosnSaida { get; set; } = "";
    
    [Required(ErrorMessage = "CSOSN/CST de entrada é obrigatório")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "CSOSN/CST deve ter entre 2 e 4 caracteres")]
    public string CsosnEntrada { get; set; } = "";

    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    public decimal AliquotaReducaoSaida { get; set; } = 0;
    
    [Range(0, 100, ErrorMessage = "Redução de base de cálculo deve estar entre 0% e 100%")]
    public decimal AliquotaReducaoEntrada { get; set; } = 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        return Validation (this);
    }

    public static IEnumerable<ValidationResult> Validation (TributacaoDTO dto)
    {
        // Validação adicional para garantir que pelo menos um tipo de tributação está configurado
        if (dto.AliquotaSaida == 0 && string.IsNullOrEmpty(dto.CsosnSaida))
        {
            yield return new ValidationResult(
                "É necessário configurar alíquota ou CSOSN para saída", 
                [nameof(dto.AliquotaSaida), nameof(dto.CsosnSaida)]
            );
        }

        if (dto.AliquotaEntrada == 0 && string.IsNullOrEmpty(dto.CsosnEntrada))
        {
            yield return new ValidationResult(
                "É necessário configurar alíquota ou CSOSN para entrada", 
                [nameof(dto.AliquotaEntrada), nameof(dto.CsosnEntrada)]
            );
        }

        // Validação de consistência entre saída e entrada
        if (dto.CfopSaidaId == dto.CfopEntradaId && !string.IsNullOrEmpty(dto.CfopSaidaId))
        {
            yield return new ValidationResult(
                "CFOP de saída e entrada não podem ser iguais", 
                [nameof(dto.CfopSaida), nameof(dto.CfopEntrada)]
            );
        }
    }
}

public static class TributacaoMapper
{
    extension(Tributacao model)
    {
        public TributacaoDTO ShallowModelToDTO()
        {
            if (model is null)
                return new TributacaoDTO();

            return new TributacaoDTO
            {
                TabelaAEntrada = new () { Code = model.TabelaAEntradaId },
                TabelaASaida = new () { Code = model.TabelaASaidaId },

                TabelaBEntrada = new () { Code = model.TabelaBEntradaId },
                TabelaBSaida = new () { Code = model.TabelaBSaidaId },

                CfopEntrada = new () { Id = model.CfopEntradaId },
                CfopSaida = new () { Id = model.CfopSaidaId },

                Id = model.Id,
                ShortId = model.ShortId,
                Descricao = model.Descricao,
                AliquotaSaida = model.AliquotaSaida,
                AliquotaEntrada = model.AliquotaEntrada,
                CsosnSaida = model.CsosnSaida,
                CsosnEntrada = model.CsosnEntrada,
                AliquotaReducaoSaida = model.AliquotaReducaoSaida,
                AliquotaReducaoEntrada = model.AliquotaReducaoEntrada,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }

        public TributacaoDTO ModelToDTO()
        {
            return ShallowModelToDTO(model);
        }
    }

    extension(TributacaoDTO dto)
    {
        public Tributacao DTOToModel()
        {
            ArgumentNullException.ThrowIfNull(dto.CfopSaidaId);
            ArgumentNullException.ThrowIfNull(dto.CfopEntradaId);

            return new Tributacao
            {
                Descricao = dto.Descricao,
                TabelaASaidaId = $"{dto.TabelaASaidaId ?? 0}",
                TabelaAEntradaId = $"{dto.TabelaAEntradaId ?? 0}",
                TabelaBSaidaId = $"{dto.TabelaBSaidaId ?? 0}",
                TabelaBEntradaId = $"{dto.TabelaBEntradaId ?? 0}",
                AliquotaSaida = dto.AliquotaSaida,
                AliquotaEntrada = dto.AliquotaEntrada,
                CfopSaidaId = dto.CfopSaidaId,
                CfopEntradaId = dto.CfopEntradaId,
                CsosnSaida = dto.CsosnSaida,
                CsosnEntrada = dto.CsosnEntrada,
                AliquotaReducaoSaida = dto.AliquotaReducaoSaida,
                AliquotaReducaoEntrada = dto.AliquotaReducaoEntrada
            };
        }

        public Either<ValidationResult, Tributacao> ToDomain()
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