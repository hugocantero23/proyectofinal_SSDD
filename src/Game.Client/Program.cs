using Game.Client;
using Microsoft.Extensions.Configuration;
using Spectre.Console;

var serverAddress = Environment.GetEnvironmentVariable("GAME_SERVER_ADDRESS") ?? "http://localhost:5000";

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables()
    .Build();

var rabbitOptions = new RabbitMqConnectionOptions(
    Host: configuration["RabbitMQ:Host"]!,
    UserName: configuration["RabbitMQ:UserName"]!,
    Password: configuration["RabbitMQ:Password"]!,
    Port: int.Parse(configuration["RabbitMQ:Port"]!)
);

var eventSubscriber = new RabbitGameEventSubscriber(rabbitOptions);


await using var grpcClient = new GrpcGameClient(serverAddress);
var ansiConsole = AnsiConsole.Console;

var consoleGame = new ConsoleGame(grpcClient, eventSubscriber, ansiConsole);
if (Console.IsInputRedirected ||
    Console.IsOutputRedirected ||
    !ansiConsole.Profile.Capabilities.Interactive)
{
    await consoleGame.RunAsync(Console.In, Console.Out);
}
else
{
    await consoleGame.RunInteractiveAsync();
}
