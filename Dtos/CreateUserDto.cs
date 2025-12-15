using System.ComponentModel.DataAnnotations;
using UsersApi.Models;

namespace UsersApi.Dtos
{
  public class CreateUserDto
  {
    [Required]
    public string FirstName { get; set; } = "";
    [Required]
    public string LastName { get; set; } = "";
    [Required]
    [RegularExpression(@"^$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
    ErrorMessage = "Invalid Email Format")]
    public string EmailAddress { get; set; } = "";
    public string? PhoneNumber { get; set; } = "";
    public string? Address { get; set; } = "";
    public string? CountryCode { get; set; } = "";
    public ContactMethod PreferredContactMethod { get; set; }
    [Range(0, 100)]
    public decimal? SalesOpportunity { get; set; } = 0;
  }
}