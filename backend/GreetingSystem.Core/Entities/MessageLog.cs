using System;

namespace GreetingSystem.Core.Entities;

public class MessageLog : BaseEntity
{
    public int OccasionId { get; set; }
    public Occasion? Occasion { get; set; }
    
    public string DeliveredTo { get; set; } = string.Empty; // Group ID or Contact number
    public string MessagePayload { get; set; } = string.Empty; // Raw JSON or Text that was sent
    
    // Success, Failed
    public string Status { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
