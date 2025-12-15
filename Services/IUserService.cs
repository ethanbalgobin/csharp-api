using UsersApi.Dtos;
using UsersApi.Models;

namespace UsersApi.Services
{
  public interface IUserService
  {
    Task<List<User>> GetAllUsers(bool? includeDeleted);
    Task<User?> GetUserById(int id);
    Task<User?> GetUserByEmail(string email);
    Task<ServiceResult<User>> UpdateUser(int id, UpdateUserDto request);
    Task<ServiceResult<User>> CreateUser(CreateUserDto request);
    Task<ServiceResult<bool>> DeleteUser(int id);
  }
}