

    
namespace Syn.PerformanceEvaluation.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using System.Net;
    using sdkCommon = SDK.Common;
    using Microsoft.AspNetCore.JsonPatch.Exceptions;
    using Syn.SDK.Common;
    using Syn.PerformanceEvaluation.Services;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    [Route("api/goals")]
    [ApiController]
    public class GoalController : APIControllerBase

    {
        private readonly IGoalService _goalService;
        private readonly Logger.ILogger<GoalController> _logger;

        public GoalController(Syn.Logger.ILogger<GoalController> logger, IGoalService goalService)
        {
            _goalService = goalService;
            _logger = logger;
        }
        
        // GET: api/<GoalController>
        [HttpGet]
        [ProducesResponseType(typeof(GoalsDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(GoalsDTO), Key = nameof(Goaldetail))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _goalService.GetGoals(querySpec);

            var response = new APIResponse<GoalsDTO>
            {
                records = data
            };
            return Ok(response);
        }

        // GET api/<GoalController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GoalsDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get(string id)
        {
            // Parse the input string to a GUID
            if (!Guid.TryParse(id, out Guid goalid) || goalid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Goal ID format or Goal ID is empty.");
                return BadRequest("Invalid Goal ID format or Goal ID is empty.");
            }

                var data = await _goalService.GetGoals(goalid);

                if (data == null)
                {
                    _logger.LogInformation($"No record found for Goal ID: {goalid}");
                    return NotFound($"No record found for Goal ID: {goalid}");
                }
                var response = new APIResponse<GoalsDTO>
                {
                    records = data
                };
                return Ok(response);

        }

        // POST api/<GoalController>
        [HttpPost]
        [ProducesResponseType(typeof(GoalsDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(GoalsDTO goaldetails)
        {
            _logger.LogInformation($"Executing the Post Function to insert Goal information for {goaldetails.Goalsettingid}");

            if (goaldetails.Deleted == true)
                return Conflict("Goal can't be created with Deleted flag set to true");

            return await _goalService.CreateGoals(goaldetails);
        }

        // PUT api/<GoalController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(GoalsDTO goal)
        {
            Guid goalId;
            _logger.LogDebug($"Put Goal Details by Goal Id: Entered");

            if (!Guid.TryParse(Convert.ToString(goal.Goaldetailsid), out goalId) || goalId == Guid.Empty)
            {
                _logger.LogWarning("Invalid Goal Id");
                return BadRequest("Invalid Goal Id");
            }

            return await _goalService.UpdateGoals(goal);
        }

        // DELETE api/<GoalController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid goalId;
            if (!Guid.TryParse(Convert.ToString(id), out goalId) || goalId == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Goal Id: {id}");
                return BadRequest("Invalid Goal Id");
            }

            return await _goalService.DeleteGoals(goalId);
        }
    }

    
}

