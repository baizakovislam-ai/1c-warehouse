using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class OllamaHelper
{
    private readonly HttpClient _client = new HttpClient();

    public async Task<string> Ask(string prompt)
    {
        var requestBody = new
        {
            model = "mistral",
            prompt = prompt,
            stream = false
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("http://localhost:11434/api/generate", content);
        var responseText = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(responseText);
        return doc.RootElement.GetProperty("response").GetString();
    }
}
