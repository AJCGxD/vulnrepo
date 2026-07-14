using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatchPortal.Services;

namespace PatchPortal.Controllers
{
    [Authorize]
    public class ComplianceController : Controller
    {
        private readonly IComplianceService _complianceService;

        public ComplianceController(IComplianceService complianceService)
        {
            _complianceService = complianceService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _complianceService.EvaluateAllAssetsAsync();
            return View(data);
        }
    }
}