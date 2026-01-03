
namespace Syn.PerformanceEvaluation.Services
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using sdkCommon = SDK.Common;

    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetCategory(sdkCommon.QuerySpec querySpec);
        Task<CategoryDTO> GetCategory(Guid ratingcategoryid);
        Task<IActionResult> CreateCategory(CategoryDTO categoryDTO);
        Task<IActionResult> UpdateCategory(CategoryDTO categoryDTO);
        Task<IActionResult> DeleteCategory(Guid ratingcategoryid);
    }
}
