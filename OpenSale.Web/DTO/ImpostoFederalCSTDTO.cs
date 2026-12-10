using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class TabelaBPisCofinsDTO : BaseDTO
{ 
    [Required(ErrorMessage = "O campo 'Código' é obrigatória.")]
    [StringLength(3, ErrorMessage = "O campo 'Código' deve ter no máximo 3 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "O campo 'Descrição' deve ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    public TabelaBPisCofinsTipo Tipo { get; set; }
}

public static class TabelaBPisCofinsMapper
{
    // Model to DTO extensions
    extension(TabelaBPisCofins model)
    {
        public TabelaBPisCofinsDTO ShallowModelToDTO()
        {
            if (model is null)
                return new TabelaBPisCofinsDTO();

            return new TabelaBPisCofinsDTO
            {
                Descricao = model.Descricao,
                Codigo = model.Codigo,
            };
        }

        public TabelaBPisCofinsDTO ModelToDTO()
        {
            var dto = model.ShallowModelToDTO();
            return dto;
        }
    }

    // DTO to Model extensions
    extension(TabelaBPisCofinsDTO dto)
    {
        public TabelaBPisCofins DTOToModel()
        {
            return new TabelaBPisCofins
            {
                Descricao = dto.Descricao,
                Codigo = dto.Codigo,
            };
        }
    }
}