using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syn.Logger;
using Syn.PerformanceEvaluation.Common;
using Syn.PerformanceEvaluation.Entities;
using Syn.SDK.Common.Caching;
using System.Linq.Dynamic.Core;
using System.Net;
using sdkCommon = Syn.SDK.Common;

namespace Syn.PerformanceEvaluation.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<CategoryService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allCategories";

        public CategoryService(ILogger<CategoryService> logger,
                             SynperfappraisalContext dbContext,
                             IHttpContextAccessor contextAccessor,
                             ICacheHelper cacheHelper,
                             AutoMapper.IMapper mapper
                            )
        {
            _dbContext = dbContext;
            _logger = logger;
            _contextAccessor = contextAccessor;
            _cacheHelper = cacheHelper;
            _mapper = mapper;
        }

        public async Task<IActionResult> CreateCategory(CategoryDTO categoryDTO)
        {
            var existingCategory = await _dbContext.Ratingcategories
                                   .FirstOrDefaultAsync(c => c.Ratingcategoryname!.ToLower() == categoryDTO.Ratingcategoryname!.ToLower() 
                                                        && c.Deleted == false);

            if (existingCategory == null)
            {
                var category = categoryDTO.Adapt<Ratingcategory>();
                category.Ratingcategoryid = Guid.NewGuid();
                await _dbContext.Ratingcategories.AddAsync(category);

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Created Category successfully with Category id:{category.Ratingcategoryid}");
                    return PEServiceHelper.ToCreatedResult(category, _contextAccessor.HttpContext!.Request.Path, category.Ratingcategoryid);
                }
                _logger.LogWarning($"Failed to create Category with id :{category.Ratingcategoryid}");
                return PEServiceHelper.ToResult(null, $"Failed to create Category with id :{category.Ratingcategoryid}");
            }
            _logger.LogWarning($"Category {categoryDTO.Ratingcategoryname} already exists");
            return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Category {categoryDTO.Ratingcategoryname} already exists");
        }

        public async Task<CategoryDTO> GetCategory(Guid categoryid)
        {
            return await _dbContext.Ratingcategories
                                    .Where(c => c.Ratingcategoryid == categoryid)
                                    .ProjectToType<CategoryDTO>()
                                    .FirstOrDefaultAsync();
        }

        public async Task<List<CategoryDTO>> GetCategory(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<CategoryDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<CategoryDTO> categories = await _dbContext.Ratingcategories
                                                               .Where(c => c.Deleted == false)
                                                               .OrderBy(c => c.Ratingcategoryname)
                                                               .ProjectToType<CategoryDTO>()
                                                               .ToListAsync();
                //if (categories.Count() > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, categories);
                //}
                return categories;
            //}
        }

        public async Task<IActionResult> UpdateCategory(CategoryDTO categoryDTO)
        {
            var category = categoryDTO.Adapt<Ratingcategory>();

            var existingCategories = _dbContext.Ratingcategories
                .Where(c => c.Ratingcategoryid == category.Ratingcategoryid || 
                            c.Ratingcategoryname!.ToLower() == category.Ratingcategoryname!.ToLower() &&
                            c.Deleted == false)
                .ToList();

            var record = existingCategories.FirstOrDefault(c => c.Ratingcategoryid == category.Ratingcategoryid);

            var result = existingCategories.FirstOrDefault(c => c.Ratingcategoryname!.ToLower() == category.Ratingcategoryname!.ToLower() && 
                                                                c.Ratingcategoryid != category.Ratingcategoryid);

            if (record != null)
            {
                // Ensure no other record has the same name
                if (result == null)
                {
                    _dbContext.Entry(record).CurrentValues.SetValues(category);
                    if (await _dbContext.SaveChangesAsync() > 0)
                    {
                        //await _cacheHelper.ClearCacheAsync(cacheKey);
                        _logger.LogInformation($"Category updated successfully with category id:{category.Ratingcategoryid}");
                        return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Category Updated Successfully");
                    }
                    _logger.LogInformation($"Failed to update Category with ID:{category.Ratingcategoryid}");
                    return PEServiceHelper.ToResult(null, $"Failed to update Category with ID:{category.Ratingcategoryid}");
                }
                _logger.LogInformation($"Category {category.Ratingcategoryname} already exists");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Category {category.Ratingcategoryname} already exists");
            }

            _logger.LogWarning($"Category record not found with id:{category.Ratingcategoryid} or Category name: {category.Ratingcategoryname}");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Record Not Found");
        }

        public async Task<IActionResult> DeleteCategory(Guid categoryid)
        {
            var record = await _dbContext.Ratingcategories
                         .FirstOrDefaultAsync(c => c.Ratingcategoryid == categoryid && c.Deleted == false);

            if (record != null)
            {
                record.Deleted = true;

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Category deleted successfully with Id:{categoryid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Category Deleted Successfully");
                }

                _logger.LogInformation($"Failed to delete category with id-:{categoryid}");
                return PEServiceHelper.ToResult(null, $"Failed to delete category with id-:{categoryid}");
            }
            _logger.LogWarning($"Category with ID: {categoryid} not found");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "No Record Found");

        }
    }
}
