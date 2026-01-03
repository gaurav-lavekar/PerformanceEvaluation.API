namespace Syn.PerformanceEvaluation.API.Extensions
{
    using EntityFramework.Exceptions.PostgreSQL;
    using Microsoft.EntityFrameworkCore;
    using Syn.PerformanceEvaluation.Services;
    using Syn.SDK.APIWrapper;
    using Syn.SDK.Common;
    using Syn.SDK.Common.Caching;
    using Syn.SDK.Common.Extensions;
    using Syn.SDK.DB;

    public static class ConfigureDependencies
    {
        public static IServiceCollection AddRequiredDepedencies(this IServiceCollection services)
        {
            services.ConfigureAndValidate();
            services.AddDatabaseSupport();
            services.AddCommonComponents();
            services.RegisterMapsterConfiguration();
            services.AddSwaggerSupport();
            
            services.AddScoped<IRatingService, RatingService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IPerspectiveService, PerspectiveService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IFinancialYearService, FYService>();
            services.AddScoped<IGoalService, GoalService>();
            services.AddScoped<IAssessmentService, AssessmentService>();
            
            services.AddScopedServices();
            services.AddAPIWrapper();
            services.AddCacheSupport();
            services.AddConnectionReaderService();
            services.AddAutoMapper(typeof(MapsterConfig));
            services.AddHttpClient();
            //services.AddHostedService<KeepAliveService>();
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddDbContext<SynperfappraisalContext>(options =>
            {
                var connectionString = services.BuildServiceProvider().GetService<IConnectionService>()?.ReadConnectionString().Result;
                options.UseNpgsql(connectionString).UseExceptionProcessor();
            }, ServiceLifetime.Transient);
            return services;
        }

        private static void AddScopedServices(this IServiceCollection services)
        {
            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                                             .FirstOrDefault(a => a.GetName().Name == "Syn.PerformanceEvaluation.Services");

            var serviceTypes = assembly?.GetTypes()
                                      .Where(type => type.IsClass && !type.IsAbstract &&
                                                     type.GetInterfaces().Any(interfaceType =>
                                                         interfaceType.Name.EndsWith("Service")) &&
                                                  !typeof(DbContext).IsAssignableFrom(type) &&
                                                  !typeof(BackgroundService).IsAssignableFrom(type))
                                      .ToList();

            foreach (var serviceType in serviceTypes!)
            {
                var interfaceType = serviceType.GetInterfaces()
                                               .FirstOrDefault(i => i.Name.EndsWith(serviceType.Name));

                if (interfaceType != null)
                {
                    services.AddScoped(interfaceType, serviceType);
                }
            }
        }
    }
}
