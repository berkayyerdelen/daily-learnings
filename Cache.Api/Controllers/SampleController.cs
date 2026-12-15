using Microsoft.AspNetCore.Mvc;

namespace Cache.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class SampleController : ControllerBase
{

    private readonly ICache _cache;

    public SampleController(ICache cache)
    {
        _cache = cache;
    }

    [HttpGet]
    public Person Get([FromQuery] string key)
    {
        _cache.Set(key, new CacheEntry()
        {
            ExpireAt = DateTime.Now.AddSeconds(10),
            Value = new Person() { Name =  "Berkay", LastName = "Yerdelen" }
        });
        
        var data =  _cache.Get<Person>(key);

        return data!;
    }
}

public class Person
{
    public string Name { get; set; }
    public string LastName { get; set; }
}