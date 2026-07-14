using System.ComponentModel.DataAnnotations;

namespace PatchPortal.Models.Entities
{
    public class Asset
    {
        public int AssetId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AssetName { get; set; }

        [Required]
        [MaxLength(50)]
        public string AssetType { get; set; }

        [MaxLength(100)]
        public string HostName { get; set; }

        [MaxLength(50)]
        public string IPAddress { get; set; }

        [MaxLength(100)]
        public string OperatingSystem { get; set; }

        [MaxLength(100)]
        public string Owner { get; set; }

        [MaxLength(100)]
        public string Location { get; set; }

        [MaxLength(50)]
        public string Environment { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Active";

        // Navigation
        public ICollection<AssetVulnerability> AssetVulnerabilities { get; set; } = new List<AssetVulnerability>();
        public ICollection<PatchDeployment> PatchDeployments { get; set; } = new List<PatchDeployment>();
    }
}