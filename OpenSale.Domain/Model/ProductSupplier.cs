using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Components.Pages.Supplier.Data;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class ProductSupplier : BaseModel, IBaseModel<ProductSupplierDTO, ProductSupplier>
{
    [ForeignKey("Supplier")]
    public Guid SupplierId { get; set; }
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    [ForeignKey("ProductUnit")]
    public Guid SupplierSaleUnitId { get; set; }
    public string Code => $"{Supplier.ShortId}:{Product.ShortId}:{ProductSupplierRefCode}";
    public decimal Multiplier { get; set; }
    public string ProductSupplierRefCode { get; set; } = string.Empty;
    public virtual ProductUnit SupplierSaleUnit { get; set; } = default!;
    public virtual Supplier Supplier
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SupplierId = value.Id;
        }
    } = default!;
    public virtual Product Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
        }
    } = default!;

    public static ProductSupplier DTOToModel(ProductSupplierDTO dto)
    {
        return new()
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,

            ProductSupplierRefCode = dto.ProductSupplierRefCode,
            Multiplier = dto.Multiplier,
            SupplierSaleUnitId = dto.SupplierSaleUnit?.Id ?? new (),
            ProductId = dto.Product?.Id ?? new (),
            SupplierId = dto.Supplier?.Id ?? new ()
        };
    }

    public static ProductSupplierDTO ModelToDTO(ProductSupplier model)
    {
        return new()
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,

            ProductSupplierRefCode = model.ProductSupplierRefCode,
            Multiplier = model.Multiplier,
            SupplierSaleUnit = model.SupplierSaleUnit is not null ? ProductUnit.ModelToDTO(model.SupplierSaleUnit) : new (),
            Product = model.Product is not null ? Product.ShallowModelToDTO(model.Product) : new(),
            Supplier = model.Supplier is not null ? Supplier.ModelToDTO(model.Supplier) : new(),
        };
    }

    public void SetFromDTO(ProductSupplierDTO dto)
    {
        ProductSupplierRefCode = dto.ProductSupplierRefCode;
        Multiplier = dto.Multiplier;
        SupplierSaleUnitId = dto.SupplierSaleUnit?.Id ?? Guid.Empty;
        SupplierId = dto.Supplier?.Id ?? Guid.Empty;
        ProductId = dto.Product?.Id ?? Guid.Empty;
    }
}