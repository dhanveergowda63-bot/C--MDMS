
using MDMS.Application.Common;
using MDMS.Application.DTOs.Meters;

namespace MDMS.Application.Interfaces.Services;

public interface IMeterCommandService
{
    Task<CommandResult<MeterDto>> CreateAsync(
        CreateMeterDto request,
        CancellationToken cancellationToken = default);

    Task<CommandResult<MeterDto>> UpdateAsync(
        Guid id,
        UpdateMeterDto request,
        CancellationToken cancellationToken = default);

    Task<CommandResult<MeterDto>> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CommandResult<MeterDto>> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CommandResult<MeterDto>> AssignAsync(
        Guid id,
        AssignMeterDto request,
        CancellationToken cancellationToken = default);
}
