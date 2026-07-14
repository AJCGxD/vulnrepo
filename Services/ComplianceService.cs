using Microsoft.EntityFrameworkCore;
using PatchPortal.Data;
using PatchPortal.Models.Entities;
using PatchPortal.Models.ViewModels;

namespace PatchPortal.Services
{
    public class ComplianceService : IComplianceService
    {
        private readonly ApplicationDbContext _db;

        public ComplianceService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<ComplianceViewModel> EvaluateAllAssetsAsync()
        {
            var assets = await _db.Assets
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.Vulnerability)
                .Include(a => a.PatchDeployments)
                .ToListAsync();

            var policies = await _db.CompliancePolicies.ToListAsync();
            var results = new ComplianceViewModel();

            foreach (var asset in assets)
            {
                var result = EvaluateAssetInternal(asset, policies);
                results.Results.Add(result);
            }

            return results;
        }

        public async Task<AssetComplianceResult> EvaluateAssetAsync(int assetId)
        {
            var asset = await _db.Assets
                .Include(a => a.AssetVulnerabilities)
                    .ThenInclude(av => av.Vulnerability)
                .Include(a => a.PatchDeployments)
                .FirstOrDefaultAsync(a => a.AssetId == assetId);

            if (asset == null) return null;

            var policies = await _db.CompliancePolicies.ToListAsync();
            return EvaluateAssetInternal(asset, policies);
        }

        private AssetComplianceResult EvaluateAssetInternal(Asset asset, List<CompliancePolicy> policies)
        {
            var result = new AssetComplianceResult
            {
                AssetId   = asset.AssetId,
                AssetName = asset.AssetName,
                IPAddress = asset.IPAddress ?? "N/A",
                AssetType = asset.AssetType,
                IsCompliant = true
            };

            // ── Vulnerability counts ─────────────────────────────────────────────
            var openVulns = asset.AssetVulnerabilities
                .Where(av => av.CurrentStatus == "Open")
                .Select(av => av.Vulnerability)
                .ToList();

            result.TotalVulnCount    = asset.AssetVulnerabilities.Count;
            result.OpenVulnCount     = openVulns.Count;
            result.CriticalOpenCount = openVulns.Count(v => v.Severity == "Critical");
            result.HighOpenCount     = openVulns.Count(v => v.Severity == "High");

            // ── Patch coverage ───────────────────────────────────────────────────
            result.DeployedPatchCount = asset.PatchDeployments
                .Count(pd => pd.DeploymentStatus == "Deployed" || pd.DeploymentStatus == "Installed");
            result.PendingPatchCount  = asset.PatchDeployments
                .Count(pd => pd.DeploymentStatus == "Pending");
            result.FailedPatchCount   = asset.PatchDeployments
                .Count(pd => pd.DeploymentStatus == "Failed");

            // ── Policy evaluation ────────────────────────────────────────────────
            var applicablePolicies = policies
                .Where(p => string.IsNullOrEmpty(p.Category) || p.Category == asset.AssetType)
                .ToList();

            if (applicablePolicies.Any())
            {
                foreach (var policy in applicablePolicies)
                {
                    var eval = new PolicyEvaluation
                    {
                        PolicyName  = policy.PolicyName,
                        Description = policy.Description ?? string.Empty
                    };

                    if (policy.Severity == "Critical" && result.CriticalOpenCount > 0)
                    {
                        eval.Passed    = false;
                        eval.FailReason = $"Asset has {result.CriticalOpenCount} open Critical vulnerabilities.";
                        result.IsCompliant = false;
                    }
                    else if (policy.Severity == "High" && (result.CriticalOpenCount > 0 || result.HighOpenCount > 0))
                    {
                        eval.Passed    = false;
                        eval.FailReason = "Asset has High or Critical open vulnerabilities.";
                        result.IsCompliant = false;
                    }
                    else
                    {
                        eval.Passed = true;
                    }

                    result.PolicyEvaluations.Add(eval);
                }
            }
            else
            {
                // ── Fallback baseline rule (no policies configured) ──────────────
                var baselineEval = new PolicyEvaluation
                {
                    PolicyName  = "Baseline Security Rule",
                    Description = "Auto-applied: no custom policies configured. Any open Critical vulnerability causes non-compliance."
                };

                if (result.CriticalOpenCount > 0)
                {
                    baselineEval.Passed    = false;
                    baselineEval.FailReason = $"Asset has {result.CriticalOpenCount} open Critical vulnerability(s).";
                    result.IsCompliant = false;
                }
                else
                {
                    baselineEval.Passed = true;
                }

                result.PolicyEvaluations.Add(baselineEval);
            }

            return result;
        }
    }
}