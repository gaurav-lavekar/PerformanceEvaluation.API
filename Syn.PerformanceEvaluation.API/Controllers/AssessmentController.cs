using Microsoft.AspNetCore.JsonPatch.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Syn.PerformanceEvaluation.Entities;
using Syn.PerformanceEvaluation.Services;
using sdkCommon = Syn.SDK.Common;
using System.Net;

namespace Syn.PerformanceEvaluation.API.Controllers
{
    [Route("api/assessments")]
    [ApiController]
    public class AssessmentController : APIControllerBase
    {
        private readonly IAssessmentService _assessmentService;
        private readonly Logger.ILogger<AssessmentController> _logger;

        public AssessmentController(Syn.Logger.ILogger<AssessmentController> logger, IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
            _logger = logger;
        }

        // GET: api/<AssessmentController>
        [HttpGet]
        [ProducesResponseType(typeof(AssessmentDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(AssessmentDTO), Key = nameof(Assessment))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _assessmentService.GetAssessment(querySpec);

            var response = new APIResponse<AssessmentDTO>
            {
                records = data
            };
            return Ok(response);
        }

        // GET api/<AssessmentController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AssessmentDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get(string id)
        {
            if (!Guid.TryParse(id, out Guid assessmentid) || assessmentid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Assessment ID format or Assessment ID is empty.");
                return BadRequest("Invalid Assessment ID format or Assessment ID is empty.");
            }

            var data = await _assessmentService.GetAssessment(assessmentid);

            if (data == null)
            {
                _logger.LogInformation($"No record found for Assessment ID: {assessmentid}");
                return NotFound($"No record found for Assessment ID: {assessmentid}");
            }
            var response = new APIResponse<AssessmentDTO>
            {
                records = data
            };
            return Ok(response);
        }

        // POST api/<AssessmentController>
        [HttpPost]
        [ProducesResponseType(typeof(AssessmentDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(AssessmentDTO assessment)
        {
            _logger.LogInformation($"Executing the Post Function to insert Assessment information for {assessment.Assessmentid}");

            if (assessment.Deleted == true)
                return Conflict("Assessment can't be created with Deleted flag set to true");

            return await _assessmentService.CreateAssessment(assessment);
        }

        // PUT api/<AssessmentController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(AssessmentDTO assessment)
        {
            Guid assessmentid;
            _logger.LogDebug($"Put Assessment Details by Assessment Id: Entered");

            if (!Guid.TryParse(Convert.ToString(assessment.Assessmentid), out assessmentid) || assessmentid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Assessment ID");
                return BadRequest("Invalid Assessment ID");
            }

            return await _assessmentService.UpdateAssessment(assessment);
        }

        // DELETE api/<AssessmentController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(String id)
        {
            Guid assessmentid;
            if (!Guid.TryParse(Convert.ToString(id), out assessmentid) || assessmentid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Assessment Id: {id}");
                return BadRequest("Invalid Assessment Id");
            }

            return await _assessmentService.DeleteAssessment(assessmentid);
        }
    }
}
