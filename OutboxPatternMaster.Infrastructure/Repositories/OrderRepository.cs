using Microsoft.EntityFrameworkCore;
using OutboxPatternMaster.Application.Interfaces;
using OutboxPatternMaster.Domain.Entities;
using OutboxPatternMaster.Infrastructure.Data;

namespace OutboxPatternMaster.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        return order;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders.ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _context.Orders.FindAsync(id);
    }
}
