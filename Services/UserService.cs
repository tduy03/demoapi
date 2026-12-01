using DemoApi.DTOs;
using DemoApi.Entities;
using DemoApi.Repositories;
using DemoApi.Repositories.Interfaces;
using DemoApi.Services.Interfaces;

namespace DemoApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<User> CreateAsync(CreateUserDto dto)
        {
            var exists = await _userRepository.EmailExistsAsync(dto.Email);

            if (exists)
            {
                throw new Exception("Email already exists.");
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age
            };

            await _userRepository.AddAsync(user);

            return user;

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetUserById(id);

            if(user == null)
                return false;

            await _userRepository.DeleteAsync(user);
            return true;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<object> GetPagedAsync(int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var users = await _userRepository.GetPagedAsync(page, pageSize);
            var total = await _userRepository.CountAsync();

            return new
            {
                Data = users,
                Page = page,
                PageSize = pageSize,
                TotalRecords = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };

        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }

        public async Task<User?> UpdateAsync(UpdateUserDto dto, int id)
        {
            var user = await _userRepository.GetByIdForUpdateAsync(id);

            if(user == null)
                return null;    

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Age = dto.Age;

            await _userRepository.SaveChangesAsync();

            return user;
        }
    }
}
