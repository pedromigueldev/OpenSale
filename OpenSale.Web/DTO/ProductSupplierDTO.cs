using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.DTO;

public class ProductSupplierDTO : BaseDTO
{
    public string Code => $"{Supplier?.ShortId}:{Product?.ShortId}:{ProductSupplierRefCode}";
    
    [Required(ErrorMessage = "O fornecedor é obrigatório.")]
    public SupplierDTO? Supplier { get; set; }

    [Required(ErrorMessage = "O produto é obrigatório.")]
    public IProduct? Product { get; set; }

    [Required(ErrorMessage = "A unidade de venda do fornecedor é obrigatória.")]
    public ProductUnitDTO? SupplierSaleUnit { get; set; }

    [Required(ErrorMessage = "O multiplicador é obrigatório.")]
    [Range(0, 1000, ErrorMessage = "O multiplicador deve estar entre 0.01 e 1000.")]
    public decimal Multiplier { get; set; }
    [Required(ErrorMessage = "A referência do prodrudo do fornecedor é obrigatória.")]
    public string ProductSupplierRefCode { get; set; } = string.Empty;

    public void SetFromDTO(ProductSupplierDTO dto)
    {
        Multiplier = dto.Multiplier;
        ProductSupplierRefCode = dto.ProductSupplierRefCode;
        SupplierSaleUnit = dto.SupplierSaleUnit;
        Supplier = dto.Supplier;
        Product = dto.Product;
    }
}