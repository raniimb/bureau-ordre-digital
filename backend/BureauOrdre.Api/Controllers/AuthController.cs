using Microsoft.AspNetCore.Mvc;
using BureauOrdre.Api.Data;
using BureauOrdre.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using System;

namespace BureauOrdre.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext context, IConfiguration configuration, ILogger<AuthController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// Enregistre un nouvel utilisateur
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegistrationDto userDto)
        {
            try
            {
                _logger.LogInformation("Tentative d'inscription pour l'email: {Email}", userDto.Email);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modèle invalide pour l'inscription");
                    return BadRequest(ModelState);
                }

                if (await _context.Users.AnyAsync(u => u.Email == userDto.Email))
                {
                    _logger.LogWarning("Email déjà utilisé: {Email}", userDto.Email);
                    return BadRequest(new { Message = "Cet email est déjà utilisé" });
                }

                var user = new User
                {
                    Email = userDto.Email,
                    Password = HashPassword(userDto.Password) ?? throw new InvalidOperationException("Erreur de hachage du mot de passe"),
                    Nom = userDto.Nom,
                    Prenom = userDto.Prenom,
                    Phone = userDto.Phone
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Utilisateur créé avec ID: {UserId}", user.Id);

                // Générer un token JWT
                var token = GenerateJwtToken(user);

                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogError("Échec de la génération du token pour l'utilisateur ID: {UserId}", user.Id);
                    return StatusCode(500, new { Message = "Erreur lors de la génération du token" });
                }

                _logger.LogInformation("Token généré avec succès pour l'utilisateur ID: {UserId}", user.Id);

                return Ok(new
                {
                    user.Id,
                    user.Email,
                    user.Nom,
                    user.Prenom,
                    user.Phone,
                    user.RegistrationDate,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'inscription pour l'email: {Email}", userDto.Email);
                return StatusCode(500, new
                {
                    Message = "Une erreur est survenue lors de l'inscription",
                    Error = ex.Message
                });
            }
        }

        /// Connecte un utilisateur
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto credentials)
        {
            try
            {
                _logger.LogInformation("Tentative de connexion pour l'email: {Email}", credentials.Email);

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modèle invalide pour la connexion");
                    return BadRequest(ModelState);
                }

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == credentials.Email);

                if (user == null)
                {
                    _logger.LogWarning("Utilisateur non trouvé pour l'email: {Email}", credentials.Email);
                    return Unauthorized(new { Message = "Email ou mot de passe incorrect" });
                }

                if (!VerifyPassword(credentials.Password, user.Password))
                {
                    _logger.LogWarning("Mot de passe incorrect pour l'email: {Email}", credentials.Email);
                    return Unauthorized(new { Message = "Email ou mot de passe incorrect" });
                }

                _logger.LogInformation("Authentification réussie pour l'utilisateur ID: {UserId}", user.Id);

                // Générer un token JWT
                var token = GenerateJwtToken(user);

                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogError("Échec de la génération du token pour l'utilisateur ID: {UserId}", user.Id);
                    return StatusCode(500, new { Message = "Erreur lors de la génération du token" });
                }

                _logger.LogInformation("Token généré avec succès pour l'utilisateur ID: {UserId}", user.Id);

                // DEBUG: Ajouter des logs pour vérifier le contenu de la réponse
                _logger.LogDebug("Réponse de connexion - UserId: {UserId}, Token présent: {HasToken}", 
                    user.Id, !string.IsNullOrEmpty(token));

                return Ok(new
                {
                    user.Id,
                    user.Email,
                    user.Nom,
                    user.Prenom,
                    user.Phone,
                    user.RegistrationDate,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la connexion pour l'email: {Email}", credentials.Email);
                return StatusCode(500, new
                {
                    Message = "Une erreur est survenue lors de la connexion",
                    Error = ex.Message
                });
            }
        }

        // Méthode de hachage avec BCrypt
        private string HashPassword(string password)
        {
            try
            {
                return BCrypt.Net.BCrypt.HashPassword(password);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du hachage du mot de passe");
                return null!;
            }
        }

        // Méthode de vérification avec BCrypt
        private bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification du mot de passe");
                return false;
            }
        }

        private string? GenerateJwtToken(User user)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtSecret = _configuration["Jwt:Secret"];
                
                if (string.IsNullOrEmpty(jwtSecret))
                {
                    _logger.LogError("JWT Secret non configuré");
                    return null;
                }

                var key = Encoding.ASCII.GetBytes(jwtSecret);
                
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.GivenName, user.Prenom),
                        new Claim(ClaimTypes.Surname, user.Nom)
                    }),
                    Expires = DateTime.UtcNow.AddHours(24),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la génération du token JWT");
                return null;
            }
        }

        // DTOs internes
        public class UserRegistrationDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required, MinLength(8)]
            public string Password { get; set; } = string.Empty;

            [Required]
            public string Nom { get; set; } = string.Empty;

            [Required]
            public string Prenom { get; set; } = string.Empty;

            public string? Phone { get; set; }
        }

        public class UserLoginDto
        {
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;
        }
    }
}