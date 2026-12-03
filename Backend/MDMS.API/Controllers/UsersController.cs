
using MDMS.Application.DTOs.Users;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>>
        GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetAllAsync(
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(
            id, cancellationToken);

        if (user is null)
            return NotFound(new { message = "User not found." });

        return Ok(user);
    }

    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>>
        GetCustomers(CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetCustomersAsync(
            cancellationToken));
    }

    [HttpGet("zone-admins")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>>
        GetZoneAdmins(CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetZoneAdminsAsync(
            cancellationToken));
    }

    [HttpGet("zone/{zoneId:guid}")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>>
        GetByZone(
            Guid zoneId,
            CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetByZoneIdAsync(
            zoneId, cancellationToken));
    }

    [HttpGet("summary")]
    public async Task<ActionResult<UserSummaryDto>>
        GetSummary(CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetSummaryAsync(
            cancellationToken));
    }
}
