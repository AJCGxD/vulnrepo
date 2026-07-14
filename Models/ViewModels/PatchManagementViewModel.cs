using PatchPortal.Models.Entities;

namespace PatchPortal.Models.ViewModels
{
    public class PatchManagementViewModel
    {
        public List<PatchDeploymentItem> Pending { get; set; } = new();
        public List<PatchDeploymentItem> Deployed { get; set; } = new();
        public List<PatchDeploymentItem> Failed { get; set; } = new();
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
        public string DeploymentStatus { get; set; } = string.Empty;
        public DateTime? DeploymentDate { get; set; }
        public string? Remarks { get; set; }
    }
}