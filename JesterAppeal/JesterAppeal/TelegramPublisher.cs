namespace JesterAppeal;

public class TelegramPublisher(HttpClient client)
{
    public async Task PublishAsync(string botToken, string chatId, string message, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(botToken);
        ArgumentException.ThrowIfNullOrWhiteSpace(chatId);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var endpoint = $"https://api.telegram.org/bot{botToken}/sendMessage";

        using var content = new FormUrlEncodedContent(new Dictionary<string, string> { ["chat_id"] = chatId, ["text"] = message });

        using var response = await client.PostAsync(endpoint, content, cancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        using var document = System.Text.Json.JsonDocument.Parse(responseBody);

        var root = document.RootElement;

        var isSuccessful = root.TryGetProperty("ok", out var okElement) 
                           && okElement.ValueKind == System.Text.Json.JsonValueKind.True;

        if (!response.IsSuccessStatusCode || !isSuccessful)
        {
            var description = root.TryGetProperty("description", out var descriptionElement) 
                ? descriptionElement.GetString()
                : "Unknown Telegram API error";

            throw new HttpRequestException($"Telegram API error: {description}", null, response.StatusCode);
        }
    }
}
