using DemoApi.DTOs;
using DemoApi.Entities;

namespace DemoApi.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllWithUserAsync();
        Task<(List<Order> Items, int TotalCount)> GetPagedWithUserAsync(int pageNumber, int pageSize);
        Task<List<Order>> GetLatestOrdersByUserAsync(int userId, int take);
    }
}
