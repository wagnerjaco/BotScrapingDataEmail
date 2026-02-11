using Microsoft.Extensions.Configuration;
using BotHorizonttesDataEmail.Domain.Settings;
using Microsoft.Extensions.DependencyInjection;
using BotHorizonttesDataEmail.Application.Interfaces;
using BotHorizonttesDataEmail.Application.Services;
using BotHorizonttesDataEmail.Infrastructure.Selenium;
using BotHorizonttesDataEmail.Infrastructure.FileSytem;
using BotHorizonttesDataEmail.Infrastructure.Database;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();
var services = new ServiceCollection();

services.AddSingleton(configuration.GetSection("BotSettings").Get<BotSettings>());
services.AddSingleton(configuration.GetSection("PathSettings").Get<PathSettings>());
services.AddSingleton(configuration.GetSection("PostgresSettings").Get<PostgresSettings>());
services.AddSingleton<IBotOrchestrator, BotOrchestrator>();

services.AddSingleton<IBotAutomation, BotAutomation>();
services.AddSingleton<IFileProcess, FileProcess>();
services.AddSingleton<IDataBaseRestore, PgRestoreService>();

var provider = services.BuildServiceProvider();

var bot = provider.GetRequiredService<IBotOrchestrator>();

await bot.ExcuteAsync();

Console.WriteLine("BOT EXECUTADO COM SUCESSO");



