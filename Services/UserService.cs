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

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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

        public async Task<List<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }
    }
}
