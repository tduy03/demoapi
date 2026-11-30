using DemoApi.DTOs;
using DemoApi.Entities;

namespace DemoApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetUserById(int id);
        Task<User> CreateAsync(CreateUserDto dto);
    }
}
