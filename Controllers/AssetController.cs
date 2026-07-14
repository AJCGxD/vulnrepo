using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        // ── Index ────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var assets = await _db.Assets
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.Vulnerability)
                .OrderBy(a => a.AssetName)
                .ToListAsync();

            var complianceResult = await _complianceService.EvaluateAllAssetsAsync();
            var complianceDict = complianceResult.Results.ToDictionary(r => r.AssetId, r => r.IsCompliant);

            var summaryItems = assets.Select(a => new AssetSummaryItem
            {
                AssetId        = a.AssetId,
                AssetName      = a.AssetName,
                IPAddress      = a.IPAddress ?? "N/A",
                AssetType      = a.AssetType,
                Owner          = a.Owner ?? "Unassigned",
                OpenVulnCount  = a.AssetVulnerabilities.Count(av => av.CurrentStatus == "Open" || av.CurrentStatus == "InProgress"),
                TotalVulnCount = a.AssetVulnerabilities.Count,
                IsCompliant    = complianceDict.TryGetValue(a.AssetId, out var c) && c
            }).ToList();

            return View(new AssetListViewModel { Assets = summaryItems });
        }

        // ── Detail ───────────────────────────────────────────────────────────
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
                                         av.Vulnerability.Severity == "High"     ? 3 :
                                         av.Vulnerability.Severity == "Medium"   ? 2 : 1)
                .Select(av => new AssetVulnItem
                {
                    AssetVulnerabilityId = av.AssetVulnerabilityId,
                    CVE            = av.Vulnerability.CVE,
                    Title          = av.Vulnerability.Title,
                    Severity       = av.Vulnerability.Severity ?? "Unknown",
                    Status         = av.CurrentStatus,
                    DetectionDate  = av.DetectionDate,
                    PlatformType   = av.Vulnerability.Product ?? "Generic",
                    TrackingNotes  = av.TrackingRecords
                        .OrderByDescending(t => t.AssignedDate)
                        .Select(t => $"[{t.AssignedDate:dd MMM yyyy}] Status: {t.Status} — {t.ResolutionNotes}")
                        .ToList()
                }).ToList();

            var deployItems = asset.PatchDeployments
                .OrderByDescending(pd => pd.DeploymentDate)
                .Select(pd =>
                {
                    patchesById.TryGetValue(pd.PatchId, out var patch);
                    return new DeploymentItem
                    {
                        DeploymentId  = pd.DeploymentId,
                        PatchTitle    = patch?.PatchTitle ?? "Unknown Patch",
                        PatchNumber   = patch?.PatchNumber ?? "N/A",
                        Status        = pd.DeploymentStatus ?? "Pending",
                        DeploymentDate = pd.DeploymentDate,
                        Remarks       = pd.Remarks
                    };
                }).ToList();

            // Vulnerabilities not yet assigned to this asset (for the assign form)
            var existingVulnIds = asset.AssetVulnerabilities.Select(av => av.VulnerabilityId).ToHashSet();
            var availableVulns = await _db.VulnerabilityRepository
                .Where(v => !existingVulnIds.Contains(v.VulnerabilityId))
                .OrderBy(v => v.CVE)
                .Select(v => new SelectListItem
                {
                    Value = v.VulnerabilityId.ToString(),
                    Text  = $"{v.CVE} — {v.Title} [{v.Severity}]"
                })
                .ToListAsync();

            return View(new AssetDetailViewModel
            {
                Asset                   = asset,
                Vulnerabilities         = vulnItems,
                Deployments             = deployItems,
                AvailableVulnerabilities = availableVulns
            });
        }

        // ── Create ───────────────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateAssetViewModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAssetViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var asset = new Asset
            {
                AssetName       = model.AssetName.Trim(),
                AssetType       = model.AssetType.Trim(),
                HostName        = model.HostName?.Trim(),
                IPAddress       = model.IPAddress?.Trim(),
                OperatingSystem = model.OperatingSystem?.Trim(),
                Owner           = model.Owner?.Trim(),
                Location        = model.Location?.Trim(),
                Environment     = model.Environment?.Trim(),
                Status          = model.Status
            };

            _db.Assets.Add(asset);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{asset.AssetName}' registered successfully.";
            return RedirectToAction(nameof(Detail), new { id = asset.AssetId });
        }

        // ── Edit ─────────────────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return NotFound();

            return View(new EditAssetViewModel
            {
                AssetId         = asset.AssetId,
                AssetName       = asset.AssetName,
                AssetType       = asset.AssetType,
                HostName        = asset.HostName,
                IPAddress       = asset.IPAddress,
                OperatingSystem = asset.OperatingSystem,
                Owner           = asset.Owner,
                Location        = asset.Location,
                Environment     = asset.Environment,
                Status          = asset.Status ?? "Active"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditAssetViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var asset = await _db.Assets.FindAsync(model.AssetId);
            if (asset == null) return NotFound();

            asset.AssetName       = model.AssetName.Trim();
            asset.AssetType       = model.AssetType.Trim();
            asset.HostName        = model.HostName?.Trim();
            asset.IPAddress       = model.IPAddress?.Trim();
            asset.OperatingSystem = model.OperatingSystem?.Trim();
            asset.Owner           = model.Owner?.Trim();
            asset.Location        = model.Location?.Trim();
            asset.Environment     = model.Environment?.Trim();
            asset.Status          = model.Status;

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{asset.AssetName}' updated.";
            return RedirectToAction(nameof(Detail), new { id = asset.AssetId });
        }

        // ── Delete ───────────────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var asset = await _db.Assets.FindAsync(id);
            if (asset == null) return NotFound();

            var name = asset.AssetName;
            _db.Assets.Remove(asset);          // cascades to AssetVulnerabilities & PatchDeployments
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{name}' and all associated records deleted.";
            return RedirectToAction(nameof(Index));
        }

        // ── Assign Vulnerability ─────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignVulnerability(int assetId, int vulnerabilityId)
        {
            // Guard: already linked?
            var alreadyLinked = await _db.AssetVulnerabilities
                .AnyAsync(av => av.AssetId == assetId && av.VulnerabilityId == vulnerabilityId);

            if (!alreadyLinked)
            {
                _db.AssetVulnerabilities.Add(new AssetVulnerability
                {
                    AssetId         = assetId,
                    VulnerabilityId = vulnerabilityId,
                    DetectionDate   = DateTime.UtcNow,
                    CurrentStatus   = "Open"
                });
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vulnerability assigned to this asset.";
            }
            else
            {
                TempData["WarningMessage"] = "This vulnerability is already linked to the asset.";
            }

            return RedirectToAction(nameof(Detail), new { id = assetId });
        }

        // ── Update Vulnerability Status ───────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVulnStatus(int assetVulnerabilityId, string status, int assetId)
        {
            var av = await _db.AssetVulnerabilities.FindAsync(assetVulnerabilityId);
            if (av != null)
            {
                av.CurrentStatus = status;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Status updated to '{status}'.";
            }
            return RedirectToAction(nameof(Detail), new { id = assetId });
        }
    }
}