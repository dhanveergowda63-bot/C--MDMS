
using MDMS.Application.Common;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/meters")]
public class MeterCommandsController : ControllerBase
{
    private readonly IMeterCommandService _service;

    public MeterCommandsController(
        IMeterCommandService service)
    {
        _service = service;
    }

    // POST: api/meters

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMeterDto request,
        CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(
            request,
            cancellationToken);

        if (!result.Success)
            return ToResponse(result);

        return Created(
            $"/api/meters/{result.Data!.Id}",
            result);
    }

    // PUT: api/meters/{id}

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateMeterDto request,
        CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(
            id,
            request,
            cancellationToken);

        return ToResponse(result);
    }

    // PATCH: api/meters/{id}/activate

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _service.ActivateAsync(
            id,
            cancellationToken);

        return ToResponse(result);
    }

    // PATCH: api/meters/{id}/deactivate

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _service.DeactivateAsync(
            id,
            cancellationToken);

        return ToResponse(result);
    }

    // PATCH: api/meters/{id}/assign

    [HttpPatch("{id:guid}/assign")]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody] AssignMeterDto request,
        CancellationToken cancellationToken)
    {
        var result = await _service.AssignAsync(
            id,
            request,
            cancellationToken);

        return ToResponse(result);
    }

    // Map business results to HTTP responses.

    private IActionResult ToResponse(
        CommandResult<MeterDto> result)
    {
        if (result.Success)
            return Ok(result);

        return result.Error switch
        {
            CommandError.Validation =>
                BadRequest(result),

            CommandError.NotFound =>
                NotFound(result),

            CommandError.Conflict =>
                Conflict(result),

            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    message = "Unexpected meter operation error."
                })
        };
    }
}
