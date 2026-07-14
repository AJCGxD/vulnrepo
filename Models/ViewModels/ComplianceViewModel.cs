namespace PatchPortal.Models.ViewModels
{
    public class ComplianceViewModel
    {
        public List<AssetComplianceResult> Results { get; set; } = new();
        public int TotalAssets => Results.Count;
        public int CompliantAssets => Results.Count(r => r.IsCompliant);
        public int NonCompliantAssets => Results.Count(r => !r.IsCompliant);
        public int FullySecuredAssets => Results.Count(r => r.OpenVulnCount == 0);
        public double OverallCompliancePercent => TotalAssets == 0 ? 0 : Math.Round((double)CompliantAssets / TotalAssets * 100, 1);
    }

    public class AssetComplianceResult
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public bool IsCompliant { get; set; }
        public List<PolicyEvaluation> PolicyEvaluations { get; set; } = new();

        // ── Vulnerability counts ─────────────────────────────────────────────
        public int OpenVulnCount { get; set; }
        public int CriticalOpenCount { get; set; }
        public int HighOpenCount { get; set; }
        public int TotalVulnCount { get; set; }

        // ── Patch coverage ───────────────────────────────────────────────────
        public int DeployedPatchCount { get; set; }
        public int PendingPatchCount { get; set; }
        public int FailedPatchCount { get; set; }

        public double PatchCoveragePercent => TotalVulnCount == 0 ? 100.0
            : Math.Round((double)DeployedPatchCount / TotalVulnCount * 100, 1);
    }

    public class PolicyEvaluation
    {
        public string PolicyName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string FailReason { get; set; } = string.Empty;
    }
}