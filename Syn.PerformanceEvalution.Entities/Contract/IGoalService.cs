
namespace Syn.PerformanceEvaluation.Services
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using Syn.SDK.Common.Paging;
    using sdkCommon = SDK.Common;

    public interface IGoalService
    {
        Task<List<GoalsDTO>> GetGoals(sdkCommon.QuerySpec querySpec);

        Task<List<GoalsDTO>> GetGoals(Guid employeeid);

        Task<IActionResult> CreateGoals(GoalsDTO goaldetails);

        Task<IActionResult> UpdateGoals(GoalsDTO goal);
        Task<IActionResult> DeleteGoals(Guid goalid);
    }
}
