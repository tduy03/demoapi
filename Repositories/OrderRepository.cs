using DemoApi.Data;
using DemoApi.DTOs;
using DemoApi.Entities;
using DemoApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllWithUserAsync()
        {
            return await _context.Orders
               .AsNoTracking()
               .Include(o => o.User)
               .OrderByDescending(o => o.CreatedAt)
               .ToListAsync();
        }

        public async Task<(List<Order> Items, int TotalCount)> GetPagedWithUserAsync(
       int pageNumber,
       int pageSize)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.User);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Order>> GetLatestOrdersByUserAsync(
        int userId,
        int take)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Take(take)
                .ToListAsync();
        }
    }
}