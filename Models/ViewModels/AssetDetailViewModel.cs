//using PatchPortal.Models.Entities;
//using PatchPortal.Models.Enums;

//namespace PatchPortal.Models.ViewModels
//{
//    public class AssetListViewModel
//    {
//        public List<AssetSummaryItem> Assets { get; set; } = new();
//    }

//    public class AssetSummaryItem
//    {
//        public int Id { get; set; }
//        public string AssetName { get; set; } = string.Empty;
//        public string IPAddress { get; set; } = string.Empty;
//        public AssetType AssetType { get; set; }
//        public Criticality Criticality { get; set; }
//        public string Owner { get; set; } = string.Empty;
//        public int OpenVulnCount { get; set; }
//        public int TotalVulnCount { get; set; }
//        public bool IsCompliant { get; set; }
//    }

//    public class AssetDetailViewModel
//    {
//        public Asset Asset { get; set; } = null!;
//        public List<AssetVulnItem> Vulnerabilities { get; set; } = new();
//        public List<DeploymentItem> Deployments { get; set; } = new();
//    }

//    public class AssetVulnItem
//    {
//        public int AssetVulnerabilityId { get; set; }
//        public string CVE_ID { get; set; } = string.Empty;
//        public string Title { get; set; } = string.Empty;
//        public Severity Severity { get; set; }
//        public VulnerabilityStatus Status { get; set; }
//        public DateTime DetectedDate { get; set; }
//        public string PlatformType { get; set; } = string.Empty;
//        public bool HasPatch { get; set; }
//        public List<string> TrackingNotes { get; set; } = new();
//    }

//    public class DeploymentItem
//    {
//        public int DeploymentId { get; set; }
//        public string PatchName { get; set; } = string.Empty;
//        public string PatchID { get; set; } = string.Empty;
//        public DeploymentStatus Status { get; set; }
//        public DateTime? DeployedAt { get; set; }
//        public string? Notes { get; set; }
//    }
//}