using System;

namespace GreetingSystem.Core.Entities;

public class ScheduledJob : BaseEntity
{
    public int OccasionId { get; set; }
    public Occasion? Occasion { get; set; }
    
    public DateTime ScheduledTime { get; set; }
    
    // Status: Pending, Processing, Completed, Failed
    public string Status { get; set; } = "Pending";
    
    public DateTime? PickedTime { get; set; }
    public DateTime? ProcessedTime { get; set; }
    
    public string? ErrorMessage { get; set; }
}
