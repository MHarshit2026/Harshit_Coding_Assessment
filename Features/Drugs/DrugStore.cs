using Harshit_Coding_Assessment.Storage;

namespace Harshit_Coding_Assessment.Features.Drugs;

public class DrugStore
{
    private readonly JsonFileStore<Drug> _store;

    public DrugStore(IWebHostEnvironment env)
    {
        var path = Path.Combine(env.ContentRootPath, "Data", "drugs.json");
        _store = new JsonFileStore<Drug>(path);
    }

    public Task<List<Drug>> GetAllAsync() => _store.ReadAllAsync();

    public async Task<List<Drug>> FindAsync(string? term)
    {
        var drugs = await _store.ReadAllAsync();

        if (string.IsNullOrWhiteSpace(term))
        {
            return drugs;
        }

        return drugs
            .Where(d => d.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                     || d.Brand.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<Drug?> FindByIdAsync(int id)
    {
        var drugs = await _store.ReadAllAsync();
        return drugs.FirstOrDefault(d => d.Id == id);
    }

    public Task<Drug> AddAsync(AddDrugRequest request)
    {
        return _store.MutateAsync(drugs =>
        {
            var drug = new Drug
            {
                Id = drugs.Count == 0 ? 1 : drugs.Max(d => d.Id) + 1,
                FullName = request.FullName,
                Notes = request.Notes,
                ExpiryDate = request.ExpiryDate,
                Quantity = request.Quantity,
                Price = request.Price,
                Brand = request.Brand
            };

            drugs.Add(drug);
            return drug;
        });
    }

    // Returns the updated drug, or null if it doesn't exist or stock is insufficient.
    public Task<Drug?> DeductStockAsync(int drugId, int quantitySold)
    {
        return _store.MutateAsync<Drug?>(drugs =>
        {
            var drug = drugs.FirstOrDefault(d => d.Id == drugId);
            if (drug is null || drug.Quantity < quantitySold)
            {
                return null;
            }

            drug.Quantity -= quantitySold;
            return drug;
        });
    }
}
