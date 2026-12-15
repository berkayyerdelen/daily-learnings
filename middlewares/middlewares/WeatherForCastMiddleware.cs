namespace middlewares.middlewares;

public class WeatherForCastMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // 30 KB üzeri içerik geçici dosyaya taşınabilir.
        // Maksimum buffer limiti: 15 MB.
        context.Request.EnableBuffering(
            bufferThreshold: 30 * 1024,
            bufferLimit: 15 * 1024 * 1024);

        using var reader = new StreamReader(
            context.Request.Body,
            leaveOpen: true);

        var body = await reader.ReadToEndAsync();

        Console.WriteLine($"Body length: {body.Length}");
        Console.WriteLine($"Body stream type: {context.Request.Body.GetType().Name}");
        Console.WriteLine($"Can seek: {context.Request.Body.CanSeek}");
        Console.WriteLine($"ASPNETCORE_TEMP: {Environment.GetEnvironmentVariable("ASPNETCORE_TEMP")}");
        Console.WriteLine($"System Temp: {Path.GetTempPath()}");
        // Controller'ın body'yi yeniden okuyabilmesi için.
        context.Request.Body.Position = 0;

        await next(context);
    }
}