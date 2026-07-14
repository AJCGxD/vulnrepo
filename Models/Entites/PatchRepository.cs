using System.ComponentModel.DataAnnotations;

namespace PatchPortal.Models.Entities
{
    public class PatchRepository
    {
        public int PatchId { get; set; }

        [MaxLength(50)]
        public string PatchNumber { get; set; }

        [MaxLength(200)]
        public string PatchTitle { get; set; }

        [MaxLength(100)]
        public string Vendor { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public string Description { get; set; }

        [MaxLength(300)]
        public string DownloadLink { get; set; }

        // Navigation
        public ICollection<PatchDeployment> Deployments { get; set; } = new List<PatchDeployment>();
    }
}