using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]

        public async Task<ActionResult<Users>> Registeruser(RegisterDto request)
        {
            var res = await _authService.RegisterAsync(request);

            if (res == null)
            {
                return BadRequest("User Already Exist");
            }
            return Ok(res);
        }

        [HttpPost("Login")]

        public async Task<ActionResult<RefResponseDto>> Loginuser(RegisterDto request)
        {
            var res = await _authService.LoginUserAsync(request);
            if (res == null)
            {
                return BadRequest("Email or password is incorrect");
            }

            return Ok(res);
        }

        

        [Authorize]
        [HttpPost("Refresh-Token")]

        public async Task<ActionResult<RefResponseDto>> Refreshtoken(RefreshTokenDto request)
        {
            var req = await _authService.RefreshTokenAsync(request);
            if(req == null)
            {
                return BadRequest("Invalid Refresh Token");
            }
            return Ok(req);
        }
    }

}
