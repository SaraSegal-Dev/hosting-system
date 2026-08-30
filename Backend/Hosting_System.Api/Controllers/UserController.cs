using Hosting_System.Core.Resources;
using HostingSystem.Core.Resources;
using HostingSystem.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hosting_System.Api.Controllers
{
    [ApiController]
    [Route("[controller]")] 
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return Ok(user);
        }

       
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp(UserResource resource)
        {
            var result = await _userService.SignUpAsync(resource);
            return Ok(result);
        }

        
        [HttpPost("signin")]
        public async Task<IActionResult> Signin(SigninResource signin)
        {
            var user = await _userService.SigninAsync( signin.Password, signin.Email);
            return Ok(user);
        }

        
        [HttpPut]
        public async Task Update(UserResource obj)
        {
            await _userService.UpdateAsync(obj);
        }
    }
}