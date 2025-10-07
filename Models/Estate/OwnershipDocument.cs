using EMS.Models.Admin;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMS.Models.Estate
{
    public class OwnershipDocument
    {
        [Key]
        public int Id { get; set; }
        public string DocumentName { get; set; }         // e.g., Title Deed, Share Certificate
        public string FilePath { get; set; }             // Location in storage
        public string FileType { get; set; }             // PDF, Image, etc.    
        public int HomeownerId { get; set; }
        public int HouseUnitId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = null!;
        [ForeignKey("CreatedBy")]
        public ApplicationUser User { get; set; } = null!;
        [ForeignKey("OwnershipId")]
        public Ownership Ownership { get; set; } = null!;
    }
}
