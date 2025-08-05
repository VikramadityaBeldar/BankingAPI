using Microsoft.AspNetCore.Mvc;

namespace BankingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // Example validation - replace with real DB check
            if (model.Username == "admin" && model.Password == "password")
            {
                var token = JwtHelper.GenerateToken(
                    model.Username,
                    "Admin",
                    _configuration["Jwt:Key"],
                    _configuration["Jwt:Issuer"]);

                return Ok(new { token });
            }

            return Unauthorized("Invalid credentials");
        }
    }

    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

}
