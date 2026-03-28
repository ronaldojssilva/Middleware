internal class HealthCheckMiddleware2
{
    private readonly RequestDelegate _next;
    private readonly PathString _healthPath = "/health";

    public HealthCheckMiddleware2(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("HealthCheckMiddleware2: inicio ");
        if (IsHealthCheck(context))
        {
            await HandleHealth(context);
            return; // short-circuit
        }
        await _next(context);
        Console.WriteLine("HealthCheckMiddleware2: final sem short-circuit ");
    }

    private static async Task HandleHealth(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        await context.Response.WriteAsync("Healthy");
        Console.WriteLine("HealthCheckMiddleware2: final com short-circuit ");
    }

    private bool IsHealthCheck(HttpContext context)
    {
        return context.Request.Path.Equals(_healthPath, StringComparison.OrdinalIgnoreCase);
    }
}