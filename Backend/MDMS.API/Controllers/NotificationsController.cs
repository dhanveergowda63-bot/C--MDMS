
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(
        INotificationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? userId,
        [FromQuery] bool? isRead,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            userId,
            isRead,
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var notification = await _service.GetByIdAsync(
            id, cancellationToken);

        if (notification is null)
            return NotFound("Notification not found.");

        return Ok(notification);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(
        Guid userId,
        [FromQuery] bool? isRead,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetAllAsync(
            userId,
            isRead,
            cancellationToken));
    }

    [HttpGet("user/{userId:guid}/summary")]
    public async Task<IActionResult> GetSummary(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetSummaryAsync(
            userId, cancellationToken));
    }

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(
        Guid id,
        CancellationToken cancellationToken)
    {
        var success = await _service.MarkAsReadAsync(
            id, cancellationToken);

        if (!success)
            return NotFound("Notification not found.");

        return Ok(new
        {
            message = "Notification marked as read."
        });
    }

    [HttpPatch("user/{userId:guid}/read-all")]
    public async Task<IActionResult> MarkAllAsRead(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var updated = await _service.MarkAllAsReadAsync(
            userId, cancellationToken);

        return Ok(new
        {
            message = "Unread notifications marked as read.",
            updatedCount = updated
        });
    }
}
