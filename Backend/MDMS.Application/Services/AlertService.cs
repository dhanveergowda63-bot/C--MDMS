
using MDMS.Application.DTOs.Alerts;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class AlertService : IAlertService
{
    private readonly IAlertRepository _repository;

    public AlertService(IAlertRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AlertDto>> GetAllAsync(
        Guid? zoneId = null,
        Guid? meterId = null,
        AlertSeverity? severity = null,
        AlertStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(
            zoneId,
            meterId,
            severity,
            status,
            cancellationToken);
    }

    public Task<AlertDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public async Task<AlertSummaryDto> GetSummaryAsync(
        Guid? zoneId = null,
        CancellationToken cancellationToken = default)
    {
        var alerts = await _repository.GetAllAsync(
            zoneId: zoneId,
            cancellationToken: cancellationToken);

        return new AlertSummaryDto
        {
            TotalAlerts = alerts.Count,

            CriticalAlerts = alerts.Count(a =>
                a.Severity ==
                nameof(AlertSeverity.Critical)),

            WarningAlerts = alerts.Count(a =>
                a.Severity ==
                nameof(AlertSeverity.Warning)),

            InformationAlerts = alerts.Count(a =>
                a.Severity ==
                nameof(AlertSeverity.Information)),

            PendingAlerts = alerts.Count(a =>
                a.Status ==
                nameof(AlertStatus.Pending)),

            AcknowledgedAlerts = alerts.Count(a =>
                a.Status ==
                nameof(AlertStatus.Acknowledged)),

            ResolvedAlerts = alerts.Count(a =>
                a.Status ==
                nameof(AlertStatus.Resolved)),

            ActiveAlerts = alerts.Count(a =>
                a.Status !=
                nameof(AlertStatus.Resolved)),

            ActiveCriticalAlerts = alerts.Count(a =>
                a.Severity ==
                nameof(AlertSeverity.Critical)
                &&
                a.Status !=
                nameof(AlertStatus.Resolved))
        };
    }

    public Task<string> AcknowledgeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.UpdateStatusAsync(
            id,
            AlertStatus.Acknowledged,
            cancellationToken);
    }

    public Task<string> ResolveAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.UpdateStatusAsync(
            id,
            AlertStatus.Resolved,
            cancellationToken);
    }
}
