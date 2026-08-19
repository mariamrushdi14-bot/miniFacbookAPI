using Microsoft.AspNetCore.Mvc;
using miniFacebook.DTOs;
using miniFacebook.Services;
namespace miniFacebook.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterControllers : Controller
    {
        private readonly AuthService _authService;
        public RegisterControllers(AuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public IActionResult  Register(RegisterDto registerDto)
        {
            _authService.Register(registerDto);
            return Ok("User registered successfully");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDto loginDto)
        {
            var token=_authService.Login(loginDto);
            return Ok(new { token = token });
        }
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var user = _authService.GetUsers();
            return Ok (user);
        }
    }
}
