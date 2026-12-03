using MDMS.Application.DTOs.Users;
using MDMS.Domain.Enums;

namespace MDMS.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetByRoleAsync(
        UserRole role,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetCustomersByZoneAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default);
}