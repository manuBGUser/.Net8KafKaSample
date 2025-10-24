using ProducerService;
using ProducerService.Interfaces;
using ProducerService.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<IMessageProducerService, KafkaMessageProducerService>();
builder.Services.AddSingleton<IMessageFactory, HashMessageFactory>();

var host = builder.Build();
await host.RunAsync();