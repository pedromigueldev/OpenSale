using System.ComponentModel.DataAnnotations;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Components.Pages.Store.Data;
public class StoreDTO : PersonBaseModelDTO
{
    [Required(ErrorMessage = "O campo 'CRT' é obrigatório.")]
    [Range(1, 3, ErrorMessage = "O campo 'CRT' deve ser um número inteiro entre 1 e 3.")]
    public int CRT { get; set; }

    public void SetFromDTO (StoreDTO dto)
    {
        this.SetBaseModelFromDTO(dto);
        CRT = dto.CRT;
    }

    public override bool Equals(object? obj) => 
        obj is StoreDTO other && Id == other.Id;
    public override int GetHashCode() => 
        Id.GetHashCode();
}
