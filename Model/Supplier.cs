using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public enum TaxType
{
    SIMPLES_NACIONAL,
    SIMPLES_NACIONAL_EXCESSO_SUBLIMITE,
    NORMAL,
}

public class Supplier : PersonBaseModel
{
    public TaxType TaxType { get;set;}
}  