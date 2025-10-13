using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class Incident
    {
        [Key]
        public int Id { get; set; }

        public int ReporterUserId { get; set; }
        public int? HandlerUserId { get; set; }

        [Required, MaxLength(50)]
        public string Severity { get; set; } = "low";

        [Required, MaxLength(50)]
        public string Status { get; set; } = "open";

        [MaxLength(50)]
        public string? CVE { get; set; }

        [MaxLength(100)]
        public string? SystemName { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Arsid 
        public DateTime? UpdatedAt { get; set; } 
        
        public DateTime? ClosedAt { get; set; } 
        
        public int EscalationLevel { get; set; } = 0;
        //Arsid
        
        
    }
}