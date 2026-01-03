using Microsoft.AspNetCore.Mvc;
using Syn.PerformanceEvaluation.Entities;
using sdkCommon = Syn.SDK.Common;


namespace Syn.PerformanceEvaluation.Services
{
    public interface IAssessmentService
    {
        Task<List<AssessmentDTO>> GetAssessment(sdkCommon.QuerySpec querySpec);

        Task<List<AssessmentDTO>> GetAssessment(Guid employeeid);

        Task<IActionResult> CreateAssessment(AssessmentDTO assessment);

        Task<IActionResult> UpdateAssessment(AssessmentDTO assessment);

        Task<IActionResult> DeleteAssessment(Guid assessmentid);
    }
}
