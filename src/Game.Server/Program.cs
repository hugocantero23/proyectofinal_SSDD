using Game.Core;
using Game.Server;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

IConfiguration conf = builder.Configuration;

var rabbitOpt = new RabbitMqConnectionOptions(
    Host:      Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? conf["RabbitMQ:Host"]!,
    UserName:  Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? conf["RabbitMQ:UserName"]!,
    Password:  Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? conf["RabbitMQ:Password"]!,
    Port: int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? conf["RabbitMQ:Port"]!)
);

RabbitGameEventPublisher publisher = new RabbitGameEventPublisher(rabbitOpt);

await publisher.InitializeAsync();

builder.Services.AddSingleton(publisher);

builder.Services.AddSingleton<IGameEventPublisher>(publisher);

var serverAddress =
    Environment.GetEnvironmentVariable("GAME_SERVER_URL") ?? "http://localhost:5000";

builder.WebHost.UseUrls(serverAddress);

builder.WebHost.ConfigureKestrel(options =>
    options.ConfigureEndpointDefaults(endpoint => endpoint.Protocols = HttpProtocols.Http2)
);

builder.Services.AddGrpc();
builder.Services.AddSingleton<GameCoordinator>();
builder.Services.AddSingleton<RandomDiceRoller>();
builder.Services.AddSingleton<IDiceRoller>(sp => sp.GetRequiredService<RandomDiceRoller>());

await using var app = builder.Build();

app.MapGrpcService<GameGrpcService>();

app.MapGet("/", () => "Servidor de juego gRPC.");
await app.RunAsync();
