using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Syn.PerformanceEvaluation.Entities;
using System.Net;

namespace Syn.PerformanceEvaluation.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<AssessmentService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allAssessments";

        public AssessmentService(ILogger<AssessmentService> logger,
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

        public async Task<IActionResult> CreateAssessment(AssessmentDTO assessment)
        {
            var existingAppraisal = await _dbContext.Assessments
                                    .FirstOrDefaultAsync(g => g.Assessmentid == assessment.Assessmentid);

            if (existingAppraisal != null)
            {
                _logger.LogWarning($"Appraisal with ID {existingAppraisal.Assessmentid} already exists.");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, "Appraisal already exists.");
            }
            else
            {
                var appraisal = assessment.Adapt<Assessment>();
                appraisal.Assessmentid = Guid.NewGuid();

                foreach (var detail in appraisal.Assessmentdetails!)
                {
                    detail.Assessmentdetailsid = Guid.NewGuid();
                    detail.Assessmentid = appraisal.Assessmentid;
                }
                    
                await _dbContext.Assessments.AddAsync(appraisal);
                _logger.LogInformation($"Appraisal created with id:{assessment.Assessmentid}");

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Appraisal created successfully with ID: {appraisal.Assessmentid}");
                    return PEServiceHelper.ToCreatedResult(appraisal, _contextAccessor.HttpContext!.Request.Path, appraisal.Assessmentid);
                }

                _logger.LogWarning("Failed to create Appraisal.");
                return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to create Appraisal.");
            }
        }

        public async Task<List<AssessmentDTO>> GetAssessment(Guid employeeid)
        {
            List<AssessmentDTO> assessments = await _dbContext.Assessments
                                               .Include(a => a.Assessmentdetails)
                                               .Include(a => a.Assessmentqualitatives)
                                               .Where(e => e.Employeeid == employeeid && e.Deleted == false)
                                               .ProjectToType<AssessmentDTO>()
                                               .ToListAsync();

            return assessments;
        }

        public async Task<List<AssessmentDTO>> GetAssessment(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<AssessmentDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<AssessmentDTO> assessments = await _dbContext.Assessments
                                                             .Include(a => a.Assessmentdetails)
                                                             .Include(a => a.Assessmentqualitatives)
                                                             .Where(a => a.Deleted == false)
                                                             .ProjectToType<AssessmentDTO>()
                                                             .ToListAsync();

                //await _cacheHelper.SetCacheAsync(cacheKey, assessments);

                return assessments;
            //}
        }

        public async Task<IActionResult> UpdateAssessment(AssessmentDTO assessment)
        {
            var existingAppraisal = await _dbContext.Assessments
                                                    .Include(a => a.Assessmentdetails)
                                                    .Include(a => a.Assessmentqualitatives)
                                                    .FirstOrDefaultAsync(g => g.Assessmentid == assessment.Assessmentid);

            if (existingAppraisal == null)
            {
                _logger.LogWarning($"Appraisal with ID {assessment.Assessmentid} not found.");
                return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Appraisal not found.");
            }
            else 
            {
                var appraisal = assessment.Adapt<Assessment>();

                if (existingAppraisal!.Assessmentqualitatives.Count == 0)
                {
                    foreach (var qualitative in appraisal.Assessmentqualitatives)
                    {
                        qualitative.Assessmentqualitativeid = Guid.NewGuid();
                        qualitative.Assessmentid = appraisal.Assessmentid;
                        qualitative.Qualitativeitemid = Guid.NewGuid();

                        await _dbContext.Assessmentqualitatives.AddAsync(qualitative);
                    } 
                }
                _dbContext.Entry(existingAppraisal).CurrentValues.SetValues(appraisal);
            }

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                //await _cacheHelper.ClearCacheAsync(cacheKey);
                _logger.LogInformation($"Appraisal updated successfully with ID: {assessment.Assessmentid}");
                return PEServiceHelper.ToResult(HttpStatusCode.OK, "Appraisal updated successfully.");
            }

            _logger.LogWarning($"Failed to update appraisal with ID: {assessment.Assessmentid}");
            return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to update appraisal.");
        }

        public async Task<IActionResult> DeleteAssessment(Guid assessmentid)
        {
            var existingAppraisal = await _dbContext.Assessments
                                                    .Include(a => a.Assessmentdetails)
                                                    .Include(a => a.Assessmentqualitatives)
                                                    .FirstOrDefaultAsync(a => a.Assessmentid == assessmentid);

            if (existingAppraisal == null)
            {
                _logger.LogWarning($"Appraisal with ID {assessmentid} not found.");
                return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Appraisal not found.");
            }
            else
            {
                existingAppraisal.Deleted = true;
                foreach (var detail in existingAppraisal.Assessmentdetails)
                {
                    detail.Deleted = true;
                }
                foreach (var qualitative in existingAppraisal.Assessmentqualitatives)
                { 
                    qualitative.Deleted = true;
                }

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Appraisal deleted successfully with ID: {assessmentid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.OK, "Appraisal deleted successfully.");
                }

                _logger.LogWarning($"Failed to delete appraisal with ID: {assessmentid}");
                return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to delete appraisal.");

            }
        }
    }
}
