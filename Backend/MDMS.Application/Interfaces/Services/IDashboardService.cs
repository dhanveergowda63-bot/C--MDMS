using MDMS.Application.DTOs.Dashboard;

namespace MDMS.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<EnterpriseDashboardDto>
        GetEnterpriseDashboardAsync(
            CancellationToken cancellationToken = default);

    Task<ZoneDashboardDto?>
        GetZoneDashboardAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default);

    Task<CustomerDashboardDto?>
        GetCustomerDashboardAsync(
            Guid customerId,
            CancellationToken cancellationToken = default);
}