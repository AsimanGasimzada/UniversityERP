using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UniversityERP.Application.Contexts;
using UniversityERP.Application.Interceptors;
using UniversityERP.Application.Repositories.Abstractions;
using UniversityERP.Application.Repositories.Implementations;

namespace UniversityERP.Application.ServiceRegistrations;

public static class ApplicationServiceRegistration
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IFacultyRepository, FacultyRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        services.AddScoped<BaseAuditableInterceptor>();
    }
}
