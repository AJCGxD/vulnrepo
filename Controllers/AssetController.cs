
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
using PatchPortal.Models.Entities;
using PatchPortal.Models.ViewModels;
using PatchPortal.Services;

namespace PatchPortal.Controllers
{
    [Authorize]
    public class AssetsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IComplianceService _complianceService;

        public AssetsController(ApplicationDbContext db, IComplianceService complianceService)
        {
            _db = db;
            _complianceService = complianceService;
        }

        // GET /Assets
        public async Task<IActionResult> Index()
        {
            var assets = await _db.Assets
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.Vulnerability)
                .ToListAsync();

            assets = assets
                .OrderBy(a => a.AssetName)
                .ToList();

            var complianceResult = await _complianceService.EvaluateAllAssetsAsync();
            var complianceDict = complianceResult.Results.ToDictionary(r => r.AssetId, r => r.IsCompliant);

            var summaryItems = assets.Select(a => new AssetSummaryItem
            {
                AssetId = a.AssetId,
                AssetName = a.AssetName,
                IPAddress = a.IPAddress ?? "N/A",
                AssetType = a.AssetType,
                Owner = a.Owner ?? "Unassigned",
                OpenVulnCount = a.AssetVulnerabilities.Count(av => av.CurrentStatus == "Open" || av.CurrentStatus == "InProgress"),
                TotalVulnCount = a.AssetVulnerabilities.Count,
                IsCompliant = complianceDict.TryGetValue(a.AssetId, out var c) && c
            }).ToList();

            return View(new AssetListViewModel { Assets = summaryItems });
        }

        // GET /Assets/Detail/{id}
        public async Task<IActionResult> Detail(int id)
        {
            var asset = await _db.Assets
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.Vulnerability)
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.TrackingRecords)
                .Include(a => a.PatchDeployments)
                .FirstOrDefaultAsync(a => a.AssetId == id);

            if (asset == null) return NotFound();

            var patchesById = await _db.PatchRepository.ToDictionaryAsync(p => p.PatchId);

            var vulnItems = asset.AssetVulnerabilities
                .OrderByDescending(av => av.Vulnerability.Severity == "Critical" ? 4 :
                                         av.Vulnerability.Severity == "High" ? 3 :
                                         av.Vulnerability.Severity == "Medium" ? 2 : 1)
                .Select(av => new AssetVulnItem
                {
                    AssetVulnerabilityId = av.AssetVulnerabilityId,
                    CVE = av.Vulnerability.CVE,
                    Title = av.Vulnerability.Title,
                    Severity = av.Vulnerability.Severity ?? "Unknown",
                    Status = av.CurrentStatus,
                    DetectionDate = av.DetectionDate,
                    PlatformType = av.Vulnerability.Product ?? "Generic",
                    TrackingNotes = av.TrackingRecords
                        .OrderByDescending(t => t.AssignedDate)
                        .Select(t => $"[{t.AssignedDate:dd MMM yyyy}] Status: {t.Status} - {t.ResolutionNotes}")
                        .ToList()
                }).ToList();

            var deployItems = asset.PatchDeployments
                .OrderByDescending(pd => pd.DeploymentDate)
                .Select(pd =>
                {
                    patchesById.TryGetValue(pd.PatchId, out var patch);

                    return new DeploymentItem
                    {
                        DeploymentId = pd.DeploymentId,
                        PatchTitle = patch?.PatchTitle ?? "Unknown Patch",
                        PatchNumber = patch?.PatchNumber ?? "N/A",
                        Status = pd.DeploymentStatus ?? "Pending",
                        DeploymentDate = pd.DeploymentDate,
                        Remarks = pd.Remarks
                    };
                }).ToList();

            return View(new AssetDetailViewModel
            {
                Asset = asset,
                Vulnerabilities = vulnItems,
                Deployments = deployItems
            });
        }
    }
}