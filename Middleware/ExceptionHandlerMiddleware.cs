internal class ExceptionHandlerMiddleware2
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware2> _logger;

    public ExceptionHandlerMiddleware2(
        RequestDelegate next,
        ILogger<ExceptionHandlerMiddleware2> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("ExceptionHandlerMiddleware2: inicio ");
        try
        {
            await _next(context);
            Console.WriteLine("ExceptionHandlerMiddleware2: final sem exception ");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred while processing the request.");
            await HandleExceptionAsync(context, ex);
            Console.WriteLine("ExceptionHandlerMiddleware2: final com exception ");
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

        var response = new
        {
            error = exception.Message, // Cuidado em produção.
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(response);
    }
}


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
