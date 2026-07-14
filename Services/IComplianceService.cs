using PatchPortal.Models.ViewModels;

namespace PatchPortal.Services
{
    public interface IComplianceService
    {
        Task<ComplianceViewModel> EvaluateAllAssetsAsync();
        Task<AssetComplianceResult> EvaluateAssetAsync(int assetId);
    }
}