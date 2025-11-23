using Identity.API.DTOs;
using Identity.API.Entities;
using Identity.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        public AuthController(IAuthService service) => _service = service;

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            var result = await _service.LoginAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            var result = await _service.RegisterAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

    //public class AuthController : ControllerBase
    //{
    //    public readonly IConfiguration _config;
    //    public AuthController(IConfiguration config)
    //    {
    //        _config = config;
    //    }

    //    [HttpPost("login")]
    //    public IActionResult Login([FromBody] Entities.LoginRequest request)
    //    {

    //        //1. Validate the user credentials
    //        if (request.Username != "admin" || request.Password != "password")
    //        {
    //            return Unauthorized("Invalid credentials");
    //        }

    //        //2. Create claims (data inside the token)
    //        var claims = new[]
    //        {
    //            new Claim(ClaimTypes.NameIdentifier, "101"),
    //            new Claim(ClaimTypes.Name, request.Username),
    //            new Claim(ClaimTypes.Role, "Admin")
    //        };

    //        //3.Generate key
    //        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
    //        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    //        //4.Create token
    //        var token = new JwtSecurityToken(
    //            issuer: "CloudShop",
    //            audience: "CloudShop",
    //            claims: claims,
    //            expires: DateTime.Now.AddHours(1),
    //            signingCredentials: creds
    //         );

    //        return Ok(new {token = new JwtSecurityTokenHandler().WriteToken(token)});

    //    }

    //}
}
