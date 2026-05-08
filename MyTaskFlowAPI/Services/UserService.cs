using MyTaskFlowAPI.DTOs.Tasks;
using MyTaskFlowAPI.Models;
using MyTaskFlowAPI.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _repo;

        public UserService(IRepository<User> repo)
        {
            _repo = repo;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            user.ID = Guid.NewGuid();
            user.CreateAt = DateTime.UtcNow;
            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();
            return user;
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException("User not found");
            _repo.Remove(existing);
            await _repo.SaveChangesAsync();
        }

        public async Task<UserDTO?> GetUserAsync(Guid id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user != null ? MapToDTO(user) : null;
        }

        public async Task<IEnumerable<UserDTO>> GetUsersAsync()
        {
            var users = await _repo.GetAllAsync();
            return users.Select(MapToDTO);
        }

        public async Task UpdateUserAsync(User user)
        {
            _repo.Update(user);
            await _repo.SaveChangesAsync();
        }

        private UserDTO MapToDTO(User user)
        {
            return new UserDTO
            {
                Id = user.ID,
                Email = user.Email,
                FullName = user.FullName,
                GlobalRole = user.GlobalRole,
                Role = user.GlobalRole == 1 ? "System Admin" : "User",
                CreateAt = user.CreateAt,
                IsActive = user.IsActive
            };
        }
    }
}