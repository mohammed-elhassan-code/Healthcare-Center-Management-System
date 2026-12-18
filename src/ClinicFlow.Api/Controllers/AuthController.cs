using System.Formats.Asn1;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicFlow.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;

namespace ClinicFlow.Api.Controllers;

public record LoginRequest(string Email, String Password);
public record AuthResponse(string Token,string FullName, string Email, string Role);
public record RegisterStaffRequest(string FullName, string Email, string Password, string Role);

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<ApplicationUser> userManager, IConfiguration configuration): ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if(user == null || !user.IsActive || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Unauthorized("البريد الالكتروني او كلمة المرور غير صحيحة.");
        }

        var roles = await userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault()?? Roles.Receptionist;

       var token = GenerateJwtToken(user,role);

       return Ok(new AuthResponse(token, user.FullName, user.Email, role));

    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("register-staff")]
    public async Task<IActionResult> RegisterStaff([FromBody] RegisterStaffRequest request)
    {
        if(request.Role != Roles.Admin && request.Role != Roles.Receptionist && request.Role != Roles.Doctor )
        return BadRequest("الدور الوظيفي غير صالح.");

        var user = new ApplicationUser
        {
            UserName= request.Email,
            Email = request.Email,
            FullName =request.FullName,
            EmailConfirmed= true
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await userManager.AddToRoleAsync(user, request.Role);
        return Ok(new {message = "تم انشاء حساب الموظف بنجاح"});
        
    }

    

     private string GenerateJwtToken(ApplicationUser user, string role)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryInMinutes"]!)),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}