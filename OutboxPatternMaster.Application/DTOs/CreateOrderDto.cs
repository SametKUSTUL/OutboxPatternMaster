namespace OutboxPatternMaster.Application.DTOs;

public record CreateOrderDto(string CustomerName, decimal TotalAmount);

public record OrderDto(Guid Id, string CustomerName, decimal TotalAmount, DateTime CreatedAt);
