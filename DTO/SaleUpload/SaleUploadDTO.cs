using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.Model;

namespace OpenSale.DTO;

public class SaleUploadDTO : IValidatableObject
{
    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    public required SaleHeaderUploadDTO Header { get; set; }

    public List<SaleItemUploadDTO>? Items { get; set; }

    public SalePaymentUploadDTO? Payment { get; set; }

    public FiscalDataUploadDTO? FiscalData { get; set; } = new();

    public TefTransactionUploadDTO? TefTransaction { get; set; }

    public bool Equals(SaleUploadDTO? other)
    {
        return Header.StoreId == other?.Header.StoreId 
            && Header.PosNumber == other?.Header.PosNumber
            && Header.SequentialNumber == other?.Header.SequentialNumber
            && Header.SaleDate == other?.Header.SaleDate;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        if (dbContext is null)
        {
            yield return new ValidationResult("Validation failed due to internal error.", []);
            yield break;
        }

        foreach (var result in ValidateStore(dbContext))
            yield return result;

        foreach (var result in ValidatePayment())
            yield return result;

        foreach (var result in ValidateItems(dbContext))
            yield return result;

        foreach (var result in ValidateTef())
            yield return result;
    }

    private IEnumerable<ValidationResult> ValidateStore(ApiContext dbContext)
    {
        if (!dbContext.Store.Any(e => Header.StoreId.Equals(e.ShortId)))
        {
            yield return new ValidationResult(
                $"StoreId não encontrada: {Header.StoreId}",
                [nameof(Header)]);
        }
    }

    private IEnumerable<ValidationResult> ValidatePayment()
    {
        if (Payment is null)
            yield break;

        var expectedAmount = Header.NetTotal + Payment.Change;

        if (Math.Abs(Payment.AmountReceived - expectedAmount) > 0.01m)
        {
            yield return new ValidationResult(
                $"Valor do pagamento ({Payment.AmountReceived:F2}) não confere com o total líquido da venda ({Header.NetTotal:F2}) + troco ({Payment.Change:F2}). Valor esperado: {expectedAmount:F2}.",
                [nameof(Payment)]);
        }
    }

    private IEnumerable<ValidationResult> ValidateItems(ApiContext dbContext)
    {
        if (Items is null || Items.Count == 0)
            yield break;

        var productIds = Items
            .Where(i => i.ProductId.HasValue)
            .Select(i => i.ProductId!.Value)
            .Distinct()
            .ToList();

        var eans = Items
            .Where(i => !string.IsNullOrWhiteSpace(i.Ean))
            .Select(i => i.Ean!)
            .Distinct()
            .ToList();

        var units = Items
            .Where(i => !string.IsNullOrWhiteSpace(i.Unit))
            .Select(i => i.Unit)
            .Distinct()
            .ToList();

        // Validate basic existence first
        foreach (var result in ValidateProductIds(dbContext, productIds))
            yield return result;

        foreach (var result in ValidateEans(dbContext, eans))
            yield return result;

        foreach (var result in ValidateUnits(dbContext, units))
            yield return result;

        // If any basic validation failed, skip detailed validation
        if (productIds.Count > 0 || eans.Count > 0)
        {
            foreach (var result in ValidateProductData(dbContext, productIds, eans))
                yield return result;
        }
    }

    private static IEnumerable<ValidationResult> ValidateProductIds(ApiContext dbContext, List<int> productIds)
    {
        if (productIds.Count == 0)
            yield break;

        var existingIds = dbContext.Product
            .Where(p => productIds.Contains(p.ShortId))
            .Select(p => p.ShortId)
            .ToHashSet();

        var missing = productIds
            .Where(id => !existingIds.Contains(id))
            .ToList();

        if (missing.Count > 0)
        {
            yield return new ValidationResult(
                $"Os seguintes ProductIds não foram encontrados: {string.Join(", ", missing)}.",
                [nameof(Items)]);
        }
    }

    private static IEnumerable<ValidationResult> ValidateEans(ApiContext dbContext, List<string> eans)
    {
        if (eans.Count == 0)
            yield break;

        var existing = dbContext.Product
            .SelectMany(p => p.EANs)
            .Where(e => eans.Contains(e.EANString))
            .Select(e => e.EANString)
            .ToHashSet();

        var missing = eans
            .Where(e => !existing.Contains(e))
            .ToList();

        if (missing.Count > 0)
        {
            yield return new ValidationResult(
                $"Os seguintes EANs não foram encontrados: {string.Join(", ", missing)}.",
                [nameof(Items)]);
        }
    }

    private static IEnumerable<ValidationResult> ValidateUnits(ApiContext dbContext, List<string> units)
    {
        if (units.Count == 0)
            yield break;

        var existing = dbContext.ProductUnit
            .Where(u => units.Contains(u.DescriptionReduced))
            .Select(u => u.DescriptionReduced)
            .ToHashSet();

        var missing = units
            .Where(u => !existing.Contains(u))
            .ToList();

        if (missing.Count > 0)
        {
            yield return new ValidationResult(
                $"As seguintes unidades não foram encontradas: {string.Join(", ", missing)}.",
                [nameof(Items)]);
        }
    }

    private IEnumerable<ValidationResult> ValidateProductData(ApiContext dbContext, List<int> productIds, List<string> eans)
    {
        var productMap = new Dictionary<string, Product>(); // key: ShortId or EAN
        
        if (productIds.Count > 0)
        {
            var productsById = dbContext.Product
                .Include(p => p.SaleUnit)
                .Include(p => p.NCM)
                .Include(p => p.Cest)
                .Include(p => p.Prices)
                    .ThenInclude(pr => pr.Store)
                .Where(p => productIds.Contains(p.ShortId))
                .ToList();

            foreach (var product in productsById)
            {
                productMap[product.ShortId.ToString()] = product;
            }
        }

        if (eans.Count > 0)
        {
            var productsByEan = dbContext.Product
                .Include(p => p.SaleUnit)
                .Include(p => p.NCM)
                .Include(p => p.Cest)
                .Include(p => p.Prices)
                    .ThenInclude(pr => pr.Store)
                .Where(p => p.EANs.Any(e => eans.Contains(e.EANString)))
                .ToList();

            foreach (var product in productsByEan)
            {
                foreach (var ean in product.EANs.Where(e => eans.Contains(e.EANString)))
                {
                    if (!productMap.ContainsKey(ean.EANString))
                    {
                        productMap[ean.EANString] = product;
                    }
                }
            }
        }

        foreach (var item in Items!)
        {
            int itemIndex = Items.IndexOf(item);
            Product? product = null;

            if (item.ProductId.HasValue)
            {
                productMap.TryGetValue(item.ProductId.Value.ToString(), out product);
            }
            
            if (product == null && !string.IsNullOrWhiteSpace(item.Ean))
            {
                productMap.TryGetValue(item.Ean, out product);
            }

            if (product == null)
                continue;

            if (!string.IsNullOrWhiteSpace(item.Unit))
            {
                if (product.SaleUnit == null)
                {
                    yield return new ValidationResult(
                        $"Product {product.ShortId} does not have a sale unit configured.",
                        [$"Items[{itemIndex}].Unit"]);
                }
                else if (!string.Equals(product.SaleUnit.DescriptionReduced, item.Unit, StringComparison.OrdinalIgnoreCase))
                {
                    yield return new ValidationResult(
                        $"Unit '{item.Unit}' does not match product's sale unit '{product.SaleUnit.DescriptionReduced}' for product {product.ShortId}.",
                        [$"Items[{itemIndex}].Unit"]);
                }
            }

            if (!string.IsNullOrWhiteSpace(item.Ncm))
            {
                if (product.NCM == null)
                {
                    yield return new ValidationResult(
                        $"Product {product.ShortId} does not have an NCM configured.",
                        [$"Items[{itemIndex}].Ncm"]);
                }
                else if (!string.Equals(product.NCM.NCMId, item.Ncm, StringComparison.OrdinalIgnoreCase))
                {
                    yield return new ValidationResult(
                        $"NCM '{item.Ncm}' does not match product's NCM '{product.NCM.NCMId}' for product {product.ShortId}.",
                        [$"Items[{itemIndex}].Ncm"]);
                }
            }

            if (!string.IsNullOrWhiteSpace(item.Cest))
            {
                if (product.Cest == null)
                {
                    yield return new ValidationResult(
                        $"Product {product.ShortId} does not have a CEST configured.",
                        [$"Items[{itemIndex}].Cest"]);
                }
                else if (!string.Equals(product.Cest.CestId.ToString() ?? "", item.Cest, StringComparison.OrdinalIgnoreCase))
                {
                    yield return new ValidationResult(
                        $"CEST '{item.Cest}' does not match product's CEST '{product.Cest.CestId}' for product {product.ShortId}.",
                        [$"Items[{itemIndex}].Cest"]);
                }
            }

            var price = product.Prices.FirstOrDefault(p => p.Store.ShortId == Header.StoreId);
            if (price != null)
            {
                if (Math.Abs(item.UnitPrice - price.SalePrice) > 0.01m)
                {
                    yield return new ValidationResult(
                        $"Unit price {item.UnitPrice:F2} does not match product's sale price {price.SalePrice:F2} for product {product.ShortId} (Store: {Header.StoreId}).",
                        [$"Items[{itemIndex}].UnitPrice"]);
                }

                if (item.Discount > 0 && item.Discount > product.MaxDiscount)
                {
                    yield return new ValidationResult(
                        $"Discount {item.Discount:F2} exceeds max discount {product.MaxDiscount:F2} for product {product.ShortId}.",
                        [$"Items[{itemIndex}].Discount"]);
                }
            }
            else
            {
                yield return new ValidationResult(
                    $"No price configured for product {product.ShortId} in store {Header.StoreId}.",
                    [$"Items[{itemIndex}].UnitPrice"]);
            }

            if (product.InactivationDate != default && product.InactivationDate <= DateTime.Now)
            {
                yield return new ValidationResult(
                    $"Product {product.ShortId} is inactive since {product.InactivationDate:d}.",
                    [$"Items[{itemIndex}].ProductId"]);
            }

            if (string.IsNullOrWhiteSpace(item.Ean) && product.EANs.Count != 0)
            {
                yield return new ValidationResult(
                    $"Product {product.ShortId} has EANs configured but no EAN was provided in the sale item. Consider using EAN for better traceability.",
                    [$"Items[{itemIndex}].Ean"]);
            }
        }
    }

    private IEnumerable<ValidationResult> ValidateTef()
    {
        if (TefTransaction is null)
            yield break;

        if (Header.SaleStatus != SaleHeaderStatus.CLOSED)
            yield break;

        if (TefTransaction.SaleHeaderId.HasValue &&
            TefTransaction.SaleHeaderId != Header.Id)
        {
            yield return new ValidationResult(
                $"TEF {TefTransaction.TefSequential} está vinculado a outra venda.",
                [$"TefTransactions[{TefTransaction}]"]);
        }
    }
}

public static class SaleUploadMapper
{
    extension(Model.SaleUpload.SaleUpload model)
    {
        public SaleUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new SaleUploadDTO
                {
                    Header = new SaleHeaderUploadDTO()
                };

            return new SaleUploadDTO
            {
                Header = model.Header.ModelToDTO(),
                Items = [.. model.Items.Select(e => e.ModelToDTO())],
                Payment = model.Payment?.ModelToDTO(),
                FiscalData = model.FiscalData?.ModelToDTO(),
                TefTransaction = model.TefTransaction?.ModelToDTO()
            };
        }

        public SaleUploadDTO ModelToDTO()
        {
            if (model is null)
                return new SaleUploadDTO
                {
                    Header = new SaleHeaderUploadDTO()
                };

            return model.ShallowModelToDTO();
        }
    }

    extension(SaleUploadDTO saleUpload)
    {
        public Model.SaleUpload.SaleUpload DTOToModel()
        {
            return new()
            {
                Header = saleUpload.Header.DTOToModel(),
                Items = [.. (saleUpload.Items ?? []).Select(e => e.DTOToModel())],
                Payment = saleUpload.Payment?.DTOToModel(),
                FiscalData = saleUpload.FiscalData?.DTOToModel(),
                TefTransaction = saleUpload.TefTransaction?.DTOToModel()
            };
        }

        public Either<ValidationResult, Model.SaleUpload.SaleUpload> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(saleUpload);

            if (!Validator.TryValidateObject(saleUpload, context, validationResults, true))
            {
                var firstError = validationResults.First();

                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return saleUpload.DTOToModel();
        }
    }
}