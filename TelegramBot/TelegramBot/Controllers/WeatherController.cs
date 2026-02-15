using Microsoft.AspNetCore.Mvc;
using MyApiBotProject.Services;
using TelegramBot.DTOs;

namespace MyApiBotProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly TelegramBotService _botService;

        public WeatherController(TelegramBotService botService)
        {
            _botService = botService;
        }

        [HttpPost("send-forecast")]
        public async Task<IActionResult> SendWeather([FromBody] WeatherDto weather)
        {
            string message = $"""
                📅 *Обу ҳавои имрӯз*
                
                📍 *Шаҳр:* {weather.City}
                🌡 *Ҳарорат:* {weather.Temperature}°C
                ☁️ *Вазъ:* {weather.Description}
                💧 *Намнокӣ:* {weather.Humidity}%

                _Рӯзатон ба хайр!_
                """;
            await _botService.SendMessage(message);

            return Ok(new { Status = "Sended", Data = weather });
        }
    }
}