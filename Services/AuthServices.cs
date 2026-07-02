using EcommerceApi.Database;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EcommerceApi.Services
{

    public class AuthServices : IAuthService
    {
        private readonly ECommerceDb _context;

        public IConfiguration Configuration;
        public AuthServices(ECommerceDb context,IConfiguration configuration) 
        {
            _context = context;
            Configuration = configuration;
        }
        public async Task<Users> RegisterAsync(RegisterDto request)
        {
          
            if(await _context.users.AnyAsync(u=> u.Email == request.Email))
            {
                return null;
            }

            var user = new Users();

            user.Email = request.Email;
            user.PassWordHash = new PasswordHasher<Users>().HashPassword(user, request.Password);
            user.Role = await _context.adminEmails.AnyAsync(u=>u.Adminmail == request.Email)? "Admin" : "Customer"; 
            await _context.users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;

        }
        //Login-user
        
        public async Task<RefResponseDto> LoginUserAsync(RegisterDto request)
        {
            var user = await _context.users.FirstOrDefaultAsync(u=>u.Email == request.Email);

            if(user == null)
            {
                return null;
            }

            var pass = new PasswordHasher<Users>().VerifyHashedPassword(user,user.PassWordHash,request.Password);

            if(pass == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await CreateTokenResponse(user);
        }
       
        private string CreateToken(Users user)
        {
            var claims = new List<Claim>
            {
                new Claim (ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim (ClaimTypes.Email, user.Email),
                new Claim (ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetValue<string>("Appsettings:Token")!));

            var cred = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var tokenDiscriptor = new JwtSecurityToken(

                issuer: Configuration.GetValue<string>("Appsettings:Issuer")!,
                audience: Configuration.GetValue<string>("Appsettings:Audience")!,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: cred
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDiscriptor);
        }

        private string CreateRefreshToken()
        {
            var randomnumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomnumber);
            return Convert.ToBase64String(randomnumber);
        }

        public async Task<string> GenerateAndRefreshToken(Users user)
        {
            var refreshtoken = CreateRefreshToken();
            user.RefreshToken = refreshtoken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(1);
            await _context.SaveChangesAsync();
            return refreshtoken;
        }

        public async Task<Users> ValidateRefreshToken(int userid,string RefreshToken)
        {
            var user = await _context.users.FindAsync(userid);
            if(user == null || user.RefreshToken != RefreshToken || user.RefreshTokenExpiry <= DateTime.UtcNow)
            {
                return null;
            }
            return user;
        }

        public async Task<RefResponseDto> RefreshTokenAsync (RefreshTokenDto request)
        {
            var req = await ValidateRefreshToken(request.userid, request.RefreshToken);
            if (req == null)
            {
                return null;
            }
            return await CreateTokenResponse(req);

        }

        public async Task<RefResponseDto> CreateTokenResponse(Users user)
        {
            return new RefResponseDto()
            {
                Accesstoken = CreateToken(user),
                RefreshToken = await GenerateAndRefreshToken(user)
            };
            
        }
    }
}
