namespace MDMS.Application.DTOs.Alerts;

public class AlertSummaryDto
{
    public int TotalAlerts { get; set; }

    public int CriticalAlerts { get; set; }

    public int WarningAlerts { get; set; }

    public int InformationAlerts { get; set; }

    public int PendingAlerts { get; set; }

    public int AcknowledgedAlerts { get; set; }

    public int ResolvedAlerts { get; set; }

    public int ActiveAlerts { get; set; }

    public int ActiveCriticalAlerts { get; set; }
}