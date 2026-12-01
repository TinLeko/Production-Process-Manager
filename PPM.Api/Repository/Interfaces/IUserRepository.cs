using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PPM.Api.Helpers;
using PPM.Api.Models;

namespace PPM.Api.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync(QueryObject query);
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User userModel);
        Task<User?> AssignWorkPositionAsync(int userId, int? workPositionId);
        Task<User?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> RoleExistsAsync(int roleId);
        Task<User?> DeleteAsync(int id);
    }
}