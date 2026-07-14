using System.ComponentModel.DataAnnotations;

namespace PatchPortal.Models.Entities
{
    public class PatchDeployment
    {
        public int DeploymentId { get; set; }

        public int PatchId { get; set; }

        public int AssetId { get; set; }

        public int? InstalledBy { get; set; }

        public DateTime? DeploymentDate { get; set; }

        [MaxLength(30)]
        public string DeploymentStatus { get; set; }

        [MaxLength(300)]
        public string Remarks { get; set; }

        // Navigation
        public PatchRepository Patch { get; set; }
        public Asset Asset { get; set; }
        public User Installer { get; set; }
    }
}