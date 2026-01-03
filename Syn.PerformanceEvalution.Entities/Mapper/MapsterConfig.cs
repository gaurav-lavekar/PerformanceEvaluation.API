using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Syn.PerformanceEvaluation.Entities;


namespace Syn.PerformanceEvaluation.Services
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<Ratingcategory, CategoryDTO>.NewConfig();

            TypeAdapterConfig<Rating, RatingDTO>.NewConfig()
                 .Map(dest => dest.Ratingcategory, src => src.Ratingcategory!.Ratingcategoryname);

            TypeAdapterConfig<Goalperspective, PerspectiveDTO>.NewConfig();

            TypeAdapterConfig<Financialyear, FinancialyearDTO>.NewConfig();

            TypeAdapterConfig<Employee, EmployeeDTO>.NewConfig();

            TypeAdapterConfig<Employee, SupervisorDTO>.NewConfig();

            TypeAdapterConfig<Goalsetting, GoalsDTO>.NewConfig();

            TypeAdapterConfig<Goaldetail, GoalsDTO>.NewConfig()
                .Map(dest => dest.Deleted, src => src.Goalsetting!.Deleted)
                .Map(dest => dest.Goalperspectivename, src => src.Goalperspective!.Goalperspectivename)
                .Map(dest => dest.Financialyearid, src => src.Goalsetting!.Financialyear!.Financialyearid)
                .Map(dest => dest.financialyear, src => src.Goalsetting!.Financialyear!.financialyear)
                .Map(dest => dest.Employeeid , src => src.Goalsetting!.Employeeid);

            TypeAdapterConfig<Assessment, AssessmentDTO>.NewConfig();

            TypeAdapterConfig<Assessmentdetail, AssessmentDetailsDTO>.NewConfig();

            TypeAdapterConfig<Assessmentqualitative, QualitativeDTO>.NewConfig();

        }
    }
}
