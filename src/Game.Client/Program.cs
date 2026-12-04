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
    Host:      Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? configuration["RabbitMQ:Host"]!,
    UserName:  Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? configuration["RabbitMQ:UserName"]!,
    Password:  Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? configuration["RabbitMQ:Password"]!,
    Port: int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? configuration["RabbitMQ:Port"]!)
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
