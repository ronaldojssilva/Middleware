//app.UseMiddleware<PerformanceMiddleware>();

//app.Use(async (context, next) =>
//{
//    Console.WriteLine("Lambda Function Antes");

//    await next();

//    Console.WriteLine("Lambda Function Depois");
//});

//app.UseMiddleware<LoggingMiddleware>();

//app.UseMiddleware<RequestLoggingMiddleware>();



//app.MapGet("/erro", () =>
//{
//    throw new Exception("Erro de teste");
//});



public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    public PerformanceMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("[PerformanceMiddleware: PERFORMANCE] inicio ");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        await _next(context);
        watch.Stop();
        var elapsedMs = watch.ElapsedMilliseconds;
        Console.WriteLine($"[PerformanceMiddleware: PERFORMANCE] {context.Request.Path} took {elapsedMs} ms");
    }
}
