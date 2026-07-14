using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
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

        public async Task<IActionResult> Index()
        {
            var deployments = await _db.PatchDeployments
                .Include(d => d.Patch)
                .Include(d => d.Asset)
                .ToListAsync();

            var items = deployments.Select(d => new PatchDeploymentItem
            {
                DeploymentId = d.DeploymentId,
                PatchNumber = d.Patch?.PatchNumber ?? "Unknown",
                PatchTitle = d.Patch?.PatchTitle ?? "Unknown",
                Vendor = d.Patch?.Vendor ?? "Unknown",
                AssetName = d.Asset?.AssetName ?? "Unknown Asset",
                IPAddress = d.Asset?.IPAddress ?? "N/A",
                AssetType = d.Asset?.AssetType ?? "Unknown",
                DeploymentStatus = d.DeploymentStatus ?? "Pending",
                DeploymentDate = d.DeploymentDate,
                Remarks = d.Remarks
            }).ToList();

            var vm = new PatchManagementViewModel
            {
                Pending = items.Where(i => i.DeploymentStatus == "Pending").ToList(),
                Deployed = items.Where(i => i.DeploymentStatus == "Deployed" || i.DeploymentStatus == "Installed").ToList(),
                Failed = items.Where(i => i.DeploymentStatus == "Failed").ToList()
            };

            return View(vm);
        }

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
            }
            return RedirectToAction(nameof(Index));
        }
    }
}