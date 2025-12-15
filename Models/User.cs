namespace UsersApi.Models
{
  public class User
  {
    public int UserId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string EmailAddress { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public bool IsDeleted { get; set; }
    
    

    // Enum
    public ContactMethod PreferredContactMethod { get; set; }

    public decimal SalesOpportunity { get; set; }

  }

  public enum ContactMethod
  {
    None = 0,
    Phone = 1,
    Email = 2
  }
}