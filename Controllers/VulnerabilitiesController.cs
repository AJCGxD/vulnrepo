using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
using PatchPortal.Models.Entities;
using PatchPortal.Models.ViewModels;

namespace PatchPortal.Controllers
{
    [Authorize]
    public class VulnerabilitiesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public VulnerabilitiesController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? severity, string? platform)
        {
            var query = _db.SCPM_VulnerabilityRepository.AsQueryable();

            if (!string.IsNullOrEmpty(severity))
            {
                query = query.Where(v => v.Severity == severity);
            }

            if (!string.IsNullOrEmpty(platform))
            {
                query = query.Where(v => v.Product == platform);
            }

            var vulns = await query
                .OrderByDescending(v => v.Severity == "Critical" ? 4 :
                                        v.Severity == "High" ? 3 :
                                        v.Severity == "Medium" ? 2 : 1)
                .ThenByDescending(v => v.PublishedDate)
                .ToListAsync();

            return View(new VulnerabilityListViewModel
            {
                Vulnerabilities = vulns,
                SeverityFilter = severity,
                PlatformFilter = platform
            });
        }

        public async Task<IActionResult> Detail(int id)
        {
            var vuln = await _db.VulnerabilityRepository
                .Include(v => v.AssetVulnerabilities)
                    .ThenInclude(av => av.Asset)
                .FirstOrDefaultAsync(v => v.VulnerabilityId == id);

            if (vuln == null) return NotFound();

            var affectedAssets = vuln.AssetVulnerabilities.Select(av => new AffectedAssetItem
            {
                AssetId = av.AssetId,
                AssetName = av.Asset.AssetName,
                IPAddress = av.Asset.IPAddress ?? "N/A",
                AssetType = av.Asset.AssetType,
                Status = av.CurrentStatus,
                DetectionDate = av.DetectionDate
            }).ToList();

            return View(new VulnerabilityDetailViewModel
            {
                Vulnerability = vuln,
                AffectedAssets = affectedAssets
            });
        }

        // ── Admin CRUD ──────────────────────────────────────────────────

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateVulnerabilityViewModel
            {
                PublishedDate = DateTime.Today
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVulnerabilityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check for duplicate CVE
            var exists = await _db.VulnerabilityRepository.AnyAsync(v => v.CVE == model.CVE);
            if (exists)
            {
                ModelState.AddModelError("CVE", "A vulnerability with this CVE ID already exists.");
                return View(model);
            }

            var entity = new VulnerabilityRepository
            {
                CVE = model.CVE.Trim(),
                Title = model.Title.Trim(),
                Description = model.Description?.Trim(),
                Severity = model.Severity,
                CVSSScore = model.CVSSScore,
                Vendor = model.Vendor?.Trim(),
                Product = model.Product?.Trim(),
                PublishedDate = model.PublishedDate,
                ReferenceURL = model.ReferenceURL?.Trim(),
                SolutionURL = model.SolutionURL?.Trim(),
                SolutionNotes = model.SolutionNotes?.Trim()
            };

            _db.VulnerabilityRepository.Add(entity);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Vulnerability {entity.CVE} has been added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vuln = await _db.VulnerabilityRepository.FindAsync(id);
            if (vuln == null) return NotFound();

            var model = new EditVulnerabilityViewModel
            {
                VulnerabilityId = vuln.VulnerabilityId,
                CVE = vuln.CVE,
                Title = vuln.Title,
                Description = vuln.Description,
                Severity = vuln.Severity,
                CVSSScore = vuln.CVSSScore,
                Vendor = vuln.Vendor,
                Product = vuln.Product,
                PublishedDate = vuln.PublishedDate,
                ReferenceURL = vuln.ReferenceURL,
                SolutionURL = vuln.SolutionURL,
                SolutionNotes = vuln.SolutionNotes
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditVulnerabilityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var vuln = await _db.VulnerabilityRepository.FindAsync(model.VulnerabilityId);
            if (vuln == null) return NotFound();

            // Check duplicate CVE (exclude current record)
            var duplicate = await _db.VulnerabilityRepository
                .AnyAsync(v => v.CVE == model.CVE && v.VulnerabilityId != model.VulnerabilityId);
            if (duplicate)
            {
                ModelState.AddModelError("CVE", "Another vulnerability with this CVE ID already exists.");
                return View(model);
            }

            vuln.CVE = model.CVE.Trim();
            vuln.Title = model.Title.Trim();
            vuln.Description = model.Description?.Trim();
            vuln.Severity = model.Severity;
            vuln.CVSSScore = model.CVSSScore;
            vuln.Vendor = model.Vendor?.Trim();
            vuln.Product = model.Product?.Trim();
            vuln.PublishedDate = model.PublishedDate;
            vuln.ReferenceURL = model.ReferenceURL?.Trim();
            vuln.SolutionURL = model.SolutionURL?.Trim();
            vuln.SolutionNotes = model.SolutionNotes?.Trim();

            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Vulnerability {vuln.CVE} has been updated.";
            return RedirectToAction(nameof(Detail), new { id = vuln.VulnerabilityId });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var vuln = await _db.VulnerabilityRepository.FindAsync(id);
            if (vuln == null) return NotFound();

            var cve = vuln.CVE;
            _db.VulnerabilityRepository.Remove(vuln);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Vulnerability {cve} has been deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}