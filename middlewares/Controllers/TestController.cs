using Microsoft.AspNetCore.Mvc;

namespace middlewares.Controllers;

[ApiController]
[Route("[controller]")]
public class TestController : ControllerBase
{

    [HttpPost("test")]
    public async Task<string> Get()
    {
        using var reader = new StreamReader(Request.Body, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        Console.WriteLine(body);
        
        return body;
    }
}