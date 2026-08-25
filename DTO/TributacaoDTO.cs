using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class TributacaoDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    public string Descricao { get; set; } = "";

    [Range(0, 9, ErrorMessage = "Tabela A deve estar entre 0 e 9")]
    public int? TabelaASaidaId { get; set; } = 0;
    
    [Range(0, 9, ErrorMessage = "Tabela A deve estar entre 0 e 9")]
    public int? TabelaAEntradaId { get; set; } = 0;
    public TableADTO TabelaASaida {
        get; set {
            field = value;
            TabelaASaidaId = value.Id;
        }
    } = new ();
    public TableADTO TabelaAEntrada {
        get; set {
            field = value;
            TabelaAEntradaId = value.Id;
        }
    } = new ();


    
    [Range(0, 99, ErrorMessage = "Tabela B deve estar entre 0 e 99")]
    public int? TabelaBSaidaId { get; set; } = 0;
    
    [Range(0, 99, ErrorMessage = "Tabela B deve estar entre 0 e 99")]
    public int? TabelaBEntradaId { get; set; } = 0;
    public TableBDTO TabelaBSaida {
        get; set {
            field = value;
            TabelaBSaidaId = value.Id;
        }
    } = new ();
    public TableBDTO TabelaBEntrada {
        get; set {
            field = value;
            TabelaBEntradaId = value.Id;
        }
    } = new ();


    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    public decimal AliquotaSaida { get; set; } = 0;
    
    [Range(0, 99, ErrorMessage = "Alíquota deve estar entre 0% e 99%")]
    public decimal AliquotaEntrada { get; set; } = 0;

    [Required(ErrorMessage = "CFOP de saída é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    public string CfopSaida { get; set; } = "";
    
    [Required(ErrorMessage = "CFOP de entrada é obrigatório")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "CFOP deve ter exatamente 4 dígitos numéricos")]
    public string CfopEntrada { get; set; } = "";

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
        // Validação adicional para garantir que pelo menos um tipo de tributação está configurado
        if (AliquotaSaida == 0 && string.IsNullOrEmpty(CsosnSaida))
        {
            yield return new ValidationResult(
                "É necessário configurar alíquota ou CSOSN para saída", 
                [nameof(AliquotaSaida), nameof(CsosnSaida)]
            );
        }

        if (AliquotaEntrada == 0 && string.IsNullOrEmpty(CsosnEntrada))
        {
            yield return new ValidationResult(
                "É necessário configurar alíquota ou CSOSN para entrada", 
                [nameof(AliquotaEntrada), nameof(CsosnEntrada)]
            );
        }

        // Validação de consistência entre saída e entrada
        if (CfopSaida == CfopEntrada && !string.IsNullOrEmpty(CfopSaida))
        {
            yield return new ValidationResult(
                "CFOP de saída e entrada não podem ser iguais", 
                [nameof(CfopSaida), nameof(CfopEntrada)]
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
                Id = model.Id,
                ShortId = model.ShortId,
                Descricao = model.Descricao,
                TabelaASaidaId = int.Parse(model.TabelaASaidaId),
                TabelaAEntradaId = int.Parse(model.TabelaAEntradaId),
                TabelaBSaidaId = int.Parse(model.TabelaBSaidaId),
                TabelaBEntradaId = int.Parse(model.TabelaBEntradaId),
                AliquotaSaida = model.AliquotaSaida,
                AliquotaEntrada = model.AliquotaEntrada,
                CfopSaida = model.CfopSaida,
                CfopEntrada = model.CfopEntrada,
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
            return new Tributacao
            {
                Descricao = dto.Descricao,
                TabelaASaidaId = $"{dto.TabelaASaidaId ?? 0}",
                TabelaAEntradaId = $"{dto.TabelaAEntradaId ?? 0}",
                TabelaBSaidaId = $"{dto.TabelaBSaidaId ?? 0}",
                TabelaBEntradaId = $"{dto.TabelaBEntradaId ?? 0}",
                AliquotaSaida = dto.AliquotaSaida,
                AliquotaEntrada = dto.AliquotaEntrada,
                CfopSaida = dto.CfopSaida,
                CfopEntrada = dto.CfopEntrada,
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
                    new[] { firstError.ErrorMessage ?? "" }
                );
            }

            return dto.DTOToModel();
        }
    }

    // Métodos de fábrica para criação de configurações comuns
    public static TributacaoDTO CreateSimplesNacional()
    {
        return new TributacaoDTO
        {
            Descricao = "Simples Nacional",
            TabelaASaidaId = 1,
            TabelaAEntradaId = 1,
            AliquotaSaida = 4,
            AliquotaEntrada = 4,
            CfopSaida = "5101",
            CfopEntrada = "1101",
            CsosnSaida = "102",
            CsosnEntrada = "102",
            AliquotaReducaoSaida = 0,
            AliquotaReducaoEntrada = 0
        };
    }

    public static TributacaoDTO CreateSubstituicaoTributaria()
    {
        return new TributacaoDTO
        {
            Descricao = "Substituição Tributária",
            TabelaASaidaId = 2,
            TabelaAEntradaId = 2,
            AliquotaSaida = 17,
            AliquotaEntrada = 17,
            CfopSaida = "5401",
            CfopEntrada = "1401",
            CsosnSaida = "300",
            CsosnEntrada = "300",
            AliquotaReducaoSaida = 0,
            AliquotaReducaoEntrada = 0
        };
    }
}