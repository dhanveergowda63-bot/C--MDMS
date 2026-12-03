
using MDMS.Application.DTOs.Zones;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class ZoneRepository : IZoneRepository
{
    private readonly ApplicationDbContext _context;

    public ZoneRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly Expression<Func<Zone, ZoneDto>>
        ZoneProjection = zone => new ZoneDto
        {
            Id = zone.Id,
            Name = zone.Name,
            Location = zone.Location,
            Pincode = zone.Pincode,
            Description = zone.Description,
            Status = zone.Status.ToString(),

            AssignedAdminId = zone.AssignedAdminId,

            AssignedAdminName = zone.AssignedAdmin != null
                ? zone.AssignedAdmin.Name
                : null,

            TotalCustomers = zone.Users.Count(
                u => u.Role == UserRole.EndUser),

            TotalMeters = zone.Meters.Count,

            ActiveMeters = zone.Meters.Count(
                m => m.Status == EntityStatus.Active),

            DeactivatedMeters = zone.Meters.Count(
                m => m.Status == EntityStatus.Deactivated),

            CreatedAt = zone.CreatedAt
        };

    public async Task<IReadOnlyList<ZoneDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Zones
            .AsNoTracking()
            .OrderBy(z => z.Name)
            .Select(ZoneProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<ZoneDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Zones
            .AsNoTracking()
            .Where(z => z.Id == id)
            .Select(ZoneProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
