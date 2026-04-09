namespace GreetingSystem.Core.Entities;

public class MessageTemplate : BaseEntity
{
    // E.g., 'Birthday', 'Anniversary'
    public string OccasionType { get; set; } = string.Empty;
    
    // E.g., "Wishing you a very Happy Birthday, {{EmployeeName}} 🎉"
    public string TemplateText { get; set; } = string.Empty;
    
    public string? DefaultImageUrl { get; set; }
}
