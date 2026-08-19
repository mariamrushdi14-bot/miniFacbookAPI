using miniFacebook.DTOs;
using miniFacebook.Models;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace miniFacebook.Services
{
    public class AuthService
    {
        private readonly ApplicationDb _db;
        private readonly IConfiguration configuration;
        public AuthService(ApplicationDb db, IConfiguration configuration)
        {
            _db = db;
            this.configuration = configuration;
        }
        public void Register (RegisterDto registerDto)
        {
            var uesr = new Users
            {
                name = registerDto.name,
                email = registerDto.email,
                passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.password)
            };
            _db.users.Add(uesr);
            _db.SaveChanges();
        }
        public string Login (LoginDto loginDto)
        {
            var user = _db.users
                .FirstOrDefault(u=>u.email== loginDto.email);
            if (user == null) 
            {
                throw new Exception("Invalid email or password");
            }
            var password = BCrypt.Net.BCrypt.Verify(
                loginDto.password,
                user.passwordHash
                );
            if (!password)
            {
                throw new Exception("Invalid email or password");
            }
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.id.ToString()),
                new Claim(ClaimTypes.Name,user.name),
                new Claim(ClaimTypes.Email, user.email)
            };
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:key"]!)
                );
            

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public List<Users> GetUsers()
        {
            return _db.users.ToList();
        }
    }
    }

