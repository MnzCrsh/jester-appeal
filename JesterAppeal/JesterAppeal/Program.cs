namespace JesterAppeal;

internal static class Program
{
    private static async Task<int> Main()
    {
        var botToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");

        var chatId = Environment.GetEnvironmentVariable("TELEGRAM_CHAT_ID");

        if (string.IsNullOrWhiteSpace(botToken))
        {
            await Console.Error.WriteLineAsync("Environment variable TELEGRAM_BOT_TOKEN is missing.");

            return 1;
        }

        if (string.IsNullOrWhiteSpace(chatId))
        {
            await Console.Error.WriteLineAsync("Environment variable TELEGRAM_CHAT_ID is missing.");

            return 1;
        }

        var generator = new RandomStringGenerator();
        var message = generator.Generate();

        using var httpClient = new HttpClient();
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        var publisher = new TelegramPublisher(httpClient);

        try
        {
            await publisher.PublishAsync(botToken, chatId, message);

            Console.WriteLine($"Message published: {message}");

            return 0;
        }
        catch (Exception exception)
        {
            await Console.Error.WriteLineAsync($"Failed to publish message: {exception.Message}");

            return 1;
        }
    }
}
