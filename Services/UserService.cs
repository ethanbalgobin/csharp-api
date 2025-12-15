using Microsoft.EntityFrameworkCore;
using UsersApi.Data;
using UsersApi.Dtos;
using UsersApi.Models;

namespace UsersApi.Services
{
  public class UserService : IUserService
  {
    // this holds the db connection
    private readonly AppDbContext _context;

    // This is where dependency injection happens
    // When the app starts, .NET will inject the ready to use db context
    public UserService(AppDbContext context)
    {
      _context = context;
    }

    // Contracts
    public async Task<List<User>> GetAllUsers(bool? includeDeleted)
    {

      var query = _context.Users.AsQueryable();

      if (includeDeleted != true)
      {
        query = query.Where(u => u.IsDeleted == false);
      }

      return await query.ToListAsync();
    }

    public async Task<User?> GetUserById(int id)
    {
      return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetUserByEmail(string email)
    {
      return await _context.Users.FirstOrDefaultAsync(u => u.EmailAddress == email);
    }

    public async Task<ServiceResult<User>> UpdateUser(int id, UpdateUserDto request)
    {
      var result = new ServiceResult<User>();
      var user = await _context.Users.FindAsync(id);

      if (user != null)
      {
        user.FirstName = string.IsNullOrWhiteSpace(request.FirstName) ? user.FirstName : request.FirstName;
        user.LastName = string.IsNullOrWhiteSpace(request.LastName) ? user.LastName : request.LastName;
        user.EmailAddress = string.IsNullOrWhiteSpace(request.EmailAddress) ? user.EmailAddress : request.EmailAddress;
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? user.PhoneNumber : request.PhoneNumber;
        user.Address = string.IsNullOrWhiteSpace(request.Address) ? user.Address : request.Address;
        user.CountryCode = string.IsNullOrEmpty(request.CountryCode) ? user.CountryCode : request.CountryCode;
        user.PreferredContactMethod = request.PreferredContactMethod ?? user.PreferredContactMethod;
        user.SalesOpportunity = request.SalesOpportunity ?? user.SalesOpportunity;

        user.FullName = $"{user.FirstName} {user.LastName}";

        await _context.SaveChangesAsync();
        
        result.Data = user;
        result.Message = "User updated successfully.";
        return result;
      }
      else
      {
        // Upsert

        // 1. Validate Required Fields
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.EmailAddress))
        {
          result.Success = false;
          result.ErrorType = ServiceErrorType.Validation;
          result.Message = "First Name, Last Name, and Email are required when creating a new user.";
          return result;
        }

        // 2. Map to Create DTO
        var newCreateRequest = new CreateUserDto
        {
          FirstName = request.FirstName!,
          LastName = request.LastName!,
          EmailAddress = request.EmailAddress!,
          PhoneNumber = request.PhoneNumber,
          Address = request.Address,
          CountryCode = request.CountryCode,
          PreferredContactMethod = request.PreferredContactMethod ?? ContactMethod.None,
          SalesOpportunity = request.SalesOpportunity
        };

        // 3. Delegate logic to CreateUser
        return await CreateUser(newCreateRequest);
      }
    }
    public async Task<ServiceResult<User>> CreateUser(CreateUserDto request)
    {

      var result = new ServiceResult<User>();

      var emailExists = await _context.Users.AnyAsync(u => u.EmailAddress == request.EmailAddress);

      if (emailExists)
      {
        result.Success = false;
        result.ErrorType = ServiceErrorType.Conflict;
        result.Message = "A user with this email address already exists.";
        return result;
      }

      var user = new User
      {
        FirstName = request.FirstName,
        LastName = request.LastName,
        FullName = $"{request.FirstName} {request.LastName}",
        EmailAddress = request.EmailAddress,
        PhoneNumber = request.PhoneNumber ?? "",
        Address = request.Address ?? "",
        CountryCode = request.CountryCode ?? "",
        PreferredContactMethod = request.PreferredContactMethod,
        SalesOpportunity = request.SalesOpportunity ?? 0
      };

      await _context.Users.AddAsync(user);
      await _context.SaveChangesAsync();

      result.Data = user;
      return result;

    }

    public async Task<ServiceResult<bool>> DeleteUser(int id)
    {
      var result = new ServiceResult<bool>();
      var user = await _context.Users.FindAsync(id);

      if (user == null)
      {
        result.Success = false;
        result.ErrorType = ServiceErrorType.NotFound;
        result.Message = "User not found";
        return result;
      }

      // Enterprise Rule: if user has a sales opportunity >= 50%, they cannot be deleted.
      if (user.SalesOpportunity > 50)
      {
        result.Success = false;
        result.ErrorType = ServiceErrorType.Conflict;
        result.Message = $"Delete failed. User with id: {user.UserId} and email: ${user.EmailAddress} has a sales opportunity of {user.SalesOpportunity}.";
        return result;
      }

      user.IsDeleted = true;
      await _context.SaveChangesAsync();

      result.Data = true;
      result.Message = "User deleted successfully";
      return result;
    }
  }
}