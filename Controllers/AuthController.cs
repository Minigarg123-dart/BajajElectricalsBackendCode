using BajajElectricals.DTO;
using BajajElectricals.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BajajElectricals.Controllers
{   
        [Route("api/[controller]")]
        [ApiController]
        public class AuthController : ControllerBase
        {
            private readonly ApplicationDbContext _context;
            public AuthController(ApplicationDbContext context)
            {
                _context = context;
            }

            // POST: api/Auth/register
            [HttpPost("register")]
            public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
            {
                // Check if user already exists
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                {
                    return BadRequest(new AuthResponseDto { Success = false, ErrorMessage = "Email already in use." });
                }

                var user = new User
                {
                    Email = dto.Email,
                    PasswordHash = dto.Password,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return Ok(new { Message = "User created successfully. You can now login." });
            }

            // POST: api/Auth/login
            [HttpPost("login")]
            public async Task<IActionResult> Login([FromBody] LoginDto dto)
            {

                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions)
                                .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (user == null || !user.IsActive)
                {
                    return Unauthorized(new AuthResponseDto { Success = false, ErrorMessage = "Invalid credentials." });
                }

                if (user.PasswordHash != dto.Password)
                {
                    return Unauthorized(new AuthResponseDto { Success = false, ErrorMessage = "Invalid credentials." });
                }

                string generatedToken = "sample_mock_jwt_token_12345";

                var userRoleName = user.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "Viewer";
                var permissions = user.UserRoles
                    .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Action))
                    .Distinct()
                    .ToList();

                return Ok(new AuthResponseDto
                {
                    Success = true,
                    Token = generatedToken,
                    Role = userRoleName,
                    Permissions = permissions
                });
            }
        }

}
