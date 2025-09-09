using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BureauOrdre.Api.Models
{
    public class Courrier
    {
        public int Id { get; set; }

        [Required]
        [Column("Sujet")] // Map vers la colonne "Sujet" dans la DB
        public string Objet { get; set; } = string.Empty;

        public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User? User { get; set; }

        public string Contenu { get; set; } = string.Empty;

        [Column("DestinataireAdresse")]
        public string Destinataire { get; set; } = string.Empty;
        
        [Column("DestinataireService")]
        public string DestinataireService { get; set; } = string.Empty;
        
        [Column("DestinataireVille")]
        public string DestinataireVille { get; set; } = string.Empty;

        [Column("EstUrgent")]
        public bool EstUrgent { get; set; } = false;

        [Column("NumeroSuivi")]
        public string Reference { get; set; } = string.Empty;

        [Column("Type")]
        public string Statut { get; set; } = "En attente";
    }
}