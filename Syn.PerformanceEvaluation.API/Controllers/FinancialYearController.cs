

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Syn.PerformanceEvaluation.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.Logger;
    using sdkCommon = SDK.Common;
    using Syn.PerformanceEvaluation.Entities;
    using Syn.PerformanceEvaluation.Services;
    using System.Net;
    using Microsoft.AspNetCore.JsonPatch.Exceptions;

    [Route("api/financialyear")]
    [ApiController]
    public class FinancialYearController : APIControllerBase
    {

        private readonly IFinancialYearService _fyService;
        private readonly Logger.ILogger<FinancialYearController> _logger;

        public FinancialYearController(ILogger<FinancialYearController> logger, IFinancialYearService fyService)
        {
            _fyService = fyService;
            _logger = logger;
        }


        // GET: api/<FYController>
        [HttpGet]
        [ProducesResponseType(typeof(FinancialyearDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(FinancialyearDTO), Key = nameof(Financialyear))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _fyService.GetFinancialYear(querySpec);

            var response = new APIResponse<FinancialyearDTO>
            {
                records = data
            };

            return Ok(response);
        }

        // GET api/<FYController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FinancialyearDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get(string id)
        {
            Guid financialyearid;
            if (!Guid.TryParse(id, out financialyearid) || financialyearid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Financial Year Id");
                return BadRequest("Invalid Financial Year Id");
            }
            var record = await _fyService.GetFinancialYear(financialyearid);
            if (record == null)
            {
                return NotFound("No record found");
            }
            return Ok(record);
        }

        // POST api/<FYController>
        [HttpPost]
        [ProducesResponseType(typeof(Financialyear), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(FinancialyearDTO financialyear)
        {
            _logger.LogInformation($"Executing the Post Function to insert Financial Year information for {financialyear.Financialyearid}");

            if (financialyear.Deleted == true) return Conflict("Financial year can't be created with Deleted flag set to true");

            return await _fyService.AddFinancialYear(financialyear);
        }


        // PUT api/<FYController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(FinancialyearDTO financialyear)
        {
            Guid financialyearid;
            _logger.LogDebug($"Put Category Details by Category Id: Entered  ");
            if (!Guid.TryParse(Convert.ToString(financialyear.Financialyearid), out financialyearid) || financialyearid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Financial Year Id");
                return BadRequest("Invalid Financial Year Id");
            }

            return await _fyService.UpdateFinancialYear(financialyear);
        }

        // DELETE api/<FYController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid financialyearid;
            if (!Guid.TryParse(Convert.ToString(id), out financialyearid) || financialyearid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Financial Year Id:{id}");
                return BadRequest("Invalid Financial Year Id");
            }

            return await _fyService.DeleteFinancialYear(financialyearid);
        }
    }
}
