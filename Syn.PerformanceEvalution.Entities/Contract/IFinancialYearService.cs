
namespace Syn.PerformanceEvaluation.Services
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using sdkCommon = SDK.Common;

    public interface IFinancialYearService
    {
        Task<List<FinancialyearDTO>> GetFinancialYear(sdkCommon.QuerySpec querySpec);
        Task<FinancialyearDTO> GetFinancialYear(Guid financialyearid);
        Task<IActionResult> AddFinancialYear(FinancialyearDTO financialyearDTO);
        Task<IActionResult> UpdateFinancialYear(FinancialyearDTO financialyearDTO);
        Task<IActionResult> DeleteFinancialYear(Guid financialyearid);
    }
}
