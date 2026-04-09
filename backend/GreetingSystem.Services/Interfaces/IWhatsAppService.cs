using System.Threading.Tasks;

namespace GreetingSystem.Services.Interfaces;

public interface IWhatsAppService
{
    Task<bool> SendTextMessageAsync(string to, string message, string apiToken, string senderNumber, string apiBaseUrl);
    Task<bool> SendMediaMessageAsync(string to, string message, string mediaUrl, string apiToken, string senderNumber, string apiBaseUrl);
}
