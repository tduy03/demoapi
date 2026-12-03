using DemoApi.DTOs;

namespace DemoApi.Services.Interfaces
{
    public interface IOrderService
    {
        Task<PagedResponseDto<OrderResponseDto>> GetPagedAsync(int pageNumber,
        int pageSize);

        Task<OrderPerformanceResponseDto> GetLatestOrdersPerformanceAsync(int userId);
    }
}
