using MDMS.Application.DTOs.Alerts;
using MDMS.Domain.Enums;

namespace MDMS.Application.Interfaces.Services;

public interface IAlertService
{
    Task<IReadOnlyList<AlertDto>> GetAllAsync(
        Guid? zoneId = null,
        Guid? meterId = null,
        AlertSeverity? severity = null,
        AlertStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<AlertDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AlertSummaryDto> GetSummaryAsync(
        Guid? zoneId = null,
        CancellationToken cancellationToken = default);

    Task<string> AcknowledgeAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<string> ResolveAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}