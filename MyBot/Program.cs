using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

class Program
{
    private static readonly string BotToken = "8286960218:AAHR7uGZYh_cbXW_i0QLHcjOJ92kDbvsyfc"; // O'z tokeningizni qo'ying

    // 1. API bilan ishlash uchun HttpClient yaratamiz
    private static readonly HttpClient httpClient = new HttpClient();

    static async Task Main(string[] args)
    {
        var botClient = new TelegramBotClient(BotToken);
        using CancellationTokenSource cts = new();

        ReceiverOptions receiverOptions = new()
        {
            AllowedUpdates = Array.Empty<UpdateType>()
        };

        botClient.StartReceiving(
            HandleUpdateAsync,
            HandlePollingErrorAsync,
            receiverOptions,
            cts.Token
        );

        var me = await botClient.GetMe(cts.Token);
        Console.WriteLine($"Bot ishga tushdi: @{me.Username}");
        Console.ReadLine();
        cts.Cancel();
    }

    private static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        if (update.Message is not { } message) return;
        if (message.Text is not { } messageText) return;

        var chatId = message.Chat.Id;
        Console.WriteLine($"Xabar: {messageText}");

        // 2. Agar foydalanuvchi "/api" deb yozsa
        if (messageText == "/api")
        {
            await botClient.SendMessage(chatId, "API ga so'rov yuborilyapti...", cancellationToken: cancellationToken);

            try
            {
                // BU YERGA O'ZINGIZNING API URL MANZILINGIZNI YOZASIZ
                // Hozircha test uchun bepul API ishlatamiz:
                string apiUrl = "https://jsonplaceholder.typicode.com/users/1";

                // API dan ma'lumotni string ko'rinishida olamiz
                string apiResponse = await httpClient.GetStringAsync(apiUrl);

                // Natijani Telegramga yuboramiz
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"📩 API dan kelgan javob:\n\n`{apiResponse}`",
                    parseMode: ParseMode.Markdown, // Kod ko'rinishida chiqishi uchun
                    cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"Xatolik bo'ldi: {ex.Message}", cancellationToken: cancellationToken);
            }
        }
        else
        {
            await botClient.SendMessage(chatId, "API ni tekshirish uchun /api deb yozing", cancellationToken: cancellationToken);
        }
    }

    private static Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        var ErrorMessage = exception switch
        {
            ApiRequestException apiRequestException
                => $"Telegram API Error:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
            _ => exception.ToString()
        };

        Console.WriteLine(ErrorMessage);
        return Task.CompletedTask;
    }
}