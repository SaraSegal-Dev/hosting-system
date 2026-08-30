using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HostingSystem.Data;
using HostingSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace HostingSystem.Data.DateRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly Context _context;

        public UserRepository(Context context)
        {
            _context=context;
        }
        public async Task<User> AddAsync(User user)
        {
            var trackingInfo=_context.users.Add(user);
            return trackingInfo.Entity;
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.users.FindAsync(id);
        }

        public async Task<User?> GetByMailAndPasswordAsync(string password, string mail)
        {
            return await _context.users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Password == password && u.Email == mail); 
        }

        public async Task UpdateAsync(User user)
        {
            _context.users.Update(user);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
