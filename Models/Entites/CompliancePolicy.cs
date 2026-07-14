using System.ComponentModel.DataAnnotations;

namespace PatchPortal.Models.Entities
{
    public class CompliancePolicy
    {
        public int PolicyId { get; set; }

        [Required]
        [MaxLength(200)]
        public string PolicyName { get; set; }

        public string Description { get; set; }

        [MaxLength(100)]
        public string Category { get; set; }

        [MaxLength(30)]
        public string Severity { get; set; }
    }
}
