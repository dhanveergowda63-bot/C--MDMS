
using MDMS.Application.DTOs.Users;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByIdAsync(
            id, cancellationToken);
    }

    public Task<IReadOnlyList<UserDto>> GetCustomersAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByRoleAsync(
            UserRole.EndUser, cancellationToken);
    }

    public Task<IReadOnlyList<UserDto>> GetZoneAdminsAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByRoleAsync(
            UserRole.ZoneAdmin, cancellationToken);
    }

    public Task<IReadOnlyList<UserDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByZoneIdAsync(
            zoneId, cancellationToken);
    }

    public async Task<UserSummaryDto> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await _repository.GetAllAsync(
            cancellationToken);

        return new UserSummaryDto
        {
            TotalUsers = users.Count,

            TotalCustomers = users.Count(u =>
                u.Role == nameof(UserRole.EndUser)),

            TotalZoneAdmins = users.Count(u =>
                u.Role == nameof(UserRole.ZoneAdmin)),

            TotalEnterpriseAdmins = users.Count(u =>
                u.Role == nameof(UserRole.EnterpriseAdmin)),

            ActiveUsers = users.Count(u =>
                u.Status == nameof(EntityStatus.Active)),

            DeactivatedUsers = users.Count(u =>
                u.Status == nameof(EntityStatus.Deactivated))
        };
    }
}
