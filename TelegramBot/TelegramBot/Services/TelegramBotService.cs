using Telegram.Bot;
using Telegram.Bot.Types.Enums;
namespace MyApiBotProject.Services
{
    public class TelegramBotService
    {
        private readonly ITelegramBotClient _botClient;

        private readonly long _adminChatId = -1003610405202;

        public TelegramBotService(ITelegramBotClient botClient)
        {
            _botClient = botClient;
        }

        public async Task SendMessage(string message)
        {
            try
            {
                await _botClient.SendMessage(
                    chatId: _adminChatId,
                    text: message,
                    parseMode: ParseMode.Markdown 
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in send message: {ex.Message}");
            }
        }
    }
}