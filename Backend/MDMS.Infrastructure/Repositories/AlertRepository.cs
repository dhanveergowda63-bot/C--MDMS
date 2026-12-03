
using MDMS.Application.DTOs.Alerts;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class AlertRepository : IAlertRepository
{
    private readonly ApplicationDbContext _context;

    public AlertRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<Alert, AlertDto>>
        AlertProjection = alert => new AlertDto
        {
            Id = alert.Id,

            ZoneId = alert.ZoneId,
            ZoneName = alert.Zone.Name,

            MeterId = alert.MeterId,

            MeterNumber = alert.Meter != null
                ? alert.Meter.MeterNumber
                : null,

            Title = alert.Title,
            Message = alert.Message,

            Type = alert.Type.ToString(),

            Severity = alert.Severity.ToString(),

            Status = alert.Status.ToString(),

            CreatedAt = alert.CreatedAt
        };

    public async Task<IReadOnlyList<AlertDto>> GetAllAsync(
        Guid? zoneId = null,
        Guid? meterId = null,
        AlertSeverity? severity = null,
        AlertStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Alerts.AsNoTracking();

        if (zoneId.HasValue)
            query = query.Where(a =>
                a.ZoneId == zoneId.Value);

        if (meterId.HasValue)
            query = query.Where(a =>
                a.MeterId == meterId.Value);

        if (severity.HasValue)
            query = query.Where(a =>
                a.Severity == severity.Value);

        if (status.HasValue)
            query = query.Where(a =>
                a.Status == status.Value);

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenBy(a => a.Id)
            .Select(AlertProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<AlertDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Alerts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(AlertProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<string> UpdateStatusAsync(
        Guid id,
        AlertStatus status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Alerts
            .Where(a => a.Id == id);

        var alert = await query
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (alert is null)
            return "NotFound";

        if (alert.Status == status)
            return "Success";

        bool validTransition =
            (alert.Status == AlertStatus.Pending &&
             status == AlertStatus.Acknowledged)
            ||
            (alert.Status == AlertStatus.Acknowledged &&
             status == AlertStatus.Resolved);

        if (!validTransition)
            return "InvalidTransition";

        var updated = await query
            .Where(a => a.Status == alert.Status)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    a => a.Status, status),
                cancellationToken);

        return updated == 1
            ? "Success"
            : "Conflict";
    }
}
