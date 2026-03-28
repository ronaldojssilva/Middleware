var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseMiddleware<PerformanceMiddleware>();

app.UseMiddleware<ExceptionHandlerMiddleware>();

app.Use(async (context, next) =>
{
    Console.WriteLine("Lambda Function Antes");

    await next();

    Console.WriteLine("Lambda Function Depois");
});

app.UseMiddleware<LoggingMiddleware>();

app.UseMiddleware<RequestLoggingMiddleware>();


app.MapGet("/teste", () => "Hello World Middleware!");

app.MapGet("/erro", () =>
{
    throw new Exception("Erro de teste");
});

app.Run();


public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("ExceptionHandlerMiddleware: inicio ");
        try
        {
            await _next(context);
            Console.WriteLine("ExceptionHandlerMiddleware: final sem exception ");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
            Console.WriteLine("ExceptionHandlerMiddleware: final com exception ");
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            error = "Erro inesperado",
        };

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return context.Response.WriteAsJsonAsync(response);
    }
}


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