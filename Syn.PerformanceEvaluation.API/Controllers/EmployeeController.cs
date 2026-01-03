
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Syn.PerformanceEvaluation.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using Syn.PerformanceEvaluation.Services;
    using System.Net;
    using sdkCommon = SDK.Common;
    using Syn.Logger;
    using Microsoft.AspNetCore.JsonPatch.Exceptions;

    [Route("api/employee")]
    [ApiController]
    public class EmployeeController : APIControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeeController> _logger;
        public EmployeeController(ILogger<EmployeeController> logger, IEmployeeService employeeService)
        {
            _employeeService = employeeService;
            _logger = logger;
        }


        // GET: api/<EmployeeController>
        [HttpGet]
        [ProducesResponseType(typeof(EmployeeDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(EmployeeDTO), Key = nameof(Employee))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _employeeService.GetEmployee(querySpec);

            var response = new APIResponse<EmployeeDTO>
            {
                records = data
            };
            return Ok(response);
        }
        
        // GET api/<EmployeeController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get(string id)
        {
            Guid employeeid;
            if (!Guid.TryParse(id, out employeeid) || employeeid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Employee Id");
                return BadRequest("Invalid Employee Id");
            }
            var data = await _employeeService.GetEmployee(employeeid);
            if (data == null)
            {
                return NotFound("No record found");
            }

            var response = new APIResponse<EmployeeDTO>
            {
                records = data
            };
            return Ok(response);
        }

        // POST api/<EmployeeController>
        [HttpPost]
        [ProducesResponseType(typeof(Employee), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(SupervisorDTO employee)
        {
            _logger.LogInformation($"Executing the Post Function to insert Employee information for {employee.Employeeid}");

            if (employee.Deleted == true) return Conflict("Employee can't be created with Deleted flag set to true");

            return await _employeeService.CreateEmployee(employee);
        }

        // PUT api/<EmployeeController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(SupervisorDTO employee)
        {
            Guid employeeid;
            _logger.LogDebug($"Put Employee Details by Employee Id: Entered  ");
            if (!Guid.TryParse(Convert.ToString(employee.Employeeid), out employeeid) || employeeid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Employee Id");
                return BadRequest("Invalid Employee Id");
            }

            return await _employeeService.UpdateEmployee(employee);
        }

        // DELETE api/<EmployeeController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid employeeid;
            if (!Guid.TryParse(Convert.ToString(id), out employeeid) || employeeid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Employee Id:{id}");
                return BadRequest("Invalid Employee Id");
            }

            return await _employeeService.DeleteEmployee(employeeid);
        }
    }
}
