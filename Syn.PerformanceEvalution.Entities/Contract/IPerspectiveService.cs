using Microsoft.AspNetCore.Mvc;
using Syn.PerformanceEvaluation.Entities;
using Syn.SDK.Common.Paging;
using sdkCommon = Syn.SDK.Common;

namespace Syn.PerformanceEvaluation.Services
{
    public interface IPerspectiveService
    {
        //GET all records
        Task<List<PerspectiveDTO>> GetPerspective(sdkCommon.QuerySpec querySpec);

        //Get Record by Id
        Task<PerspectiveDTO> GetPerspective(Guid perspectiveid);

        //POST record
        Task<IActionResult> CreatePerspective(PerspectiveDTO perspective);

        //Put Record
        Task<IActionResult> UpdatePerspective(PerspectiveDTO perspective);

        //DELETE record
        Task<IActionResult> DeletePerspective(Guid perspectiveid);
    }
}
