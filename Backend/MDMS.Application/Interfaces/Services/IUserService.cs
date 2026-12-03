using MDMS.Application.DTOs.Users;

namespace MDMS.Application.Interfaces.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetCustomersAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetZoneAdminsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<UserSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}