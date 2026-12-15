using System.Collections.Concurrent;
namespace Cache.Api;

public interface ICache
{
  void Set(string key, CacheEntry cacheEntry);
  T? Get<T>(string key);

  void RemoveExpiredJobs();
  
  void Clear();
}

public sealed class InMemoryCache : ICache
{
  private ConcurrentDictionary<string, CacheEntry> _objects = new();
  
  public void Set(string key, CacheEntry cacheEntry)
  {
      _objects.AddOrUpdate(key, cacheEntry, 
        (k, v) => cacheEntry);
  }

  public T? Get<T>(string key)
  {
    if (!_objects.TryGetValue(key, out var cacheEntry))
    {
      return default;
    }
    return (T)cacheEntry.Value;
  }

  public void RemoveExpiredJobs()
  {
    var now = DateTime.UtcNow;
    foreach (var @object in _objects)
    {
       if (@object.Value.ExpireAt < now){
          _objects.TryRemove(@object.Key, out _);}
    }
  }

  public void Clear()
  {
   _objects.Clear();
  }
}

public class CacheEntry
{
  public required object Value { get; set; }
  public required DateTimeOffset ExpireAt { get; set; }
}

public class ExpireCacheBackgroundJob: BackgroundService
{
  private readonly ICache _cache;

  public ExpireCacheBackgroundJob(ICache cache)
  {
    _cache = cache;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

    try
    {
      while (await timer.WaitForNextTickAsync(stoppingToken))
      {
        _cache.RemoveExpiredJobs();
      }
    }
    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
    {
      // Application is shutting down.
    }
  }

}