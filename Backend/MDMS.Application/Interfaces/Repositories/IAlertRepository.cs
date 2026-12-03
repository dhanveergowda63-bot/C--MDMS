using MDMS.Application.DTOs.Alerts;
using MDMS.Domain.Enums;

namespace MDMS.Application.Interfaces.Repositories;

public interface IAlertRepository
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

    Task<string> UpdateStatusAsync(
        Guid id,
        AlertStatus status,
        CancellationToken cancellationToken = default);
}