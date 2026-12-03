
using MDMS.Application.DTOs.Notifications;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class NotificationRepository
    : INotificationRepository
{
    private readonly ApplicationDbContext _context;

    public NotificationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly
        Expression<Func<Notification, NotificationDto>>
        NotificationProjection = notification =>
            new NotificationDto
            {
                Id = notification.Id,

                UserId = notification.UserId,

                UserName = notification.User.Name,

                Title = notification.Title,

                Message = notification.Message,

                Type = notification.Type.ToString(),

                IsRead = notification.IsRead,

                CreatedAt = notification.CreatedAt
            };

    public async Task<IReadOnlyList<NotificationDto>>
        GetAllAsync(
            Guid? userId = null,
            bool? isRead = null,
            CancellationToken cancellationToken = default)
    {
        var query = _context.Notifications
            .AsNoTracking();

        if (userId.HasValue)
        {
            query = query.Where(n =>
                n.UserId == userId.Value);
        }

        if (isRead.HasValue)
        {
            query = query.Where(n =>
                n.IsRead == isRead.Value);
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenBy(n => n.Id)
            .Select(NotificationProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<NotificationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.Id == id)
            .Select(NotificationProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> MarkAsReadAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var updated = await _context.Notifications
            .Where(n => n.Id == id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    n => n.IsRead, true),
                cancellationToken);

        return updated > 0;
    }

    public async Task<int> MarkAllAsReadAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Notifications
            .Where(n =>
                n.UserId == userId &&
                !n.IsRead)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    n => n.IsRead, true),
                cancellationToken);
    }
}
