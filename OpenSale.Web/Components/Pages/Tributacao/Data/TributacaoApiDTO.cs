using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public record TributacaoApiDTO(
    [NotEmptyGuid]
    Guid Id,
    [Required]
    [StringLength(200, MinimumLength = 3)]
    string Descricao,
    [Range(0, 9)]
    int? TabelaASaidaId,
    [Range(0, 9)]
    int? TabelaAEntradaId,
    [Range(0, 99)]
    int? TabelaBSaidaId,
    [Range(0, 99)]
    int? TabelaBEntradaId,
    [Range(0, 99)]
    decimal AliquotaSaida,
    [Range(0, 99)]
    decimal AliquotaEntrada,
    [Required]
    [RegularExpression(@"^\d{4}$")]
    string? CfopSaidaId,
    [Required]
    [RegularExpression(@"^\d{4}$")]
    string? CfopEntradaId,
    [Required]
    [StringLength(4, MinimumLength = 2)]
    string CsosnSaida,
    [Required]
    [StringLength(4, MinimumLength = 2)]
    string CsosnEntrada,
    [Range(0, 100)]
    decimal AliquotaReducaoSaida,
    [Range(0, 100)]
    decimal AliquotaReducaoEntrada
);

public static partial class ApiMapper
{
    extension (TributacaoApiDTO api)
    {
        public TributacaoDTO ToDomainDTO()
        {
            return new ()
            {
                Id = api.Id,
                TabelaAEntrada = new () { Code = $"{api.TabelaAEntradaId ?? 0}" },
                TabelaASaida = new () { Code = $"{api.TabelaASaidaId ?? 0}" },

                TabelaBEntrada = new () { Code = $"{api.TabelaBEntradaId ?? 0}" },
                TabelaBSaida = new () { Code = $"{api.TabelaBSaidaId ?? 0}" },

                CfopEntrada = new () { Id = api.CfopEntradaId },
                CfopSaida = new () { Id = api.CfopSaidaId },

                Descricao = api.Descricao,
                AliquotaSaida = api.AliquotaSaida,
                AliquotaEntrada = api.AliquotaEntrada,
                CsosnSaida = api.CsosnSaida,
                CsosnEntrada = api.CsosnEntrada,
                AliquotaReducaoSaida = api.AliquotaReducaoSaida,
                AliquotaReducaoEntrada = api.AliquotaReducaoEntrada,
            };
        }
    }

    extension (TributacaoDTO dto)
    {
        public TributacaoApiDTO ToApiDTO() => new (
            Id: dto.Id,

            TabelaAEntradaId: dto.TabelaAEntradaId,
            TabelaASaidaId: dto.TabelaASaidaId,

            TabelaBEntradaId: dto.TabelaBEntradaId,
            TabelaBSaidaId: dto.TabelaBSaidaId,

            CfopEntradaId: dto.CfopEntradaId,
            CfopSaidaId: dto.CfopSaidaId,

            Descricao: dto.Descricao,
            AliquotaSaida: dto.AliquotaSaida,
            AliquotaEntrada: dto.AliquotaEntrada,
            CsosnSaida: dto.CsosnSaida,
            CsosnEntrada: dto.CsosnEntrada,
            AliquotaReducaoSaida: dto.AliquotaReducaoSaida,
            AliquotaReducaoEntrada: dto.AliquotaReducaoEntrada
        );
    }
}