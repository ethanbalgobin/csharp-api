using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace UsersApi.Middleware
{
  public class ExceptionMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
      _next = next;
      _logger = logger;
      _env = env;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
      try
      {
        await _next(context);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Something went wrong: {Message}", ex.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = _env.IsDevelopment()
          ? new { StatusCode = 500, Message = ex.Message, StackTrace = ex.StackTrace?.ToString() }
          : new { StatusCode = 500, Message = "Internal Server Error", StackTrace = (string?)null };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
      }
    }
  }
}