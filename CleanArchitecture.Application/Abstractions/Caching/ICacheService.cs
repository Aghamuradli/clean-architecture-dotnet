namespace CleanArchitecture.Application.Abstractions.Caching;

/// <summary>
/// Simple distributed cache abstraction — Redis in production, in-memory in dev.
/// Fail-open: if the cache backend is unavailable, reads fall through to the
/// factory instead of throwing, so the application keeps working.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Returns the cached value for <paramref name="key"/>, or runs
    /// <paramref name="factory"/>, caches its result, and returns it.
    /// </summary>
    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? ttl = null,
        CancellationToken cancellationToken = default);

    /// <summary>Removes a single cache entry.</summary>
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}
