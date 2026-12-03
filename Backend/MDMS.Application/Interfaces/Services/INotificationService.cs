using MDMS.Application.DTOs.Notifications;

namespace MDMS.Application.Interfaces.Services;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetAllAsync(
        Guid? userId = null,
        bool? isRead = null,
        CancellationToken cancellationToken = default);

    Task<NotificationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<NotificationSummaryDto> GetSummaryAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> MarkAsReadAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<int> MarkAllAsReadAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}