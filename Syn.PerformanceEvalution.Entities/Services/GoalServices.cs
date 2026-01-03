using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syn.Logger;
using Syn.PerformanceEvaluation.Common;
using Syn.PerformanceEvaluation.Entities;
using System.Net;
using System.Linq.Dynamic.Core;
using Syn.SDK.Common;
using Syn.SDK.Common.Caching;

namespace Syn.PerformanceEvaluation.Services
{

    public class GoalService : IGoalService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<GoalService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allGoals";

        public GoalService(ILogger<GoalService> logger,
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
        public async Task<IActionResult> CreateGoals(GoalsDTO goaldetails)
        {
            var existingGoal = await _dbContext.Goalsettings
                                        .FirstOrDefaultAsync(g => g.Goalsettingid == goaldetails.Goalsettingid);

            if (existingGoal != null)
            {
                _logger.LogWarning($"Goal with ID {goaldetails.Goalsettingid} already exists.");
                return PEServiceHelper.ToResult(HttpStatusCode.Conflict, "Goal already exists.");
            }
            else
            {
                var setting = goaldetails.Adapt<Goalsetting>();
                setting.Goalsettingid = Guid.NewGuid();

                await _dbContext.AddAsync(setting);
                _logger.LogInformation($"Goal created with goal setting id:{goaldetails.Goalsettingid}");

                var goal = goaldetails.Adapt<Goaldetail>();
                goal.Goaldetailsid = Guid.NewGuid();
                goal.Goalsettingid = setting.Goalsettingid;

                await _dbContext.Goaldetails.AddAsync(goal);
                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Goal created successfully with ID: {goal.Goaldetailsid}");
                    return PEServiceHelper.ToCreatedResult(goal, _contextAccessor.HttpContext!.Request.Path, goal.Goaldetailsid);
                }

                _logger.LogWarning("Failed to create goal.");
                return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to create goal.");
            }
        }

        public async Task<List<GoalsDTO>> GetGoals(Guid employeeid)
        {

            List<GoalsDTO> goals = await _dbContext.Goaldetails
                                    .Include(g => g.Goalsetting)
                                    .Include(g => g.Goalperspective)
                                    .Where(g => g.Goalsetting!.Employee!.Employeeid == employeeid
                                              && g.Deleted == false)
                                    .ProjectToType<GoalsDTO>()
                                    .ToListAsync();

            return goals;


        }

        public async Task<List<GoalsDTO>> GetGoals(QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<GoalsDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult!;
            //}
            //else
            //{
                List<GoalsDTO> goals = await _dbContext.Goaldetails
                                                            .Include(g => g.Goalsetting)
                                                            .Include(g => g.Goalperspective)
                                                            .Where(g => g.Deleted == false)
                                                            .ProjectToType<GoalsDTO>()
                                                            .ToListAsync();

                //if (goals.Count > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, goals);
                //}

                return goals;
            //}
        }

        public async Task<IActionResult> UpdateGoals(GoalsDTO goalDTO)
        {
            var goal = goalDTO.Adapt<Goaldetail>();

            var setting = goalDTO.Adapt<Goalsetting>();

            var existingGoal = await _dbContext.Goaldetails
                                        .Include(g => g.Goalsetting)
                                        .FirstOrDefaultAsync(g => g.Goaldetailsid == goal.Goaldetailsid);

            var existingSetting = await _dbContext.Goalsettings
                                        .FirstOrDefaultAsync(s => s.Goalsettingid == setting.Goalsettingid);

            if (existingGoal == null || existingSetting == null)
            {
                _logger.LogWarning($"Goal with ID {goal.Goaldetailsid} not found.");
                return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Goal not found.");
            }

            _dbContext.Entry(existingSetting).CurrentValues.SetValues(setting);
            _dbContext.Entry(existingGoal).CurrentValues.SetValues(goal);
            
            if (await _dbContext.SaveChangesAsync() > 0)
            {
                //await _cacheHelper.ClearCacheAsync(cacheKey);
                _logger.LogInformation($"Goal updated successfully with ID: {goal.Goaldetailsid}");
                return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Goal updated successfully.");
            }

            _logger.LogWarning($"Failed to update goal with ID: {goal.Goaldetailsid}");
            return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to update goal.");
        }

        public async Task<IActionResult> DeleteGoals(Guid goaldetailsid)
        { 
            var existingGoal = await _dbContext.Goaldetails
                                        .Include(g => g.Goalsetting)
                                        .FirstOrDefaultAsync(g => g.Goaldetailsid == goaldetailsid);

            if (existingGoal == null)
            {
                _logger.LogWarning($"Goal with ID {goaldetailsid} not found.");
                return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Goal not found.");
            }

            existingGoal.Deleted = true;
            existingGoal.Goalsetting!.Deleted = true;

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                //await _cacheHelper.ClearCacheAsync(cacheKey);
                _logger.LogInformation($"Goal deleted successfully with ID: {goaldetailsid}");
                return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Goal deleted successfully.");
            }

            _logger.LogWarning($"Failed to delete goal with ID: {goaldetailsid}");
            return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to delete goal.");
        }
    }
 }
    


