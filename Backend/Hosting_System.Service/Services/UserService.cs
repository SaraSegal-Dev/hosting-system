using AutoMapper;
using Hosting_System.Core.Repositories;
using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;
using HostingSystem.Core.Resources;
using HostingSystem.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

     
        public UserService(IUserRepository userRepository, IMapper mapper, IEmailService emailService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _emailService = emailService;
        }
        
        public async Task<UserResource> GetByIdAsync(int id)
        {
            User u= await _userRepository.GetByIdAsync(id);
            if (u == null)
                throw new KeyNotFoundException("user dosnt exist");
            return _mapper.Map<UserResource>(u);
        }

        
        public async Task<UserResource> SigninAsync(string password, string mail)
        {
            User u=await _userRepository.GetByMailAndPasswordAsync(password, mail);
            if (u == null)
                throw new ApplicationException("user dosent exist or Invalid email or password.");
            return _mapper.Map<UserResource>(u);
        }

        public async Task<UserResource> SignUpAsync(UserResource user)
        {
            User u= await _userRepository.GetByEmailAsync(user.Email);
            if (u != null) 
                throw new ApplicationException("email already exists");
            u=_mapper.Map<User>(user);  
            User userResource = await _userRepository.AddAsync(u);
            await _userRepository.SaveAsync();
            try
            {
                Console.WriteLine("--- ניסיון שליחת מייל ל: " + user.Email + " ---");
                await _emailService.SendEmailAsync(
                    user.FirstName,
                    user.Email,
                    "ברוך הבא לקהילת מארחת !",
                    $"שלום {user.FirstName}, תודה שנרשמת לקהילה מארחת ! אנו שמחים לצרף אותך אלינו."
                );
                Console.WriteLine("--- המייל נשלח בהצלחה! ---");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שליחת מייל נכשלה: {ex.Message}");
            }
            return _mapper.Map<UserResource>(userResource);

        }

        public async Task UpdateAsync(UserResource user)
        {
            if (user.Id == null)
            {
                throw new ApplicationException("User ID is required for update.");
            }
            User u = await _userRepository.GetByIdAsync(user.Id.Value);
            if (u == null)
                throw new KeyNotFoundException("user does not exist");
            _mapper.Map(user, u);
            await _userRepository.UpdateAsync(u);
            await _userRepository.SaveAsync();

        }
    }
}
