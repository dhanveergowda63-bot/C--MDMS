using MDMS.Application.Interfaces.Repositories;
using MDMS.Infrastructure.Persistence;
using MDMS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MDMS.Application.Interfaces.Security;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;

namespace MDMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString(
                "DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        services.AddDbContext<ApplicationDbContext>(
            options => options.UseNpgsql(connectionString));

        services.AddScoped<IMeterRepository, MeterRepository>();

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IZoneRepository, ZoneRepository>();

        services.AddScoped<IBillRepository, BillRepository>();

        services.AddScoped<IReadingRepository, ReadingRepository>();

        services.AddScoped<IAlertRepository, AlertRepository>();

        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        services.Configure<PasswordHasherOptions>(options =>
{
    options.CompatibilityMode =
        PasswordHasherCompatibilityMode.IdentityV3;

    options.IterationCount = 210000;
});

        services.AddScoped<
            IPasswordHasher<User>,
            PasswordHasher<User>>();

        services.AddScoped<
            IPasswordService,
            PasswordService>();

        services.AddScoped<
    IMeterCommandRepository,
    MeterCommandRepository>();

        return services;
    }
}