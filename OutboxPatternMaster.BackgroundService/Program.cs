using Microsoft.EntityFrameworkCore;
using OutboxPatternMaster.Application.Interfaces;
using OutboxPatternMaster.BackgroundService;
using OutboxPatternMaster.Infrastructure.Data;
using OutboxPatternMaster.Infrastructure.Kafka;
using OutboxPatternMaster.Infrastructure.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<KafkaProducer>();
builder.Services.AddHostedService<OutboxProcessorWorker>();

var host = builder.Build();
host.Run();
