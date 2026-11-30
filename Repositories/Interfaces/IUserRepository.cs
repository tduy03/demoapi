using DemoApi.Entities;

namespace DemoApi.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetUserById(int id);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);
    }
}
