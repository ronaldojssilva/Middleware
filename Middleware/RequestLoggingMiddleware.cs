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


public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;

        Console.WriteLine($"RequestLoggingMiddleware: [REQUEST] {path}");

        await _next(context);

        var statusCode = context.Response.StatusCode;

        Console.WriteLine($"RequestLoggingMiddleware: [RESPONSE] {statusCode}");
    }
}
