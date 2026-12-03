using MDMS.Application.Interfaces.Services;
using MDMS.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MDMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IMeterService, MeterService>();

        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IZoneService, ZoneService>();

        services.AddScoped<IBillService, BillService>();

        services.AddScoped<IReadingService, ReadingService>();

        services.AddScoped<IAlertService, AlertService>();

        services.AddScoped<
            INotificationService, NotificationService>();

        services.AddScoped<
            IAuditLogService, AuditLogService>();

        services.AddScoped<
            IDashboardService, DashboardService>();

        services.AddScoped<
            IReportService, ReportService>();
        
        services.AddScoped<
    IMeterCommandService,
    MeterCommandService>();

        return services;
    }
}