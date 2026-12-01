using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Data;
using PPM.Api.Helpers;
using PPM.Api.Models;
using PPM.Api.Repository.Interfaces;

namespace PPM.Api.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<User?> AssignWorkPositionAsync(int userId, int? workPositionId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return null;
            }

            user.WorkPositionId = workPositionId;
            await _context.SaveChangesAsync();
            return await GetByIdAsync(userId);
        }

        public async Task<User> CreateAsync(User userModel)
        {
            await _context.Users.AddAsync(userModel);
            await _context.SaveChangesAsync();
            return userModel;
        }

        public async Task<User?> DeleteAsync(int id)
        {
            var userModel = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (userModel == null)
            {
                return null;
            }

            _context.Users.Remove(userModel);
            await _context.SaveChangesAsync();
            return userModel;
        }

        public Task<bool> EmailExistsAsync(string email)
        {
            return _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<List<User>> GetAllAsync(QueryObject query)
        {
            var users = _context.Users.Include(u => u.WorkPosition).Include(u => u.Role).AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                users = users.Where(u => (u.FirstName + " " + u.LastName).Contains(query.Name));
            }

            users = query.isDescending ? users.OrderByDescending(u => u.LastName).ThenByDescending(u => u.FirstName) 
            : users.OrderBy(u => u.LastName).ThenBy(u => u.FirstName);

            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            return await users.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.WorkPosition).Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.Include(u => u.WorkPosition).Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        }

        public Task<bool> RoleExistsAsync(int roleId)
        {
            return _context.UserRoles.AnyAsync(r => r.Id == roleId);
        }
    }
}