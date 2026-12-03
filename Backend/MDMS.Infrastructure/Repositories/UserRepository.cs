
using MDMS.Application.DTOs.Users;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<User, UserDto>>
        UserProjection = user => new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role.ToString(),
            Status = user.Status.ToString(),
            ZoneId = user.ZoneId,

            ZoneName = user.Zone != null
                ? user.Zone.Name
                : null,

            MeterCount = user.Meters.Count,
            CreatedAt = user.CreatedAt
        };

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(UserProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(UserProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserDto>> GetByRoleAsync(
        UserRole role,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Role == role)
            .OrderBy(u => u.Name)
            .Select(UserProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserDto>> GetByZoneIdAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.ZoneId == zoneId)
            .OrderBy(u => u.Name)
            .Select(UserProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserDto>>
        GetCustomersByZoneAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.ZoneId == zoneId
                     && u.Role == UserRole.EndUser)
            .OrderBy(u => u.Name)
            .Select(UserProjection)
            .ToListAsync(cancellationToken);
    }
}
