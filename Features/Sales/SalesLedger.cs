using Harshit_Coding_Assessment.Features.Drugs;
using Harshit_Coding_Assessment.Storage;

namespace Harshit_Coding_Assessment.Features.Sales;

public class SalesLedger
{
    private readonly JsonFileStore<SaleRecord> _store;
    private readonly DrugStore _drugStore;

    public SalesLedger(IWebHostEnvironment env, DrugStore drugStore)
    {
        var path = Path.Combine(env.ContentRootPath, "Data", "sales.json");
        _store = new JsonFileStore<SaleRecord>(path);
        _drugStore = drugStore;
    }

    public Task<List<SaleRecord>> GetAllAsync() => _store.ReadAllAsync();

    // Returns null when the drug doesn't exist or there isn't enough stock on hand.
    public async Task<SaleRecord?> RecordAsync(SellRequest request)
    {
        if (request.QuantitySold <= 0)
        {
            return null;
        }

        var drug = await _drugStore.FindByIdAsync(request.DrugId);
        if (drug is null)
        {
            return null;
        }

        var updatedDrug = await _drugStore.DeductStockAsync(request.DrugId, request.QuantitySold);
        if (updatedDrug is null)
        {
            return null;
        }

        return await _store.MutateAsync(sales =>
        {
            var sale = new SaleRecord
            {
                Id = sales.Count == 0 ? 1 : sales.Max(s => s.Id) + 1,
                DrugId = drug.Id,
                DrugName = drug.FullName,
                QuantitySold = request.QuantitySold,
                TotalPrice = drug.Price * request.QuantitySold,
                SoldAtUtc = DateTime.UtcNow
            };

            sales.Add(sale);
            return sale;
        });
    }
}
