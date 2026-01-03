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
    public class FYService : IFinancialYearService

    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<FYService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allYears";


        public FYService(ILogger<FYService> logger,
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

        public async Task<IActionResult> AddFinancialYear(FinancialyearDTO financialyearDTO)
        {
            var existingFYear = await _dbContext.Financialyears
                                 .FirstOrDefaultAsync(c => c.Financialyearid == financialyearDTO.Financialyearid || 
                                                      c.financialyear!.ToUpper() == financialyearDTO.financialyear!.ToUpper() && 
                                                      c.Deleted == false);
            if (existingFYear == null)
            {
                var financialyear = financialyearDTO.Adapt<Financialyear>();
                financialyear.Financialyearid = Guid.NewGuid();
                await _dbContext.Financialyears.AddAsync(financialyear);

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Created Financial Year successfully with Financial Year ID:{financialyear.Financialyearid}");
                    return PEServiceHelper.ToCreatedResult(financialyear, _contextAccessor.HttpContext!.Request.Path, financialyear.Financialyearid);
                }
                _logger.LogWarning($"Failed creating Financial Year with id :{financialyear.Financialyearid}");
                return PEServiceHelper.ToResult(null, $"Failed creating Financial Year with id :{financialyear.Financialyearid}");
            }
            _logger.LogWarning($"Financial Year {financialyearDTO.financialyear} already exists");
            return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"{financialyearDTO.financialyear} already exists");
        }

        public async Task<FinancialyearDTO> GetFinancialYear(Guid financialyearid)
        {

            return await _dbContext.Financialyears
                                    .Where(c => c.Financialyearid == financialyearid)
                                    .ProjectToType<FinancialyearDTO>()
                                    .FirstOrDefaultAsync();

        }

        public async Task<List<FinancialyearDTO>> GetFinancialYear(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<FinancialyearDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<FinancialyearDTO> financialyears = await _dbContext.Financialyears
                                                                        .Where(fy => fy.Deleted == false)
                                                                        .ProjectToType<FinancialyearDTO>()
                                                                        .ToListAsync();

                financialyears = financialyears
                                 .OrderByDescending(fy => int.Parse(fy.financialyear!.Substring(3, 4)))
                                 .ToList();

                //if (financialyears.Count() > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, financialyears);
                //}

                return financialyears;
            //}
        }

        public async Task<IActionResult> UpdateFinancialYear(FinancialyearDTO financialyearDTO)
        {
            var financialyear = financialyearDTO.Adapt<Financialyear>();

            var existingPerspectives = _dbContext.Financialyears
                                        .Where(c => (c.Financialyearid == financialyear.Financialyearid ||
                                                     c.financialyear!.ToUpper() == financialyear.financialyear!.ToUpper())
                                                    && c.Deleted == false)
                                        .ToList();

            var record = existingPerspectives.FirstOrDefault(c => c.Financialyearid == financialyear.Financialyearid);

            var result = existingPerspectives.FirstOrDefault(c => c.financialyear!.ToUpper() == financialyear.financialyear!.ToUpper() 
                                                          && c.Financialyearid != financialyear.Financialyearid);

            if (record != null)
            {
                if (result == null)
                {
                    _dbContext.Entry(record).CurrentValues.SetValues(financialyear);
                    if (await _dbContext.SaveChangesAsync() > 0)
                    {
                        //await _cacheHelper.ClearCacheAsync(cacheKey);
                        _logger.LogInformation($"Financial Year updated successfully with financialyear id:{financialyear.Financialyearid}");
                        return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Financial Year Updated Successfully");
                    }
                    _logger.LogInformation($"Failed to update Financial Year with ID:{financialyear.Financialyearid}");
                    return PEServiceHelper.ToResult(null, $"Failed to update Financial Year with ID:{financialyear.Financialyearid}");
                }
                _logger.LogInformation($"Financial Year {financialyear.financialyear} already exists");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Financial Year {financialyear.financialyear} already exists");
            }
            _logger.LogWarning($"Financial Year record not found with id:{financialyear.Financialyearid} or Financial Year: {financialyear.financialyear}");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Record Not Found");
        }

        public async Task<IActionResult> DeleteFinancialYear(Guid financialyearid)
        {
            var record = await _dbContext.Financialyears
                         .FirstOrDefaultAsync(c => c.Financialyearid == financialyearid && c.Deleted == false);

            if (record != null)
            {
                record.Deleted = true;
                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Financial Year deleted successfully with Id:{financialyearid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Financial Year Deleted Successfully");
                }

                _logger.LogInformation($"Failed to delete Financial Year with id-:{financialyearid}");
                return PEServiceHelper.ToResult(null, $"Failed to delete Financial Year with id-:{financialyearid}");
            }
            _logger.LogWarning($"Financial Year with id {financialyearid} not found");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "No Record Found");
            
        }
    }
}
