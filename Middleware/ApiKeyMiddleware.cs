using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace UsersApi.Middleware
{
  public class ApiKeyMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
      _next = next;
      _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      var protectedMethods = new[] { "POST", "PUT", "DELETE" };

      if (protectedMethods.Contains(context.Request.Method.ToUpper()))
      {
        if (!context.Request.Headers.TryGetValue("x-api-key", out var extractedApiKey))
        {
          context.Response.StatusCode = 401;
          await context.Response.WriteAsync("API Key was not provided");
          return;
        }

        var serverApiKey = _configuration["GlobalApiKey"];

        if (!string.Equals(extractedApiKey, serverApiKey))
        {
          context.Response.StatusCode = 403;
          await context.Response.WriteAsync("Unauthorized client");
          return;
        }
      }
      await _next(context);
    }
  }
}