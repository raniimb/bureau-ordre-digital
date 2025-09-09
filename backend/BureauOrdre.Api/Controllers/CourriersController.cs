using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BureauOrdre.Api.Data;
using BureauOrdre.Api.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace BureauOrdre.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CourriersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CourriersController> _logger;

        public CourriersController(AppDbContext context, ILogger<CourriersController> logger)
        {
            _context = context;
            _logger = logger;
        }

    
        /// Récupère tous les courriers de l'utilisateur connecté
        
        [HttpGet]
        public async Task<IActionResult> GetCourriers()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { Message = "Token invalide" });
                }

                var courriers = await _context.Courriers
                    .Where(c => c.UserId == currentUserId)
                    .Select(c => new CourrierDto
                    {
                        Id = c.Id,
                        Reference = c.Reference,
                        Destinataire = c.Destinataire,
                        Objet = c.Objet,
                        Contenu = c.Contenu,
                        DateEnvoi = c.DateEnvoi,
                        Statut = c.Statut,
                        DestinataireService = c.DestinataireService,
                        DestinataireVille = c.DestinataireVille,
                        EstUrgent = c.EstUrgent
                    })
                    .ToListAsync();

                return Ok(courriers);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des courriers");
                return StatusCode(500, new
                {
                    Message = "Une erreur est survenue lors de la récupération des courriers",
                    Error = ex.Message
                });
            }
        }

    
        /// Crée un nouveau courrier et l'ajoute à l'historique
        
        [HttpPost]
        public async Task<IActionResult> CreateCourrier([FromBody] CourrierCreateDto courrierDto)
        {
            try
            {
                _logger.LogInformation("Tentative de création d'un nouveau courrier");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Modèle invalide pour la création de courrier");
                    return BadRequest(ModelState);
                }

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { Message = "Token invalide" });
                }

                var user = await _context.Users.FindAsync(currentUserId);
                if (user == null)
                {
                    return Unauthorized(new { Message = "Utilisateur non trouvé" });
                }

                var courrier = new Courrier
                {
                    Reference = courrierDto.Reference,
                    Destinataire = courrierDto.DestinataireAdresse,
                    Objet = courrierDto.Objet,
                    Contenu = courrierDto.Contenu,
                    DateEnvoi = DateTime.UtcNow,
                    Statut = "En cours de traitement",
                    UserId = currentUserId,
                    DestinataireService = courrierDto.DestinataireService,
                    DestinataireVille = courrierDto.DestinataireVille,
                    EstUrgent = courrierDto.EstUrgent
                };

                _context.Courriers.Add(courrier);
                await _context.SaveChangesAsync();

                // Ajouter à l'historique
                var historique = new HistoriqueCourrier
                {
                    CourrierId = courrier.Id,
                    UserId = currentUserId,
                    DateAction = DateTime.UtcNow,
                    Action = "Création",
                    Description = "Courrier créé et envoyé",
                    Statut = "En cours de traitement",
                    Reference = courrier.Reference,
                    Destinataire = courrier.Destinataire,
                    Objet = courrier.Objet
                };

                _context.HistoriqueCourriers.Add(historique);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Courrier créé avec ID: {CourrierId} et ajouté à l'historique", courrier.Id);

                return Ok(new
                {
                    courrier.Id,
                    courrier.Reference,
                    courrier.Destinataire,
                    courrier.Objet,
                    courrier.DateEnvoi,
                    courrier.Statut,
                    courrier.DestinataireService,
                    courrier.DestinataireVille,
                    courrier.EstUrgent,
                    Message = "Courrier envoyé avec succès et ajouté à l'historique"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du courrier");
                return StatusCode(500, new
                {
                    Message = "Une erreur est survenue lors de l'envoi du courrier",
                    Error = ex.Message
                });
            }
        }

        /// Récupère l'historique des courriers de l'utilisateur connecté
        [HttpGet("historique")]
        public async Task<IActionResult> GetHistorique()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int currentUserId))
                {
                    return Unauthorized(new { Message = "Token invalide" });
                }

                var historique = await _context.HistoriqueCourriers
                    .Where(h => h.UserId == currentUserId)
                    .OrderByDescending(h => h.DateAction)
                    .Select(h => new HistoriqueDto
                    {
                        Id = h.Id,
                        CourrierId = h.CourrierId,
                        Reference = h.Reference,
                        Destinataire = h.Destinataire,
                        Objet = h.Objet,
                        DateAction = h.DateAction,
                        Action = h.Action,
                        Description = h.Description,
                        Statut = h.Statut
                    })
                    .ToListAsync();

                return Ok(historique);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'historique");
                return StatusCode(500, new
                {
                    Message = "Une erreur est survenue lors de la récupération de l'historique",
                    Error = ex.Message
                });
            }
        }

        // DTOs
        public class CourrierDto
        {
            public int Id { get; set; }
            public string Reference { get; set; } = string.Empty;
            public string Destinataire { get; set; } = string.Empty;
            public string Objet { get; set; } = string.Empty;
            public string? Contenu { get; set; }
            public DateTime DateEnvoi { get; set; }
            public string Statut { get; set; } = string.Empty;
            public string DestinataireService { get; set; } = string.Empty;
            public string DestinataireVille { get; set; } = string.Empty;
            public bool EstUrgent { get; set; }
        }

        public class CourrierCreateDto
        {
            [Required]
            public string Reference { get; set; } = string.Empty;

            [Required]
            public string DestinataireAdresse { get; set; } = string.Empty;

            [Required]
            public string DestinataireService { get; set; } = string.Empty;

            [Required]
            public string DestinataireVille { get; set; } = string.Empty;

            [Required]
            public string Objet { get; set; } = string.Empty;

            [Required]
            public string Contenu { get; set; } = string.Empty;

            public bool EstUrgent { get; set; } = false;
        }

        public class HistoriqueDto
        {
            public int Id { get; set; }
            public int CourrierId { get; set; }
            public string Reference { get; set; } = string.Empty;
            public string Destinataire { get; set; } = string.Empty;
            public string Objet { get; set; } = string.Empty;
            public DateTime DateAction { get; set; }
            public string Action { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Statut { get; set; } = string.Empty;
        }
    }
}