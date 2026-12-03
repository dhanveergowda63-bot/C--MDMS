
using MDMS.Application.DTOs.Notifications;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;

namespace MDMS.Application.Services;

public class NotificationService
    : INotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(
        INotificationRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<NotificationDto>>
        GetAllAsync(
            Guid? userId = null,
            bool? isRead = null,
            CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(
            userId,
            isRead,
            cancellationToken);
    }

    public Task<NotificationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public async Task<NotificationSummaryDto>
        GetSummaryAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
    {
        var notifications = await _repository.GetAllAsync(
            userId: userId,
            cancellationToken: cancellationToken);

        return new NotificationSummaryDto
        {
            TotalNotifications = notifications.Count,

            ReadNotifications = notifications.Count(
                n => n.IsRead),

            UnreadNotifications = notifications.Count(
                n => !n.IsRead)
        };
    }

    public Task<bool> MarkAsReadAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.MarkAsReadAsync(
            id, cancellationToken);
    }

    public Task<int> MarkAllAsReadAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _repository.MarkAllAsReadAsync(
            userId, cancellationToken);
    }
}
