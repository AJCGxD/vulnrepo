namespace PatchPortal.Models.ViewModels
{
    public class ComplianceViewModel
    {
        public List<AssetComplianceResult> Results { get; set; } = new();
        public int TotalAssets => Results.Count;
        public int CompliantAssets => Results.Count(r => r.IsCompliant);
        public int NonCompliantAssets => Results.Count(r => !r.IsCompliant);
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
        public int OpenVulnCount { get; set; }
        public int CriticalOpenCount { get; set; }
        public int HighOpenCount { get; set; }
    }

    public class PolicyEvaluation
    {
        public string PolicyName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string FailReason { get; set; } = string.Empty;
    }
}