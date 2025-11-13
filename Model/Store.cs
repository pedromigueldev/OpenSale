using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;
public enum SituacaoLoja
{
    [Display(Name = "ATIVO")]
    Active = 1,
    [Display(Name = "INATIVO")]
    Inactive = 2
}

public enum CRTType
{
    [Display(Name = "1 - Simples Nacional")]
    SimplesNacional = 1,
    [Display(Name = "2 - Simples Nacional, excesso de sublimite de receita bruta")]
    SimplesNacionalExcess = 2,
    [Display(Name = "3 - Regime Normal")]
    RegimeNormal = 3
}

public class Store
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
    public SituacaoLoja Situacao { get; set; }
    private int _crt;
    public int CRT
    {
        get => _crt;
        set
        {
            if (value < 1 || value > 3)
                throw new ArgumentOutOfRangeException(nameof(CRT), "O campo 'CRT' deve ser um número entre 1 e 3.");
            _crt = value;
        }
    }

    public string? WhatsApp { get; set; }
    public string? Email { get; set; }

    public static Store FromDTO(StoreDTO dto)
    {
        return new Store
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
            Situacao = dto.Situacao == "ATIVO" ? SituacaoLoja.Active : SituacaoLoja.Inactive,
            CRT = dto.CRT,
            WhatsApp = dto.WhatsApp,
            Email = dto.Email
        };
    }

    public static StoreDTO ToDTO(Store model)
    {
        return new StoreDTO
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
            CRT = model.CRT,
            WhatsApp = model.WhatsApp,
            Email = model.Email
        };
    }
}
