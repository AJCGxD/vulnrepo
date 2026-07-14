using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PatchPortal.Models.ViewModels
{
    public class PatchManagementViewModel
    {
        public List<PatchDeploymentItem> Pending { get; set; } = new();
        public List<PatchDeploymentItem> Deployed { get; set; } = new();
        public List<PatchDeploymentItem> Failed { get; set; } = new();
        public List<PatchRepositoryItem> AllPatches { get; set; } = new();
    }

    public class PatchDeploymentItem
    {
        public int DeploymentId { get; set; }
        public string PatchNumber { get; set; } = string.Empty;
        public string PatchTitle { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public int AssetId { get; set; }
        public int PatchId { get; set; }
        public string DeploymentStatus { get; set; } = string.Empty;
        public DateTime? DeploymentDate { get; set; }
        public string? Remarks { get; set; }
    }

    public class PatchRepositoryItem
    {
        public int PatchId { get; set; }
        public string PatchNumber { get; set; } = string.Empty;
        public string PatchTitle { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public DateTime? ReleaseDate { get; set; }
        public string? Description { get; set; }
        public string? DownloadLink { get; set; }
        public int DeploymentCount { get; set; }
    }

    public class CreatePatchViewModel
    {
        [Required]
        [MaxLength(50)]
        [Display(Name = "Patch Number")]
        public string PatchNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Display(Name = "Patch Title")]
        public string PatchTitle { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Display(Name = "Vendor")]
        public string Vendor { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [MaxLength(300)]
        [Url]
        [Display(Name = "Download Link")]
        public string? DownloadLink { get; set; }
    }

    public class ScheduleDeploymentViewModel
    {
        [Required]
        [Display(Name = "Patch")]
        public int PatchId { get; set; }

        [Required]
        [Display(Name = "Target Asset")]
        public int AssetId { get; set; }

        [MaxLength(300)]
        [Display(Name = "Remarks / Notes")]
        public string? Remarks { get; set; }

        // Populated by controller GET
        public List<SelectListItem> AvailablePatches { get; set; } = new();
        public List<SelectListItem> AvailableAssets { get; set; } = new();

        // Context — open vulnerabilities for the selected asset (shown read-only)
        public List<AssetVulnContextItem> AssetVulnerabilities { get; set; } = new();
    }

    public class AssetVulnContextItem
    {
        public string CVE { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}