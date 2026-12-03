
using MDMS.Application.Interfaces.Repositories;
using MDMS.Domain.Entities;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MDMS.Infrastructure.Repositories;

public class MeterCommandRepository
    : IMeterCommandRepository
{
    private readonly ApplicationDbContext _context;

    public MeterCommandRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Meter?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Meters
            .FirstOrDefaultAsync(
                m => m.Id == id,
                cancellationToken);
    }

    public async Task<User?> GetCustomerAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Id == customerId,
                cancellationToken);
    }

    public async Task<Zone?> GetZoneAsync(
        Guid zoneId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Zones
            .AsNoTracking()
            .FirstOrDefaultAsync(
                z => z.Id == zoneId,
                cancellationToken);
    }

    public async Task<bool> MeterNumberExistsAsync(
        string meterNumber,
        CancellationToken cancellationToken = default)
    {
        var normalizedNumber =
            meterNumber.Trim().ToUpperInvariant();

        return await _context.Meters
            .AnyAsync(
                m => m.MeterNumber.ToUpper()
                    == normalizedNumber,
                cancellationToken);
    }

    public async Task<bool> HasHistoricalRecordsAsync(
        Guid meterId,
        CancellationToken cancellationToken = default)
    {
        var hasReadings =
            await _context.MeterReadings.AnyAsync(
                r => r.MeterId == meterId,
                cancellationToken);

        if (hasReadings)
            return true;

        return await _context.Bills.AnyAsync(
            b => b.MeterId == meterId,
            cancellationToken);
    }

    public async Task AddAsync(
        Meter meter,
        CancellationToken cancellationToken = default)
    {
        await _context.Meters.AddAsync(
            meter,
            cancellationToken);
    }

    public async Task<bool> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);

            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                && (pg.SqlState ==
                    PostgresErrorCodes.UniqueViolation
                    ||
                    pg.SqlState ==
                    PostgresErrorCodes.ForeignKeyViolation))
        {
            return false;
        }
    }
}
