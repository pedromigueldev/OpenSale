using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using OpenSale.DTO;

namespace OpenSale.Model;

[Index(nameof(Status), nameof(CreatedAt))]
[PrimaryKey(nameof(ProductId), nameof(StockLocationId))]
public class Stock
{
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    [ForeignKey("StockLocation")]
    public Guid StockLocationId { get; set; }
    public decimal CurrentQuantity { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public DateTime LastFlowDate { get; set; }
    private Product? _product;
    public virtual Product Product
    {
        get => _product!;
        set
        {
            _product = value;
            if (value is not null)
            {
                ProductId = value.Id;
                MinStock = value.MinStock;
                MaxStock = value.MaxStock;
            }
        }
    }

    private StockLocation? _stockLocation;
    public virtual StockLocation StockLocation
    {
        get => _stockLocation!;
        set
        {
            _stockLocation = value;
            if (value is not null)
                StockLocationId = value.Id;
        }
    }

    public static Stock DTOToModel(StockDTO dto)
    {
        return new Stock
        {
            ProductId = dto.ProductId,
            StockLocationId = dto.StockLocationId,
            CurrentQuantity = dto.CurrentQuantity,
            MinStock = dto.MinStock,
            MaxStock = dto.MaxStock,
            LastFlowDate = dto.LastFlowDate,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }

    public static StockDTO ModelToDTO(Stock model)
    {
        if (model is null)
            return new();

        return new StockDTO
        {
            Product = Product.ShallowModelToDTO(model.Product),
            StockLocation = StockLocation.ModelToDTO(model.StockLocation ?? new()),
            ProductId = model.ProductId,
            StockLocationId = model.StockLocationId,
            CurrentQuantity = model.CurrentQuantity,
            MinStock = model.MinStock,
            MaxStock = model.MaxStock,
            LastFlowDate = model.LastFlowDate,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
        };
    }

    public void SetFromDTO(StockDTO dto)
    {
        CurrentQuantity = dto.CurrentQuantity;
        MinStock = dto.MinStock;
        MaxStock = dto.MaxStock;
        LastFlowDate = dto.LastFlowDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public int ShortId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Status Status { get; set; }
}
