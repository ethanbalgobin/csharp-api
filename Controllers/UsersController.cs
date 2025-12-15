using UsersApi.Dtos;
using UsersApi.Models;
using UsersApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace UsersApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Gets all users from the database 
        /// </summary>
        /// <returns>A list of all users that exist and their attributes</returns>
        [Authorize]
        [HttpGet]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult<List<User>>> Get([FromQuery] bool? includeDeleted)
        {
            var users = await _userService.GetAllUsers(includeDeleted);
            return Ok(users);
        }

        [Authorize]
        [HttpGet("id/{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound();
            }

            if (user.IsDeleted)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpGet("email/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            var user = await _userService.GetUserByEmail(email);

            if (user == null)
            {
                return NotFound();
            }

            if (user.IsDeleted)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] UpdateUserDto request)
        {
            var result = await _userService.UpdateUser(id, request);

            if (result.Success)
            {
                return Ok(result.Data);
            }

            return result.ErrorType switch
            {
                ServiceErrorType.Validation => BadRequest(new { message = result.Message }),
                ServiceErrorType.Conflict => Conflict(new { message = result.Message }),
                ServiceErrorType.NotFound => NotFound(new { message = result.Message }),
                _ => StatusCode(500, new { message = "An error occurred updating the user." })
            };
        }

        [Authorize]
        [HttpPost("/users")]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult<User>> CreateUser(CreateUserDto request)
        {
            var result = await _userService.CreateUser(request);

            if (!result.Success)
            {
                return result.ErrorType switch
                {
                    ServiceErrorType.Conflict => Conflict(new { message = result.Message }),
                    ServiceErrorType.Validation => BadRequest(new { message = result.Message }),
                    _ => StatusCode(500, new { message = "An unexpected error occured" })
                };
            }

            return CreatedAtAction(nameof(Get), new { id = result.Data!.UserId }, result.Data);

        }

        [Authorize]
        [HttpDelete("{id:int}")]
        [EnableRateLimiting("fixed")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUser(id);

            if (result.Success)
            {
                return NoContent();
            }

            return result.ErrorType switch
            {
                ServiceErrorType.NotFound => NotFound(new { message = result.Message }),
                ServiceErrorType.Conflict => Conflict(new { message = result.Message }),
                ServiceErrorType.Validation => BadRequest(new { message = result.Message }),
                _ => StatusCode(500, new { message = "An unexpected error occured" })
            };
        }
    }
}