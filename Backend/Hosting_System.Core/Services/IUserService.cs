using HostingSystem.Core.Models;
using HostingSystem.Core.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Services
{
    public interface IUserService
    {
        Task<UserResource> GetByIdAsync(int id);
        Task UpdateAsync(UserResource user);
        Task<UserResource> SigninAsync(string password, string mail);

        Task<UserResource> SignUpAsync(UserResource user);
        
    }
}
