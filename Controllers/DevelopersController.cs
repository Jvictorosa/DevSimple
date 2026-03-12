using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DevSimple.DTOs;
using DevSimple.Entities;
using DevSimple.Repositories;
using System.Security.Claims;

namespace DevSimple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DevelopersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public DevelopersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAllDevelopers()
        {
            var users = await _userRepository.FindAsync(u => u.Role == "Developer");

            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role
            });

            return Ok(userDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetDeveloperById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null || user.Role != "Developer")
                return NotFound();

            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserDto>> UpdateDeveloper(int id, [FromBody] UpdateUserDto updateDto)
        {
            // Verificar se é o próprio usuário ou admin
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (currentUserId != id)
                return Forbid();

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            user.Name = updateDto.Name ?? user.Name;
            user.Phone = updateDto.Phone ?? user.Phone;
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDeveloper(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            await _userRepository.DeleteAsync(user);
            await _userRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}

// Adicione este DTO no arquivo DTOs/UpdateUserDto.cs
public class UpdateUserDto
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
}