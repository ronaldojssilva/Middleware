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


public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("LoggingMiddleware antes");
        await _next(context);
        Console.WriteLine("LoggingMiddleware depois");
    }
}