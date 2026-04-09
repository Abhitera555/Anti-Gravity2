using System;
using System.Collections.Generic;

namespace GreetingSystem.Core.Entities;

public class Occasion : BaseEntity
{
    public string OccasionType { get; set; } = string.Empty; // Birthday, Anniversary, Festival, etc.
    public DateTime OccasionDate { get; set; }
    
    // For single employee specific occasions
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    
    // Custom message for this occasion overriding defaults
    public string? CustomMessageTemplate { get; set; }
    
    // Greeting Banner image stored in local wwwroot or Media ID
    public string? ImageUrl { get; set; }

    // Navigation to scheduled jobs and logs
    public ICollection<ScheduledJob> ScheduledJobs { get; set; } = new List<ScheduledJob>();
    public ICollection<MessageLog> MessageLogs { get; set; } = new List<MessageLog>();
}
