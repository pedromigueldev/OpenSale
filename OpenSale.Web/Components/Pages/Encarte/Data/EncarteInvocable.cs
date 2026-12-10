using Coravel.Invocable;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;

namespace OpenSale.Web.Services;

public class EncarteInvocable(IDbContextFactory<ApiContext> dbContextFactory, ILogger<EncarteInvocable> logger) : IInvocable
{
    public async Task Invoke()
    {
        var startTime = DateTime.UtcNow;
        logger.LogInformation("Encarte routine started at {StartTime}", startTime);

        int encartesStarted = 0;
        int encartesEnded = 0;
        int productsUpdated = 0;
        var errors = new List<string>();

        try
        {
            await using var dbContext = await dbContextFactory.CreateDbContextAsync();

            var todayUtc = DateTime.UtcNow.Date;
            logger.LogInformation("Processing encartes for date {Today}", todayUtc);

            await using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var encartesStarting = await dbContext.Encarte
                    .Include(e => e.Items)
                        .ThenInclude(i => i.Product)
                    .Include(e => e.EncarteStores)
                        .ThenInclude(es => es.Store)
                    .IgnoreQueryFilters()
                    .Where(e => e.StartDate.Date == todayUtc && (e.EncarteStatus == Model.Status.ACTIVE || e.EncarteStatus == Model.Status.PENDING))
                    .ToListAsync();

                var encartesEnding = await dbContext.Encarte
                    .Include(e => e.Items)
                        .ThenInclude(i => i.Product)
                    .Include(e => e.EncarteStores)
                        .ThenInclude(es => es.Store)
                    .IgnoreQueryFilters()
                    .Where(e => e.EndDate.Date < todayUtc && (e.EncarteStatus == Model.Status.ACTIVE || e.EncarteStatus == Model.Status.PENDING))
                    .ToListAsync();

                foreach (var encarte in encartesEnding)
                {
                    try
                    {
                        foreach (var item in encarte.Items)
                        {
                            foreach (var encarteStore in encarte.EncarteStores)
                            {
                                var productPrice = await dbContext.ProductPrice
                                    .FirstOrDefaultAsync(pp => pp.ProductId == item.Product.Id && pp.StoreId == encarteStore.Store.Id);

                                if (productPrice != null)
                                {
                                    productPrice.OfferPrice = 0;
                                    productPrice.OfferPrice2 = 0;
                                    productPrice.OfferPrice3 = 0;
                                    productsUpdated++;
                                }
                            }
                        }

                        encarte.EncarteStatus = Model.Status.INACTIVE;
                        encartesEnded++;
                        logger.LogInformation("Ending encarte {EncarteId} with description {Description}", encarte.ShortId, encarte.Description);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error ending encarte {EncarteId}: {ErrorMessage}", encarte.ShortId, ex.Message);
                        errors.Add($"Error ending encarte {encarte.ShortId}: {ex.Message}");
                    }
                }

                foreach (var encarte in encartesStarting)
                {
                    try
                    {
                        foreach (var item in encarte.Items)
                        {
                            foreach (var encarteStore in encarte.EncarteStores)
                            {
                                var productPrice = await dbContext.ProductPrice
                                    .FirstOrDefaultAsync(pp => pp.ProductId == item.Product.Id && pp.StoreId == encarteStore.Store.Id);

                                if (productPrice != null)
                                {
                                    productPrice.OfferPrice = item.Price;
                                    productsUpdated++;
                                }
                                else
                                {
                                    logger.LogWarning("Product price not found for ProductId {ProductId} in Store {StoreId}", item.Product.Id, encarteStore.Store.ShortId);
                                    errors.Add($"Product price not found for ProductId {item.Product.Id} in Store {encarteStore.Store.ShortId}");
                                }
                            }
                        }

                        encarte.EncarteStatus = Model.Status.ACTIVE;
                        encartesStarted++;
                        logger.LogInformation("Starting encarte {EncarteId} with description {Description}", encarte.ShortId, encarte.Description);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error starting encarte {EncarteId}: {ErrorMessage}", encarte.ShortId, ex.Message);
                        errors.Add($"Error starting encarte {encarte.ShortId}: {ex.Message}");
                    }
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                logger.LogInformation("Transaction committed successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                logger.LogError(ex, "Transaction failed, rolling back all changes");
                throw;
            }

            var endTime = DateTime.UtcNow;
            var duration = endTime - startTime;

            logger.LogInformation(@"
========================================
ENCARTE ROUTINE EXECUTION SUMMARY
========================================
Start Time:        {StartTime}
End Time:          {EndTime}
Duration:          {Duration}
Encartes Started:  {EncartesStarted}
Encartes Ended:    {EncartesEnded}
Products Updated:  {ProductsUpdated}
Errors:            {ErrorCount}
========================================",
                startTime.ToString("yyyy-MM-dd HH:mm:ss"),
                endTime.ToString("yyyy-MM-dd HH:mm:ss"),
                duration.ToString(@"hh\:mm\:ss"),
                encartesStarted,
                encartesEnded,
                productsUpdated,
                errors.Count);

            if (errors.Count > 0)
            {
                logger.LogWarning("Errors encountered during execution:");
                foreach (var error in errors)
                {
                    logger.LogWarning("  - {Error}", error);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Critical error in Encarte routine execution");
            Console.WriteLine($"Encarte job failed to execute: {ex.Message}");
        }
    }
}