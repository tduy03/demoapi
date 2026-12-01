using DemoApi.Entities;

namespace DemoApi.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetUserById(int id);
        Task<User?> GetByIdForUpdateAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task SaveChangesAsync();
        Task DeleteAsync(User user);
        Task<List<User>> GetPagedAsync(
            int page,
            int pageSize);
        Task<int> CountAsync();
    }
}
