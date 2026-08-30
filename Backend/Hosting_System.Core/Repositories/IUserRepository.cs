using HostingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Repositories
{
    public interface IUserRepository
    {
        Task<User> AddAsync(User user);
        Task<User> GetByIdAsync(int  id);
        Task UpdateAsync(User user);
        Task<User> GetByMailAndPasswordAsync(string password, string mail);

        Task<User> GetByEmailAsync(string email);
        Task SaveAsync();
    }
}
