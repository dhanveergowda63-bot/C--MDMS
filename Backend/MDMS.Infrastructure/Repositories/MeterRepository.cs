
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MDMS.Infrastructure.Repositories;

public class MeterRepository : IMeterRepository
{
    private readonly ApplicationDbContext _context;

    public MeterRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Reusable mapping from Entity to DTO.
    private static readonly Expression<Func<Meter, MeterDto>>
        MeterProjection = meter => new MeterDto
        {
            Id = meter.Id,
            MeterNumber = meter.MeterNumber,
            OwnerId = meter.OwnerId,
            OwnerName = meter.Owner.Name,
            ZoneId = meter.ZoneId,
            ZoneName = meter.Zone.Name,
            Address = meter.Address,
            TariffCategory = meter.TariffCategory,
            Status = meter.Status.ToString(),
            LastReading = meter.LastReading,
            InstalledDate = meter.InstalledDate,
            LastSyncedAt = meter.LastSyncedAt
        };

    public async Task<IReadOnlyList<MeterDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Meters
            .AsNoTracking()
            .OrderBy(m => m.MeterNumber)
            .Select(MeterProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<MeterDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Meters
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(MeterProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MeterDto>>
        GetByCustomerIdAsync(
            Guid customerId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Meters
            .AsNoTracking()
            .Where(m => m.OwnerId == customerId)
            .OrderBy(m => m.MeterNumber)
            .Select(MeterProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MeterDto>>
        GetByZoneIdAsync(
            Guid zoneId,
            CancellationToken cancellationToken = default)
    {
        return await _context.Meters
            .AsNoTracking()
            .Where(m => m.ZoneId == zoneId)
            .OrderBy(m => m.MeterNumber)
            .Select(MeterProjection)
            .ToListAsync(cancellationToken);
    }
}
