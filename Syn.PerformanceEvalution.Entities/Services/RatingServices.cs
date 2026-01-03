namespace Syn.PerformanceEvaluation.Services
{
    using Microsoft.AspNetCore.Http;
    using Syn.Logger;
    using Microsoft.AspNetCore.Mvc;
    using Syn.PerformanceEvaluation.Entities;
    using Microsoft.EntityFrameworkCore;
    using Mapster;
    using System.Net;
    using Syn.PerformanceEvaluation.Common;
    using sdkCommon = SDK.Common;
    using System.Linq;
    using System.Linq.Dynamic.Core;
    using Syn.SDK.Common.Caching;

    public class RatingService : IRatingService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<RatingService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allRatings";


        public RatingService(ILogger<RatingService> logger,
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

        public async Task<IActionResult> CreateRating(RatingDTO ratingDTO)
        {
            var existingRating = await _dbContext.Ratings
                                 .FirstOrDefaultAsync(r => r.Ratingid == ratingDTO.Ratingid || 
                                                           r.Ratingscale == ratingDTO.Ratingscale && 
                                                           r.Deleted == false);
            
            if (existingRating == null)
            {
                var rating = ratingDTO.Adapt<Rating>();
                rating.Ratingid = Guid.NewGuid();
                await _dbContext.Ratings.AddAsync(rating);

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Created Rating successfully with rating id:{rating.Ratingid}");
                    return PEServiceHelper.ToCreatedResult(rating, _contextAccessor.HttpContext!.Request.Path, rating.Ratingid);
                }
                _logger.LogWarning($"Failed creating rating with id :{rating.Ratingid}");
                return PEServiceHelper.ToResult(null, $"Failed creating rating with id :{rating.Ratingid}");
            }
            _logger.LogWarning($"Rating with scale {ratingDTO.Ratingscale} already exists");
            return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Rating with scale {ratingDTO.Ratingscale} already exists");
        }

        public async Task<RatingDTO> GetRating(Guid ratingid)
        {
            return await _dbContext.Ratings
                                    .Include(rc => rc.Ratingcategory)
                                    .Where(r => r.Ratingid == ratingid)
                                    .ProjectToType<RatingDTO>()
                                    .FirstOrDefaultAsync();
        }

        public async Task<List<RatingDTO>> GetRatings(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<RatingDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<RatingDTO> ratings = await _dbContext.Ratings
                                                          .Where(r => r.Deleted == false)
                                                          .OrderBy(r => r.Ratingscale)
                                                          .ProjectToType<RatingDTO>()
                                                          .ToListAsync();

                //if (ratings.Count() > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, ratings);
                //}

                return ratings;
            //}

        }

        public async Task<IActionResult> UpdateRating(RatingDTO ratingDTO)
        {
            var rating = ratingDTO.Adapt<Rating>();

            var existingRatings = _dbContext.Ratings
                                        .Where(c => (c.Ratingid == rating.Ratingid ||
                                                    c.Ratingscale == rating.Ratingscale)
                                                    && c.Deleted == false)
                                        .ToList();

            var record = existingRatings.FirstOrDefault(c => c.Ratingid == rating.Ratingid);

            var result = existingRatings.FirstOrDefault(c => c.Ratingscale == rating.Ratingscale &&
                                                             c.Ratingid != rating.Ratingid);

            if (record != null)
            {
                if (result == null)
                {
                    _dbContext.Entry(record).CurrentValues.SetValues(rating);
                    if (await _dbContext.SaveChangesAsync() > 0)
                    {
                        //await _cacheHelper.ClearCacheAsync(cacheKey);
                        _logger.LogInformation($"Rating updated successfully with rating id:{rating.Ratingid}");
                        return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Rating Updated Successfully");
                    }
                    _logger.LogInformation($"Failed to update Rating with ID:{rating.Ratingid}");
                    return PEServiceHelper.ToResult(null, $"Failed to update Rating with ID:{rating.Ratingid}");
                }
                _logger.LogInformation($"Rating Scale {rating.Ratingscale} already exists");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Rating Scale {rating.Ratingscale} already exists");
            }
            _logger.LogWarning($"Rating record not found with id:{rating.Ratingid} or Rating Scale: {rating.Ratingscale}");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Rating Not Found");
        }

        public async Task<IActionResult> DeleteRating(Guid ratingid)
        {
            var record = await _dbContext.Ratings.FirstOrDefaultAsync(r => r.Ratingid == ratingid && r.Deleted == false);

            if (record != null)
            {
                record.Deleted =  true;

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Deleted Rating successfully with rating:{ratingid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.NoContent, $"Deleted Rating successfully with rating:{ratingid}");

                }
                _logger.LogInformation($"Rating deleted failed for Rating id-:{ratingid}");
                return PEServiceHelper.ToResult(null, $"Rating deleted failed for Rating id-:{ratingid}");

            }
            _logger.LogWarning($"Record with Rating ID:{ratingid} not found");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "No Record Found");
        }

    }
}
