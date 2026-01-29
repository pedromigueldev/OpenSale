using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using OpenSale.Model;

namespace OpenSale.DTO;

public class SupplierDTO : PersonBaseModelDTO
{
    [Required(ErrorMessage = "O campo 'Optante' é obrigatório.")]
    public TaxType TaxType { get; set; } = TaxType.SIMPLES_NACIONAL;

    [Required(ErrorMessage = "O campo 'Transportadora' é obrigatório.")]
    public bool IsTransportCompany { get; set; }

    public void SetFromDTO(SupplierDTO dto)
    {
        SetBaseModelFromDTO(dto);
        Id = dto.Id;
        ShortId = dto.ShortId;
        TaxType = dto.TaxType;
        IsTransportCompany = dto.IsTransportCompany;
    }
}
