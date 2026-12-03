
using MDMS.Application.DTOs.Reports;

namespace MDMS.Application.Interfaces.Services;

public interface IReportService
{
    Task<ConsumptionReportDto> GetConsumptionReportAsync(
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<RevenueReportDto> GetRevenueReportAsync(
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ZoneReportDto>> GetZoneReportAsync(
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MeterReportDto>> GetMeterReportAsync(
        Guid? zoneId = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerReportDto>>
        GetCustomerReportAsync(
            Guid? zoneId = null,
            DateTime? from = null,
            DateTime? to = null,
            CancellationToken cancellationToken = default);
}
