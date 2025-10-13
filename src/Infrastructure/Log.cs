using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(20)]
        public string Level { get; set; } = "Info";

        [Required]
        public string Message { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Source { get; set; }

        public int? RelatedIncidentId { get; set; }
        public int? RelatedUserId { get; set; }
    }
}