using System.Collections.Generic;

namespace GreetingSystem.Core.Entities;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    
    // WhatsApp Mobile Number (e.g. +919000000000)
    public string? MobileNumber { get; set; }
    
    // Relative or Absolute URL / path to user profile image
    public string? ProfileImage { get; set; }

    public ICollection<Occasion> Occasions { get; set; } = new List<Occasion>();
}
