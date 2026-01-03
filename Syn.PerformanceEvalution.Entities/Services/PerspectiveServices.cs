using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syn.Logger;
using Syn.PerformanceEvaluation.Common;
using Syn.PerformanceEvaluation.Entities;
using sdkCommon = Syn.SDK.Common;
using System.Net;
using System.Linq.Dynamic.Core;
using Syn.SDK.Common.Caching;


namespace Syn.PerformanceEvaluation.Services
{
    public class PerspectiveService : IPerspectiveService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<PerspectiveService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allPerspectives";


        public PerspectiveService(ILogger<PerspectiveService> logger,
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

        public async Task<IActionResult> CreatePerspective(PerspectiveDTO perspectiveDTO)
        {
            var existingPerspective = await _dbContext.Goalperspectives
                                      .FirstOrDefaultAsync(gp => gp.Goalperspectivename!.ToLower() == perspectiveDTO.Goalperspectivename!.ToLower() 
                                      && gp.Deleted == false);

            if (existingPerspective != null)
            {
                _logger.LogWarning($"Perspective {perspectiveDTO.Goalperspectivename} already exists");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Goal Perspective {perspectiveDTO.Goalperspectivename} already exists");
            }
            else 
            {
                var perspective = perspectiveDTO.Adapt<Goalperspective>();
                perspective.Goalperspectiveid = Guid.NewGuid();
                await _dbContext.Goalperspectives.AddAsync(perspective);

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Created Perspective successfully with Perspective id:{perspective.Goalperspectiveid}");
                    return PEServiceHelper.ToCreatedResult(perspective, _contextAccessor.HttpContext!.Request.Path, perspective.Goalperspectiveid);
                }
                _logger.LogWarning($"Failed to create Perspective with id :{perspective.Goalperspectiveid}");
                return PEServiceHelper.ToResult(null, $"Failed to create Perspective with id :{perspective.Goalperspectiveid}");
            }
               
        }

        public async Task<PerspectiveDTO> GetPerspective(Guid perspectiveid)
        {
            return await _dbContext.Goalperspectives
                                    .Where(c => c.Goalperspectiveid == perspectiveid)
                                    .ProjectToType<PerspectiveDTO>()
                                    .FirstOrDefaultAsync();
        }

        public async Task<List<PerspectiveDTO>> GetPerspective(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<PerspectiveDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<PerspectiveDTO> perspectives = await _dbContext.Goalperspectives
                                                          .Where(p => p.Deleted == false)
                                                          .OrderBy(p => p.Goalperspectivename)
                                                          .ProjectToType<PerspectiveDTO>()
                                                          .ToListAsync();
                //if (perspectives.Count() > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, perspectives);
                //}

                return perspectives;
            //}
        }

        public async Task<IActionResult> UpdatePerspective(PerspectiveDTO perspectiveDTO)
        {
            var perspective = perspectiveDTO.Adapt<Goalperspective>();

            var existingPerspectives = _dbContext.Goalperspectives
                .Where(c => (c.Goalperspectiveid == perspective.Goalperspectiveid || c.Goalperspectivename!.ToLower() == perspective.Goalperspectivename!.ToLower())
                            && c.Deleted == false)
                .ToList();

            var record = existingPerspectives.FirstOrDefault(c => c.Goalperspectiveid == perspective.Goalperspectiveid);

            var result = existingPerspectives.FirstOrDefault(c => c.Goalperspectivename!.ToLower() == perspective.Goalperspectivename!.ToLower() && c.Goalperspectiveid != perspective.Goalperspectiveid);

            if (record != null)
            {
                if (result == null)
                {
                    _dbContext.Entry(record).CurrentValues.SetValues(perspective);
                    if (await _dbContext.SaveChangesAsync() > 0)
                    {
                        //await _cacheHelper.ClearCacheAsync(cacheKey);
                        _logger.LogInformation($"Category updated successfully with perspective id:{perspective.Goalperspectiveid}");
                        return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Category Updated Successfully");
                    }
                    _logger.LogInformation($"Failed to update Category with ID:{perspective.Goalperspectiveid}");
                    return PEServiceHelper.ToResult(null, $"Failed to update Category with ID:{perspective.Goalperspectiveid}");
                }
                _logger.LogInformation($"Category {perspective.Goalperspectivename} already exists");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Category {perspective.Goalperspectivename} already exists");
            }
            _logger.LogWarning($"Category record not found with id:{perspective.Goalperspectiveid} or Category name: {perspective.Goalperspectivename}");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Record Not Found");
        }

        public async Task<IActionResult> DeletePerspective(Guid perspectiveid)
        {
            var record = await _dbContext.Goalperspectives
                                         .FirstOrDefaultAsync(c => c.Goalperspectiveid == perspectiveid && c.Deleted == false);

            if (record != null)
            {
                record.Deleted = true;

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Perspective deleted successfully with Id:{perspectiveid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Perspective Deleted Successfully");
                }

                _logger.LogInformation($"Failed to delete perspective with id-:{perspectiveid}");
                return PEServiceHelper.ToResult(null, $"Failed to delete perspective with id-:{perspectiveid}");
            }
            _logger.LogWarning($"Record with Perspective ID: {perspectiveid} not found");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "No Record Found");

        }
    }
}
