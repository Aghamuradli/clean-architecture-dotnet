using System.Text.Json;
using CleanArchitecture.Application.Abstractions.Caching;
using Microsoft.Extensions.Caching.Distributed;

namespace CleanArchitecture.Infrastructure.Services.Caching;

/// <summary>
/// <see cref="ICacheService"/> over <see cref="IDistributedCache"/>. Every backend
/// call is wrapped so a cache outage degrades to "go to the source" rather than
/// failing the request.
/// </summary>
public sealed class CacheService : ICacheService
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(5);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IDistributedCache _cache;

    public CacheService(IDistributedCache cache) => _cache = cache;

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var cached = await _cache.GetStringAsync(key, cancellationToken);
            if (cached is not null)
            {
                var value = JsonSerializer.Deserialize<T>(cached, JsonOptions);
                if (value is not null)
                    return value;
            }
        }
        catch
        {
            // Cache unavailable — fall through to the source.
        }

        var fresh = await factory(cancellationToken);

        if (fresh is not null)
        {
            try
            {
                var serialized = JsonSerializer.Serialize(fresh, JsonOptions);
                await _cache.SetStringAsync(
                    key,
                    serialized,
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl ?? DefaultTtl },
                    cancellationToken);
            }
            catch
            {
                // Best-effort write; ignore cache failures.
            }
        }

        return fresh;
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _cache.RemoveAsync(key, cancellationToken);
        }
        catch
        {
            // Ignore cache failures.
        }
    }
}
