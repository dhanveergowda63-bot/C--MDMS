
using MDMS.Application.Common;
using MDMS.Application.DTOs.Meters;
using MDMS.Application.Interfaces.Repositories;
using MDMS.Application.Interfaces.Services;
using MDMS.Domain.Entities;
using MDMS.Domain.Enums;

namespace MDMS.Application.Services;

public class MeterCommandService
    : IMeterCommandService
{
    private readonly IMeterCommandRepository _repository;
    private readonly IMeterRepository _readRepository;

    private static readonly string[] AllowedTariffs =
    {
        "Residential",
        "Commercial",
        "Industrial"
    };

    public MeterCommandService(
        IMeterCommandRepository repository,
        IMeterRepository readRepository)
    {
        _repository = repository;
        _readRepository = readRepository;
    }

    // =========================================
    // REGISTER NEW METER
    // =========================================

    public async Task<CommandResult<MeterDto>> CreateAsync(
        CreateMeterDto request,
        CancellationToken cancellationToken = default)
    {
        var meterNumber =
            request.MeterNumber.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(meterNumber))
        {
            return Fail(
                CommandError.Validation,
                "Meter number is required.");
        }

        if (meterNumber.Length > 50)
        {
            return Fail(
                CommandError.Validation,
                "Meter number cannot exceed 50 characters.");
        }

        if (request.OwnerId == Guid.Empty ||
            request.ZoneId == Guid.Empty)
        {
            return Fail(
                CommandError.Validation,
                "Customer and zone are required.");
        }

        if (string.IsNullOrWhiteSpace(request.Address) ||
            request.Address.Trim().Length > 250)
        {
            return Fail(
                CommandError.Validation,
                "A valid address is required.");
        }

        var tariff = NormalizeTariff(
            request.TariffCategory);

        if (tariff is null)
        {
            return Fail(
                CommandError.Validation,
                "Tariff must be Residential, Commercial or Industrial.");
        }

        if (request.InitialReading < 0 ||
            request.InitialReading > 9999999999m)
        {
            return Fail(
                CommandError.Validation,
                "Initial reading is outside the allowed range.");
        }

        if (!request.InstalledDate.HasValue ||
            request.InstalledDate.Value.Date >
                DateTime.UtcNow.Date)
        {
            return Fail(
                CommandError.Validation,
                "Installation date is required and cannot be in the future.");
        }

        var exists = await _repository
            .MeterNumberExistsAsync(
                meterNumber,
                cancellationToken);

        if (exists)
        {
            return Fail(
                CommandError.Conflict,
                "A meter with this meter number already exists.");
        }

        var zone = await _repository.GetZoneAsync(
            request.ZoneId,
            cancellationToken);

        if (zone is null)
        {
            return Fail(
                CommandError.NotFound,
                "Zone not found.");
        }

        if (zone.Status != EntityStatus.Active)
        {
            return Fail(
                CommandError.Validation,
                "Cannot register a meter in a deactivated zone.");
        }

        var customerError = await ValidateCustomerAsync(
            request.OwnerId,
            request.ZoneId,
            cancellationToken);

        if (customerError is not null)
            return customerError;

        var meter = new Meter
        {
            Id = Guid.NewGuid(),

            MeterNumber = meterNumber,

            OwnerId = request.OwnerId,

            ZoneId = request.ZoneId,

            Address = request.Address.Trim(),

            TariffCategory = tariff,

            Status = EntityStatus.Active,

            LastReading = request.InitialReading,

            InstalledDate = DateTime.SpecifyKind(
                request.InstalledDate.Value.Date,
                DateTimeKind.Utc),

            LastSyncedAt = null,

            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(
            meter,
            cancellationToken);

        return await SaveAndReturnAsync(
            meter.Id,
            "Meter registered successfully.",
            cancellationToken);
    }

    // =========================================
    // UPDATE METER DETAILS
    // =========================================

    public async Task<CommandResult<MeterDto>> UpdateAsync(
        Guid id,
        UpdateMeterDto request,
        CancellationToken cancellationToken = default)
    {
        var meter = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (meter is null)
        {
            return Fail(
                CommandError.NotFound,
                "Meter not found.");
        }

        if (string.IsNullOrWhiteSpace(request.Address) ||
            request.Address.Trim().Length > 250)
        {
            return Fail(
                CommandError.Validation,
                "A valid address is required.");
        }

        var tariff = NormalizeTariff(
            request.TariffCategory);

        if (tariff is null)
        {
            return Fail(
                CommandError.Validation,
                "Invalid tariff category.");
        }

        meter.Address = request.Address.Trim();

        meter.TariffCategory = tariff;

        return await SaveAndReturnAsync(
            meter.Id,
            "Meter details updated successfully.",
            cancellationToken);
    }

    // =========================================
    // ACTIVATE METER
    // =========================================

    public async Task<CommandResult<MeterDto>> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var meter = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (meter is null)
        {
            return Fail(
                CommandError.NotFound,
                "Meter not found.");
        }

        var zone = await _repository.GetZoneAsync(
            meter.ZoneId,
            cancellationToken);

        if (zone is null ||
            zone.Status != EntityStatus.Active)
        {
            return Fail(
                CommandError.Conflict,
                "Cannot activate a meter in an inactive zone.");
        }

        var customerError = await ValidateCustomerAsync(
            meter.OwnerId,
            meter.ZoneId,
            cancellationToken);

        if (customerError is not null)
            return customerError;

        meter.Status = EntityStatus.Active;

        return await SaveAndReturnAsync(
            meter.Id,
            "Meter is active.",
            cancellationToken);
    }

    // =========================================
    // DEACTIVATE METER
    // =========================================

    public async Task<CommandResult<MeterDto>> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var meter = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (meter is null)
        {
            return Fail(
                CommandError.NotFound,
                "Meter not found.");
        }

        meter.Status = EntityStatus.Deactivated;

        return await SaveAndReturnAsync(
            meter.Id,
            "Meter is deactivated.",
            cancellationToken);
    }

    // =========================================
    // ASSIGN METER TO CUSTOMER
    // =========================================

    public async Task<CommandResult<MeterDto>> AssignAsync(
        Guid id,
        AssignMeterDto request,
        CancellationToken cancellationToken = default)
    {
        var meter = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (meter is null)
        {
            return Fail(
                CommandError.NotFound,
                "Meter not found.");
        }

        if (request.CustomerId == Guid.Empty)
        {
            return Fail(
                CommandError.Validation,
                "Customer ID is required.");
        }

        var zone = await _repository.GetZoneAsync(
            meter.ZoneId,
            cancellationToken);

        if (zone is null ||
            zone.Status != EntityStatus.Active)
        {
            return Fail(
                CommandError.Conflict,
                "Meter belongs to an inactive zone.");
        }

        var customerError = await ValidateCustomerAsync(
            request.CustomerId,
            meter.ZoneId,
            cancellationToken);

        if (customerError is not null)
            return customerError;

        if (meter.OwnerId == request.CustomerId)
        {
            return await SaveAndReturnAsync(
                meter.Id,
                "Meter is already assigned to this customer.",
                cancellationToken);
        }

        var hasHistory = await _repository
            .HasHistoricalRecordsAsync(
                meter.Id,
                cancellationToken);

        if (hasHistory)
        {
            return Fail(
                CommandError.Conflict,
                "Meters with historical readings or bills cannot be reassigned.");
        }

        meter.OwnerId = request.CustomerId;

        return await SaveAndReturnAsync(
            meter.Id,
            "Meter assigned successfully.",
            cancellationToken);
    }

    // =========================================
    // CUSTOMER VALIDATION
    // =========================================

    private async Task<CommandResult<MeterDto>?>
        ValidateCustomerAsync(
            Guid customerId,
            Guid zoneId,
            CancellationToken cancellationToken)
    {
        var customer = await _repository
            .GetCustomerAsync(
                customerId,
                cancellationToken);

        if (customer is null)
        {
            return Fail(
                CommandError.NotFound,
                "Customer not found.");
        }

        if (customer.Role != UserRole.EndUser)
        {
            return Fail(
                CommandError.Validation,
                "Meters can only be assigned to end users.");
        }

        if (customer.Status != EntityStatus.Active)
        {
            return Fail(
                CommandError.Validation,
                "Customer is deactivated.");
        }

        if (customer.ZoneId != zoneId)
        {
            return Fail(
                CommandError.Validation,
                "Customer and meter must belong to the same zone.");
        }

        return null;
    }

    // =========================================
    // TARIFF VALIDATION
    // =========================================

    private static string? NormalizeTariff(
        string? tariff)
    {
        if (string.IsNullOrWhiteSpace(tariff))
            return null;

        return AllowedTariffs.FirstOrDefault(
            value => string.Equals(
                value,
                tariff.Trim(),
                StringComparison.OrdinalIgnoreCase));
    }

    // =========================================
    // SAVE AND RETURN UPDATED DTO
    // =========================================

    private async Task<CommandResult<MeterDto>>
        SaveAndReturnAsync(
            Guid id,
            string message,
            CancellationToken cancellationToken)
    {
        var saved = await _repository.SaveChangesAsync(
            cancellationToken);

        if (!saved)
        {
            return Fail(
                CommandError.Conflict,
                "The meter operation conflicts with existing database records.");
        }

        var meter = await _readRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (meter is null)
        {
            return Fail(
                CommandError.NotFound,
                "Meter could not be retrieved.");
        }

        return CommandResult<MeterDto>.Ok(
            meter,
            message);
    }

    private static CommandResult<MeterDto> Fail(
        CommandError error,
        string message)
    {
        return CommandResult<MeterDto>.Fail(
            error,
            message);
    }
}
