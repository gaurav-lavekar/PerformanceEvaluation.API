

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Syn.PerformanceEvaluation.API.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using sdkCommon = SDK.Common;
    using Syn.PerformanceEvaluation.Services;
    using Syn.Logger;
    using System.Net;
    using Microsoft.AspNetCore.JsonPatch.Exceptions;
    using Syn.PerformanceEvaluation.Entities;

    [Route("api/category")]
    [ApiController]
    public class CategoryController : APIControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly Logger.ILogger<CategoryController> _logger;

        public CategoryController(ILogger<CategoryController> logger, ICategoryService categoryService)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        // GET: api/<CategoryController>
        [HttpGet]
        [ProducesResponseType(typeof(CategoryDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Get([sdkCommon.QuerySpecBinder(typeof(CategoryDTO), Key = nameof(Ratingcategory))] sdkCommon.QuerySpec querySpec)
        {
            var data = await _categoryService.GetCategory(querySpec);

            var response = new APIResponse<CategoryDTO>
            {
                records = data
            };

            return Ok(response);
      
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategoryDTO), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Get(string id)
        {
            Guid categoryid;
            if (!Guid.TryParse(id, out categoryid) || categoryid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Category Id");
                return BadRequest("Invalid Category Id");
            }
            var record = await _categoryService.GetCategory(categoryid);
            if (record == null)
            {
                return NotFound("No record found");
            }
            return Ok(record);
        }

        // POST api/<CategoryController>
        [HttpPost]
        [ProducesResponseType(typeof(Ratingcategory), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Post(CategoryDTO category)
        {
            _logger.LogInformation($"Executing the Post Function to insert Category information for {category.Ratingcategoryid}");

            if (category.Deleted == true) return Conflict("Category can't be created with Deleted flag set to true");

            return await _categoryService.CreateCategory(category);
        }

        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.InternalServerError)]
        [ProducesErrorResponseType(typeof(JsonPatchException))]
        public async Task<IActionResult> Put(CategoryDTO category)
        {
            Guid categoryid;
            _logger.LogDebug($"Put Category Details by Category Id: Entered  ");
            if (!Guid.TryParse(Convert.ToString(category.Ratingcategoryid), out categoryid) || categoryid == Guid.Empty)
            {
                _logger.LogWarning("Invalid Category Id");
                return BadRequest("Invalid Category Id");
            }

            return await _categoryService.UpdateCategory(category);
        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.Conflict)]
        [ProducesResponseType(typeof(ContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            Guid categoryid;
            if (!Guid.TryParse(Convert.ToString(id), out categoryid) || categoryid == Guid.Empty)
            {
                _logger.LogWarning($"Invalid Category Id:{id}");
                return BadRequest("Invalid Category Id");
            }

            return await _categoryService.DeleteCategory(categoryid);
        }
    }
}
