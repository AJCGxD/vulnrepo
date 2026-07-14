namespace PatchPortal.Models.ViewModels
{
    public class DashboardViewModel
    {
        // ── Vulnerability KPIs ───────────────────────────────────────────────
        public int TotalVulnerabilities { get; set; }          // asset-linked exposures
        public int TotalDistinctCVEs { get; set; }             // rows in VulnerabilityRepository
        public int OpenVulnerabilities { get; set; }
        public int InProgressVulnerabilities { get; set; }
        public int MitigatedVulnerabilities { get; set; }

        // ── Asset KPIs ───────────────────────────────────────────────────────
        public int TotalAssets { get; set; }
        public int AssetsWithOpenVulns { get; set; }
        public int CompliantAssets { get; set; }
        public int NonCompliantAssets { get; set; }
        public double CompliancePercentage => TotalAssets == 0 ? 0 : Math.Round((double)CompliantAssets / TotalAssets * 100, 1);

        // ── Patch KPIs ───────────────────────────────────────────────────────
        public int PendingDeployments { get; set; }
        public int FailedDeployments { get; set; }
        public int DeployedCount { get; set; }
        public int PendingCount { get; set; }
        public int FailedCount { get; set; }

        // ── Severity breakdown ───────────────────────────────────────────────
        public int CriticalOpenVulnerabilities { get; set; }
        public int SeverityCriticalCount { get; set; }
        public int SeverityHighCount { get; set; }
        public int SeverityMediumCount { get; set; }
        public int SeverityLowCount { get; set; }

        // ── Tables ───────────────────────────────────────────────────────────
        public List<TopRiskItem> TopRisks { get; set; } = new();
        public List<RecentTrackingItem> RecentActivity { get; set; } = new();
    }

    public class TopRiskItem
    {
        public string AssetName { get; set; } = string.Empty;
        public string CVE { get; set; } = string.Empty;
        public string VulnTitle { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public DateTime DetectionDate { get; set; }
        public int AssetId { get; set; }
        public int VulnerabilityId { get; set; }
    }

    public class RecentTrackingItem
    {
        public string AssetName { get; set; } = string.Empty;
        public string CVE { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime LastTriggeredDate { get; set; }
    }
}