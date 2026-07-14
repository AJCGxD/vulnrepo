using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
using PatchPortal.Models.Entities;
using PatchPortal.Models.ViewModels;

namespace PatchPortal.Controllers
{
    [Authorize]
    public class PatchManagementController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PatchManagementController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ── Index ────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var deployments = await _db.PatchDeployments
                .Include(d => d.Patch)
                .Include(d => d.Asset)
                .ToListAsync();

            var allPatches = await _db.PatchRepository
                .Select(p => new PatchRepositoryItem
                {
                    PatchId         = p.PatchId,
                    PatchNumber     = p.PatchNumber,
                    PatchTitle      = p.PatchTitle,
                    Vendor          = p.Vendor,
                    ReleaseDate     = p.ReleaseDate,
                    Description     = p.Description,
                    DownloadLink    = p.DownloadLink,
                    DeploymentCount = p.Deployments.Count
                })
                .OrderByDescending(p => p.ReleaseDate)
                .ToListAsync();

            var items = deployments.Select(d => new PatchDeploymentItem
            {
                DeploymentId     = d.DeploymentId,
                PatchId          = d.PatchId,
                PatchNumber      = d.Patch?.PatchNumber ?? "Unknown",
                PatchTitle       = d.Patch?.PatchTitle ?? "Unknown",
                Vendor           = d.Patch?.Vendor ?? "Unknown",
                AssetId          = d.AssetId,
                AssetName        = d.Asset?.AssetName ?? "Unknown Asset",
                IPAddress        = d.Asset?.IPAddress ?? "N/A",
                AssetType        = d.Asset?.AssetType ?? "Unknown",
                DeploymentStatus = d.DeploymentStatus ?? "Pending",
                DeploymentDate   = d.DeploymentDate,
                Remarks          = d.Remarks
            }).ToList();

            var vm = new PatchManagementViewModel
            {
                Pending    = items.Where(i => i.DeploymentStatus == "Pending").ToList(),
                Deployed   = items.Where(i => i.DeploymentStatus == "Deployed" || i.DeploymentStatus == "Installed").ToList(),
                Failed     = items.Where(i => i.DeploymentStatus == "Failed").ToList(),
                AllPatches = allPatches
            };

            return View(vm);
        }

        // ── Deploy ───────────────────────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deploy(int id)
        {
            var deployment = await _db.PatchDeployments.FindAsync(id);
            if (deployment != null)
            {
                deployment.DeploymentStatus = "Deployed";
                deployment.DeploymentDate = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Patch deployed successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkFailed(int id)
        {
            var deployment = await _db.PatchDeployments.FindAsync(id);
            if (deployment != null)
            {
                deployment.DeploymentStatus = "Failed";
                await _db.SaveChangesAsync();
                TempData["WarningMessage"] = "Deployment marked as failed.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetToPending(int id)
        {
            var deployment = await _db.PatchDeployments.FindAsync(id);
            if (deployment != null)
            {
                deployment.DeploymentStatus = "Pending";
                deployment.DeploymentDate = null;
                await _db.SaveChangesAsync();
                TempData["InfoMessage"] = "Deployment reset to pending.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Create Patch ─────────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult CreatePatch()
        {
            return View(new CreatePatchViewModel { ReleaseDate = DateTime.Today });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePatch(CreatePatchViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Duplicate patch number check
            var exists = await _db.PatchRepository.AnyAsync(p => p.PatchNumber == model.PatchNumber);
            if (exists)
            {
                ModelState.AddModelError("PatchNumber", "A patch with this number already exists.");
                return View(model);
            }

            var patch = new PatchRepository
            {
                PatchNumber  = model.PatchNumber.Trim(),
                PatchTitle   = model.PatchTitle.Trim(),
                Vendor       = model.Vendor.Trim(),
                ReleaseDate  = model.ReleaseDate,
                Description  = model.Description?.Trim(),
                DownloadLink = model.DownloadLink?.Trim()
            };

            _db.PatchRepository.Add(patch);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Patch '{patch.PatchNumber}' added to repository.";
            return RedirectToAction(nameof(Index));
        }

        // ── Schedule Deployment ───────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ScheduleDeployment(int? patchId = null, int? assetId = null)
        {
            var patches = await _db.PatchRepository
                .OrderByDescending(p => p.ReleaseDate)
                .Select(p => new SelectListItem
                {
                    Value    = p.PatchId.ToString(),
                    Text     = $"{p.PatchNumber} — {p.PatchTitle} ({p.Vendor})",
                    Selected = patchId.HasValue && p.PatchId == patchId.Value
                })
                .ToListAsync();

            var assets = await _db.Assets
                .OrderBy(a => a.AssetName)
                .Select(a => new SelectListItem
                {
                    Value    = a.AssetId.ToString(),
                    Text     = $"{a.AssetName} ({a.IPAddress ?? "no IP"}) — {a.AssetType}",
                    Selected = assetId.HasValue && a.AssetId == assetId.Value
                })
                .ToListAsync();

            // Show open vulns for the pre-selected asset
            var assetVulns = new List<AssetVulnContextItem>();
            if (assetId.HasValue)
            {
                assetVulns = await _db.AssetVulnerabilities
                    .Where(av => av.AssetId == assetId.Value && av.CurrentStatus == "Open")
                    .Include(av => av.Vulnerability)
                    .Select(av => new AssetVulnContextItem
                    {
                        CVE      = av.Vulnerability.CVE,
                        Title    = av.Vulnerability.Title,
                        Severity = av.Vulnerability.Severity ?? "Unknown",
                        Status   = av.CurrentStatus
                    })
                    .ToListAsync();
            }

            return View(new ScheduleDeploymentViewModel
            {
                PatchId              = patchId ?? 0,
                AssetId              = assetId ?? 0,
                AvailablePatches     = patches,
                AvailableAssets      = assets,
                AssetVulnerabilities = assetVulns
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ScheduleDeployment(ScheduleDeploymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailablePatches = await _db.PatchRepository
                    .OrderByDescending(p => p.ReleaseDate)
                    .Select(p => new SelectListItem { Value = p.PatchId.ToString(), Text = $"{p.PatchNumber} — {p.PatchTitle}" })
                    .ToListAsync();
                model.AvailableAssets = await _db.Assets
                    .OrderBy(a => a.AssetName)
                    .Select(a => new SelectListItem { Value = a.AssetId.ToString(), Text = $"{a.AssetName} ({a.IPAddress ?? "no IP"})" })
                    .ToListAsync();
                return View(model);
            }

            // Guard: already scheduled?
            var alreadyScheduled = await _db.PatchDeployments
                .AnyAsync(pd => pd.PatchId == model.PatchId
                             && pd.AssetId == model.AssetId
                             && pd.DeploymentStatus == "Pending");
            if (alreadyScheduled)
            {
                TempData["WarningMessage"] = "This patch is already scheduled (Pending) for the selected asset.";
                return RedirectToAction(nameof(Index));
            }

            _db.PatchDeployments.Add(new PatchDeployment
            {
                PatchId          = model.PatchId,
                AssetId          = model.AssetId,
                DeploymentStatus = "Pending",
                Remarks          = model.Remarks?.Trim()
            });

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patch deployment scheduled as Pending.";
            return RedirectToAction(nameof(Index));
        }

        // ── Delete Deployment ─────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDeployment(int id)
        {
            var dep = await _db.PatchDeployments.FindAsync(id);
            if (dep != null)
            {
                _db.PatchDeployments.Remove(dep);
                await _db.SaveChangesAsync();
                TempData["InfoMessage"] = "Deployment record removed.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}