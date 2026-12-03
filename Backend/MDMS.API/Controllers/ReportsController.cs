
using MDMS.API.Helpers;
using MDMS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    private static bool InvalidRange(
        DateTime? from,
        DateTime? to)
    {
        return
            (from.HasValue &&
             to.HasValue &&
             from.Value.Date > to.Value.Date)
            ||
            (to.HasValue &&
             to.Value.Date == DateTime.MaxValue.Date);
    }

    // =========================================
    // JSON REPORT ENDPOINTS
    // =========================================

    [HttpGet("consumption")]
    public async Task<IActionResult> GetConsumption(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service
            .GetConsumptionReportAsync(
                zoneId, from, to, cancellationToken));
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service
            .GetRevenueReportAsync(
                zoneId, from, to, cancellationToken));
    }

    [HttpGet("zones")]
    public async Task<IActionResult> GetZones(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service
            .GetZoneReportAsync(
                zoneId, from, to, cancellationToken));
    }

    [HttpGet("meters")]
    public async Task<IActionResult> GetMeters(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service
            .GetMeterReportAsync(
                zoneId, from, to, cancellationToken));
    }

    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        return Ok(await _service
            .GetCustomerReportAsync(
                zoneId, from, to, cancellationToken));
    }

    // =========================================
    // CSV EXPORT ENDPOINTS
    // =========================================

    [HttpGet("export/consumption")]
    public async Task<IActionResult> ExportConsumption(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        var report = await _service
            .GetConsumptionReportAsync(
                zoneId, from, to, cancellationToken);

        string[] headers =
        {
            "Date",
            "Total Consumption (kWh)",
            "Average Consumption (kWh)",
            "Reading Count"
        };

        var rows = report.DailyConsumption
            .Select(r => new object?[]
            {
                r.Period,
                r.TotalConsumption,
                r.AverageConsumption,
                r.ReadingCount
            });

        return DownloadCsv(
            "consumption-report", headers, rows);
    }

    [HttpGet("export/revenue")]
    public async Task<IActionResult> ExportRevenue(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        var report = await _service
            .GetRevenueReportAsync(
                zoneId, from, to, cancellationToken);

        string[] headers =
        {
            "Billing Month",
            "Total Bills",
            "Billed Amount (INR)",
            "Collected Amount (INR)",
            "Outstanding Amount (INR)"
        };

        var rows = report.MonthlyRevenue
            .Select(r => new object?[]
            {
                r.Period,
                r.TotalBills,
                r.BilledAmount,
                r.CollectedAmount,
                r.OutstandingAmount
            });

        return DownloadCsv(
            "revenue-report", headers, rows);
    }

    [HttpGet("export/zones")]
    public async Task<IActionResult> ExportZones(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        var report = await _service
            .GetZoneReportAsync(
                zoneId, from, to, cancellationToken);

        string[] headers =
        {
            "Zone",
            "Location",
            "Customers",
            "Total Meters",
            "Active Meters",
            "Deactivated Meters",
            "Active Meter Percentage",
            "Consumption (kWh)",
            "Billed Amount (INR)",
            "Collected Amount (INR)",
            "Outstanding Amount (INR)",
            "Collection Efficiency (%)",
            "Active Alerts",
            "Critical Alerts"
        };

        var rows = report.Select(r => new object?[]
        {
            r.ZoneName,
            r.Location,
            r.TotalCustomers,
            r.TotalMeters,
            r.ActiveMeters,
            r.DeactivatedMeters,
            r.MeterAvailability,
            r.TotalConsumption,
            r.TotalBilledAmount,
            r.TotalCollectedAmount,
            r.OutstandingAmount,
            r.CollectionEfficiency,
            r.ActiveAlerts,
            r.CriticalAlerts
        });

        return DownloadCsv(
            "zone-report", headers, rows);
    }

    [HttpGet("export/meters")]
    public async Task<IActionResult> ExportMeters(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        var report = await _service
            .GetMeterReportAsync(
                zoneId, from, to, cancellationToken);

        string[] headers =
        {
            "Meter Number",
            "Customer",
            "Zone",
            "Tariff Category",
            "Status",
            "Last Reading (kWh)",
            "Total Consumption (kWh)",
            "Total Readings",
            "Last Synced At (UTC)"
        };

        var rows = report.Select(r => new object?[]
        {
            r.MeterNumber,
            r.CustomerName,
            r.ZoneName,
            r.TariffCategory,
            r.Status,
            r.LastReading,
            r.TotalConsumption,
            r.TotalReadings,
            r.LastSyncedAt
        });

        return DownloadCsv(
            "meter-report", headers, rows);
    }

    [HttpGet("export/customers")]
    public async Task<IActionResult> ExportCustomers(
        [FromQuery] Guid? zoneId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        if (InvalidRange(from, to))
            return BadRequest("Invalid date range.");

        var report = await _service
            .GetCustomerReportAsync(
                zoneId, from, to, cancellationToken);

        string[] headers =
        {
            "Customer",
            "Zone",
            "Total Meters",
            "Total Consumption (kWh)",
            "Average Consumption (kWh)",
            "Billed Amount (INR)",
            "Paid Amount (INR)",
            "Outstanding Amount (INR)",
            "Pending Bills",
            "Overdue Bills"
        };

        var rows = report.Select(r => new object?[]
        {
            r.CustomerName,
            r.ZoneName,
            r.TotalMeters,
            r.TotalConsumption,
            r.AverageConsumption,
            r.TotalBilledAmount,
            r.TotalPaidAmount,
            r.OutstandingAmount,
            r.PendingBills,
            r.OverdueBills
        });

        return DownloadCsv(
            "customer-report", headers, rows);
    }

    // =========================================
    // DOWNLOAD HELPER
    // =========================================

    private FileContentResult DownloadCsv(
        string reportName,
        IEnumerable<string> headers,
        IEnumerable<object?[]> rows)
    {
        var content = CsvExportHelper.Generate(
            headers, rows);

        var fileName =
            $"{reportName}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv";

        return File(
            content,
            "text/csv; charset=utf-8",
            fileName);
    }
}
