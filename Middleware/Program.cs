var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Use(async (context, next) =>
{
    Console.WriteLine("Antes");

    await next();

    Console.WriteLine("Depois");
});

app.UseMiddleware<LoggingMiddleware>();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/", () => "Hello World!");

app.Run();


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

        Console.WriteLine($"[REQUEST] {path}");

        await _next(context);

        var statusCode = context.Response.StatusCode;

        Console.WriteLine($"[RESPONSE] {statusCode}");
    }
}