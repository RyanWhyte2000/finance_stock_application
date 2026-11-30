using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("appi/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<api.Models.AppUser> _userManager;
        private readonly api.Interfaces.ITokenService _tokenService;
        private readonly SignInManager<api.Models.AppUser> _signInManager;

        public AccountController(UserManager<api.Models.AppUser> userManager, api.Interfaces.ITokenService tokenService, SignInManager<api.Models.AppUser> signInManager)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager; 
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Dtos.Account.LoginRequestDto loginRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }       

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName ==  loginRequest.UserName.ToLower() );
            if (user == null)
            {
                return Unauthorized("Invalid username or password.");   
            }   
            var result = await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, false);
            if (!result.Succeeded)
            {   
                return Unauthorized("Invalid username or password.");
            }   

            var newUserDto = new NewUserDto
            {
                UserName = user.UserName,
                Email = user.Email,
                token = _tokenService.CreateToken(user)
            };
            return Ok(newUserDto);
        }   
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Dtos.Account.RegisterRequestDto registerRequest)
        {
            try
            {

                if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = new api.Models.AppUser
            {
                UserName = registerRequest.Username,
                Email = registerRequest.Email
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            if (result.Succeeded)
            {
              var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    return BadRequest(roleResult.Errors);
                    }
                    else
                    {
                        var newUserDto = new NewUserDto
                        {
                            UserName = user.UserName,
                            Email = user.Email,
                            token = _tokenService.CreateToken(user)
                        };
                        return Ok(newUserDto);
                    }
                }
                {
                    return BadRequest(result. Errors);
                }
        
                
            }catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            
        }
        
    }
}