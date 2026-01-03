using Microsoft.AspNetCore.Mvc;
using Syn.PerformanceEvaluation.Entities;
using Syn.SDK.Common.Paging;
using sdkCommon = Syn.SDK.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syn.PerformanceEvaluation.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDTO>> GetEmployee(sdkCommon.QuerySpec querySpec);

        Task<List<EmployeeDTO>> GetEmployee(Guid employeeid);

        Task<IActionResult> CreateEmployee(SupervisorDTO employee);

        Task<IActionResult> UpdateEmployee(SupervisorDTO employee);
        Task<IActionResult> DeleteEmployee(Guid ratingid);
    }
}
