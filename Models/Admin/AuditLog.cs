using EMS.Models.Admin;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Admin
{
    public class AuditLog
    {
        public int Id { get; set; }
        [ForeignKey(nameof(User))]
        public string? UserId { get; set; }         // FK to ApplicationUser
        public string UserName { get; set; }       // Redundant for quick read
        public string ActionType { get; set; }     // Create / Update / Delete
        public string TableName { get; set; }
        public string RecordId { get; set; }       // e.g., "Unit:12"
        public string Changes { get; set; }        // JSON of field changes
        public ApplicationUser User { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}