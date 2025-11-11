using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }
        public required string Documento { get; set; }
        public required string InscricaoEstadual { get; set; }
        public required string RazaoSocial { get; set; }
        public required string NomeFantasia { get; set; }
        public required string CEP { get; set; }
        public required string Logradouro { get; set; }
        public long Numero { get; set; }
        public required string Estado { get; set; }
        public required string Bairro { get; set; }
        public required string Cidade { get; set; }
        public required string Telefone { get; set; }
        public Situacao Situacao { get; set; }
        public bool OptanteSimples { get; set; }
        public bool Transportadora { get; set; }

        // Campos opcionais
        public string? WhatsApp { get; set; }
        public string? Responsavel { get; set; }
        public string? Email { get; set; }

        // 🔁 Método estático para converter de DTO → Model
        public static Supplier FromDTO(SupplierDTO dto)
        {
            return new Supplier
            {
                Id = dto.Id,
                Documento = dto.Documento,
                InscricaoEstadual = dto.InscricaoEstadual,
                RazaoSocial = dto.RazaoSocial,
                NomeFantasia = dto.NomeFantasia,
                CEP = dto.CEP,
                Logradouro = dto.Logradouro,
                Numero = dto.Numero,
                Estado = dto.Estado,
                Bairro = dto.Bairro,
                Cidade = dto.Cidade,
                Telefone = dto.Telefone,
                Situacao = Enum.TryParse<Situacao>(dto.Situacao?.ToUpper(), out var sit)
                    ? sit : Situacao.INATIVO,
                OptanteSimples = dto.OptanteSimples,
                Transportadora = dto.Transportadora,
                WhatsApp = dto.WhatsApp,
                Responsavel = dto.Responsavel,
                Email = dto.Email
            };
        }

        // 🔁 Método estático para converter de Model → DTO
        public static SupplierDTO ToDTO(Supplier model)
        {
            return new SupplierDTO
            {
                Id = model.Id,
                Documento = model.Documento,
                InscricaoEstadual = model.InscricaoEstadual,
                RazaoSocial = model.RazaoSocial,
                NomeFantasia = model.NomeFantasia,
                CEP = model.CEP,
                Logradouro = model.Logradouro,
                Numero = model.Numero,
                Estado = model.Estado,
                Bairro = model.Bairro,
                Cidade = model.Cidade,
                Telefone = model.Telefone,
                Situacao = model.Situacao.ToString(),
                OptanteSimples = model.OptanteSimples,
                Transportadora = model.Transportadora,
                WhatsApp = model.WhatsApp,
                Responsavel = model.Responsavel,
                Email = model.Email
            };
        }
    }
}
