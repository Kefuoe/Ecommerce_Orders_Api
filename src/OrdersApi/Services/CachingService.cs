using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using OrdersApi.interfaces;

namespace OrdersApi.Services;


public class HybridCache : ICache
{
    private readonly IMemoryCache _memory;
    private readonly IDistributedCache _distributed;
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public HybridCache(IMemoryCache memory, IDistributedCache distributed)
    {
        _memory = memory;
        _distributed = distributed;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        if (_memory.TryGetValue(key, out T cached)) return cached;
        var bytes = await _distributed.GetAsync(key, ct);
        if (bytes is null) return default;
        var value = JsonSerializer.Deserialize<T>(bytes, JsonOpts);
        if (value is not null) _memory.Set(key, value, TimeSpan.FromMinutes(1));
        return value;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
    {
        _memory.Set(key, value, TimeSpan.FromMinutes(1));
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value, JsonOpts);
        await _distributed.SetAsync(key, bytes, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl }, ct);
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        _memory.Remove(key);
        await _distributed.RemoveAsync(key, ct);
    }
}
