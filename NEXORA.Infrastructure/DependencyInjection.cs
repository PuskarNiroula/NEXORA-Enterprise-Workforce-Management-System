using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NEXORA.Application.Interfaces;
using NEXORA.Application.Interfaces.Authorization;
using NEXORA.Application.Interfaces.RepositoryInterfaces;
using NEXORA.Application.Interfaces.ServiceInterfaces;
using NEXORA.Infrastructure.Authorization;
using NEXORA.Infrastructure.Data;
using NEXORA.Infrastructure.Repository;
using NEXORA.Infrastructure.Repository.UnitOfWork;
using NEXORA.Infrastructure.Security;
using NEXORA.Infrastructure.Services;

namespace NEXORA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            ));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJwtTokenGenerator, JwtHelper>();
        services.AddScoped<IDepartmentRepository,DepartmentRepository>();
        services.AddScoped<ITeamRepository,TeamRepository>();
        services.AddScoped<IPositionRepository,PositionRepository>();
        services.AddScoped<IRoleRepository,RoleRepository>();
        services.AddScoped<IPermissionRepository,PermissionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<ITeamMemberRepository, TeamMemberRepository>();

        return services;
    }
}