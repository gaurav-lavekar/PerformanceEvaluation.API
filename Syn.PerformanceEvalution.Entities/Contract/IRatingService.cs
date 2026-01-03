namespace Syn.PerformanceEvaluation.Services
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using System.Threading.Tasks;
    using sdkCommon = SDK.Common;
    using Syn.SDK.Common.Paging;

    public interface IRatingService
    {
        Task<List<RatingDTO>> GetRatings(sdkCommon.QuerySpec querySpec);

        Task<RatingDTO> GetRating(Guid ratingid);
        Task<IActionResult> CreateRating(RatingDTO rating);

        Task<IActionResult> UpdateRating(RatingDTO rating);
        Task<IActionResult> DeleteRating(Guid ratingid);
    }
}
