using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OutboxPatternMaster.Application.Interfaces;
using OutboxPatternMaster.Infrastructure.Kafka;

namespace OutboxPatternMaster.BackgroundService;

public class OutboxProcessorWorker : Microsoft.Extensions.Hosting.BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessorWorker> _logger;

    public OutboxProcessorWorker(IServiceProvider serviceProvider, ILogger<OutboxProcessorWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Processor Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessages(stoppingToken);
                await Task.Delay(5000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing outbox messages");
                await Task.Delay(10000, stoppingToken);
            }
        }
    }

    private async Task ProcessOutboxMessages(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var kafkaProducer = scope.ServiceProvider.GetRequiredService<KafkaProducer>();

        var messages = await unitOfWork.Outbox.GetUnprocessedMessagesAsync(10);

        foreach (var message in messages)
        {
            try
            {
                await kafkaProducer.PublishAsync(message.EventType, message.Payload);

                message.IsProcessed = true;
                message.ProcessedAt = DateTime.UtcNow;
                await unitOfWork.Outbox.UpdateAsync(message);

                _logger.LogInformation("Processed outbox message {MessageId} of type {EventType}", 
                    message.Id, message.EventType);
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                await unitOfWork.Outbox.UpdateAsync(message);
                _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
            }
        }

        if (messages.Any())
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
