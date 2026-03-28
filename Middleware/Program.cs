var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IExceptionHandler, ArgumentExceptionHandler>();
builder.Services.AddSingleton<IExceptionHandler, NotFoundExceptionHandler>();
builder.Services.AddSingleton<IExceptionHandler, DefaultExceptionHandler>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlerMiddleware4>();
//app.UseMiddleware<HealthCheckMiddleware2>();


//app.UseMiddleware<PerformanceMiddleware>();

//app.Use(async (context, next) =>
//{
//    Console.WriteLine("Lambda Function Antes");

//    await next();

//    Console.WriteLine("Lambda Function Depois");
//});

//app.UseMiddleware<LoggingMiddleware>();

//app.UseMiddleware<RequestLoggingMiddleware>();


app.Map("/health", healthApp =>
{
    healthApp.Run(async context =>
    {
        await context.Response.WriteAsync("Healthy");
    });
});

app.MapGet("/teste", () => "Hello World Middleware!");

//app.MapGet("/erro", () =>
//{
//    throw new Exception("Erro de teste");
//});

app.Run();

