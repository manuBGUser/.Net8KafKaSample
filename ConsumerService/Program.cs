using ConsumerService;
using ConsumerService.Interfaces;
using ConsumerService.Services;
using ConsumerService.Handlers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<IMessageConsumerService, KafkaMessageConsumerService>();
builder.Services.AddSingleton<IMessageHandler, DateMessageHandler>();

var host = builder.Build();
await host.RunAsync();