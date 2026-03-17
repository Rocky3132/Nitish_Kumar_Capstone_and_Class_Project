using DoConnectApp.DTO;
using DoConnectApp.Services;
using DoConnectModel.Model;
using DoConnectRepo.IRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

namespace DoConnectApp.Controllers
{

    
        [Route("api/[controller]")]
        [ApiController]
        public class UserController : ControllerBase
        {
            private readonly IUserRepository _repo;
            private readonly IAuthService _authService;

            public UserController(IUserRepository repo, IAuthService authService)
            {
                _repo = repo;
                _authService = authService;
            }

        [HttpPost("register")]
            public async Task<IActionResult> Register(RegisterDTO registerDto)
            {
                if (await _repo.UserExists(registerDto.Username))
                    return BadRequest("Username is taken");

                var CreateUser = new User
                {
                    Username = registerDto.Username,
                    Password = registerDto.Password, 
                    Role = "User" 
                };

                var createdUser = await _repo.Register(CreateUser);
                return Ok(new { message = "Registration successful" });
            }

         [HttpPost("login")]
         public async Task<IActionResult> Login(LoginDTO loginDto)
         {
             var userFromRepo = await _repo.Login(loginDto.Username, loginDto.Password);

             if (userFromRepo == null) return Unauthorized("Invalid username or password");

             return Ok(new UserResponseDTO
             {
                 UserId = userFromRepo.UserId,
                 Username = userFromRepo.Username,
                 Role = userFromRepo.Role,
                 Token = _authService.CreateToken(userFromRepo)
             });
         }
        
       


       

     
    }
    }

