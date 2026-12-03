
using MDMS.Application.DTOs.AuditLogs;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;

namespace MDMS.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;

    public AuditLogService(
        IAuditLogRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AuditLogDto>>
        GetAllAsync(
            Guid? userId = null,
            string? action = null,
            string? resource = null,
            string? status = null,
            DateTime? from = null,
            DateTime? to = null,
            int limit = 500,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(
            userId,
            action,
            resource,
            status,
            from,
            to,
            limit,
            cancellationToken);
    }

    public Task<AuditLogDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public async Task<AuditSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var summary = await _repository.GetSummaryAsync(
            cancellationToken);

        summary.OtherActions =
            summary.TotalLogs
            - summary.SuccessfulActions
            - summary.FailedActions;

        summary.SuccessRate =
            summary.TotalLogs == 0
            ? 0
            : Math.Round(
                (decimal)summary.SuccessfulActions
                / summary.TotalLogs * 100, 2);

        return summary;
    }

    public Task<IReadOnlyList<string>> GetActionsAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetActionsAsync(
            cancellationToken);
    }

    public Task<IReadOnlyList<string>> GetResourcesAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetResourcesAsync(
            cancellationToken);
    }

    public Task LogAsync(
        Guid userId,
        string action,
        string resource,
        string status,
        string description,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid user ID is required.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(action);

        ArgumentException.ThrowIfNullOrWhiteSpace(resource);

        ArgumentException.ThrowIfNullOrWhiteSpace(status);

        return _repository.AddAsync(
            userId,
            action.Trim(),
            resource.Trim(),
            status.Trim(),
            description?.Trim() ?? string.Empty,
            cancellationToken);
    }
}
