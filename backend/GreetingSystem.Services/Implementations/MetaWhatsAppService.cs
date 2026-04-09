using GreetingSystem.Services.Interfaces;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GreetingSystem.Services.Implementations;

public class MetaWhatsAppService : IWhatsAppService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MetaWhatsAppService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<bool> SendTextMessageAsync(string to, string message, string apiToken, string senderNumber, string apiBaseUrl)
    {
        using var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new System.Uri(apiBaseUrl);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiToken);

        var payload = new
        {
            messaging_product = "whatsapp",
            to = to,
            type = "text",
            text = new { body = message }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{senderNumber}/messages", content);
        
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SendMediaMessageAsync(string to, string message, string mediaUrl, string apiToken, string senderNumber, string apiBaseUrl)
    {
        using var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new System.Uri(apiBaseUrl);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiToken);

        var payload = new
        {
            messaging_product = "whatsapp",
            to = to,
            type = "image",
            image = new { link = mediaUrl, caption = message }
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{senderNumber}/messages", content);
        
        return response.IsSuccessStatusCode;
    }
}
