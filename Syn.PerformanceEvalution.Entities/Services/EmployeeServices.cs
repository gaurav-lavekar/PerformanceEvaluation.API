using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Syn.Logger;
using Syn.PerformanceEvaluation.Common;
using Syn.PerformanceEvaluation.Entities;
using sdkCommon = Syn.SDK.Common;
using System.Net;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using Syn.SDK.Common.Caching;


namespace Syn.PerformanceEvaluation.Services
{ 
   
    public class EmployeeService : IEmployeeService
    {
        private readonly SynperfappraisalContext _dbContext;
        private readonly Logger.ILogger<EmployeeService> _logger;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheHelper _cacheHelper;
        private readonly AutoMapper.IMapper _mapper;
        string cacheKey = "allEmployees";


        public EmployeeService(ILogger<EmployeeService> logger,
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

        public async Task<IActionResult> CreateEmployee(SupervisorDTO employeeDTO)
        {
            var existingEmployee = await _dbContext.Employees
                                   .FirstOrDefaultAsync(e => e.Employeeid == employeeDTO.Employeeid && 
                                                             e.Deleted == false);

            if (existingEmployee == null)
            {
                var employee = employeeDTO.Adapt<Employee>();

                employee.Employeeid = Guid.NewGuid();

                 await _dbContext.Employees.AddAsync(employee);

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Created Employee successfully with employee ID:{employee.Employeeid}");
                    return PEServiceHelper.ToCreatedResult(employee, _contextAccessor.HttpContext!.Request.Path, employee.Employeeid);
                }
                _logger.LogWarning($"Failed to create Employee with ID :{employee.Employeeid}");
                return PEServiceHelper.ToResult(null, $"Failed to create Employee with ID :{employee.Employeeid}");
            }
            _logger.LogWarning($"Employee {employeeDTO.Firstname+" "+employeeDTO.Lastname} already exists");
            return PEServiceHelper.ToResult(HttpStatusCode.Conflict, $"Employee {employeeDTO.Firstname+" "+employeeDTO.Lastname} already exists");
        }

        public async Task<List<EmployeeDTO>> GetEmployee(Guid employeeid)
        {
            List<EmployeeDTO>? employee = await _dbContext.Employees
                                                         .Where(c => c.Employeeid == employeeid)
                                                         .ProjectToType<EmployeeDTO>()
                                                         .ToListAsync();

            Guid? supervisorid = employee.Select(e => e.Supervisorid).FirstOrDefault();

            var supervisor = await _dbContext.Employees.Where(e => e.Employeeid == supervisorid)
                                                       .ProjectToType<SupervisorDTO>()
                                                       .ToListAsync();

            var reportees = await _dbContext.Employees.Where(e => e.Supervisorid == employeeid)
                                                      .ProjectToType<SupervisorDTO>()
                                                      .ToListAsync();

            for (int i = 0; i < employee.Count; i++)
            {
                employee[i].supervisor = supervisor;
                employee[i].reportees = reportees;
            }

            return employee;
        }

        public async Task<List<EmployeeDTO>> GetEmployee(sdkCommon.QuerySpec querySpec)
        {
            //var cachedResult = await _cacheHelper.GetFromCacheAsync<List<EmployeeDTO>>(cacheKey);

            //if (cachedResult != null)
            //{
            //    return cachedResult;
            //}
            //else
            //{
                List<EmployeeDTO> employees = await _dbContext.Employees
                                                                  .Where(e => e.Deleted == false)
                                                                  .OrderBy(e => e.Firstname)
                                                                  .ProjectToType<EmployeeDTO>()
                                                                  .ToListAsync();

                for (int i = 0; i < employees.Count; i++)
                {
                    var employee = employees[i];
                    employees[i].supervisor = employees.Where(e => e.Employeeid == employee.Supervisorid)
                                                       .Adapt<List<SupervisorDTO>>()
                                                       .ToList();

                    employees[i].reportees = employees.Where(e => e.Supervisorid == employee.Employeeid)
                                                      .Adapt<List<SupervisorDTO>>()
                                                      .ToList();
                }

                //if (employees.Count() > 0)
                //{
                //    await _cacheHelper.SetCacheAsync(cacheKey, employees);
                //}

                return employees;
            //}
        }

        public async Task<IActionResult> UpdateEmployee(SupervisorDTO employeeDTO)
        {
            var employee = employeeDTO.Adapt<Employee>();

            var existingEmployee = await _dbContext.Employees
                                   .FirstOrDefaultAsync(e => e.Employeeid == employeeDTO.Employeeid &&
                                                             e.Deleted == false);

            if (existingEmployee == null)
            {
                _logger.LogWarning($"Employee not found with ID:{employeeDTO.Employeeid}");
                return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "Employee not found");
            }
             
            _dbContext.Entry(existingEmployee).CurrentValues.SetValues(employee);

            if (await _dbContext.SaveChangesAsync() > 0)
            {
                //await _cacheHelper.ClearCacheAsync(cacheKey);
                _logger.LogInformation($"Employee updated successfully with ID: {employee.Employeeid}");
                return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Employee updated successfully.");
            }
            _logger.LogWarning($"Failed to update Employee with Id-: {employee.Employeeid}");
            return PEServiceHelper.ToResult(HttpStatusCode.InternalServerError, "Failed to update Employee");
        }

        public async Task<IActionResult> DeleteEmployee(Guid employeeid)
        {
            var record = await _dbContext.Employees
                         .FirstOrDefaultAsync(c => c.Employeeid == employeeid && c.Deleted == false);

            if (record != null)
            {
                record.Active = false;
                record.Deleted = true;
                record.Inactivefromdate = DateTime.Now;

                if (await _dbContext.SaveChangesAsync() > 0)
                {
                    //await _cacheHelper.ClearCacheAsync(cacheKey);
                    _logger.LogInformation($"Employee deleted successfully with Id:{employeeid}");
                    return PEServiceHelper.ToResult(HttpStatusCode.NoContent, "Employee Deleted Successfully");
                }

                _logger.LogInformation($"Failed to delete employee with id-:{employeeid}");
                return PEServiceHelper.ToResult(null, $"Failed to delete employee with id-:{employeeid}");
            }
            _logger.LogWarning($"Record with Employee ID: {employeeid} not found");
            return PEServiceHelper.ToResult(HttpStatusCode.NotFound, "No Record Found");

        }
    }
}
