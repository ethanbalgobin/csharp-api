using System.ComponentModel.DataAnnotations;
using UsersApi.Models;

namespace UsersApi.Dtos
{
  public class UpdateUserDto
  {
    public string? FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; } = string.Empty;
    [RegularExpression(@"^$|^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", 
    ErrorMessage = "Invalid Email Format")]
    public string? EmailAddress { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public string? CountryCode { get; set; } = string.Empty;
    public ContactMethod? PreferredContactMethod { get; set; }
    [Range(0, 100)]
    public decimal? SalesOpportunity { get; set; }
  }
}