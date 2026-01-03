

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

    [Route("api/perspectives")]
    [ApiController]
    public class PerspectiveController : APIControllerBase
    {
        private readonly IPerspectiveService _perspectiveService;
        private readonly Logger.ILogger<PerspectiveController> _logger;

        public PerspectiveController(ILogger<PerspectiveController> logger, IPerspectiveService perspectiveService)
        {
            _perspectiveService = perspectiveService;
            _logger = logger;
        }


        // GET: api/<RatingsController>
        [HttpGet]
        [ProducesResponseType(typeof(PerspectiveDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(PerspectiveDTO), Key = nameof(Goalperspective))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _perspectiveService.GetPerspective(querySpec);

            var response = new APIResponse<PerspectiveDTO>
            {
                records = data
            };

            return Ok(response);
        }



        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PerspectiveDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get(string id)
        {
            Guid perspectiveid;
            if (!Guid.TryParse(id, out perspectiveid) || perspectiveid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Perspective Id");
                return BadRequest("Invalid Perspective Id");
            }
            var record = await _perspectiveService.GetPerspective(perspectiveid);
            if (record == null)
            {
                return NotFound("No record found");
            }
            return Ok(record);
        }

        // POST api/<RatingsController>
        [HttpPost]
        [ProducesResponseType(typeof(Goalperspective), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(PerspectiveDTO perspective)
        {

            _logger.LogInformation($"Executing the Post Function to insert Category information for {perspective.Goalperspectiveid}");

            if (perspective.Deleted == true) return Conflict("Perspective can't be created with Deleted flag set to true");

            return await _perspectiveService.CreatePerspective(perspective);
        }

        // PUT api/<RatingsController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(PerspectiveDTO perspective)
        {
            Guid perspectiveid;
            _logger.LogDebug($"Put Perspective Details by Perspective Id: Entered  ");
            if (!Guid.TryParse(Convert.ToString(perspective.Goalperspectiveid), out perspectiveid) || perspectiveid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Perspective Id");
                return BadRequest("Invalid Perspective Id");
            }

            return await _perspectiveService.UpdatePerspective(perspective);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid perspectiveid;
            if (!Guid.TryParse(Convert.ToString(id), out perspectiveid) || perspectiveid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Perspective Id:{id}");
                return BadRequest("Invalid Perspective Id");
            }

            return await _perspectiveService.DeletePerspective(perspectiveid);
        }
    }
}
