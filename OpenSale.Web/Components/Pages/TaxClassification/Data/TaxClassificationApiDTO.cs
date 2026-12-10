using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public record TaxClassificationApiDTO(
    [NotEmptyGuid]
    Guid Id,
    [Required]
    [Range(0, 99)]
    int? TableAId,
    
    [Required]
    [Range(0, 99)]
    int? TableBId,

    [Required]
    [MinLength(5)]
    [MaxLength(200)]
    string Description,

    [Range(0, 100)]
    decimal TaxBaseReduction,

    [Range(0, 100)]
    decimal TaxRateReduction,

    [Required]
    TaxIndicator TaxIndicator,

    [MinLength(1)]
    List<EletronicFiscalDocument> EletronicFiscalDocument
);

public static partial class ApiMapper
{
    extension (TaxClassificationApiDTO api)
    {
        public TaxClassificationDTO ToDomainDTO()
        {
            return new ()
            {
                Id = api.Id,
                
                Description = api.Description,
                EletronicFiscalDocument = api.EletronicFiscalDocument,
                TableADTO = new () { Code = $"{api.TableAId}" },
                TableBDTO = new () { Code = $"{api.TableBId}" },
                TaxBaseReduction = api.TaxBaseReduction,
                TaxRateReduction = api.TaxRateReduction,
                TaxIndicator = api.TaxIndicator
            };
        }
    }

    extension (TaxClassificationDTO dto)
    {
        public TaxClassificationApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            EletronicFiscalDocument: dto.EletronicFiscalDocument,
            TableAId: dto.TableAId,
            TableBId: dto.TableBId,
            TaxBaseReduction: dto.TaxBaseReduction,
            TaxRateReduction: dto.TaxRateReduction,
            TaxIndicator: dto.TaxIndicator
        );
    }
}