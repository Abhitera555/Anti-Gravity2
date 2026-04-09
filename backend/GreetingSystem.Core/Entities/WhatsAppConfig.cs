namespace GreetingSystem.Core.Entities;

public class WhatsAppConfig : BaseEntity
{
    public string SenderNumber { get; set; } = string.Empty; // Authorized meta business number
    public string GroupId { get; set; } = string.Empty;      // WhatsApp Group ID where messages are sent
    
    // Access token for meta business APIs
    public string ApiToken { get; set; } = string.Empty;
    
    // Meta API Base URL, e.g. https://graph.facebook.com/v18.0/
    public string ApiBaseUrl { get; set; } = "https://graph.facebook.com/v18.0/";
    
    public bool IsActive { get; set; } = true;
}
