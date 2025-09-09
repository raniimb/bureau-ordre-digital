using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BureauOrdre.Api.Data;
using BureauOrdre.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BureauOrdre.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

    
        /// Récupère l'utilisateur connecté
        
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                // Récupérer l'ID de l'utilisateur connecté depuis le token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }
                
                var user = await _context.Users
                    .Select(u => new 
                    {
                        id = u.Id,
                        email = u.Email,
                        nom = u.Nom,
                        prenom = u.Prenom,
                        phone = u.Phone,
                        registrationDate = u.RegistrationDate
                    })
                    .FirstOrDefaultAsync(u => u.id == currentUserId);

                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé" });

                return Ok(user);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Une erreur est survenue lors de la récupération de l'utilisateur",
                    error = ex.Message
                });
            }
        }

    
        /// Récupère un utilisateur par son ID (pour admin)
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                // Vérifier que l'utilisateur accède à ses propres données
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }
                
                if (id != currentUserId)
                {
                    return Forbid();
                }

                var user = await _context.Users
                    .Select(u => new 
                    {
                        id = u.Id,
                        email = u.Email,
                        nom = u.Nom,
                        prenom = u.Prenom,
                        phone = u.Phone,
                        registrationDate = u.RegistrationDate
                    })
                    .FirstOrDefaultAsync(u => u.id == id);

                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé" });

                return Ok(user);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Une erreur est survenue lors de la récupération de l'utilisateur",
                    error = ex.Message
                });
            }
        }

    
        /// Met à jour les informations d'un utilisateur
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto userDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Vérifier que l'utilisateur modifie ses propres données
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }
                
                if (id != currentUserId)
                {
                    return Forbid();
                }

                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé" });

                // Vérifier si l'email est déjà utilisé par un autre utilisateur
                if (await _context.Users.AnyAsync(u => u.Email == userDto.Email && u.Id != id))
                    return BadRequest(new { message = "Cet email est déjà utilisé par un autre utilisateur" });

                user.Nom = userDto.Nom;
                user.Prenom = userDto.Prenom;
                user.Email = userDto.Email;
                user.Phone = userDto.Phone;

                await _context.SaveChangesAsync();

                return Ok(new 
                {
                    id = user.Id,
                    email = user.Email,
                    nom = user.Nom,
                    prenom = user.Prenom,
                    phone = user.Phone,
                    registrationDate = user.RegistrationDate
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Une erreur est survenue lors de la mise à jour de l'utilisateur",
                    error = ex.Message
                });
            }
        }

        // DTOs internes
        public class UserUpdateDto
        {
            [Required]
            public string Nom { get; set; } = string.Empty;

            [Required]
            public string Prenom { get; set; } = string.Empty;

            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            public string? Phone { get; set; }
        }
    }
}