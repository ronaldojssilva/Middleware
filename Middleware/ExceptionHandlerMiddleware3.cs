internal class ExceptionHandlerMiddleware3
{
    private readonly RequestDelegate _next;
    private readonly IEnumerable<IExceptionHandler> _handlers;
    private ILogger<ExceptionHandlerMiddleware3> _logger;

    public ExceptionHandlerMiddleware3(
        RequestDelegate next,
        IEnumerable<IExceptionHandler> handlers,
        ILogger<ExceptionHandlerMiddleware3> logger)
    {
        _next = next;
        _handlers = handlers;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("ExceptionHandlerMiddleware3: inicio ");
        try
        {
            await _next(context);
            Console.WriteLine("ExceptionHandlerMiddleware3: final sem exception ");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado.");

            var handler = _handlers.FirstOrDefault(h => h.CanHandle(ex));
            if (handler != null)
            {
                await handler.HandleAsync(context, ex);
            }
            Console.WriteLine("ExceptionHandlerMiddleware3: final com exception ");
        }
    }
}

internal interface IExceptionHandler
{
    bool CanHandle(Exception exception);

    Task HandleAsync(HttpContext context, Exception exception);
}

internal abstract class ExceptionHandlerBase : IExceptionHandler
{
    public abstract bool CanHandle(Exception exception);

    public abstract Task HandleAsync(HttpContext context, Exception exception);

    public Task WriteResponse(HttpContext context, int statusCode, object response)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(response);
    }
}

internal class ArgumentExceptionHandler : ExceptionHandlerBase
{
    public override bool CanHandle(Exception exception) => exception is ArgumentException;

    public override Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        var response = new
        {
            error = exception.Message,
        };

        return WriteResponse(context, StatusCodes.Status400BadRequest, response);
    }
}

internal class NotFoundExceptionHandler : ExceptionHandlerBase
{
    public override bool CanHandle(Exception exception) => exception is KeyNotFoundException;

    public override Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        var response = new
        {
            error = "Recurso não encontrado",
        };

        return WriteResponse(context, StatusCodes.Status404NotFound, response);
    }
}

internal class DefaultExceptionHandler : ExceptionHandlerBase
{
    public override bool CanHandle(Exception exception) => true;

    public override Task HandleAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var response = new
        {
            error = "Erro inesperado",
        };

        return WriteResponse(context, StatusCodes.Status500InternalServerError, response);
    }
}
