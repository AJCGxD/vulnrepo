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
    }

    public class AssetVulnItem
    {
        public int AssetVulnerabilityId { get; set; }
        public string CVE { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DetectionDate { get; set; }
        public string PlatformType { get; set; } = string.Empty; // using Product or Vendor from schema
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
}