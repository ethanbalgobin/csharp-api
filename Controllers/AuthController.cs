using Microsoft.AspNetCore.Mvc;
using UsersApi.Services;

namespace UsersApi.Controllers
{
  [ApiController]
  [Route("developer")]
  public class AuthController : ControllerBase
  {
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;

    public AuthController(IConfiguration configuration, TokenService tokenService)
    {
      _configuration = configuration;
      _tokenService = tokenService;
    }

    [HttpPost("credentials")]
    [Consumes("application/x-www-form-urlencoded")]
    public IActionResult Login([FromForm] ClientLoginRequest request)
    {
      if (request.GrantType != "client_credentials")
      {
        return BadRequest(new { error = "unsupported_grant_type" });
      }

      var storedClientId = _configuration["ClientCredentials:ClientId"];
      var storedSecret = _configuration["ClientCredentials:ClientSecret"];

      if (request.ClientId != storedClientId || request.ClientSecret != storedSecret)
      {
        return Unauthorized(new { error = "invalid_client" });
      }

      var token = _tokenService.GenerateToken(request.ClientId);

      return Ok(new
      {
        access_token = token,
        token_type = "Bearer",
        expires_in = 3600
      });
    }
  }

  public class ClientLoginRequest
  {
    [FromForm(Name = "client_id")]
    public string ClientId { get; set; } = string.Empty;

    [FromForm(Name = "client_secret")]
    public string ClientSecret { get; set; } = string.Empty;

    [FromForm(Name = "grant_type")]
    public string GrantType { get; set; } = string.Empty;

    [FromForm(Name = "resource")]
    public string? Resource { get; set; }
  }
}