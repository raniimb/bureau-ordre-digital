using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BureauOrdre.Api.Models
{
    public class HistoriqueCourrier
    {
        public int Id { get; set; }
        
        [Required]
        public int CourrierId { get; set; }
        public Courrier? Courrier { get; set; }
        
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }
        
        [Required]
        public DateTime DateAction { get; set; } = DateTime.UtcNow;
        
        [Required]
        public string Action { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public string Statut { get; set; } = "En cours de traitement";
        
        // Nouveaux champs pour faciliter l'affichage
        public string Reference { get; set; } = string.Empty;
        public string Destinataire { get; set; } = string.Empty;
        public string Objet { get; set; } = string.Empty;
    }
}