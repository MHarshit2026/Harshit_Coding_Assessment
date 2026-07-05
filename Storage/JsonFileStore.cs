using System.Text.Json;

namespace Harshit_Coding_Assessment.Storage;

// Generic async read/write wrapper around a single JSON file holding a list of T.
// Both the drug catalog and the sales ledger reuse this instead of each rolling
// their own file-handling logic.
public class JsonFileStore<T>
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonFileStore(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<T>> ReadAllAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<T>();
            }

            await using var stream = File.OpenRead(_filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, Options);
            return items ?? new List<T>();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task WriteAllAsync(List<T> items)
    {
        await _semaphore.WaitAsync();
        try
        {
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, items, Options);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    // Runs a read-modify-write cycle under the same lock so callers can't race each other.
    public async Task<TResult> MutateAsync<TResult>(Func<List<T>, TResult> mutation)
    {
        await _semaphore.WaitAsync();
        try
        {
            var items = await ReadAllInternalAsync();
            var result = mutation(items);
            await WriteAllInternalAsync(items);
            return result;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<List<T>> ReadAllInternalAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<T>();
        }

        await using var stream = File.OpenRead(_filePath);
        var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, Options);
        return items ?? new List<T>();
    }

    private async Task WriteAllInternalAsync(List<T> items)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, items, Options);
    }
}
