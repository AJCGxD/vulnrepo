using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
using PatchPortal.Models.ViewModels;

namespace PatchPortal.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;
        private readonly IComplianceService _complianceService;

        public DashboardService(ApplicationDbContext db, IComplianceService complianceService)
        {
            _db = db;
            _complianceService = complianceService;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var allAvs = await _db.AssetVulnerabilities
                .Include(av => av.Vulnerability)
                .Include(av => av.Asset)
                .ToListAsync();

            var deployments = await _db.PatchDeployments.ToListAsync();
            var compliance = await _complianceService.EvaluateAllAssetsAsync();

            // ── Vulnerability KPIs ───────────────────────────────────────────────
            int totalVulns = allAvs.Count;
            int openVulns = allAvs.Count(av => av.CurrentStatus == "Open");
            int inProgressVulns = allAvs.Count(av => av.CurrentStatus == "InProgress");
            int mitigated = allAvs.Count(av => av.CurrentStatus == "Mitigated");

            // ── Severity distribution (all, not just open) ───────────────────────
            int critical = allAvs.Count(av => av.Vulnerability.Severity == "Critical");
            int high = allAvs.Count(av => av.Vulnerability.Severity == "High");
            int medium = allAvs.Count(av => av.Vulnerability.Severity == "Medium");
            int low = allAvs.Count(av => av.Vulnerability.Severity == "Low");

            int criticalOpen = allAvs.Count(av =>
                av.CurrentStatus == "Open" &&
                av.Vulnerability.Severity == "Critical");

            // ── Deployment KPIs ──────────────────────────────────────────────────
            int pending = deployments.Count(d => d.DeploymentStatus == "Pending");
            int deployed = deployments.Count(d => d.DeploymentStatus == "Deployed");
            int failed = deployments.Count(d => d.DeploymentStatus == "Failed");

            // ── Top 5 critical/high open risks ────────────────────────────────────
            // Order by severity explicitly (mapping string to int for sort)
            var topRisks = allAvs
                .Where(av => av.CurrentStatus == "Open")
                .OrderByDescending(av => av.Vulnerability.Severity == "Critical" ? 4 :
                                         av.Vulnerability.Severity == "High" ? 3 :
                                         av.Vulnerability.Severity == "Medium" ? 2 : 1)
                .ThenBy(av => av.DetectionDate)
                .Take(5)
                .Select(av => new TopRiskItem
                {
                    AssetName = av.Asset.AssetName,
                    CVE = av.Vulnerability.CVE,
                    VulnTitle = av.Vulnerability.Title,
                    Severity = av.Vulnerability.Severity ?? "Unknown",
                    DetectionDate = av.DetectionDate ?? DateTime.MinValue,
                    AssetId = av.AssetId
                }).ToList();

            // ── Recent tracking activity ──────────────────────────────────────────
            var recentTracking = await _db.VulnerabilityTrackings
                .Include(vt => vt.AssetVulnerability).ThenInclude(av => av.Asset)
                .Include(vt => vt.AssetVulnerability).ThenInclude(av => av.Vulnerability)
                .Include(vt => vt.Assignee)
                .OrderByDescending(vt => vt.AssignedDate) // Using AssignedDate as recent
                .Take(5)
                .ToListAsync();

            var recentActivity = recentTracking
                .Select(vt => new RecentTrackingItem
                {
                    AssetName = vt.AssetVulnerability.Asset.AssetName,
                    CVE = vt.AssetVulnerability.Vulnerability.CVE,
                    Notes = vt.ResolutionNotes ?? "No notes",
                    UpdatedBy = vt.Assignee != null ? vt.Assignee.Username : string.Empty,
                    LastTriggeredDate = vt.AssignedDate ?? DateTime.MinValue
                })
                .ToList();

            return new DashboardViewModel
            {
                TotalVulnerabilities = totalVulns,
                OpenVulnerabilities = openVulns,
                InProgressVulnerabilities = inProgressVulns,
                MitigatedVulnerabilities = mitigated,
                TotalAssets = compliance.TotalAssets,
                CompliantAssets = compliance.CompliantAssets,
                NonCompliantAssets = compliance.NonCompliantAssets,
                PendingDeployments = pending,
                FailedDeployments = failed,
                CriticalOpenVulnerabilities = criticalOpen,
                SeverityCriticalCount = critical,
                SeverityHighCount = high,
                SeverityMediumCount = medium,
                SeverityLowCount = low,
                DeployedCount = deployed,
                PendingCount = pending,
                FailedCount = failed,
                TopRisks = topRisks,
                RecentActivity = recentActivity
            };
        }
    }
}