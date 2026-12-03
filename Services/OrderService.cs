using DemoApi.DTOs;
using DemoApi.Entities;
using DemoApi.Repositories.Interfaces;
using DemoApi.Services.Interfaces;

namespace DemoApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<List<OrderResponseDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllWithUserAsync();

            return orders.Select(MapToDto).ToList();
        }

        public async Task<PagedResponseDto<OrderResponseDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
            {
                throw new ArgumentException("PageNumber must be greater than 0.");
            }

            if (pageSize < 1 || pageSize > 100)
            {
                throw new ArgumentException("PageSize must be between 1 and 100.");
            }

            var (items, totalCount) = await _orderRepository.GetPagedWithUserAsync(pageNumber, pageSize);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResponseDto<OrderResponseDto>
            {
                Items = items.Select(MapToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

        private static OrderResponseDto MapToDto(Order o)
        {
            return new OrderResponseDto
            {
                Id = o.Id,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt,
                UserId = o.UserId,
                User = o.User == null ? null : new UserInfoDto
                {
                    Id = o.User.Id,
                    Name = o.User.Name,
                    Email = o.User.Email
                }
            };
        }
    }
}
