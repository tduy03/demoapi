using DemoApi.DTOs;
using DemoApi.Entities;

namespace DemoApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetUserById(int id);
        Task<User> CreateAsync(CreateUserDto dto);
        Task<User?> UpdateAsync(UpdateUserDto dto, int id);
        Task<bool> DeleteAsync(int id);
        Task<object> GetPagedAsync(int page, int pageSize);
    }
}
