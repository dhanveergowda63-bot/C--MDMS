using MDMS.Application.DTOs.AuditLogs;

namespace MDMS.Application.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task<IReadOnlyList<AuditLogDto>> GetAllAsync(
        Guid? userId = null,
        string? action = null,
        string? resource = null,
        string? status = null,
        DateTime? from = null,
        DateTime? to = null,
        int limit = 500,
        CancellationToken cancellationToken = default);

    Task<AuditLogDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<AuditSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetActionsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetResourcesAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Guid userId,
        string action,
        string resource,
        string status,
        string description,
        CancellationToken cancellationToken = default);
}