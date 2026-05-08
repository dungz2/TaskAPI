using MyTaskFlowAPI.DTOs.Tasks;
using MyTaskFlowAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyTaskFlowAPI.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetUsersAsync();
        Task<UserDTO?> GetUserAsync(Guid id);
        Task<User> CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(Guid id);
    }
}