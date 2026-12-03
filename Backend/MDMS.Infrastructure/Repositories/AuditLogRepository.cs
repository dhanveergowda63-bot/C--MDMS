
using MDMS.Application.DTOs.AuditLogs;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _context;

    public AuditLogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly
        Expression<Func<AuditLog, AuditLogDto>>
        AuditProjection = log => new AuditLogDto
        {
            Id = log.Id,

            UserId = log.UserId,

            UserName = log.User != null
                ? log.User.Name
                : "System",

            Action = log.Action,

            Resource = log.Resource,

            Status = log.Status,

            Description = log.Description,

            CreatedAt = log.CreatedAt
        };

    public async Task<IReadOnlyList<AuditLogDto>>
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
        var query = _context.AuditLogs
            .AsNoTracking();

        if (userId.HasValue)
        {
            query = query.Where(log =>
                log.UserId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            var value = action.Trim().ToLowerInvariant();

            query = query.Where(log =>
                log.Action.ToLower() == value);
        }

        if (!string.IsNullOrWhiteSpace(resource))
        {
            var value = resource.Trim().ToLowerInvariant();

            query = query.Where(log =>
                log.Resource.ToLower() == value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var value = status.Trim().ToLowerInvariant();

            query = query.Where(log =>
                log.Status.ToLower() == value);
        }

        if (from.HasValue)
        {
            var startDate = DateTime.SpecifyKind(
                from.Value.Date,
                DateTimeKind.Utc);

            query = query.Where(log =>
                log.CreatedAt >= startDate);
        }

        if (to.HasValue)
        {
            var endDate = DateTime.SpecifyKind(
                to.Value.Date.AddDays(1),
                DateTimeKind.Utc);

            query = query.Where(log =>
                log.CreatedAt < endDate);
        }

        return await query
            .OrderByDescending(log => log.CreatedAt)
            .ThenBy(log => log.Id)
            .Take(Math.Clamp(limit, 1, 5000))
            .Select(AuditProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<AuditLogDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(log => log.Id == id)
            .Select(AuditProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AuditSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        var tomorrow = today.AddDays(1);

        var sevenDaysAgo = today.AddDays(-6);

        var summary = await _context.AuditLogs
            .AsNoTracking()
            .GroupBy(log => 1)
            .Select(g => new AuditSummaryDto
            {
                TotalLogs = g.Count(),

                SuccessfulActions = g.Count(log =>
                    log.Status.ToLower() == "success"),

                FailedActions = g.Count(log =>
                    log.Status.ToLower() == "failed"
                    ||
                    log.Status.ToLower() == "failure"),

                TodayLogs = g.Count(log =>
                    log.CreatedAt >= today
                    &&
                    log.CreatedAt < tomorrow),

                LastSevenDaysLogs = g.Count(log =>
                    log.CreatedAt >= sevenDaysAgo
                    &&
                    log.CreatedAt < tomorrow),

                UniqueUsers = g
                    .Where(log =>
                        (Guid?)log.UserId != null)
                    .Select(log => log.UserId)
                    .Distinct()
                    .Count()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return summary ?? new AuditSummaryDto();
    }

    public async Task<IReadOnlyList<string>>
        GetActionsAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Select(log => log.Action)
            .Distinct()
            .OrderBy(action => action)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>>
        GetResourcesAsync(
            CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Select(log => log.Resource)
            .Distinct()
            .OrderBy(resource => resource)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Guid userId,
        string action,
        string resource,
        string status,
        string description,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),

            UserId = userId,

            Action = action,

            Resource = resource,

            Status = status,

            Description = description,

            CreatedAt = DateTime.UtcNow
        };

        await _context.AuditLogs.AddAsync(
            log, cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}
