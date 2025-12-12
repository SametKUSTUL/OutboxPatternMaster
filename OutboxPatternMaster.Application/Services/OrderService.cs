using OutboxPatternMaster.Application.DTOs;
using OutboxPatternMaster.Application.Interfaces;
using OutboxPatternMaster.Domain.Entities;
using System.Text.Json;

namespace OutboxPatternMaster.Application.Services;

public class OrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerName = dto.CustomerName,
                TotalAmount = dto.TotalAmount,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Orders.CreateAsync(order);

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = "OrderCreated",
                Payload = JsonSerializer.Serialize(new
                {
                    order.Id,
                    order.CustomerName,
                    order.TotalAmount,
                    order.CreatedAt
                }),
                CreatedAt = DateTime.UtcNow,
                IsProcessed = false,
                RetryCount = 0
            };

            await _unitOfWork.Outbox.AddAsync(outboxMessage);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return new OrderDto(order.Id, order.CustomerName, order.TotalAmount, order.CreatedAt);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        return orders.Select(o => new OrderDto(o.Id, o.CustomerName, o.TotalAmount, o.CreatedAt));
    }
}
