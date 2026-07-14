using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PatchPortal.Models.Entities;

namespace PatchPortal.Models.ViewModels
{
    public class AssetListViewModel
    {
        public List<AssetSummaryItem> Assets { get; set; } = new();
    }

    public class AssetSummaryItem
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public int OpenVulnCount { get; set; }
        public int TotalVulnCount { get; set; }
        public bool IsCompliant { get; set; }
    }

    public class AssetDetailViewModel
    {
        public Asset Asset { get; set; } = null!;
        public List<AssetVulnItem> Vulnerabilities { get; set; } = new();
        public List<DeploymentItem> Deployments { get; set; } = new();
        public List<SelectListItem> AvailableVulnerabilities { get; set; } = new();
    }

    public class AssetVulnItem
    {
        public int AssetVulnerabilityId { get; set; }
        public string CVE { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DetectionDate { get; set; }
        public string PlatformType { get; set; } = string.Empty;
        public List<string> TrackingNotes { get; set; } = new();
    }

    public class DeploymentItem
    {
        public int DeploymentId { get; set; }
        public string PatchTitle { get; set; } = string.Empty;
        public string PatchNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DeploymentDate { get; set; }
        public string? Remarks { get; set; }
    }

    public class CreateAssetViewModel
    {
        [Required]
        [MaxLength(100)]
        [Display(Name = "Asset Name")]
        public string AssetName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [Display(Name = "Asset Type")]
        public string AssetType { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Host Name")]
        public string? HostName { get; set; }

        [MaxLength(50)]
        [Display(Name = "IP Address")]
        public string? IPAddress { get; set; }

        [MaxLength(100)]
        [Display(Name = "Operating System")]
        public string? OperatingSystem { get; set; }

        [MaxLength(100)]
        [Display(Name = "Owner / Contact")]
        public string? Owner { get; set; }

        [MaxLength(100)]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        [MaxLength(50)]
        [Display(Name = "Environment")]
        public string? Environment { get; set; }

        [MaxLength(30)]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Active";
    }

    public class EditAssetViewModel : CreateAssetViewModel
    {
        public int AssetId { get; set; }
    }

    public class AssignVulnerabilityViewModel
    {
        public int AssetId { get; set; }

        [Required]
        [Display(Name = "Vulnerability (CVE)")]
        public int VulnerabilityId { get; set; }

        public List<SelectListItem> AvailableVulnerabilities { get; set; } = new();
    }
}