//app.Use(async (context, next) =>
//{
//    Console.WriteLine("Lambda Function Antes");

//    await next();

//    Console.WriteLine("Lambda Function Depois");
//});

//app.UseMiddleware<LoggingMiddleware>();

//app.UseMiddleware<RequestLoggingMiddleware>();





internal class HealthCheckMiddleware
{
    private readonly RequestDelegate _next;

    public HealthCheckMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("HealthCheckMiddleware: inicio ");

        if (context.Request.Path == "/health")
        {
            context.Response.StatusCode = 200;

            await context.Response.WriteAsync("Healthy");
            Console.WriteLine("HealthCheckMiddleware: final com short-circuit ");
            return; // short-circuit
        }

        await _next(context);

        Console.WriteLine("HealthCheckMiddleware: final sem short-circuit ");
    }
}