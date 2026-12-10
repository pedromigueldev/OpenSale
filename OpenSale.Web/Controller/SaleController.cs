using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Services;

namespace OpenSale.Web.Controller;

[ApiController]
[Route("api/v1/[controller]")]
[SubsystemAuthorize] // Apply to all actions in this controller
public class SaleUploadController(IDbContextFactory<ApiContext> contextFactory, IService<StockFlowsDTO> service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SaleUpload([FromBody] SaleUploadPost saleUpload, [FromServices] IServiceProvider serviceProvider)
    {
        var saleUploadDTO = new SaleUploadDTO
        {
            Header = saleUpload.Header,
            FiscalData = saleUpload.FiscalData,
            Items = saleUpload.Items,
            Payment = saleUpload.Payment,
            TefTransaction = saleUpload.TefTransaction
        };
        
        var validationContext = new ValidationContext(
            saleUploadDTO, 
            serviceProvider, null
        );
        
        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(saleUploadDTO, validationContext, validationResults, true);
        
        if (!isValid)
        {
            var errors = validationResults.Select(r => r.ErrorMessage);
            var errorMessages = string.Join(" ", errors);
            return UnprocessableEntity(new { errors });
        }

        await using var context = await contextFactory.CreateDbContextAsync();

        var existingSale = await context.SaleUploads
            .Include(s => s.Header)
            .Include(s => s.Items)
            .Include(s => s.Payment)
            .Include(s => s.FiscalData)
            .Include(s => s.TefTransaction)
            .FirstOrDefaultAsync(s =>
                s.Header.StoreId == saleUploadDTO.Header.StoreId &&
                s.Header.PosNumber == saleUploadDTO.Header.PosNumber &&
                s.Header.SaleDate == saleUploadDTO.Header.SaleDate.ToUniversalTime() &&
                s.Header.SequentialNumber == saleUploadDTO.Header.SequentialNumber);

        if (existingSale != null)
        {
            if (existingSale.Header.SaleStatus == SaleHeaderStatus.CLOSED)
            {
                return Conflict(
                    "A venda já foi consolidada e não pode ser atualizada.");
            }

            UpdateHeader(existingSale.Header, saleUploadDTO.Header);

            if (saleUploadDTO.Items is not null)
            {
                existingSale.Items.Clear();

                foreach (var item in saleUploadDTO.Items)
                {
                    existingSale.Items.Add(item.DTOToModel());
                }
            }

            if (saleUploadDTO.Payment is not null)
                existingSale.Payment?.SetFromDTO(saleUploadDTO.Payment);

            if (saleUploadDTO.FiscalData is not null)
                existingSale.FiscalData?.SetFromDTO(saleUploadDTO.FiscalData);

            if (saleUploadDTO.TefTransaction is not null)
                existingSale.TefTransaction?.SetFromDTO(saleUploadDTO.TefTransaction);

            await context.SaveChangesAsync();

            return Ok("Venda atualizada.");
        }

        await PerformSale(context, saleUploadDTO);

        return Ok("Venda criada.");
    }

    private async Task PerformSale(ApiContext context, SaleUploadDTO saleUploadDTO)
    {
        var stockLocId = await context.StockLocation
            .Include(e => e.Store)
            .Where(e => e.Store!.ShortId == saleUploadDTO.Header.StoreId)
            .Select(e => e.Id)
            .FirstOrDefaultAsync();

        if (saleUploadDTO.Items is null || saleUploadDTO.Items.Count == 0)
        {
            throw new InvalidOperationException("Venda deve possuir itens para ser criada.");
        }

        var productIds = saleUploadDTO.Items
            .Where(i => i.ProductId is not null)
            .Select(i => i.ProductId!)
            .Distinct()
            .ToList();

        var products = await context.Product
            .Where(p => productIds.Contains(p.ShortId))
            .ToListAsync();

        var stockFlows = products.Select(p => new StockFlowsDTO
        {
            StockProductId = p.Id,
            StockLocationId = stockLocId,
            FlowDate = DateTime.UtcNow,
            Quantity = -p.SaleQuantity,
            FlowKind = Model.FlowKind.Sale,
            Observation = $"FLOW DE VENDA SUBSISTEMA {saleUploadDTO.Header.PosNumber}"
        });

        if (service is StockFlowsService stockService)
        {
            await stockService.CreateManyAsync(stockFlows);
        }

        context.SaleUploads.Add(saleUploadDTO.DTOToModel());

        await context.SaveChangesAsync();
    }

    private static void UpdateHeader(Model.SaleUpload.SaleHeaderUpload entity, SaleHeaderUploadDTO dto)
    {
        entity.OperationType = dto.OperationType;
        entity.FiscalDocumentType = dto.FiscalDocumentType;
        entity.SaleStatus = dto.SaleStatus;

        entity.GrossTotal = dto.GrossTotal;
        entity.DiscountTotal = dto.DiscountTotal;
        entity.AdditionTotal = dto.AdditionTotal;
        entity.NetTotal = dto.NetTotal;

        entity.ClientId = dto.ClientId;
        entity.CpfOnInvoice = dto.CpfOnInvoice;
        entity.OrderOrigin = dto.OrderOrigin;
        entity.Operator = dto.Operator;
        entity.Observation = dto.Observation;

        entity.OpeningDateTime = dto.OpeningDateTime;
        entity.ClosingDateTime = dto.ClosingDateTime;
    }
}