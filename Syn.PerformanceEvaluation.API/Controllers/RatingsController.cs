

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

    [Route("api/ratings")]
    [ApiController]
    public class RatingsController : APIControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly Logger.ILogger<RatingsController> _logger;

        public RatingsController(ILogger<RatingsController> logger, IRatingService ratingService)
        {
            _ratingService = ratingService;
            _logger = logger;
        }


        // GET: api/<RatingsController>
        [HttpGet]
        [ProducesResponseType(typeof(RatingDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(RatingDTO), Key = nameof(Rating))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _ratingService.GetRatings(querySpec);

            var response = new APIResponse<RatingDTO>
            {
                records = data
            };

            return Ok(response);
        }

        // GET api/<RatingsController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RatingDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get(string id)
        {
            Guid ratingid;
            if (!Guid.TryParse(id, out ratingid) || ratingid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Rating Id");
                return BadRequest("Invalid Rating Id");
            }
            var record = await _ratingService.GetRating(ratingid);
            if (record == null) 
            {
                return NotFound("No record found");
            }
            return Ok(record);
        }

        // POST api/<RatingsController>
        [HttpPost]
        [ProducesResponseType(typeof(Rating), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(RatingDTO rating)
        {
            _logger.LogInformation($"Executing the Post Function to insert Category information for {rating.Ratingid}");

            if (rating.Deleted == true) return Conflict("Rating can't be created with Deleted flag set to true");

            return await _ratingService.CreateRating(rating);
        }

        // PUT api/<RatingsController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(RatingDTO rating)
        {
            Guid ratingid;
            _logger.LogDebug($"Put rating by rating id: Entered  ");
            if (!Guid.TryParse(Convert.ToString(rating.Ratingid), out ratingid) || ratingid == Guid.Empty)
            {
                _logger.LogWarning("InValid Ratingid");
                return BadRequest("InValid Ratingid");
            }

            return await _ratingService.UpdateRating(rating);
            
        }

        // DELETE api/<RatingsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid ratingid;
            if (!Guid.TryParse(Convert.ToString(id), out ratingid) || ratingid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Rating Id:{id}");
                return BadRequest("Invalid Rating Id");
            }

            return await _ratingService.DeleteRating(ratingid);
        }
    }
}
