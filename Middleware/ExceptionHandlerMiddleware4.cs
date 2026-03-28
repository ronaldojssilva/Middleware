using Microsoft.AspNetCore.Http.HttpResults;

internal class ExceptionHandlerMiddleware4
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware4> _logger;

    public ExceptionHandlerMiddleware4(
        RequestDelegate next, 
        ILogger<ExceptionHandlerMiddleware4> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("ExceptionHandlerMiddleware4: inicio ");
        try
        {
            await _next(context);
            Console.WriteLine("ExceptionHandlerMiddleware4: final sem exception ");
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "Erro de domínio não tratado.");

            await WriteResponse(context, ex.StatusCode, ex.ToResponse());

            Console.WriteLine("ExceptionHandlerMiddleware4: final com exception de domínio ");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado.");

            await WriteResponse(context, StatusCodes.Status500InternalServerError, new { error = "INTERNAL_SERVER_ERROR" });

            Console.WriteLine("ExceptionHandlerMiddleware4: final com exception genérica ");
        }
    }

    private Task WriteResponse(HttpContext context, int statusCode, object response)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(response);
    }
}

internal sealed class UserNotFoundException : DomainException
{
    private readonly Guid _userId;

    public UserNotFoundException(Guid userId)
    {
        _userId = userId;
    }

    internal override int StatusCode => StatusCodes.Status404NotFound;

    internal override object ToResponse()
        => new
        {
            error = "USER_NOT_FOUND",
            Message = "Usuário não encontrado",
            userId = _userId
        };
}

internal sealed class ValidationException : DomainException
{
    private readonly string _message;
    
    public ValidationException(string message)
    {
        _message = message;
    }

    internal override int StatusCode => StatusCodes.Status400BadRequest;
    
    internal override object ToResponse()
        => new
        {
            error = "VALIDATION_ERROR",
            Message = _message
        };
}

internal abstract class DomainException : Exception
{
    internal abstract int StatusCode { get; }

    internal abstract object ToResponse();
}
