using MyApiBotProject.Services;
using Telegram.Bot;
namespace TelegramBot
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            string botToken = "8286960218:AAHR7uGZYh_cbXW_i0QLHcjOJ92kDbvsyfc";
            builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(botToken));

            builder.Services.AddTransient<TelegramBotService>();


            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReact",
                    policy => policy.WithOrigins("http://localhost:3000")
                                    .AllowAnyMethod()
                                    .AllowAnyHeader());
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseCors("AllowReact");

            app.MapControllers();

            app.Run();
        }
    }
}
